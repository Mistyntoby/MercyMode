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
			public Vector2 Spot => new(X, Edge + 18f);
			public Vector2 Mouth => new(X, Edge - 21f);
		}

		/// <summary>A tube between two ends: stops first, then flaps, numbered on. By its corners.</summary>
		private sealed record Tube(int A, int B, Vector2[] Path);

		private readonly Stop[] stops;
		private readonly Vector2[] flaps;
		private readonly Tube[] tubes;
		/// <summary>For each flap: its stem, and the two it can be joined to. A tube has two ends: 2n is where tube n starts, 2n + 1 where it stops.</summary>
		private readonly int[][] arms;
		/// <summary>Which stop each flap's lever is at, and on which side.</summary>
		private readonly int[] lever, side;
		private readonly int start, last;
		private int now;
		private readonly Color glass, light, edge;

		/// <summary>The end they set off from, on the tube they're in (-1: nobody is), and how far along it.</summary>
		private int inside = -1;
		private float along;
		private int pulled = -1, pulledFor;

		/// <summary>
		/// The other way round: the tubes won't have the player, only this, so they stay behind and pull the levers while it's
		/// on its way. Until <see cref="Has"/> holds they climb in themselves, and get spat out again to <see cref="Refused"/>.
		/// </summary>
		public Action<Vector2> DrawParcel { get; init; }
		public string Has { get; init; } = "";
		public DarkScene Refused { get; init; }
		private bool Parcel => DrawParcel != null && DarkStory.Is(Has);
		private bool spat;

		/// <summary>How few pulls and trips it takes, and how many floors those go by.</summary>
		public int Moves { get; private set; }

		private TubeNet(string key, Dice dice, Stop[] stops, Vector2[] flaps, Tube[] tubes, int last, int least, int most, int floors, bool drawn, Color glass, Color light, Color edge) : base(key)
		{
			(this.stops, this.flaps, this.tubes, this.last) = (stops, flaps, tubes, last);
			(this.glass, this.light, this.edge) = (glass, light, edge);
			arms = new int[flaps.Length][];
			lever = new int[flaps.Length];
			side = new int[flaps.Length];
			if (!drawn)
			{
				// Handmade: the stems are the first ends given, and both levers are where they are
				for (int i = 0; i < flaps.Length; i++)
					(arms[i], side[i]) = (Ends(i).ToArray(), i == 0 ? -1 : 1);
				start = 0;
				return;
			}
			for (int go = 0; go < 4000; go++)
			{
				start = 0;
				for (int i = 0; i < flaps.Length; i++)
				{
					arms[i] = dice.Shuffle(Ends(i)).ToArray();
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
				// The first trip goes somewhere, and that isn't the way on
				if (Trip(0, start) is int to && (to == last || to == 0))
					continue;
				Moves = way.Count;
				return;
			}
			throw new InvalidOperationException($"no tubes for {key}");
		}

		/// <summary>Three floors and one flap: a chest, and the way on.</summary>
		public static TubeNet Small(string key, Dice dice, Stop from, Stop chest, Stop on, Vector2 flap, Color glass, Color light, Color edge) =>
			new(key, dice, new[] { from, chest, on }, new[] { flap }, new[] { Pipe(0, from, 3, flap, true), Pipe(1, chest, 3, flap, false), Pipe(2, on, 3, flap, true) }, 2, 2, 5, 1, true, glass, light, edge);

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
			}, 4, 5, 9, 3, true, glass, light, edge);

		/// <summary>
		/// One floor, with both levers on it, and a loop: what goes in has to be let into the loop, turned round in there by
		/// its flap, and let out the other way by the first one. That can't be set beforehand.
		/// </summary>
		public static TubeNet Loop(string key, Stop from, Vector2 flap, Vector2 loop, Vector2[] away, Vector2[] round, Color glass, Color light, Color edge, string has, DarkScene refused, Action<Vector2> parcel) =>
			new(key, null, new[] { from, new Stop(away[^1].X, away[^1].Y + 21f) }, new[] { flap, loop }, new[]
			{
				new Tube(2, 3, new[] { flap, loop }), new Tube(0, 2, new[] { from.Mouth, flap }), new Tube(2, 1, away.Prepend(flap).ToArray()), new Tube(3, 3, round.Prepend(loop).Append(loop).ToArray()),
			}, 1, 0, 0, 0, false, glass, light, edge) { Has = has, Refused = refused, DrawParcel = parcel };

		/// <summary>The ends of tubes that meet in a flap.</summary>
		private IEnumerable<int> Ends(int flap) => Enumerable.Range(0, tubes.Length * 2).Where(e => Node(e) == stops.Length + flap);
		private int Node(int end) => end % 2 == 0 ? tubes[end / 2].A : tubes[end / 2].B;

		/// <summary>Up out of a stop, across, and into a flap from under it or over it.</summary>
		private static Tube Pipe(int stop, Stop s, int flap, Vector2 at, bool under)
		{
			float up = under && s.X != at.X ? s.Edge - 52.5f : s.X == at.X ? at.Y : Math.Min(s.Edge - 52.5f, at.Y);
			return new(stop, flap, new[] { s.Mouth, new Vector2(s.X, up), new Vector2(at.X, up), at }.Distinct().ToArray());
		}

		// ---------------------------------------------------------------- where it goes

		/// <summary>In at a flap by this end: the end it goes out by. The shut one sends it back.</summary>
		private int Onward(int end, int flapsNow)
		{
			int i = Node(end) - stops.Length, open = arms[i][1 + (flapsNow >> i & 1)];
			return end == arms[i][0] ? open : end == open ? arms[i][0] : end;
		}

		private int From(int stop) => Enumerable.Range(0, tubes.Length * 2).First(e => Node(e) == stop);

		/// <summary>Getting in at a stop with the flaps like this: where they come out.</summary>
		private int Trip(int from, int flapsNow)
		{
			int end = From(from) ^ 1;
			while (Node(end) >= stops.Length)
				end = Onward(end, flapsNow) ^ 1;
			return Node(end);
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
				int to = Trip(k.at, k.flaps);
				if (came.TryAdd((to, k.flaps), (k, -1)))
					next.Enqueue((to, k.flaps));
			}
			return null;
		}

		// ---------------------------------------------------------------- playing it

		private Vector2 Handle(int flap) => new(stops[lever[flap]].X + side[flap] * 28.5f, stops[lever[flap]].Edge);
		private static RectangleF Reach(float x, float edge) => new(x - 12f, edge - 11f, 24f, 14f);

		public override void Enter()
		{
			inside = -1;
			pulledFor = 0;
			spat = false;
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
			if (inside >= 0 && !Parcel)
				return false;
			for (int i = 0; i < flaps.Length; i++)
				if (Reach(Handle(i).X, Handle(i).Y).Touches(reach) && Math.Abs(feet.X - Handle(i).X) < 15f)
				{
					now ^= 1 << i;
					(pulled, pulledFor) = (i, 20);
					Noise("noise", Terraria.ID.SoundID.MenuTick);
					return true;
				}
			for (int i = 0; i < stops.Length && inside < 0 && !(Solved && DrawParcel != null); i++)
				if (Reach(stops[i].X, stops[i].Edge).Touches(reach) && Math.Abs(feet.X - stops[i].X) < 15f)
				{
					inside = From(i);
					along = 0f;
					Noise("noise", Terraria.ID.SoundID.Item8);
					return true;
				}
			return false;
		}

		/// <summary>A tick further in the tubes: where it is now. Asks each flap when it gets there. -1 or the stop it's come out at.</summary>
		private int Move(float speed, out Vector2 at)
		{
			along += speed;
			while (true)
			{
				Vector2[] p = tubes[inside / 2].Path;
				if (inside % 2 == 1)
					p = p.Reverse().ToArray();
				float left = along, all = 0f;
				for (int i = 0; i + 1 < p.Length; all += Vector2.Distance(p[i], p[i + 1]), i++)
				{
					float d = Vector2.Distance(p[i], p[i + 1]);
					if (left >= 0f && left < d)
					{
						at = Vector2.Lerp(p[i], p[i + 1], left / d);
						return -1;
					}
					left -= d;
				}
				at = p[^1];
				int end = inside ^ 1;
				if (Node(end) < stops.Length)
				{
					inside = -1;
					return Node(end);
				}
				along -= all;
				int on = Onward(end, now);
				if (on == end || spat)
				{
					on = end;
					Noise("error", Terraria.ID.SoundID.MenuClose);
				}
				inside = on;
			}
		}

		private Vector2 parcelAt;

		public override bool Holds(ref Vector2 feet, Way? held)
		{
			if (inside < 0 || Parcel)
				return false;
			spat = DrawParcel != null;
			int stop = Move(Speed, out Vector2 at);
			// (By their feet, and it's their middle that's in the tube)
			feet = at + new Vector2(0f, 19f);
			if (stop < 0)
				return true;
			feet = stops[stop].Spot;
			if (spat)
			{
				spat = false;
				DarkStory.Play(Refused);
			}
			else if (stop == last && !Solved)
			{
				Walkways('V');
				Solve();
			}
			return true;
		}

		public override void Update(Vector2 feet, bool moving, Way? held)
		{
			pulledFor = Math.Max(0, pulledFor - 1);
			if (inside >= 0 && Parcel && Move(1.6f, out parcelAt) == last)
				Solve();
		}

		public override IEnumerable<DarkScene> Scenes() => Refused == null ? base.Scenes() : base.Scenes().Append(Refused);

		public override IEnumerable<PuzzleStep> Solution()
		{
			int at = 0;
			if (DrawParcel != null)
			{
				PuzzleStep To(int flap) => PuzzleStep.Walk(new Vector2(Handle(flap).X, Handle(flap).Y + 18f));
				// In themselves, and out again
				yield return PuzzleStep.Walk(stops[0].Spot);
				yield return PuzzleStep.Press(Way.Up);
				while (!Parcel)
					yield return PuzzleStep.Wait(1);
				// It has to get into the loop, so the first flap goes to the tube they're at
				if (arms[0][1 + (now & 1)] != (From(0) ^ 1))
				{
					yield return To(0);
					yield return PuzzleStep.Press(Way.Up);
				}
				yield return PuzzleStep.Walk(stops[0].Spot);
				yield return PuzzleStep.Press(Way.Up);
				yield return To(1);
				while (inside / 2 != 3)
					yield return PuzzleStep.Wait(1);
				yield return PuzzleStep.Press(Way.Up);
				yield return To(0);
				yield return PuzzleStep.Press(Way.Up);
				while (!Solved && inside >= 0)
					yield return PuzzleStep.Wait(1);
				yield break;
			}
			while (at != last)
			{
				(int pull, int to) = Shortest(at)[0];
				yield return PuzzleStep.Walk(pull >= 0 ? new Vector2(Handle(pull).X, Handle(pull).Y + 18f) : stops[at].Spot);
				yield return PuzzleStep.Press(Way.Up);
				while (inside >= 0)
					yield return PuzzleStep.Wait(1);
				at = to;
			}
		}

		// ---------------------------------------------------------------- drawing

		/// <summary>To the nearest of the player's own pixels, which are 1.5 of the map's.</summary>
		private static float Step(float v) => (float)Math.Floor(v / 1.5f + 0.5f) * 1.5f;
		private static void Box(float x0, float y0, float x1, float y1, Color c) =>
			DrDraw.Rect(Step(Math.Min(x0, x1)), Step(Math.Min(y0, y1)), Step(Math.Max(x0, x1)) - Step(Math.Min(x0, x1)), Step(Math.Max(y0, y1)) - Step(Math.Min(y0, y1)), c);

		/// <summary>A straight bit of tube, half this wide.</summary>
		private static void Length(Vector2 a, Vector2 b, float half, Color c) =>
			Box(Math.Min(a.X, b.X) - half, Math.Min(a.Y, b.Y) - half, Math.Max(a.X, b.X) + half, Math.Max(a.Y, b.Y) + half, c);

		public override void Draw(int age)
		{
			foreach ((float half, Color c) in new[] { (10.5f, Ink), (9f, edge), (7.5f, glass) })
				foreach (Tube t in tubes)
					for (int i = 0; i + 1 < t.Path.Length; i++)
						Length(t.Path[i], t.Path[i + 1], half, c);
			foreach (Tube t in tubes)
				for (int i = 0; i + 1 < t.Path.Length; i++)
				{
					Vector2 a = t.Path[i], b = t.Path[i + 1];
					Length(a - new Vector2(4.5f), b - new Vector2(4.5f), 0.75f, light);
				}
			// A brass ring where two lengths meet, so it's plumbing and not a road
			foreach (Tube t in tubes)
				for (int i = 1; i + 1 < t.Path.Length; i++)
				{
					Vector2 at = t.Path[i];
					Box(at.X - 12f, at.Y - 12f, at.X + 12f, at.Y + 12f, Ink);
					Box(at.X - 10.5f, at.Y - 10.5f, at.X + 10.5f, at.Y + 10.5f, edge);
					Box(at.X - 7.5f, at.Y - 7.5f, at.X + 7.5f, at.Y + 7.5f, glass);
					Box(at.X - 10.5f, at.Y - 10.5f, at.X + 10.5f, at.Y - 9f, light);
				}
			for (int i = 0; i < flaps.Length; i++)
			{
				Vector2 f = flaps[i];
				Box(f.X - 16.5f, f.Y - 13.5f, f.X + 16.5f, f.Y + 13.5f, Ink);
				Box(f.X - 13.5f, f.Y - 16.5f, f.X + 13.5f, f.Y + 16.5f, Ink);
				Box(f.X - 15f, f.Y - 12f, f.X + 15f, f.Y + 12f, edge);
				Box(f.X - 12f, f.Y - 15f, f.X + 12f, f.Y + 15f, edge);
				for (int k = 0; k < 3; k++)
				{
					Vector2 to = Out(i, arms[i][k]);
					bool open = k == 0 || k == 1 + (now >> i & 1);
					if (open)
						Length(f, f + to * 9f, 4.5f, light);
					else
						Box(f.X + to.X * 12f - (to.X != 0f ? 1.5f : 9f), f.Y + to.Y * 12f - (to.Y != 0f ? 1.5f : 9f), f.X + to.X * 12f + (to.X != 0f ? 1.5f : 9f), f.Y + to.Y * 12f + (to.Y != 0f ? 1.5f : 9f), Shut);
				}
				Pips(f.X, f.Y, i + 1, Ink);
			}
			foreach (Stop s in DrawParcel == null ? stops : stops.Take(1))
			{
				// Its foot, a bell with a hole to climb into
				Box(s.X - 12f, s.Edge - 43.5f, s.X + 12f, s.Edge - 30f, Ink);
				Box(s.X - 10.5f, s.Edge - 42f, s.X + 10.5f, s.Edge - 30f, edge);
				Box(s.X - 15f, s.Edge - 36f, s.X + 15f, s.Edge + 6f, Ink);
				Box(s.X - 13.5f, s.Edge - 34.5f, s.X + 13.5f, s.Edge + 4.5f, edge);
				Box(s.X - 16.5f, s.Edge, s.X + 16.5f, s.Edge + 7.5f, Ink);
				Box(s.X - 15f, s.Edge + 1.5f, s.X + 15f, s.Edge + 6f, light);
				Box(s.X - 9f, s.Edge - 28.5f, s.X + 9f, s.Edge + 1.5f, Ink);
				Box(s.X - 7.5f, s.Edge - 30f, s.X + 7.5f, s.Edge - 28.5f, Ink);
				Box(s.X - 12f, s.Edge - 34.5f, s.X + 12f, s.Edge - 33f, light);
			}
			for (int i = 0; i < flaps.Length; i++)
			{
				Vector2 h = Handle(i);
				bool up = (now >> i & 1) == 0;
				float tip = h.X + (up ? -7.5f : 7.5f);
				for (int k = 0; k <= 6; k++)
					Box(MathHelper.Lerp(h.X, tip, k / 6f) - 1.5f, h.Y - 12f - k * 2f, MathHelper.Lerp(h.X, tip, k / 6f) + 1.5f, h.Y - 9f - k * 2f, light);
				Box(tip - 4.5f, h.Y - 28.5f, tip + 4.5f, h.Y - 21f, Ink);
				Box(tip - 3f, h.Y - 27f, tip + 3f, h.Y - 22.5f, pulled == i && pulledFor > 0 ? light : Shut);
				Box(h.X - 9f, h.Y - 12f, h.X + 9f, h.Y + 7.5f, Ink);
				Box(h.X - 7.5f, h.Y - 10.5f, h.X + 7.5f, h.Y + 6f, edge);
				Box(h.X - 7.5f, h.Y - 10.5f, h.X + 7.5f, h.Y - 9f, light);
				Pips(h.X, h.Y - 1.5f, i + 1, Ink);
			}
		}

		/// <summary>Which way a tube leaves a flap.</summary>
		private Vector2 Out(int flap, int end)
		{
			Vector2[] p = tubes[end / 2].Path;
			Vector2 next = end % 2 == 0 ? p[1] : p[^2];
			return Vector2.Normalize(next - flaps[flap]);
		}

		private static void Pips(float x, float y, int n, Color c)
		{
			for (int i = 0; i < n; i++)
				Box(x - n * 2.25f + i * 4.5f + 0.75f, y - 1.5f, x - n * 2.25f + i * 4.5f + 3.75f, y + 1.5f, c);
		}

		public override void DrawOver(Vector2 player, int age)
		{
			if (inside < 0)
				return;
			if (Parcel)
			{
				DrawParcel(parcelAt);
				return;
			}
			// The can they're in: two ends and the shine on the glass between
			float x = Step(player.X), y = Step(player.Y) - 19.5f;
			Box(x - 12f, y - 24f, x + 12f, y - 16.5f, Ink);
			Box(x - 10.5f, y - 22.5f, x + 10.5f, y - 18f, light);
			Box(x - 12f, y + 16.5f, x + 12f, y + 24f, Ink);
			Box(x - 10.5f, y + 18f, x + 10.5f, y + 22.5f, light);
			Box(x - 9f, y - 13.5f, x - 7.5f, y + 12f, light * 0.7f);
		}
	}
}
