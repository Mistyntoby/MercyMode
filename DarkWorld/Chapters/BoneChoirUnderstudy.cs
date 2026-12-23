using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// The Understudy: they land on the stage in the middle of the song and get the tenor's part. Three of the choir have quit;
	/// they're fetched back out of their rooms, one door each, and then the whole choir finds out what the blank page is.
	/// </summary>
	public sealed partial class BoneChoir
	{
		private static string Gone(string who) => $"!beat:{who}&!spared:{who}";
		private const string Everyone = "beat:Tibias|spared:Tibias&beat:Mezza|spared:Mezza&beat:Upright|spared:Upright";

		private static List<DarkMap> Understudy(DarkRecipe r, Hue hue) => new()
		{
			OnStage(r, hue), Backstage(r, hue), Side(r, hue, "backstage", "lost", "props", "spare"), Cupboard(r, hue), FlowerRoom(r, hue), Tuning(r, hue), Workshop(r, hue), LastDoor(r, hue, "stage"), Fountain(hue),
		};

		private static ChapterMap OnStage(DarkRecipe r, Hue hue)
		{
			var m = new ChapterMap("stage", hue.Room, Plan(27, 14, (2, 6, 24, 11, '.'), (0, 8, 2, 9, '.'), (0, 8, 0, 9, '1'), (22, 4, 23, 4, '2'), (22, 5, 23, 5, '.'), (22, 6, 23, 6, 'G'),
				(14, 9, 14, 9, 'P'), (17, 7, 17, 7, 'A'), (9, 10, 9, 10, 'C'), (4, 7, 4, 7, 'H'), (20, 9, 20, 9, 'J'), (7, 7, 7, 7, 'V')));
			m.Way('1', "backstage").Way('2', "lastdoor");
			m.Arrivals["2"] = new Vector2(460f, 158f);
			m.Arrivals["1"] += new Vector2(20f, 0f);
			m.Gate(MoriDone, "* (The way out.)\n* (He's got the key on his baton.)");
			m.With(new StageDoor("lastway", hue.Big("SideDoor", 64, 1), new Vector2(460f, 122f), MoriDone));
			m.Hang(hue.Big("DrapeLeft"), 74f, 124f).Hang(hue.Big("DrapeRight"), 392f, 124f).Hang(hue.Big("Footlights"), 160f, 239f).Hang(hue.Big("Footlights"), 370f, 239f);
			Dice dice = r.Dice("choir/lines");
			int Beats(int from, int to) => dice.Between(from, to + 1) * 20;
			var lectern = new Point(12, 7);
			m.Stand(hue.Big("Lectern", 16, 8), 250f, 157f, true, "", "");
			var mori = new DarkCast
			{
				Key = "Mori", Kind = Mori, When = Gone("Mori"),
				Scenes = new[]
				{
					new DarkScene { When = "solved:finalpage&met:Mori", Ask = "* MAESTRO MORI: Would somebody please start again?", Yes = "Keep quiet", No = "Hum a bit", IfYes = new DarkScene { Fights = true },
						IfNo = new DarkScene("* MAESTRO MORI: Thank you. Oh, thank you. ...No. It isn't the same.") },
					new DarkScene("* MAESTRO MORI: They're back? All three? Then turn the pages, tenor. To the end this time.") { When = Everyone },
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
			m.With(new PageTurn("finalpage", lectern, hue, new[] { Beats(8, 10) }, new[] { Beats(4, 6), Beats(8, 10) }, Array.Empty<int>())
			{
				When = "solved:firstpage&" + Everyone, Needs = "spared:Tibias&spared:Mezza&spared:Upright",
				Done = new DarkScene("* (You turn it. Nobody sings.)", "* PAIGE: Unless that IS the line. Oh. Oh, that's the line.", "* MAESTRO MORI: Who was that? Who STOPPED?",
					"* MAESTRO MORI: I'd be very grateful if somebody would start again.") { Sets = "met:Mori&spared:Paige", Fights = true },
				DoneBy = mori,
				Wrong = new[]
				{
					new DarkScene("* PAIGE: There's nothing on the last one. So there's nothing to wait for. Is there?") { When = "missed:finalpage>=2" },
					new DarkScene("* MAESTRO MORI: Again! We were nearly at the... Again."),
				},
			});
			m.With(new BoneGate("backgate", hue, new[] { new Point(1, 8), new Point(1, 9) }, "solved:firstpage"));
			m.Put('C', new DarkCast
			{
				Key = "PaigePrompter", Kind = Paige, Facing = 1, When = "!spared:Paige",
				Scenes = new[]
				{
					new DarkScene("* PAIGE: Two, three, and then there's a page with nothing on it. It's a misprint.", "* PAIGE: Just get past it as fast as you can. I always did.") { When = Everyone },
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
			var boxes = new List<(int, int, int, int, char)> { (2, 6, 25, 10, '.'), (4, 7, 25, 9, 'r'), (24, 7, 27, 8, 'r'), (27, 7, 27, 8, '1'), (22, 10, 22, 10, 'S'), (13, 11, 14, 12, '.'), (13, 12, 14, 12, '8') };
			for (int i = 0; i < 3; i++)
				boxes.AddRange(new[] { (4 + i * 7, 5, 5 + i * 7, 6, 'r'), (4 + i * 7, 4, 5 + i * 7, 4, (char)('3' + i)) });
			var m = new ChapterMap("backstage", hue.Room, Plan(28, 13, boxes.ToArray()));
			m.Way('1', "stage").Way('8', "side");
			for (int i = 0; i < 3; i++)
			{
				float x = 100f + i * 140f;
				m.Way((char)('3' + i), behind[i]);
				m.Arrivals[((char)('3' + i)).ToString()] = new Vector2(x, 158f);
				m.With(new StageDoor("door" + i, hue.Big("SideDoor", 64, 1), new Vector2(x, 122f), null));
				string plate = behind[i] switch
				{
					"cupboard" => "* (A star, cut out of a cereal box: MR. TIBIAS. SOLO ARTIST.)", "flowers" => "* (GO AWAY.)\n* (Under it, smaller: KNOCK.)", _ => "* (WORKSHOP. NO TUNERS. This means YOU, whoever you are.)",
				};
				Look(m, x + 46f, plate);
				m.Hang(hue.Big(behind[i] == "flowers" ? "Poster1" : "Poster0"), x + 58f, 72f);
			}
			m.Say('S', "* (Somewhere the song starts again, from the top.)");
			return m;
		}

		/// <summary>The way back out is the number of the door it's behind.</summary>
		private static char DoorOf(DarkRecipe r, string room) => (char)('3' + r.Dice("choir/doors").Shuffle(new List<string> { "cupboard", "flowers", "tuning" }).ToList().IndexOf(room));

		private static ChapterMap Cupboard(DarkRecipe r, Hue hue)
		{
			char out_ = DoorOf(r, "cupboard");
			var m = new ChapterMap("cupboard", hue.Room, Plan(11, 14, (2, 6, 8, 10, '.'), (4, 11, 5, 13, '.'), (4, 13, 5, 13, out_), (6, 8, 6, 8, 'T')));
			m.Way(out_, "backstage");
			m.Stand(hue.Big("Crate", 26, 12), 60f, 134f, true, "* (Mops. He's put a little hat on one of them.)", "").Stand(hue.Big("Stool", 14, 8), 166f, 134f, true, "* (A bucket, upside down. There's a cushion on it.)", "").Hang(hue.Big("Poster0"), 110f, 78f);
			Look(m, 110f, "* (SOLD OUT, it says. Somebody's crossed out the SOLD.)");
			m.Put('T', new DarkCast
			{
				Key = "Tibias", Kind = Tibias, When = Gone("Tibias"),
				Scenes = new[]
				{
					new DarkScene("* TIBIAS: I QUIT! I'm a SOLO artist now! This is my dressing room!", "* TIBIAS: It's got EVERYTHING! It's got a mop!")
					{
						Ask = "* TIBIAS: What are THEY saying?", Yes = "Miss you", No = "Nice room",
						IfYes = new DarkScene("* TIBIAS: WHO does? Did UPRIGHT say that? What did he say EXACTLY?", "* TIBIAS: No. Don't tell me. I'll make him say it to my FACE!") { Sets = "spared:Tibias" },
						IfNo = new DarkScene("* TIBIAS: You think so? You're the first to", "* TIBIAS: It's a cupboard, isn't it.", "* TIBIAS: ONE NIGHT ONLY! In the CUPBOARD! You're in the FRONT ROW!") { Fights = true },
					},
				},
			});
			return m;
		}

		private static ChapterMap FlowerRoom(DarkRecipe r, Hue hue)
		{
			char out_ = DoorOf(r, "flowers");
			var m = new ChapterMap("flowers", hue.Room, Plan(18, 14, (2, 6, 15, 10, '.'), (5, 8, 12, 9, 'r'), (8, 8, 9, 13, 'r'), (8, 13, 9, 13, out_), (11, 8, 11, 8, 'M')));
			m.Way(out_, "backstage");
			m.Stand(hue.Big("Vanity", 80, 14), 176f, 132f, true, "* (The mirror's covered with cards.)\n* (All in one hand.)", "");
			foreach ((float x, float y, string text) in new[] { (62f, 134f, "* (\"To the ONLY mezzo.\")"), (100f, 140f, "* (\"To M., from her greatest fan.\")\n* (It's still wet.)"), (252f, 133f, "* (\"Come back! Yours, the crowd.\")"), (290f, 138f, "* (No card.)\n* (It's the only real one.)"), (74f, 204f, "* (Paper. She folds them herself.)") })
				m.Stand(hue.Big("Flowers", 20, 10), x, y, true, text, "");
			m.Put('M', new DarkCast
			{
				Key = "Mezza", Kind = Mezza, When = Gone("Mezza"),
				Scenes = new[]
				{
					new DarkScene("* MEZZA MORTA: Go away. Unless you've brought flowers.", "* MEZZA MORTA: These? From an admirer. She has marvellous taste.")
					{
						Ask = "* (You know that handwriting.)", Yes = "Lovely", No = "It's yours",
						IfYes = new DarkScene("* MEZZA MORTA: She'd be so glad you noticed. She does work at it.", "* MEZZA MORTA: Fine. ONE more night. For her.") { Sets = "spared:Mezza" },
						IfNo = new DarkScene("* MEZZA MORTA: ...Somebody has to send them.", "* MEZZA MORTA: Now I'll have to sing at you. It's a matter of HONOUR.") { Fights = true },
					},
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
			var hums = Enumerable.Range(0, 3).Select(i => new Vector2(184f + i * 100f + dice.Next(9), i % 2 == 0 == up ? 137f : 214f)).ToArray();
			var m = new ChapterMap("tuning", hue.Room, Plan(28, 14, (2, 6, 25, 11, '.'), (3, 8, 24, 9, 'r'), (4, 11, 5, 13, '.'), (4, 13, 5, 13, in_), (23, 4, 24, 4, '6'), (23, 5, 24, 5, '.'), (23, 6, 24, 6, 'G')));
			m.Way(in_, "backstage").Way('6', "workshop");
			m.Arrivals["6"] = new Vector2(480f, 158f);
			m.Gate("solved:fork", "* (It's locked with a note.)\n* (An A, by the look of it.)");
			m.With(new StageDoor("forkdoor", hue.Big("SideDoor", 64, 1), new Vector2(480f, 122f), "solved:fork"));
			for (int i = 0; i < 3; i++)
				m.Stand(hue.Big(i == 1 ? "Crate" : "Pipe", i == 1 ? 26 : 16, 10), hums[i].X, hums[i].Y, true, i == 1 ? "* (Forks. They're all humming an A.)\n* (They won't be moved.)" : "* (A pipe. It hums to itself. It's an A.)", "");
			m.With(new RingingFork("fork", new Point(4, 6), hums, new Vector2(480f, 158f), hue)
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
			var m = new ChapterMap("workshop", hue.Room, Plan(18, 14, (2, 6, 15, 10, '.'), (8, 11, 9, 13, '.'), (8, 13, 9, 13, '6'), (11, 7, 11, 7, 'U')));
			m.Way('6', "tuning");
			m.Stand(hue.Big("Desk", 80, 18), 84f, 138f, true, "* (Felt, wire, and a very small pair of shoes.)", "").Stand(hue.Big("Crate", 26, 12), 292f, 133f, true, "* (Teeth. No, keys. No.)", "").Stand(hue.Big("Lectern", 16, 8), 170f, 157f, true, "", "");
			m.Hang(hue.Big("Portrait1"), 176f, 70f);
			Dice dice = r.Dice("choir/hands");
			int a = dice.Between(4, 6), b = a + dice.Between(3, 5), c = dice.Between(5, 7), d = c + dice.Between(2, 4);
			m.With(new PageTurn("twohands", new Point(8, 7), hue, new[] { a * 20, b * 20 }, new[] { d * 20, c * 20 })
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
	}
}
