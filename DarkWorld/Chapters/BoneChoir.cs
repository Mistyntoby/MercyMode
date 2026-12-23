using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using MercyMode.Battle.Encounters;
using Terraria;
using ReLogic.Content;
using Terraria.ID;
using Terraria.ModLoader;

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
			Hue hue = Paint(Skin(r));
			var rooms = new List<DarkMap> { Foyer(r, hue), Corridor(r, hue) };
			// Ways are numbered along the route: 1 out of the foyer, 2 out of the corridor, one more for each practice room, then 6 to 9
			for (int i = 0; i < verses; i++)
				rooms.Add(Verse(r, hue, i, i == 0 ? "corridor" : $"verse{i}", (char)('2' + i), i == verses - 1 ? "gallery" : $"verse{i + 2}", (char)('3' + i)));
			rooms.AddRange(new[] { Gallery(r, hue, $"verse{verses}", (char)('2' + verses)), Dressing(r, hue), Organ(r, hue), Library(r, hue), Bar(r, hue), Stalls(r, hue), Wings(r, hue), Stage(r, hue), LastDoor(r, hue), Fountain(hue) });
			// The song never gets home, until the fountain
			foreach (DarkMap m in rooms)
				m.Music = m.Name == "stage" ? performance : m.Name is "lastdoor" or "fountain" ? lastPage : rehearsal;
			return new DarkPlace("foyer", rooms);
		}

		// ---------------------------------------------------------------- the rooms

		/// <summary>A Dungeon's colour: which pictures, and a wall to go with them.</summary>
		internal sealed record Hue(string Name, Color Light, TheatreSkin Room, TheatreSkin Dark)
		{
			public RoomPiece Big(string piece, int width = 0, int deep = 0) => new($"BoneChoir/{Name}/{piece}", width, deep);
		}

		private static Hue NewHue(string name, Color light, params uint[] wall) => new(name, light, new TheatreSkin(name, wall), new TheatreSkin(name, wall, true));
		private static readonly Hue blueHue = NewHue("Blue", new Color(196, 200, 255), 0x1B2450, 0x222D60, 0x5A72BD, 0x34447F, 0x232E63, 0x151C40, 0x3D4F92, 0x2B3973, 0x5C5880, 0x4C496D, 0x666290),
			greenHue = NewHue("Green", new Color(190, 240, 220), 0x224139, 0x2B4E44, 0x60A38C, 0x3E695B, 0x2C5147, 0x1B342D, 0x487969, 0x355E52, 0x5C6A68, 0x4C5957, 0x677673),
			pinkHue = NewHue("Pink", new Color(255, 200, 226), 0x442249, 0x512A58, 0xA167B0, 0x6B3E75, 0x542B5B, 0x361B3A, 0x7C4887, 0x61346A, 0x6B5A78, 0x5A4B67, 0x776586);
		private static Hue Paint(TileSkin s) => s == green ? greenHue : s == pink ? pinkHue : blueHue;

		/// <summary>The foyer of a theatre where everybody's coat is still in the cloakroom, because the show never ended.</summary>
		private static ChapterMap Foyer(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("foyer", hue.Room,
				"##############################",
				"##############################",
				"##############################",
				"##############################",
				"#############r88r#############",
				"#############rrrr#############",
				"##...........rGGr...........##",
				"##...........rrrr...........##",
				"##..rrrrrrArrrrrrrrrrrrrrr..##",
				"##rrrrrrrrrrrrrrPrrrrrrrrrrrr1",
				"##rrrrrrrrrrrrrrrrrrrrrrrrrrr1",
				"##..rrrrrrrrrrrrrrrrrrrrrr..##",
				"##..rrrr....................##",
				"#####rr#######################",
				"#####rr#######################",
				"#####77#######################") { LightSize = 0.5f, LightTint = hue.Light };
			m.Way('1', "corridor").Way('7', "bar").Way('8', "stalls");
			// (Back out of the stage door: in front of it)
			m.Arrivals["8"] = new Vector2(300f, 162f);
			m.Gate(GotPage, "* (Locked. Behind it, forty people\nare singing the same line.)");
			m.Hang(hue.Big("Staves1"), 330f, 300f).Hang(hue.Big("Staves2"), 44f, 322f).Hang(hue.Big("Fold"), 507f, 240f);
			m.Hang(hue.Big("Chandelier"), 196f, 92f).Hang(hue.Big("Poster0"), 470f, 76f).Hang(hue.Big("Poster1"), 527f, 60f);
			m.With(new StageDoor("stagedoor", hue.Big("StageDoor", 116, 1), new Vector2(300f, 141f), GotPage));
			string mine = r.Objects.FirstOrDefault(o => o.Family is not (ObjectFamily.Door or ObjectFamily.Trap) && o.Label is { Length: > 0 and <= 16 })?.Label;
			m.Stand(hue.Big("Cloakroom", 120, 22), 106f, 149f, true, "* (Every coat is still here.)\n" + (mine != null ? $"* (So is your {mine}.)" : "* (Nobody ever left early.)"), "");
			m.Stand(hue.Big("Booth", 50, 14), 398f, 150f, true, "* (TONIGHT: THE ANTHEM.)\n* (The date's been painted over.\nIt's a thick sign.)", "");
			m.Stand(hue.Big("Settee", 80, 16), 476f, 155f, true, "* (Programmes. The last page is\nmissing from every one.)", "");
			m.Stand(hue.Big("Palm", 32, 12), 540f, 158f, true, "* (A palm. You water it.)\n* (It rattles.)", "");
			m.Put('A', new DarkCast
			{
				// Once they've got the page he's on the stage, if he's a friend
				Key = "Tibias", Kind = Tibias, When = "!beat:Tibias&!beat:Paige&!spared:Paige",
				Scenes = new[]
				{
					new DarkScene("* TIBIAS: FINE! Two tenors! But I get the high bit!", "* TIBIAS: The page turner's in the library. Past the practice rooms!") { When = "spared:Tibias" },
					new DarkScene("* TIBIAS: No last page, no show! That's the RULE!", "* TIBIAS: Ask the page turner! Past the practice rooms!")
					{
						When = "met:Tibias", Ask = "* TIBIAS: Unless you SING?", Yes = "Sing", No = "Keep quiet",
						IfYes = new DarkScene("* TIBIAS: That's MY note! There is ONE tenor!") { Fights = true },
					},
					new DarkScene("* TIBIAS: TICKETS! ...Sorry. Tenor. It all comes out LOUD.",
						"* TIBIAS: We sing the Anthem tonight! Like last night! Like EVERY night!",
						"* TIBIAS: We can't finish it! The last page is lost! So it's back to the top!")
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

		/// <summary>Rows out of boxes, later ones over earlier ones: from and to in tiles, and the letter.</summary>
		private static string[] Plan(int wide, int high, params (int x0, int y0, int x1, int y1, char c)[] boxes)
		{
			var rows = Enumerable.Range(0, high).Select(_ => Enumerable.Repeat('#', wide).ToArray()).ToArray();
			foreach (var b in boxes)
				for (int y = b.y0; y <= b.y1; y++)
					for (int x = b.x0; x <= b.x1; x++)
						rows[y][x] = b.c;
			return rows.Select(q => new string(q)).ToArray();
		}

		/// <summary>Something on the wall says something from the floor under it.</summary>
		private static void Look(ChapterMap m, float x, string text, float foot = 120f) => m.Things.Add(new DarkThing(ThingKind.Look, new RectangleF(x - 14f, foot - 6f, 28f, 10f), text));

		private static IEnumerable<Point> Line(int y, params int[] xs) => xs.Select(x => new Point(x, y));

		/// <summary>Some of them to touch, so that it's never quiet to begin with.</summary>
		private static int[] Some(Dice dice, int of, int least)
		{
			var all = dice.Shuffle(Enumerable.Range(0, of).ToList());
			return all.Take(least + dice.Next(of - least + 1)).ToArray();
		}

		/// <summary>The first three of the front row, and a gate that waits for quiet. Everybody else has a niche in the wall.</summary>
		private static ChapterMap Corridor(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("corridor", hue.Room, Plan(50, 14, (2, 6, 47, 11, '.'), (2, 7, 47, 10, 'r'), (0, 8, 49, 9, 'r'), (0, 8, 0, 9, '1'), (49, 8, 49, 9, '2'))) { Lively = true };
			m.Way('1', "foyer").Way('2', "verse1");
			Dice dice = r.Dice("choir/corridor");
			int gone = dice.Next(3) + 7, n = 0;
			for (float x = 84f; x < 920f; x += 76f)
			{
				// (Where the three stand there's only wall behind them)
				if (x is > 330f and < 610f)
					continue;
				n++;
				m.Hang(hue.Big("Alcove" + (n == gone ? 1 : n % 2 == 0 ? 2 : 0)), x, 121f);
				if (n == gone)
					Look(m, x, "* (An empty niche. There's\na hat on the stool.)");
				else if (n == 2)
					Look(m, x, "* (Asleep. It's breathing in.\nIt's been breathing in a while.)");
			}
			m.Stand(hue.Big("Candles", 14, 8), 356f, 133f, true, "* (Wax. It's stopped\nhalfway down.)", "").Stand(hue.Big("Candles", 14, 8), 536f, 131f, true, "* (Two candles and a stump.)", "");
			m.With(new QuietRow("threeskulls", Line(6, 20, 22, 24), Some(dice, 3, 1), hue)).With(new BoneGate("threegate", hue, Enumerable.Range(6, 6).Select(y => new Point(29, y)), "solved:threeskulls"));
			return m;
		}

		/// <summary>What the room maker leaves lying about, as things of theirs.</summary>
		private static void Dress(ChapterMap m, Hue hue, Dice dice)
		{
			foreach ((char c, string[] art, string[] texts) in new[]
			{
				('b', new[] { "Pages", "Lectern" }, new[] { "* (It's page one, and page one,\nand page one.)", "* (Somebody wrote LOUDER in\nthe margin. In the same hand,\nunder it: NO.)" }),
				('B', new[] { "Crate" }, new[] { "* (Tuning forks. All of them\nare humming the same note.)" }),
				('p', new[] { "Pipe" }, new[] { "* (A spare organ pipe. Someone\nin there breathes in.)" }),
				('o', new[] { "Candles", "Lectern" }, new[] { "* (Somebody blew one out. That\ntakes lungs.)", "* (The last page is missing.)" }),
				('t', new[] { "Candles" }, new[] { "* (It leans away from the music.)" }),
			})
				foreach (Point p in m.All(c))
				{
					int i = dice.Next(art.Length);
					m.Stand(hue.Big(art[i], 17, 13), p.X * DarkMap.Tile + 10f + dice.Next(5) - 2, p.Y * DarkMap.Tile + 17f + dice.Next(3), true, texts[i], "");
				}
		}

		/// <summary>The practice rooms: nobody drew the way through them. Behind every door on the wall somebody's rehearsing.</summary>
		private static ChapterMap Verse(DarkRecipe r, Hue hue, int i, string back, char west, string next, char east)
		{
			string name = $"verse{i + 1}";
			var maker = new RoomMaker
			{
				// Practice rooms first; then they've dug on by themselves
				Shape = i == 0 ? RoomMaker.Style.Hall : i == 1 ? RoomMaker.Style.Walk : RoomMaker.Style.Cave,
				Width = 28 + 4 * Math.Min(3, r.Size / 180), Height = 18 + i * 2, West = west.ToString(), East = east.ToString(),
				Holds = (i == 0 ? "U" : i == 1 ? "S" : "") + "c", Clutter = r.Has(ObjectFamily.Book) ? "obbpBt" : "obpBt", Lots = 4 + i, Carpet = i == 0,
			};
			string[] rows = maker.Make(r, "choir/" + name);
			// Up at the top there has to be room for a wall; and what's only a way through is all carpet
			int over = Math.Max(0, 6 - Array.FindIndex(rows, q => q.Any(c => c != '#')));
			rows = Enumerable.Repeat(new string('#', rows[0].Length), over).Concat(i == 1 ? rows.Select(q => q.Replace('.', 'r')) : rows).ToArray();
			var m = new ChapterMap(name, i == 1 ? hue.Dark : hue.Room, rows) { Lively = true };
			m.Way(west, back).Way(east, next);
			if (i == 1)
				m.Say('S', "* (They're still singing.)\n* (You notice that you know\nthe words.)");
			m.Chests("choir");
			Dice dice = r.Dice("choir/dress" + i);
			Dress(m, hue, dice);
			if (i != 1)
			{
				// A door wherever the wall is straight for long enough
				int run = 0, made = 0, first = dice.Next(3);
				for (int x = 0; x < m.Width; x++)
				{
					int top = TheatreSkin.Foot(m, x);
					run = top > 0 && x > 0 && TheatreSkin.Foot(m, x - 1) == top ? run + 1 : 0;
					if (run < 4 || made >= 6)
						continue;
					float at = (x - 1) * DarkMap.Tile + dice.Next(7) - 3;
					int which = (first + made++) % 3;
					m.Hang(hue.Big("Closet" + which), at, top * DarkMap.Tile + 1f);
					if (made <= 3)
						m.Things.Add(new DarkThing(ThingKind.Look, new RectangleF(at - 12f, top * DarkMap.Tile - 6f, 24f, 9f), which switch
						{
							0 => "* (Somebody's in there, going\nla. Only la.)",
							1 => "* (DO NOT DISTURB.)\n* (Under it: DO NOT STOP.)",
							_ => "* (It's come off its hinges.)\n* (High C.)",
						}));
					run = -1;
				}
			}
			if (i == 0)
				m.Put('U', UprightCast(r));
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

		/// <summary>Up above the stage. He's down there, practising, and there are five on the rail between here and the dressing rooms.</summary>
		private static ChapterMap Gallery(DarkRecipe r, Hue hue, string back, char west)
		{
			var m = new ChapterMap("gallery", hue.Room, Plan(48, 21, (2, 6, 45, 11, '.'), (2, 7, 45, 10, 'r'), (0, 8, 47, 9, 'r'), (0, 8, 0, 9, west), (47, 8, 47, 9, '6'))) { Lively = true };
			m.Way(west, back).Way('6', "dressing");
			Dice dice = r.Dice("choir/gallery");
			// The same man, every time
			(string art, float x, float bottom)[] wall = { ("Portrait0", 92f, 78f), ("Portrait1", 176f, 66f), ("Portrait2", 252f, 73f), ("Portrait1", 512f, 70f), ("Portrait0", 604f, 76f), ("Portrait2", 684f, 64f), ("Portrait0", 784f, 79f), ("Portrait1", 862f, 65f) };
			foreach ((string art, float x, float bottom) in wall)
				m.Hang(hue.Big(art), x, bottom);
			Look(m, 92f, "* (THE FIRST CONDUCTOR.)");
			Look(m, 604f, "* (THE SECOND CONDUCTOR.)\n* (Same wig.)");
			Look(m, 784f, "* (THE THIRD CONDUCTOR.)\n* (They've stopped changing\nthe frame.)");
			Look(m, 684f, "* (Turned to the wall. On the\nback: \"MY GOOD SIDE.\")");
			for (int i = 0; i < 7; i++)
				m.Stand(hue.Big("Rail", 122, 5), 101f + i * 119f, 241f, true, i == 2 ? "* (A long way down.)\n* (Someone's waving a stick at\nnobody.)" : "* (The rail. Knuckles, mostly.)", "");
			// What's down there: the stage, and him
			m.Hang(hue.Big("Moon"), 430f, 340f).Hang(hue.Big("Footlights"), 330f, 412f).Hang(hue.Big("Staves0"), 640f, 350f);
			m.Cast.Add(new DarkCast { Key = "MoriBelow", Kind = Mori, When = "!beat:Mori&!spared:Mori", Feet = new Vector2(330f, 396f) });
			m.With(new QuietRow("fiveskulls", Line(6, 14, 16, 18, 20, 26), Some(dice, 4, 2), hue)).With(new BoneGate("fivegate", hue, Enumerable.Range(6, 6).Select(y => new Point(23, y)), "solved:fiveskulls"));
			m.Foes.AddRange(RoomFoes.Pick(r, "gallery", 2, ObjectFamily.Door));
			return m;
		}

		private static ChapterMap Dressing(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("dressing", hue.Room, Plan(24, 14, (2, 6, 21, 11, '.'), (5, 8, 18, 10, 'r'), (0, 8, 23, 9, 'r'), (0, 8, 0, 9, '6'), (23, 8, 23, 9, '7'), (13, 8, 13, 8, 'M')));
			m.Way('6', "gallery").Way('7', "organ");
			m.Stand(hue.Big("Vanity", 80, 14), 142f, 132f, true, "* (A note in the frame: SMILE.)\n* (Under it: WITH WHAT.)", "").Stand(hue.Big("Stool", 14, 8), 146f, 149f, true, "* (It's never been sat on.)", "");
			m.Stand(hue.Big("Flowers", 20, 10), 210f, 131f, true, "* (To Mezza, from an admirer.)\n* (All the i's are dotted with\nlittle skulls.)", "").Stand(hue.Big("Flowers", 20, 10), 66f, 137f, true, "* (More flowers. The same pen.)", "");
			m.Stand(hue.Big("Screen", 66, 10), 372f, 134f, true, "* (A gown. No room in it for\nanybody, which is a mercy.)", "");
			m.Hang(hue.Big("Poster1"), 252f, 66f);
			m.Put('M', new DarkCast
			{
				Key = "Mezza", Kind = Mezza, When = "!beat:Mezza&!spared:Mezza|spared:Mezza&!beat:Paige&!spared:Paige",
				Scenes = new[]
				{
					new DarkScene("* MEZZA MORTA: You clap like\nsomeone with hands. I'm jealous.") { When = "spared:Mezza" },
					new DarkScene("* MEZZA MORTA: Somebody is\nplaying my solo in the next room.", "* UPRIGHT: (through the wall)\nSomebody is singing over my\nscales.",
						"* MEZZA MORTA: It's quite good,\nfor a wardrobe.", "* UPRIGHT: (through the wall)\nPIANO.") { When = "spared:Upright&!heardwall", Sets = "heardwall" },
					new DarkScene("* MEZZA MORTA: No lungs. No neck.\nI hit the high C out of SPITE.", "* MEZZA MORTA: He says I hold my\nnotes too long.",
						"* MEZZA MORTA: What would I be\nsaving my breath for?")
					{
						Ask = "* (She's waiting for something.)", Yes = "Applaud", No = "Leave",
						IfYes = new DarkScene("* MEZZA MORTA: An encore? You\npoor thing. You want an ENCORE.") { Fights = true },
						IfNo = new DarkScene("* MEZZA MORTA: Walking out.\nThey all walk out."),
					},
				},
			});
			return m;
		}

		/// <summary>Three pipes, to be played in the order the board shows. The board is pipes too: short, tall, middle.</summary>
		private static ChapterMap Organ(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("organ", hue.Room, Plan(34, 14, (2, 6, 31, 11, '.'), (2, 8, 29, 10, 'r'), (0, 8, 2, 9, 'r'), (0, 8, 0, 9, '7'), (28, 6, 29, 8, 'r'), (28, 4, 29, 4, '8'), (28, 5, 29, 5, 'r'), (28, 6, 29, 6, 'G')));
			m.Way('7', "dressing").Way('8', "library");
			m.Arrivals["8"] = new Vector2(580f, 158f);
			m.Gate("solved:organ", "* (There's no handle. Only a\nkeyhole in the shape of a tune.)");
			m.With(new StageDoor("organdoor", hue.Big("SideDoor", 64, 1), new Vector2(580f, 122f), "solved:organ"));
			m.Stand(hue.Big("Organ", 206, 16), 176f, 135f, true, "* (Every pipe is a throat.)\n* (It'd rather not talk about it.)", "");
			Dice dice = r.Dice("choir/organ");
			List<int> standing = dice.Shuffle(new List<int> { 0, 1, 2 }), order = dice.Shuffle(new List<int> { 0, 1, 2 });
			// The board, over them
			m.Hang(hue.Big("Sign"), 430f, 76f);
			var small = new Strip($"BoneChoir/{hue.Name}/MiniPipes", 3);
			var big = Enumerable.Range(0, 3).Select(n => new Strip($"BoneChoir/{hue.Name}/BigPipe{n}", 2)).ToArray();
			m.With(new OrganPuzzle("organ", Line(6, 18, 21, 24), order.Select(o => standing.IndexOf(o)), order.ToArray(), small, new Vector2(430f, 72f))
			{
				DrawOne = (i, feet, lit) => big[standing[i]].Draw(feet, lit ? 1 : 0),
				Done = new DarkScene("* (Behind the wall, forty\nskeletons join in.)"),
				Wrong = new[]
				{
					new DarkScene("* (Someone in the wall sighs, and\nhums it: the way it is on the\nboard, left to right.)") { When = "missed:organ>=3" },
					new DarkScene("* (Too soon. Someone in the wall\ncoughs.)"),
				},
			});
			return m;
		}

		private static ChapterMap Library(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("library", hue.Room, Plan(34, 21, (2, 6, 31, 17, '.'), (5, 9, 28, 11, 'r'), (5, 9, 7, 17, 'r'), (26, 9, 28, 17, 'r'), (6, 18, 7, 20, 'r'), (26, 18, 27, 20, 'r'), (6, 20, 7, 20, '8'), (26, 20, 27, 20, '9'), (19, 9, 19, 9, 'C')));
			m.Way('8', "organ").Way('9', "bar");
			int books = r.Count(ObjectFamily.Book);
			string all = books > 0 ? "* (One of them is yours.)\n* (It's been taken out 112 times.)" : "* (All of them are about somebody\nwho gets to the end.)";
			m.Stand(hue.Big("Shelves0", 70, 14), 84f, 134f, true, all, "").Stand(hue.Big("Shelves1", 70, 14), 156f, 132f, true, "* (\"The Organ For Beginners\".)\n* (Every page is torn out but\nthe photo.)", "")
				.Stand(hue.Big("Shelves0", 70, 14), 268f, 135f, true, "* (\"Rests And How To Avoid Them\",\nby M. Mori.)", "").Stand(hue.Big("Shelves1", 70, 14), 454f, 133f, true, "* (A shelf of last pages.)\n* (Other people's.)", "").Stand(hue.Big("Shelves0", 70, 14), 584f, 134f, true, "* (Hymns, by weight.)", "");
			m.Stand(hue.Big("Ladder", 26, 10), 212f, 140f, true, "* (There's a rung missing.)\n* (It's in use as a bookmark.)", "");
			m.Stand(hue.Big("Shelves1", 70, 16), 236f, 328f, true, "* (\"Quiet: A History\". It's very\nthin.)", "").Stand(hue.Big("Shelves0", 70, 16), 440f, 331f, true, "* (Cookbooks. For whom?)", "");
			m.Stand(hue.Big("Desk", 80, 18), 322f, 196f, true, "* (A stamp on a chain: SHHH.)", "");
			// What she marks her place with comes out of the real chest
			string mark = r.Loot.Select(n => ItemID.Search.TryGetId(n, out int id) ? Lang.GetItemNameValue(id) : "").FirstOrDefault(n => n.Length is > 0 and <= 20);
			m.Put('C', new DarkCast
			{
				Key = "Paige", Kind = Paige, When = "!beat:Paige",
				Scenes = new[]
				{
					new DarkScene("* PAIGE: The bar's on your way.\nThe stage door will open for\nyou now.", "* PAIGE: Tell him I'm sorry. No.\nTell him I'm NOT.") { When = "spared:Paige" },
					new DarkScene("* PAIGE: Shhh. ...Sorry. Habit.",
						mark != null ? $"* PAIGE: I turn his pages.\n* (Her bookmark is your\n{mark}.)" : "* PAIGE: I turn the pages for him.\nAll but one.",
						"* PAIGE: It was never lost. He\nasked me to hide it.\nHe wouldn't say why.")
					{
						Ask = "* (She's sitting on a page.)", Yes = "Take it", No = "Leave it",
						IfYes = new DarkScene("* PAIGE: I've read it. You won't\nlike it. There's nothing THERE.") { Fights = true },
						IfNo = new DarkScene("* PAIGE: Thank you. We can go on,\nthen. And on."),
					},
				},
			});
			Vector2 page = m.Mark('C');
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(page.X - 8f, page.Y - 12f, 16f, 12f))
			{
				When = "beat:Paige", Scenes = new[] { new DarkScene("* (A page, face down on the\ncarpet.)", "* (There's one bar on it, and one\nsign in the bar. A rest.)") },
			});
			return m;
		}

		/// <summary>Where nothing's asked of anybody. He's been open for the interval since before there was one.</summary>
		private static ChapterMap Bar(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("bar", hue.Room, Plan(24, 14, (2, 6, 21, 11, '.'), (4, 8, 19, 10, 'r'), (19, 9, 23, 10, 'r'), (23, 9, 23, 10, '9'), (4, 5, 5, 8, 'r'), (4, 4, 5, 4, '7')));
			m.Way('9', "library").Way('7', "foyer");
			m.Arrivals["7"] = new Vector2(100f, 158f);
			m.With(new StageDoor("bardoor", hue.Big("SideDoor", 64, 1), new Vector2(100f, 122f), null));
			m.Hang(hue.Big("BarBack"), 262f, 112f).Hang(hue.Big("Portrait2"), 400f, 74f);
			var who = new DarkCast { Key = "Barman", Kind = Barman, Feet = new Vector2(262f, 130f) };
			who.Scenes = new[]
			{
				new DarkScene("* BARMAN: If you're off to see\nhim, tell him it's my round.") { When = "waited&spared:Paige|waited&beat:Paige" },
				new DarkScene("* BARMAN: It's still coming.") { When = "waited" },
				new DarkScene("* BARMAN: We're closed. We open in\nthe interval.", "* BARMAN: There's one coming any\nminute. I can feel it.")
				{
					Ask = "* BARMAN: Wait with me?", Yes = "Wait", No = "Not now",
					IfYes = new DarkScene("* BARMAN: ...", "* BARMAN: ...", "* BARMAN: This is nice. This is\nnearly an interval.") { Sets = "waited", Heals = true },
					IfNo = new DarkScene("* BARMAN: No. You're right.\nYou'd miss it."),
				},
			};
			m.Cast.Add(who);
			m.Stand(hue.Big("Bar", 144, 26), 262f, 151f, true, "* (A glass, polished to a point.)", "");
			// (Z over the counter is Z at him)
			m.Things.RemoveAt(m.Things.Count - 1);
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(212f, 128f, 100f, 27f)) { Scenes = who.Scenes, Who = who });
			m.Stand(hue.Big("Stool", 14, 8), 176f, 169f, true, "* (Dust, in the shape of nobody.)", "").Stand(hue.Big("Stool", 14, 8), 352f, 171f, true, "* (RESERVED.)", "");
			m.Stand(hue.Big("Settee", 80, 16), 398f, 146f, true, "* (For the interval.)", "");
			return m;
		}

		private const string Hushed = "solved:frontrow&hushed|solved:frontrow&beat:Tibias";

		/// <summary>The whole front row. One of them won't be quiet, whatever's done to the others: he isn't one of them.</summary>
		private static ChapterMap Stalls(DarkRecipe r, Hue hue)
		{
			Dice dice = r.Dice("choir/stalls");
			int seat = new[] { 0, 3, 6 }[dice.Next(3)];
			var places = Enumerable.Range(0, 7).Select(i => 10 + i * 2).ToList();
			var m = new ChapterMap("stalls", hue.Room, Plan(42, 24, (2, 6, 39, 20, '.'), (3, 8, 38, 10, 'r'), (18, 8, 21, 20, 'r'), (18, 21, 21, 23, 'r'), (18, 23, 21, 23, '8'),
				(33, 6, 34, 8, 'r'), (33, 4, 34, 4, '9'), (33, 5, 34, 5, 'r'), (33, 6, 34, 6, 'G'), (places[seat], 7, places[seat], 7, 'T'), (30, 11, 30, 11, 'Q')));
			m.Way('8', "foyer").Way('9', "wings");
			m.Arrivals["9"] = new Vector2(680f, 158f);
			m.Gate(Hushed, "* (TO THE WINGS. QUIET PLEASE.)");
			m.With(new StageDoor("wingsdoor", hue.Big("SideDoor", 64, 1), new Vector2(680f, 122f), Hushed));
			// The stage, with the curtain in the way
			m.Hang(hue.Big("DrapeLeft"), 74f, 121f).Hang(hue.Big("DrapeRight"), 600f, 121f).Hang(hue.Big("Footlights"), 240f, 122f).Hang(hue.Big("Footlights"), 430f, 122f);
			m.With(new QuietRow("frontrow", Line(6, places.Where((_, i) => i != seat).ToArray()), Some(dice, 6, 3), hue));
			var tibias = new DarkCast
			{
				Key = "TibiasStalls", Kind = Tibias, When = "!beat:Tibias",
				Scenes = new[]
				{
					new DarkScene("* TIBIAS: (whispering) IS THIS\nQUIET ENOUGH?") { When = "hushed" },
					new DarkScene("* TIBIAS: What? I'm not singing!\nI'm BREATHING! With a TUNE!", "* TIBIAS: All right! ALL RIGHT!\nThis is me being quiet!") { When = "solved:frontrow", Sets = "hushed" },
					new DarkScene("* TIBIAS: You can't hush ME!\nI'm in the MIDDLE of something!", "* TIBIAS: Do the others first!\nThey started it!"),
				},
			};
			m.Put('T', tibias);
			// Seats, in rows that aren't quite, with an aisle
			for (int row = 0; row < 4; row++)
				foreach ((float x, int i) in new[] { (104f, 0), (182f, 1), (270f, 2), (510f, 3), (590f, 4), (668f, 5) })
				{
					if (row == 0 && i is 4 || row == 2 && i == 1)
						continue;
					m.Stand(hue.Big("Seats3", 74, 12), x + (row % 2) * 9f, 256f + row * 46f + i % 3, true, ((row * 7 + i) % 5) switch
					{
						0 => "* (Dust. Someone wrote ENCORE\nin it.)", 1 => "* (Row F. All of them are row F.)", 2 => "* (Folded up. It bites.)", 3 => "* (There's a programme on it.\nIt's still warm.)", _ => "* (Nobody's ever sat here.)\n* (It's the best seat.)",
					}, "");
				}
			m.Put('Q', r.First(ObjectFamily.Seat), new DarkScene("* (Your own seat, on the aisle.)\n* (It's warm.)"));
			return m;
		}

		/// <summary>Behind it all: ropes, sandbags, the moon. A place to breathe in.</summary>
		private static ChapterMap Wings(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("wings", hue.Dark, Plan(24, 14, (3, 5, 20, 10, '.'), (9, 11, 10, 13, '.'), (9, 13, 10, 13, '9'), (19, 7, 23, 8, '.'), (23, 7, 23, 8, '1'), (13, 7, 13, 7, 'S'), (6, 7, 6, 7, 'V')));
			m.Way('9', "stalls").Way('1', "stage");
			m.Hang(hue.Big("Sandbag"), 92f, 74f).Hang(hue.Big("Sandbag"), 306f, 88f).Hang(hue.Big("Moon"), 214f, 84f).Hang(hue.Big("Sandbag"), 346f, 58f).Hang(hue.Big("DrapeRight"), 392f, 128f);
			m.Say('S', "* (Behind the curtain, someone\ncounts to four.)\n* (They never say five.)");
			m.Stand(hue.Big("Crate", 26, 12), 78f, 119f, true, "* (Props. A crown, a pistol, a\nthunderstorm.)", "").Stand(hue.Big("Pipe", 16, 10), 160f, 116f, true, "* (It's humming, to itself.)", "").Stand(hue.Big("Lectern", 16, 8), 330f, 118f, true, "* (The running order.)\n* (1. The Anthem.)\n* (2. See 1.)", "");
			m.Put('V', new DarkCast
			{
				Key = "MezzaWings", Kind = Mezza, When = "spared:Mezza", Facing = 1, Scenes = new[] { new DarkScene("* MEZZA MORTA: He's shaking. I\nhave never seen him shake.", "* MEZZA MORTA: I didn't think\nthere was enough of him.") },
			});
			return m;
		}

		private static ChapterMap Stage(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("stage", hue.Room, Plan(34, 18, (2, 6, 31, 13, '.'), (0, 9, 2, 10, '.'), (0, 9, 0, 10, '1'), (28, 4, 29, 4, '2'), (28, 5, 29, 5, '.'), (28, 6, 29, 6, 'G'), (16, 8, 16, 8, 'A'), (5, 7, 5, 7, 'H'), (23, 7, 23, 7, 'J')));
			m.Way('1', "wings").Way('2', "lastdoor");
			m.Arrivals["2"] = new Vector2(580f, 158f);
			m.Gate(MoriDone, "* (The way out.)\n* (A baton taps behind you.)");
			m.With(new StageDoor("lastway", hue.Big("SideDoor", 64, 1), new Vector2(580f, 122f), MoriDone));
			m.Hang(hue.Big("DrapeLeft"), 74f, 124f).Hang(hue.Big("DrapeRight"), 518f, 124f).Hang(hue.Big("Moon"), 236f, 92f).Hang(hue.Big("Chandelier"), 400f, 92f);
			m.Hang(hue.Big("Footlights"), 160f, 279f).Hang(hue.Big("Footlights"), 345f, 279f).Hang(hue.Big("Footlights"), 530f, 279f);
			m.Stand(hue.Big("Lectern", 16, 8), 292f, 178f, true, "* (Page one. The corner is worn\nround.)", "");
			m.Put('H', new DarkCast { Key = "TibiasStage", Kind = Tibias, When = "spared:Tibias", Facing = 1, Scenes = new[] { new DarkScene("* TIBIAS: (whispering) I'M GOING\nTO BE SO QUIET.") } });
			m.Put('J', new DarkCast { Key = "UprightStage", Kind = Upright, When = "spared:Upright", Scenes = new[] { new DarkScene("* UPRIGHT: Four bars. Then a rest.\nI'm told that's the hard part.") } });
			m.Put('A', new DarkCast
			{
				Key = "Mori", Kind = Mori, When = "!beat:Mori&!spared:Mori",
				Scenes = new[]
				{
					new DarkScene("* MAESTRO MORI: Back in your\nseat? Good. From the top.")
					{
						When = "met:Mori",
						Then = new DarkScene { Ask = "* (Hold up the last page?)", Yes = "Hold it up", No = "Not yet", IfYes = new DarkScene { Fights = true } },
					},
					new DarkScene("* MAESTRO MORI: Late. Sit. We'll\ntake it from the...", "* MAESTRO MORI: What is that.\nWho gave you that.",
						"* MAESTRO MORI: Do you know what a\nrest IS? They lie down.",
						"* MAESTRO MORI: Four hundred\nyears without a break, and\nthey'd simply lie down.",
						r.IsIn(DarkBiome.Dungeon) ? "* MAESTRO MORI: Every night the\nold man at the gate sends me\nsomeone." : "* MAESTRO MORI: Every night\nsomeone falls in and hears us.",
						"* MAESTRO MORI: Every night they\nleave before the end. So there\nIS no end.", "* MAESTRO MORI: Eyes on me!\nEveryone! FROM THE TOP!")
					{
						Sets = "met:Mori", Fights = true,
					},
				},
			});
			return m;
		}

		/// <summary>A door with no handle, and four lamps over it that come on one by one while nobody moves.</summary>
		private static ChapterMap LastDoor(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("lastdoor", hue.Dark, Plan(22, 16, (7, 7, 14, 12, 'r'), (10, 13, 11, 15, 'r'), (10, 15, 11, 15, '2'), (10, 5, 11, 5, '3'), (10, 6, 11, 6, 'r'), (10, 7, 11, 7, 'G')));
			m.Way('2', "stage").Way('3', "fountain");
			m.Arrivals["3"] = new Vector2(220f, 178f);
			m.Gate("solved:lastdoor", "* (It's asleep. It would like\nto stay that way.)");
			m.With(new StageDoor("lastleaf", hue.Big("LastDoor", 92, 1), new Vector2(220f, 160f), "solved:lastdoor"));
			m.Hang(hue.Big("Staves1"), 60f, 110f).Hang(hue.Big("Staves2"), 392f, 190f);
			DarkScene Lean(string who, string says) => new("* " + says) { When = "spared:" + who };
			var lamps = new Strip($"BoneChoir/{hue.Name}/Lamp", 2);
			m.With(new RestDoor("lastdoor", lamps, new Vector2(220f, 42f))
			{
				Nudge = new[]
				{
					Lean("Paige", "PAIGE: Shh. Stand with me."), Lean("Mezza", "MEZZA MORTA: Hold it. Hold it.\nHOLD it."), Lean("Upright", "UPRIGHT: It's marked, you know.\nPut your feet down."), Lean("Tibias", "TIBIAS: (whispering) WE'RE\nSUPPOSED TO STAND STILL!"),
					new DarkScene("* (A skull over the door opens\none eye.)", "* SKULL: You're very loud, for\none person."),
				},
			});
			return m;
		}

		private static ChapterMap Fountain(Hue hue)
		{
			var m = new ChapterMap("fountain", hue.Dark, Plan(24, 17, (6, 3, 17, 4, '.'), (3, 5, 20, 12, '.'), (9, 6, 14, 12, 'r'), (11, 13, 12, 16, 'r'), (11, 16, 12, 16, '3'),
				(9, 4, 10, 4, 'f'), (11, 4, 12, 4, 'F'), (13, 4, 14, 4, 'f'), (6, 7, 6, 7, 'A'), (17, 7, 17, 7, 'D'), (5, 10, 5, 10, 'E'), (18, 10, 18, 10, 'H')));
			m.Way('3', "lastdoor");
			m.Hang(hue.Big("Staves0"), 84f, 60f).Hang(hue.Big("Staves2"), 430f, 110f);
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
				When = "beat:Mori", Scenes = new[] { new DarkScene("* (A baton, snapped in two.)", "* (Forty skeletons are waiting for somebody to pick it up.)") },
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
		public static readonly FoeKind Tibias = new() { Key = "Tibias", Name = "TIBIAS", Tough = 1.3f, Sprite = Art + "Tibias", Fight = () => new TibiasEnemy() };
		/// <summary>Never fights: he's working.</summary>
		private static readonly FoeKind Barman = new() { Key = "ChoirBarman", Name = "BARMAN", Sprite = "MercyMode/DarkWorld/Tiles/BoneChoir/Blue/Barman", Fight = () => new TibiasEnemy() };
		public static readonly FoeKind Upright = new() { Key = "Upright", Name = "UPRIGHT", Tough = 1.6f, Sprite = Art + "Upright", Fight = () => new UprightEnemy() };
		public static readonly FoeKind Mezza = new() { Key = "Mezza", Name = "MEZZA MORTA", Tough = 1.5f, Strong = 1.1f, Gait = Gait.Float, Sprite = Art + "Mezza", Fight = () => new MezzaEnemy() };
		public static readonly FoeKind Paige = new() { Key = "Paige", Name = "PAIGE", Tough = 1.8f, Strong = 1.1f, Sprite = Art + "Paige", Fight = () => new PaigeEnemy() };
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

	/// <summary>
	/// A theatre from behind the ropes: a papered wall with panels and a rail, dark boards ('.') and on them a wine red carpet
	/// ('r', ways out, and marks that lie on it) with a woven border. The Dungeon's colour is in the wall, never in the carpet.
	/// Everything follows from the rows. (tools/art/bone_choir_look.py draws the same, to look at rooms without the game.)
	/// </summary>
	public sealed class TheatreSkin : TileSkin
	{
		private const int T = DarkMap.Tile;
		/// <summary>From the floor up to where the wall ends.</summary>
		public const int WallTall = 108;
		private static readonly Color edge = new(44, 12, 28), trim = new(187, 132, 112), trimDark = new(132, 80, 79), band = new(86, 27, 53), knot = new(138, 63, 86), line = new(150, 71, 95), fill = new(122, 42, 70), fleck = new(109, 36, 62);
		private static readonly string[] crown = { "..#..", ".###.", "#.#.#", "#####", ".#.#." }, note = { "..##", "..#.", "###.", "##.." }, bone = { "#..#", "####", "#..#" };

		private readonly Color paper, print, rail, railDark, panel, groove, lip, skirt, board, seam, boardLight;
		private readonly bool bare;
		private readonly RoomPiece cases;
		private Texture2D drawn;
		private ChapterMap of;
		private int version;

		/// <param name="wall">Paper, its print, rail, dark rail, panel, groove, lip, skirting, boards, their seams, a light one.</param>
		/// <param name="bare">Without a wall behind it: a way through the dark.</param>
		public TheatreSkin(string hue, uint[] wall, bool bare = false) : base("MercyMode/DarkWorld/Tiles/BoneChoir")
		{
			cases = new($"BoneChoir/{hue}/Case", 1, 1);
			Color Of(int i) => new((int)(wall[i] >> 16 & 255), (int)(wall[i] >> 8 & 255), (int)(wall[i] & 255));
			(paper, print, rail, railDark, panel, groove, lip, skirt, board, seam, boardLight) = (Of(0), Of(1), Of(2), Of(3), Of(4), Of(5), Of(6), Of(7), Of(8), Of(9), Of(10));
			this.bare = bare;
		}

		public override void Draw(ChapterMap m, Vector2 cam, Vector2 view, int age)
		{
			if (drawn == null || of != m || version != m.Version || drawn.IsDisposed)
			{
				drawn?.Dispose();
				drawn = new Texture2D(Main.graphics.GraphicsDevice, m.Width * T, m.Height * T);
				drawn.SetData(Paint(m));
				(of, version) = (m, m.Version);
			}
			DrDraw.Sb.Draw(drawn, Vector2.Zero, Color.White);
			foreach (Point p in m.All('S'))
				TextMap.DrawStar(p.X * T + T / 2f, p.Y * T + T / 2f, age);
			// (What's worth keeping down here is in a violin case)
			foreach (Point p in m.All('c'))
				cases.Draw(new Vector2(p.X * T + T / 2f, p.Y * T + T - 1f), m.Things.Any(t => t.Kind == ThingKind.Chest && t.Box.Touches(new RectangleF(p.X * T + 4f, p.Y * T + 4f, 12f, 12f)) && DarkTalk.IsOpen(t.Text)));
		}

		public override void DrawOver(ChapterMap m, Vector2 player) { }

		private static bool Floor(ChapterMap m, int x, int y) => m.At(Math.Clamp(x, 0, m.Width - 1), Math.Clamp(y, 0, m.Height - 1)) != '#';

		/// <summary>Carpet, and what lies on it (at its corner it still has two neighbours).</summary>
		private static bool Rug(ChapterMap m, int x, int y)
		{
			char At(int a, int b) => m.At(Math.Clamp(a, 0, m.Width - 1), Math.Clamp(b, 0, m.Height - 1));
			bool Plain(char c) => c == 'r' || char.IsDigit(c);
			return Plain(At(x, y)) || At(x, y) is not ('#' or '.') && new[] { At(x - 1, y), At(x + 1, y), At(x, y - 1), At(x, y + 1) }.Count(Plain) > 1;
		}

		private static int Mix(int a, int b) => (a * 7349 + b * 9151 + a * b * 31) % 997;

		/// <summary>Where the floor starts under each column, in tiles, or -1. A doorway four wide or less goes by what's beside it: its door covers it.</summary>
		private static int[] Foots(ChapterMap m)
		{
			var top = Enumerable.Range(0, m.Width).Select(x => Enumerable.Range(0, m.Height).Where(y => Floor(m, x, y)).DefaultIfEmpty(-1).First()).ToArray();
			var foot = (int[])top.Clone();
			for (int x = 1; x < m.Width - 2; x++)
				if (top[x] >= 0 && top[x - 1] > 0 && top[x] < top[x - 1])
				{
					int end = x;
					while (end < m.Width && top[end] >= 0 && top[end] < top[x - 1])
						end++;
					for (int i = x; end - x <= 4 && i < end; i++)
						foot[i] = top[x - 1];
				}
			return foot;
		}

		/// <summary>The row the floor starts at under the wall, or -1.</summary>
		public static int Foot(ChapterMap m, int x) => Foots(m)[x];

		private Color[] Paint(ChapterMap m)
		{
			int w = m.Width * T, h = m.Height * T;
			var paint = new Color[w * h];
			int[] foot = Foots(m);
			for (int x = 0; x < w && !bare; x++)
			{
				int c = x / T, f = foot[c] * T, o = Math.Min(c == 0 || foot[c - 1] != foot[c] ? x % T : T, c == m.Width - 1 || foot[c + 1] != foot[c] ? T - 1 - x % T : T);
				for (int y = Math.Max(0, f - WallTall); y < f; y++)
					paint[y * w + x] = o < 6 ? o == 1 ? rail : o is 0 or 5 ? groove : railDark : Wall(x, f - 1 - y);
			}
			// How far in from the carpet's edge
			var deep = new byte[w * h];
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
					deep[y * w + x] = (byte)(Rug(m, x / T, y / T) ? 11 : 0);
			byte D(int x, int y) => deep[Math.Clamp(y, 0, h - 1) * w + Math.Clamp(x, 0, w - 1)];
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
					deep[y * w + x] = (byte)Math.Min(D(x, y), 1 + Math.Min(Math.Min(D(x - 1, y - 1), D(x, y - 1)), Math.Min(D(x + 1, y - 1), D(x - 1, y))));
			for (int y = h - 1; y >= 0; y--)
				for (int x = w - 1; x >= 0; x--)
					deep[y * w + x] = (byte)Math.Min(D(x, y), 1 + Math.Min(Math.Min(D(x - 1, y + 1), D(x, y + 1)), Math.Min(D(x + 1, y + 1), D(x + 1, y))));
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
				{
					int d = D(x, y);
					if (d > 0)
						paint[y * w + x] = d switch
						{
							1 => edge, 2 => trim, 3 => trimDark, 9 => line, > 9 => Pile(x, y),
							_ => Knot(D(x, y + d) == 0 || D(x, y - d) == 0 ? x : y, d) ? knot : band,
						};
					else if (Floor(m, x / T, y / T))
						paint[y * w + x] = y + 4 >= h || Floor(m, x / T, (y + 4) / T) ? Board(x, y) : Floor(m, x / T, (y + 1) / T) ? skirt : groove;
				}
			return paint;
		}

		private Color Wall(int x, int up)
		{
			if (up < 4)
				return up < 3 ? skirt : lip;
			if (up < 34)
			{
				int q = x % 44, v = up - 4;
				if (q < 2 || q is 5 or 38 && v is >= 5 and <= 24 || v is 5 or 24 && q is >= 5 and <= 38)
					return groove;
				return q == 39 && v is >= 5 and <= 24 || v == 4 && q is >= 5 and <= 39 ? lip : panel;
			}
			if (up < 43)
				return up switch { 34 => railDark, < 37 or 42 => rail, _ => x / 3 % 3 == 2 ? groove : railDark };
			if (up >= WallTall - 5)
				return up == WallTall - 3 ? rail : railDark;
			int row = (up - 46 + 26) / 26 - 1, gx = (x + (row % 2 != 0 ? 17 : 0)) % 34, gy = (up - 46 + 26) % 26;
			return 25 - gy is >= 0 and < 5 && gx < 5 && crown[25 - gy][gx] == '#' || x % 17 == 9 && gy is >= 3 and <= 5 ? print : paper;
		}

		private static bool Knot(int along, int d) => along % 12 + Math.Abs(d - 6) <= 2 || along % 12 - Math.Abs(d - 6) >= 10;

		private static Color Pile(int x, int y)
		{
			int q = Mix(x / 31 + 3, y / 27 + 1), i = x % 31 - q % 19, j = y % 27 - q % 17;
			string[] what = q % 2 == 1 ? note : bone;
			return q % 5 < 2 && j >= 0 && j < what.Length && i is >= 0 and < 4 && what[j][i] == '#' ? fleck : fill;
		}

		private Color Board(int x, int y)
		{
			int row = y / 9, long_ = 97 + row * 7 % 31, at = x + Mix(row, 5) % 120;
			return y % 9 == 8 || at % long_ == 0 ? seam : y % 9 == 0 && Mix(at / long_, row) % 3 == 0 ? boardLight : board;
		}
	}

	/// <summary>Big doors against the back of a room, shut until a flag. One picture: shut, and beside it open.</summary>
	public sealed class StageDoor : TileGadget
	{
		private readonly RoomPiece art;
		private readonly Vector2 foot;
		private readonly string when;

		public StageDoor(string key, RoomPiece art, Vector2 foot, string when) : base(key) => (this.art, this.foot, this.when) = (art, foot, when);

		private bool Open => DarkStory.AllOpen || DarkStory.Is(when);

		/// <summary>The posts and the curtains, and between them a way through as wide as two tiles.</summary>
		public override bool Blocks(RectangleF r) => new[] { new RectangleF(foot.X - art.Width / 2f, foot.Y - 21f, art.Width / 2f - 20f, 21f), new RectangleF(foot.X + 20f, foot.Y - 21f, art.Width / 2f - 20f, 21f) }.Any(b => b.Touches(r))
			|| !Open && new RectangleF(foot.X - 20f, foot.Y - 21f, 40f, 21f).Touches(r);

		public override void Draw(int age) => art.Draw(foot, Open);

		// (Nothing to work out: the story opens it)
		public override IEnumerable<PuzzleStep> Solution() => Array.Empty<PuzzleStep>();
	}

	/// <summary>A picture with several in a row, one pixel to a map pixel.</summary>
	public sealed record Strip(string Path, int Of)
	{
		private Asset<Texture2D> sheet;

		public void Draw(Vector2 feet, int n)
		{
			sheet ??= ModContent.Request<Texture2D>("MercyMode/DarkWorld/Tiles/" + Path, AssetRequestMode.ImmediateLoad);
			Texture2D t = sheet.Value;
			int w = t.Width / Of;
			DrDraw.Sb.Draw(t, new Vector2((float)Math.Round(feet.X - w / 4f), (float)Math.Round(feet.Y - t.Height / 2f)), new Rectangle(n * w, 0, w, t.Height), Color.White, 0f, Vector2.Zero, 0.5f, SpriteEffects.None, 0f);
		}
	}

	/// <summary>Ribs across the way, tile after tile, until a flag.</summary>
	public sealed class BoneGate : TileGadget
	{
		private readonly Strip art;
		private readonly Point[] at;
		private readonly string when;
		private int down;

		internal BoneGate(string key, BoneChoir.Hue hue, IEnumerable<Point> at, string when) : base(key) => (art, this.at, this.when) = (new Strip($"BoneChoir/{hue.Name}/Ribs", 2), at.ToArray(), when);

		private bool Open => DarkStory.AllOpen || DarkStory.Is(when);

		public override void Enter() => down = Open ? 99 : 0;
		public override bool Blocks(RectangleF r) => !Open && at.Any(p => Square(p, 1f).Touches(r));

		public override void Draw(int age)
		{
			down = Open ? down + 1 : 0;
			for (int i = 0; i < at.Length; i++)
			{
				// (One after the other, from the back)
				Vector2 feet = Middle(at[i]) + new Vector2(0f, 4f);
				int n = down > i * 5 ? 1 : 0;
				if (n == 1)
					art.Draw(feet, 1);
				else
					Map.Actors.Add((feet.Y, () => art.Draw(feet, 0)));
			}
		}

		public override IEnumerable<PuzzleStep> Solution() => Array.Empty<PuzzleStep>();
	}

	/// <summary>Skulls that sing. Touch one and it stops, or starts, and so do the ones beside it; over an empty seat they can't hear each other.</summary>
	public sealed class QuietRow : FlipPuzzle
	{
		private readonly Strip art, note;
		private int age;

		internal QuietRow(string key, IEnumerable<Point> at, IEnumerable<int> presses, BoneChoir.Hue hue) : base(key, at, true, presses)
		{
			(art, note) = (new Strip($"BoneChoir/{hue.Name}/Singers", 3), new Strip($"BoneChoir/{hue.Name}/Note", 1));
			DrawOne = (i, feet, quiet) =>
			{
				art.Draw(feet, quiet ? 2 : (age / 12 + i) % 2);
				if (!quiet)
					note.Draw(feet + new Vector2(11f + (float)Math.Sin(age * 0.05f + i) * 2f, -42f - (age + i * 17) % 60 / 8f), 0);
			};
		}

		protected override bool Beside(int a, int b) => base.Beside(a, b) && Math.Abs(At[a].X - At[b].X) != 4;

		public override void Draw(int age)
		{
			this.age = age;
			base.Draw(age);
		}
	}

	/// <summary>The organ's pipes, and the board over them that shows which comes first.</summary>
	public sealed class OrganPuzzle : OrderPuzzle
	{
		private readonly int[] shown;
		private readonly Strip small;
		private readonly Vector2 board;

		public OrganPuzzle(string key, IEnumerable<Point> at, IEnumerable<int> order, int[] shown, Strip small, Vector2 board) : base(key, at, order) => (this.shown, this.small, this.board) = (shown, small, board);

		public override void Draw(int age)
		{
			for (int i = 0; i < shown.Length; i++)
				small.Draw(board + new Vector2((i - 1) * 19f, 0f), shown[i]);
			base.Draw(age);
		}
	}

	/// <summary>Four lamps, a beat each. After a while of walking about, somebody says something.</summary>
	public sealed class RestDoor : StillPuzzle
	{
		private const int Beat = 40;
		private readonly Strip lamps;
		private readonly Vector2 at;
		private int about;

		public DarkScene[] Nudge { get; init; } = Array.Empty<DarkScene>();

		public RestDoor(string key, Strip lamps, Vector2 at) : base(key, Beat * 4 + 10) => (this.lamps, this.at) = (lamps, at);

		public override void Enter()
		{
			base.Enter();
			about = 0;
		}

		public override void Update(Vector2 feet, bool walking, DarkWalk.Way? held)
		{
			base.Update(feet, walking, held);
			if (!Solved && Still == 0 && ++about == 60 * 12)
				DarkStory.Play(DarkStory.Pick(Nudge));
		}

		public override void Draw(int age)
		{
			for (int i = 0; i < 4; i++)
				lamps.Draw(at + new Vector2((i - 1.5f) * 23f, i is 0 or 3 ? 6f : 0f), Solved || Still >= Beat * (i + 1) ? 1 : 0);
		}

		public override IEnumerable<DarkScene> Scenes() => base.Scenes().Concat(Nudge);
	}
}
