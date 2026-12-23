using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// The Warehouse: get measured, see what the rule costs, meet the bucket. The queue leads it (the turnstile, aisle nine, the
	/// last one, where everybody has to stand close); being warm or cold is the other thing (the shelf, the cold run).
	/// </summary>
	public sealed partial class ColdStorage
	{
		private const int T = DarkMap.Tile;
		private const string BossDone = "beat:Keepsake|spared:Keepsake";
		private const string Hurt = "beat:Tagsby|beat:Flinka|beat:Drifton|beat:Halfdan";

		private static readonly Dictionary<(ColdSkin.Wall, bool, float), ColdSkin> skins = new();

		private static ColdSkin Skin(bool dark, ColdSkin.Wall wall = ColdSkin.Wall.Panels, float glow = float.MaxValue)
		{
			if (!skins.TryGetValue((wall, dark, glow), out ColdSkin s))
				skins[(wall, dark, glow)] = s = new ColdSkin(wall, dark) { Glow = glow };
			return s;
		}

		private static RoomPiece Big(string name, int width = 0, int deep = 0) => new("Cold/" + name, width, deep);

		/// <summary>Rows of letters, a rectangle at a time.</summary>
		private sealed class Plan
		{
			private readonly char[][] rows;
			public Plan(int w, int h) => rows = Enumerable.Range(0, h).Select(_ => new string('#', w).ToCharArray()).ToArray();

			public Plan Fill(int x, int y, int w, int h, char c = '.')
			{
				for (int j = y; j < y + h; j++)
					for (int i = x; i < x + w; i++)
						rows[j][i] = c;
				return this;
			}

			public Plan Set(int x, int y, char c) => Fill(x, y, 1, 1, c);
			public string[] Rows => rows.Select(r => new string(r)).ToArray();
		}

		public override string[] Maps => new[] { "warehouse", "pond", "staff" };

		public override DarkPlace Build(DarkRecipe r)
		{
			bool dark = PowerCut(r);
			return r.Map switch
			{
				"pond" => new DarkPlace("landing", PondRooms(r, dark)),
				"staff" => new DarkPlace("lockers", StaffRooms(r, dark)),
				_ => new DarkPlace("dock", new DarkMap[]
				{
					Dock(r, dark), Turnstile(r, dark), Racks(r, dark), AisleNine(r, dark), Shelf(r, dark), ColdRun(r, dark), Quiet(dark, "coldrun", "queue", corridor), LastQueue(r, dark),
					Machine(r, dark, '8', "queue", 22, null), Fountain(r, dark),
				}),
			};
		}

		private const string corridor = "* TAGSBY: The corridor's iced shut. You'll have to go through HERS.";

		// ---------------------------------------------------------------- what's lying about

		/// <summary>Something to press Z at, on the wall side of the floor.</summary>
		private static void Look(ChapterMap m, float x, float y, float wide, params DarkScene[] scenes) =>
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(x - wide / 2f, y - 8f, wide, 12f)) { Scenes = scenes });

		private static void Look(ChapterMap m, float x, float y, float wide, string text, string more = "") =>
			m.Things.Add(new DarkThing(ThingKind.Look, new RectangleF(x - wide / 2f, y - 8f, wide, 12f), text, more));

		/// <summary>Frost and icicles on the black, and lamps: never at even distances, and not where something else hangs.</summary>
		private static void Air(ChapterMap m, Dice dice, float floor, float below, params (float from, float to)[] taken)
		{
			for (float x = 20f + dice.Next(50); x < m.PixelW - 20f; x += 60f + dice.Next(90))
			{
				float y = dice.Chance(0.5f) ? below + 14f + dice.Next(22) : 26f + dice.Next(40);
				if (y < floor && taken.Any(t => x > t.from - 10f && x < t.to + 10f))
					continue;
				m.Hang(Big($"Flake{dice.Next(3)}"), x, y);
			}
			for (float x = 60f + dice.Next(80); x < m.PixelW - 60f; x += 130f + dice.Next(120))
				if (!taken.Any(t => x > t.from - 46f && x < t.to + 46f))
					m.Hang(Big($"Icicles{dice.Next(2)}"), x, 30f);
		}

		private static readonly (ObjectFamily family, string art)[] wraps =
		{
			(ObjectFamily.Seat, "Seat"), (ObjectFamily.Table, "Table"), (ObjectFamily.Bed, "Bed"), (ObjectFamily.Clock, "Clock"), (ObjectFamily.Storage, "Chest"), (ObjectFamily.Book, "Books"), (ObjectFamily.Light, "Lamp"),
		};

		/// <summary>The real room's things, in the order they stand up there, and the picture of each in its wrapping.</summary>
		private static List<(RoomObject what, string art)> Wrapped(DarkRecipe r) => r.Objects.Where(o => o.Id > 0 && o.Family is not (ObjectFamily.Door or ObjectFamily.Trap))
			.GroupBy(o => WrapOf(o)).Select(g => (what: g.First(), art: g.Key)).OrderBy(o => o.what.Along).Take(6).ToList();

		private static string WrapOf(RoomObject o) => "Wrap" + (wraps.FirstOrDefault(w => w.family == o.Family).art ?? "Other");

		private static string Label(RoomObject o)
		{
			string name = o.Label.ToUpperInvariant();
			return $"* (NAME: {(name.Length is > 0 and <= 22 ? name : "SOMETHING")}. FROM: UPSTAIRS. FEELS: COLD. GOOD.)";
		}

		// ---------------------------------------------------------------- getting measured

		private static ChapterMap Dock(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/dock");
			var plan = new Plan(24, 12).Fill(3, 5, 16, 1).Fill(3, 6, 17, 2).Fill(3, 8, 18, 2).Fill(10, 10, 2, 1).Fill(10, 11, 2, 1, '1').Set(14, 8, 'P').Set(17, 7, 'A');
			var m = new ChapterMap("dock", Skin(dark), plan.Rows) { LightSize = 0.5f, LightTint = new Color(196, 226, 255) };
			m.Way('1', "turnstile");
			m.Hang(Big("Roller"), 166f, 107f);
			Look(m, 166f, 104f, 70f, "* (DELIVERIES. KNOCK, THEN STEP BACK. FURTHER. THANK YOU.)", "* (You knock, and step back. Nothing gets delivered.)");
			var mine = Wrapped(r);
			// The last of theirs to come in; it's still standing where it was put down
			if (mine.Count > 0)
			{
				var (what, art) = dice.Pick(mine);
				m.Hang(Big(art), 300f, 113f);
				Look(m, 300f, 106f, 40f, Label(what), "* (It's yours. You keep your hands in your pockets.)");
			}
			m.Hang(Big("Lamp"), 60f, 62f);
			m.Stand(Big("Pallet", 64, 14), 84f, 119f, true, "* (Ice blocks, three feet apart. Nearly.)", "");
			m.Stand(Big("Thermometer", 26, 10), 238f, 117f, true, "* (It goes up to TOASTY. Under that somebody has drawn a skull.)", "");
			m.Stand(Big("Conveyor", 126, 16), 128f, 189f, true, "* (HEAVY, it says. You try it.)\n* (You decide to respect it.)", "");
			m.Put('A', new DarkCast { Key = "Tagsby", Kind = Tagsby, When = "!beat:Tagsby&!inside", Scenes = Measured() });
			return m;
		}

		private static DarkScene[] Measured() => new[]
		{
			new DarkScene("* TAGSBY: Did you know penguins huddle? Thousands of us. All touching.", "* TAGSBY: I looked it up. I'd forgotten my own FEET were cold.") { When = "spared:Tagsby" },
			new DarkScene("* TAGSBY: Three feet from everybody, please. MY feet, not yours.") { When = "tagged" },
			new DarkScene("* TAGSBY: You're back! Nobody comes BACK. There's no box for that!", "* TAGSBY: New card. TOUCHES: zero. The old one's framed.")
			{
				When = "been",
				Sets = "tagged", Ask = "* TAGSBY: Will you be touching anyone THIS time?", Yes = "Maybe", No = "No",
				IfYes = new DarkScene("* TAGSBY: MAYBE? I STILL haven't got a box for maybe!") { Fights = true, Sets = "touches+1" },
				IfNo = new DarkScene("* TAGSBY: Lovely. Straight on. Don't lean on anything. Or ANYONE."),
			},
			new DarkScene("* TAGSBY: Halt! Thermometer! Not under the tongue, it's a FLOOR model.", "* TAGSBY: Ninety-eight point SIX? You're not a visitor, you're a STOVE!",
				"* TAGSBY: This is your card. It says TOUCHES. It says zero.", "* TAGSBY: I'd like to frame it.")
			{
				Sets = "tagged", Ask = "* TAGSBY: Will you be touching anyone today?", Yes = "Maybe", No = "No",
				IfYes = new DarkScene("* TAGSBY: MAYBE? There's no box for maybe!") { Fights = true, Sets = "touches+1" },
				IfNo = new DarkScene("* TAGSBY: Lovely. Straight on. Don't lean on anything. Or ANYONE."),
			},
		};

		private static ChapterMap Turnstile(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/turnstile");
			// A row of marks up to the bars; some days it starts further back
			int first = 4 + dice.Next(3), row = 7;
			var marks = new[] { new Point(first, row), new Point(first + 3, row), new Point(first + 6, row) };
			var plan = new Plan(24, 12).Fill(1, 7, 2, 2).Fill(3, 5, 14, 5).Fill(17, 6, 5, 3).Fill(17, 1, 2, 5).Fill(0, 7, 1, 2, '1').Fill(17, 0, 2, 1, '2').Fill(17, 4, 2, 1, 'G').Fill(2, 7, 1, 2, 'e').Set(20, 7, 'A');
			foreach (Point p in marks)
				plan.Set(p.X, p.Y, 'm');
			var m = new ChapterMap("turnstile", Skin(dark), plan.Rows);
			m.Way('1', "dock").Way('2', "racks").Gate("solved:queue", "* (It won't turn. There's a GAP in the queue, it says.)");
			m.Hang(Big("Turnstile"), 306f, 113f).Hang(Big("Sign"), 232f, 74f).Hang(Big("Lamp"), 88f, 70f);
			Look(m, 232f, 104f, 30f, "* (PLEASE QUEUE. NOT LIKE THAT.)", "* (One mark each. It doesn't say who has to be somebody.)");
			m.Hang(Big("Rack" + dice.Next(3)), 150f, 109f);
			Look(m, 150f, 106f, 40f, "* (Left mittens, mostly. They're very well behaved.)");
			Air(m, dice, 100f, 200f, (55f, 200f), (190f, 385f));
			m.Put('A', new DarkCast
			{
				Key = "TagsbyQueue", Kind = Tagsby, When = "!beat:Tagsby",
				Scenes = new[]
				{
					Measured()[0],
					new DarkScene("* TAGSBY: Go on through. One at a time. There's only ONE of you.") { When = "solved:queue" },
					new DarkScene("* TAGSBY: One on each mark. Push them gently. They're PEOPLE.", "* TAGSBY: They're not people. But it's the PRINCIPLE."),
				},
			});
			m.Step('e', null, new DarkScene { When = "!inside", Sets = "inside" });
			var queue = ColdQueue.Make("queue", m, dice, new Point(1, 7), marks, new[] { marks[2] }, Spots(5, 6, 10, 3), 2, 2, 4);
			queue.Done = new DarkScene("* (Everybody's in line. Something clicks.)", "* (Nobody's enjoying it at all.)");
			m.With(queue);
			m.Step('m', null,
				new DarkScene("* TAGSBY: One of you is out of LINE. I'm not saying who.", "* TAGSBY: It's you.") { When = "!solved:queue&!line1&!beat:Tagsby", Sets = "line1" });
			return m;
		}

		private static List<Point> Spots(int x, int y, int w, int h) => Enumerable.Range(y, h).SelectMany(j => Enumerable.Range(x, w).Select(i => new Point(i, j))).ToList();

		// ---------------------------------------------------------------- what the rule costs

		private static ChapterMap Racks(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/racks");
			var mine = Wrapped(r);
			// The bigger the room, the more of it there is to shelve
			int bays = (r.Size < 140 ? 9 : r.Size < 420 ? 11 : 13) + dice.Next(2), gap = 3 + dice.Next(3), empty = gap + 2 + dice.Next(bays - gap - 3);
			const int Wide = 97;
			int cols = (90 + bays * Wide) / T + 4, mid = (66 + gap * Wide + Wide / 2) / T;
			var plan = new Plan(cols, 13).Fill(3, 6, cols - 6, 4).Fill(1, 9, 5, 3).Fill(2, 12, 2, 1, '2').Fill(2, 10, 2, 2);
			plan.Fill(cols - 3, 7, 2, 2).Fill(cols - 1, 7, 1, 2, '3');
			// It widens where somebody might be, and somewhere else for no reason but a drain
			plan.Fill(mid - 3, 10, 7, 1).Fill(Math.Min(cols - 14, mid + 10 + dice.Next(6)), 10, 8, 2).Set(mid, 6, 'E');
			var m = new ChapterMap("racks", Skin(dark), plan.Rows) { Lively = true };
			m.Way('2', "turnstile").Way('3', "aisle");
			var left = new Queue<(RoomObject what, string art)>(mine);
			for (int i = 0; i < bays; i++)
			{
				float x = 112f + i * Wide + dice.Next(5) - 2;
				if (i == gap)
				{
					m.Hang(Big("Lamp"), x - 22f, 66f).Hang(Big("Hook"), x + 25f, 82f + dice.Next(8));
					continue;
				}
				bool bay = i == empty || left.Count > 0 && (bays - i <= left.Count + (i < empty ? 1 : 0) || dice.Chance(0.62f));
				m.Hang(Big((bay ? "Bay" : "Rack") + (i + gap) % 3), x, 128f + dice.Next(3));
				if (i == empty)
					Look(m, x, 124f, 40f, "* (RESERVED. The shelf's empty.)\n* (It's about your size.)", "* (Somebody has dusted it.)");
				else if (bay)
				{
					var (what, art) = left.Dequeue();
					m.Hang(Big(art), x + dice.Next(7) - 3, 119f);
					Look(m, x, 124f, 40f, Label(what), what.Count > 1 ? $"* (There were {what.Count} of these upstairs. This one got the shelf.)" : "* (It's yours, all right. It's just grown up without you.)");
				}
				else if (i % 2 == 0)
					Look(m, x, 124f, 40f, dice.Pick(new[] { "* (Carrots, sorted by whose nose they are.)", "* (Coal. EYES, says the label. Under that: BUTTONS.)", "* (Left mittens. Nobody knows what happens to the right ones.)", "* (Top hats. They all have a name in them.)" }));
			}
			Air(m, dice, 120f, 210f, (0f, m.PixelW));
			m.Put('E', new DarkCast { Key = "Flinka", Kind = Flinka, When = "!beat:Flinka&!nine", Scenes = Fluffy() });
			m.Foes.AddRange(RoomFoes.Pick(r, "cold/racks", 2 + (r.Size > 300 ? 1 : 0), ObjectFamily.Door));
			return m;
		}

		private static DarkScene[] Fluffy() => new[]
		{
			new DarkScene("* FLINKA: You're still solid, I checked, I checked twice!", "* FLINKA: Can I check again?") { When = "spared:Flinka" },
			new DarkScene("* FLINKA: Stay back, I'm warm, I'm so warm, stay there!", "* FLINKA: I hugged somebody once and he went everywhere, just everywhere.", "* FLINKA: So I hug the wall. The wall's fine about it.")
			{
				Ask = "* (She's extremely fluffy.)", Yes = "Hug her", No = "Wave",
				IfYes = new DarkScene("* FLINKA: No no not again, not, wait, you're warm too? Oh no. Oh yes.") { Fights = true, Sets = "touches+1" },
				IfNo = new DarkScene("* FLINKA: A wave! From over there! And I'm waving, look, I'm waving!"),
			},
		};

		private static ChapterMap AisleNine(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/nine");
			var plan = new Plan(44, 13).Fill(1, 7, 9, 2).Fill(10, 5, 15, 6).Fill(26, 7, 17, 2).Fill(31, 6, 7, 5).Fill(0, 7, 1, 2, '3').Fill(43, 7, 1, 2, '5').Fill(4, 6, 2, 1, '4').Fill(25, 7, 1, 2, 'G').Fill(9, 7, 1, 2, 'e').Set(11, 5, 'A').Set(13, 5, 'E');
			// Two of them have been pushed together in the night. Where everybody ought to be is somewhere else
			int hx = 15 + dice.Next(5), hy = 8;
			var pair = new[] { new Point(hx, hy), new Point(hx + 1, hy) };
			var marks = new List<Point>();
			while (marks.Count < 4)
			{
				var p = new Point(dice.Between(12, 22), dice.Between(6, 9));
				if (!pair.Contains(p) && marks.All(q => Math.Abs(p.X - q.X) + Math.Abs(p.Y - q.Y) >= 3))
					marks.Add(p);
				else if (marks.Count > 0 && dice.Chance(0.03f))
					marks.Clear();
			}
			var m = new ChapterMap("aisle", Skin(dark), plan.Rows) { Lively = true };
			m.Way('3', "racks").Way('4', "shelf").Way('5', "coldrun").Gate("solved:nine", "* (Shut, till everybody's three feet from everybody.)");
			m.Hang(Big("Lift"), 104f, 141f).Hang(Big("Heart"), (hx + 1) * T, (hy + 1) * T + 10f);
			m.Hang(Big("Worn"), 330f + dice.Next(30), 82f).Hang(Big("Rack" + dice.Next(3)), 176f, 146f);
			for (int i = 0; i < 3; i++)
				m.Hang(Big("Rack" + (dice.Next(2) + i) % 3), 575f + i * 95f + dice.Next(6), 146f - (i == 1 ? 14f : 0f));
			Look(m, 345f, 104f, 30f, "* (AISLE NINE. ICE, SINGLE.)", "* (If it goes wrong, walk out and in again. Everybody does.)");
			Look(m, 670f, 122f, 60f, "* (Snow, neatly bagged. Somebody has written ARMS on one.)");
			Air(m, dice, 100f, 225f, (60f, 230f), (300f, 400f), (520f, 830f));
			m.Put('A', new DarkCast { Key = "TagsbyNine", Kind = Tagsby, When = "!beat:Tagsby", Facing = 1, Scenes = new[]
			{
				new DarkScene("* TAGSBY: Beautiful. I could look at that gap ALL day.") { When = "solved:nine" },
				new DarkScene("* TAGSBY: Three feet! One on EACH mark! And one of them's you!"),
			} });
			m.Put('E', new DarkCast { Key = "FlinkaNine", Kind = Flinka, When = "spared:Flinka", Scenes = new[]
			{
				new DarkScene("* FLINKA: They were touching, they were, and nothing happened!", "* FLINKA: They're ice, I know they're ice, but still.") { When = "solved:nine" },
				Fluffy()[0],
			} });
			m.Step('e', null,
				new DarkScene("* TAGSBY: Someone's been putting these two together at NIGHT.", "* FLINKA: Maybe they like it.", "* TAGSBY: They're ICE, Flinka.", "* FLINKA: So's everybody.") { When = "!nine&!beat:Tagsby&spared:Flinka", Sets = "nine" },
				new DarkScene("* TAGSBY: Someone's been putting these two together at NIGHT.", "* TAGSBY: They're ICE. What would they even TALK about?") { When = "!nine&!beat:Tagsby", Sets = "nine" },
				new DarkScene("* (Somebody has drawn a heart round two of them.)") { When = "!nine", Sets = "nine" });
			var queue = ColdQueue.Make("nine", m, dice, new Point(9, 7), marks, pair, Spots(12, 6, 11, 4), 3, 4, 8);
			queue.Done = new DarkScene("* (The two blocks look at each other across the gap.)");
			m.With(queue);
			m.Foes.AddRange(RoomFoes.Pick(r, "cold/nine", 1, ObjectFamily.Door));
			return m;
		}

		private static DarkScene Chill(bool dark) => dark
			? new DarkScene("* (The fan's dead. There's only the ice in front of it.)", "* (You hug it till you've gone a bit blue. It doesn't seem to mind.)")
			: new DarkScene("* (You're cold now. You've gone a bit blue. It suits you.)");

		private static DarkScene[] Cracked(string key) => new[] { new DarkScene("* (Too warm. It gave way under you.)") { When = $"missed:{key}<=1" } };

		/// <summary>The fan, going or not.</summary>
		private sealed class Fan : DarkGadget
		{
			private static readonly RoomPiece[] art = Enumerable.Range(0, 3).Select(i => Big($"Fan{i}")).ToArray();
			private readonly Vector2 foot;
			private readonly bool on;
			public Fan(string key, float x, float y, bool on) : base(key) => (foot, this.on) = (new Vector2(x, y), on);
			public override void Draw(int age) => art[on ? age / 4 % 3 : 0].Draw(foot, false);
			public override IEnumerable<PuzzleStep> Solution() => Enumerable.Empty<PuzzleStep>();
		}

		private static ChapterMap Shelf(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/shelf");
			var mine = Wrapped(r);
			int nook = 10 + dice.Next(3), ice = nook + 9 + dice.Next(3), wide = 6 + dice.Next(3), far = ice + wide;
			var plan = new Plan(far + 14, 12).Fill(1, 7, far, 2).Fill(1, 6, 6, 4).Fill(nook, 5, 4, 2, 'n').Fill(ice, 7, wide, 2, 'y').Fill(far, 6, 12, 4).Fill(far + 7, 6, 3, 1, 'h').Fill(0, 7, 1, 2, '4').Set(far + 4, 6, 'c').Set(far + 3, 7, 'o').Set(far + 10, 8, 'E');
			string[] rows = plan.Rows;
			// (That was only to know where it is)
			rows[7] = rows[7].Replace('o', '.');
			var m = new ChapterMap("shelf", Skin(dark), rows);
			m.Way('4', "aisle");
			m.Hang(Big("Lift"), 58f, 121f);
			Look(m, 82f, 118f, 16f,
				new DarkScene("* (The fourth light says: IT ISN'T CONNECTED. I'M JUST SHY.)") { When = "pressed" },
				new DarkScene("* (1: HERE. 2: UP. 3: PLEASE DON'T PRESS 3.)") { Ask = "* (There's a button for 3.)", Yes = "Press 3", No = "Don't", IfYes = new DarkScene("* (A fourth light comes on. It says: I ASKED NICELY.)") { Sets = "pressed" } });
			// Giants: their own things, from below
			float x = 150f;
			int n = 0;
			foreach (var (what, art) in mine.AsEnumerable().Reverse().Take(4))
			{
				if (x > nook * T - 46f && x < (nook + 4) * T + 40f)
					x = (nook + 4) * T + 44f;
				if (x > (far + 2) * T)
					break;
				m.Hang(Big(art), x, 146f - n % 2 * 3);
				if (x < ice * T - 20f)
					Look(m, x, 144f, 30f, n == 0 ? "* (From up here you can see they've ironed the wrapping.)" : "* (Yours. It looks bigger when it's not being used.)");
				x += 76f + dice.Next(20);
				n++;
			}
			m.With(new Fan("fan", nook * T + 40f, 112f, !dark));
			m.Hang(Big("WarmBack"), (far + 8.5f) * T, 124f).Hang(Big("Hook"), (far + 1) * T, 86f);
			Look(m, (far + 8.5f) * T, 122f, 30f,
				new DarkScene("* FLINKA: That's my spot, and it isn't hugging, it's leaning, it's different!") { When = "spared:Flinka" },
				new DarkScene("* (It's warm at the back. Somebody has left a cushion here.)"));
			m.Put('E', new DarkCast { Key = "FlinkaShelf", Kind = Flinka, When = "spared:Flinka&solved:nine", Scenes = Fluffy().Take(1).ToArray() });
			m.Chests("coldshelf");
			Air(m, dice, 110f, 200f, (20f, 100f), (nook * T - 20f, nook * T + 100f), (far * T, (far + 12) * T));
			m.With(new WarmthPuzzle("shelf", new Point(far + 3, 7)) { Chilled = Chill(dark), Warmed = new DarkScene("* (Ninety-eight point six again.)"), Wrong = Cracked("shelf") });
			return m;
		}

		private static ChapterMap ColdRun(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/run");
			// A warm patch lies between the wind and the ice, and leaves one lane past it: some days the near one, some days the far
			int nook = 14 + dice.Next(3), pipe = nook + 7 + dice.Next(2), ice = pipe + 6 + dice.Next(2), wide = 7 + dice.Next(3), far = ice + wide;
			bool near = dice.Chance(0.5f);
			var plan = new Plan(far + 29, 13).Fill(1, 7, far, 3).Fill(3, 5, 6, 6).Fill(nook, 3, 4, 3, 'n').Fill(nook + 1, 6, 2, 1, 'w')
				.Fill(pipe, near ? 7 : 8, 4, 2, 'h').Fill(ice, 7, wide, 3, 'y').Fill(far, 5, 15, 6).Fill(far + 11, 7, 4, 2, 'h')
				.Fill(far + 15, 7, 4, 2).Fill(far + 16, 7, 1, 2, 'G').Fill(far + 19, 6, 9, 4).Fill(0, 7, 1, 2, '5').Fill(far + 28, 7, 1, 2, '6').Set(5, 6, 'S').Set(far + 5, 6, 'E').Set(far + 15, 7, 'H');
			var m = new ChapterMap("coldrun", Skin(dark), plan.Rows) { Lively = true };
			m.Way('5', "aisle").Way('6', "quiet").Gate("beat:Halfdan|spared:Halfdan", "* (Frozen shut, round somebody.)");
			m.Say('S', "* (There's a draught, and a drip.)\n* (You feel warm, and sorry.)");
			m.With(new Fan("fan2", nook * T + 40f, 72f, !dark));
			m.Hang(Big("WarmBack"), (pipe + 2) * T, 146f).Hang(Big("WarmBack"), (far + 12.5f) * T, 104f);
			m.Hang(Big("Rack" + dice.Next(3)), 9 * T + 52f, 146f).Hang(Big("Lamp"), 108f, 66f).Hang(Big("Hook"), (ice + 2) * T, 92f).Hang(Big("Hook"), (ice + wide - 1) * T + 4f, 104f).Hang(Big("Sign"), (far + 6) * T, 62f);
			Look(m, (far + 6) * T - 14f, 104f, 26f, "* (CAUTION. FLOOR MAY BE THINNER THAN IT LOOKS. SO MAY STAFF.)");
			m.Hang(Big("Curtain"), (far + 14.6f) * T, 141f).Hang(Big("Rack" + dice.Next(3)), (far + 21) * T + 10f, 126f).Hang(Big("Rack" + dice.Next(3)), (far + 25) * T + 28f, 127f);
			Air(m, dice, 110f, 225f, (60f, 235f), (nook * T - 20f, nook * T + 100f), (pipe * T - 10f, pipe * T + 90f), (ice * T, (ice + wide + 9) * T), ((far + 10) * T, (far + 29) * T));
			m.Put('E', new DarkCast
			{
				Key = "Drifton", Kind = Drifton, When = "!beat:Drifton&!last",
				Scenes = new[]
				{
					new DarkScene("* DRIFTON: I stood next to you and I only lost an eyebrow.", "* DRIFTON: I never liked that eyebrow...") { When = "spared:Drifton" },
					new DarkScene("* DRIFTON: Oh, you're freezing. Lovely. Sit down, sit...") { When = "cold" },
					new DarkScene("* DRIFTON: Is it sunny? It feels sunny. Oh. It's you...", "* DRIFTON: My little brother ran everywhere. I used to say, slow down, you'll melt.", "* DRIFTON: It's a thing you say. You don't mean it as a...")
					{
						Ask = "* (He's made of snow. He's sweating.)", Yes = "Step closer", No = "Step back",
						IfYes = new DarkScene("* DRIFTON: That's far enough. I've got snowballs. I'm mostly...") { Fights = true, Sets = "touches+1" },
						IfNo = new DarkScene("* DRIFTON: Bit more. Bit more. Lovely. I can hardly hear you."),
					},
				},
			});
			var close = new DarkScene("* HALFDAN: Oh, that's nice. That's very nice.", "* HALFDAN: IT'S COMING LOOSE! EVERYBODY DOWN!") { Fights = true };
			m.Put('H', new DarkCast
			{
				Key = "Halfdan", Kind = Halfdan, When = "!beat:Halfdan&!spared:Halfdan",
				Scenes = new[]
				{
					new DarkScene("* HALFDAN: You're as bad as the wall. Come back when you're a stove.") { When = "met:Halfdan&cold" },
					new DarkScene { When = "met:Halfdan", Ask = "* (He's stuck fast. You're not exactly cold.)", Yes = "Stand close", No = "Not yet", IfYes = close },
					new DarkScene("* HALFDAN: CHAAAAAAAAAAAAAA-", "* HALFDAN: ...sorry. Froze in the middle of a word. Nine hundred years ago.", "* HALFDAN: Did we win?")
					{
						Sets = "met:Halfdan", Ask = "* (He's also in the middle of a door.)", Yes = "You won", No = "No idea",
						IfYes = new DarkScene("* HALFDAN: Ha! ...Who's we?"),
						IfNo = new DarkScene("* HALFDAN: Me neither. I was hoping it'd be a nice surprise."),
					},
				},
			});
			m.With(new WarmthPuzzle("run", new Point(far + 13, 8)) { Warm = true, Chilled = Chill(dark), Warmed = new DarkScene("* (Ninety-eight point six again.)"), Wrong = Cracked("run") });
			m.Foes.AddRange(RoomFoes.Pick(r, "cold/run", 1, ObjectFamily.Door));
			return m;
		}

		// ---------------------------------------------------------------- the bucket

		/// <param name="only">Why it has to be through here, says Tagsby.</param>
		private static ChapterMap Quiet(bool dark, string from, string to, string only)
		{
			// (Nothing in here is up to the dice. It's always the same)
			var plan = new Plan(25, 12).Fill(1, 7, 3, 2).Fill(4, 5, 17, 5).Fill(16, 10, 2, 1).Fill(0, 7, 1, 2, '6').Fill(16, 11, 2, 1, '7').Fill(2, 7, 1, 2, 'e').Set(19, 9, 'A');
			var m = new ChapterMap("quiet", Skin(dark, ColdSkin.Wall.Paper), plan.Rows);
			m.Way('6', from).Way('7', to);
			m.Hang(Big("Heights"), 156f, 109f);
			Look(m, 136f, 106f, 22f, "* (Pencil marks, up the frame. Heights. They go up all winter.)", "* (Then one very low, in red. It says: STILL COUNTS.)");
			m.Stand(Big("HatStand", 30, 10), 106f, 116f, true, "* (A hat on a stand. It's been brushed today.)", "").Stand(Big("Dresser", 62, 14), 288f, 117f, true, "* (The good carrots. She's kept the receipt.)", "");
			m.Stand(Big("Armchair", 50, 18), 348f, 158f, true, "* (It faces the bucket.)", "");
			if (!dark)
				m.Hang(Big("Pool"), 216f, 194f);
			// Snow in the dark outside, never on the wallpaper
			m.Hang(Big("Lamp"), 216f, 84f).Hang(Big("Flake2"), 452f, 150f).Hang(Big("Flake1"), 90f, 224f).Hang(Big("Flake0"), 470f, 196f).Hang(Big("Icicles0"), 60f, 30f);
			m.Stand(Big("Bucket", 42, 14), 216f, 186f, true, "* (LUMPKIN. DO NOT SPILL. DO NOT DRINK. DO NOT STIR.)", "");
			m.Put('A', new DarkCast { Key = "TagsbyHers", Kind = Tagsby, When = "!beat:Tagsby", Facing = 1, Scenes = new[] { new DarkScene("* TAGSBY: Quickly. Don't look at anything. I never do.", "* TAGSBY: I never look at the hat. It's a very good HAT.") } });
			m.Step('e', null,
				new DarkScene(only, "* TAGSBY: Quickly. Don't look at anything. I never do.") { When = "!hers&!beat:Tagsby", Sets = "hers" },
				new DarkScene("* (There's no way round. The way on is through somebody's room.)") { When = "!hers", Sets = "hers" });
			return m;
		}

		private static ChapterMap LastQueue(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/last");
			// Four marks, and for once they're right up against each other
			int first = 9 + dice.Next(4), row = 6 + dice.Next(2);
			var marks = Enumerable.Range(0, 4).Select(i => new Point(first + i, row)).ToArray();
			var plan = new Plan(34, 13).Fill(1, 7, 3, 2).Fill(4, 4, 15, 7).Fill(19, 7, 14, 2).Fill(24, 6, 6, 4).Fill(0, 7, 1, 2, '7').Fill(33, 7, 1, 2, '8').Fill(3, 7, 1, 2, 'e').Fill(20, 7, 1, 2, 'G').Fill(21, 7, 1, 2, 'q').Set(26, 6, 'S').Set(17, 4, 'A');
			var m = new ChapterMap("queue", Skin(dark, glow: 400f), plan.Rows);
			m.Way('7', "quiet").Way('8', "machine").Gate("solved:last", "* (Not until everybody's in line.)");
			m.Hang(Big("Sign"), 170f, 66f).Hang(Big("Lamp"), 96f, 58f).Hang(Big("Hook"), 268f, 70f);
			Look(m, 170f, 84f, 30f, "* (THE QUEUE FOR MISS KEEPSAKE STARTS HERE. IT ALSO ENDS HERE.)", "* (The marks are drawn touching. It looks like a mistake.)");
			m.Say('S', "* (It's nearly warm in here.)\n* (You feel like holding on.)");
			m.Stand(Big("Square1", 26, 10), 446f, 138f, true, "* (A square snowman. It isn't him.)", "").Hang(Big("Rack2"), 566f, 132f);
			Air(m, dice, 90f, 230f, (60f, 300f), (420f, 640f));
			var here = new[] { (Flinka, "spared:Flinka"), (Drifton, "spared:Drifton"), (Halfdan, "spared:Halfdan") };
			m.Put('A', new DarkCast { Key = "TagsbyLast", Kind = Tagsby, When = "!beat:Tagsby", Scenes = new[]
			{
				new DarkScene("* TAGSBY: ...Nobody move. I'm not saying that because of the RULES.") { When = "solved:last" },
				new DarkScene("* TAGSBY: It says touching. It's PRINTED. I can't argue with PRINT."),
			} });
			m.Step('e', null,
				new DarkScene("* FLINKA: These marks are too close, they're much too close!") { When = "spared:Flinka&!last1", Sets = "last1&last" },
				new DarkScene("* HALFDAN: That's how you stand in a shield wall.") { When = "spared:Halfdan&!last2", Sets = "last2&last" },
				new DarkScene("* DRIFTON: That's how you catch something...") { When = "spared:Drifton&!last3", Sets = "last3&last" },
				new DarkScene("* TAGSBY: It says touching. It's PRINTED. I can't argue with PRINT.") { When = "!beat:Tagsby&!last4", Sets = "last4&last" },
				new DarkScene("* (Four marks, and you.)", "* (You fetch some blocks. It isn't the same.)") { When = "beat:Tagsby&!spared:Flinka&!spared:Drifton&!spared:Halfdan&!last4", Sets = "last4&last" });
			var queue = ColdQueue.Make("last", m, dice, new Point(3, 7), marks, Array.Empty<Point>(), Spots(6, 5, 11, 5), 3, 4, 8);
			var block = queue.DrawBlock;
			queue.DrawBlock = (n, foot) =>
			{
				if (DarkStory.Is(here[n].Item2))
					ColdQueue.Draw(here[n].Item1, foot, (int)Main.GameUpdateCount);
				else
					block(n, foot);
			};
			queue.Done = new DarkScene("* (Everybody's standing much too close.)", "* (Nothing happens to anybody.)");
			m.With(queue);
			m.Step('q', null, new DarkScene("* TAGSBY: That's... I'll put down TWO. It was a very long queue.") { When = "!counted&spared:Flinka|spared:Drifton&!beat:Tagsby", Sets = "counted&touches+2" },
				new DarkScene { When = "!counted&spared:Flinka|spared:Drifton", Sets = "counted&touches+2" });
			return m;
		}

		/// <param name="long">Tiles to walk before it, past the ones that weren't him.</param>
		/// <param name="heard">What she says first, if it isn't the usual.</param>
		private static ChapterMap Machine(DarkRecipe r, bool dark, char way, string from, int @long, string heard)
		{
			Dice dice = r.Dice("cold/machine");
			int l = @long;
			float at = l * T;
			var plan = new Plan(l + 28, 14).Fill(1, 7, l, 3).Fill(l, 6, 21, 6).Fill(l + 21, 8, 6, 2).Fill(0, 7, 1, 2, way).Fill(l + 27, 8, 1, 2, '9').Fill(l + 22, 8, 1, 2, 'G').Fill(l + 7, 6, 1, 6, 'k').Set(l + 11, 9, 'A');
			var m = new ChapterMap("machine", Skin(dark, ColdSkin.Wall.Works), plan.Rows);
			m.Way(way, from).Way('9', "fountain");
			m.Gate(BossDone, "* (Frozen shut. The hum gets louder when you touch it.)");
			m.Hang(Big("Works"), at + 220f, 131f);
			Look(m, at + 150f, 124f, 40f, dark ? "* (Off. She does it by hand on days like this.)" : "* (Fresh ice. One block a minute. Clunk.)");
			// All the ones that weren't him: a few, then a crowd
			float x = 70f + dice.Next(20);
			for (int i = 0; x < at; i++)
			{
				m.Stand(Big("Square" + dice.Next(4), 26, 10), x, 144f + dice.Next(5), true, i % 3 == 1 ? "* (Nice hat. Wrong everything else.)" : "* (Another square snowman.)", "");
				if (x > 200f && dice.Chance(0.7f))
					m.Hang(Big("Behind" + dice.Next(4)), x + 17f, 128f + dice.Next(4));
				x += Math.Max(33f, 86f - i * 9f) + dice.Next(8);
			}
			m.Stand(Big("Square0", 26, 10), at + 46f, 232f, true, "* (She's tried freezing the bucket. They all came out square.)", "").Stand(Big("Square3", 26, 10), at + 396f, 230f, true, "* (She's tried freezing the bucket. They all came out square.)", "").Stand(Big("Square2", 26, 10), at + 360f, 236f, true, "* (The label says: NEARLY.)", "");
			Air(m, dice, 110f, 250f, (0f, 1000f));
			var fight = new DarkScene("* MISS KEEPSAKE: And now you walk in, dear.", "* MISS KEEPSAKE: At ninety-eight degrees. Breathing.", "* MISS KEEPSAKE: Hold still. I'll bring you down to something sensible.") { Fights = true };
			DarkScene Card(string when, params string[] says) => new(says) { When = when, Then = fight };
			// The card comes last, and it's a different one for how they got here
			var story = new[]
			{
				new DarkScene("* MISS KEEPSAKE: You came back. That's still close enough, dear.") { When = "met:Keepsake&told", Then = new DarkScene { Ask = "* (Get past her?)", Yes = "Fight on", No = "Not yet", IfYes = new DarkScene { Fights = true } } },
				Card("met:Keepsake&touches>=5&" + Hurt, "* MISS KEEPSAKE: Five. And they aren't all there any more, are they, dear."),
				Card("met:Keepsake&touches>=5", "* MISS KEEPSAKE: Five. And they're all still there. You were lucky."),
				Card("met:Keepsake&touches>=1", "* MISS KEEPSAKE: You touched somebody.", "* MISS KEEPSAKE: I can always tell. They stand differently."),
				Card("met:Keepsake", "* MISS KEEPSAKE: No touches. Then you understand.", "* MISS KEEPSAKE: ...Why do you look like that?"),
				new DarkScene(new[] { dark ? "* (Something large turns over in the dark, and starts to hum.)" : null, heard, "* MISS KEEPSAKE: That's close enough, dear.", "* MISS KEEPSAKE: I made a snowman once. I gave him my best hat.", "* MISS KEEPSAKE: Somebody hugged him. It took four seconds.", "* MISS KEEPSAKE: He's in the bucket." }.Where(p => p != null).ToArray()) { Sets = "met:Keepsake" },
			};
			foreach (DarkScene s in story.Skip(1).Take(4))
				s.Sets = "told";
			var her = new DarkCast { Key = "Keepsake", Kind = Keepsake, When = "!beat:Keepsake&!spared:Keepsake", Scenes = story };
			m.Put('A', her);
			m.Step('k', her, story.Skip(1).Select(s => new DarkScene(s.Pages) { When = "!told&!beat:Keepsake&!spared:Keepsake" + (s.When != null ? "&" + s.When : "&!met:Keepsake"), Sets = s.Sets, Then = s.Then }).ToArray());
			return m;
		}

		private static ChapterMap Fountain(DarkRecipe r, bool dark)
		{
			var plan = new Plan(26, 16).Fill(9, 3, 8, 1).Fill(6, 4, 14, 1).Fill(4, 5, 18, 7).Fill(6, 12, 14, 1).Fill(12, 13, 2, 2).Fill(12, 15, 2, 1, '9').Fill(11, 4, 2, 1, 'f').Fill(13, 4, 2, 1, 'f').Set(13, 4, 'F').Fill(12, 13, 2, 1, 'e')
				.Set(6, 6, 'A').Set(9, 7, 'L').Set(5, 9, 'E').Set(19, 6, 'H').Set(17, 9, 'Y').Set(20, 11, 'B');
			// (Even with the power out there's light enough here)
			var m = new ChapterMap("fountain", Skin(false, ColdSkin.Wall.Night), plan.Rows);
			m.Way('9', "machine");
			Air(m, r.Dice("cold/fountain"), 60f, 290f, (100f, 420f));
			const string Up = "spared:Keepsake", Down = "beat:Keepsake";
			DarkCast After(string who, FoeKind kind, string when, int facing, params DarkScene[] scenes) => new() { Key = who + "After", Kind = kind, When = when, Facing = facing, Scenes = scenes };
			m.Put('A', After("Keepsake", Keepsake, Up, 1, new DarkScene("* MISS KEEPSAKE: It was him all the time. He was only ever water.", "* MISS KEEPSAKE: Mind the step. And... come here a moment. Quickly.", "* MISS KEEPSAKE: There.")));
			m.Put('L', After("Lumpkin", Lumpkin, Up, 1, new DarkScene("* LUMPKIN: Hi! Do you run? You look like you run!")));
			m.Put('E', After("Flinka", Flinka, "spared:Flinka", 1,
				new DarkScene("* FLINKA: The best four seconds, he says, he says do it again!") { When = Up },
				new DarkScene("* FLINKA: The humming stopped. Everything's dripping.", "* FLINKA: Somebody hold the bucket, please, I can't, I'm warm.")));
			m.Put('H', After("Halfdan", Halfdan, "spared:Halfdan", -1,
				new DarkScene("* HALFDAN: AAAAAAAARGE!", "* HALFDAN: There. That's been stuck in there for ages.") { When = Up },
				new DarkScene("* HALFDAN: I had the rest of the word ready.", "* HALFDAN: It doesn't seem the moment.")));
			m.Put('Y', After("Drifton", Drifton, "spared:Drifton", -1,
				new DarkScene("* DRIFTON: I've given him my umbrella. I'm not crying. I'm...") { When = Up },
				new DarkScene("* DRIFTON: Give him here.", "* DRIFTON: Does anyone know how much of him was snow...")));
			m.Put('B', After("Tagsby", Tagsby, "spared:Tagsby", -1,
				new DarkScene("* TAGSBY: Final count. I make it {touches}. Then the packing.", "* TAGSBY: I lost count at the PACKING.") { When = Up },
				new DarkScene("* TAGSBY: Three feet, everybody.", "* TAGSBY: ...Please? Somebody say three feet.")));
			// Everybody who's there says their bit, one after another
			DarkScene Say(int n, string who, params string[] pages) => new(pages) { When = $"{Up}&!back{n}" + (who == null ? "" : "&spared:" + who), Sets = "back" + n };
			m.Step('e', null,
				Say(1, null, "* LUMPKIN: How long was I a bucket?", "* MISS KEEPSAKE: A while, dear.", "* LUMPKIN: Did I miss anything?"),
				Say(2, "Drifton", "* DRIFTON: No."), Say(3, "Halfdan", "* HALFDAN: Nothing."), Say(4, "Flinka", "* FLINKA: We mostly stood about."),
				Say(5, "Flinka", "* LUMPKIN: Good! Do it again, I'm here now!"),
				Say(6, "Drifton", "* DRIFTON: You used to be the tall one...", "* LUMPKIN: You used to have two eyebrows!"),
				new DarkScene("* (Nobody's here but the bucket. Somebody left the lid off.)") { When = $"{Down}&!back1", Sets = "back1" });
			return m;
		}
	}
}
