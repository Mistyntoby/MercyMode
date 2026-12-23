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
			// The Owner's own room, with everything in it grown up. What they never bought is still missing
			var row = Along(r, 56f);
			var plan = new[]
			{
				"#######################",
				"#######################",
				"#######################",
				"#######################",
				"#######################",
				"###...............#####",
				"###...............#####",
				"###................####",
				"###...............P.###",
				"###.................###",
				"##########..###########",
				"##########11###########",
			};
			// The footman waits by the clock, on whichever side the bed isn't. He used to be able to see it
			float clock = row.First(x => x.art == "Clock").middle, bed = row.First(x => x.art == "Bed").middle;
			bool right = clock < 90f || bed < clock && clock < 290f || bed - clock > 100f;
			int col = Math.Clamp((int)((clock + (right ? 46f : -46f)) / DarkMap.Tile), 4, 16);
			plan[6] = plan[6].Remove(col, 1).Insert(col, "A");
			var m = new ChapterMap("hall", bare, plan) { LightSize = 0.5f, LightTint = new Color(206, 186, 255) };
			m.Way('1', "wing1");
			Dice sky = r.Dice("house/sky");
			foreach ((float x, float y) in new[] { (24f, 62f), (38f, 25f), (13f, 121f), (41f, 152f), (416f, 44f), (437f, 92f), (376f, 27f), (446f, 141f) })
				m.Hang(Big((sky.Chance(0.45f) ? "Star" : "Spark") + sky.Next(3)), x + sky.Next(9) - 4, y + sky.Next(15) - 7);
			m.Hang(Big("BoardsRight"), 398f, 118f).Hang(Big("BoardsLeft"), 34f, 226f).Hang(Big("Rug"), 214f, 196f, "* (WELCOME HOME, OWNER.)\n* (Nobody has worn it out.)");
			Furnish(m, r, row);
			// In the corner the bed isn't in
			float corner = bed < 130f ? 298f : 102f;
			if (r.Has(ObjectFamily.Station))
				m.Stand(Big("Bench", 68, 16), corner, 202f, true, "* (The first things you ever made.)\n* (They've been kept nice.)", "");
			else
				m.Stand(Big("Pot", 26, 10), corner < 200f ? 84f : 306f, 195f, true, "* (A sunflower. It's facing the\nwindow. It's always this time.)", "");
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

		private static readonly (string art, int wide, int deep, ObjectFamily family, string text, string without)[] furniture =
		{
			("Clock", 40, 14, ObjectFamily.Clock, "* (A clock with nobody in it.)\n* (He's gone to stop the evening.)", "* (Where a clock would go.)\n* (It's ticking anyway.)"),
			("Bookcase", 52, 14, ObjectFamily.Book, "* (Every book you've ever put here.)\n* (None of them has been opened.)", "* (Where a bookcase would go.)\n* (A gap for things to read.)"),
			("Table", 62, 14, ObjectFamily.Table, "* (Your table, laid for one.)\n* (It's only for practice.)", "* (Where a table would go.)\n* (They dust it every day.)"),
			("Chest", 58, 14, ObjectFamily.Storage, "* (Your chest. It's locked.)\n* (You never lock it.)", "* (Where a chest would go.)\n* (You keep it all in your pockets.)"),
			("Bed", 52, 44, ObjectFamily.Bed, "* (Your bed. It's been made.)\n* (It's been made every day.)", "* (Where a bed would go.)\n* (Then you'd stay the night.)"),
		};

		/// <summary>
		/// The furniture along the back, in the order it stands in the real room, and where: some of it touching, some with a
		/// gap, none of it in line. What the real room hasn't got leaves its gap.
		/// </summary>
		private static List<(string art, float middle, float foot)> Along(DarkRecipe r, float left)
		{
			Dice dice = r.Dice("house/furniture");
			float x = left;
			int wide = dice.Next(4);
			return furniture.Select((p, i) => (p, i, at: r.First(p.family)?.Along ?? dice.Float())).OrderBy(x => x.at).ThenBy(x => x.i).Select((o, i) =>
			{
				float middle = x + o.p.wide / 2f, foot = 111f + o.p.deep - 14f + dice.Next(7);
				x += o.p.wide + (i == wide ? 9 + dice.Next(6) : dice.Next(5) - 2);
				return (o.p.art, middle, foot);
			}).ToList();
		}

		private static void Furnish(ChapterMap m, DarkRecipe r, List<(string art, float middle, float foot)> row)
		{
			Dice dice = r.Dice("house/walls");
			// Up on the wall there's room wherever nothing tall stands: each as near its own piece as it gets, or not at all
			var full = row.Where(p => p.art is "Clock" or "Bookcase").Select(p => (from: p.middle - (p.art == "Clock" ? 25f : 30f), to: p.middle + (p.art == "Clock" ? 25f : 32f))).ToList();
			full.Add((342f, 999f));
			bool Hang(string art, float wide, float near, float bottom, string text = "")
			{
				foreach (int off in Enumerable.Range(0, 60).SelectMany(i => new[] { i * 3, -i * 3 }))
				{
					float from = near + off - wide / 2f;
					if (from < 48f || full.Any(f => f.from < from + wide && from < f.to))
						continue;
					m.Hang(Big(art), near + off, bottom);
					if (text != "")
						m.Things.Add(new DarkThing(ThingKind.Look, new RectangleF(near + off - 12f, 96f, 24f, 10f), text));
					full.Add((from, from + wide));
					return true;
				}
				return false;
			}
			float Of(string art) => row.First(p => p.art == art).middle + dice.Next(9) - 4;
			if (!Hang("Window", 78f, Of("Table"), 65f + dice.Next(4)))
				Hang("Picture", 40f, Of("Table"), 56f + dice.Next(5));
			if (!Hang("Shelf", 62f, Of("Chest"), 54f - dice.Next(4)))
				Hang("Picture", 40f, Of("Chest"), 58f + dice.Next(5));
			Hang("Lantern", 24f, Of("Bed") + 8f, 58f + dice.Next(6));

			int drawn = 0;
			foreach ((string art, float middle, float foot) in row)
			{
				var p = furniture.First(f => f.art == art);
				if (r.Has(p.family))
					m.Stand(Big(art, p.wide, p.deep), middle, foot, true, p.text, "");
				// Drawn on the wall, where it would go. Two of them is a joke, four is a floor plan
				else if (drawn++ < 2)
					m.Sketch(Big(art, p.wide, p.deep), middle, foot, 100f, p.without);
			}
		}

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
