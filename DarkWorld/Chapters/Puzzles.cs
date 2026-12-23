using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Way = MercyMode.DarkWorld.DarkWalk.Way;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>A gadget that thinks in a <see cref="ChapterMap"/>'s tiles.</summary>
	public abstract class TileGadget : DarkGadget
	{
		protected const int T = DarkMap.Tile;
		protected static readonly Way[] Ways = { Way.Left, Way.Right, Way.Up, Way.Down };

		protected TileGadget(string key) : base(key) { }

		protected ChapterMap Room => (ChapterMap)Map;

		public static Point Dir(Way w) => w switch { Way.Left => new(-1, 0), Way.Right => new(1, 0), Way.Up => new(0, -1), _ => new(0, 1) };
		public static Way Back(Way w) => w switch { Way.Left => Way.Right, Way.Right => Way.Left, Way.Up => Way.Down, _ => Way.Up };
		/// <summary>The tile somebody's feet are on.</summary>
		public static Point Under(Vector2 feet) => new((int)Math.Floor(feet.X / T), (int)Math.Floor((feet.Y - DarkWalk.BoxH / 2f) / T));
		public static Vector2 Middle(Point p) => ChapterMap.Middle(p);
		protected static RectangleF Square(Point p, float inset = 0f) => new(p.X * T + inset, p.Y * T + inset, T - inset * 2f, T - inset * 2f);

		/// <summary>Whether there's floor there that nothing's standing on, but for what gadgets have put there.</summary>
		protected bool Bare(Point p) => p.X >= 0 && p.Y >= 0 && p.X < Room.Width && p.Y < Room.Height && !char.IsDigit(Room.At(p.X, p.Y)) && !Room.Fixed(Square(p, 1f));

		protected static void Noise(string sound, Terraria.Audio.SoundStyle other) => DarkFountain.Sound(sound, other, Main.LocalPlayer.Center);
	}

	/// <summary>
	/// Things to push about: a tile at a time by walking into them, or (<see cref="Slides"/>) until something stops them.
	/// Solved when it's how <see cref="Goal"/> wants it; without one, when something stands on every mark.
	/// </summary>
	public class PushPuzzle : TileGadget
	{
		public readonly Point[] Start, Marks;
		public Point[] Now { get; private set; }
		/// <summary>They go on until they hit something.</summary>
		public bool Slides;
		/// <summary>Falls in: it's floor from then on. By letter of the map; '\0' for none.</summary>
		public char Pit = '\0';
		/// <summary>The player counts as one of them (<see cref="Marks"/>).</summary>
		public bool PlayerCounts;
		/// <summary>How it has to be: where the blocks are, and the player.</summary>
		public Func<Point[], Point, bool> Goal;
		/// <summary>Draws block number n by the middle of its foot.</summary>
		public Action<int, Vector2> DrawBlock;
		public Action<int, Point, bool> DrawMark;

		private int moving = -1, along, push;
		private Point from, to;
		private bool falling;
		private const int Lean = 9;

		public PushPuzzle(string key, IEnumerable<Point> blocks, IEnumerable<Point> marks) : base(key)
		{
			Start = blocks.ToArray();
			Marks = marks.ToArray();
			Now = (Point[])Start.Clone();
		}

		public override void Enter()
		{
			moving = -1;
			push = 0;
			if (!Solved)
				Now = (Point[])Start.Clone();
		}

		private static readonly Point Gone = new(-1, -1);
		private bool Met(Point[] blocks, Point player) => Goal?.Invoke(blocks, player) ?? Marks.All(m => blocks.Contains(m) || PlayerCounts && player == m);

		private Vector2 Foot(int i)
		{
			Vector2 a = Middle(Now[i]) + new Vector2(0f, 1f);
			return i != moving ? a : Vector2.Lerp(Middle(from), Middle(to), Math.Min(1f, along / (float)Ticks)) + new Vector2(0f, 1f);
		}

		private int Ticks => 11 * Math.Max(1, (Math.Abs(to.X - from.X) + Math.Abs(to.Y - from.Y)) / (Slides ? 2 : 1));

		/// <summary>Where a block pushed a way comes to rest; itself if it won't go.</summary>
		private Point Slide(Point[] blocks, Point b, Way w, out bool fell)
		{
			Point d = Dir(w), at = b;
			fell = false;
			while (true)
			{
				Point next = at + d;
				if (blocks.Contains(next))
					return at;
				if (Pit != '\0' && Room.At(next.X, next.Y) == Pit)
				{
					fell = true;
					return next;
				}
				if (!Bare(next))
					return at;
				at = next;
				if (!Slides)
					return at;
			}
		}

		public override void Update(Vector2 feet, bool walking, Way? held)
		{
			if (moving >= 0)
			{
				if (++along < Ticks)
					return;
				if (falling)
				{
					Room.Change(to.X, to.Y, '.');
					Now[moving] = Gone;
					Noise("wing", SoundID.Dig);
				}
				moving = -1;
			}
			if (Solved)
				return;
			if (Met(Now, Under(feet)))
			{
				Solve();
				return;
			}
			int hit = -1;
			if (held is Way w)
			{
				Point d = Dir(w);
				RectangleF box = DarkWorldSystem.Box(feet), ahead = new(box.X + d.X * 2f, box.Y + d.Y * 2f, box.W, box.H);
				for (int i = 0; i < Now.Length && hit < 0; i++)
				{
					Vector2 off = Middle(Now[i]) - feet;
					if (Now[i] != Gone && Body(i).Touches(ahead) && Math.Abs(d.X != 0 ? off.Y : off.X) < 11f && off.X * d.X + off.Y * d.Y > 0f)
						hit = i;
				}
				if (hit >= 0 && ++push >= Lean)
				{
					push = 0;
					Point rest = Slide(Now, Now[hit], w, out bool fell);
					if (rest != Now[hit])
					{
						(moving, from, to, along, falling) = (hit, Now[hit], rest, 0, fell);
						Now[hit] = rest;
						Noise("noise", SoundID.Dig);
					}
				}
			}
			if (hit < 0)
				push = 0;
		}

		private RectangleF Body(int i)
		{
			Vector2 f = Foot(i);
			return new RectangleF(f.X - 8.5f, f.Y - 14.5f, 17f, 15f);
		}

		public override bool Blocks(RectangleF r)
		{
			if (DarkStory.AllOpen)
				return false;
			for (int i = 0; i < Now.Length; i++)
				if (Now[i] != Gone && Body(i).Touches(r))
					return true;
			return false;
		}

		public override void Draw(int age)
		{
			for (int i = 0; i < Marks.Length; i++)
				DrawMark?.Invoke(i, Marks[i], Now.Contains(Marks[i]) || PlayerCounts && Under(DarkWorldSystem.Pos) == Marks[i]);
			for (int i = 0; i < Now.Length; i++)
				if (Now[i] != Gone)
				{
					int n = i;
					Vector2 f = Foot(i);
					Map.Actors.Add((f.Y, () => DrawBlock?.Invoke(n, f)));
				}
		}

		// ---------------------------------------------------------------- working it out

		/// <summary>The fewest pushes that solve it from where the player comes in, or null: which block, and which way.</summary>
		public List<(int block, Way way)> Solve(Point player, Point[] blocks = null, int most = 60000)
		{
			blocks ??= Start;
			var seen = new Dictionary<string, (string from, int block, Way way)>();
			var next = new Queue<(Point[] blocks, Point player, HashSet<Point> filled)>();
			string Name(Point[] b, HashSet<Point> f, HashSet<Point> reach) =>
				string.Join(";", (Goal == null ? b.OrderBy(p => p.X * 999 + p.Y) : b.AsEnumerable()).Select(p => p.X + "," + p.Y)) + "/" + reach.Min(p => p.Y * 999 + p.X) + "/" + f.Count;
			HashSet<Point> Reach(Point[] b, Point p, HashSet<Point> filled)
			{
				var got = new HashSet<Point> { p };
				var todo = new Queue<Point>();
				todo.Enqueue(p);
				while (todo.TryDequeue(out Point at))
					foreach (Way w in Ways)
					{
						Point n = at + Dir(w);
						if (!b.Contains(n) && (Bare(n) || filled.Contains(n)) && got.Add(n))
							todo.Enqueue(n);
					}
				return got;
			}
			bool Over(Point[] b, HashSet<Point> reach) => Goal == null && !PlayerCounts ? Met(b, Gone) : reach.Any(p => Met(b, p));
			var none = new HashSet<Point>();
			var first = Reach(blocks, player, none);
			if (Over(blocks, first))
				return new();
			seen[Name(blocks, none, first)] = (null, 0, default);
			next.Enqueue((blocks, player, none));
			while (next.TryDequeue(out var now) && seen.Count < most)
			{
				var reach = Reach(now.blocks, now.player, now.filled);
				string name = Name(now.blocks, now.filled, reach);
				for (int i = 0; i < now.blocks.Length; i++)
					foreach (Way w in Ways)
					{
						Point b = now.blocks[i];
						if (b == Gone || !reach.Contains(b - Dir(w)))
							continue;
						Point rest = Slide(now.blocks, b, w, out bool fell);
						if (rest == b || fell && now.filled.Contains(rest))
							continue;
						var moved = (Point[])now.blocks.Clone();
						moved[i] = fell ? Gone : rest;
						var filled = now.filled;
						if (fell)
							filled = new(filled) { rest };
						var r = Reach(moved, b - Dir(w), filled);
						string key = Name(moved, filled, r);
						if (!seen.TryAdd(key, (name, i, w)))
							continue;
						if (Over(moved, r))
						{
							var way = new List<(int, Way)>();
							for (string k = key; seen[k].from != null; k = seen[k].from)
								way.Add((seen[k].block, seen[k].way));
							way.Reverse();
							return way;
						}
						next.Enqueue((moved, b - Dir(w), filled));
					}
			}
			return null;
		}

		/// <summary>
		/// Moves the blocks (and, with <paramref name="marks"/>, the marks) about until it takes between so many pushes: tries
		/// places out of <paramref name="spots"/>, and gives the first that fits, or null after a while.
		/// </summary>
		public static PushPuzzle Make(string key, ChapterMap m, Dice dice, Point player, IReadOnlyList<Point> spots, int blocks, int marks, int least, int most, Action<PushPuzzle> set)
		{
			for (int go = 0; go < 400; go++)
			{
				var pick = spots.OrderBy(_ => dice.Float()).Take(blocks + marks).ToArray();
				if (pick.Contains(player))
					continue;
				var p = new PushPuzzle(key, pick.Take(blocks), pick.Skip(blocks)) { Map = m };
				set(p);
				if (p.Solve(player, most: 4000) is { } way && way.Count >= least && way.Count <= most)
					return p;
			}
			return null;
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			while (!Solved)
			{
				var way = Solve(Under(DarkWorldSystem.Pos), Now);
				if (way == null)
					yield break;
				if (way.Count == 0)
				{
					// Everything's in place but them
					Point p = Marks.FirstOrDefault(m => Met(Now, m), Gone);
					if (p == Gone)
						for (int y = 0; y < Room.Height && p == Gone; y++)
							for (int x = 0; x < Room.Width && p == Gone; x++)
								if (Bare(new(x, y)) && !Now.Contains(new(x, y)) && Met(Now, new(x, y)))
									p = new(x, y);
					yield return PuzzleStep.Walk(Middle(p));
					yield return PuzzleStep.Wait(4);
					if (!Solved)
						yield break;
					continue;
				}
				(int b, Way w) = way[0];
				yield return PuzzleStep.Walk(Middle(Now[b] - Dir(w)));
				yield return PuzzleStep.Hold(w, Lean + 8);
				yield return PuzzleStep.Wait(8 * T);
			}
		}
	}

	/// <summary>
	/// Slick floor: they slide on until something stops them, a tile's middle at a time. Turning is only possible standing
	/// still. Not a thing to solve by itself (it's never "done") unless <see cref="To"/> is somewhere to get to.
	/// </summary>
	public class SlickFloor : TileGadget
	{
		private readonly HashSet<Point> ice;
		/// <summary>Getting here solves it, if it isn't null.</summary>
		public Point? To;
		/// <summary>Map pixels a tick.</summary>
		public float Speed = 2.5f;
		/// <summary>Slid into something: the tile in front of them.</summary>
		public Action<Point> Bump;

		private Way? sliding;
		private Vector2 goal;

		public SlickFloor(string key, IEnumerable<Point> tiles) : base(key) => ice = new(tiles);

		public override void Enter() => sliding = null;

		private bool Free(Point p) => Bare(p) && !Room.Blocked(Square(p, 1f));

		private Point Rest(Point p, Way w)
		{
			Point d = Dir(w);
			do
				p += d;
			while (ice.Contains(p) && Free(p + d));
			return p;
		}

		public override bool Holds(ref Vector2 feet, Way? held)
		{
			if (DarkStory.AllOpen)
				return false;
			Point at = Under(feet);
			if (sliding == null)
			{
				if (!ice.Contains(at))
					return false;
				// On it, not moving: the way they came, or the way they push off
				if (held is not Way w)
					return Vector2.Distance(feet, Middle(at)) < 1f;
				if (!Free(at + Dir(w)))
				{
					feet = Middle(at);
					return true;
				}
				sliding = w;
				goal = Middle(Rest(at, w));
			}
			Vector2 d = goal - feet;
			if (d.Length() > Speed)
			{
				// (Into the middle of the lane first)
				Point way = Dir(sliding.Value);
				Vector2 step = new Vector2(way.X, way.Y) * Speed;
				step += way.X != 0 ? new Vector2(0f, Math.Clamp(d.Y, -1.5f, 1.5f)) : new Vector2(Math.Clamp(d.X, -1.5f, 1.5f), 0f);
				feet += step;
				return true;
			}
			feet = goal;
			Point hit = Under(goal) + Dir(sliding.Value);
			sliding = null;
			if (!Free(hit))
				Bump?.Invoke(hit);
			return true;
		}

		public override void Update(Vector2 feet, bool walking, Way? held) => Arrive(feet);

		public override bool Press(RectangleF reach, Vector2 feet) => false;

		private void Arrive(Vector2 feet)
		{
			if (To is Point p && !Solved && Under(feet) == p)
				Solve();
		}

		/// <summary>The fewest slides from one tile to another, or null.</summary>
		public List<Way> Solve(Point from, Point to)
		{
			var came = new Dictionary<Point, (Point, Way)?> { [from] = null };
			var next = new Queue<Point>();
			next.Enqueue(from);
			while (next.TryDequeue(out Point at))
			{
				if (at == to)
				{
					var way = new List<Way>();
					for (Point p = at; came[p] is (Point before, Way w); p = before)
						way.Add(w);
					way.Reverse();
					return way;
				}
				foreach (Way w in Ways)
					if (Free(at + Dir(w)))
					{
						Point rest = Rest(at, w);
						if (came.TryAdd(rest, (at, w)))
							next.Enqueue(rest);
					}
			}
			return null;
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			if (To is not Point end)
				yield break;
			Point at = Under(DarkWorldSystem.Pos);
			foreach (Way w in Solve(at, end) ?? new())
			{
				Point next = at + Dir(w);
				at = Rest(at, w);
				if (!ice.Contains(next))
				{
					yield return PuzzleStep.Line(Middle(next));
					continue;
				}
				for (int i = 0; i < T && sliding == null; i++)
					yield return PuzzleStep.Hold(w, 1);
				for (int i = 0; i < 400 && sliding != null; i++)
					yield return PuzzleStep.Wait(1);
			}
			yield return PuzzleStep.Wait(4);
		}
	}

	/// <summary>
	/// A row (or any set) of things that are on or off: Z on one flips it and the ones beside it. Solved when they're all
	/// <see cref="Want"/>. Started from solved and flipped backwards, so it always comes out.
	/// </summary>
	public class FlipPuzzle : TileGadget
	{
		public readonly Point[] At;
		private readonly bool[] start;
		public bool[] On { get; private set; }
		public bool Want;
		/// <summary>Draws number n by the middle of its foot.</summary>
		public Action<int, Vector2, bool> DrawOne;
		public string Sound = "noise";

		/// <param name="presses">Which to press, in any order, to solve it.</param>
		public FlipPuzzle(string key, IEnumerable<Point> at, bool want, IEnumerable<int> presses) : base(key)
		{
			At = at.ToArray();
			Want = want;
			On = Enumerable.Repeat(want, At.Length).ToArray();
			foreach (int i in presses)
				Flip(i);
			start = (bool[])On.Clone();
		}

		public override void Enter() => On = Solved ? Enumerable.Repeat(Want, At.Length).ToArray() : (bool[])start.Clone();

		private void Flip(int i) => Flip(On, i);
		private void Flip(bool[] on, int i)
		{
			for (int j = 0; j < At.Length; j++)
				if (j == i || Beside(i, j))
					on[j] = !on[j];
		}

		/// <summary>Whether one flips the other: next to it in the list.</summary>
		protected virtual bool Beside(int a, int b) => Math.Abs(a - b) == 1;

		public override bool Blocks(RectangleF r) => At.Any(p => Square(p, 2f).Touches(r));

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			int i = Closest(At, reach, feet);
			if (i < 0)
				return false;
			if (Solved)
				return false;
			Flip(i);
			Noise(Sound, SoundID.MenuTick);
			if (On.All(o => o == Want))
				Solve();
			return true;
		}

		internal static int Closest(Point[] at, RectangleF reach, Vector2 feet)
		{
			int best = -1;
			for (int i = 0; i < at.Length; i++)
				if (Square(at[i]).Touches(reach) && (best < 0 || Vector2.DistanceSquared(Middle(at[i]), feet) < Vector2.DistanceSquared(Middle(at[best]), feet)))
					best = i;
			return best;
		}

		public override void Draw(int age)
		{
			for (int i = 0; i < At.Length; i++)
			{
				int n = i;
				Map.Actors.Add((Middle(At[i]).Y, () => DrawOne?.Invoke(n, Middle(At[n]) + new Vector2(0f, 2f), On[n])));
			}
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			for (int set = 0; set < 1 << At.Length; set++)
			{
				var on = (bool[])On.Clone();
				for (int i = 0; i < At.Length; i++)
					if ((set >> i & 1) != 0)
						Flip(on, i);
				if (!on.All(o => o == Want))
					continue;
				for (int i = 0; i < At.Length; i++)
					if ((set >> i & 1) != 0)
						foreach (PuzzleStep s in GoPress(this, At[i]))
							yield return s;
				yield break;
			}
		}

		/// <summary>From whichever side there's room.</summary>
		internal static IEnumerable<PuzzleStep> GoPress(TileGadget g, Point p)
		{
			// (Rather from where there's room to stand back)
			bool Free(Point at) => !g.Map.Blocked(DarkWorldSystem.Box(Middle(at)));
			foreach (Way w in new[] { Way.Up, Way.Left, Way.Right, Way.Down }.OrderBy(w => Free(p - Dir(w) - Dir(w)) ? 0 : 1))
				if (!g.Map.Blocked(DarkWorldSystem.Box(Middle(p - Dir(w)))))
				{
					yield return PuzzleStep.Walk(Middle(p - Dir(w)));
					yield return PuzzleStep.Press(w);
					yield break;
				}
		}
	}

	/// <summary>
	/// Things to press in an order (<see cref="Order"/> holds their numbers). A wrong one starts it over. With
	/// <see cref="Rest"/>, nothing may be pressed for so many ticks after the last.
	/// </summary>
	public class OrderPuzzle : TileGadget
	{
		public readonly Point[] At;
		public readonly int[] Order;
		public int Rest;
		public int Next { get; private set; }
		public Action<int, Vector2, bool> DrawOne;
		/// <summary>One was pressed: which, and whether it was right.</summary>
		public Action<int, bool> Hit;
		private int still;

		public OrderPuzzle(string key, IEnumerable<Point> at, IEnumerable<int> order) : base(key) => (At, Order) = (at.ToArray(), order.ToArray());

		public override void Enter() => Next = still = 0;
		public override bool Blocks(RectangleF r) => At.Any(p => Square(p, 2f).Touches(r));

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			int i = FlipPuzzle.Closest(At, reach, feet);
			if (i < 0 || Solved)
				return false;
			bool right = Next < Order.Length && Order[Next] == i;
			Hit?.Invoke(i, right);
			still = 0;
			if (!right)
			{
				Next = 0;
				Miss();
			}
			else if (++Next == Order.Length && Rest == 0)
				Solve();
			return true;
		}

		public override void Update(Vector2 feet, bool walking, Way? held)
		{
			if (Rest > 0 && Next == Order.Length && !Solved && ++still >= Rest)
				Solve();
		}

		public override void Draw(int age)
		{
			for (int i = 0; i < At.Length; i++)
			{
				int n = i;
				bool lit = Solved || Order.Take(Next).Contains(i);
				Map.Actors.Add((Middle(At[i]).Y, () => DrawOne?.Invoke(n, Middle(At[n]) + new Vector2(0f, 2f), lit)));
			}
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			foreach (int i in Order)
				foreach (PuzzleStep s in FlipPuzzle.GoPress(this, At[i]))
					yield return s;
			yield return PuzzleStep.Wait(Rest + 4);
		}
	}

	/// <summary>
	/// Tiles that light up in turn, beat after beat: only the lit ones may be stepped on. The wrong one, and they're walked
	/// back to <see cref="Back"/>. Solved on the far side.
	/// </summary>
	public class LightPath : TileGadget
	{
		/// <summary>Which beat of the bar each tile is lit on. Tiles that aren't in here are safe.</summary>
		public readonly Dictionary<Point, int> Beat;
		public readonly Point Home, End;
		/// <summary>Ticks to a beat, beats to a bar, and how many beats a tile stays lit.</summary>
		public int Ticks = 40, Bar = 4, Stays = 2;
		public Action<Point, bool, float> DrawTile;
		private int clock;
		private bool back;

		public LightPath(string key, Dictionary<Point, int> beat, Point back, Point end) : base(key) => (Beat, Home, End) = (beat, back, end);

		public override void Enter() => (clock, back) = (0, false);

		public bool Lit(Point p, int at) => Beat.TryGetValue(p, out int b) && b >= 0 && ((at / Ticks - b) % Bar + Bar) % Bar < Stays;

		public override bool Holds(ref Vector2 feet, Way? held)
		{
			clock++;
			if (!back)
				return false;
			Vector2 d = Middle(Home) - feet;
			if (d.Length() < 3f)
			{
				feet = Middle(Home);
				back = false;
				Miss();
			}
			else
				feet += Vector2.Normalize(d) * 3f;
			return true;
		}

		public override void Update(Vector2 feet, bool walking, Way? held)
		{
			if (Solved)
				return;
			Point at = Under(feet);
			if (at == End)
				Solve();
			// (A moment's grace either side of the beat)
			else if (Beat.ContainsKey(at) && !Lit(at, clock) && !Lit(at, clock + 8) && !Lit(at, Math.Max(0, clock - 8)))
				back = true;
		}

		public override void Draw(int age)
		{
			foreach (Point p in Beat.Keys)
				DrawTile?.Invoke(p, Solved || Lit(p, clock), clock % Ticks / (float)Ticks);
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			// Tile by tile over the lit ones; each is waited for on the one before it
			var came = new Dictionary<Point, Point> { [Home] = Home };
			var next = new Queue<Point>();
			next.Enqueue(Home);
			while (next.TryDequeue(out Point at))
				foreach (Way w in Ways)
				{
					Point n = at + Dir(w);
					if (Bare(n) && (!Beat.TryGetValue(n, out int b) || b >= 0 && (!Beat.TryGetValue(at, out int a) || ((b - a) % Bar + Bar) % Bar is > 0 and var gap && gap <= Stays)) && came.TryAdd(n, at))
						next.Enqueue(n);
				}
			if (!came.ContainsKey(End))
				yield break;
			var way = new List<Point>();
			for (Point p = End; p != Home; p = came[p])
				way.Add(p);
			way.Reverse();
			yield return PuzzleStep.Walk(Middle(Home));
			foreach (Point p in way)
			{
				if (Beat.ContainsKey(p))
					while (!(Lit(p, clock) && !Lit(p, clock - 6)))
						yield return PuzzleStep.Wait(1);
				yield return PuzzleStep.Line(Middle(p));
			}
			yield return PuzzleStep.Wait(3);
		}
	}

	/// <summary>Opens when they've stood still in here for a while. Any key that moves them starts it over.</summary>
	public class StillPuzzle : TileGadget
	{
		public readonly int Ticks;
		/// <summary>How long it's been.</summary>
		public int Still { get; private set; }
		public Action<int> DrawCount;

		public StillPuzzle(string key, int ticks) : base(key) => Ticks = ticks;

		public override void Enter() => Still = 0;

		public override void Update(Vector2 feet, bool walking, Way? held)
		{
			if (Solved)
				return;
			Still = walking || held != null ? 0 : Still + 1;
			if (Still >= Ticks)
				Solve();
		}

		public override void Draw(int age) => DrawCount?.Invoke(Solved ? Ticks : Still);
		public override IEnumerable<PuzzleStep> Solution() => new[] { PuzzleStep.Wait(Ticks + 20) };
	}
}
