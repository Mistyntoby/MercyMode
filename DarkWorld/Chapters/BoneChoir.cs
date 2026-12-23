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
	public sealed partial class BoneChoir : DarkChapter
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

		/// <summary>What stands far behind a room, on the black. Everything else is in one room and no other.</summary>
		public override string[] Common => new[] { "BoneChoir/Blue/Far", "BoneChoir/Green/Far", "BoneChoir/Pink/Far" };

		public override string Arrival(DarkRecipe r) => r.IsIn(DarkBiome.Dungeon)
			? "* (You fell into a strange, dark place.)\n* (So that's who hums at night.)"
			: r.Has(ObjectFamily.Music) ? "* (You fell into a strange, dark place.)\n* (Someone's playing your song.)"
			: "* (You fell into a strange, dark place.)\n* (Somebody is singing.)";

		// ---------------------------------------------------------------- the way through

		private const string GotPage = "beat:Paige|spared:Paige", MoriDone = "beat:Mori|spared:Mori";
		private static readonly TileSkin blue = new("MercyMode/DarkWorld/Tiles/BoneChoir"), green = new("MercyMode/DarkWorld/Tiles/BoneChoirGreen"), pink = new("MercyMode/DarkWorld/Tiles/BoneChoirPink");

		// (Original, all three: tools/art/bone_choir_music.py)
		private static readonly DarkTrack rehearsal = new("MercyMode/DarkWorld/Tunes/BoneChoir.ogg"), performance = new("MercyMode/DarkWorld/Tunes/BoneChoirStage.ogg", 0.85f),
			lastPage = new("MercyMode/DarkWorld/Tunes/BoneChoirRest.ogg"), party = new("MercyMode/DarkWorld/Tunes/BoneChoirWake.ogg");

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
		public override string[] Maps => new[] { "page", "understudy", "procession" };

		/// <summary>The show, a rehearsal or the funeral. The song never gets home, until the fountain.</summary>
		public override DarkPlace Build(DarkRecipe r)
		{
			Hue hue = Paint(Skin(r));
			List<DarkMap> rooms = r.Map switch { "understudy" => Understudy(r, hue), "procession" => Procession(r, hue), _ => LostPage(r, hue) };
			OffNight(r, rooms);
			foreach (ChapterMap m in rooms.OfType<ChapterMap>())
				House(m, hue);
			foreach (DarkMap m in rooms)
				m.Music = m.Name is "stage" or "crypt" ? performance : m.Name is "lastdoor" or "fountain" or "curtain" ? lastPage : m.Name is "wake" ? party : rehearsal;
			return new DarkPlace(rooms[0].Name, rooms);
		}

		private static List<DarkMap> LostPage(DarkRecipe r, Hue hue)
		{
			int verses = r.Size < 140 ? 1 : r.Size < 420 ? 2 : 3;
			var rooms = new List<DarkMap> { Foyer(r, hue), Corridor(r, hue) };
			// Ways are numbered along the route: 1 out of the foyer, 2 out of the corridor, one more for each practice room, then 6 to 9
			for (int i = 0; i < verses; i++)
				rooms.Add(Verse(r, hue, i, i == 0 ? "corridor" : $"verse{i}", (char)('2' + i), i == verses - 1 ? "gallery" : $"verse{i + 2}", (char)('3' + i)));
			rooms.AddRange(new[] { Gallery(r, hue, $"verse{verses}", (char)('2' + verses)), Dressing(r, hue), Side(r, hue, "dressing", "lost", "props", "spare", "balcony"), Organ(r, hue), Library(r, hue), Bar(r, hue), Stalls(r, hue), Wings(r, hue), Stage(r, hue), LastDoor(r, hue, "stage"), Fountain(hue) });
			return rooms;
		}

		// ---------------------------------------------------------------- the rooms

		/// <summary>A Dungeon's colour: which pictures, and a wall to go with them.</summary>
		internal sealed record Hue(string Name, Color Light, TheatreSkin Room, TheatreSkin Dark)
		{
			public RoomPiece Big(string piece, int width = 0, int deep = 0) => new($"BoneChoir/{Name}/{piece}", width, deep) { Single = true };
			/// <summary>Shut and open, beside each other in one picture.</summary>
			public RoomPiece Door(string piece, int width) => new($"BoneChoir/{Name}/{piece}", width, 1);
			/// <summary>One that hangs from nothing, and drifts.</summary>
			public RoomPiece Adrift(string piece) => new($"BoneChoir/{Name}/{piece}") { Floats = 1.5f };
		}

		private static Hue NewHue(string name, Color light, params uint[] wall) => new(name, light, new TheatreSkin(name, wall), new TheatreSkin(name, wall, true));
		private static readonly Hue blueHue = NewHue("Blue", new Color(196, 200, 255), 0x33439A, 0x3B4CA8, 0x7F97E2, 0x27357C, 0x2D3B8A, 0x27357C, 0x1D2860, 0x6F8BD6, 0x6A85D0),
			greenHue = NewHue("Green", new Color(190, 240, 220), 0x427D6E, 0x4A8979, 0x81C8AF, 0x336457, 0x3A7062, 0x336457, 0x274D43, 0x63AD95, 0x5EA68E),
			pinkHue = NewHue("Pink", new Color(255, 200, 226), 0x83408D, 0x90499A, 0xC68CD5, 0x693271, 0x76397E, 0x693271, 0x512657, 0xB97CC6, 0xB276C0);
		private static Hue Paint(TileSkin s) => s == green ? greenHue : s == pink ? pinkHue : blueHue;

		/// <summary>The foyer of a theatre where everybody's coat is still in the cloakroom, because the show never ended.</summary>
		private static ChapterMap Foyer(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("foyer", hue.Room,
				"##################",
				"##################",
				"##################",
				"##################",
				"########88########",
				"########rr########",
				"###.....GG.....###",
				"###rrrrrrrrrrrr###",
				"###rrrrrPrrrrrrrr1",
				"###rrrrrrrrrArrrr1",
				"#####rr###########",
				"#####77###########") { LightSize = 0.5f, LightTint = hue.Light };
			m.Way('1', "corridor").Way('7', "bar").Way('8', "stalls");
			// (Back out of the stage door: in front of it)
			m.Arrivals["8"] = new Vector2(180f, 158f);
			m.Gate(GotPage, "* (Locked. Behind it, forty people\nare singing the same line.)");
			m.Hang(hue.Adrift("Chandelier"), 180f, 37f).Hang(hue.Big("Poster0"), 239f, 82f).Hang(hue.Big("Rug"), 180f, 182f);
			m.With(new StageDoor("stagedoor", hue.Door("StageDoor", 75), new Vector2(180f, 122f), GotPage));
			string mine = r.Objects.FirstOrDefault(o => o.Family is not (ObjectFamily.Door or ObjectFamily.Trap) && o.Label is { Length: > 0 and <= 16 })?.Label;
			m.Stand(hue.Big("Cloakroom", 75, 12), 99f, 130f, true, "* (Every coat is still here.)\n" + (mine != null ? $"* (So is your {mine}.)" : "* (Nobody ever left early.)"), "");
			Look(m, 239f, "* (TONIGHT: THE ANTHEM.)\n* (The date's been painted over.)");
			m.Stand(hue.Big("Settee", 62, 10), 265f, 133f, true, "* (Programmes. The last page is\nmissing from every one.)", "");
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

		/// <summary>What all of it stands in: the house, empty, row over row until it's too dark to count them.</summary>
		private static ChapterMap House(ChapterMap m, Hue hue)
		{
			string what = m.Name switch
			{
				"corridor" or "organ" or "library" or "chapel" or "crypt" or "hall1" or "hall2" or "tuning" or "verse2" or "vigil" => "Far1",
				"gallery" or "bar" or "dressing" or "side" or "backstage" or "workshop" or "flowers" or "cupboard" or "verse3" => "Far2",
				_ => "Far0",
			};
			var far = new RoomPiece($"BoneChoir/{hue.Name}/{what}") { Single = true, Far = 0.25f };
			const float Wide = 480f, High = 215f;
			// (Never quite the same bit of it behind two rooms)
			int at = m.Name.Sum(c => c);
			int n = 2 + (int)Math.Ceiling(m.Width * DarkMap.Tile / Wide);
			for (float bottom = 262f - at % 4 * 12f; bottom < m.Height * DarkMap.Tile + High; bottom += High)
				for (int i = 0; i < n; i++)
					m.Behind(far, m.Width * DarkMap.Tile / 2f + (i - (n - 1) / 2f) * Wide + at % 7 * 30f - 90f, bottom);
			return m;
		}

		/// <summary>A lamp's worth of light on the floor.</summary>
		private static void Pool(ChapterMap m, float x, float y, float wide, float high, float strong = 0.16f) => m.Pools.Add((px, py) =>
		{
			float dx = (px - x) / wide, dy = (py - y) / high, d = dx * dx + dy * dy;
			return d < 0.6f ? strong : d < 1f ? strong / 2f : 0f;
		});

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
			var m = new ChapterMap("corridor", hue.Room, Plan(28, 13, (2, 6, 25, 9, '.'), (0, 7, 27, 8, 'r'), (0, 7, 0, 8, '1'), (27, 7, 27, 8, '2'))) { Lively = true };
			m.Way('1', "foyer").Way('2', "verse1");
			Dice dice = r.Dice("choir/corridor");
			int gone = dice.Next(3) + 3, n = 0;
			// (Where the three stand there's only wall behind them)
			foreach (float x in new[] { 66f, 124f, 372f, 430f, 488f })
			{
				n++;
				m.Hang(hue.Big("Alcove" + (n == gone ? 1 : n % 2 == 0 ? 2 : 0)), x, 121f);
				if (n == gone)
					Look(m, x, "* (An empty niche. There's\na hat on the stool.)");
				else if (n == 1)
					Look(m, x, "* (Asleep. It's breathing in.\nIt's been breathing in a while.)");
			}
			m.Stand(hue.Big("Candles0", 18, 8), 176f, 131f, true, "* (Wax. It's stopped\nhalfway down.)", "");
			m.With(new QuietRow("threeskulls", Line(6, 11, 13, 15), Some(dice, 3, 1), hue)).With(new BoneGate("threegate", hue, Enumerable.Range(6, 4).Select(y => new Point(20, y)), "solved:threeskulls"));
			return m;
		}

		/// <summary>What the room maker leaves lying about, as things of theirs.</summary>
		private static void Dress(ChapterMap m, Hue hue, Dice dice)
		{
			// (One after the other, so that no two are the same)
			int n = dice.Next(6);
			foreach ((char c, string[] art, string[] texts) in new[]
			{
				('b', new[] { "Pages" }, new[] { "* (It's page one, and page one,\nand page one.)" }),
				('B', new[] { "Bench" }, new[] { "* (Next. Next. Next.)\n* (They've been next for two\nhundred years.)" }),
				('p', new[] { "Pipe0", "Pipe1", "Pipe2" }, new[] { "* (A spare organ pipe. Someone\nin there breathes in.)", "* (Dented. It only does the\none note, and not that one.)", "* (Somebody lives in it.)\n* (He'd like the lid back on.)" }),
				('o', new[] { "Lectern1" }, new[] { "* (Somebody wrote LOUDER in\nthe margin. In the same hand,\nunder it: NO.)" }),
			})
				foreach (Point p in m.All(c))
				{
					int i = n++ % art.Length;
					m.Stand(hue.Big(art[i], c == 'B' ? 64 : 17, 13), p.X * DarkMap.Tile + 10f + (c != 'B' ? 0f : p.X * 2 < m.Width ? 24f : -24f) + dice.Next(5) - 2, p.Y * DarkMap.Tile + 17f + dice.Next(3), true, texts[i], "");
				}
		}

		/// <summary>
		/// A practice room in one plain shape: a row with a corner to it, a bend, two rooms with a passage, or a ring round a pit.
		/// Which, how wide, the other way round or not, and where things stand is the recipe's. The second one's a path through the dark.
		/// </summary>
		private static string[] Rooms(DarkRecipe r, int i, char west, char east)
		{
			Dice dice = r.Dice("choir/rooms" + i);
			int w = 21 + dice.Next(4), half = w / 2 + dice.Next(3) - 1, x = 5 + dice.Next(w - 14), left = 7, right = 7;
			(int, int, int, int, char)[] floor;
			Point star = default, piano, chest;
			Point[] spots;
			switch (i == 1 ? 4 : i == 2 ? 3 : r.Dice("choir/shapes").Next(3))
			{
				case 0:
					floor = new[] { (2, 6, w - 3, 9, '.'), (x, 10, x + 4, 11, '.') };
					(piano, chest, spots) = (new(half, 7), new(x + 2, 11), new Point[] { new(3, 9), new(w - 4, 9), new(x + (x > half ? -3 : 7), 9), new(w - 4, 6) });
					break;
				case 1:
					floor = new[] { (2, 6, half + 2, 9, '.'), (half - 2, 10, half + 2, 14, '.'), (half - 2, 11, w - 3, 14, '.') };
					right = 12;
					(piano, chest, spots) = (new(half - 2, 7), new(3, 9), new Point[] { new(half + 2, 6), new(half - 2, 14), new(w - 4, 14), new(3, 6) });
					break;
				case 2:
					floor = new[] { (2, 6, 8, 10, '.'), (9, 6, w - 10, 8, '.'), (w - 9, 6, w - 3, 10, '.') };
					(piano, chest, spots) = (new(half, 7), new(w - 8, 10), new Point[] { new(3, 10), new(7, 10), new(w - 4, 10), new(3, 6) });
					break;
				case 3:
					floor = new[] { (2, 6, w - 3, 13, '.'), (8, 9, w - 9, 10, '#') };
					(piano, chest, spots) = (new(half, 7), new(half, 13), new Point[] { new(3, 13), new(w - 4, 13), new(6, 9), new(w - 4, 6) });
					break;
				default:
					floor = new[] { (1, 7, half, 8, '.'), (4, 6, 9, 9, '.'), (half - 1, 7, half, 11, '.'), (half - 1, 10, w - 2, 11, '.'), (w - 10, 9, w - 5, 12, '.') };
					right = 10;
					(piano, star, chest, spots) = (default, new(6, 6), new(w - 8, 12), new Point[] { new(4, 9), new(9, 9), new(w - 5, 12), new(w - 10, 12) });
					break;
			}
			char[][] rows = Plan(w, i == 1 ? 15 : 17, floor).Select(q => q.ToCharArray()).ToArray();
			// Each has its own thing and nobody else's: doors all along the wall, organ pipes out in the dark, page one in heaps
			foreach (Point p in dice.Shuffle(spots.ToList()).Take(i == 1 ? 3 : 2))
				rows[p.Y][p.X] = "opb"[i];
			// (Whoever's next)
			if (i == 0)
				rows[spots[0].Y][spots[0].X] = 'B';
			rows[chest.Y][chest.X] = 'c';
			if (i == 0)
				rows[piano.Y][piano.X] = 'U';
			if (i == 1)
				rows[star.Y][star.X] = 'S';
			for (int x0 = 0; x0 < 2; x0++)
				for (int y = 0; y < 2; y++)
					(rows[left + y][x0], rows[right + y][w - 1 - x0]) = (x0 == 0 ? west : '.', x0 == 0 ? east : '.');
			int last = Array.FindLastIndex(rows, q => q.Any(c => c != '#'));
			return rows.Take(last + 4).Select(q => new string(q)).ToArray();
		}

		/// <summary>The practice rooms: nobody drew the way through them. Behind every door on the wall somebody's rehearsing.</summary>
		private static ChapterMap Verse(DarkRecipe r, Hue hue, int i, string back, char west, string next, char east)
		{
			string name = $"verse{i + 1}";
			var m = new ChapterMap(name, i == 1 ? hue.Dark : hue.Room, Rooms(r, i, west, east)) { Lively = true };
			m.Way(west, back).Way(east, next);
			if (i == 1)
				m.Say('S', "* (They're still singing.)\n* (You notice that you know\nthe words.)");
			m.Chests("choir");
			Dice dice = r.Dice("choir/dress" + i);
			Dress(m, hue, dice);
			if (i == 0)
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
			if (i == 2)
			{
				// Along the longest bit of wall
				int top = Enumerable.Range(0, m.Width).Select(x => TheatreSkin.Foot(m, x)).Where(y => y > 0).Min(), from = Enumerable.Range(0, m.Width).First(x => TheatreSkin.Foot(m, x) == top), to = from;
				while (to + 1 < m.Width && TheatreSkin.Foot(m, to + 1) == top)
					to++;
				float middle = (from + to + 1) * DarkMap.Tile / 2f;
				m.Stand(hue.Big("PageHill", 88, 16), m.Width / 2 * DarkMap.Tile + 10f, 11f * DarkMap.Tile + 17f, true, "* (Page one. All of it.)\n* (There's a hand.\nIt's turning pages.)", "");
				m.Hang(hue.Big("Washing"), middle, top * DarkMap.Tile - 20f);
				Look(m, middle, "* (Page one, hung up to dry.)\n* (The ink never has.)", top * DarkMap.Tile);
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
			var m = new ChapterMap("gallery", hue.Room, Plan(28, 18, (2, 6, 25, 9, '.'), (0, 7, 27, 8, 'r'), (0, 7, 0, 8, west), (27, 7, 27, 8, '6'))) { Lively = true };
			m.Way(west, back).Way('6', "dressing");
			Dice dice = r.Dice("choir/gallery");
			// The same man, every time
			(string art, float x, float bottom)[] wall = { ("Portrait0", 74f, 88f), ("Portrait1", 128f, 78f), ("GreatPortrait", 236f, 92f), ("Portrait2", 340f, 84f), ("Portrait4", 412f, 80f), ("Portrait7", 480f, 88f) };
			foreach ((string art, float x, float bottom) in wall)
				m.Hang(hue.Big(art), x, bottom);
			Look(m, 74f, "* (THE FIRST CONDUCTOR.)");
			Look(m, 236f, "* (His eyes follow you.)\n* (So does the baton.)");
			Look(m, 128f, "* (THE SECOND CONDUCTOR.)\n* (Same wig.)");
			Look(m, 480f, "* (THE THIRD CONDUCTOR.)\n* (He wouldn't turn round\nfor it.)");
			Look(m, 340f, "* (Turned to the wall. On the\nback: \"MY GOOD SIDE.\")");
			for (int i = 0; i < 4; i++)
				m.Stand(hue.Big("Rail" + i, 118, 5), 100f + i * 120f, 203f, true, i == 2 ? "* (A long way down.)\n* (Someone's waving a stick at\nnobody.)" : "* (The rail. Knuckles, mostly.)", "");
			// What's down there: the stage, and him
			m.Hang(hue.Big("Podium"), 280f, 344f);
			m.Cast.Add(new DarkCast { Key = "MoriBelow", Kind = Mori, Loose = true, When = "!beat:Mori&!spared:Mori", Feet = new Vector2(280f, 332f) });
			m.With(new QuietRow("fiveskulls", Line(6, 8, 10, 12, 14, 20), Some(dice, 4, 2), hue)).With(new BoneGate("fivegate", hue, Enumerable.Range(6, 4).Select(y => new Point(17, y)), "solved:fiveskulls"));
			m.Foes.AddRange(RoomFoes.Pick(r, "gallery", 2, ObjectFamily.Door));
			return m;
		}

		private static ChapterMap Dressing(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("dressing", hue.Room, Plan(15, 13, (2, 6, 12, 9, '.'), (0, 7, 14, 8, 'r'), (0, 7, 0, 8, '6'), (14, 7, 14, 8, '7'), (8, 8, 8, 8, 'M'), (10, 10, 11, 12, '.'), (10, 12, 11, 12, '8')));
			m.Way('6', "gallery").Way('7', "organ").Way('8', "side");
			m.Stand(hue.Big("Vanity", 64, 10), 80f, 130f, true, "* (A note in the frame: SMILE.)\n* (Under it: WITH WHAT.)", "");
			m.Stand(hue.Big("Flowers0", 20, 8), 136f, 130f, true, "* (To Mezza, from an admirer.)\n* (All the i's are dotted with\nlittle skulls.)", "").Stand(hue.Big("Flowers2", 26, 8), 56f, 196f, true, "* (More flowers. The same pen.)", "");
			m.Stand(hue.Big("Screen", 62, 10), 216f, 131f, true, "* (A gown. No room in it for\nanybody, which is a mercy.)", "");
			m.Hang(hue.Big("Poster1"), 136f, 76f);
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
			var m = new ChapterMap("organ", hue.Room, Plan(21, 13, (2, 6, 18, 9, '.'), (0, 7, 18, 8, 'r'), (0, 7, 0, 8, '7'), (17, 4, 18, 4, '8'), (17, 5, 18, 5, 'r'), (17, 6, 18, 6, 'G')));
			m.Way('7', "dressing").Way('8', "library");
			m.Arrivals["8"] = new Vector2(360f, 158f);
			m.Gate("solved:organ", "* (There's no handle. Only a\nkeyhole in the shape of a tune.)");
			m.With(new StageDoor("organdoor", hue.Door("SideDoor", 42), new Vector2(360f, 122f), "solved:organ"));
			m.Stand(hue.Big("Organ", 146, 12), 118f, 131f, true, "* (Every pipe is a throat.)\n* (It'd rather not talk about it.)", "");
			Dice dice = r.Dice("choir/organ");
			List<int> standing = dice.Shuffle(new List<int> { 0, 1, 2 }), order = dice.Shuffle(new List<int> { 0, 1, 2 });
			// The board, over them
			m.Hang(hue.Big("Sign"), 270f, 74f);
			var small = new Strip($"BoneChoir/{hue.Name}/MiniPipes", 3);
			var big = Enumerable.Range(0, 3).Select(n => new Strip($"BoneChoir/{hue.Name}/BigPipe{n}", 2)).ToArray();
			m.With(new OrganPuzzle("organ", Line(6, 11, 13, 15), order.Select(o => standing.IndexOf(o)), order.ToArray(), small, new Vector2(270f, 69f))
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
			var m = new ChapterMap("library", hue.Room, Plan(17, 13, (2, 6, 14, 10, '.'), (3, 7, 13, 8, 'r'), (3, 7, 4, 12, 'r'), (12, 7, 13, 12, 'r'), (3, 12, 4, 12, '8'), (12, 12, 13, 12, '9'), (10, 8, 10, 8, 'C')));
			m.Way('8', "organ").Way('9', "bar");
			int books = r.Count(ObjectFamily.Book);
			string all = books > 0 ? "* (One of them is yours.)\n* (It's been taken out 112 times.)" : "* (All of them are about somebody\nwho gets to the end.)";
			m.Stand(hue.Big("Shelves0", 67, 10), 76f, 130f, true, all, "").Stand(hue.Big("Shelves1", 67, 10), 146f, 131f, true, "* (\"The Organ For Beginners\".)\n* (Every page is torn out but\nthe photo.)", "").Stand(hue.Big("Shelves0", 67, 10), 262f, 130f, true, "* (\"Rests And How To Avoid Them\",\nby M. Mori.)", "");
			m.Stand(hue.Big("Ladder", 22, 8), 206f, 134f, true, "* (There's a rung missing.)\n* (It's in use as a bookmark.)", "");
			m.Stand(hue.Big("Desk", 66, 12), 164f, 192f, true, "* (A stamp on a chain: SHHH.)", "");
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
			var m = new ChapterMap("bar", hue.Room, Plan(15, 13, (2, 6, 12, 10, '.'), (3, 8, 14, 9, 'r'), (14, 8, 14, 9, '9'), (3, 5, 4, 8, 'r'), (3, 4, 4, 4, '7')));
			m.Way('9', "library").Way('7', "foyer");
			m.Arrivals["7"] = new Vector2(80f, 158f);
			m.With(new StageDoor("bardoor", hue.Door("SideDoor", 42), new Vector2(80f, 122f), null));
			m.Hang(hue.Big("BarBack"), 186f, 98f);
			var who = new DarkCast { Key = "Barman", Kind = Barman, Feet = new Vector2(186f, 131f) };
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
			m.Stand(hue.Big("Bar", 104, 22), 186f, 146f, true, "* (A glass, polished to a point.)", "");
			// (Z over the counter is Z at him)
			m.Things.RemoveAt(m.Things.Count - 1);
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(140f, 124f, 92f, 27f)) { Scenes = who.Scenes, Who = who });
			m.Stand(hue.Big("Stool0", 18, 8), 150f, 162f, true, "* (Dust, in the shape of nobody.)", "").Stand(hue.Big("Stool1", 18, 8), 222f, 164f, true, "* (RESERVED.)", "");
			m.Stand(hue.Big("Table", 40, 8), 78f, 212f, true, "* (For the interval.)", "");
			return m;
		}

		private const string Hushed = "solved:frontrow&hushed|solved:frontrow&beat:Tibias";

		/// <summary>The whole front row. One of them won't be quiet, whatever's done to the others: he isn't one of them.</summary>
		private static ChapterMap Stalls(DarkRecipe r, Hue hue)
		{
			Dice dice = r.Dice("choir/stalls");
			int seat = new[] { 0, 3, 6 }[dice.Next(3)];
			var places = Enumerable.Range(0, 7).Select(i => 4 + i * 2).ToList();
			var m = new ChapterMap("stalls", hue.Room, Plan(23, 17, (2, 6, 20, 13, '.'), (2, 7, 20, 8, 'r'), (10, 7, 11, 16, 'r'), (10, 16, 11, 16, '8'),
				(19, 4, 20, 4, '9'), (19, 5, 20, 5, 'r'), (19, 6, 20, 6, 'G'), (places[seat], 7, places[seat], 7, 'T'), (16, 9, 16, 9, 'Q')));
			m.Way('8', "foyer").Way('9', "wings");
			m.Arrivals["9"] = new Vector2(400f, 158f);
			m.Gate(Hushed, "* (TO THE WINGS. QUIET PLEASE.)");
			m.With(new StageDoor("wingsdoor", hue.Door("SideDoor", 42), new Vector2(400f, 122f), Hushed));
			// The stage, with the curtain in the way
			// (Two of them hold the roof up. One's stopped)
			m.Hang(hue.Big("Column0"), 62f, 123f).Hang(hue.Big("Column1"), 352f, 123f);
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
			for (int row = 0; row < 2; row++)
				foreach ((float x, int i) in new[] { (82f, 0), (166f, 1), (284f, 2), (370f, 3) })
				{
					if (row == 0 && i == 2)
						continue;
					// (Every row another one)
					int n = row * 4 + i - (row == 0 && i == 3 ? 1 : row);
					m.Stand(hue.Big("Row" + n, n is 2 or 7 ? 50 : 78, 11), x + (row * 2 + i) % 3 - 1f, 224f + row * 48f + i % 2 * 2f, true, n switch
					{
						0 => "* (The middle one's folded up.\nIt bites.)", 1 => "* (Somebody left a coat.)\n* (Somebody left a somebody\nin the coat.)", 2 => "* (Zzz.)\n* (He's paid until the end.)",
						3 => "* (One got up and left. It's the\nonly one who ever has.)", 4 => "* (A programme. The last page is\nblank. It says so.)", 5 => "* (Row F. All of them are row F.)", _ => "* (They've all turned round to\nsee who came in.)",
					}, "");
				}
			m.Put('Q', r.First(ObjectFamily.Seat), new DarkScene("* (Your own seat, on the aisle.)\n* (It's warm.)"));
			return m;
		}

		/// <summary>Behind it all: ropes, sandbags, the moon. A place to breathe in.</summary>
		private static ChapterMap Wings(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("wings", hue.Dark, Plan(16, 13, (3, 5, 12, 9, '.'), (7, 10, 8, 12, '.'), (7, 12, 8, 12, '9'), (12, 7, 15, 8, '.'), (15, 7, 15, 8, '1'), (9, 7, 9, 7, 'S'), (5, 7, 5, 7, 'V')));
			m.Way('9', "stalls").Way('1', "stage");
			m.Hang(hue.Big("Sandbag"), 72f, 70f).Hang(hue.Big("Sandbag"), 146f, 88f).Hang(hue.Big("Sandbag"), 200f, 52f).Hang(hue.Big("Ropes"), 252f, 84f);
			m.Say('S', "* (Behind the curtain, someone\ncounts to four.)\n* (They never say five.)");
			m.Stand(hue.Big("Crate", 32, 10), 84f, 114f, true, "* (Props. A crown, a pistol, a\nthunderstorm.)", "").Stand(hue.Big("Lectern2", 28, 8), 206f, 113f, true, "* (The running order.)\n* (1. The Anthem.)\n* (2. See 1.)", "");
			m.Put('V', new DarkCast
			{
				Key = "MezzaWings", Kind = Mezza, When = "spared:Mezza", Facing = 1, Scenes = new[] { new DarkScene("* MEZZA MORTA: He's shaking. I\nhave never seen him shake.", "* MEZZA MORTA: I didn't think\nthere was enough of him.") },
			});
			return m;
		}

		private static ChapterMap Stage(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("stage", hue.Room, Plan(20, 14, (2, 6, 17, 10, '.'), (0, 8, 2, 9, '.'), (0, 8, 0, 9, '1'), (15, 4, 16, 4, '2'), (15, 5, 16, 5, '.'), (15, 6, 16, 6, 'G'), (10, 8, 10, 8, 'A'), (4, 7, 4, 7, 'H'), (14, 9, 14, 9, 'J')));
			m.Way('1', "wings").Way('2', "lastdoor");
			m.Arrivals["2"] = new Vector2(320f, 158f);
			m.Gate(MoriDone, "* (The way out.)\n* (A baton taps behind you.)");
			m.With(new StageDoor("lastway", hue.Door("SideDoor", 42), new Vector2(320f, 122f), MoriDone));
			m.Hang(hue.Big("DrapeLeft"), 64f, 122f).Hang(hue.Big("DrapeRight"), 272f, 122f).Hang(hue.Adrift("Moon"), 168f, 70f);
			m.Hang(hue.Big("Footlights"), 100f, 219f).Hang(hue.Big("Footlights"), 200f, 219f).Hang(hue.Big("Footlights"), 300f, 219f);
			Pool(m, 210f, 176f, 74f, 24f);
			m.Stand(hue.Big("Lectern0", 22, 8), 150f, 184f, true, "* (Page one. The corner is worn\nround.)", "");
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
		private static ChapterMap LastDoor(DarkRecipe r, Hue hue, string back)
		{
			var m = new ChapterMap("lastdoor", hue.Dark, Plan(22, 16, (7, 7, 14, 12, 'r'), (10, 13, 11, 15, 'r'), (10, 15, 11, 15, '2'), (10, 5, 11, 5, '3'), (10, 6, 11, 6, 'r'), (10, 7, 11, 7, 'G')));
			m.Way('2', back).Way('3', "fountain");
			m.Arrivals["3"] = new Vector2(220f, 178f);
			m.Gate("solved:lastdoor", "* (It's asleep. It would like\nto stay that way.)");
			m.With(new StageDoor("lastleaf", hue.Door("LastDoor", 88), new Vector2(220f, 160f), "solved:lastdoor"));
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
			var m = new ChapterMap("fountain", hue.Dark, Plan(18, 14, (4, 3, 13, 4, '.'), (2, 5, 15, 9, '.'), (8, 10, 9, 13, '.'), (8, 13, 9, 13, '3'),
				(6, 4, 7, 4, 'f'), (8, 4, 9, 4, 'F'), (10, 4, 11, 4, 'f'), (4, 7, 4, 7, 'A'), (13, 6, 13, 6, 'D'), (6, 9, 6, 9, 'E'), (12, 9, 12, 9, 'H')));
			m.Way('3', "lastdoor");
			m.Hang(hue.Big("RibArch0"), 104f, 122f).Hang(hue.Big("RibArch1"), 256f, 122f).Hang(hue.Big("Basin"), 180f, 129f);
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
		public static readonly FoeKind Presto = new() { Key = "Presto", Name = "PRESTO", Tough = 3.2f, Strong = 1.1f, Boss = true, Sprite = Art + "Presto", Fight = () => new PrestoEnemy() };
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
	/// A theatre by its colours: one pale floor with a weave you only see when you look for it, and behind it a papered wall
	/// with panels and a rail, darker, in the same colour. The Dungeon says which. The corners are round, and there's nothing
	/// where there's no room, so what's behind it shows. All of it in the player's own pixels.
	/// (tools/art/bone_choir_look.py draws the same, to look at rooms without the game.)
	/// </summary>
	public sealed class TheatreSkin : TileSkin
	{
		private const int T = DarkMap.Tile;
		/// <summary>A pixel of the player's, in map pixels.</summary>
		public const float Grain = 1.5f;
		/// <summary>From the floor up to where the wall ends, in the player's pixels.</summary>
		private const int WallTall = 50;
		private static readonly Color warm = new(255, 244, 226);
		private static readonly string[] crown = { ".#.#.", "#####", ".###." };
		/// <summary>How much of a round corner is missing, row by row.</summary>
		private static readonly int[] corner = { 4, 2, 1, 1 };

		private readonly Color[] own;
		private Color paper, print, rail, railDark, panel, groove, skirt, floor, weave;
		private readonly bool bare;
		private readonly RoomPiece cases;
		private Texture2D drawn;
		private ChapterMap of;
		private int version;

		/// <param name="wall">Paper, its print, rail, dark rail, panel, groove, skirting, the floor, the weave in it.</param>
		/// <param name="bare">Without a wall behind it: a way through the dark.</param>
		public TheatreSkin(string hue, uint[] wall, bool bare = false) : base("MercyMode/DarkWorld/Tiles/BoneChoir")
		{
			cases = new($"BoneChoir/{hue}/Case", 1, 1);
			Color Of(int i) => new((int)(wall[i] >> 16 & 255), (int)(wall[i] >> 8 & 255), (int)(wall[i] & 255));
			own = Enumerable.Range(0, 9).Select(Of).ToArray();
			this.bare = bare;
		}

		public override void Draw(ChapterMap m, Vector2 cam, Vector2 view, int age)
		{
			if (DrDraw.Traced != null)
			{
				Color[] all = Paint(m, out int wide, out int tall);
				DrDraw.Trace("floor", Grain, wide, tall, Convert.ToBase64String(all.SelectMany(c => new[] { c.R, c.G, c.B, c.A }).ToArray()));
			}
			else if (drawn == null || of != m || version != m.Version || drawn.IsDisposed)
			{
				drawn?.Dispose();
				Color[] px = Paint(m, out int w, out int h);
				drawn = new Texture2D(Main.graphics.GraphicsDevice, w, h);
				drawn.SetData(px);
				(of, version) = (m, m.Version);
			}
			if (DrDraw.Traced == null)
				DrDraw.Sb.Draw(drawn, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, Grain, SpriteEffects.None, 0f);
			// (What's worth keeping down here is in a violin case)
			foreach (Point p in m.All('c'))
				cases.Draw(new Vector2(p.X * T + T / 2f, p.Y * T + T - 6f), m.Things.Any(t => t.Kind == ThingKind.Chest && t.Box.Touches(new RectangleF(p.X * T + 4f, p.Y * T + 4f, 12f, 12f)) && DarkTalk.IsOpen(t.Text)));
		}

		public override void DrawOver(ChapterMap m, Vector2 player) { }

		private static char At(ChapterMap m, int x, int y) => m.At(Math.Clamp(x, 0, m.Width - 1), Math.Clamp(y, 0, m.Height - 1));
		private static bool Floor(ChapterMap m, int x, int y) => At(m, x, y) != '#';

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

		private enum Ground { Weave, Boards, Tiles, Carpet }

		/// <summary>The parts of the house: how far round the colours go from the Dungeon's own, and what the floor's made of.</summary>
		private static (float turn, Ground ground) Part(string room) => room switch
		{
			// Where the public goes, in the Dungeon's own colour
			"foyer" or "bar" or "stalls" or "corridor" or "gallery" or "library" => (0f, Ground.Carpet),
			// Behind the curtain: boards, and plum
			"verse1" or "verse2" or "verse3" or "wings" or "stage" or "curtain" or "backstage" or "cupboard" or "workshop" or "tuning" or "dressing" or "side" or "flowers" => (72f, Ground.Boards),
			// Under it all, cold
			"organ" or "chapel" or "hall1" or "hall2" or "vigil" or "gathering" or "crypt" => (-58f, Ground.Tiles),
			_ => (0f, Ground.Weave),
		};

		private static Color Turned(Color c, float by, float strong)
		{
			Vector3 hsl = Main.rgbToHsl(c);
			// (As bright as it was: violet is darker than blue at the same lightness)
			Color to = Main.hslToRgb((hsl.X + by / 360f + 1f) % 1f, hsl.Y * strong, hsl.Z);
			static float Bright(Color c) => 0.3f * c.R + 0.59f * c.G + 0.11f * c.B;
			float k = Bright(c) / Math.Max(1f, Bright(to)), up = Math.Max(0f, k - 1f);
			return k < 1f ? new Color((int)(to.R * k), (int)(to.G * k), (int)(to.B * k)) : new Color((int)(to.R + (255 - to.R) * up * 0.8f), (int)(to.G + (255 - to.G) * up * 0.8f), (int)(to.B + (255 - to.B) * up * 0.8f));
		}

		private Color[] Paint(ChapterMap m, out int w, out int h)
		{
			(float turn, Ground ground) = Part(m.Name);
			Color[] now = own.Select(c => turn == 0f ? c : Turned(c, turn, turn > 0f ? 0.5f : turn < 0f ? 0.5f : 1f)).ToArray();
			(paper, print, rail, railDark, panel, groove, skirt, floor, weave) = (now[0], now[1], now[2], now[3], now[4], now[5], now[6], now[7], now[8]);
			var seam = ground == Ground.Weave ? weave : new Color((int)(floor.R * 0.9f), (int)(floor.G * 0.9f), (int)(floor.B * 0.92f));
			(w, h) = ((int)Math.Ceiling(m.Width * T / Grain), (int)Math.Ceiling(m.Height * T / Grain));
			var paint = new Color[w * h];
			static int Tile(int v) => (int)((v + 0.5f) * Grain) / T;
			int[] foot = Foots(m);
			for (int x = 0; x < w && !bare; x++)
			{
				int c = Math.Min(m.Width - 1, Tile(x)), a = c, b = c;
				if (foot[c] < 0)
					continue;
				while (a > 0 && foot[a - 1] == foot[c])
					a--;
				while (b < m.Width - 1 && foot[b + 1] == foot[c])
					b++;
				// (A way out at the side has no wall over it)
				if (b - a < 3 && (a == 0 || b == m.Width - 1))
					continue;
				int left = (int)(a * T / Grain), right = (int)((b + 1) * T / Grain), f = (int)(foot[c] * T / Grain + 0.5f), tall = Tall(x, left, right);
				for (int y = Math.Max(0, f - tall); y < f; y++)
					paint[y * w + x] = Wall(ground, x, x - left, f - 1 - y);
			}
			// (A corner's round where there's nothing on either side of it, and no wall over it)
			bool Out(int a, int b) => !Floor(m, a, b) && !(!bare && b < m.Height - 1 && foot[Math.Clamp(a, 0, m.Width - 1)] == b + 1);
			bool Cut(int x, int y)
			{
				int a = Tile(x), b = Tile(y);
				static int From(int tile) => (int)(tile * T / Grain + 0.5f);
				(int left, int right, int up, int down) = (x - From(a), From(a + 1) - 1 - x, y - From(b), From(b + 1) - 1 - y);
				foreach ((int i, int across) in new[] { (-1, left), (1, right) })
					foreach ((int j, int along) in new[] { (-1, up), (1, down) })
						if (along >= 0 && along < corner.Length && across < corner[along] && Out(a + i, b) && Out(a, b + j))
							return true;
				return false;
			}
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
				{
					if (!Floor(m, Tile(x), Tile(y)) || Cut(x, y))
						continue;
					Color at = ground switch
					{
						Ground.Boards => y % 9 == 0 || (x + y / 9 * 23) % 52 == 0 ? seam : floor,
						Ground.Tiles => (x / 20 + y / 12) % 2 == 0 ? weave : floor,
						// Little diamonds, every other one shifted
						Ground.Carpet => Math.Abs((x + (y / 9 % 2) * 9) % 18 - 9) + Math.Abs(y % 9 - 4) < 3 ? seam : floor,
						_ => (x + y) % 18 < 2 || (x - y + 18 * h) % 18 < 2 ? weave : floor,
					};
					// A lamp's light, or where something would stand
					foreach (Func<int, int, float> pool in m.Pools)
						if (pool((int)((x + 0.5f) * Grain), (int)((y + 0.5f) * Grain)) is var s && s != 0f)
							at = s > 0f ? Color.Lerp(at, warm, s) : new Color((int)(at.R * (1f + s)), (int)(at.G * (1f + s)), (int)(at.B * (1f + s)));
					paint[y * w + x] = at;
				}
			// (From below, so that a rim never grows a rim)
			for (int x = 0; x < w; x++)
				for (int y = h - 2; y >= 0; y--)
					if (Floor(m, Tile(x), Tile(y)) && !Cut(x, y) && (!Floor(m, Tile(x), Tile(y + 1)) || Cut(x, y + 1)) && paint[(y + 1) * w + x].A == 0)
						for (int down = 0; down < 4 && y + 1 + down < h; down++)
							if (Rim(ground, x, down) is { } c && paint[(y + 1 + down) * w + x].A == 0)
								paint[(y + 1 + down) * w + x] = c;
			return paint;
		}

		/// <summary>How far up the wall goes there: its corners are round.</summary>
		private static int Tall(int x, int left, int right)
		{
			int round = Math.Max(0, Math.Min(x - left, right - 1 - x));
			return WallTall - (round < corner.Length ? corner[round] : 0);
		}

		/// <summary>The public's side is papered, behind the curtain it's planks somebody meant to paint, and below it's stone.</summary>
		private Color Wall(Ground ground, int x, int along, int up)
		{
			if (up < 2)
				return skirt;
			if (ground == Ground.Boards)
			{
				// Planks, each with its own end, and a batten across
				int plank = along / 11, end = 40 + plank * 7 % 9;
				if (up is >= 24 and < 28)
					return up == 27 ? rail : up == 24 ? groove : railDark;
				if (along % 11 == 0)
					return groove;
				if (up is 22 or 30 && along % 11 is 3 or 8)
					return groove;
				return up > end || plank % 5 == 3 ? print : paper;
			}
			if (ground == Ground.Tiles)
			{
				// Big stones, a lit edge on top, and a band of bones
				if (up is >= 28 and < 33)
					return up is 28 or 32 ? groove : along % 12 is < 3 or > 8 ? rail : railDark;
				int course = up < 28 ? (up - 2) / 13 : 2, base_ = up < 28 ? 2 + course * 13 : 33, at = (along + course % 2 * 17) % 34;
				return up == base_ || at == 0 ? groove : up == base_ + 12 && at > 2 || at == 1 ? print : paper;
			}
			int q = along % 28;
			if (up < 16)
				return q == 0 || q is 4 or 24 && up is >= 5 and <= 13 || up is 5 or 13 && q is >= 4 and <= 24 ? groove : panel;
			if (up < 20)
				return up == 18 ? rail : railDark;
			int row = (up - 20) / 13, gx = (x + (row % 2 != 0 ? 9 : 0)) % 18, gy = (up - 20) % 13 - 5;
			return gy is >= 0 and < 3 && gx < 5 && crown[2 - gy][gx] == '#' ? print : paper;
		}

		/// <summary>The floor's front edge, where it's a step up from the dark: a cloth with a fringe, a board's end, or bone.</summary>
		private Color? Rim(Ground ground, int x, int down) => ground switch
		{
			Ground.Boards => down == 3 ? skirt : x % 52 == 7 ? groove : down == 0 ? rail : railDark,
			Ground.Tiles => down == 3 ? new Color(94, 88, 96) : x % 13 == 0 ? new Color(94, 88, 96) : down == 0 ? new Color(232, 222, 204) : new Color(178, 166, 156),
			Ground.Carpet => down == 0 ? new Color(196, 58, 88) : down < 3 ? new Color(142, 40, 74) : x % 3 == 0 ? new Color(226, 178, 92) : null,
			_ => down == 3 ? skirt : down == 0 ? rail : panel,
		};
	}
}
