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
	/// Bone Choir: the Dungeon, or a room with music and books in it. The skeletons down there have sung the same song every
	/// night for four hundred years, because the last page is missing. It isn't: the conductor hid it. The last bar is a rest,
	/// and once they've had their rest they'll lie down, and nobody will be left to hear him. All he ever wanted was one
	/// listener who stays until the end, and everyone who falls in leaves halfway.
	/// </summary>
	public sealed class BoneChoir : DarkChapter
	{
		public override string Title => "Bone Choir";

		public override float Score(DarkRecipe r)
		{
			float s = r.IsIn(DarkBiome.Dungeon) ? 16f : 0f;
			// Books or music alone leave it to the draw; both together are a rehearsal room
			if (r.Has(ObjectFamily.Music) && r.Has(ObjectFamily.Book))
				s = Math.Max(s, 15f) + 2f;
			else if (r.Has(ObjectFamily.Music))
				s = Math.Max(s + 1f, 9f);
			else if (r.Has(ObjectFamily.Book))
				s = Math.Max(s + 1f, 5f);
			return s;
		}

		public override string Arrival(DarkRecipe r) => r.IsIn(DarkBiome.Dungeon)
			? "* (You fell into a strange, dark place.)\n* (So that's who hums at night.)"
			: r.Has(ObjectFamily.Music) ? "* (You fell into a strange, dark place.)\n* (Someone's playing your song.)"
			: "* (You fell into a strange, dark place.)\n* (Somebody is singing.)";

		// ---------------------------------------------------------------- the way through

		private const string GotPage = "beat:Paige|spared:Paige", MoriDone = "beat:Mori|spared:Mori";
		private static readonly TileSkin blue = new("MercyMode/DarkWorld/Tiles/BoneChoir"), green = new("MercyMode/DarkWorld/Tiles/BoneChoirGreen"), pink = new("MercyMode/DarkWorld/Tiles/BoneChoirPink");

		// (Original, all three: tools/art/bone_choir_music.py)
		private static readonly DarkTrack rehearsal = new("MercyMode/DarkWorld/Tunes/BoneChoir.ogg"), performance = new("MercyMode/DarkWorld/Tunes/BoneChoirStage.ogg", 0.85f),
			lastPage = new("MercyMode/DarkWorld/Tunes/BoneChoirRest.ogg");

		/// <summary>A Dungeon is blue, green or pink, and its furniture says which.</summary>
		private static TileSkin Skin(DarkRecipe r)
		{
			int Of(string brick) => r.Objects.Where(o => o.Item.StartsWith(brick + "Dungeon", StringComparison.Ordinal)).Sum(o => o.Count);
			int b = Of("Blue"), g = Of("Green"), p = Of("Pink");
			return g > b && g >= p ? green : p > b ? pink : blue;
		}

		/// <summary>
		/// The foyer's stage door is locked, so it's the long way round: the practice rooms (more of them for a bigger room), the
		/// organ, the library. That comes out in the foyer again, with the page.
		/// </summary>
		public override DarkPlace Build(DarkRecipe r)
		{
			int verses = r.Size < 140 ? 1 : r.Size < 420 ? 2 : 3;
			TileSkin skin = Skin(r);
			string Name(int i) => i < 0 ? "foyer" : i < verses ? $"verse{i + 1}" : "organ";
			var rooms = new List<DarkMap> { Foyer(r, skin) };
			for (int i = 0; i < verses; i++)
				rooms.Add(Verse(r, skin, i, verses, Name(i - 1), (char)('1' + i), Name(i + 1), (char)('2' + i)));
			rooms.Add(Organ(r, skin, Name(verses - 1), (char)('1' + verses)));
			rooms.Add(Library(r, skin));
			rooms.Add(Stage(r, skin));
			rooms.Add(Fountain(skin));
			// The song never gets home, until the fountain
			foreach (DarkMap m in rooms)
				m.Music = m.Name == "stage" ? performance : m.Name == "fountain" ? lastPage : rehearsal;
			return new DarkPlace("foyer", rooms);
		}

		// ---------------------------------------------------------------- the rooms

		private static ChapterMap Foyer(DarkRecipe r, TileSkin skin)
		{
			var m = new ChapterMap("foyer", skin,
				"####777#####888############",
				"####...#####...############",
				"####...#####...############",
				"####GGG#####GGG############",
				"###.....................###",
				"###t............A......t###",
				"###......rrrrrrrrr......###",
				"##o......rrrrrrrrr......o##",
				"##.......rrrrrrrrr........1",
				"##.......rrrrPrrrr........1",
				"##.......rrrrrrrrr........1",
				"##o......rrrrrrrrr......o##",
				"###..Z................p.###",
				"###......i......b.......###",
				"###########################",
				"###########################");
			m.Way('1', "verse1").Way('7', "library").Way('8', "stage");
			m.Gate(GotPage, "* (Locked. It won't open without the last page.)");
			m.Say('i', "* (TONIGHT: THE ANTHEM.)\n* (ONE NIGHT ONLY!)", "* (...and every night before that.)");
			m.Say('p', "* (A spare organ pipe.)\n* (It hums if you do.)");
			m.Say('b', "* (Programmes. The last page is missing from every one.)");
			m.Put('Z', r.Objects.FirstOrDefault(o => o.Family is not (ObjectFamily.Door or ObjectFamily.Trap) && o.Id > 0), new DarkScene("* (Yours, from upstairs.)\n* (There's a cloakroom ticket on it.)"));
			m.Put('A', new DarkCast
			{
				// Once they've got the page he's on the stage, if he's a friend
				Key = "Tibias", Kind = Tibias, When = "!beat:Tibias&!spared:Tibias|!beat:Paige&!spared:Tibias|!spared:Paige",
				Scenes = new[]
				{
					new DarkScene("* TIBIAS: FINE! Two tenors! But I get the high bit!", "* TIBIAS: The page turner's in the library. Past the practice rooms!") { When = "spared:Tibias" },
					new DarkScene("* TIBIAS: No last page, no show! That's the RULE!", "* TIBIAS: Ask the page turner! Past the practice rooms!")
					{
						When = "met:Tibias", Ask = "* TIBIAS: Unless you SING?", Yes = "Sing", No = "Keep quiet",
						IfYes = new DarkScene("* TIBIAS: That's MY note! There is ONE tenor!") { Fights = true },
					},
					new DarkScene("* TIBIAS: TICKETS! ...Sorry. Tenor. It all comes out LOUD.",
						"* TIBIAS: We sing the Anthem tonight! Like last night! And the four hundred years before!",
						"* TIBIAS: Only we can't finish. The last page is lost. So it's back to the top! FOREVER!")
					{
						Sets = "met:Tibias",
						Ask = "* TIBIAS: What are you, then?", Yes = "A tenor", No = "Audience",
						IfYes = new DarkScene("* TIBIAS: There is ONE tenor!") { Fights = true },
						IfNo = new DarkScene("* TIBIAS: AUDIENCE? We had one of those once! It ran!", "* TIBIAS: Doors open when there's a last page! The library's that way!"),
					},
				},
			});
			return m;
		}

		private static ChapterMap Verse(DarkRecipe r, TileSkin skin, int i, int of, string back, char west, string next, char east)
		{
			bool last = i == of - 1;
			string name = $"verse{i + 1}";
			var maker = new RoomMaker
			{
				// Practice rooms first; then they've dug on by themselves
				Shape = i == 0 ? RoomMaker.Style.Hall : i == 1 ? RoomMaker.Style.Walk : RoomMaker.Style.Cave,
				Width = 28 + 4 * Math.Min(3, r.Size / 180), Height = 18 + i * 2, West = west.ToString(), East = east.ToString(),
				Holds = (last ? "M" : "") + (i == 0 ? "U" : "") + (i == 1 ? "S" : "") + "Z" + (last ? "c" : ""),
				Clutter = r.Has(ObjectFamily.Book) ? "obbpBt" : "obpBt", Lots = 4 + i, Carpet = i == 0,
			};
			var m = new ChapterMap(name, skin, maker.Make(r, "choir/" + name)) { Lively = true };
			m.Way(west, back).Way(east, next);
			m.Say('B', "* (A crate of tuning forks.)", "* (They're all humming the same note. It's flat.)");
			m.Say('b', "* (Sheet music. Page one, copied four hundred times.)");
			m.Say('p', "* (Organ pipes. Something's breathing in there.)", "* (It's only air.) (Probably.)");
			m.Say('S', "* (They're still singing. You've started to know the words.)");
			m.Chests("choir");
			Dice dice = r.Dice("choir/props" + i);
			var things = r.Objects.Where(o => o.Id > 0).ToList();
			if (things.Count > 0)
			{
				RoomObject o = dice.Pick(things);
				m.Put('Z', o, new DarkScene(o.Family switch
				{
					ObjectFamily.Seat => "* (One of your seats. Reserved for the understudy.)",
					ObjectFamily.Light => "* (Your light. It's trying to be a spotlight.)",
					ObjectFamily.Clock => "* (Your clock. They sing along to the ticking.)",
					ObjectFamily.Bed => "* (Your bed.) (Forty skeletons look at it every night.)",
					ObjectFamily.Statue => "* (Your statue. It mouths the words. It doesn't know them.)",
					ObjectFamily.Book => "* (Your books. Someone wrote \"LOUDER\" in all the margins.)",
					_ => "* (This is from upstairs.)\n* (It's humming the bass line.)",
				}));
			}
			if (i == 0)
				m.Put('U', UprightCast(r));
			if (last)
				m.Put('M', new DarkCast
				{
					Key = "Mezza", Kind = Mezza, When = "!beat:Mezza&!spared:Mezza|!beat:Paige&!spared:Mezza|!spared:Paige",
					Scenes = new[]
					{
						new DarkScene("* MEZZA MORTA: You clap like someone with hands. I'm jealous.") { When = "spared:Mezza" },
						new DarkScene("* MEZZA MORTA: No lungs. No neck. I hit the high C out of SPITE.", "* MEZZA MORTA: He says I hold my notes too long.",
							"* MEZZA MORTA: What would I be saving my breath for?")
						{
							Ask = "* (She's waiting for something.)", Yes = "Applaud", No = "Leave",
							IfYes = new DarkScene("* MEZZA MORTA: An encore? You poor thing. You want an ENCORE.") { Fights = true },
							IfNo = new DarkScene("* MEZZA MORTA: Walking out. They all walk out."),
						},
					},
				});
			m.Foes.AddRange(RoomFoes.Pick(r, name, 2 + (r.Size > 300 ? 1 : 0), ObjectFamily.Door));
			return m;
		}

		private static DarkCast UprightCast(DarkRecipe r)
		{
			// Whoever has a piano has met him
			string mine = r.First(ObjectFamily.Music)?.Label;
			return new DarkCast
			{
				Key = "Upright", Kind = Upright, When = "!beat:Upright",
				Scenes = new[]
				{
					new DarkScene("* UPRIGHT: I'll play the last bar myself, if it's ever found.", "* UPRIGHT: I hear it hasn't any notes. I've been practising.") { When = "spared:Upright" },
					new DarkScene(mine is { Length: > 0 and <= 20 } ? $"* UPRIGHT: You! I'm your {mine}. You've never once dusted me." : "* UPRIGHT: Posture.",
						"* UPRIGHT: Eighty-eight keys, and that song needs four.")
					{
						Ask = "* UPRIGHT: Do you play?", Yes = "A little", No = "No",
						IfYes = new DarkScene("* UPRIGHT: \"A little\". Then I know which three songs. EN GARDE.") { Fights = true },
						IfNo = new DarkScene("* UPRIGHT: Honest. That's rare in music. Mind the lid."),
					},
				},
			};
		}

		private static readonly string[] pitch = { "low", "middle", "high" };

		/// <summary>Three pipes, to be played in the order the sign gives. Which is which is only on the pipes.</summary>
		private static ChapterMap Organ(DarkRecipe r, TileSkin skin, string back, char west)
		{
			var m = new ChapterMap("organ", skin, new[]
			{
				"##########666##########",
				"##########...##########",
				"##########...##########",
				"##########GGG##########",
				"####...............####",
				"####t.............t####",
				"###.................###",
				"###...p....p....p...###",
				"1...................###",
				"1...................###",
				"1...................###",
				"###....i......b.....###",
				"####.....S.........####",
				"#######################",
				"#######################",
			}.Select(s => s.Replace('1', west)).ToArray());
			m.Way(west, back).Way('6', "library");
			m.Gate("note3", "* (There's no handle. Only a keyhole in the shape of a tune.)");
			m.Say('b', "* (\"The Organ For Beginners\".)\n* (Somebody has cried on it.)");
			m.Say('S', "* (The wall behind you hums.)\n* (You hum back.)");
			Dice dice = r.Dice("choir/organ");
			List<string> standing = dice.Shuffle(pitch), order = dice.Shuffle(pitch);
			m.Say('i', $"* (THE ANTHEM, FIRST BAR:)\n* ({string.Join(", then ", order)}.)");
			int at = 0;
			foreach (Point p in m.All('p'))
			{
				string which = standing[at++];
				int n = order.IndexOf(which) + 1;
				m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(p.X * DarkMap.Tile, p.Y * DarkMap.Tile, DarkMap.Tile, DarkMap.Tile))
				{
					Scenes = new[]
					{
						new DarkScene($"* (The {which} pipe. It's still ringing.)") { When = $"note{n}" },
						new DarkScene($"* (You play the {which} pipe.)", n < 3 ? "* (It rings, and goes on ringing.)" : "* (Behind the wall, forty skeletons join in. The door swings open.)")
						{
							When = n == 1 ? null : $"note{n - 1}", Sets = $"note{n}",
						},
						new DarkScene($"* (You play the {which} pipe.)", "* (Too soon. Someone in the wall coughs.)"),
					},
				});
			}
			return m;
		}

		private static ChapterMap Library(DarkRecipe r, TileSkin skin)
		{
			var m = new ChapterMap("library", skin,
				"##########################",
				"##########################",
				"##########################",
				"#####................#####",
				"#####b..b..b..b..b..b#####",
				"###....................###",
				"###..b...rrrrrr...b....###",
				"###......rrCrrr........###",
				"###..b...rrrrrr...b..Z.###",
				"###....................###",
				"###.o................o.###",
				"####...############...####",
				"####...############...####",
				"####...############...####",
				"####777############666####");
			m.Way('6', "organ").Way('7', "foyer");
			int books = r.Count(ObjectFamily.Book);
			m.Say('b', books > 0 ? "* (Books. One of them is yours. It's been taken out 112 times.)" : "* (Books. All of them are about somebody who gets to the end.)");
			m.Put('Z', r.First(ObjectFamily.Book) ?? r.First(ObjectFamily.Table), new DarkScene("* (A card on it says \"SHHH\" in very large letters.)"));
			// What she marks her place with comes out of the real chest
			string mark = r.Loot.Select(n => ItemID.Search.TryGetId(n, out int id) ? Lang.GetItemNameValue(id) : "").FirstOrDefault(n => n.Length is > 0 and <= 20);
			m.Put('C', new DarkCast
			{
				Key = "Paige", Kind = Paige, When = "!beat:Paige",
				Scenes = new[]
				{
					new DarkScene("* PAIGE: The left way out is the foyer. The stage door will open for you now.",
						"* PAIGE: Tell him I'm sorry. No. Tell him I'm NOT.") { When = "spared:Paige" },
					new DarkScene("* PAIGE: Shhh. ...Sorry. Habit.",
						mark != null ? $"* PAIGE: I turn the pages for him. (Her bookmark is your {mark}.)" : "* PAIGE: I turn the pages for him. All but one.",
						"* PAIGE: It was never lost. He asked me to hide it. He wouldn't say why.")
					{
						Ask = "* (She's sitting on a page.)", Yes = "Take it", No = "Leave it",
						IfYes = new DarkScene("* PAIGE: I've read it. You won't like it. There's nothing THERE.") { Fights = true },
						IfNo = new DarkScene("* PAIGE: Thank you. We can go on, then. And on."),
					},
				},
			});
			Vector2 page = m.Mark('C');
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(page.X - 8f, page.Y - 12f, 16f, 12f))
			{
				When = "beat:Paige", Scenes = new[] { new DarkScene("* (A page, face down on the carpet.)", "* (One bar. One sign in it.)\n* (It's a rest.)") },
			});
			return m;
		}

		private static ChapterMap Stage(DarkRecipe r, TileSkin skin)
		{
			var m = new ChapterMap("stage", skin,
				"##########999##########",
				"##########...##########",
				"##########...##########",
				"##########GGG##########",
				"####...............####",
				"####t....rrrrr....t####",
				"###.H....rrArr....J.###",
				"###......rrrrr......###",
				"##o......rrrrr......o##",
				"##.Q.U...rrrrr...V.W.##",
				"##.......rrrrr.......##",
				"####.....rrrrr.....####",
				"##########...##########",
				"##########...##########",
				"##########888##########");
			m.Way('8', "foyer").Way('9', "fountain");
			m.Gate(MoriDone, "* (The way out. A baton taps behind you.)");
			// The front row, out of their own room
			RoomObject seat = r.First(ObjectFamily.Seat);
			if (seat != null)
				foreach (char c in "QUVW".Take(Math.Clamp(seat.Count, 1, 4)))
					m.Put(c, seat, new DarkScene(c == 'Q' ? "* (Your own seat, in the front row.)\n* (It's still warm. How?)" : "* (An empty seat. There's four hundred years of dust on it.)"));
			m.Put('H', new DarkCast { Key = "TibiasStage", Kind = Tibias, When = "spared:Tibias", Facing = 1, Scenes = new[] { new DarkScene("* TIBIAS: (whispering) IS THIS QUIET ENOUGH?") } });
			m.Put('J', new DarkCast { Key = "MezzaStage", Kind = Mezza, When = "spared:Mezza", Scenes = new[] { new DarkScene("* MEZZA MORTA: He's shaking. I have never seen him shake.") } });
			m.Put('A', new DarkCast
			{
				Key = "Mori", Kind = Mori, When = "!beat:Mori&!spared:Mori",
				Scenes = new[]
				{
					new DarkScene("* MAESTRO MORI: Back in your seat? Good. From the top.")
					{
						When = "met:Mori",
						Then = new DarkScene { Ask = "* (Hold up the last page?)", Yes = "Hold it up", No = "Not yet", IfYes = new DarkScene { Fights = true } },
					},
					new DarkScene("* MAESTRO MORI: Late. Sit. We'll take it from the... what is that. Who gave you that.",
						"* MAESTRO MORI: Do you know what a rest IS? They lie down. They don't get up again.",
						r.IsIn(DarkBiome.Dungeon) ? "* MAESTRO MORI: Every night the old man at the gate sends me someone." : "* MAESTRO MORI: Every night someone falls in and hears us.",
						"* MAESTRO MORI: Every night they leave before the end. So there IS no end.", "* MAESTRO MORI: Eyes on me! Everyone! FROM THE TOP!")
					{
						Sets = "met:Mori", Fights = true,
					},
				},
			});
			return m;
		}

		private static ChapterMap Fountain(TileSkin skin)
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
				"##.E..............H.##",
				"##..................##",
				"##...o..........o...##",
				"###................###",
				"####.....rrr......####",
				"#########...##########",
				"#########...##########",
				"#########999##########");
			m.Way('9', "stage");
			m.Put('A', new DarkCast
			{
				Key = "MoriAfter", Kind = Mori, When = "spared:Mori", Facing = 1,
				Scenes = new[]
				{
					new DarkScene("* MAESTRO MORI: Shh. They're asleep. All forty of them. Listen.", "* MAESTRO MORI: ...That's it? That's what I was afraid of?",
						"* MAESTRO MORI: You stayed until the end. So you may go. That's how it works, I think."),
				},
			});
			Vector2 baton = m.Mark('A');
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(baton.X - 8f, baton.Y - 12f, 16f, 12f))
			{
				When = "beat:Mori", Scenes = new[] { new DarkScene("* (A baton, snapped in two.)", "* (Nobody's counting. Nobody's singing. It isn't the same as a rest.)") },
			});
			m.Put('D', After("Tibias", Tibias, -1, "* TIBIAS: (quietly) We finished. I've never been quiet before. How do I sound?", "* TIBIAS: Somebody has to count us in. ...Anybody?"));
			m.Put('E', After("Mezza", Mezza, 1, "* MEZZA MORTA: I held that rest longer than anyone. Write that down.", "* MEZZA MORTA: I can still hear him counting."));
			m.Put('H', After("Paige", Paige, -1, "* PAIGE: There's a page after the last one. It's blank. That's the good part.", "* PAIGE: I've put the page back. Nobody's come to turn it."));
			return m;
		}

		/// <summary>One who came along to the fountain: what they say depends on how it went with him.</summary>
		private static DarkCast After(string key, FoeKind kind, int facing, string rest, string silence) => new()
		{
			Key = key + "After", Kind = kind, When = "spared:" + key, Facing = facing,
			Scenes = new[] { new DarkScene(rest) { When = "spared:Mori" }, new DarkScene(silence) },
		};

		// ---------------------------------------------------------------- who sings

		private const string Art = "MercyMode/DarkWorld/Foes/BoneChoir/";
		// (Tibias, Upright and Paige wear Terraria's own sprites, from the player's game, until they're drawn)
		public static readonly FoeKind Tibias = new() { Key = "Tibias", Name = "TIBIAS", Tough = 1.3f, Costume = Costume.OfNpc(NPCID.AngryBones), Fight = () => new TibiasEnemy() };
		public static readonly FoeKind Upright = new() { Key = "Upright", Name = "UPRIGHT", Tough = 1.6f, Costume = Costume.OfItem(ItemID.Piano, CostumeBody.Coat, 3), Fight = () => new UprightEnemy() };
		public static readonly FoeKind Mezza = new() { Key = "Mezza", Name = "MEZZA MORTA", Tough = 1.5f, Strong = 1.1f, Gait = Gait.Float, Sprite = Art + "Mezza", Fight = () => new MezzaEnemy() };
		public static readonly FoeKind Paige = new() { Key = "Paige", Name = "PAIGE", Tough = 1.8f, Strong = 1.1f, Costume = Costume.OfItem(ItemID.WaterBolt, CostumeBody.Cape, 1), Fight = () => new PaigeEnemy() };
		public static readonly FoeKind Mori = new() { Key = "Mori", Name = "MAESTRO MORI", Tough = 4f, Strong = 1.2f, Gait = Gait.Float, Boss = true, Sprite = Art + "Mori", Fight = () => new MoriEnemy() };
	}

	/// <summary>Angry Bones, only it was never anger: he's a tenor.</summary>
	public class TibiasEnemy : DarkEnemy
	{
		protected override string Arrival => "* TIBIAS came in a bar early!";
		protected override string CheckText => "* First tenor. Only tenor. Always one beat ahead.";
		protected override string[] Bubbles => new[] { "[shake]LAAAA![/shake]", "MY solo!", "Was that ME?", "I'm not angry! I'm LOUD!", "Mi mi mi!" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} came in too early again.", "* {0} is too early.", "Count in", "Give him\nthe beat",
				"* You count him in. One, two, three... {0} lands right on it. He can't believe it.", "* You count. {0} was right for once, and now he isn't."),
			new("* {0}'s jaw has dropped off mid-note.", "* {0} lost his jaw.", "Jaw", "Click it\nback on",
				"* Click. {0} picks the note up exactly where he left it.", "* You reach for his jaw. {0} bites. Nothing personal."),
			new("* {0} asks if he's too loud.", "* {0} fears he's loud.", "Reassure", "Tell him\nhe's fine",
				"* You say the back row needs him. {0} goes a little pink. Bone pink.", "* You say he's fine. {0} hadn't been worried until now."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new BoneLob((p, v) => Shots.Proj(ProjectileID.Bone, p, v, 1f, 0.8f, new Vector2(10f), spin: 0.25f), Hard ? 15 : 21).Lasting(TurnTicks),
			() => new BoneWalls(Hard ? 30 : 38) { Speed = Hard ? 2.9f : 2.4f, Color = ChoirShots.Bone }.Lasting(TurnTicks),
			// One note, as loud as it goes
			() => new ShockwaveRings(Hard ? 62 : 78) { Color = ChoirShots.Low, GapAngle = 1.2f }.Lasting(TurnTicks));
	}

	/// <summary>The piano. The only one down there who's in tune, and he won't let anyone forget it.</summary>
	public class UprightEnemy : DarkEnemy
	{
		protected override string Arrival => "* UPRIGHT lifted his lid!";
		protected override string CheckText => "* In perfect tune. Tells everyone.";
		protected override string[] Bubbles => new[] { "Posture!", "Wrists UP!", "C sharp or B flat!", "[wave]Arpeggio![/wave]", "No drinks on the lid!" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* Someone put a drink down on {0}.", "* {0} has a ring on him.", "Coaster", "Slide one\nunder",
				"* You slip a coaster under it. {0} closes his eyes. Finally. Someone.", "* You put a coaster on {0}. There's no drink. He feels cheap."),
			new("* {0}'s middle C is sticking.", "* {0} has a stuck key.", "Unstick", "Free the\nkey",
				"* There was a coin under it. {0} runs a scale, all eighty-eight, and bows.", "* You press a key. {0} says that one was a JOKE."),
			new("* {0} would like to hear YOU play.", "* {0} wants a song.", "Play", "Play\nsomething",
				"* You play it with two fingers. {0} has heard worse, and says so. High praise.", "* You play over his solo. {0} shuts the lid. On your fingers."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new Keyboard(Hard ? 46 : 56) { Warn = Hard ? 30 : 36 }.Lasting(TurnTicks),
			() => new StringRunners((p, v) => ChoirShots.Note(p, v, ChoirShots.High), Hard ? 20 : 28) { Speed = Hard ? 3f : 2.5f }.Lasting(TurnTicks),
			() => new GapRows((p, v) => DarkShots.Pixel(p, v, Main.rand.NextBool(3) ? new Color(120, 110, 140) : ChoirShots.Bone, 9f), Hard ? 42 : 54) { GapSize = 50f }.Lasting(TurnTicks));
	}

	/// <summary>The Cursed Skull: a mezzo-soprano, half dead at the very least.</summary>
	public class MezzaEnemy : DarkEnemy
	{
		protected override string Arrival => "* MEZZA MORTA made an entrance!";
		protected override string CheckText => "* Mezzo-soprano. Mostly head voice.";
		protected override string[] Bubbles => new[] { "[wave]Aaaah![/wave]", "Hold. HOLD.", "I need no air.", "Roses. NOW.", "[tremble]Aaaaa...[/tremble]" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} has held that note for a whole minute.", "* {0} won't let go.", "Breathe", "Remind her\nto",
				"* You take a deep breath, for both of you. {0} lets the note go. It floats off.", "* You breathe at {0}. She takes it as showing off."),
			new("* {0} is looking for her flowers.", "* {0} wants flowers.", "Bouquet", "Throw her\nsome",
				"* You throw what you have: a daybloom. {0} catches it in her teeth.", "* It hits {0} on the forehead. She's all forehead."),
			new("* {0} thinks nobody hears her in the back.", "* {0} feels unheard.", "Listen", "Close your\neyes",
				"* You close your eyes for all of it. {0} sings the rest to you, very softly.", "* You close your eyes. {0} asks if she's BORING you."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new Vibrato(Hard ? 10 : 12) { Speed = Hard ? 2.6f : 2.2f, Swing = Hard ? 0.042f : 0.036f }.Lasting(TurnTicks),
			() => new Swoopers((p, v) => Shots.Npc(NPCID.CursedSkull, p, v, 0.8f, 0.9f, new Vector2(16f), rotate: false), Hard ? 24 : 34).Lasting(TurnTicks),
			() => new RingVolley((p, v) => ChoirShots.Note(p, v, ChoirShots.High), Hard ? 88 : 108) { Count = Hard ? 10 : 8 }.Lasting(TurnTicks));
	}

	/// <summary>A Water Bolt off the Dungeon's shelves, who turns the pages.</summary>
	public class PaigeEnemy : DarkEnemy
	{
		private static readonly Color Paper = new(255, 244, 220);

		protected override string Arrival => "* PAIGE turned over a new leaf!";
		protected override string CheckText => "* A spellbook who reads ahead. Wishes she hadn't.";
		protected override string[] Bubbles => new[] { "Shhh!", "No spoilers!", "[tremble]Don't look![/tremble]", "It's BLANK!", "Page one again!" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} keeps looking at the page under her.", "* {0} peeks at the page.", "Ask", "Ask what\nit says",
				"* \"It says stop,\" says {0}. \"Nicely.\" It's good to have told someone.", "* You ask. {0} says it's a surprise, in the voice for bad surprises."),
			new("* {0} has got a paper cut. From herself.", "* {0} has a paper cut.", "Plaster", "Patch\nher up",
				"* You put a plaster on it, with little bones on. {0} smooths it down.", "* You put a plaster over her title. {0} doesn't know who she is."),
			new("* {0} wants to know how YOU think it ends.", "* {0} wants an ending.", "Guess", "Make up\nan ending",
				"* \"And then they all had a sleep.\" {0} is quiet for a while. \"Yes,\" she says.", "* You say everyone explodes. {0} takes the pen away from you."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new Ricochet((p, v) => Shots.Proj(ProjectileID.WaterBolt, p, v, 1f, 0.8f, new Vector2(12f)), Hard ? 28 : 38) { Bounces = 3, Speed = Hard ? 2.6f : 2.2f }.Lasting(TurnTicks),
			// Pages, turning
			() => new Walls((p, v) => DarkShots.Pixel(p, v, Paper, 10f), Hard ? 54 : 70) { Side = 0, Spacing = 14f, GapSize = 46f, FirstGapAway = true, Speed = Hard ? 2.1f : 1.7f }.Lasting(TurnTicks),
			() => new Splitter((p, v) => Shots.Item(ItemID.Book, p, v, 1f, 1f, new Vector2(16f)), (p, v) => DarkShots.Pixel(p, v, Paper, 7f), Hard ? 40 : 52).Lasting(TurnTicks));
	}

	/// <summary>The boss: Skeletron, with his two hands, conducting.</summary>
	public class MoriEnemy : DarkEnemy
	{
		protected override string Arrival => "* MAESTRO MORI raised his hands!";
		protected override string CheckText => "* Has counted every bar but the last one.";
		protected override string[] Bubbles => new[] { "One! Two! Three!", "AGAIN!", "From the TOP!", "[shake]EYES ON ME![/shake]", "Nobody leaves!", "Stay. Please." };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0}'s hands are trembling.", "* {0} is trembling.", "Hold hand", "Take one\nof them",
				"* You take the left one. It's freezing. For four bars, {0} conducts with one.", "* You reach out. {0} raps you on the knuckles. With his knuckles."),
			new("* {0} glances at the door. Then at you.", "* {0} eyes the door.", "Stay", "Sit back\ndown",
				"* You sit down in the front row, and fold your hands. {0} forgets to count.", "* You sit. {0} is glaring at the tenor, not at you."),
			new("* {0} turns back to page one.", "* {0} starts over.", "Last page", "Hold\nit up",
				"* You hold up the last page. {0} looks. The baton comes down a little.", "* You hold it up. {0} is looking anywhere but there."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new FourInABar().Lasting(FourInABar.Bar * 2 + 2),
			// His hands come together
			() => new Combo(TurnTicks,
				new HandClap((p, v) => Shots.Npc(NPCID.SkeletronHand, p, v, 0.9f, 1f, new Vector2(26f), rotate: false), Hard ? 54 : 66),
				new Battle.Rain((p, v) => ChoirShots.Note(p, v, ChoirShots.Low), Hard ? 20 : 28)),
			// Hold it... and sing
			() => new ColoredBones(Hard ? 32 : 40) { Speed = Hard ? 2.9f : 2.5f }.Lasting(TurnTicks),
			// The whole choir
			() => new Combo(TurnTicks,
				new SkullBlasters((p, v) => Shots.Npc(NPCID.CursedSkull, p, v, 1f, 1.1f, new Vector2(20f), rotate: false), Hard ? 58 : 72) { Charge = Hard ? 32 : 38 },
				new Vibrato(Hard ? 15 : 18) { Speed = 1.9f, Swing = 0.03f }));
	}
}
