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

		private static readonly Dictionary<(ColdSkin.Wall, bool, float, int, ColdSkin.Back), ColdSkin> skins = new();

		private static ColdSkin Skin(bool dark, ColdSkin.Wall wall = ColdSkin.Wall.Panels, float glow = float.MaxValue, int slabs = 0, ColdSkin.Back back = ColdSkin.Back.None)
		{
			if (!skins.TryGetValue((wall, dark, glow, slabs, back), out ColdSkin s))
				skins[(wall, dark, glow, slabs, back)] = s = new ColdSkin(wall, dark) { Glow = glow, Slabs = slabs, Behind = back };
			return s;
		}

		private static RoomPiece Big(string name, int width = 0, int deep = 0) => new("Cold/" + name, width, deep) { Single = true };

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
				"staff" => new DarkPlace("lockers", StaffRooms(r)),
				_ => new DarkPlace("dock", new DarkMap[]
				{
					Dock(r, dark), Turnstile(r, dark), Racks(r, dark), AisleNine(r, dark), Shelf(r, dark), ColdRun(r, dark), Quiet(dark, "coldrun", "queue", corridor), LastQueue(r, dark),
					Machine(r, dark, '8', "queue", 12), Packed(),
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

		/// <summary>A lamp on a chain from somewhere out of sight, and what it does to the floor.</summary>
		private static ChapterMap Lamp(ChapterMap m, float x, float bottom, float floor, bool dark)
		{
			m.Hang(Big("Lamp"), x, bottom);
			return dark ? m : Light(m, x, floor, 42f, 15f);
		}

		private static ChapterMap Light(ChapterMap m, float x, float y, float wide, float deep)
		{
			m.Pools.Add((a, b) =>
			{
				float d = (float)Math.Sqrt(Math.Pow((a - x) / wide, 2) + Math.Pow((b - y) / deep, 2)) + 0.03f * (float)Math.Sin(a * 0.37f + b * 0.2f);
				return d < 0.6f ? 0.34f : d < 1f ? 0.17f : 0f;
			});
			return m;
		}

		/// <summary>Puts somebody on a mark, with both feet well on the floor: in from the front and the sides, however wide they are.</summary>
		private static ChapterMap Person(ChapterMap m, char mark, DarkCast who)
		{
			m.Put(mark, who);
			float half = who.Kind.Boss ? 44f : 27f;
			Vector2 at = who.Feet;
			bool Off(float x, float y) => m.At((int)Math.Floor(x / T), (int)Math.Floor(y / T)) == '#';
			for (int i = 0; i < 40 && Off(at.X - half, at.Y); i++)
				at.X++;
			for (int i = 0; i < 40 && Off(at.X + half, at.Y); i++)
				at.X--;
			if (Off(at.X, at.Y + 8f))
				at.Y -= 7f;
			Vector2 by = at - who.Feet;
			DarkThing talk = m.Things[^1];
			m.Things[^1] = talk with { Box = new RectangleF(talk.Box.X + by.X, talk.Box.Y + by.Y, talk.Box.W, talk.Box.H) };
			who.Feet = at;
			return m;
		}

		/// <summary>Something that won't stay down: it hangs a little over its own shadow.</summary>
		private static ChapterMap Adrift(ChapterMap m, string art, float x, float bottom)
		{
			m.Hang(Big(art) with { Floats = 1.5f }, x, bottom - 7f);
			m.Pools.Add((a, b) => Math.Pow((a - x) / 17f, 2) + Math.Pow((b - bottom) / 4f, 2) < 1 ? -0.45f : 0f);
			return m;
		}

		private static readonly (ObjectFamily family, string art)[] wraps =
		{
			(ObjectFamily.Seat, "Seat"), (ObjectFamily.Table, "Table"), (ObjectFamily.Bed, "Bed"), (ObjectFamily.Clock, "Clock"), (ObjectFamily.Storage, "Chest"), (ObjectFamily.Book, "Books"), (ObjectFamily.Light, "Lamp"),
		};

		/// <summary>The real room's things, in the order they stand up there, and the picture of each in its wrapping.</summary>
		private static List<(RoomObject what, string art)> Wrapped(DarkRecipe r) => r.Objects.Where(o => o.Id > 0 && o.Family is not (ObjectFamily.Door or ObjectFamily.Trap))
			.GroupBy(o => WrapOf(o)).Select(g => (what: g.First(), art: g.Key)).OrderBy(o => o.what.Along).Take(6).ToList();

		/// <summary>One room's share of them: nothing of theirs is in two rooms.</summary>
		private static List<(RoomObject what, string art)> Share(DarkRecipe r, int room, int of) => Wrapped(r).Where((_, i) => i % of == room).ToList();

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
			var plan = new Plan(17, 10).Fill(3, 5, 11, 3).Fill(8, 8, 2, 1).Fill(8, 9, 2, 1, '1').Set(8, 7, 'P').Set(11, 7, 'A');
			var m = new ChapterMap("dock", Skin(dark, slabs: 60), plan.Rows) { LightSize = 0.5f, LightTint = new Color(196, 226, 255) };
			m.Way('1', "turnstile");
			// Only the door: there's no wall it could be in. In front of it, a place to stand and be measured
			m.Hang(Big("Ring"), 180f, 157f).Hang(Big("Door"), 180f, 109f);
			Light(m, 180f, 110f, 48f, 15f);
			Look(m, 180f, 106f, 50f, "* (DELIVERIES. KNOCK, THEN STEP BACK. FURTHER. THANK YOU.)", "* (You knock, and step back. Nothing gets delivered.)");
			m.Hang(Big("Crane"), 104f, 112f);
			Look(m, 80f, 110f, 26f, "* (It says it lifts forty tons. It has one ice cube.)");
			m.Behind(Big("Drift"), 170f, 125f);
			m.Hang(Big("Crate") with { Floats = 1.5f }, 123f, 108f);
			m.Pools.Add((a, b) => Math.Pow((a - 123) / 17f, 2) + Math.Pow((b - 119) / 4f, 2) < 1 ? -0.45f : 0f);
			var mine = Wrapped(r);
			Look(m, 126f, 112f, 30f, mine.Count > 0 ? Label(dice.Pick(mine).what) : "* (There's something in the ice. It's hard to say what.)", mine.Count > 0 ? "* (It's yours. It's in there somewhere.)" : "");
			m.Stand(Big("Thermometer", 22, 10), 262f, 116f, true, "* (It goes up to TOASTY. Under that somebody has drawn a skull.)", "");
			Person(m, 'A', new DarkCast { Key = "Tagsby", Kind = Tagsby, When = "!beat:Tagsby&!inside", Scenes = Measured() });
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
			int first = 4 + dice.Next(3), row = 6 + dice.Next(2);
			var marks = new[] { new Point(first, row), new Point(first + 3, row), new Point(first + 6, row) };
			var plan = new Plan(20, 10).Fill(1, 6, 2, 2).Fill(3, 5, 12, 4).Fill(15, 5, 4, 3).Fill(15, 1, 2, 4).Fill(0, 6, 1, 2, '1').Fill(15, 0, 2, 1, '2').Fill(15, 3, 2, 1, 'G').Fill(2, 6, 1, 2, 'e');
			foreach (Point p in marks)
				plan.Set(p.X, p.Y, 'm');
			var m = new ChapterMap("turnstile", Skin(dark, back: ColdSkin.Back.Sheet), plan.Rows);
			m.Way('1', "dock").Way('2', "racks").Gate("solved:queue", "* (It won't turn. There's a GAP in the queue, it says.)");
			m.Hang(Big("Turnstile"), 272f, 105f).Hang(Big("Poster"), 214f, 112f).Hang(Big("Booth"), 126f, 112f);
			Look(m, 214f, 106f, 40f, "* (PLEASE QUEUE. NOT LIKE THAT.)", "* (One mark each. It doesn't say who has to be somebody.)");
			// He's still out on the dock. The horn on the roof is him
			Look(m, 126f, 108f, 60f,
				new DarkScene("* (There's nobody in the booth. There's a hat.)") { When = "beat:Tagsby" },
				new DarkScene("* (The horn on the roof coughs.)", "* TAGSBY: Go on through. One at a time. There's only ONE of you.") { When = "solved:queue" },
				new DarkScene("* (The horn on the roof coughs.)", "* TAGSBY: One on each mark. Push them gently. They're PEOPLE.", "* TAGSBY: They're not people. But it's the PRINCIPLE."));
			m.Step('e', null, new DarkScene { When = "!inside", Sets = "inside" });
			var queue = ColdQueue.Make("queue", m, dice, new Point(1, 6), marks, new[] { marks[2] }, Spots(4, 6, 10, 2), 2, 2, 4);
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
			var left = new Queue<(RoomObject what, string art)>(Share(r, 0, 2));
			// The bigger the room, the more of it there is to shelve. No two shelves alike, and one that gave up
			int bays = r.Size < 140 ? 6 : 7, gap = 2 + dice.Next(2), empty = gap + 1 + dice.Next(bays - gap - 1);
			var theirs = dice.Shuffle(Enumerable.Range(0, bays).Where(i => i != gap && i != empty)).Take(left.Count).ToHashSet();
			var racks = new Queue<string>(Deck.Row(dice, new[] { "Rack0", "Rack1", "Rack2", "Rack3", "Rack4" }, bays));
			var frames = new Queue<string>(Deck.Row(dice, new[] { "Bay0", "Bay1", "Bay2" }, bays));
			var row = new List<(string art, float x)>();
			float along = 66f;
			for (int i = 0; i < bays; i++)
			{
				string art = i == gap ? "" : i == empty || theirs.Contains(i) ? frames.Dequeue() : racks.Dequeue();
				float wide = art switch { "" => 74f, "Rack0" => 48f, "Rack1" => 87f, "Rack2" => 66f, "Rack3" => 75f, "Rack4" => 90f, "Bay0" => 63f, "Bay1" => 72f, _ => 69f };
				row.Add((art, along + wide / 2f));
				along += wide + 6f + dice.Next(5) * dice.Next(5) * 1.5f;
			}
			int cols = (int)(along / T) + 4, mid = (int)(row[gap].x / T);
			var plan = new Plan(cols, 11).Fill(3, 6, cols - 4, 2).Fill(3, 8, 2, 2).Fill(3, 10, 2, 1, '2').Fill(cols - 1, 6, 1, 2, '3');
			// It widens where somebody might be, and somewhere else for no reason but a drain
			plan.Fill(mid - 2, 8, 5, 1).Fill(Math.Min(cols - 8, mid + 7 + dice.Next(4)), 8, 4, 1).Set(mid, 6, 'E');
			var m = new ChapterMap("racks", Skin(dark, back: ColdSkin.Back.Stacks), plan.Rows) { Lively = true };
			m.Way('2', "turnstile").Way('3', "aisle");
			for (int i = 0; i < bays; i++)
			{
				(string art, float x) = row[i];
				if (art == "")
				{
					Lamp(m, x, 72f, 146f, dark);
					continue;
				}
				m.Hang(Big(art), x, 128f + dice.Next(3) * 1.5f);
				if (i == empty)
					Look(m, x, 126f, 40f, "* (RESERVED. The shelf's empty.)\n* (It's about your size.)", "* (Somebody has dusted it.)");
				else if (theirs.Contains(i))
				{
					var (what, wrap) = left.Dequeue();
					m.Hang(Big(wrap), x, 121f);
					Look(m, x, 126f, 40f, Label(what), what.Count > 1 ? $"* (There were {what.Count} of these upstairs. This one got the shelf.)" : "* (It's yours, all right. It's just grown up without you.)");
				}
				else
					Look(m, x, 126f, 40f, art switch
					{
						"Rack0" => "* (Left mittens, mostly. They're very well behaved.)",
						"Rack1" => "* (Top hats. They all have a name in them.)",
						"Rack2" => "* (Carrots, sorted by whose nose they are.)",
						"Rack3" => "* (The ladder goes higher than the shelf. Ambitious.)",
						_ => "* (This one tried to hold somebody up.)",
					});
			}
			Person(m, 'E', new DarkCast { Key = "Flinka", Kind = Flinka, When = "!beat:Flinka&!nine", Scenes = Fluffy() });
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
			var plan = new Plan(27, 11).Fill(1, 7, 6, 2).Fill(7, 5, 12, 5).Fill(20, 7, 6, 2).Fill(0, 7, 1, 2, '3').Fill(26, 7, 1, 2, '5').Fill(3, 6, 2, 1, '4').Fill(19, 7, 1, 2, 'G').Fill(6, 7, 1, 2, 'e').Set(9, 5, 'E');
			// Two of them have been pushed together in the night. Where everybody ought to be is somewhere else
			int hx = 10 + dice.Next(5), hy = 7;
			var pair = new[] { new Point(hx, hy), new Point(hx + 1, hy) };
			var marks = new List<Point>();
			while (marks.Count < 4)
			{
				var p = new Point(dice.Between(8, 17), dice.Between(6, 8));
				if (!pair.Contains(p) && marks.All(q => Math.Abs(p.X - q.X) + Math.Abs(p.Y - q.Y) >= 3))
					marks.Add(p);
				else if (marks.Count > 0 && dice.Chance(0.03f))
					marks.Clear();
			}
			var m = new ChapterMap("aisle", Skin(dark, back: ColdSkin.Back.Sheet), plan.Rows) { Lively = true };
			m.Way('3', "racks").Way('4', "shelf").Way('5', "coldrun").Gate("solved:nine", "* (Shut, till everybody's three feet from everybody.)");
			m.Hang(Big("Lift"), 86f, 142f).Hang(Big("Heart"), (hx + 1) * T, (hy + 1) * T + 13f);
			// The number has a horn on it, so he needn't come
			m.Hang(Big("Nine"), 304f, 109f);
			m.Hang(Big("Bags"), 464f, 151f);
			Look(m, 304f, 106f, 60f,
				new DarkScene("* (AISLE NINE. ICE, SINGLE.)", "* (If it goes wrong, walk out and in again. Everybody does.)") { When = "beat:Tagsby" },
				new DarkScene("* (AISLE NINE. ICE, SINGLE.)", "* TAGSBY: Beautiful. I could look at that gap ALL day.") { When = "solved:nine" },
				new DarkScene("* (AISLE NINE. ICE, SINGLE.)", "* TAGSBY: Three feet! One on EACH mark! And one of them's you!", "* (If it goes wrong, walk out and in again. Everybody does.)"));
			Look(m, 464f, 148f, 50f, "* (Snow, neatly bagged. Somebody has written ARMS on one.)");
			Person(m, 'E', new DarkCast { Key = "FlinkaNine", Kind = Flinka, When = "spared:Flinka", Scenes = new[]
			{
				new DarkScene("* FLINKA: They were touching, they were, and nothing happened!", "* FLINKA: They're ice, I know they're ice, but still.") { When = "solved:nine" },
				Fluffy()[0],
			} });
			m.Step('e', null,
				new DarkScene("* TAGSBY: Someone's been putting these two together at NIGHT.", "* FLINKA: Maybe they like it.", "* TAGSBY: They're ICE, Flinka.", "* FLINKA: So's everybody.") { When = "!nine&!beat:Tagsby&spared:Flinka", Sets = "nine" },
				new DarkScene("* TAGSBY: Someone's been putting these two together at NIGHT.", "* TAGSBY: They're ICE. What would they even TALK about?") { When = "!nine&!beat:Tagsby", Sets = "nine" },
				new DarkScene("* (Somebody has drawn a heart round two of them.)") { When = "!nine", Sets = "nine" });
			var queue = ColdQueue.Make("nine", m, dice, new Point(6, 7), marks, pair, Spots(8, 6, 10, 3), 3, 4, 8);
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
			private static readonly RoomPiece[] art = Enumerable.Range(0, 6).Select(i => Big($"Fan{i}")).ToArray();
			private readonly Vector2 foot;
			private readonly int from;
			private readonly bool on;
			/// <param name="square">There are two sorts.</param>
			public Fan(string key, float x, float y, bool on, bool square = false) : base(key) => (foot, this.on, from) = (new Vector2(x, y), on, square ? 3 : 0);
			public override void Draw(int age) => art[from + (on ? age / 4 % 3 : 0)].Draw(foot, false);
			public override IEnumerable<PuzzleStep> Solution() => Enumerable.Empty<PuzzleStep>();
		}

		private static ChapterMap Shelf(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/shelf");
			var mine = Share(r, 1, 2);
			int nook = 7 + dice.Next(3), ice = nook + 6 + dice.Next(2), wide = 5 + dice.Next(3), far = ice + wide;
			var plan = new Plan(far + 9, 11).Fill(1, 7, far, 2).Fill(1, 6, 4, 3).Fill(nook, 5, 4, 2, 'n').Fill(ice, 7, wide, 2, 'y').Fill(far, 6, 7, 3).Fill(far + 3, 6, 2, 1, 'h').Fill(0, 7, 1, 2, '4').Set(far + 1, 6, 'c').Set(far + 2, 7, 'o');
			string[] rows = plan.Rows;
			// (That was only to know where it is)
			rows[7] = rows[7].Replace('o', '.');
			var m = new ChapterMap("shelf", Skin(dark, back: ColdSkin.Back.Stacks), rows);
			m.Way('4', "aisle");
			m.Hang(Big("Lift2"), 54f, 127f);
			Look(m, 72f, 118f, 16f,
				new DarkScene("* (The fourth light says: IT ISN'T CONNECTED. I'M JUST SHY.)") { When = "pressed" },
				new DarkScene("* (1: HERE. 2: UP. 3: PLEASE DON'T PRESS 3.)") { Ask = "* (There's a button for 3.)", Yes = "Press 3", No = "Don't", IfYes = new DarkScene("* (A fourth light comes on. It says: I ASKED NICELY.)") { Sets = "pressed" } });
			// What's too big for the other shelves: somebody's winter, and a thing or two of theirs
			m.Hang(Big("Jar"), (ice + wide / 2f) * T, 147f);
			Look(m, (ice - 0.8f) * T, 144f, 20f, "* (A jar of carrots. It'd last a snowman all winter. It has.)", "* (NOSES. DO NOT EAT YOUR FRIENDS'.)");
			float[] spots = { (nook + 5.1f) * T, nook * T - 26f };
			for (int i = 0; i < Math.Min(mine.Count, spots.Length); i++)
			{
				if (i == 1)
					Adrift(m, mine[i].art, spots[i], 178f);
				else
					m.Hang(Big(mine[i].art), spots[i], 147f);
				Look(m, spots[i], i == 1 ? 176f : 144f, 30f, i == 0 ? "* (From up here you can see they've ironed the wrapping.)" : "* (Yours. It looks bigger when it's not being used.)");
			}
			m.With(new Fan("fan", nook * T + 40f, 104f, !dark));
			m.Hang(Big("WarmBack"), (far + 4) * T, 123f);
			Look(m, (far + 4) * T, 122f, 30f,
				new DarkScene("* FLINKA: That's my spot, and it isn't hugging, it's leaning, it's different!") { When = "spared:Flinka" },
				new DarkScene("* (It's warm at the back. Somebody has left a cushion here.)"));
			m.Chests("coldshelf");
			m.With(new WarmthPuzzle("shelf", new Point(far + 2, 7)) { Chilled = Chill(dark), Warmed = new DarkScene("* (Ninety-eight point six again.)"), Wrong = Cracked("shelf") });
			return m;
		}

		private static ChapterMap ColdRun(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/run");
			// A warm patch lies between the wind and the ice, and leaves one lane past it: some days the near one, some days the far
			int nook = 4 + dice.Next(2), pipe = nook + 4, ice = pipe + 6, wide = 4 + dice.Next(2), far = ice + wide;
			bool near = dice.Chance(0.5f);
			var plan = new Plan(far + 13, 11).Fill(1, 7, far, 3).Fill(2, 6, 3, 4).Fill(nook, 4, 4, 2, 'n').Fill(nook + 1, 6, 2, 1, 'w')
				.Fill(pipe, near ? 7 : 8, 4, 2, 'h').Fill(ice, 7, wide, 3, 'y').Fill(far, 6, 7, 4).Fill(far + 4, 7, 2, 2, 'h')
				.Fill(far + 7, 7, 5, 2).Fill(far + 9, 7, 1, 2, 'G').Fill(0, 7, 1, 2, '5').Fill(far + 12, 7, 1, 2, '6').Set(2, 6, 'S').Set(far + 2, 6, 'E').Set(far + 7, 7, 'H');
			var m = new ChapterMap("coldrun", Skin(dark, back: ColdSkin.Back.Plates), plan.Rows) { Lively = true };
			m.Way('5', "aisle").Way('6', "quiet").Gate("beat:Halfdan|spared:Halfdan", "* (Frozen shut, round somebody.)");
			m.Say('S', "* (There's a draught, and a drip.)\n* (You feel warm, and sorry.)");
			m.With(new Fan("fan2", nook * T + 40f, 84f, !dark, true));
			m.Hang(Big("Pipes"), (pipe + 2) * T, 146f).Hang(Big("Stove"), (far + 5) * T, 127f).Hang(Big("FishRail"), (ice + wide / 2f) * T, 147f);
			Look(m, (ice + 0.4f) * T, 144f, 20f, "* (Fish, hung up to dry a long time ago. And one mitten.)", "* (The mitten's label says: ALSO FISH.)");
			m.Hang(Big("Caution"), (ice - 1f) * T, 196f);
			Look(m, (ice - 1f) * T, 194f, 26f, "* (CAUTION. FLOOR MAY BE THINNER THAN IT LOOKS. SO MAY STAFF.)");
			Person(m, 'E', new DarkCast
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
			Person(m, 'H', new DarkCast
			{
				Key = "Halfdan", Kind = Halfdan, When = "!beat:Halfdan&!spared:Halfdan",
				Scenes = new[]
				{
					new DarkScene("* HALFDAN: You're as bad as the wall. Come back when you're a stove.") { When = "met:Halfdan&cold" },
					new DarkScene("* (He's stuck fast. You're not exactly cold.)") { When = "met:Halfdan", Then = close },
					new DarkScene("* HALFDAN: CHAAAAAAAAAAAAAA-", "* HALFDAN: ...sorry. Froze in the middle of a word. Nine hundred years ago.", "* HALFDAN: Did we win?")
					{
						Sets = "met:Halfdan", Ask = "* (He's also in the middle of a door.)", Yes = "You won", No = "No idea",
						IfYes = new DarkScene("* HALFDAN: Ha! ...Who's we?"),
						IfNo = new DarkScene("* HALFDAN: Me neither. I was hoping it'd be a nice surprise."),
					},
				},
			});
			m.With(new WarmthPuzzle("run", new Point(far + 6, 8)) { Warm = true, Chilled = Chill(dark), Warmed = new DarkScene("* (Ninety-eight point six again.)"), Wrong = Cracked("run") });
			m.Foes.AddRange(RoomFoes.Pick(r, "cold/run", 1, ObjectFamily.Door));
			return m;
		}

		// ---------------------------------------------------------------- the bucket

		/// <param name="only">Why it has to be through here, says Tagsby.</param>
		/// <param name="taken">He can be taken along, and has to be.</param>
		private static ChapterMap Quiet(bool dark, string from, string to, string only, bool taken = false)
		{
			// (Nothing in here is up to the dice. It's always the same)
			var plan = new Plan(17, 11).Fill(1, 6, 2, 2).Fill(3, 5, 11, 4).Fill(11, 9, 2, 1).Fill(0, 6, 1, 2, '6').Fill(11, 10, 2, 1, '7').Fill(2, 6, 1, 2, 'e').Set(13, 5, 'A');
			if (taken)
				plan = new Plan(17, 14).Fill(1, 6, 2, 2).Fill(3, 5, 11, 4).Fill(11, 9, 2, 4).Fill(0, 6, 1, 2, '6').Fill(11, 13, 2, 1, '7').Fill(11, 10, 2, 1, 'G').Fill(2, 6, 1, 2, 'e').Set(13, 5, 'A');
			var m = new ChapterMap("quiet", Skin(dark, ColdSkin.Wall.Paper, back: ColdSkin.Back.Paper), plan.Rows);
			m.Way('6', from).Way('7', to);
			m.Hang(Big("Heights"), 118f, 109f);
			Look(m, 118f, 106f, 40f, "* (Pencil marks, up the frame. Heights. They go up all winter.)", "* (Then one very low, in red. It says: STILL COUNTS.)");
			m.Stand(Big("HatStand", 20, 10), 74f, 112f, true, "* (A hat on a stand. It's been brushed today.)", "").Stand(Big("Dresser", 50, 12), 200f, 113f, true, "* (The good carrots. She's kept the receipt.)", "");
			m.Stand(Big("Armchair", 40, 14), 214f, 152f, true, "* (It faces the bucket.)", "");
			Lamp(m, 162f, 72f, 152f, dark);
			if (taken)
			{
				m.Gate("carry", "* (You get as far as the door.)\n* (RETURNS: 1, said the form. ACTION: nothing yet.)");
				var here = new Vector2(158f, 158f);
				m.With(new Prop("bucket", Big("Bucket"), here, "!carry"));
				m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(here.X - 17f, here.Y - 16f, 34f, 20f))
				{
					When = "!carry",
					Scenes = new[]
					{
						new DarkScene("* (LUMPKIN. DO NOT SPILL. DO NOT DRINK. DO NOT STIR.)")
						{
							Ask = "* (He's going nowhere, in here.)", Yes = "Take him", No = "Leave him",
							IfYes = new DarkScene("* (You take him by the handle. He goes: slosh.)", "* (There's a sledge outside the back door. Of course there is.)") { Sets = "carry&touches+1" },
						},
					},
				});
			}
			else
				m.Stand(Big("Bucket", 30, 12), 158f, 158f, true, "* (LUMPKIN. DO NOT SPILL. DO NOT DRINK. DO NOT STIR.)", "");
			Person(m, 'A', new DarkCast { Key = "TagsbyHers", Kind = Tagsby, When = "!beat:Tagsby", Facing = 1, Scenes = new[] { taken ? new DarkScene("* TAGSBY: I didn't see that. I was looking at the HAT.", "* TAGSBY: He likes going FAST. I'm not saying that to anybody.") { When = "carry" } : null, new DarkScene("* TAGSBY: Quickly. Don't look at anything. I never do.", "* TAGSBY: I never look at the hat. It's a very good HAT.") }.Where(p => p != null).ToArray() });
			m.Step('e', null,
				new DarkScene(only, "* TAGSBY: Quickly. Don't look at anything. I never do.") { When = "!hers&!beat:Tagsby", Sets = "hers" },
				new DarkScene("* (There's no way round. The way on is through somebody's room.)") { When = "!hers", Sets = "hers" });
			return m;
		}

		private static ChapterMap LastQueue(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/last");
			// Four marks, and for once they're right up against each other
			int first = 6 + dice.Next(4), row = 5 + dice.Next(3);
			var marks = Enumerable.Range(0, 4).Select(i => new Point(first + i, row)).ToArray();
			var plan = new Plan(24, 10).Fill(1, 6, 3, 2).Fill(4, 4, 11, 5).Fill(15, 6, 8, 2).Fill(18, 5, 3, 1).Fill(0, 6, 1, 2, '7').Fill(23, 6, 1, 2, '8').Fill(3, 6, 1, 2, 'e').Fill(16, 6, 1, 2, 'G').Fill(17, 6, 1, 2, 'q').Set(19, 5, 'S');
			var m = new ChapterMap("queue", Skin(dark, glow: 260f, back: ColdSkin.Back.Sheet), plan.Rows);
			m.Way('7', "quiet").Way('8', "machine").Gate("solved:last", "* (Not until everybody's in line.)");
			m.Hang(Big("Portrait"), 162f, 92f).Hang(Big("Sign2"), 256f, 92f);
			Look(m, 162f, 86f, 70f, "* (A picture, as big as a door, with a sheet thrown over it.)", "* (Under the sheet there are two hands. They're holding on.)");
			Look(m, 256f, 86f, 40f, "* (THE QUEUE FOR MISS KEEPSAKE STARTS HERE. IT ALSO ENDS HERE.)", "* (The marks are drawn touching. It looks like a mistake.)");
			m.Say('S', "* (It's nearly warm in here.)\n* (You feel like holding on.)");
			var here = new[] { (Flinka, "spared:Flinka"), (Drifton, "spared:Drifton"), (Halfdan, "spared:Halfdan") };
			m.Step('e', null,
				new DarkScene("* FLINKA: These marks are too close, they're much too close!") { When = "spared:Flinka&!last1", Sets = "last1&last" },
				new DarkScene("* HALFDAN: That's how you stand in a shield wall.") { When = "spared:Halfdan&!last2", Sets = "last2&last" },
				new DarkScene("* DRIFTON: That's how you catch something...") { When = "spared:Drifton&!last3", Sets = "last3&last" },
				new DarkScene("* TAGSBY: It says touching. It's PRINTED. I can't argue with PRINT.") { When = "!beat:Tagsby&!last4", Sets = "last4&last" },
				new DarkScene("* (Four marks, and you.)", "* (You fetch some blocks. It isn't the same.)") { When = "beat:Tagsby&!spared:Flinka&!spared:Drifton&!spared:Halfdan&!last4", Sets = "last4&last" });
			var queue = ColdQueue.Make("last", m, dice, new Point(3, 6), marks, Array.Empty<Point>(), Spots(5, 5, 9, 3), 3, 4, 8);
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
		/// <param name="awake">He's come along, on his own feet, and that's what it's about.</param>
		private static ChapterMap Machine(DarkRecipe r, bool dark, char way, string from, int @long, bool awake = false)
		{
			Dice dice = r.Dice("cold/machine");
			int l = @long;
			float at = l * T;
			var plan = new Plan(l + 16, 11).Fill(1, 7, l, 2).Fill(l, 6, 11, 4).Fill(l + 11, 7, 4, 2).Fill(0, 7, 1, 2, way).Fill(l + 15, 7, 1, 2, '9').Fill(l + 12, 7, 1, 2, 'G').Fill(l + 2, 6, 1, 4, 'k').Set(l + 5, 8, 'A');
			if (awake)
				plan.Set(l + 3, 9, 'L');
			var m = new ChapterMap("machine", Skin(dark, ColdSkin.Wall.Works, back: ColdSkin.Back.Plates), plan.Rows);
			m.Way(way, from).Way('9', "fountain");
			m.Gate(BossDone, "* (Frozen shut. The hum gets louder when you touch it.)");
			m.Hang(Big("Works"), at + 170f, 130f);
			if (!dark)
				Light(m, at + 160f, 138f, 60f, 22f);
			Look(m, at + 160f, 124f, 40f, dark ? "* (Off. A bicycle's wired up to the lights. The seat's still warm. Well. Not cold.)" : "* (Fresh ice. One block a minute. Clunk.)");
			// All the ones that weren't him: a few, then a crowd
			var ones = new Queue<string>(Deck.Row(dice, new[] { "Square0", "Square1", "Square2", "Square3" }, 40));
			float x = 56f + dice.Next(12);
			for (int i = 0; x < at - 10f; i++)
			{
				string one = ones.Dequeue();
				m.Stand(Big(one, 24, 8), x, 142f + dice.Next(4), true, i % 3 == 1 ? "* (Nice try. Wrong everything else.)" : "* (Another bucket-shaped snowman.)", "");
				if (x > 120f && dice.Chance(0.7f))
					m.Hang(Big(dice.Pick(Enumerable.Range(0, 4).Select(n => "Square" + n).Where(n => n != one).ToArray())), x + 17f, 143f);
				x += Math.Max(30f, 58f - i * 8f) + dice.Next(6);
			}
			if (!awake)
				m.Stand(Big("Square0", 26, 10), at + 22f, 188f, true, "* (She's tried freezing the bucket. They all came out bucket-shaped.)", "");
			m.Stand(Big("Square3", 26, 10), at + 200f, 187f, true, "* (She's tried freezing the bucket. They all came out bucket-shaped.)", "").Stand(Big("Square2", 26, 10), at + 170f, 189f, true, "* (The label says: NEARLY.)", "");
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
				new DarkScene(new[] { dark ? "* (Something large turns over in the dark, and starts to hum.)" : null, "* MISS KEEPSAKE: That's close enough, dear.", "* MISS KEEPSAKE: I made a snowman once. I gave him my best hat.", "* MISS KEEPSAKE: Somebody hugged him. It took four seconds.", "* MISS KEEPSAKE: He's in the bucket." }.Where(p => p != null).ToArray()) { Sets = "met:Keepsake" },
			};
			foreach (DarkScene s in story.Skip(1).Take(4))
				s.Sets = "told";
			if (awake)
				story = new[]
				{
					new DarkScene("* MISS KEEPSAKE: Is he still there? Is he still all there?") { When = "met:Keepsake&told", Fights = true },
					// She's made forty of him. They all say that
					new DarkScene("* LUMPKIN: Hi! It's me!", "* MISS KEEPSAKE: Yes, dear. That's what the last one said.", "* LUMPKIN: Do you want to race?", "* MISS KEEPSAKE: ...", "* MISS KEEPSAKE: None of the others ever asked me that.")
					{
						Sets = "met:Keepsake&told",
						Then = new DarkScene("* MISS KEEPSAKE: You, there. How warm are you?", "* MISS KEEPSAKE: Then get away from him. Further. Further than that.", "* LUMPKIN: Are we racing? I'm racing!") { Fights = true },
					},
				};
			var her = new DarkCast { Key = "Keepsake", Kind = awake ? KeepsakePond : Keepsake, When = "!beat:Keepsake&!spared:Keepsake", Scenes = story };
			Person(m, 'A', her);
			if (awake)
				Person(m, 'L', new DarkCast { Key = "LumpkinHere", Kind = Lumpkin, When = "!beat:Keepsake&!spared:Keepsake", Facing = 1, Scenes = new[] { new DarkScene("* LUMPKIN: That's her! She taught me to race! She's the slow one!") } });
			m.Step('k', her, story.Skip(1).Select(s => new DarkScene(s.Pages) { When = "!told&!beat:Keepsake&!spared:Keepsake" + (s.When != null ? "&" + s.When : "&!met:Keepsake"), Sets = s.Sets, Then = s.Then }).ToArray());
			return m;
		}

		/// <summary>Where it ends. Everybody who was spared is there, and what they say is up to the map and to what became of her.</summary>
		/// <param name="up">She was spared; <paramref name="down"/>: she wasn't.</param>
		/// <param name="lumpkin">When he's there.</param>
		private static ChapterMap Ending(string from, string up, string down, Dictionary<string, DarkScene[]> says, params DarkScene[] steps) => Ending(from, up, null, down, says, steps);

		private static ChapterMap Ending(string from, string up, string lumpkin, string down, Dictionary<string, DarkScene[]> says, params DarkScene[] steps)
		{
			var plan = new Plan(20, 13).Fill(6, 4, 8, 1).Fill(4, 5, 12, 5).Fill(9, 10, 2, 2).Fill(9, 12, 2, 1, '9').Fill(8, 5, 4, 1, 'f').Set(9, 5, 'F').Fill(9, 10, 2, 1, 'e')
				.Set(5, 6, 'A').Set(8, 7, 'L').Set(5, 8, 'E').Set(14, 6, 'H').Set(12, 7, 'Y').Set(14, 9, 'B');
			// (Even with the power out there's light enough here)
			var m = new ChapterMap("fountain", Skin(false, ColdSkin.Wall.Night, back: ColdSkin.Back.Hills), plan.Rows);
			m.Way('9', from);
			void After(char mark, string who, FoeKind kind, string when, int facing) =>
				Person(m, mark, new DarkCast { Key = who + "After", Kind = kind, When = when, Facing = facing, Scenes = says[who] });
			After('A', "Keepsake", Keepsake, up, 1);
			if (lumpkin != null)
				After('L', "Lumpkin", Lumpkin, lumpkin, 1);
			After('E', "Flinka", Flinka, "spared:Flinka", 1);
			After('H', "Halfdan", Halfdan, "spared:Halfdan", -1);
			After('Y', "Drifton", Drifton, "spared:Drifton", -1);
			After('B', "Tagsby", Tagsby, "spared:Tagsby", -1);
			m.Step('e', null, steps);
			return m;
		}

		/// <summary>The warehouse's: they pour him out, and pack him.</summary>
		private static ChapterMap Packed()
		{
			const string Up = "spared:Keepsake", Down = "beat:Keepsake";
			// Everybody who's there says their bit, one after another
			DarkScene Say(int n, string who, params string[] pages) => new(pages) { When = $"{Up}&!back{n}" + (who == null ? "" : "&spared:" + who), Sets = "back" + n };
			return Ending("machine", Up, Up, Down, new()
			{
				["Keepsake"] = new[] { new DarkScene("* MISS KEEPSAKE: It was him all the time. He was only ever water.", "* MISS KEEPSAKE: Mind the step. And... come here a moment. Quickly.", "* MISS KEEPSAKE: There.") },
				["Lumpkin"] = new[] { new DarkScene("* LUMPKIN: Hi! Do you run? You look like you run!") },
				["Flinka"] = new[]
				{
					new DarkScene("* FLINKA: The best four seconds, he says, he says do it again!") { When = Up },
					new DarkScene("* FLINKA: The humming stopped. Everything's dripping.", "* FLINKA: Somebody hold the bucket, please, I can't, I'm warm."),
				},
				["Halfdan"] = new[]
				{
					new DarkScene("* HALFDAN: AAAAAAAARGE!", "* HALFDAN: There. That's been stuck in there for ages.") { When = Up },
					new DarkScene("* HALFDAN: I had the rest of the word ready.", "* HALFDAN: It doesn't seem the moment."),
				},
				["Drifton"] = new[]
				{
					new DarkScene("* DRIFTON: I've given him my umbrella. I'm not crying. I'm...") { When = Up },
					new DarkScene("* DRIFTON: Give him here.", "* DRIFTON: Does anyone know how much of him was snow..."),
				},
				["Tagsby"] = new[]
				{
					new DarkScene("* TAGSBY: Final count. I make it {touches}. Then the packing.", "* TAGSBY: I lost count at the PACKING.") { When = Up },
					new DarkScene("* TAGSBY: Three feet, everybody.", "* TAGSBY: ...Please? Somebody say three feet."),
				},
			},
				Say(1, null, "* LUMPKIN: How long was I a bucket?", "* MISS KEEPSAKE: A while, dear.", "* LUMPKIN: Did I miss anything?"),
				Say(2, "Drifton", "* DRIFTON: No."), Say(3, "Halfdan", "* HALFDAN: Nothing."), Say(4, "Flinka", "* FLINKA: We mostly stood about."),
				Say(5, "Flinka", "* LUMPKIN: Good! Do it again, I'm here now!"),
				Say(6, "Drifton", "* DRIFTON: You used to be the tall one...", "* LUMPKIN: You used to have two eyebrows!"),
				new DarkScene("* (Nobody's here but the bucket. Somebody left the lid off.)") { When = $"{Down}&!back1", Sets = "back1" });
		}
	}
}
