using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using Way = MercyMode.DarkWorld.DarkWalk.Way;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// The bank's mail tubes, for sending people about: bits of floor in the black with a tube on each, and nothing else
	/// between them. Where tubes meet there's a flap that joins the stem to one of the other two; its lever stands on one of
	/// the floors, with as many pips as the flap has. The way that's shut sends them back where they got in, so the trip
	/// back always works and nobody can be stuck. Solved by getting out at the last floor, and then the walkways ('V' in the
	/// map) come down for good.
	/// </summary>
	public sealed class TubeNet : TileGadget
	{
		private static readonly Color Ink = new(26, 20, 40), Shut = new(208, 96, 104);
		private const float Speed = 5f;

		/// <summary>Where one gets in: the middle of the tube's foot, at the back edge of a floor. A lever fits on either side, on a floor of 80 or more.</summary>
		public sealed record Stop(float X, float Edge)
		{
			public Vector2 Spot => new(X, Edge + 17f);
			public Vector2 Mouth => new(X, Edge - 20f);
		}

		/// <summary>A flap: the three tubes that meet in it. The stem is always open, and one of the others.</summary>
		private sealed record Flap(Vector2 At, int[] Arms);

		/// <summary>A tube between two ends: stops first, then flaps, numbered on. By its corners.</summary>
		private sealed record Tube(int A, int B, Vector2[] Path);

		private readonly Stop[] stops;
		private readonly Vector2[] flaps;
		private readonly Tube[] tubes;
		/// <summary>For each flap: its stem, and the two it can be joined to (tubes).</summary>
		private readonly int[][] arms;
		/// <summary>Which stop each flap's lever is at, and on which side.</summary>
		private readonly int[] lever, side;
		private readonly int start, last;
		private int now;
		private readonly Color glass, light, edge;

		private List<Vector2> trip;
		private float along;
		private int lands, pulled = -1, pulledFor;
		private bool turnedBack;

		/// <summary>How few pulls and trips it takes, and how many floors those go by.</summary>
		public int Moves { get; private set; }

		private TubeNet(string key, Dice dice, Stop[] stops, Vector2[] flaps, Tube[] tubes, int last, int least, int most, int floors, Color glass, Color light, Color edge) : base(key)
		{
			(this.stops, this.flaps, this.tubes, this.last) = (stops, flaps, tubes, last);
			(this.glass, this.light, this.edge) = (glass, light, edge);
			arms = new int[flaps.Length][];
			lever = new int[flaps.Length];
			side = new int[flaps.Length];
			for (int go = 0; go < 4000; go++)
			{
				start = 0;
				for (int i = 0; i < flaps.Length; i++)
				{
					arms[i] = dice.Shuffle(Enumerable.Range(0, tubes.Length).Where(t => tubes[t].A == stops.Length + i || tubes[t].B == stops.Length + i)).ToArray();
					lever[i] = dice.Between(0, last - 1);
					start |= dice.Next(2) << i;
				}
				for (int i = 0; i < flaps.Length; i++)
					side[i] = Enumerable.Range(0, i).Any(j => lever[j] == lever[i]) ? -1 : 1;
				if (lever.GroupBy(l => l).Any(g => g.Count() > 2))
					continue;
				now = start;
				var way = Shortest(0);
				if (way == null || way.Count < least || way.Count > most || way.Where(m => m.pull < 0).Select(m => m.to).Distinct().Count() < floors)
					continue;
				// The first trip mustn't be the way there, and has to go somewhere
				(int to, _) = Trip(0, start);
				if (to == last || to == 0 && !way.Any(m => m.pull >= 0))
					continue;
				Moves = way.Count;
				return;
			}
			throw new InvalidOperationException($"no tubes for {key}");
		}

		/// <summary>Three floors and one flap: a chest, and the way on.</summary>
		public static TubeNet Small(string key, Dice dice, Stop from, Stop chest, Stop on, Vector2 flap, Color glass, Color light, Color edge) =>
			new(key, dice, new[] { from, chest, on }, new[] { flap }, new[] { Pipe(0, from, 3, flap, true), Pipe(1, chest, 3, flap, false), Pipe(2, on, 3, flap, true) }, 2, 2, 5, 1, glass, light, edge);

		/// <summary>
		/// Five floors and three flaps in a row. Stops 0 and 1 are at the first one's foot and head, 2 at the middle one's foot,
		/// 3 and 4 at the last one's head and foot; the way on is at 4.
		/// </summary>
		public static TubeNet Big(string key, Dice dice, Stop[] stops, Vector2[] flaps, Color glass, Color light, Color edge) =>
			new(key, dice, stops, flaps, new[]
			{
				Pipe(0, stops[0], 5, flaps[0], true), Pipe(1, stops[1], 5, flaps[0], false), Pipe(2, stops[2], 6, flaps[1], true),
				Pipe(3, stops[3], 7, flaps[2], false), Pipe(4, stops[4], 7, flaps[2], true),
				new(5, 6, new[] { flaps[0], flaps[1] }), new(6, 7, new[] { flaps[1], flaps[2] }),
			}, 4, 5, 9, 3, glass, light, edge);

		/// <summary>Up out of a stop, across, and into a flap from under it or over it.</summary>
		private static Tube Pipe(int stop, Stop s, int flap, Vector2 at, bool under)
		{
			float up = under && s.X != at.X ? s.Edge - 52f : s.X == at.X ? at.Y : Math.Min(s.Edge - 52f, at.Y);
			return new(stop, flap, new[] { s.Mouth, new Vector2(s.X, up), new Vector2(at.X, up), at }.Distinct().ToArray());
		}

		// ---------------------------------------------------------------- where it goes

		/// <summary>Getting in at a stop with the flaps like this: where they come out, and the way there.</summary>
		private (int to, List<Vector2> path) Trip(int from, int flapsNow)
		{
			var path = new List<Vector2>();
			int tube = Array.FindIndex(tubes, t => t.A == from || t.B == from), at = from;
			while (true)
			{
				Tube t = tubes[tube];
				path.AddRange(t.A == at ? t.Path : t.Path.Reverse());
				at = t.A == at ? t.B : t.A;
				if (at < stops.Length)
					return (at, path);
				int[] a = arms[at - stops.Length];
				int open = a[1 + (flapsNow >> (at - stops.Length) & 1)];
				if (tube == a[0])
					tube = open;
				else if (tube == open)
					tube = a[0];
				else
					return (from, path.Concat(Enumerable.Reverse(path)).ToList());
			}
		}

		/// <summary>The fewest pulls (which flap's lever) and trips (-1) to the last floor from here.</summary>
		private List<(int pull, int to)> Shortest(int from)
		{
			var came = new Dictionary<(int at, int flaps), ((int, int) prev, int pull)> { [(from, now)] = ((-1, 0), -1) };
			var next = new Queue<(int at, int flaps)>();
			next.Enqueue((from, now));
			while (next.TryDequeue(out var k))
			{
				if (k.at == last)
				{
					var way = new List<(int, int)>();
					for (var p = k; came[p].prev.Item1 >= 0; p = came[p].prev)
						way.Insert(0, (came[p].pull, p.at));
					return way;
				}
				for (int i = 0; i < flaps.Length; i++)
					if (lever[i] == k.at && came.TryAdd((k.at, k.flaps ^ 1 << i), (k, i)))
						next.Enqueue((k.at, k.flaps ^ 1 << i));
				(int to, _) = Trip(k.at, k.flaps);
				if (came.TryAdd((to, k.flaps), (k, -1)))
					next.Enqueue((to, k.flaps));
			}
			return null;
		}

		// ---------------------------------------------------------------- playing it

		private Vector2 Handle(int flap) => new(stops[lever[flap]].X + side[flap] * 28f, stops[lever[flap]].Edge);
		private static RectangleF Reach(float x, float edge) => new(x - 12f, edge - 11f, 24f, 14f);

		public override void Enter()
		{
			trip = null;
			pulledFor = 0;
			// Once it's been done it's left the way it was
			if (!Solved)
			{
				now = start;
				Walkways('#');
			}
		}

		private void Walkways(char c)
		{
			foreach (Point p in Room.All('V'))
				Room.Change(p.X, p.Y, c);
		}

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			if (trip != null)
				return false;
			for (int i = 0; i < flaps.Length; i++)
				if (Reach(Handle(i).X, Handle(i).Y).Touches(reach) && Math.Abs(feet.X - Handle(i).X) < 15f)
				{
					now ^= 1 << i;
					(pulled, pulledFor) = (i, 20);
					Noise("noise", Terraria.ID.SoundID.MenuTick);
					return true;
				}
			for (int i = 0; i < stops.Length; i++)
				if (Reach(stops[i].X, stops[i].Edge).Touches(reach) && Math.Abs(feet.X - stops[i].X) < 15f)
				{
					(lands, trip) = Trip(i, now);
					turnedBack = lands == i;
					along = 0f;
					Noise("noise", Terraria.ID.SoundID.Item8);
					return true;
				}
			return false;
		}

		public override bool Holds(ref Vector2 feet, Way? held)
		{
			if (trip == null)
				return false;
			float before = along;
			along += Speed;
			float left = along, all = 0f;
			for (int i = 0; i + 1 < trip.Count; i++)
				all += Vector2.Distance(trip[i], trip[i + 1]);
			if (turnedBack && before < all / 2f && along >= all / 2f)
				Noise("error", Terraria.ID.SoundID.MenuClose);
			if (along >= all)
			{
				trip = null;
				feet = stops[lands].Spot;
				if (lands == last && !Solved)
				{
					Walkways('V');
					Solve();
				}
				return true;
			}
			for (int i = 0; i + 1 < trip.Count; i++)
			{
				float d = Vector2.Distance(trip[i], trip[i + 1]);
				if (left < d)
				{
					// (By their feet, and it's their middle that's in the tube)
					feet = Vector2.Lerp(trip[i], trip[i + 1], left / d) + new Vector2(0f, 19f);
					break;
				}
				left -= d;
			}
			return true;
		}

		public override void Update(Vector2 feet, bool moving, Way? held) => pulledFor = Math.Max(0, pulledFor - 1);

		public override IEnumerable<PuzzleStep> Solution()
		{
			int at = 0;
			while (at != last)
			{
				(int pull, int to) = Shortest(at)[0];
				yield return PuzzleStep.Walk(pull >= 0 ? new Vector2(Handle(pull).X, Handle(pull).Y + 17f) : stops[at].Spot);
				yield return PuzzleStep.Press(Way.Up);
				while (trip != null)
					yield return PuzzleStep.Wait(1);
				at = to;
			}
		}

		// ---------------------------------------------------------------- drawing

		private static void Box(float x0, float y0, float x1, float y1, Color c) =>
			DrDraw.Rect((float)Math.Round(Math.Min(x0, x1)), (float)Math.Round(Math.Min(y0, y1)), (float)Math.Round(Math.Abs(x1 - x0)), (float)Math.Round(Math.Abs(y1 - y0)), c);

		/// <summary>A straight bit of tube, half this wide.</summary>
		private static void Length(Vector2 a, Vector2 b, float half, Color c) =>
			Box(Math.Min(a.X, b.X) - half, Math.Min(a.Y, b.Y) - half, Math.Max(a.X, b.X) + half, Math.Max(a.Y, b.Y) + half, c);

		public override void Draw(int age)
		{
			foreach ((float half, Color c) in new[] { (11f, Ink), (10f, edge), (8f, glass) })
				foreach (Tube t in tubes)
					for (int i = 0; i + 1 < t.Path.Length; i++)
						Length(t.Path[i], t.Path[i + 1], half, c);
			foreach (Tube t in tubes)
				for (int i = 0; i + 1 < t.Path.Length; i++)
				{
					Vector2 a = t.Path[i], b = t.Path[i + 1];
					Length(a - new Vector2(5f), b - new Vector2(5f), 0.5f, light);
				}
			for (int i = 0; i < flaps.Length; i++)
			{
				Vector2 f = flaps[i];
				Box(f.X - 14f, f.Y - 14f, f.X + 14f, f.Y + 14f, Ink);
				Box(f.X - 13f, f.Y - 13f, f.X + 13f, f.Y + 13f, edge);
				for (int k = 0; k < 3; k++)
				{
					Vector2 to = Out(i, arms[i][k]);
					bool open = k == 0 || k == 1 + (now >> i & 1);
					if (open)
						Length(f, f + to * 9f, 4f, light);
					else
						Box(f.X + to.X * 11f - (to.X != 0f ? 2f : 9f), f.Y + to.Y * 11f - (to.Y != 0f ? 2f : 9f), f.X + to.X * 11f + (to.X != 0f ? 2f : 9f), f.Y + to.Y * 11f + (to.Y != 0f ? 2f : 9f), Shut);
				}
				Pips(f.X, f.Y, i + 1, Ink);
			}
			foreach (Stop s in stops)
			{
				// Its foot, with a hole to climb into
				Box(s.X - 15f, s.Edge - 42f, s.X + 15f, s.Edge + 2f, Ink);
				Box(s.X - 14f, s.Edge - 41f, s.X + 14f, s.Edge + 1f, edge);
				Box(s.X - 10f, s.Edge - 35f, s.X + 10f, s.Edge - 2f, Ink);
				Box(s.X - 14f, s.Edge - 41f, s.X + 14f, s.Edge - 39f, light);
			}
			for (int i = 0; i < flaps.Length; i++)
			{
				Vector2 h = Handle(i);
				bool up = (now >> i & 1) == 0;
				Box(h.X - 8f, h.Y - 16f, h.X + 8f, h.Y + 2f, Ink);
				Box(h.X - 7f, h.Y - 15f, h.X + 7f, h.Y + 1f, edge);
				float tip = h.X + (up ? -6f : 6f);
				for (int k = 0; k <= 6; k++)
					Box(MathHelper.Lerp(h.X, tip, k / 6f) - 1f, h.Y - 16f - k * 2f, MathHelper.Lerp(h.X, tip, k / 6f) + 1f, h.Y - 14f - k * 2f, light);
				Box(tip - 3f, h.Y - 32f, tip + 3f, h.Y - 27f, pulled == i && pulledFor > 0 ? light : Shut);
				Pips(h.X, h.Y - 7f, i + 1, Ink);
			}
		}

		/// <summary>Which way a tube leaves a flap.</summary>
		private Vector2 Out(int flap, int tube)
		{
			Vector2[] p = tubes[tube].Path;
			Vector2 next = p[0] == flaps[flap] ? p[1] : p[^2];
			return Vector2.Normalize(next - flaps[flap]);
		}

		private static void Pips(float x, float y, int n, Color c)
		{
			for (int i = 0; i < n; i++)
				Box(x - n * 2.5f + i * 5f + 1f, y - 2f, x - n * 2.5f + i * 5f + 4f, y + 1f, c);
		}

		public override void DrawOver(Vector2 player, int age)
		{
			if (trip == null)
				return;
			// The can they're in: two ends and the shine on the glass between
			float x = (float)Math.Round(player.X), y = (float)Math.Round(player.Y) - 19f;
			Box(x - 12f, y - 23f, x + 12f, y - 16f, Ink);
			Box(x - 11f, y - 22f, x + 11f, y - 17f, light);
			Box(x - 12f, y + 16f, x + 12f, y + 23f, Ink);
			Box(x - 11f, y + 17f, x + 11f, y + 22f, light);
			Box(x - 9f, y - 13f, x - 7f, y + 12f, light * 0.7f);
		}
	}
}
