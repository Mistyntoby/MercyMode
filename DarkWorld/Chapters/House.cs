using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using MercyMode.Battle.Encounters;
using Terraria;
using Terraria.ID;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// The Empty House: any room somebody lives in. The furniture has laid the table for its Owner every night since the house
	/// was built, and the Owner only ever drops by to throw things in a chest. So the grandfather clock stopped the evening,
	/// until they sit down to dinner. (It's the player's house. They're the Owner. Nobody says so until the clock does.)
	/// </summary>
	public sealed class EmptyHouse : DarkChapter
	{
		public override string Title => "The Empty House";

		public override float Score(DarkRecipe r)
		{
			// Any room can be somebody's; the more of a home it is, the surer
			float s = 2f;
			foreach (ObjectFamily f in new[] { ObjectFamily.Seat, ObjectFamily.Table, ObjectFamily.Bed, ObjectFamily.Clock, ObjectFamily.Light, ObjectFamily.Storage, ObjectFamily.Door })
				s += r.Has(f) ? 1.5f : 0f;
			return s;
		}

		public override string Arrival(DarkRecipe r) => r.Has(ObjectFamily.Clock)
			? "* (You fell into a strange, dark place.)\n* (A clock ticks. It won't move.)"
			: "* (You fell into a strange, dark place.)\n* (It smells like dinner.)";

		private static readonly TileSkin skin = new("MercyMode/DarkWorld/Tiles/House");
		private static readonly FlatSkin bare = new("MercyMode/DarkWorld/Tiles/House", new Color(127, 119, 173), new Color(101, 92, 149), new Color(84, 76, 128));
		private static RoomPiece Big(string name, int width = 0, int deep = 0) => new("House/" + name, width, deep);
		private const string TockDone = "beat:Tock|spared:Tock";

		public override DarkPlace Build(DarkRecipe r)
		{
			// The bigger the room was, the longer the house
			int wings = r.Size < 140 ? 1 : r.Size < 420 ? 2 : 3;
			var rooms = new List<DarkMap> { FrontHall(r) };
			// Ways out are numbered along the route: 1 out of the hall, and so on
			char way = '1';
			string before = "hall";
			string Next(int i) => i < wings ? $"wing{i + 1}" : "dining";
			for (int i = 0; i < wings; i++)
			{
				rooms.Add(Wing(r, i, wings, before, way, Next(i + 1), (char)(way + 1)));
				before = $"wing{i + 1}";
				way++;
			}
			rooms.Add(Dining(r, before, way));
			rooms.Add(ClockRoom(r));
			rooms.Add(Fountain(r));
			return new DarkPlace("hall", rooms);
		}

		// ---------------------------------------------------------------- the rooms

		private static ChapterMap FrontHall(DarkRecipe r)
		{
			// The Owner's own room, with everything in it grown up: what they have, in the order it stands in up there, what the
			// house keeps anyway so that it's never bare, and lines where something's missing
			Dice dice = r.Dice("house/hall");
			var row = furniture.Where(p => r.Has(p.family)).ToList();
			var extra = new Queue<Piece>(dice.Shuffle(fillers).Where(f => row.All(p => p.art != f.art)));
			while (row.Count < 4)
				row.Add(extra.Dequeue());
			var missing = furniture.Where(p => p.always && !r.Has(p.family)).Take(row.Count > 4 ? 1 : 2).ToList();
			var order = row.Select(p => (p, has: true)).Concat(missing.Select(p => (p, has: false)))
				.Select(o => (o.p, o.has, at: r.First(o.p.family)?.Along ?? dice.Float())).OrderBy(o => o.at).ToList();

			// The footman has his own place in it: next to the clock, or to where it was
			int clock = order.FindIndex(o => o.p.art == "Clock"), seat = clock < 0 ? dice.Between(1, order.Count - 1) : clock + (dice.Chance(0.5f) ? 1 : 0);
			float x = 66f, him = 0f;
			int gap = dice.Next(order.Count);
			var places = new List<(Piece p, bool has, float x, float foot)>();
			for (int i = 0; i <= order.Count; i++)
			{
				if (i == seat)
				{
					// (Wide enough for the window over him, if there's no other place for it)
					him = x + 41f;
					x += 82f;
				}
				if (i == order.Count)
					break;
				Piece p = order[i].p;
				places.Add((p, order[i].has, x + p.wide / 2f, 112f + p.deep - 14f + dice.Next(6)));
				x += p.wide + (i == gap ? 8 + dice.Next(7) : dice.Next(5));
			}

			// Then the floor, as wide as all that. The light comes down where it reaches further out than the wall does
			int first = 3, last = (int)Math.Ceiling(x / DarkMap.Tile), far = last + 3 + dice.Next(2), wide = far + 4;
			int from = dice.Between(0, 1), low = r.Has(ObjectFamily.Station) ? 10 : dice.Between(9, 10), door = dice.Between(first + 5, last - 3), tuck = dice.Between(0, 3);
			var rows = new List<string>();
			string Line(int a, int b) => new string('#', a) + new string('.', b - a + 1) + new string('#', wide - b - 1);
			for (int y = 0; y < 5; y++)
				rows.Add(new string('#', wide));
			for (int y = 5; y <= low; y++)
				rows.Add(Line(first + (y == low ? tuck : 0), y < 6 + from ? last : y == low && low == 10 ? far - 3 : y < 7 + from ? last + 2 : far));
			for (int y = 0; y < 2; y++)
				rows.Add(Line(door, door + 1));
			bool turned = dice.Chance(0.5f);
			// (Turned round, everything's place is counted from the other side)
			float X(float at) => turned ? wide * DarkMap.Tile - at : at;
			void Mark(int y, float at, char c) => rows[y] = rows[y].Remove((int)(at / DarkMap.Tile), 1).Insert((int)(at / DarkMap.Tile), c.ToString());
			float light = (far - 1) * DarkMap.Tile - 10f;
			Mark(8, light, 'P');
			Mark(6, him, 'A');
			rows[^1] = rows[^1].Replace('.', '1');
			if (turned)
				rows = rows.Select(l => new string(l.Reverse().ToArray())).ToList();

			var m = new ChapterMap("hall", bare, rows.ToArray()) { LightSize = 0.5f, LightTint = new Color(206, 186, 255) };
			m.Way('1', "wing1");
			var things = new Dresser(m, r.Dice("house/walls"));
			things.Take(X(light), 230f, 62f, 240f);
			things.Take(X(him), 135f, 56f, 70f);
			foreach ((Piece p, bool has, float at, float foot) in places)
			{
				if (has)
					m.Stand(Big(p.art, p.wide, p.deep), X(at), foot, true, p.text, "");
				else
					m.Sketch(Big(p.art, p.wide, p.deep), X(at), foot, 100f, p.without);
				things.Take(X(at), foot, p.wide + 6f, p.tall);
			}

			// The corner that's furthest from the way out
			float path = (door + 1) * DarkMap.Tile, bottom = (low + 1) * DarkMap.Tile, corner = path > 200f ? 108f + tuck * DarkMap.Tile : last * DarkMap.Tile - 50f;
			bool bed = places.Any(p => p.p.art == "Bed" && Math.Abs(p.x - corner) < 62f);
			if (r.Has(ObjectFamily.Station) && !bed)
				m.Stand(Big("Bench", 68, 16), X(corner), bottom - 14f, true, "* (The first things you ever made.)\n* (They've been kept nice.)", "");
			else
				m.Stand(Big("Pot", 26, 10), X(corner + (corner < path ? -16f : 16f)), bottom - 13f, true, "* (A sunflower. It's facing the\nwindow. It's always this time.)", "");
			float rug = path + (corner < path ? 1f : -1f) * dice.Between(-8, 34);
			if (Math.Abs(rug - corner) < 80f)
				rug = corner + Math.Sign(path - corner) * 80f;
			// (Clear of the light, too)
			rug = Math.Min(rug, light - 86f);
			m.Hang(Big("Rug"), X(rug), bottom - 9f, "* (WELCOME HOME, OWNER.)\n* (Nobody has worn it out.)");

			// Up on the wall, over the low ones. The window goes first: it's the room's one view
			float left = turned ? X(x + 4f) : 54f, right = turned ? X(54f) : x + 4f;
			float Over(string art) => X(places.Where(p => p.p.art == art).Select(p => p.x).DefaultIfEmpty(him).First());
			things.Hang(Big("Window"), 78f, 72f, Over("Table"), 63f + dice.Next(2), left, right);
			if (!things.Hang(Big("Shelf"), 64f, 48f, Over("Chest"), 52f - dice.Next(4), left, right))
				things.Hang(Big("Picture"), 40f, 46f, Over("Chest"), 54f + dice.Next(5), left, right);
			things.Hang(Big("Lantern"), 22f, 96f, Over("Bed") + 8f, 40f + dice.Next(5), left - 20f, right + 10f);

			// And what's left of the wall behind it all, and the sky
			foreach ((string art, float at, float y) in new[] { ("BoardsRight", far * DarkMap.Tile + 48f, 106f), ("BoardsLeft", 27f, 214f) })
			{
				m.Behind(Big(turned == (art == "BoardsRight") ? "BoardsLeft" : "BoardsRight"), X(at), y);
				things.Take(X(at), y, 64f, 96f);
			}
			things.Take(m.PixelW / 2f, 100f, x - 40f, 100f);
			things.Strew(d => Big((d.Chance(0.45f) ? "Star" : "Spark") + d.Next(3)), 11, 17f, 9f);
			m.Put('A', new DarkCast
			{
				Key = "Settley", Kind = Settley, When = "!beat:Settley",
				Scenes = new[]
				{
					new DarkScene("* SETTLEY: Dinner is through the\nwing. Do wipe your feet.") { When = "spared:Settley" },
					new DarkScene("* SETTLEY: The wing is\ndown the path.", "* SETTLEY: I'd show you the way,\nbut I'm holding the hall.") { When = "met:Settley" },
					new DarkScene("* SETTLEY: Good evening. It is\nalways evening.", "* SETTLEY: I am the footman.\nAlso the chair.",
						"* SETTLEY: The clock went out to\nstop the evening. He's thorough.", "* SETTLEY: We're expecting the\nOwner for dinner. Any night now.")
					{
						Sets = "met:Settley",
						Ask = "* Are you the guest?", Yes = "I guess", No = "I'm not",
						IfYes = new DarkScene("* SETTLEY: Splendid. Then I must\nannounce you. LOUDLY.") { Fights = true },
						IfNo = new DarkScene("* SETTLEY: Ah. A burglar, then.\nIt's all down the path."),
					},
				},
			});
			return m;
		}

		/// <summary>Furniture that stands along the back.</summary>
		/// <param name="always">Missed when it isn't there.</param>
		private sealed record Piece(string art, int wide, int deep, int tall, ObjectFamily family, string text, string without, bool always);

		private static readonly Piece[] furniture =
		{
			new("Clock", 42, 14, 110, ObjectFamily.Clock, "* (A clock with nobody in it.)\n* (He's gone to stop the evening.)", "* (Where a clock would go.)\n* (It's ticking anyway.)", true),
			new("Bed", 52, 44, 86, ObjectFamily.Bed, "* (Your bed. It's been made.)\n* (It's been made every day.)", "* (Where a bed would go.)\n* (Then you'd stay the night.)", true),
			new("Table", 62, 14, 62, ObjectFamily.Table, "* (Your table, laid for one.)\n* (It's only for practice.)", "* (Where a table would go.)\n* (They dust it every day.)", true),
			new("Chest", 58, 14, 58, ObjectFamily.Storage, "* (Your chest. It's locked.)\n* (You never lock it.)", "* (Where a chest would go.)\n* (You keep it all in your pockets.)", true),
			new("Bookcase", 52, 14, 84, ObjectFamily.Book, "* (Every book you've ever put here.)\n* (None of them has been opened.)", "* (Where a bookcase would go.)\n* (A gap for things to read.)", true),
			new("Statue", 38, 14, 100, ObjectFamily.Statue, "* (Your statue. It salutes when\nyou leave. You've never seen it.)", "", false),
		};

		/// <summary>What the house has whether they do or not.</summary>
		private static readonly Piece[] fillers =
		{
			new("Dresser", 50, 14, 88, ObjectFamily.Other, "* (A mirror. It shows the room.)\n* (It's being polite about you.)", "", false),
			new("Stove", 54, 14, 122, ObjectFamily.Other, "* (Something's been simmering here\nsince before you moved in.)", "", false),
			new("Boxes", 54, 14, 80, ObjectFamily.Other, "* (UNPACK ME, it says. It's been\ncrossed out, and written again.)", "", false),
			new("Statue", 38, 14, 100, ObjectFamily.Other, "* (Armour. It isn't yours.)\n* (It doesn't think so either.)", "", false),
		};

		private static ChapterMap Wing(DarkRecipe r, int i, int of, string back, char west, string next, char east)
		{
			// A house that's half underground has rooms nobody built
			bool grown = r.Depth > 0.35f && i > 0;
			bool last = i == of - 1;
			string name = $"wing{i + 1}";
			// The watchman's in the first one, and the lady with the chest in the last
			string holds = (last ? "cC" : "") + (i == 0 ? "E" : "") + (i == 1 ? "S" : "") + "Z";
			var maker = new RoomMaker
			{
				Shape = grown ? RoomMaker.Style.Cave : i % 2 == 1 ? RoomMaker.Style.Walk : RoomMaker.Style.Hall,
				Width = 26 + 4 * Math.Min(3, r.Size / 150), Height = 18 + (i % 2) * 2, West = west.ToString(), East = east.ToString(),
				Holds = holds, Clutter = r.Has(ObjectFamily.Light) ? "oBbpt" : "oBbp", Lots = 4 + i, Carpet = i == 0,
			};
			var m = new ChapterMap(name, skin, maker.Make(r, "house/" + name)) { Lively = true };
			m.Way(west, back).Way(east, next);
			m.Say('B', "* (A crate of things to sort later.)", "* (It's been later for years.)");
			m.Say('b', "* (Books. All of them are half read.)");
			m.Say('p', "* (A pot. There's a coin in it.)", "* (You leave the coin.)");
			m.Say('S', "* (The hallway goes on and on.)\n* (You feel like someone's home.)");
			Dice dice = r.Dice("house/props" + i);
			var things = r.Objects.Where(o => o.Id > 0).ToList();
			if (things.Count > 0)
			{
				RoomObject o = dice.Pick(things);
				m.Put('Z', o, new DarkScene(o.Count > 1 ? $"* (There were {o.Count} of these upstairs.)\n* (This one's asleep.)" : "* (There's one just like it upstairs.)\n* (This one's asleep.)"));
			}
			if (i == 0)
				m.Put('E', Watchman(r));
			if (last)
			{
				m.Chests("house");
				m.Put('C', LadyClasp(r));
			}
			m.Foes.AddRange(RoomFoes.Pick(r, name, 2 + (r.Size > 300 ? 1 : 0), ObjectFamily.Door));
			return m;
		}

		private static DarkCast Watchman(DarkRecipe r) => new()
		{
			Key = "Unblink", Kind = Unblink, When = "!beat:Unblink",
			Scenes = new[]
			{
				new DarkScene("* UNBLINK: I closed my eye. Once.\nFor a second. It was lovely.") { When = "spared:Unblink" },
				new DarkScene(r.Night ? "* UNBLINK: Halt! Night watch." : "* UNBLINK: Halt! Night watch.\nIt's day up there? Not here.", "* UNBLINK: Nobody gets past me.\nI haven't blinked since the move.")
				{
					Ask = "* (His eye is very, very red.)", Yes = "Stare", No = "Walk on",
					IfYes = new DarkScene("* UNBLINK: Oh, you want a\nstaring contest?") { Fights = true },
					IfNo = new DarkScene("* UNBLINK: ...You may pass.\nI'll be watching. It's my job."),
				},
			},
		};

		private static DarkCast LadyClasp(DarkRecipe r)
		{
			// She's been through the real chest
			string prize = r.Loot.Select(n => ItemID.Search.TryGetId(n, out int id) ? Lang.GetItemNameValue(id) : "").FirstOrDefault(n => n.Length is > 0 and <= 22);
			return new DarkCast
			{
				Key = "Clasp", Kind = Clasp, When = "!beat:Clasp",
				Scenes = new[]
				{
					new DarkScene("* LADY CLASP: Take what's in the\nlittle chest, darling. On me.") { When = "spared:Clasp" },
					new DarkScene("* LADY CLASP: Darling! Browse!\nTouch nothing.",
						prize != null ? $"* LADY CLASP: I have it all. Even\na {prize}." : "* LADY CLASP: The Owner gives me\nEVERYTHING. Never says a word.")
					{
						Ask = "* LADY CLASP: Care to trade?", Yes = "Trade", No = "No thanks",
						IfYes = new DarkScene("* LADY CLASP: Lovely. I'll have\nyou, and you'll have a scar.") { Fights = true },
						IfNo = new DarkScene("* LADY CLASP: Then mind the\ntongue on your way out. The what?"),
					},
				},
			};
		}

		private static ChapterMap Dining(DarkRecipe r, string back, char west)
		{
			var m = new ChapterMap("dining", skin, new[]
			{
				"##########################",
				"###########888############",
				"###########...############",
				"###########...############",
				"####..................####",
				"####t................t####",
				"####...rrrrrrrrrrrr...####",
				"###....rZrrrrrrrrYr....###",
				"1......rrrrrrrrrrrr....###",
				"1......rrrrrTrrrrrr....###",
				"1......rrrrrrrrrrrr....###",
				"###....rrrrrrrrrrrr....###",
				"###....rrrrrrrrrrrr....###",
				"####.....K......W.....####",
				"####b................p####",
				"####........S.........####",
				"##########################",
			}.Select(s => s.Replace('1', west)).ToArray());
			m.Way(west, back).Way('8', "clock");
			m.Say('b', "* (Cookbooks. All of them say\n\"serves one\".)").Say('p', "* (Someone put flowers in this.)\n* (Someone changes them.)");
			m.Say('S', "* (The table is set for you.)\n* (You feel expected.)");
			RoomObject table = r.First(ObjectFamily.Table), seat = r.First(ObjectFamily.Seat);
			var laid = new DarkScene(table != null ? "* (Your own table. It's set for one,\nwith the good plates.)" : "* (You never did buy a table.)\n* (They've set the floor.)");
			if (table != null)
				m.Put('T', table, laid);
			else
				m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(m.Mark('T').X - 8f, m.Mark('T').Y - 14f, 16f, 14f)) { Scenes = new[] { laid } });
			foreach (char c in "ZY")
				m.Put(c, seat, new DarkScene("* (Nobody's ever sat in it.)\n* (The price is still on.)"));
			m.Put('K', new DarkCast
			{
				Key = "Knocks", Kind = Knocks, When = "!beat:Knocks", Facing = 1,
				Scenes = new[]
				{
					new DarkScene("* MR. KNOCKS: They let me IN.\nThrough a door. My OWN door.") { When = "spared:Knocks" },
					new DarkScene("* MR. KNOCKS: Knock knock.", "* MR. KNOCKS: I used to live here.\nBefore it was a house.",
						"* MR. KNOCKS: Every full moon I\ncome home. Someone always screams.")
					{
						Ask = "* (He's brought his own door.)", Yes = "Let him in", No = "Scream",
						IfYes = new DarkScene("* MR. KNOCKS: Really? You first!\nNo, you first! I INSIST!") { Fights = true },
						IfNo = new DarkScene("* MR. KNOCKS: Yes. Like that."),
					},
				},
			});
			m.Put('W', new DarkCast
			{
				Key = "Surge", Kind = Surge, When = "!beat:Surge",
				Scenes = new[]
				{
					new DarkScene("* SURGE: Dude. The king says you're\nin the will now.") { When = "spared:Surge" },
					new DarkScene("* SURGE: The king is hungry. The\nking is ALWAYS hungry.", "* SURGE: He ate me in, like, spring?\nNow I drive.")
					{
						Ask = "* (The king is looking at you.)", Yes = "Bow", No = "Back away",
						IfYes = new DarkScene("* SURGE: Oh, he LIKES you!\nHold on to something!") { Fights = true },
						IfNo = new DarkScene("* SURGE: Smart. He's still\ndigesting a goldfish."),
					},
				},
			});
			return m;
		}

		private static ChapterMap ClockRoom(DarkRecipe r)
		{
			var m = new ChapterMap("clock", skin,
				"####################",
				"########999#########",
				"########...#########",
				"########...#########",
				"########GGG#########",
				"####............####",
				"####...rrrrr....####",
				"###o...rrArr...o####",
				"###....rrrrr....####",
				"###....rrrrr....####",
				"###o...rrrrr...o####",
				"###t...rrrrr...t####",
				"####...rrrrr....####",
				"########...#########",
				"########...#########",
				"########888#########");
			m.Way('8', "dining").Way('9', "fountain");
			m.Gate(TockDone, "* (Shut tight. The clock is watching.)");
			string when = r.Night ? "It is always half past seven." : "It is half past seven. It stays so.";
			m.Put('A', new DarkCast
			{
				Key = "Tock", Kind = Tock, When = "!beat:Tock&!spared:Tock",
				Scenes = new[]
				{
					new DarkScene("* OLD TOCK: Sit down.\nThe soup is getting cold.") { When = "met:Tock", Then = new DarkScene
					{
						Ask = "* (Get past him?)", Yes = "Fight on", No = "Not yet",
						IfYes = new DarkScene { Fights = true },
					} },
					new DarkScene($"* OLD TOCK: {when}", "* OLD TOCK: I stopped it there. The\nOwner is only a LITTLE late.",
						"* OLD TOCK: They come. They empty\ntheir pockets. They leave.", "* OLD TOCK: Eleven seconds, on\naverage. I count everything.",
						"* OLD TOCK: Not tonight. Tonight\nyou'll STAY for dinner. OWNER.")
					{
						Sets = "met:Tock", Fights = true,
					},
				},
			});
			return m;
		}

		private static ChapterMap Fountain(DarkRecipe r)
		{
			var m = new ChapterMap("fountain", skin,
				"######################",
				"######################",
				"######################",
				"#######........#######",
				"####....ffFff.....####",
				"###................###",
				"###..A..........D..###",
				"##...o..........o...##",
				"##..................##",
				"##...o..........o...##",
				"###................###",
				"####.....rrr......####",
				"#########...##########",
				"#########...##########",
				"#########999##########");
			m.Way('9', "clock");
			m.Put('A', new DarkCast
			{
				Key = "TockAfter", Kind = Tock, When = "spared:Tock", Facing = 1,
				Scenes = new[]
				{
					new DarkScene("* OLD TOCK: Seven thirty-one. I had\nforgotten it came next.", "* OLD TOCK: Go on, then. Out.\nHouses are for leaving, too.", "* OLD TOCK: But stay for twelve\nseconds next time. For me."),
				},
			});
			m.Put('D', new DarkCast
			{
				Key = "SettleyAfter", Kind = Settley, When = "spared:Settley",
				Scenes = new[]
				{
					new DarkScene("* SETTLEY: The Owner, leaving!\nThe Owner, LEAVING!", "* SETTLEY: ...I've waited years to\nannounce that properly.") { When = "spared:Tock" },
					new DarkScene("* SETTLEY: It's very quiet without\nthe ticking."),
				},
			});
			return m;
		}

		// ---------------------------------------------------------------- who lives there

		private const string Art = "MercyMode/DarkWorld/Foes/";
		public static readonly FoeKind Settley = new() { Key = "Settley", Name = "SETTLEY", Tough = 1.3f, Sprite = Art + "Chair", Fight = () => new SettleyEnemy() };
		public static readonly FoeKind Unblink = new() { Key = "Unblink", Name = "UNBLINK", Tough = 1.3f, Gait = Gait.Float, Sprite = Art + "Eye", Fight = () => new UnblinkEnemy() };
		public static readonly FoeKind Clasp = new() { Key = "Clasp", Name = "LADY CLASP", Tough = 1.7f, Strong = 1.1f, Sprite = Art + "Mimic", Fight = () => new ClaspEnemy() };
		public static readonly FoeKind Knocks = new() { Key = "Knocks", Name = "MR. KNOCKS", Tough = 1.5f, Sprite = Art + "Zombie", Fight = () => new KnocksEnemy() };
		public static readonly FoeKind Surge = new() { Key = "Surge", Name = "SURGE", Tough = 2f, Strong = 1.1f, Gait = Gait.Hop, Sprite = Art + "Slime", Fight = () => new SurgeEnemy() };
		public static readonly FoeKind Tock = new() { Key = "Tock", Name = "OLD TOCK", Tough = 4f, Strong = 1.2f, Boss = true, Sprite = Art + "Clock", Fight = () => new TockEnemy() };
	}

	public class SettleyEnemy : DarkEnemy
	{
		private static readonly Color Brass = new(255, 200, 70), Ring = new(255, 240, 180);

		protected override string Arrival => "* SETTLEY rang himself in!";
		protected override string CheckText => "* Waited so long that he became the chair.";
		protected override string[] Bubbles => new[] { "Presenting... YOU!", "Do sit up straight.", "Your coat, please.", "[shake]DING![/shake]", "Whom shall I say is dodging?" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} asks whom he should announce.", "* {0} wants a name.", "Name", "Give him\na name",
				"* You give your name and three titles. {0} adds a fourth.", "* You say your name again. {0} heard you, thank you."),
			new("* {0} has waited up all night.", "* {0} is worn out.", "Offer seat", "Offer him\na seat",
				"* You offer {0} a seat. He's sitting in himself. He weeps.", "* {0} has one, thank you. He grew it."),
			new("* {0}'s foot has gone to sleep.", "* {0}'s foot is asleep.", "Wake foot", "Shake\nit",
				"* You shake his foot. {0} pretends it never happened.", "* You grab his foot. It was awake. It kicks."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			// The bell: rings with a way out
			() => new ClosingRing((p, v) => DarkShots.Pixel(p, v, Ring, 8f), Hard ? 58 : 74) { Count = 16, GapSize = 4 }.Lasting(TurnTicks),
			() => new LaneDash((p, v) => Shots.Item(ItemID.WoodenChair, p, v, 1f, 1f, new Vector2(16f)), Hard ? 42 : 56) { Speed = Hard ? 7.5f : 6.5f, AllowVertical = true }.Lasting(TurnTicks),
			() => new Bouncers((p, v) => Shots.Ball(p, v, Brass, 0.8f, 1.2f), Hard ? 22 : 30).Lasting(TurnTicks));
	}

	public class UnblinkEnemy : DarkEnemy
	{
		protected override string Arrival => "* UNBLINK sees you!";
		protected override string CheckText => "* Night watchman. Hasn't blinked since the move.";
		protected override string[] Bubbles => new[] { "I see you.", "I see EVERYTHING.", "Papers, please.", "[tremble]Must... not... blink.[/tremble]", "Move along!" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0}'s eye is dry as a bone.", "* {0} has a dry eye.", "Blow", "Make him\nblink",
				"* You blow, very softly. {0} blinks. Oh, that's good.", "* You blow. His eye was fine. Now it's watering."),
			new("* {0} saw something move over there.", "* {0} saw something.", "Patrol", "Go and\ncheck",
				"* You check. It was a sock. {0} writes it in his book.", "* You patrol. {0} has to watch you too now."),
			new("* {0} is falling asleep with his eye open.", "* {0} is dozing off.", "Take over", "Take his\nwatch",
				"* You take the lantern for a minute. {0} rests. A whole minute!", "* You reach for the lantern. {0} is wide awake."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new AimedBursts((p, v) => Shots.Blood(p, v, 1f, 0.8f), Hard ? 34 : 46) { Count = Hard ? 5 : 3, Speed = 2.4f }.Lasting(TurnTicks),
			// The lantern's beam
			() => new Beam { Every = Hard ? 62 : 80, Warn = Hard ? 36 : 44, Color = new Color(255, 230, 120) }.Lasting(TurnTicks),
			() => new Swoopers((p, v) => Shots.Npc(NPCID.DemonEye, p, v, 0.7f, 0.9f, new Vector2(14f)), Hard ? 24 : 34).Lasting(TurnTicks));
	}

	public class ClaspEnemy : DarkEnemy
	{
		private static readonly Color Gold = new(255, 215, 80);

		protected override string Arrival => "* LADY CLASP is open!";
		protected override string CheckText => "* Everything has its price. She has everything.";
		protected override string[] Bubbles => new[] { "No refunds!", "What tongue?", "Darling, you're DROOLING.", "[wave]Finest wares![/wave]", "Cash only." };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0}'s tongue is showing. She knows you saw.", "* {0}'s tongue is out.", "Look away", "Be polite\nabout it",
				"* You study the ceiling. {0} tucks it in. Not a word.", "* You look away. {0} thinks you're not listening."),
			new("* {0} names a ridiculous price.", "* {0} names a price.", "Haggle", "Talk her\ndown",
				"* You haggle for an hour. {0} hasn't had such fun in years.", "* You haggle over a compliment. {0} raises it."),
			new("* {0} is fishing for a compliment.", "* {0} wants flattery.", "Flatter", "Admire her\nhinges",
				"* You say you've never seen such hinges. {0} fans herself.", "* You flatter her lock. {0} says her eyes are up here."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new Jaws((p, v) => Shots.Ball(p, v, Color.White, 0.9f, 1.1f), Hard ? 66 : 84).Lasting(TurnTicks),
			() => new Lobs((p, v) => Shots.Item(ItemID.GoldCoin, p, v, 1.2f, 0.8f, new Vector2(10f)), Hard ? 22 : 30) { MakeSplash = (p, v) => Shots.Ball(p, v, Gold, 0.6f, 0.7f), Splash = 2 }.Lasting(TurnTicks),
			// Everything must go
			() => new Splitter((p, v) => Shots.Item(ItemID.Chest, p, v, 0.9f, 1f, new Vector2(16f)), (p, v) => Shots.Ball(p, v, Gold, 0.7f, 0.9f), Hard ? 40 : 52).Lasting(TurnTicks));
	}

	public class KnocksEnemy : DarkEnemy
	{
		protected override string Arrival => "* MR. KNOCKS knocked!";
		protected override string CheckText => "* Used to live here. Would like to again. Living, that is.";
		protected override string[] Bubbles => new[] { "Knock knock.", "Anyone home?", "After you!", "[shake]Hhhhome.[/shake]", "I brought a door." };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} knocks, and waits.", "* {0} is knocking.", "Answer", "Say \"come\nin\"",
				"* You say \"come in\". {0} has waited forty years for that.", "* You open the door. {0} is on your side of it."),
			new("* {0} can't remember which room was his.", "* {0} forgot his room.", "Remind", "Help him\nremember",
				"* You walk through it together. It was the kitchen! {0} beams.", "* You show {0} a room. He says he knows, he LIVED here."),
			new("* {0}'s bow tie came undone.", "* {0}'s tie is undone.", "Tie", "Tie it\nagain",
				"* Over, under, through. {0} looks ten years less dead.", "* You retie a perfect bow. {0} can't breathe. Not that he does."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			// Doors, with one of them open
			() => new Walls((p, v) => Shots.Item(ItemID.WoodenDoor, p, v, 0.8f, 1f, new Vector2(12f, 18f)), Hard ? 56 : 74) { Spacing = 20f, GapSize = 48f, FirstGapAway = true, Speed = Hard ? 2f : 1.6f }.Lasting(TurnTicks),
			() => new Walkers((p, v) => Shots.Npc(NPCID.Zombie, p, v, 0.7f, 1f, new Vector2(14f, 22f)), Hard ? 34 : 48) { Speed = Hard ? 1.7f : 1.3f }.WithSoul(SoulMode.Blue).Lasting(TurnTicks),
			() => new Slam((p, v) => Shots.Item(ItemID.WoodenDoor, p, v, 1.2f, 1.1f, new Vector2(16f, 28f)), (p, v) => DarkShots.Pixel(p, v, new Color(190, 120, 70), 7f), Hard ? 56 : 72) { Width = 32f, Shards = 3 }.Lasting(TurnTicks));
	}

	public class SurgeEnemy : DarkEnemy
	{
		private static readonly Color Gel = new(80, 150, 255);

		protected override string Arrival => "* SURGE rode in!";
		protected override string CheckText => "* The ninja's called SURGE. The king is called sir.";
		protected override string[] Bubbles => new[] { "[wave]Cowabunga![/wave]", "He's not mad, he's hungry!", "Left! No, HIS left!", "Hang ten!", "*blorp*" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* The king's crown is slipping. {0} can't reach.", "* {0}'s king lost his crown.", "Crown", "Put it\nstraight",
				"* You set the crown straight. The king wobbles royally.", "* You go for the crown. {0} yells THIEF."),
			new("* {0} wants to hear about the outside.", "* {0} misses outside.", "Chat", "Tell him\nthe news",
				"* You tell {0} it's still there. He says that's so good to hear.", "* You chat. {0} is trying to steer here!"),
			new("* The king's stomach growls. {0} looks nervous.", "* {0}'s king is hungry.", "Feed", "Feed the\nking",
				"* You throw the king a whole ham. {0} is safe for another week.", "* The king is full. It comes back up. {0} ducks."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new Tsunami(Hard ? 84 : 104) { Water = Gel, Speed = Hard ? 1.9f : 1.5f }.Lasting(TurnTicks),
			() => new Slam((p, v) => Shots.Npc(NPCID.KingSlime, p, v, 0.4f, 1.1f, new Vector2(44f, 30f)), (p, v) => Shots.Ball(p, v, Gel, 0.7f), Hard ? 58 : 74) { Width = 50f, Shards = 2 }.WithSoul(SoulMode.Blue).Lasting(TurnTicks),
			() => new Ricochet((p, v) => Shots.Item(ItemID.Shuriken, p, v, 0.9f, 0.9f, new Vector2(12f), rotate: true), Hard ? 26 : 36) { Speed = Hard ? 2.8f : 2.3f }.Lasting(TurnTicks));
	}

	/// <summary>The boss: he fights with his pendulum and his own two hands.</summary>
	public class TockEnemy : DarkEnemy
	{
		private static readonly Color Brass = new(255, 200, 70), Face = new(255, 244, 220);

		protected override string Arrival => "* OLD TOCK struck!";
		protected override string CheckText => "* He has counted every second you weren't home.";
		protected override string[] Bubbles => new[] { "Tick.", "TOCK.", "You are LATE.", "[shake]SIT. DOWN.[/shake]", "Soup's on.", "Eleven seconds!" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} is running down. His voice drags.", "* {0} is running down.", "Wind", "Turn the\nkey",
				"* You turn the key in his back. Nobody's done that since you moved in.", "* {0} is wound up quite enough."),
			new("* {0} is counting under his breath.", "* {0} is counting.", "Listen", "Hear\nhim out",
				"* You listen to all of it. Every evening. {0} loses count, and lets it go.", "* You listen. {0} has nothing to say to you."),
			new("* {0}'s pendulum is swinging wild.", "* {0} is swinging wild.", "Steady", "Hold his\nheart",
				"* You hold it still for a moment. It was going so fast. {0} says nothing.", "* You reach for it. {0} slaps your hand with his."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new Pendulums { Count = 3, Speed = Hard ? 0.05f : 0.042f, BallRadius = 13f, Chain = Brass, Ball = new Color(255, 80, 100) }.Lasting(TurnTicks),
			// His hands going round
			() => new FanBlades { Arms = 2, Turn = Hard ? 0.022f : 0.018f }.Lasting(TurnTicks),
			// Twelve o'clock
			() => new RingVolley((p, v) => DarkShots.Pixel(p, v, Face, 8f), Hard ? 88 : 108) { Count = 12 }.Lasting(TurnTicks),
			() => new Combo(TurnTicks,
				new GapRows((p, v) => DarkShots.Pixel(p, v, Brass, 8f), Hard ? 54 : 68) { GapSize = 52f },
				new AimedBursts((p, v) => DarkShots.Pixel(p, v, Face, 7f), Hard ? 80 : 100) { Count = 1, Speed = 2f }));
	}
}
