using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Way = MercyMode.DarkWorld.DarkWalk.Way;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// The Understudy: they land on the stage in the middle of the song and get the tenor's part. Three of the choir have quit;
	/// they're fetched back out of their rooms, one door each. Then the last page turns out blank, he won't conduct a thing like
	/// that, and somebody has to.
	/// </summary>
	public sealed partial class BoneChoir
	{
		private static string Gone(string who) => $"!beat:{who}&!spared:{who}";
		private const string Everyone = "beat:Tibias|spared:Tibias&beat:Mezza|spared:Mezza&beat:Upright|spared:Upright";

		private static List<DarkMap> Understudy(DarkRecipe r, Hue hue) => new()
		{
			OnStage(r, hue), Backstage(r, hue), Side(r, hue, "backstage", "lost", "props", "spare"), Cupboard(r, hue), FlowerRoom(r, hue), Tuning(r, hue), Workshop(r, hue), CurtainCall(r, hue),
		};

		private static ChapterMap OnStage(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("stage", hue.Room, Plan(20, 14, (2, 6, 17, 10, '.'), (0, 8, 2, 9, '.'), (0, 8, 0, 9, '1'), (15, 4, 16, 4, '2'), (15, 5, 16, 5, '.'), (15, 6, 16, 6, 'G'),
				(7, 10, 7, 10, 'P'), (12, 8, 12, 8, 'A'), (9, 10, 9, 10, 'C'), (4, 8, 4, 8, 'H'), (14, 8, 14, 8, 'J'), (9, 6, 9, 6, 'V'), (16, 10, 16, 10, 'W')));
			m.Way('1', "backstage").Way('2', "curtain");
			m.Arrivals["2"] = new Vector2(320f, 158f);
			m.Arrivals["1"] += new Vector2(20f, 0f);
			m.Gate(MoriDone, "* (The way out.)\n* (He's got the key on his baton.)");
			m.With(new StageDoor("lastway", hue.Door("SideDoor", 42), new Vector2(320f, 122f), MoriDone));
			m.Hang(hue.Big("DrapeLeft"), 64f, 122f).Hang(hue.Big("DrapeRight"), 272f, 122f).Hang(hue.Adrift("Moon"), 168f, 70f);
			m.Hang(hue.Big("Footlights"), 100f, 219f).Hang(hue.Big("Footlights"), 200f, 219f).Hang(hue.Big("Footlights"), 300f, 219f);
			Pool(m, 200f, 170f, 74f, 24f);
			Dice dice = r.Dice("choir/lines");
			int Beats(int from, int to) => dice.Between(from, to + 1) * 20;
			var lectern = new Point(9, 7);
			m.Stand(hue.Big("Lectern0", 22, 8), 190f, 157f, true, "", "");
			// He'd be sorry to lose it: it's all he has. She says what else there is to it, and then it's up to them
			DarkScene Whose() => new()
			{
				Ask = "* MAESTRO MORI: May I have it back? The stick?", Yes = "Give it", No = "Keep it",
				IfYes = new DarkScene("* MAESTRO MORI: Thank you. I'll put the rest in. Every night. I'll count it myself.", "* MAESTRO MORI: Four beats of nothing. How hard can it be. ...Don't tell me.") { Sets = "spared:Mori" },
				IfNo = new DarkScene("* MAESTRO MORI: Then we'll do this properly. From the top. LAST ONE STANDING CONDUCTS.") { Sets = "kept", Fights = true },
			};
			var mori = new DarkCast
			{
				Key = "Mori", Kind = Mori, When = Gone("Mori") + "&!quit",
				Scenes = new[]
				{
					new DarkScene("* MAESTRO MORI: They're back? All three? Then the last page. Miss Paige! Hand it up!", "* PAIGE: It's... here. It came out like this.", "* MAESTRO MORI: There's nothing on it.",
						"* MAESTRO MORI: Then there IS no end. I won't wave a stick at NOTHING.") { When = Everyone, Then = new DarkScene { Moves = new[] { DarkMove.Walk("Mori", 'W', 2f), DarkMove.Turn("Mori", 1), DarkMove.Wait(20) },
						Then = new DarkScene("* (He's put the baton down on the lectern.)", "* PAIGE: Somebody has to. They've all come back for it.") { Sets = "quit" } } },
					new DarkScene("* MAESTRO MORI: Three empty chairs! I can hear them being empty!") { When = "solved:firstpage" },
					new DarkScene("* MAESTRO MORI: The lectern, tenor. Turn when the line runs out. Not before. NEVER after.") { When = "hired" },
					new DarkScene("* MAESTRO MORI: Sopranos! Altos! And TENORS! ...Tenors?", "* MAESTRO MORI: You. You have a throat. Stand there.")
					{
						Ask = "* MAESTRO MORI: Do you know the Anthem?",
						IfYes = new DarkScene("* MAESTRO MORI: Good. The lectern, then. Turn the page when the line runs out.") { Sets = "hired" },
						IfNo = new DarkScene("* MAESTRO MORI: You will. The lectern. Turn the page when the line runs out.") { Sets = "hired" },
					},
				},
			};
			m.Put('A', mori);
			var sulking = new DarkCast
			{
				Key = "Mori", Kind = Mori, When = Gone("Mori") + "&quit", Facing = 1,
				Scenes = new[] { new DarkScene { When = "solved:conducting", Then = Whose() }, new DarkScene("* MAESTRO MORI: Don't look at me. I'm not here. I'm in the audience.") },
			};
			m.Put('W', sulking);
			m.With(new PageTurn("firstpage", lectern, hue, new[] { Beats(9, 11) }, new[] { Beats(6, 8) })
			{
				Done = new DarkScene("* MAESTRO MORI: Nobody told me you were good. Don't let it happen again.", "* MAESTRO MORI: Now if we only had a tenor. And a mezzo. And a PIANO.",
					"* PAIGE: (from under the floor) Psst. Down here. No, down. Hello."),
				Wrong = new[]
				{
					new DarkScene("* PAIGE: (from under the floor) Watch the red line. Turn when it gets to the edge.") { When = "missed:firstpage>=3" },
					new DarkScene("* MAESTRO MORI: Early is wrong. Late is also wrong. From the top."),
				},
			});
			m.With(new Conducting("conducting", lectern, new Point(9, 8), new Conducting.Voice[]
			{
				new(Way.Left, new Vector2(90f, 142f), new Color(255, 170, 96), "Tibias", "TibiasBack"), new(Way.Up, new Vector2(190f, 104f), new Color(206, 150, 255), "Mezza", "MezzaBack"),
				new(Way.Right, new Vector2(290f, 142f), new Color(120, 226, 176), "Upright", "UprightBack"), new(Way.Down, new Vector2(190f, 192f), new Color(140, 190, 255), null, "PaigePrompter"),
			}, r.Dice("choir/cues"), hue)
			{
				When = "quit", Needs = "quit&spared:Tibias&spared:Mezza&spared:Upright", DoneBy = sulking,
				Done = new DarkScene("* (Nobody sings. Nobody coughs.)\n* (You put your hand down.)", "* MAESTRO MORI: ...Is that it? They stop? And nobody LEAVES?", "* PAIGE: You could hang on to that stick, you know. You let us breathe.",
					"* PAIGE: And the pay. It's in the violin case, all four hundred years of it.") { Then = Whose() },
				Wrong = new[]
				{
					new DarkScene("* PAIGE: The blank one's easy. Put your hand down, and leave it down.") { When = "missed:conducting>=4" },
					new DarkScene("* PAIGE: An empty chair can't sing. If it goes there, let it go.") { When = "missed:conducting=2&beat:Tibias|missed:conducting=2&beat:Mezza|missed:conducting=2&beat:Upright" },
					new DarkScene("* PAIGE: Point at them just as it gets there. Then hand down again."),
				},
			});
			m.With(new BoneGate("backgate", hue, new[] { new Point(1, 8), new Point(1, 9) }, "solved:firstpage"));
			m.Put('C', new DarkCast
			{
				Key = "PaigePrompter", Kind = Paige, Facing = 1,
				Scenes = new[]
				{
					new DarkScene("* PAIGE: I can't believe you did that. I can't believe I did.") { When = "solved:conducting" },
					new DarkScene("* PAIGE: Get behind the lectern. Point at us when it's our turn. I'm the one down here.") { When = "quit" },
					new DarkScene("* PAIGE: He's asked for the last page. I'll have to give it to him. It's blank.") { When = Everyone },
					new DarkScene("* PAIGE: The doors are backstage, on the left. One of them's a cupboard. Don't tell him.") { When = "solved:firstpage&toldthree" },
					new DarkScene("* PAIGE: I'm the prompter. I tell people what comes next. It's always the same thing.", "* PAIGE: Three of them have quit. Bring them back and we might get to the end.",
						"* PAIGE: I've got the last page. It came out blank. The printer's having a laugh.") { When = "solved:firstpage", Sets = "toldthree" },
					new DarkScene("* PAIGE: Look at him, not at me. I'm not here."),
				},
			});
			m.Put('H', new DarkCast { Key = "TibiasBack", Kind = Tibias, When = "spared:Tibias", Facing = 1, Scenes = new[] { new DarkScene("* TIBIAS: I came back! They BEGGED me! ...You begged me. Somebody asked.") } });
			m.Put('V', new DarkCast { Key = "MezzaBack", Kind = Mezza, When = "spared:Mezza", Facing = 1, Scenes = new[] { new DarkScene("* MEZZA MORTA: I'm only here for the flowers at the end.") } });
			m.Put('J', new DarkCast { Key = "UprightBack", Kind = Upright, When = "spared:Upright", Scenes = new[] { new DarkScene("* UPRIGHT: You turned both hands in time. My last page turner had three.") } });
			return m;
		}

		/// <summary>Three doors and a star. Nobody comes out of any of them by themselves.</summary>
		private static ChapterMap Backstage(DarkRecipe r, Hue hue)
		{
			// Which door is whose is up to the evening
			string[] behind = r.Dice("choir/doors").Shuffle(new List<string> { "cupboard", "flowers", "tuning" }).ToArray();
			var boxes = new List<(int, int, int, int, char)> { (2, 6, 17, 9, '.'), (3, 7, 19, 8, 'r'), (19, 7, 19, 8, '1'), (15, 9, 15, 9, 'S'), (6, 10, 7, 12, '.'), (6, 12, 7, 12, '8') };
			for (int i = 0; i < 3; i++)
				boxes.AddRange(new[] { (3 + i * 5, 5, 4 + i * 5, 6, 'r'), (3 + i * 5, 4, 4 + i * 5, 4, (char)('3' + i)) });
			var m = new ChapterMap("backstage", hue.Room, Plan(20, 13, boxes.ToArray()));
			m.Way('1', "stage").Way('8', "side");
			for (int i = 0; i < 3; i++)
			{
				float x = 80f + i * 100f;
				m.Way((char)('3' + i), behind[i]);
				m.Arrivals[((char)('3' + i)).ToString()] = new Vector2(x, 158f);
				m.With(new StageDoor("door" + i, hue.Door("SideDoor", 42), new Vector2(x, 122f), null));
				string plate = behind[i] switch
				{
					"cupboard" => "* (A star, cut out of a cereal box: MR. TIBIAS. SOLO ARTIST.)", "flowers" => "* (GO AWAY.)\n* (Under it, smaller: KNOCK.)", _ => "* (WORKSHOP. NO TUNERS. This means YOU, whoever you are.)",
				};
				Look(m, x + 46f, plate);
				m.Hang(hue.Big(behind[i] == "flowers" ? "Poster1" : "Poster0"), x + 48f, 84f);
			}
			m.Hang(hue.Adrift("Chandelier"), 180f, 34f);
			m.Say('S', "* (Somewhere the song starts again, from the top.)");
			return m;
		}

		/// <summary>The way back out is the number of the door it's behind.</summary>
		private static char DoorOf(DarkRecipe r, string room) => (char)('3' + r.Dice("choir/doors").Shuffle(new List<string> { "cupboard", "flowers", "tuning" }).ToList().IndexOf(room));

		private static ChapterMap Cupboard(DarkRecipe r, Hue hue)
		{
			char out_ = DoorOf(r, "cupboard");
			var m = new ChapterMap("cupboard", hue.Room, Plan(11, 13, (2, 6, 8, 9, '.'), (4, 10, 5, 12, '.'), (4, 12, 5, 12, out_), (6, 8, 6, 8, 'T')));
			m.Way(out_, "backstage");
			m.Stand(hue.Big("Mops", 32, 10), 64f, 131f, true, "", "").Stand(hue.Big("Stool0", 18, 8), 164f, 131f, true, "* (A bucket, upside down. There's a cushion on it.)", "");
			var tibias = new DarkCast
			{
				Key = "Tibias", Kind = Tibias, When = Gone("Tibias"),
				Scenes = new[]
				{
					new DarkScene("* TIBIAS: I QUIT! I'm a SOLO artist now! This is my dressing room!", "* TIBIAS: It's got EVERYTHING! It's got a mop!")
					{
						Ask = "* TIBIAS: What are THEY saying?", Yes = "Miss you", No = "Nice room",
						IfYes = new DarkScene("* TIBIAS: WHO does? Did UPRIGHT say that? What did he say EXACTLY?", "* TIBIAS: No. Don't tell me. I'll make him say it to my FACE!") { Sets = "spared:Tibias" },
						IfNo = new DarkScene("* TIBIAS: You think so? You're the first to", "* TIBIAS: It's a cupboard, isn't it.", "* TIBIAS: Don't touch the mops! They're my BACKING SINGERS!"),
					},
				},
			};
			m.Put('T', tibias);
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(47f, 118f, 34f, 17f))
			{
				Who = tibias, Scenes = new[]
				{
					new DarkScene("* (Mops. One of them has a hat on.)\n* (It suits it.)") { When = "beat:Tibias|spared:Tibias" },
					new DarkScene("* (You try the hat on.)", "* TIBIAS: That's my ALTO! HANDS OFF my ALTO!", "* TIBIAS: ONE NIGHT ONLY! In the CUPBOARD! You're in the FRONT ROW!") { When = "sawmops", Fights = true },
					new DarkScene("* (Mops. He's put a little hat on one of them.)") { Sets = "sawmops" },
				},
			});
			return m;
		}

		private static ChapterMap FlowerRoom(DarkRecipe r, Hue hue)
		{
			char out_ = DoorOf(r, "flowers");
			var m = new ChapterMap("flowers", hue.Room, Plan(14, 13, (2, 6, 11, 9, '.'), (4, 7, 9, 8, 'r'), (6, 7, 7, 12, 'r'), (6, 12, 7, 12, out_), (9, 8, 9, 8, 'M')));
			m.Way(out_, "backstage");
			m.Stand(hue.Big("Vanity", 64, 10), 136f, 131f, true, "* (The mirror's covered with cards.)\n* (All in one hand.)", "");
			int kind = 0;
			foreach ((float x, float y, string text) in new[] { (56f, 131f, "* (\"To the ONLY mezzo.\")"), (86f, 135f, "* (\"To M., from her greatest fan.\")\n* (It's still wet.)"), (188f, 132f, "* (\"Come back! Yours, the crowd.\")"), (222f, 135f, "* (No card.)\n* (It's the only real one.)"), (60f, 194f, "* (Paper. She folds them herself.)") })
			{
				m.Stand(hue.Big("Flowers" + new[] { 0, 2, 1, 3, 4 }[kind++], 22, 8), x, y, true, kind == 2 ? "" : text, "");
			}
			var mezza = new DarkCast
			{
				Key = "Mezza", Kind = Mezza, When = Gone("Mezza"),
				Scenes = new[]
				{
					new DarkScene("* MEZZA MORTA: Go away. Unless you've brought flowers.", "* MEZZA MORTA: These? From an admirer. She has marvellous taste.")
					{
						Ask = "* (You know that handwriting.)", Yes = "Lovely", No = "It's yours",
						IfYes = new DarkScene("* MEZZA MORTA: She'd be so glad you noticed. She does work at it.", "* MEZZA MORTA: Fine. ONE more night. For her.") { Sets = "spared:Mezza" },
						IfNo = new DarkScene("* MEZZA MORTA: ...Somebody has to send them.", "* MEZZA MORTA: That one's still wet. If you so much as breathe on it I shall SING."),
					},
				},
			};
			m.Put('M', mezza);
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(74f, 125f, 24f, 14f))
			{
				Who = mezza, Scenes = new[]
				{
					new DarkScene("* (\"To M., from her greatest fan.\")\n* (It's dry now.)") { When = "beat:Mezza|spared:Mezza" },
					new DarkScene("* (You smudge it. Just a little.)", "* MEZZA MORTA: That was from ME!", "* MEZZA MORTA: I mean... Oh, you've DONE it now.") { When = "sawcard", Fights = true },
					new DarkScene("* (\"To M., from her greatest fan.\")\n* (It's still wet.)") { Sets = "sawcard" },
				},
			});
			return m;
		}

		/// <summary>The door at the far end only opens to an A, and his A is a fork on a crate at this end.</summary>
		private static ChapterMap Tuning(DarkRecipe r, Hue hue)
		{
			char in_ = DoorOf(r, "tuning");
			Dice dice = r.Dice("choir/hums");
			// Three things that hum, by turns up at the wall and down at the edge; from one to the next is as far as it carries
			bool up = dice.Next(2) == 0;
			var hums = Enumerable.Range(0, 3).Select(i => new Vector2(154f + i * 80f + dice.Next(9), i % 2 == 0 == up ? 134f : 194f)).ToArray();
			var m = new ChapterMap("tuning", hue.Room, Plan(23, 14, (2, 6, 20, 10, '.'), (3, 8, 19, 9, 'r'), (4, 10, 5, 13, '.'), (4, 13, 5, 13, in_), (18, 4, 19, 4, '6'), (18, 5, 19, 5, '.'), (18, 6, 19, 6, 'G')));
			m.Way(in_, "backstage").Way('6', "workshop");
			m.Arrivals["6"] = new Vector2(380f, 158f);
			m.Gate("solved:fork", "* (It's locked with a note.)\n* (An A, by the look of it.)");
			m.With(new StageDoor("forkdoor", hue.Door("SideDoor", 42), new Vector2(380f, 122f), "solved:fork"));
			for (int i = 0; i < 3; i++)
				m.Stand(hue.Big(i == 1 ? "BigFork" : "Pipe" + i / 2, i == 1 ? 26 : 16, 10), hums[i].X, hums[i].Y, true, i == 1 ? "* (A fork as tall as you, humming an A.)\n* (It won't be moved.)" : "* (A pipe. It hums to itself. It's an A.)", "");
			m.With(new RingingFork("fork", new Point(4, 6), hums, new Vector2(380f, 158f), hue)
			{
				Done = new DarkScene("* (The door hums it back.)"),
				Wrong = new[]
				{
					new DarkScene("* UPRIGHT: (through the wall) You let it die. Stand by something that hums!") { When = "missed:fork>=2" },
					new DarkScene("* (It's gone quiet.)\n* (The fork is back on its hook.)"),
				},
			});
			m.Foes.AddRange(RoomFoes.Pick(r, "tuning", 1, ObjectFamily.Door));
			return m;
		}

		private static ChapterMap Workshop(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("workshop", hue.Room, Plan(14, 13, (2, 6, 11, 9, '.'), (6, 10, 7, 12, '.'), (6, 12, 7, 12, '6'), (9, 8, 9, 8, 'U')));
			m.Way('6', "tuning");
			m.Stand(hue.Big("Desk", 66, 12), 78f, 131f, true, "* (Felt, wire, and a very small pair of shoes.)", "").Stand(hue.Big("Crate", 32, 10), 222f, 131f, true, "* (Teeth. No, keys. No.)", "").Stand(hue.Big("Lectern1", 24, 8), 150f, 157f, true, "", "");
			m.Hang(hue.Big("Portrait1"), 150f, 84f);
			Dice dice = r.Dice("choir/hands");
			int a = dice.Between(4, 6), b = a + dice.Between(3, 5), c = dice.Between(5, 7), d = c + dice.Between(2, 4);
			m.With(new PageTurn("twohands", new Point(7, 7), hue, new[] { a * 20, b * 20 }, new[] { d * 20, c * 20 })
			{
				When = "tuned",
				Done = new DarkScene("* UPRIGHT: Hm. That was almost competent.", "* UPRIGHT: He's stopped, you know. The little man. I think he's listening."),
				Wrong = new[] { new DarkScene("* UPRIGHT: I have TWO hands. They don't finish together. Nobody's do.") },
			});
			m.Put('U', new DarkCast
			{
				Key = "Upright", Kind = Upright, When = Gone("Upright"),
				Scenes = new[]
				{
					new DarkScene { When = "solved:twohands", Ask = "* UPRIGHT: Well? Am I in tune?", Yes = "Perfectly", No = "A bit flat",
						IfYes = new DarkScene("* UPRIGHT: I know. I wanted to hear somebody lie nicely.", "* UPRIGHT: Tell them I'll be there. Tell them I was busy.") { Sets = "spared:Upright" },
						IfNo = new DarkScene("* UPRIGHT: Flat. FLAT? Hold my shoes.") { Fights = true } },
					new DarkScene("* UPRIGHT: Both hands. Turn once when the short one's done, and once for the long one.") { When = "tuned" },
					new DarkScene("* UPRIGHT: They've sent a man to tune me. ME.", "* UPRIGHT: He's in there now. He has little shoes on. I can feel them.", "* UPRIGHT: Turn my pages. If I play loud enough he may leave.") { Sets = "tuned" },
				},
			});
			// (The lab plays it as if he'd asked)
			m.Gadgets.OfType<PageTurn>().First().Needs = "tuned";
			return m;
		}

		/// <summary>The other side of the curtain. They take a bow each, and the fountain's where the audience would be.</summary>
		private static ChapterMap CurtainCall(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("curtain", hue.Dark, Plan(24, 15, (7, 3, 16, 4, '.'), (3, 5, 20, 10, '.'), (10, 4, 13, 4, 'f'), (11, 4, 12, 4, 'F'), (11, 11, 12, 14, 'r'), (11, 14, 12, 14, '2'), (10, 10, 13, 10, 'Q'),
				(5, 6, 5, 6, 't'), (8, 7, 8, 7, 'u'), (15, 7, 15, 7, 'v'), (18, 6, 18, 6, 'w'), (4, 10, 4, 10, 'a'), (7, 10, 7, 10, 'e'), (16, 10, 16, 10, 'd'), (20, 9, 20, 9, 'g'), (15, 4, 15, 4, 'c'), (3, 7, 3, 7, 'm')));
			m.Way('2', "stage").Chests("choirpay");
			// Who keeps the stick has the pay
			DarkThing pay = m.Things.Last(t => t.Kind == ThingKind.Chest);
			pay.When = "kept";
			m.Things.Add(new DarkThing(ThingKind.Look, pay.Box, "* (The conductor's pay. Four hundred years of it.)\n* (It's got his name on.)") { Gone = "kept" });
			m.Hang(hue.Big("Swag"), 240f, 62f).Hang(hue.Big("Roses"), 150f, 184f);
			DarkCast Bow(string who, FoeKind kind, char from, int facing, params DarkScene[] says) => new() { Key = who + "Bow", Kind = kind, When = who == "Paige" ? null : "spared:" + who, Facing = facing, Scenes = says };
			m.Put('a', Bow("Tibias", Tibias, 'a', 1, new DarkScene("* TIBIAS: Did you hear me at the end? I didn't sing! It was my BEST BIT!")));
			m.Put('e', Bow("Mezza", Mezza, 'e', 1, new DarkScene("* MEZZA MORTA: Real flowers. Somebody threw real ones. I counted, I only sent eleven.")));
			m.Put('d', Bow("Upright", Upright, 'd', -1, new DarkScene("* UPRIGHT: They stamped for the rest. I've played ten thousand notes for that lot.", "* UPRIGHT: They clapped for the one I didn't.")));
			m.Put('g', Bow("Paige", Paige, 'g', -1, new DarkScene("* PAIGE: You've still got it? Good. He'd only have lost it again.") { When = "kept" }, new DarkScene("* PAIGE: He asked me how to spell REST. He's writing it in.")));
			m.Put('m', new DarkCast
			{
				Key = "MoriBow", Kind = Mori, When = "spared:Mori", Facing = 1, Scenes = new[]
				{
					new DarkScene("* MAESTRO MORI: I'm in the front row. I've never seen the front.", "* MAESTRO MORI: They're quite good, aren't they? Who trained them?") { When = "kept" },
					new DarkScene("* MAESTRO MORI: They bowed at me. I had my back to them for four hundred years.", "* MAESTRO MORI: Go on. The door's open. It'll be a matinee tomorrow. With a rest."),
				},
			});
			m.Step('Q', null, new DarkScene("* (The curtain goes up again, with you on the wrong side of it.)")
			{
				When = "!bowed", Sets = "bowed", Then = new DarkScene
				{
					Moves = new[]
					{
						DarkMove.Walk("TibiasBow", 't', 2.2f), DarkMove.Wait(16), DarkMove.Walk("MezzaBow", 'u', 2.2f), DarkMove.Wait(16), DarkMove.Walk("UprightBow", 'v', 2.2f), DarkMove.Wait(16),
						DarkMove.Walk("PaigeBow", 'w', 2.2f), DarkMove.Wait(24), DarkMove.Turn("TibiasBow", 1), DarkMove.Turn("MezzaBow", 1), DarkMove.Turn("UprightBow", -1), DarkMove.Turn("PaigeBow", -1), DarkMove.Wait(20),
					},
					Then = new DarkScene("* (They're not bowing to the seats.)\n* (They're bowing to you.)"),
				},
			});
			// A gap for whoever isn't coming
			foreach ((char mark, string who) in new[] { ('t', "Tibias"), ('u', "Mezza"), ('v', "Upright") })
			{
				Vector2 gap = m.Mark(mark);
				m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(gap.X - 9f, gap.Y - 14f, 18f, 14f)) { When = "beat:" + who, Scenes = new[] { new DarkScene("* (They've left a gap here, about as wide as one of them.)") } });
			}
			return m;
		}
	}
}
