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
			Gathering(r, hue), LongHall(r, hue, 0), Chapel(r, hue), Side(r, hue, "chapel", "vestry", "props"), Vigil(r, hue), LongHall(r, hue, 1), CryptStairs(r, hue), Crypt(r, hue), Wake(r, hue),
		};

		private static ChapterMap Gathering(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("gathering", hue.Room, Plan(16, 13, (2, 6, 13, 9, '.'), (3, 7, 15, 8, 'r'), (15, 7, 15, 8, '1'), (4, 8, 4, 8, 'P'), (7, 7, 7, 7, 'T'), (10, 7, 10, 7, 'U'), (13, 6, 13, 9, 'x')));
			m.Way('1', "hall1");
			m.Stand(hue.Big("Wreath0", 26, 8), 66f, 131f, true, "* (A wreath. LOUD IN LIFE.)", "").Stand(hue.Big("Wreath1", 26, 8), 106f, 131f, true, "* (A wreath. FROM ALL FORTY OF US.)", "").Stand(hue.Big("Wreath2", 26, 8), 254f, 131f, true, "* (A wreath. It just says AT LAST.)", "");
			var tibias = new DarkCast
			{
				Key = "Tibias", Kind = Tibias, Facing = 1, When = "!beat:Tibias",
				Scenes = new[]
				{
					new DarkScene("* TIBIAS: Lift on THREE! One, two,", "* UPRIGHT: He'll go on two. He always goes on two.") { When = "spared:Tibias" },
					new DarkScene("* TIBIAS: MAKE WAY! MOURNERS COMING THROUGH! We're VERY SAD!", "* UPRIGHT: You're marching.", "* TIBIAS: I'm GRIEVING! At a good PACE!")
					{
						Ask = "* TIBIAS: And YOU! How sad are YOU?", Yes = "Very", No = "Who died?",
						IfYes = new DarkScene("* TIBIAS: That's the SPIRIT! Go in after Paige! She walks last! She LIKES it!") { Sets = "spared:Tibias" },
						IfNo = new DarkScene("* TIBIAS: WHO DIED? The ANTHEM! We bury it every NIGHT!", "* TIBIAS: So get in BEHIND somebody! Nobody OVERTAKES at a funeral!"),
					},
				},
			};
			m.Put('T', tibias);
			// (Whoever hasn't said they're sorry is only pushing in)
			m.Step('x', tibias, new DarkScene("* TIBIAS: OI! You're OVERTAKING! You can't OVERTAKE a FUNERAL!") { When = "!beat:Tibias&!spared:Tibias", Fights = true });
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
			int Wide = i == 0 ? 36 : 28;
			Dice dice = r.Dice("choir/hall" + i);
			var m = new ChapterMap("hall" + (i + 1), hue.Room, Plan(Wide, 13, (2, 6, Wide - 3, 9, 'r'), (0, 8, 2, 9, 'r'), (Wide - 3, 8, Wide - 1, 9, 'r'), (2, 8, 2, 9, 'Q'), (0, 8, 0, 9, i == 0 ? '1' : '4'), (Wide - 1, 8, Wide - 1, 9, i == 0 ? '2' : '5')));
			m.Way(i == 0 ? '1' : '4', i == 0 ? "gathering" : "vigil").Way(i == 0 ? '2' : '5', i == 0 ? "chapel" : "steps");
			int gone = dice.Next(4);
			for (int k = 0; k < (i == 0 ? 9 : 7); k++)
				m.Hang(hue.Big(i == 0 ? "Alcove" + new[] { 2, 3, 6, 5, 4, 0, 7, 1, 8 }[(k + gone) % 9] : "Portrait" + (k + gone) % 9), 72f + k * 72f, i == 0 ? 121f : 82f + k * 5 % 9);
			// Her way: over to another row now and then
			int row = dice.Next(2) == 0 ? 6 : 8;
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
				int over = row == 6 ? 8 : 6;
				so += Math.Abs(over - row) * DarkMap.Tile;
				corners.Add(new Point(to, row = over));
			}
			m.With(new LanternWalk(i == 0 ? "withpaige" : "traffic", new Point(3, 8), corners, Paige, hue.Big("Bearers", 66, 10), bearers.ToArray())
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
			var m = new ChapterMap("chapel", hue.Room, Plan(16, 14, (2, 6, 13, 11, '.'), (0, 8, 15, 9, 'r'), (0, 8, 0, 9, '2'), (15, 8, 15, 9, '3'), (12, 7, 12, 7, 'M'), (3, 7, 3, 7, 'S'), (7, 12, 8, 13, '.'), (7, 13, 8, 13, '8')));
			m.Way('2', "hall1").Way('3', "vigil").Way('8', "side");
			m.Say('S', "* (A candle for everyone who left before the end.)\n* (It's very bright in here.)");
			m.Stand(hue.Big("Organ", 146, 12), 146f, 131f, true, "* (Somebody's put a black cloth on it. It's humming under the cloth.)", "");
			foreach ((float x, float y, int n) in new[] { (86f, 224f, 8), (234f, 226f, 3) })
				m.Stand(hue.Big("Row" + n, 78, 11), x, y, true, "* (A row of hymn books, all open at the same page.)", "");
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

		/// <summary>What the box goes by: candles, by turns on the tick and on the tock.</summary>
		private static ChapterMap Vigil(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("vigil", hue.Room, Plan(19, 13, (2, 6, 16, 9, '.'), (0, 8, 18, 9, 'r'), (0, 8, 0, 9, '3'), (18, 8, 18, 9, '4'), (15, 8, 15, 9, 'G'), (13, 7, 13, 7, 'U')));
			m.Way('3', "chapel").Way('4', "hall2");
			m.Gate("solved:vigil", "* (Not while they're burning.)\n* (It's a rule. There's a sign.)");
			m.With(new BoneGate("vigilgate", hue, new[] { new Point(15, 8), new Point(15, 9) }, "solved:vigil"));
			m.Hang(hue.Big("Column0"), 60f, 123f).Hang(hue.Big("Column1"), 322f, 123f).Hang(hue.Big("Poster1"), 180f, 84f);
			Look(m, 180f, "* (PLEASE DO NOT BLOW ON THE CANDLES. THEY ARE WORKING.)");
			int first = r.Dice("choir/vigil").Between(3, 4);
			m.With(new CandleTime("vigil", new[] { new Point(first, 7), new Point(first + 3, 6), new Point(first + 6, 7) }, 48, 66, hue)
			{
				Done = new DarkScene("* (Somewhere under the floor, something misses a beat.)"),
				Wrong = new[]
				{
					new DarkScene("* UPRIGHT: Not when it's UP. You'll only feed it. Wait till it ducks.") { When = "missed:vigil=1|missed:vigil=4|missed:vigil=8" },
				},
			});
			m.Put('U', new DarkCast
			{
				Key = "Upright", Kind = Upright, When = "!beat:Upright",
				Scenes = new[]
				{
					new DarkScene("* UPRIGHT: One for every bar. That's how it knows how fast to go. Did nobody tell you?") { When = "spared:Upright&!solved:vigil" },
					new DarkScene("* UPRIGHT: You put them out. I've wanted to put them out since they were tall.") { When = "spared:Upright" },
					new DarkScene("* UPRIGHT: You put them out. You didn't ask. I was STANDING here.", "* UPRIGHT: I've been wanting to do that since they were TALL.") { When = "solved:vigil", Fights = true },
					new DarkScene("* TIBIAS: (from the next room) Lift on THREE! One, two,", "* UPRIGHT: He's gone.", "* TIBIAS: (from further off) THREE!")
					{
						Ask = "* UPRIGHT: I've got my end. Take his?", Yes = "Take it", No = "Too heavy",
						IfYes = new DarkScene("* UPRIGHT: ...It isn't that heavy, is it. I'd wondered.", "* UPRIGHT: It's still going in there. It goes by the candles. Don't tell the others.") { Sets = "spared:Upright" },
						IfNo = new DarkScene("* UPRIGHT: I weigh four hundred pounds and I'm carrying a SONG.", "* UPRIGHT: And I suppose you'll be helping yourself to my candles next."),
					},
				},
			});
			return m;
		}

		/// <summary>She can't. So somebody has to sound like her.</summary>
		private static ChapterMap CryptStairs(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("steps", hue.Dark, Plan(20, 25, (0, 5, 4, 6, 'r'), (0, 5, 0, 6, '5'), (4, 4, 12, 8, '.'), (7, 5, 9, 8, 'r'), (7, 9, 9, 19, 'r'), (6, 20, 10, 23, '.'), (7, 20, 9, 24, 'r'), (7, 24, 9, 24, '6'), (6, 21, 6, 21, 'S'), (11, 6, 11, 6, 'C')));
			m.Way('5', "hall2").Way('6', "crypt");
			m.Say('S', "* (Tick.)\n* (Tick.)");
			m.With(new HerFootsteps("likepaige", new Point(8, 7), 10, 18)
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

		private const string PrestoDone = "beat:Presto|spared:Presto";

		/// <summary>The box, and what's in it. It goes by the candles; without them it has to get up and do it by hand.</summary>
		private static ChapterMap Crypt(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("crypt", hue.Room, Plan(17, 15, (2, 6, 14, 11, '.'), (4, 8, 11, 11, 'r'), (7, 12, 9, 14, 'r'), (7, 14, 9, 14, '6'), (12, 4, 13, 4, '2'), (12, 5, 13, 5, '.'), (12, 6, 13, 6, 'G'), (12, 9, 12, 9, 'A'), (3, 11, 3, 11, 'C'), (7, 9, 7, 9, 'B')));
			m.Way('6', "steps").Way('2', "wake");
			// (In by the stairs first)
			m.Start = m.Arrivals["6"];
			m.Arrivals["2"] = new Vector2(260f, 158f);
			m.Gate(PrestoDone, "* (There's a party behind it.)\n* (No one's allowed to start.)");
			m.With(new StageDoor("cryptdoor", hue.Door("SideDoor", 42), new Vector2(260f, 122f), PrestoDone));
			m.Hang(hue.Big("Banner"), 66f, 118f).Hang(hue.Big("Banner"), 212f, 118f);
			m.Stand(hue.Big("Coffin2", 64, 14), 140f, 154f, true, "", "");
			var box = new RectangleF(108f, 134f, 64f, 26f);
			m.Things.Add(new DarkThing(ThingKind.Talk, box) { Scenes = new[]
			{
				new DarkScene("* (Velvet, with a dent in it.)\n* (The dent's still warm.)") { When = "solved:lights" }, new DarkScene("* (A metronome, sitting up in it.)\n* (It goes by the candles.)"),
			} });
			var presto = new DarkCast
			{
				Key = "Presto", Kind = Presto, When = "solved:lights&!beat:Presto&!spared:Presto",
				Scenes = new[] { new DarkScene("* PRESTO: Ready? No? GOOD! And!") { Fights = true } },
			};
			m.Put('B', presto);
			var ticker = new Strip($"BoneChoir/{hue.Name}/Ticker", 3);
			m.With(new CandleTime("lights", new[] { new Point(3, 7), new Point(10, 7), new Point(3, 9), new Point(5, 10), new Point(10, 10) }, 28, 64, hue)
			{
				DrawArm = n =>
				{
					if (!DarkStory.Is("solved:lights"))
						m.Actors.Add((155f, () => ticker.Draw(new Vector2(140f, 144f), n)));
				},
				Done = new DarkScene("* (Tick.)", "* (...)", "* (Something in the box clears its throat.)")
				{
					Then = new DarkScene { Moves = new[] { DarkMove.Wait(24) }, Then = new DarkScene("* PRESTO: Who did that? WHO SLOWED ME DOWN? Four hundred years without ONE LATE TICK!",
						"* MAESTRO MORI: It's up. It's never got UP before.", "* PRESTO: No candles? Then I'll do it BY HAND! Keep UP!") { Fights = true } },
				},
				DoneBy = presto,
				Wrong = new[]
				{
					new DarkScene("* MAESTRO MORI: Careful! It catches from the next one!") { When = "missed:lights=1" },
					new DarkScene("* PAIGE: (from the stairs) It gets slower with each one. The last two are nearly asleep.") { When = "missed:lights=4|missed:lights=9" },
				},
			});
			m.Put('A', new DarkCast
			{
				Key = "MoriCrypt", Kind = Mori,
				Scenes = new[]
				{
					new DarkScene("* MAESTRO MORI: It's stopped.\n...I've stopped.", "* MAESTRO MORI: I thought we'd all fall over. Is there really a party in there?") { When = "beat:Presto" },
					new DarkScene("* MAESTRO MORI: It's asleep. Look at it. It's got its little arm down.", "* MAESTRO MORI: I'm told there's a party in there. I'm told I'm to stop standing here.") { When = "spared:Presto" },
					new DarkScene("* MAESTRO MORI: Do something! I can't, I only know how to START things!") { When = "solved:lights" },
					new DarkScene("* MAESTRO MORI: Put them out? You can DO that?") { When = "toldlid" },
					new DarkScene("* MAESTRO MORI: Would you mind closing the lid? It's sleeping.", "* PAIGE: (from the stairs) It isn't.",
						"* MAESTRO MORI: No. It isn't. I've tried lids. I've tried earth.", "* MAESTRO MORI: We bury it, and it ticks, and up we get. You can't lie down to THAT.") { Sets = "toldlid" },
				},
			});
			m.Put('C', new DarkCast { Key = "TibiasCrypt", Kind = Tibias, When = "spared:Tibias", Facing = 1, Scenes = new[] { new DarkScene("* TIBIAS: (whispering) We put it DOWN! On THREE! It was BEAUTIFUL!") } });
			return m;
		}

		/// <summary>What comes after a funeral. Nobody marches, nobody counts, and there's cake.</summary>
		private static ChapterMap Wake(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("wake", hue.Room, Plan(27, 15, (3, 6, 23, 11, '.'), (6, 8, 17, 10, 'r'), (11, 12, 12, 14, 'r'), (11, 14, 12, 14, '2'), (19, 3, 22, 5, '.'), (19, 3, 22, 3, 'f'), (20, 3, 21, 3, 'F'),
				(5, 9, 5, 9, 'A'), (17, 7, 17, 7, 'U'), (14, 8, 14, 8, 'M'), (19, 11, 19, 11, 'C'), (22, 9, 22, 9, 'P'), (15, 11, 15, 11, 'T'), (13, 9, 13, 9, '.'), (10, 8, 10, 8, 'x'), (12, 10, 12, 10, 'y'), (10, 10, 10, 10, 'z')));
			m.Way('2', "crypt");
			m.Hang(hue.Big("Bunting"), 200f, 92f);
			m.Stand(hue.Big("Buffet", 100, 14), 130f, 134f, true, "* (Sandwiches, cut into little coffins. Somebody's had the lids off.)", "").Stand(hue.Big("Cake", 36, 10), 218f, 134f, true, "* (REST IN PIECES, in icing.)\n* (There are thirty-nine left.)", "");
			m.Stand(hue.Big("Table", 40, 8), 168f, 226f, true, "* (Two glasses. One's been polished by somebody nervous.)", "");
			var mezza = new DarkCast
			{
				Key = "MezzaWake", Kind = Mezza, When = "spared:Mezza", Facing = -1, Scenes = new[]
				{
					new DarkScene("* MEZZA MORTA: You've got two left feet. I haven't got any. It evens out.") { When = "danced" },
					new DarkScene("* MEZZA MORTA: I've given the hat back. I'm not a widow. I'm a WOMAN AT A PARTY.")
					{
						Ask = "* MEZZA MORTA: Do you dance?", Yes = "Dance", No = "I'll watch",
						IfYes = new DarkScene
						{
							Sets = "danced", Heals = true,
							Moves = new[] { DarkMove.Walk("you", 'y'), DarkMove.Walk("MezzaWake", 'x', 2f), DarkMove.Walk("you", 'z'), DarkMove.Walk("MezzaWake", 'M', 2f), DarkMove.Walk("you", 'x'), DarkMove.Walk("MezzaWake", 'y', 2f), DarkMove.Walk("you", 'z'), DarkMove.Walk("MezzaWake", 'M', 2f), DarkMove.Turn("MezzaWake", -1), DarkMove.Wait(12) },
							Then = new DarkScene("* (You go round twice. Nobody counts.)", "* MEZZA MORTA: Oh, that was DREADFUL. Again some time."),
						},
						IfNo = new DarkScene("* MEZZA MORTA: Then hold my drink. I haven't anything to put it in."),
					},
				},
			};
			m.Put('M', mezza);
			m.Put('A', new DarkCast
			{
				Key = "MoriWake", Kind = Mori, Facing = 1, Scenes = new[]
				{
					new DarkScene("* MAESTRO MORI: I've had three sandwiches. They fall straight through. I don't care.") { When = "morisaid" },
					new DarkScene("* MAESTRO MORI: Look at them. Nobody's in step.", "* MAESTRO MORI: I thought if it stopped they'd lie down. They're having CAKE.", "* MAESTRO MORI: Four hundred years, and nobody told me there was an afterwards.") { Sets = "morisaid" },
				},
			});
			m.Put('U', new DarkCast { Key = "UprightWake", Kind = Upright, When = "spared:Upright", Scenes = new[] { new DarkScene("* UPRIGHT: It isn't the Anthem. I'm making it up. I don't know how it goes on.", "* UPRIGHT: Don't tell them. They think I practised.") } });
			m.Put('T', new DarkCast { Key = "TibiasWake", Kind = Tibias, When = "spared:Tibias", Scenes = new[] { new DarkScene("* TIBIAS: I'm CATERING! Somebody lift the other end of this TRAY!", "* TIBIAS: On THREE! One, two... THREE! Did you SEE that? I WAITED!") } });
			m.Put('P', new DarkCast { Key = "PaigeWake", Kind = Paige, Scenes = new[]
			{
				new DarkScene("* PAIGE: It's very quiet without the ticking. I keep listening for it.", "* PAIGE: I didn't walk in last. I wanted to see what that's like.") { When = "beat:Presto" },
				new DarkScene("* PAIGE: I came in first. Before anybody. There was a whole cake with no one in it.", "* PAIGE: You can go up by the fountain. Or stay. It's not that sort of party."),
			} });
			// It's only doing it for the dancing
			m.Put('C', new DarkCast { Key = "PrestoWake", Kind = Presto, When = "spared:Presto", Facing = 1, Scenes = new[] { new DarkScene("* PRESTO: Tick. ...Tock. ...I'm only doing it for the dancing.", "* PRESTO: I missed one on PURPOSE just now. Don't look at me.") } });
			foreach ((string who, char mark, string says) in new[] { ("Tibias", 'T', "* (A tray, on the floor. It takes two.)"), ("Upright", 'U', "* (They've put a gramophone where the piano goes. It hasn't got a record.)"), ("Mezza", 'M', "* (A hat, on the floor. Nobody's asked for it back.)") })
			{
				Vector2 gap = m.Mark(mark);
				m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(gap.X - 9f, gap.Y - 14f, 18f, 14f)) { When = "beat:" + who, Scenes = new[] { new DarkScene(says) } });
			}
			return m;
		}
	}
}
