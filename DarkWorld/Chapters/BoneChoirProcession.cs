using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// The Long Procession: every night the choir buries the Anthem, and every morning it digs it up. One way, down, behind
	/// Paige, who walks last because she's got the page. What's in the coffin is still going.
	/// </summary>
	public sealed partial class BoneChoir
	{
		private static List<DarkMap> Procession(DarkRecipe r, Hue hue) => new()
		{
			Gathering(r, hue), LongHall(r, hue, 0), Chapel(r, hue), Side(r, hue, "chapel", "lost", "props"), Threes(r, hue), LongHall(r, hue, 1), CryptStairs(r, hue), Crypt(r, hue), LastDoor(r, hue, "crypt"), Fountain(hue),
		};

		private static ChapterMap Gathering(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("gathering", hue.Room, Plan(24, 14, (2, 6, 21, 10, '.'), (4, 8, 23, 9, 'r'), (23, 8, 23, 9, '1'), (5, 9, 5, 9, 'P'), (11, 7, 11, 7, 'T'), (15, 7, 15, 7, 'U')));
			m.Way('1', "hall1");
			m.Hang(hue.Big("Alcove0"), 70f, 121f).Hang(hue.Big("Alcove2"), 150f, 121f).Hang(hue.Big("Alcove1"), 400f, 121f);
			Look(m, 400f, "* (Empty. This one's gone to the funeral.)");
			m.Stand(hue.Big("Flowers", 20, 10), 352f, 134f, true, "* (A wreath. LOUD IN LIFE.)", "").Stand(hue.Big("Candles", 14, 8), 110f, 134f, true, "* (Somebody's crying. It's the wax.)", "");
			m.Put('T', new DarkCast
			{
				Key = "Tibias", Kind = Tibias, Facing = 1, When = "!beat:Tibias",
				Scenes = new[]
				{
					new DarkScene("* TIBIAS: Lift on THREE! One, two,", "* UPRIGHT: He'll go on two. He always goes on two.") { When = "spared:Tibias" },
					new DarkScene("* TIBIAS: MAKE WAY! MOURNERS COMING THROUGH! We're VERY SAD!", "* UPRIGHT: You're marching.", "* TIBIAS: I'm GRIEVING! At a good PACE!")
					{
						Ask = "* TIBIAS: And YOU! How sad are YOU?", Yes = "Very", No = "Who died?",
						IfYes = new DarkScene("* TIBIAS: That's the SPIRIT! Go in after Paige! She walks last! She LIKES it!") { Sets = "spared:Tibias" },
						IfNo = new DarkScene("* TIBIAS: WHO DIED? The ANTHEM! We bury it every NIGHT!", "* TIBIAS: You're not a mourner! You're a HECKLER!") { Fights = true },
					},
				},
			});
			m.Put('U', new DarkCast
			{
				Key = "UprightBearer", Kind = Upright, Scenes = new[]
				{
					new DarkScene("* UPRIGHT: I'm carrying the back end. I'm always carrying the back end.") { When = "seenupright" },
					new DarkScene("* UPRIGHT: We bury it at night and dig it up for breakfast.", "* UPRIGHT: The man at the front says that's what tradition is.") { Sets = "seenupright" },
				},
			});
			return m;
		}

		/// <summary>In her light, from one end to the other. The second time there's traffic.</summary>
		private static ChapterMap LongHall(DarkRecipe r, Hue hue, int i)
		{
			const int Wide = 40;
			Dice dice = r.Dice("choir/hall" + i);
			var m = new ChapterMap("hall" + (i + 1), hue.Room, Plan(Wide, 13, (2, 6, Wide - 3, 10, 'r'), (0, 8, 2, 9, 'r'), (Wide - 3, 8, Wide - 1, 9, 'r'), (2, 8, 2, 9, 'Q'), (0, 8, 0, 9, i == 0 ? '1' : '4'), (Wide - 1, 8, Wide - 1, 9, i == 0 ? '2' : '5')));
			m.Way(i == 0 ? '1' : '4', i == 0 ? "gathering" : "threes").Way(i == 0 ? '2' : '5', i == 0 ? "chapel" : "steps");
			int gone = dice.Next(4);
			for (int k = 0; k < 9; k++)
				m.Hang(hue.Big(i == 0 ? "Alcove" + (k % 4 == gone ? 1 : 2) : "Portrait" + (k + gone) % 3), 80f + k * 80f, i == 0 ? 121f : 72f + k * 5 % 9);
			// Her way: over to another row now and then
			int row = dice.Next(2) == 0 ? 7 : 9;
			var corners = new List<Point> { new(5, row) };
			var bearers = new List<(float, Vector2)>();
			float so = 0f;
			for (int x = 5; x < Wide - 5;)
			{
				int to = Math.Min(Wide - 4, x + dice.Between(7, 10));
				so += (to - x) * DarkMap.Tile;
				corners.Add(new Point(to, row));
				// They come down the row she's leaving
				if (i == 1 && to < Wide - 8)
					bearers.Add((so - 60f, TileGadget.Middle(new Point(to, row)) + new Vector2(150f, 0f)));
				x = to;
				if (x >= Wide - 5)
					break;
				int over = row == 7 ? 9 : 7;
				so += Math.Abs(over - row) * DarkMap.Tile;
				corners.Add(new Point(to, row = over));
			}
			m.With(new LanternWalk(i == 0 ? "withpaige" : "traffic", new Point(3, 8), corners, Paige, hue.Big("Crate", 34, 10), bearers.ToArray())
			{
				Done = i == 0 ? new DarkScene("* PAIGE: You're good at this. Most people run.", "* PAIGE: I've got something under my covers. If I stop, he'll ask. So I don't.")
					: new DarkScene("* PAIGE: They never look where they're going. It's a very heavy box, for a song.", "* PAIGE: It ticks. Did you hear it tick?"),
				Wrong = i == 0 ? new[]
				{
					new DarkScene("* PAIGE: Stay in the light. That's all. I'm not fast.") { When = "missed:withpaige>=3" },
					new DarkScene("* MAESTRO MORI: (from the front) Miss Paige? What have you got there?", "* PAIGE: A stitch!"),
				} : new[] { new DarkScene("* BEARER: Mind your backs!\n* BEARER: And your fronts!") },
			});
			m.Step('Q', null, i == 0
				? new DarkScene("* PAIGE: You can walk with me. I'm going as slowly as I can without stopping.") { When = "!metpaige", Sets = "metpaige" }
				: new DarkScene("* PAIGE: Same again. Only this time they're coming back for the other half.") { When = "!metagain", Sets = "metagain" });
			return m;
		}

		/// <summary>Nobody asks anything of anybody in here, but her.</summary>
		private static ChapterMap Chapel(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("chapel", hue.Room, Plan(22, 15, (2, 6, 19, 12, '.'), (0, 8, 21, 9, 'r'), (0, 8, 0, 9, '2'), (21, 8, 21, 9, '3'), (13, 7, 13, 7, 'M'), (4, 7, 4, 7, 'S'), (17, 13, 18, 14, '.'), (17, 14, 18, 14, '8')));
			m.Way('2', "hall1").Way('3', "threes").Way('8', "side");
			m.Say('S', "* (A candle for everyone who left before the end.)\n* (It's very bright in here.)");
			m.Stand(hue.Big("Organ", 206, 16), 190f, 134f, true, "* (Somebody's put a black cloth on it. It's humming under the cloth.)", "");
			foreach ((float x, float y) in new[] { (100f, 226f), (190f, 229f), (300f, 225f) })
				m.Stand(hue.Big("Seats3", 74, 12), x, y, true, "* (A row of hymn books, all open at the same page.)", "");
			m.Put('M', new DarkCast
			{
				Key = "Mezza", Kind = Mezza, When = "!beat:Mezza",
				Scenes = new[]
				{
					new DarkScene("* MEZZA MORTA: Go on ahead, darling. I'm being comforted.") { When = "spared:Mezza" },
					new DarkScene("* MEZZA MORTA: I'm the widow. Nobody asked me to be. The hat was free.")
					{
						Ask = "* MEZZA MORTA: Well? Say something.", Yes = "I'm sorry", No = "What hat?",
						IfYes = new DarkScene("* MEZZA MORTA: So am I. I had a solo in it.", "* MEZZA MORTA: Eleven bars. I was going to breathe in the middle.") { Sets = "spared:Mezza" },
						IfNo = new DarkScene("* MEZZA MORTA: The hat they buried it in, OBVIOUSLY.", "* MEZZA MORTA: I shall now have hysterics. Stand back. No. Closer.") { Fights = true },
					},
				},
			});
			return m;
		}

		/// <summary>One, two, three, and nobody ever steps on four.</summary>
		private static ChapterMap Threes(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("threes", hue.Dark, Plan(26, 11, (0, 5, 4, 6, 'r'), (0, 5, 0, 6, '3'), (5, 4, 18, 7, '.'), (19, 4, 25, 7, 'r'), (25, 5, 25, 6, '4'), (21, 4, 21, 4, 'U')));
			m.Way('3', "chapel").Way('4', "hall2");
			m.Hang(hue.Big("Staves0"), 160f, 60f).Hang(hue.Big("Staves2"), 420f, 66f);
			int from = r.Dice("choir/threes").Next(4);
			var beat = new Dictionary<Point, int>();
			for (int x = 5; x <= 18; x++)
				for (int y = 4; y <= 7; y++)
				{
					int b = (x + from + y % 2 * 2) % 4;
					beat[new Point(x, y)] = b == 3 ? -1 : b;
				}
			m.With(new LightPath("threes", beat, new Point(3, 5), new Point(19, 5))
			{
				Ticks = 30, Stays = 3,
				DrawTile = (p, lit, at) =>
				{
					if (!lit)
						return;
					// Two feet, left and right by turns
					float x = p.X * DarkMap.Tile, y = p.Y * DarkMap.Tile;
					DrDraw.Rect(x + 1f, y + 1f, 18f, 18f, hue.Light * 0.16f);
					foreach ((float fx, float fy) in new[] { (5f, 5f), (10f, 11f) })
					{
						DrDraw.Rect(x + fx, y + fy, 5f, 3f, hue.Light * 0.8f);
						DrDraw.Rect(x + fx - 2f, y + fy + 1f, 1f, 1f, hue.Light * 0.8f);
					}
				},
				Done = new DarkScene("* TIBIAS: (from the next room) THREE!"),
				Wrong = new[]
				{
					new DarkScene("* UPRIGHT: You stepped on four. There's nothing on four. That's the point of it.") { When = "missed:threes>=2" },
					new DarkScene("* (There's nobody there on that beat.)"),
				},
			});
			m.Put('U', new DarkCast
			{
				Key = "Upright", Kind = Upright, When = "!beat:Upright",
				Scenes = new[]
				{
					new DarkScene("* UPRIGHT: One, two, three. And then he looks round to see if we're still here.") { When = "spared:Upright" },
					new DarkScene("* TIBIAS: (from the next room) Lift on THREE! One, two,", "* UPRIGHT: He's gone.", "* TIBIAS: (from further off) THREE!")
					{
						Ask = "* UPRIGHT: I've got my end. Take his?", Yes = "Take it", No = "Too heavy",
						IfYes = new DarkScene("* UPRIGHT: ...It isn't that heavy, is it. I'd wondered.", "* UPRIGHT: It's still going in there. Don't tell the others.") { Sets = "spared:Upright" },
						IfNo = new DarkScene("* UPRIGHT: I weigh four hundred pounds and I'm carrying a SONG.", "* UPRIGHT: You can carry ME.") { Fights = true },
					},
				},
			});
			return m;
		}

		/// <summary>She can't. So somebody has to sound like her.</summary>
		private static ChapterMap CryptStairs(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("steps", hue.Dark, Plan(20, 30, (0, 5, 4, 6, 'r'), (0, 5, 0, 6, '5'), (4, 4, 12, 8, '.'), (7, 5, 9, 8, 'r'), (7, 9, 9, 24, 'r'), (6, 25, 10, 28, '.'), (7, 25, 9, 29, 'r'), (7, 29, 9, 29, '6'), (6, 26, 6, 26, 'S'), (11, 6, 11, 6, 'C')));
			m.Way('5', "hall2").Way('6', "crypt");
			m.Hang(hue.Big("Staves1"), 300f, 260f).Hang(hue.Big("Staves2"), 60f, 380f);
			m.Say('S', "* (Tick.)\n* (Tick.)");
			m.With(new HerFootsteps("likepaige", new Point(8, 7), 10, 23)
			{
				Done = new DarkScene("* MAESTRO MORI: (from below) There you are, Miss Paige. Mind the last step.") { Sets = "spared:Paige" },
				Wrong = new[]
				{
					new DarkScene("* PAIGE: Don't run, and don't stop. That's all I do. It's all I've ever done.") { When = "missed:likepaige>=2" },
					new DarkScene("* MAESTRO MORI: (from below) That isn't Miss Paige. Miss Paige doesn't walk like that."),
				},
			});
			m.Put('C', new DarkCast
			{
				Key = "PaigeStairs", Kind = Paige,
				Scenes = new[]
				{
					new DarkScene("* PAIGE: You did it better than me. I'll be right behind you.") { When = "solved:likepaige" },
					new DarkScene("* PAIGE: I can't. He'll hear that it's me, and he'll ask.", "* PAIGE: You go. Walk like me.", "* PAIGE: I don't walk like that. Do I walk like that?"),
				},
			});
			return m;
		}

		private static ChapterMap Crypt(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("crypt", hue.Room, Plan(24, 16, (2, 6, 21, 12, '.'), (7, 8, 14, 12, 'r'), (10, 13, 12, 15, 'r'), (10, 15, 12, 15, '6'), (18, 4, 19, 4, '2'), (18, 5, 19, 5, '.'), (18, 6, 19, 6, 'G'), (13, 8, 13, 8, 'A'), (4, 10, 4, 10, 'C')));
			m.Way('6', "steps").Way('2', "lastdoor");
			// (In by the stairs first)
			m.Start = m.Arrivals["6"];
			m.Arrivals["2"] = new Vector2(380f, 158f);
			m.Gate(MoriDone, "* (The way out.)\n* (Nobody leaves before the last hymn.)");
			m.With(new StageDoor("cryptdoor", hue.Big("SideDoor", 64, 1), new Vector2(380f, 122f), MoriDone));
			m.Hang(hue.Big("Alcove0"), 72f, 121f).Hang(hue.Big("Alcove2"), 304f, 121f);
			foreach (float x in new[] { 118f, 262f })
				m.Stand(hue.Big("Candles", 14, 8), x, 134f, true, "* (They're burning in time.)", "");
			// The coffin, and what's in it
			m.Stand(hue.Big("Crate", 34, 14), 190f, 146f, true, "", "");
			var box = new RectangleF(170f, 128f, 40f, 24f);
			m.Things.Add(new DarkThing(ThingKind.Talk, box) { When = "!beat:Mori&!spared:Mori", Scenes = new[] { new DarkScene("* (A metronome, lying on velvet.)\n* (Tick. Tick. Tick.)") } });
			m.Things.Add(new DarkThing(ThingKind.Talk, box)
			{
				When = MoriDone, Scenes = new[]
				{
					new DarkScene("* (It's stopped.)\n* (Nobody's told it to go on.)") { When = "finger" },
					new DarkScene { Ask = "* (It's still going.)", Yes = "Stop it", No = "Let it", IfYes = new DarkScene("* (You put a finger on it.)", "* (...)", "* (That's one beat.)") { Sets = "finger" } },
				},
			});
			m.Put('A', new DarkCast
			{
				Key = "Mori", Kind = Mori, When = Gone("Mori"),
				Scenes = new[]
				{
					new DarkScene { When = "met:Mori", Ask = "* MAESTRO MORI: Will you close the lid?", Yes = "Leave it", No = "Not yet", IfYes = new DarkScene { Fights = true } },
					new DarkScene("* (Tick. Tick. Tick.)", "* MAESTRO MORI: Would you mind closing that? It's sleeping.", "* PAIGE: (from the stairs) It isn't.",
						"* MAESTRO MORI: No. It isn't. I've tried everything.", "* MAESTRO MORI: So we walk. If it won't stop, nobody can say that WE did.",
						"* MAESTRO MORI: You've got her page. Give it here. EVERYONE! ON YOUR FEET!") { Sets = "met:Mori", Fights = true },
				},
			});
			m.Put('C', new DarkCast { Key = "TibiasCrypt", Kind = Tibias, When = "spared:Tibias", Facing = 1, Scenes = new[] { new DarkScene("* TIBIAS: (whispering) We put it DOWN! On THREE! It was BEAUTIFUL!") } });
			return m;
		}
	}
}
