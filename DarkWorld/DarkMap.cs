using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace MercyMode.DarkWorld
{
	public enum ThingKind { Look, Star, Fountain, Chest, Shop, Sign, Talk }

	/// <summary>Something to press Z at. <paramref name="More"/>: what it says from the second time on, or a sign's small print.</summary>
	public sealed record DarkThing(ThingKind Kind, RectangleF Box, string Text = "", string More = "")
	{
		/// <summary>For <see cref="ThingKind.Talk"/>: what's said, the first that applies.</summary>
		public DarkScene[] Scenes;
		public DarkCast Who;
		/// <summary>It's only there while this holds (<see cref="DarkStory.Is"/>).</summary>
		public string When;
		/// <summary>And it's gone once this does.</summary>
		public string Gone;
	}

	/// <summary>A way into another room: touching the box leads to the room's arrival spot of the same key.</summary>
	public sealed record DarkExit(RectangleF Box, string Room, string Arrival);

	/// <summary>
	/// One room of a Dark World. Everything is in map pixels: the screen shows 240 of them top to bottom, a tile is 20.
	/// </summary>
	public abstract class DarkMap
	{
		public const int Tile = 20;

		public string Name = "";
		/// <summary>Size in map pixels.</summary>
		public float PixelW, PixelH;
		/// <summary>Where the feet land on falling in.</summary>
		public Vector2 Start;
		/// <summary>How wide the light back up is there: 1 is a real one's size, less in a small room.</summary>
		public float LightSize = 1f;
		/// <summary>Its colour: what the room is, only lighter.</summary>
		public Color LightTint = Color.White;
		public readonly List<DarkThing> Things = new();
		public readonly List<DarkExit> Exits = new();
		/// <summary>Where the feet are after coming in through an exit, by its key.</summary>
		public readonly Dictionary<string, Vector2> Arrivals = new();

		public readonly List<DarkRide> Rides = new();
		public readonly List<RectangleF> Slides = new();
		public DarkTrack Music;
		/// <summary>The enemies that live here; where is up to <see cref="DarkFoes.Spots"/>.</summary>
		public readonly List<FoeKind> Foes = new();
		/// <summary>Has small life in it (<see cref="DarkBits"/>).</summary>
		public bool Lively;
		/// <summary>What there is to work out in here (<see cref="DarkGadget"/>).</summary>
		public readonly List<DarkGadget> Gadgets = new();
		/// <summary>Places that start a scene when they're walked onto: the first that applies, so give it a flag that stops it.</summary>
		public readonly List<(RectangleF box, DarkScene[] scenes, DarkCast who)> Steps = new();

		public void Add(DarkGadget g)
		{
			g.Map = this;
			Gadgets.Add(g);
		}

		/// <summary>The player has just walked in: everything's back the way it was, but for what's been solved.</summary>
		public virtual void ComeIn()
		{
			foreach (DarkGadget g in Gadgets)
				g.Enter();
		}

		/// <summary>Whoever else is in the room this frame, by their feet's height: drawn in between the rest of it.</summary>
		public readonly List<(float y, Action draw)> Actors = new();

		/// <summary>Where the player comes in, gets on or lands: no enemies near those.</summary>
		public IEnumerable<Vector2> Quiet()
		{
			if (Start != Vector2.Zero)
				yield return Start;
			foreach (Vector2 a in Arrivals.Values)
				yield return a;
			foreach (DarkRide r in Rides)
			{
				yield return r.Board;
				yield return r.Land;
			}
		}

		public abstract bool Blocked(RectangleF r);
		public abstract void Draw(Vector2 cam, Vector2 view, int age);
		/// <summary>What's in front of the player.</summary>
		public abstract void DrawOver(Vector2 cam, Vector2 view, Vector2 player, int age);

		/// <summary>Frees its textures (main thread).</summary>
		public virtual void Dispose() { }

		/// <summary>The thing inside a rectangle that's closest to a point, or null.</summary>
		public DarkThing Nearest(RectangleF r, Vector2 to) =>
			Things.Where(t => t.Box.Touches(r) && DarkStory.Is(t.When) && (t.Gone == null || !DarkStory.Is(t.Gone))).OrderBy(t => Vector2.DistanceSquared(t.Box.Center, to)).FirstOrDefault();

		/// <summary>Everywhere the player can walk to from the ways in, a point every so many map pixels (the middles of squares that size).</summary>
		public List<Vector2> Floor(float step)
		{
			var seen = new HashSet<Point>();
			var next = new Queue<Point>();
			var floor = new List<Vector2>();
			Point Cell(Vector2 p) => new((int)Math.Floor(p.X / step), (int)Math.Floor(p.Y / step));
			foreach (Vector2 s in Quiet())
				if (seen.Add(Cell(s)))
					next.Enqueue(Cell(s));
			while (next.TryDequeue(out Point c))
			{
				floor.Add(new Vector2((c.X + 0.5f) * step, (c.Y + 0.5f) * step));
				foreach (Point d in new[] { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) })
				{
					Point n = c + d;
					if (!seen.Contains(n) && !Blocked(DarkWorldSystem.Box(new Vector2((n.X + 0.5f) * step, (n.Y + 0.5f) * step))))
					{
						seen.Add(n);
						next.Enqueue(n);
					}
				}
			}
			return floor;
		}

		public DarkExit ExitAt(RectangleF feet) => Exits.FirstOrDefault(e => e.Box.Touches(feet));
	}

	/// <summary>
	/// A lift between two places that can't be walked between (Cyber World's teacups): it waits at one end, Z near either
	/// end hops the player on and it carries them to the other. In map pixels.
	/// </summary>
	public sealed class DarkRide
	{
		public const int HopTicks = 24;
		/// <summary>Map pixels a tick.</summary>
		public const float Speed = 2f;

		private readonly Vector2 cupA, cupB, footA, footB;
		private bool atB;
		private int age = -1, coming = -1;
		private Vector2 from;

		public DarkRide(Vector2 cupA, Vector2 cupB, Vector2 board, Vector2 land)
		{
			(this.cupA, this.cupB, footA, footB) = (cupA, cupB, board, land);
			Cup = cupA;
		}

		/// <summary>Where the cup is.</summary>
		public Vector2 Cup { get; private set; }
		/// <summary>Where it is at its lowest.</summary>
		public Vector2 CupBottom => cupA.Y > cupB.Y ? cupA : cupB;
		/// <summary>The end to board from first: the low one.</summary>
		public Vector2 Lowest => cupA.Y > cupB.Y ? footA : footB;
		/// <summary>How far round it's turned, in degrees: whole turns by the time it stops.</summary>
		public float Spin { get; private set; }
		public bool Riding => age >= 0;
		/// <summary>Where the player ends up.</summary>
		public Vector2 Land => atB ? footA : footB;
		public Vector2 Board => atB ? footB : footA;
		/// <summary>
		/// From the cup to the top left corner of whoever sits at an angle (degrees), in room pixels: -90 is nearest.
		/// </summary>
		public static Vector2 Seat(float angle) =>
			new(112f * (float)Math.Cos(MathHelper.ToRadians(angle)) - 20f, -56f * (float)Math.Sin(MathHelper.ToRadians(angle)) - 70f);

		/// <summary>The rider's feet with the cup here.</summary>
		private Vector2 Sitting(Vector2 cup) => cup + (Seat(-90f - Spin) + new Vector2(19f, 76f)) / 2f;

		private int GlideTicks => Math.Max(1, (int)(Vector2.Distance(cupA, cupB) / Speed));

		/// <summary>The cup's already at whichever end they came in by.</summary>
		public void Wait(Vector2 feet)
		{
			age = coming = -1;
			Spin = 0f;
			atB = Vector2.Distance(feet, footB) < Vector2.Distance(feet, footA);
			Cup = atB ? cupB : cupA;
		}

		/// <summary>Whether someone standing here can get on, at the end the cup's at.</summary>
		public bool InReach(Vector2 feet) => !Riding && coming < 0 && Vector2.Distance(feet, Board) < 34f;

		/// <summary>
		/// One tick with nobody on: it comes over empty to someone at the end it isn't at (a slide can take them back down
		/// without it).
		/// </summary>
		public void Idle(Vector2 feet)
		{
			if (Riding || coming < 0 && Vector2.Distance(feet, Land) > 60f)
				return;
			coming++;
			float part = MathHelper.SmoothStep(0f, 1f, Math.Min(1f, coming / (float)GlideTicks));
			Cup = Vector2.Lerp(atB ? cupB : cupA, atB ? cupA : cupB, part);
			Spin = part * 360f * Math.Max(1, GlideTicks / 150);
			if (coming < GlideTicks)
				return;
			Spin = 0f;
			atB = !atB;
			coming = -1;
		}

		public void Start(Vector2 feet)
		{
			from = feet;
			age = 0;
		}

		/// <summary>One tick: where the feet are now. Over once <see cref="Riding"/> is false.</summary>
		public Vector2 Update()
		{
			age++;
			Vector2 start = atB ? cupB : cupA, end = atB ? cupA : cupB;
			if (age <= HopTicks)
				return Hop(from, Sitting(start), age / (float)HopTicks);
			int t = age - HopTicks;
			if (t <= GlideTicks)
			{
				float part = MathHelper.SmoothStep(0f, 1f, t / (float)GlideTicks);
				Cup = Vector2.Lerp(start, end, part);
				Spin = part * 360f * Math.Max(1, GlideTicks / 150);
				return Sitting(Cup);
			}
			t -= GlideTicks;
			Cup = end;
			Spin = 0f;
			if (t < HopTicks)
				return Hop(Sitting(end), Land, t / (float)HopTicks);
			Vector2 land = Land;
			atB = !atB;
			age = -1;
			return land;
		}

		private static Vector2 Hop(Vector2 a, Vector2 b, float t) => Vector2.Lerp(a, b, t) - new Vector2(0f, 24f * 4f * t * (1f - t));
	}

	/// <summary>The rooms of one Dark World.</summary>
	public sealed class DarkPlace
	{
		public readonly Dictionary<string, DarkMap> Rooms = new();
		public readonly string First;

		public DarkPlace(string first, IEnumerable<DarkMap> rooms)
		{
			First = first;
			foreach (DarkMap m in rooms)
				Rooms[m.Name] = m;
		}

		/// <summary>What's wrong with how the rooms fit together: exits to nowhere, spots inside walls. Empty when it's fine.</summary>
		public List<string> Problems()
		{
			var wrong = new List<string>();
			if (!Rooms.TryGetValue(First, out DarkMap first))
				return new List<string> { $"the first room, {First}, isn't there" };
			if (first.Blocked(DarkWorldSystem.Box(first.Start)))
				wrong.Add($"{First}: the start is inside a wall");
			foreach (DarkMap m in Rooms.Values)
			{
				foreach (DarkRide r in m.Rides)
					if (m.Blocked(DarkWorldSystem.Box(r.Board)) || m.Blocked(DarkWorldSystem.Box(r.Land)))
						wrong.Add($"{m.Name}: a ride starts or ends inside a wall ({r.Board} to {r.Land})");
				foreach (DarkExit e in m.Exits)
					if (!Rooms.TryGetValue(e.Room, out DarkMap to))
						wrong.Add($"{m.Name}: an exit goes to {e.Room}, which isn't there");
					else if (!to.Arrivals.TryGetValue(e.Arrival, out Vector2 at))
						wrong.Add($"{m.Name}: an exit goes to {e.Room} at {e.Arrival}, which isn't there");
					else if (to.Blocked(DarkWorldSystem.Box(at)))
						wrong.Add($"{e.Room}: arriving at {e.Arrival} is inside a wall");
					else if (to.ExitAt(DarkWorldSystem.Box(at)) != null)
						wrong.Add($"{e.Room}: arriving at {e.Arrival} touches an exit");
			}
			return wrong;
		}
	}
}
