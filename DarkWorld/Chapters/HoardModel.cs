using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using Terraria;
using Way = MercyMode.DarkWorld.DarkWalk.Way;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// The crew's scale model of the room it stands in, on a table. It's too good: what's put down in it comes down in the
	/// real room, huge. Things from the tray make bridges over the gaps in the floor; there are fewer of them than gaps, and
	/// more than one table, so the bridge behind has to come along. Or (<see cref="Self"/>) there's nothing left in the tray,
	/// and what gets picked up and put on the other side is the player.
	/// Things only ever move while they stand at a table, so what they walked over to get there is still there: nobody's stuck.
	/// </summary>
	public sealed class ModelTable : TileGadget
	{
		/// <summary>One in the tray, by its picture (and a small one, Mini + that), and what it reaches over: 1 a short gap, 2 a long one too.</summary>
		public sealed record Thing(string Art, int Reach);
		/// <summary>No floor from here to there. In the map it's 'V'.</summary>
		public sealed record Gap(float From, float To, int Needs)
		{
			public float Middle => (From + To) / 2f;
		}

		/// <summary>Map pixels of the room to one of the model.</summary>
		private const float Small = 5f;
		private const float Up = 100f, Tall = 25.5f, Tray = 15f, Rim = 4.5f;
		private const int FallTicks = 20, LiftTicks = 14, FlyTicks = 80;
		/// <summary>Where feet go on a bridge.</summary>
		private const float Path = 195f;

		private static readonly Color Ink = new(26, 20, 40), Black = new(12, 10, 20), Hand = new(240, 200, 150), Penny = new(200, 112, 64);

		private readonly Thing[] things;
		private readonly Gap[] gaps;
		private readonly Vector2[] tables;
		private readonly CoinTop floor;
		private readonly Color tile, wood, light, dark;
		private readonly List<(RoomPiece art, Vector2 feet)> marks = new();
		private readonly RoomPiece[] real, mini;
		private static readonly RoomPiece plank = new("Hoard/Plank") { Single = true };

		/// <summary>There's nothing to put down but them.</summary>
		public bool Self { get; init; }
		/// <summary>Said the first time they lean over it.</summary>
		public DarkScene How { get; init; }

		/// <summary>The gap each thing's over, or -1: it's in the tray.</summary>
		private int[] at;
		/// <summary>The table they're at, or -1; what's between the fingers (the player is one past the things), and where the hand is.</summary>
		private int table = -1, holding = -1, hand;
		/// <summary>There's only the one table, however many places it's used in: where it is, and the crew under it carries it after them.</summary>
		private int place;
		private float stands;
		private bool dents;
		private Way? last;
		private int heldFor;

		/// <summary>What's in the air: which, how long, and whether it goes up, comes down, or goes down past the floor.</summary>
		private enum Move { None, Rise, Fall, Through, Fly, Back }
		private Move move;
		private int moving, ticks, from = -1;
		private Vector2 stood;

		public ModelTable(string key, Thing[] things, Gap[] gaps, Vector2[] tables, CoinTop floor, Color tile, Color wood) : base(key)
		{
			(this.things, this.gaps, this.tables, this.floor, this.tile, this.wood) = (things, gaps, tables, floor, tile, wood);
			light = Color.Lerp(wood, Color.White, 0.35f);
			dark = Color.Lerp(wood, Ink, 0.55f);
			real = things.Select(t => new RoomPiece("Hoard/" + t.Art) { Single = true }).ToArray();
			mini = things.Select(t => new RoomPiece("Hoard/Mini" + t.Art) { Single = true }).ToArray();
			at = things.Select(_ => -1).ToArray();
		}

		/// <summary>Something that stands in the room stands in the model too.</summary>
		public ModelTable Mark(string art, float x, float bottom)
		{
			marks.Add((new RoomPiece("Hoard/Mini" + art) { Single = true }, new Vector2(x, bottom)));
			return this;
		}

		// ---------------------------------------------------------------- where everything is

		private float Wide => Room.PixelW / Small + Rim * 2f;
		/// <summary>The model's top left corner, on table n.</summary>
		private Vector2 Corner(int n) => new(Step((n == place ? stands : tables[n].X) - Room.PixelW / Small / 2f), Step(tables[n].Y - 13.5f - Rim * 2f - Tray - Tall) - (n == place && Carried ? 6f + (Math.Abs(tables[n].X - stands) % 24f < 12f ? 1.5f : 0f) : 0f));
		private bool Carried => Math.Abs(stands - tables[place].X) > 0.1f;
		private Vector2 In(int n, Vector2 room) => Corner(n) + new Vector2(room.X / Small, (room.Y - Up) / Small);
		private Vector2 Slot(int n, int thing) => Corner(n) + new Vector2(16.5f + thing * 30f, Tall + Rim + Tray - 3f);
		/// <summary>In front of it.</summary>
		private Vector2 Before(int n) => new(tables[n].X, tables[n].Y + 21f);

		private int You => things.Length;
		private bool Free(int gap) => Array.IndexOf(at, gap) < 0;

		/// <summary>What the hand can point at now, from the left: things, or with one in it, places. 0 and up are gaps, -1 is where it came from.</summary>
		private List<(float x, int what)> Points()
		{
			var all = new List<(float, int)>();
			if (Self)
			{
				all.Add((stood.X, -1));
				if (holding >= 0)
					all.Add((gaps[^1].To + 60f, 0));
				return all;
			}
			for (int i = 0; i < things.Length; i++)
				if (holding < 0 && at[i] >= 0)
					all.Add((gaps[at[i]].Middle, i));
				else if (holding < 0 || holding == i)
					all.Add(((Slot(table, i).X - Corner(table).X) * Small, holding < 0 ? i : -1));
			if (holding >= 0)
				for (int g = 0; g < gaps.Length; g++)
					all.Add((gaps[g].Middle, g));
			return all.OrderBy(p => p.Item1).ToList();
		}

		// ---------------------------------------------------------------- what happens

		public override void Enter()
		{
			(table, holding, move) = (-1, -1, Move.None);
			(place, stands, dents) = (0, tables[0].X, false);
			over = Room.All('V');
			if (Solved)
				return;
			Array.Fill(at, -1);
			for (int g = 0; g < gaps.Length; g++)
				Floor(g, false);
		}

		private List<Point> over;

		private void Floor(int gap, bool there)
		{
			foreach (Point p in over)
				if (p.X * T >= gaps[gap].From && p.X * T < gaps[gap].To)
					Room.Change(p.X, p.Y, there ? 'V' : '#');
		}

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			if (table >= 0)
			{
				if (move == Move.None)
					Act(feet);
				return true;
			}
			if (Solved)
				return false;
			for (int n = place; n == place && !Carried; n++)
				if (new RectangleF(tables[n].X - Wide / 2f, tables[n].Y - 9f, Wide, 12f).Touches(reach))
				{
					(table, holding, hand, last, heldFor, stood) = (n, -1, 0, Way.Up, 0, feet);
					Noise("select", Terraria.ID.SoundID.MenuTick);
					if (How != null && !DarkStory.Is(How.Sets))
						DarkStory.Play(How);
					return true;
				}
			return false;
		}

		public override bool Blocks(RectangleF r)
		{
			var legs = new RectangleF(tables[place].X - Wide / 2f, tables[place].Y - 21f, Wide, 21f);
			return !Carried && !DarkStory.AllOpen && legs.Touches(r) && !legs.Touches(DarkWorldSystem.Box(DarkWorldSystem.Pos));
		}

		private void Act(Vector2 feet)
		{
			var points = Points();
			hand = Math.Clamp(hand, 0, points.Count - 1);
			int what = points[hand].what;
			if (holding < 0)
			{
				holding = Self ? You : what;
				Noise("select", Terraria.ID.SoundID.MenuTick);
				if (Self)
					Begin(Move.Rise, You);
				else if (at[what] >= 0)
				{
					Floor(at[what], false);
					from = at[what];
					at[what] = -1;
					Begin(Move.Rise, what);
				}
				int over = Points().FindIndex(p => p.what == (Self || from < 0 ? -1 : from));
				(hand, from) = (Math.Max(0, over), -1);
				return;
			}
			if (Self)
			{
				Begin(what < 0 ? Move.Back : Move.Fly, You);
				return;
			}
			if (what >= 0 && !Free(what))
			{
				Noise("error", Terraria.ID.SoundID.MenuClose);
				return;
			}
			int thing = holding;
			holding = -1;
			if (what >= 0)
			{
				at[thing] = what;
				Begin(things[thing].Reach >= gaps[what].Needs ? Move.Fall : Move.Through, thing);
			}
			hand = Math.Max(0, Points().FindIndex(p => p.what == thing));
			Noise("noise", Terraria.ID.SoundID.MenuTick);
		}

		private void Begin(Move what, int which) => (move, moving, ticks) = (what, which, 0);

		public override bool Holds(ref Vector2 feet, Way? held)
		{
			if (table < 0)
				return false;
			if (move != Move.None)
			{
				InTheAir(ref feet);
				last = held;
				return true;
			}
			bool tap = held != null && held != last;
			heldFor = held == last ? heldFor + 1 : 0;
			last = held;
			if (Self && holding == You)
				feet = Hanging(0f);
			if (!tap && !(heldFor > 18 && heldFor % 8 == 0))
				return true;
			if (held is Way.Left or Way.Right)
			{
				int to = Math.Clamp(hand + (held == Way.Left ? -1 : 1), 0, Points().Count - 1);
				if (to != hand)
					Noise("noise", Terraria.ID.SoundID.MenuTick);
				hand = to;
			}
			else if (held == Way.Down && tap && !(Self && holding >= 0))
				(table, holding) = (-1, -1);
			return true;
		}

		/// <summary>Where they hang, between two fingers nobody can see, this far on their way over.</summary>
		private Vector2 Hanging(float way) => Vector2.Lerp(stood, new Vector2(gaps[^1].To + 60f, Path), way) - new Vector2(0f, 42f + 12f * (float)Math.Sin(way * MathHelper.Pi));

		private void InTheAir(ref Vector2 feet)
		{
			ticks++;
			switch (move)
			{
				case Move.Rise when moving == You:
					feet = Vector2.Lerp(stood, Hanging(0f), Math.Min(1f, ticks / 20f));
					if (ticks >= 20)
						move = Move.None;
					break;
				case Move.Rise when ticks >= LiftTicks:
					move = Move.None;
					break;
				case Move.Fall when ticks >= FallTicks:
					Noise("impact", Terraria.ID.SoundID.Item14 with { Volume = 0.5f });
					Floor(at[moving], true);
					move = Move.None;
					break;
				case Move.Through when ticks >= FallTicks * 2:
					at[moving] = -1;
					move = Move.None;
					hand = Math.Max(0, Points().FindIndex(p => p.what == moving));
					Miss();
					break;
				case Move.Back:
					feet = Vector2.Lerp(Hanging(0f), stood, Math.Min(1f, ticks / 10f));
					if (ticks >= 10)
						(move, table, holding) = (Move.None, -1, -1);
					break;
				case Move.Fly:
				{
					Vector2 there = new(gaps[^1].To + 60f, Path);
					feet = ticks < FlyTicks ? Hanging((float)(1 - Math.Cos(ticks * Math.PI / FlyTicks)) / 2f) : Vector2.Lerp(Hanging(1f), there, Math.Min(1f, (ticks - FlyTicks) / 10f));
					if (ticks < FlyTicks + 10)
						break;
					feet = there;
					(move, table, holding) = (Move.None, -1, -1);
					Noise("impact", Terraria.ID.SoundID.Item14 with { Volume = 0.5f });
					Across();
					break;
				}
			}
		}

		public override void Update(Vector2 feet, bool moving, Way? held)
		{
			if (!Solved && !Self && feet.X > gaps[^1].To + 12f)
				Across();
			// Off it goes behind them, once they're nearer to its other place than to this one
			int near = place;
			for (int n = 0; n < tables.Length; n++)
				if (Math.Abs(tables[n].X - feet.X) < Math.Abs(tables[near].X - feet.X) - 30f)
					near = n;
			dents |= near != place;
			place = near;
			float d = tables[place].X - stands;
			stands = Math.Abs(d) <= 3f ? tables[place].X : stands + Math.Sign(d) * 3f;
		}

		/// <summary>From now on there's something to walk on everywhere.</summary>
		private void Across()
		{
			for (int g = 0; g < gaps.Length; g++)
				Floor(g, true);
			Solve();
		}

		// ---------------------------------------------------------------- playing it

		/// <summary>What to do from the start: (table, thing, gap or -1), and where to be by then. Null if there's no way over.</summary>
		private static List<(int table, int thing, int gap)> Ways(Thing[] things, Gap[] gaps, int[] islands)
		{
			var first = (you: 0, at: string.Join(",", things.Select(_ => -1)));
			var came = new Dictionary<(int you, string at), ((int, string) from, (int, int, int)? did)> { [first] = (first, null) };
			var next = new Queue<(int you, string at)>();
			next.Enqueue(first);
			while (next.TryDequeue(out var now))
			{
				if (now.you == gaps.Length)
				{
					var did = new List<(int, int, int)>();
					for (var k = now; k != first; k = came[k].from)
						if (came[k].did is { } one)
							did.Add(one);
					did.Reverse();
					return did;
				}
				int[] over = now.at.Split(',').Select(int.Parse).ToArray();
				void Try(int you, int[] to, (int, int, int)? did)
				{
					var k = (you, string.Join(",", to));
					if (came.TryAdd(k, (now, did)))
						next.Enqueue(k);
				}
				bool Bridge(int g) => g >= 0 && g < gaps.Length && Array.IndexOf(over, g) >= 0;
				if (Bridge(now.you))
					Try(now.you + 1, over, null);
				if (Bridge(now.you - 1))
					Try(now.you - 1, over, null);
				int table = Array.IndexOf(islands, now.you);
				for (int i = 0; table >= 0 && i < things.Length; i++)
					for (int g = -1; g < gaps.Length; g++)
						if (g != over[i] && (g < 0 || Array.IndexOf(over, g) < 0 && things[i].Reach >= gaps[g].Needs))
						{
							var to = (int[])over.Clone();
							to[i] = g;
							Try(now.you, to, (table, i, g));
						}
			}
			return null;
		}

		/// <summary>How many times something has to be put somewhere, at least; -1 if it can't be done.</summary>
		public static int Fewest(Thing[] things, Gap[] gaps, int[] islands) => Ways(things, gaps, islands)?.Count ?? -1;

		private int[] Islands() => tables.Select(t => gaps.Count(g => g.To <= t.X)).ToArray();

		private IEnumerable<PuzzleStep> Point(int what)
		{
			while (true)
			{
				int to = Points().FindIndex(p => p.what == what);
				if (to == hand || to < 0)
					yield break;
				yield return PuzzleStep.Hold(to < hand ? Way.Left : Way.Right, 3);
				yield return PuzzleStep.Wait(3);
			}
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			if (Solved)
				yield break;
			if (Self)
			{
				yield return PuzzleStep.Walk(Before(0));
				yield return PuzzleStep.Press(Way.Up);
				yield return PuzzleStep.Press(Way.Up);
				while (move != Move.None)
					yield return PuzzleStep.Wait(1);
				foreach (PuzzleStep s in Point(0))
					yield return s;
				yield return PuzzleStep.Press(Way.Up);
				while (!Solved)
					yield return PuzzleStep.Wait(1);
				yield break;
			}
			foreach ((int n, int thing, int gap) in Ways(things, gaps, Islands()))
			{
				if (table != n)
				{
					if (table >= 0)
						yield return PuzzleStep.Hold(Way.Down, 4);
					yield return PuzzleStep.Walk(Before(n));
					while (place != n || Carried)
						yield return PuzzleStep.Wait(1);
					yield return PuzzleStep.Press(Way.Up);
				}
				foreach (PuzzleStep s in Point(thing))
					yield return s;
				yield return PuzzleStep.Press(Way.Up);
				while (move != Move.None)
					yield return PuzzleStep.Wait(1);
				foreach (PuzzleStep s in Point(gap))
					yield return s;
				yield return PuzzleStep.Press(Way.Up);
				while (move != Move.None)
					yield return PuzzleStep.Wait(1);
			}
			yield return PuzzleStep.Hold(Way.Down, 4);
			yield return PuzzleStep.Walk(new Vector2(gaps[^1].To + 30f, Path));
		}

		public override IEnumerable<DarkScene> Scenes() => How == null ? base.Scenes() : base.Scenes().Append(How);

		// ---------------------------------------------------------------- drawing

		private static float Step(float v) => (float)Math.Floor(v / 1.5f + 0.5f) * 1.5f;
		private static Vector2 Step(Vector2 v) => new(Step(v.X), Step(v.Y));
		private static void Box(float x, float y, float w, float h, Color c) => DrDraw.Rect(Step(x), Step(y), w, h, c);

		public override void Draw(int age)
		{
			for (int g = 0; g < gaps.Length; g++)
			{
				var foot = new Vector2(Step(gaps[g].Middle), 204f);
				int thing = Array.IndexOf(at, g);
				if (thing < 0)
				{
					// (The crew's been and put a board there)
					if (Solved)
						plank.Draw(foot, false);
					continue;
				}
				float up = move == Move.None || moving != thing ? 0f : move == Move.Fall ? 210f * (1f - (float)Math.Pow(ticks / (float)FallTicks, 2))
					: move == Move.Through ? ticks < FallTicks ? 210f * (1f - ticks / (float)FallTicks) : -(ticks - FallTicks) * (ticks - FallTicks) * 0.7f : 0f;
				real[thing].Draw(foot - new Vector2(0f, Step(up)), false);
			}
			if (Self && holding == You)
				DrDraw.Rect(Step(DarkWorldSystem.Feet.X) - 9f, Step(stood.Y) - 1.5f, 18f, 3f, Ink * 0.4f);
			// Where it was there are four dents in the floor
			for (int n = 0; n < tables.Length; n++)
				if (n != place && dents)
					foreach (float x in new[] { -Wide / 2f + 3f, Wide / 2f - 10.5f })
						for (int k = 0; k < 2; k++)
							Box(tables[n].X + x, tables[n].Y - 3f - k * 12f, 7.5f, 3f, Color.Lerp(tile, Ink, 0.22f));
			Room.Actors.Add((tables[place].Y, () => DrawTable(place, age)));
		}

		private void DrawTable(int n, int age)
		{
			Vector2 c = Corner(n);
			float w = Wide, left = c.X - Rim, top = c.Y - Rim, deep = Tall + Tray + Rim * 2f;
			if (Carried)
				for (int i = 0; i < 4; i++)
				{
					// (Whoever's under it: only their feet show)
					float x = left + w * (i + 0.5f) / 4f;
					bool up = ((int)(stands / 9f) + i) % 2 == 0;
					Box(x - 9f, top + deep + 3f, 18f, 12f, Ink);
					Box(x - 7.5f, top + deep + 3f, 15f, 10.5f, Penny);
					Box(x - 6f, top + deep + 13.5f, 4.5f, up ? 3f : 6f, Ink);
					Box(x + 3f, top + deep + 13.5f, 4.5f, up ? 6f : 3f, Ink);
				}
			// Four legs, a top with a rim, and the black there is round everything
			foreach (float x in new[] { left + 3f, left + w - 10.5f })
			{
				Box(x - 1.5f, top + deep, 10.5f, 16.5f, Ink);
				Box(x, top + deep, 7.5f, 13.5f, dark);
			}
			Box(left - 1.5f, top - 1.5f, w + 3f, deep + 10.5f, Ink);
			Box(left, top, w, deep, wood);
			Box(left, top, w, 1.5f, light);
			Box(left, top + deep, w, 7.5f, dark);
			Box(c.X, c.Y, w - Rim * 2f, Tall, Black);
			Box(c.X, c.Y + Tall + 1.5f, w - Rim * 2f, Tray, dark);
			// Its floor: the room's own, a pixel for every five
			for (float y = 0.75f; y < Tall; y += 1.5f)
			{
				float start = -1f;
				for (float x = 0.75f; x < Room.PixelW / Small + 1.5f; x += 1.5f)
				{
					bool on = x < Room.PixelW / Small && floor.On((int)(x * Small), (int)(y * Small + Up));
					if (on && start < 0f)
						start = x;
					else if (!on && start >= 0f)
					{
						DrDraw.Rect(c.X + start - 0.75f, c.Y + y - 0.75f, x - start, 1.5f, tile);
						start = -1f;
					}
				}
			}
			for (int i = 0; i < things.Length; i++)
				if (at[i] >= 0 && !(move == Move.Through && moving == i && ticks > FallTicks))
					mini[i].Draw(Step(In(n, new Vector2(gaps[at[i]].Middle, 204f))), false);
			foreach (var (art, feet) in marks.OrderBy(m => m.feet.Y))
				art.Draw(Step(In(n, feet)), false);
			{
				// (With a table in it)
				Vector2 t = Step(In(n, new Vector2(stands, tables[n].Y)));
				Box(t.X - Wide / Small / 2f, t.Y - 9f, Wide / Small, 7.5f, wood);
				Box(t.X - Wide / Small / 2f + 1.5f, t.Y - 7.5f, Wide / Small - 3f, 3f, Black);
				Box(t.X - Wide / Small / 2f, t.Y - 1.5f, Wide / Small, 1.5f, dark);
			}
			for (int i = 0; i < things.Length; i++)
				if (at[i] < 0 && holding != i)
					mini[i].Draw(Step(Slot(n, i)), false);
			bool here = table == n;
			Vector2 you = Step(In(n, DarkWorldSystem.Feet));
			LittleYou(you.X, you.Y);
			if (!here)
				return;
			var points = Points();
			(float px, int what) = points[Math.Clamp(hand, 0, points.Count - 1)];
			bool tray = !Self && (holding < 0 ? at[what] < 0 : what < 0);
			float hx = Step(c.X + px / Small), hy = Self ? you.Y - 13.5f : tray ? Slot(n, 0).Y - 7.5f : c.Y + (204f - Up) / Small - 7.5f;
			if (holding >= 0 && holding < things.Length)
				mini[holding].Draw(new Vector2(hx, Step(hy) - 3f), false);
			// A finger and a thumb
			float bob = holding >= 0 ? -9f : age / 20 % 2 * -1.5f;
			hy = Step(hy) + bob;
			Box(hx - 6f, hy - 13.5f, 13.5f, 9f, Ink);
			Box(hx - 4.5f, hy - 12f, 10.5f, 6f, Hand);
			Box(hx - 4.5f, hy - 6f, 4.5f, 6f, Ink);
			Box(hx + 1.5f, hy - 6f, 4.5f, 4.5f, Ink);
			Box(hx - 3f, hy - 7.5f, 1.5f, 6f, Hand);
			Box(hx + 3f, hy - 7.5f, 1.5f, 4.5f, Hand);
		}

		/// <summary>Them, seven pixels high.</summary>
		private static void LittleYou(float x, float y)
		{
			Player p = Main.LocalPlayer;
			Box(x - 3f, y - 12f, 6f, 13.5f, Ink);
			Box(x - 1.5f, y - 10.5f, 3f, 3f, p.hairColor);
			Box(x - 1.5f, y - 7.5f, 3f, 1.5f, p.skinColor);
			Box(x - 1.5f, y - 6f, 3f, 3f, p.shirtColor);
			Box(x - 1.5f, y - 3f, 3f, 3f, p.pantsColor);
		}
	}
}
