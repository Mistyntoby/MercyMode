using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using Terraria;
using Terraria.GameContent;
using Way = MercyMode.DarkWorld.DarkWalk.Way;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// Cold Storage's second map, the Delivery Line: outdoors, with a frozen pond that everything goes across. They slide over it to
	/// her cottage (the near bank, the west side, the gap), and there they take him along: from then on he slides, on a sledge in
	/// front of them. He gets packed before anybody's asked her, so he's awake for all of it.
	/// </summary>
	public sealed partial class ColdStorage
	{
		private static DarkMap[] PondRooms(DarkRecipe r, bool dark) => new DarkMap[]
		{
			Landing(r, dark), SledgeRun(r, dark), NearBank(r, dark), Hub(r, dark), WestSide(r, dark), Tents(r, dark), Gap(r, dark),
			Quiet(dark, "gap", "slope", "* TAGSBY: That's HERS. The ice only goes that way. I'm sorry. I'm sorry to the ICE, even.", taken: true),
			Slope(r, dark), PhotoCorner(r, dark), Machine(r, dark, '5', "photo", 5, awake: true), Race(),
		};

		private static ColdSkin Outside(bool dark) => Skin(dark, ColdSkin.Wall.Night, back: ColdSkin.Back.Hills);

		private static ChapterMap Landing(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/landing");
			var plan = new Plan(17, 9).Fill(3, 5, 10, 3).Fill(13, 6, 3, 2).Fill(16, 6, 1, 2, '1').Set(4, 7, 'P').Set(11, 5, 'A');
			var m = new ChapterMap("landing", Outside(dark), plan.Rows) { LightSize = 0.5f, LightTint = new Color(196, 226, 255) };
			m.Way('1', "sledgerun");
			m.Hang(Big("Pine0"), 82f, 105f).Hang(Big("Pine1"), 246f, 105f);
			m.Hang(Big("Sleigh"), 142f, 119f);
			Look(m, 142f, 112f, 90f, "* (RETURNS: 1. REASON: MELTED. ACTION: )\n* (Nobody has filled that in.)");
			// What they brought today: one of the room's own things, unloaded
			var mine = Share(r, 0, 2);
			if (mine.Count > 0)
			{
				var (what, art) = dice.Pick(mine);
				Adrift(m, art, 206f, 162f);
				Look(m, 206f, 154f, 34f, Label(what), "* (It came by sledge. It had the best seat.)");
			}
			Person(m, 'A', new DarkCast
			{
				Key = "Drifton", Kind = Drifton, When = "!beat:Drifton",
				Scenes = new[]
				{
					new DarkScene("* DRIFTON: I stood next to you and I only lost an eyebrow.", "* DRIFTON: I never liked that eyebrow...") { When = "spared:Drifton" },
					new DarkScene("* DRIFTON: Don't look straight at me. You've got warm eyes...", "* DRIFTON: I meet the sledges. Somebody ought to. My brother used to race them.", "* DRIFTON: He'd win, too. So out of breath you could see right through him...")
					{
						When = "!met:Drifton", Sets = "met:Drifton",
					},
					// He's got an umbrella, and it's between them. Once more, and it's at them
					new DarkScene("* (You go round the umbrella. So does the umbrella.)", "* DRIFTON: Stop orbiting me. Please. I'll throw something.", "* DRIFTON: I'll throw part of me...") { Fights = true, Sets = "touches+1" },
				},
			});
			return m;
		}

		/// <summary>A traffic light with no traffic: it goes green for somebody who waits.</summary>
		private sealed class RedLight : TileGadget
		{
			private const int Ticks = 200;
			private readonly Point stop;
			private int still;
			public RedLight(string key, Point stop) : base(key) => this.stop = stop;
			private static readonly RoomPiece red = Big("LightRed"), green = Big("LightGreen");
			public override void Enter() => still = 0;

			public override void Draw(int age)
			{
				var foot = new Vector2((stop.X + 0.4f) * T, stop.Y * T + 6f);
				(Solved ? green : red).Draw(foot, false);
			}

			public override void Update(Vector2 feet, bool walking, Way? held)
			{
				still = walking || held != null || Math.Abs(Under(feet).X - stop.X) > 3 ? 0 : still + 1;
				if (still >= Ticks)
					Solve();
			}

			public override IEnumerable<PuzzleStep> Solution()
			{
				yield return PuzzleStep.Walk(Middle(stop));
				yield return PuzzleStep.Wait(Ticks + 10);
			}
		}

		private static ChapterMap SledgeRun(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/sledges");
			// Downhill, in steps; how far each goes is up to the snow. The side stop is on one of them
			int a = 4 + dice.Next(2), b = a + 6 + dice.Next(2), light = b + 6 + dice.Next(2), side = dice.Chance(0.5f) ? a + 2 : b + 2;
			var plan = new Plan(light + 8, 15).Fill(1, 5, a, 2).Fill(a - 1, 5, 3, 5).Fill(a, 8, b - a, 2).Fill(b - 1, 8, 3, 5).Fill(b, 11, light + 7 - b, 2).Fill(0, 5, 1, 2, '1').Fill(light + 7, 11, 1, 2, '2').Fill(light + 1, 11, 1, 2, 'G');
			plan.Fill(side, side < b ? 6 : 9, 4, 2);
			var m = new ChapterMap("sledgerun", Outside(dark), plan.Rows) { Lively = true };
			m.Way('1', "landing").Way('2', "nearbank").Gate("solved:light", "* (It's red. You wait.)\n* (You're not sure why you're waiting.)");
			m.With(new RedLight("light", new Point(light - 1, 11)) { Done = new DarkScene("* (It goes green. You feel like you've earned it.)") });
			float x = (side + 2) * T, foot = (side < b ? 6 : 9) * T;
			m.Hang(Big("Tyre"), x, foot + 7f);
			Look(m, x, foot + 4f, 40f, dice.Pick(new[] { "* (A tyre. It says ONE PERSON. It says it three times.)", "* (A tyre for one. The other one's further off, they say.)", "* (It's for coming down the hill on. It would rather go round.)" }));
			m.Foes.AddRange(RoomFoes.Pick(r, "cold/sledges", 2, ObjectFamily.Door));
			return m;
		}

		/// <summary>Takes these off a pond: it isn't a square, it's a pond.</summary>
		private static List<Point> Shore(Plan plan, List<Point> ice, params (int x, int y)[] off)
		{
			foreach ((int x, int y) in off)
				plan.Set(x, y, '#');
			return ice.Where(p => !off.Contains((p.X, p.Y))).ToList();
		}

		/// <summary>Somebody out on the ice, where there's no letter left for a mark.</summary>
		private static void On(ChapterMap m, DarkCast who)
		{
			m.Cast.Add(who);
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(who.Box.X - 1f, who.Box.Y - 6f, who.Box.W + 2f, who.Box.H + 7f)) { Scenes = who.Scenes, Who = who, When = who.When });
		}

		private static ChapterMap NearBank(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/near");
			var plan = new Plan(25, 12).Fill(1, 6, 3, 2).Fill(3, 5, 3, 5).Fill(6, 4, 12, 7, 'y').Fill(18, 5, 3, 5).Fill(21, 6, 3, 2).Fill(0, 6, 1, 2, '2').Fill(24, 6, 1, 2, '3');
			// He's on the way, and there's no stopping without him
			var ice = Shore(plan, Spots(6, 4, 12, 7), (6, 4), (7, 4), (17, 4), (16, 4), (6, 10), (7, 10), (17, 10), (16, 10));
			Point him = new(dice.Between(11, 15), dice.Between(6, 8));
			plan.Set(him.X, him.Y, 'y');
			var m = new ChapterMap("nearbank", Outside(dark), plan.Rows);
			m.Way('2', "sledgerun").Way('3', "hub");
			var tagsby = new DarkCast
			{
				Key = "Tagsby", Kind = Tagsby, When = "!beat:Tagsby", Feet = ChapterMap.Middle(him) - new Vector2(0f, 5f),
				Scenes = new[]
				{
					new DarkScene("* TAGSBY: Did you know penguins huddle? Thousands of us. All touching.", "* TAGSBY: I looked it up. I'd forgotten my own FEET were cold.") { When = "spared:Tagsby" },
					new DarkScene("* TAGSBY: You're breathing on me. That COUNTS. That was TWO!") { When = "carded", Fights = true, Sets = "touches+1" },
					new DarkScene("* TAGSBY: Three feet EXACTLY. Have you had training?", "* TAGSBY: I'm not stuck. I'm STATIONED.") { When = "promised" },
					new DarkScene("* TAGSBY: Ninety-eight point SIX? You're not a visitor, you're a STOVE!", "* TAGSBY: This is your card. It says TOUCHES. It says {touches}.")
					{
						Ask = "* (Will you be touching anyone today?)", Yes = "Maybe", No = "No",
						IfYes = new DarkScene("* TAGSBY: There's no box for maybe. I'll put you down as a NO.") { Sets = "promised" },
						IfNo = new DarkScene("* TAGSBY: Lovely. Mind the ice. It minds YOU.") { Sets = "promised" },
					},
				},
			};
			On(m, tagsby);
			var pond = Pond.Make("near", m, dice, ice, new Point(18, 7), 5, 2, 4, him, tagsby);
			pond.Bumped = new[] { new DarkScene("* TAGSBY: That was one. That was a TOUCH. I'm giving you a card.") { When = "!carded&!beat:Tagsby", Sets = "carded&touches+1" }, new DarkScene("* TAGSBY: That was TWO. Two's a HABIT!") { When = "carded&!beat:Tagsby&!spared:Tagsby", Fights = true, Sets = "touches+1" } };
			pond.Tracks = dark;
			m.With(pond);
			m.Hang(Big("Shack"), 88f, 107f).Hang(Big("Boat"), 230f, 88f);
			Look(m, 90f, 104f, 40f, "* (THIN PATIENCE, says the sign. Somebody has corrected it to ICE.)");
			return m;
		}

		private static ChapterMap Hub(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/hub");
			// The pond's west side is sometimes the east side. It depends who you ask
			bool swap = dice.Chance(0.5f);
			int west = swap ? 16 : 4, tents = swap ? 4 : 16;
			var plan = new Plan(24, 15).Fill(3, 3, 16, 10).Fill(5, 5, 12, 6, '#').Fill(8, 9, 6, 1).Fill(1, 6, 2, 2).Fill(19, 6, 4, 2).Fill(west, 1, 2, 2).Fill(tents, 1, 2, 2).Fill(10, 13, 2, 1)
				.Fill(0, 6, 1, 2, '3').Fill(23, 6, 1, 2, '9').Fill(west, 0, 2, 1, '4').Fill(tents, 0, 2, 1, '6').Fill(10, 14, 2, 1, '8').Fill(20, 6, 1, 2, 'G');
			var m = new ChapterMap("hub", Outside(dark), plan.Rows);
			m.Way('3', "nearbank").Way('4', "west").Way('8', "west").Way('6', "tents").Way('9', "gap").Gate("solved:west", "* (EXPERIENCED SKATERS ONLY. THE JUDGES ARE ON THE WEST SIDE.)");
			// Hers, out in the middle. There's a light on
			m.Hang(Big("Cottage"), 220f, 196f);
			Light(m, 220f, 198f, 44f, 12f);
			Look(m, 220f, 98f, 160f, "* (An island, with a light on. There's no path to it.)", "* (There's a doormat, though.)");
			Look(m, 220f, 230f, 160f, "* (An island, with a light on. There's no path to it.)", "* (There's a doormat, though.)");
			// (On the inside of the path up, where there's floor)
			float Beside(int path) => (path > 10 ? path - 1.4f : path + 3.4f) * T;
			m.Hang(Big("Post" + (swap ? 0 : 1)), Beside(west), 70f).Hang(Big("Post" + (swap ? 1 : 0)), Beside(tents), 70f);
			Look(m, Beside(west), 64f, 20f, "* (WEST SIDE. SKATERS KEEP LEFT. EVERYONE ELSE KEEP GOING.)");
			Look(m, Beside(tents), 64f, 20f, "* (STAFF TENTS. KNOCK ON THE AIR.)");
			return m;
		}

		private static ChapterMap WestSide(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/west");
			var plan = new Plan(29, 14).Fill(4, 5, 2, 7).Fill(4, 12, 2, 1).Fill(4, 13, 2, 1, '4').Fill(6, 4, 15, 9, 'y').Fill(21, 6, 3, 4).Fill(24, 7, 4, 2).Fill(25, 7, 1, 2, 'G').Fill(28, 7, 1, 2, '8').Set(22, 6, 'E');
			var ice = Shore(plan, Spots(6, 4, 15, 9), (6, 4), (7, 4), (20, 4), (19, 4), (18, 4), (20, 5), (20, 12), (19, 12), (18, 12), (20, 11));
			var m = new ChapterMap("west", Outside(dark), plan.Rows);
			m.Way('4', "hub").Way('8', "hub").Gate("solved:west", "* (JUDGES' ENTRANCE. SKATERS COME IN THE OTHER WAY.)");
			Person(m, 'E', new DarkCast
			{
				Key = "Flinka", Kind = Flinka, When = "!beat:Flinka",
				Scenes = new[]
				{
					new DarkScene("* FLINKA: He asked for a hug, he asked, and I counted, one, two, three,", "* FLINKA: and I had a hat.") { When = "spared:Flinka&!hat", Sets = "hat" },
					Fluffy()[0],
					new DarkScene("* FLINKA: Don't stop near me, I mean do, I mean you can't, it's ice!", "* FLINKA: I skate because if I'm moving then nobody, then I can't, you know.")
					{
						Ask = "* (She's about to go round again.)", Yes = "Open arms", No = "Step aside",
						IfYes = new DarkScene("* FLINKA: What are you doing, no, I can't stop, I can't STOP is how it works!") { Fights = true, Sets = "touches+1" },
						IfNo = new DarkScene("* FLINKA: Thank you! See you in a minute!"),
					},
				},
			});
			var pond = Pond.Make("west", m, dice, ice, new Point(21, 8), 11, 4, 7);
			pond.Done = new DarkScene("* (The judges confer. A nine, a nine, and three feet.)", "* (That's a pass, apparently.)");
			pond.Tracks = dark;
			m.With(pond);
			m.Hang(Big("Judges"), 262f, 87f);
			Look(m, 262f, 92f, 120f, "* (Three judges. They've been here a while. They're still impartial.)");
			Look(m, 80f, 104f, 40f, "* (Somebody has skated the word SORRY. It goes on for a while.)", "* (SORRY SORRY SORRY SORRY, and then a fish.)");
			return m;
		}

		private static readonly (string name, int art)[] bits = { ("HAT", 0), ("COAL", 1), ("CARROT", 2), ("SCARF", 3), ("MITTENS", 4), ("BOOTS", 5) };

		private static ChapterMap PhotoCorner(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/photo");
			var plan = new Plan(20, 9).Fill(1, 6, 3, 2).Fill(3, 5, 12, 3).Fill(15, 6, 4, 2).Fill(0, 6, 1, 2, '8').Fill(16, 6, 1, 2, 'G').Fill(19, 6, 1, 2, '5').Set(3, 5, 'L').Set(3, 6, 'K').Set(2, 6, 'P');
			var m = new ChapterMap("photo", Outside(dark), plan.Rows);
			m.Way('8', "slope").Way('5', "machine").Gate("solved:photo", "* (Not without him.)");
			// Four things off the picture, from the feet up, and a fish
			var on = dice.Shuffle(Enumerable.Range(0, bits.Length)).Take(4).OrderByDescending(i => i).ToList();
			var stalls = dice.Shuffle(on.Append(6)).ToList();
			var at = stalls.Select((_, i) => new Point(5 + i * 2, 6)).ToArray();
			var pack = new OrderPuzzle("photo", at, on.Select(i => stalls.IndexOf(i)))
			{
				Done = new DarkScene("* (He looks just like the picture.)", "* LUMPKIN: Three, four! Four seconds! That's the longest hug I've ever had!", "* LUMPKIN: Who are you? Where is everybody? Why's it so tidy?"),
				Wrong = new[]
				{
					new DarkScene("* (Near enough. He sits up anyway.)", "* LUMPKIN: Something's on backwards! I like it! Who are you?") { When = "missed:photo>=4", Sets = "solved:photo" },
					new DarkScene("* (He has a fish for a nose now. He's trying to see it.)") { When = "missed:photo<=1" },
					new DarkScene("* (It all falls off. From the FEET UP, says a sign.)"),
				},
			};
			pack.DrawOne = (n, foot, lit) =>
			{
				Big("Bit" + stalls[n]).Draw(foot, false);
				if (lit)
					Big("MarkOn").Draw(foot + new Vector2(0f, 6f), false);
			};
			m.With(pack);
			// He's in his bucket by the stalls till he isn't
			m.With(new Prop("poured", Big("Sledge"), new Vector2(3.7f * T, 6f * T + 6f), "!solved:photo"));
			Person(m, 'K', new DarkCast
			{
				Key = "LumpkinPacked", Kind = Lumpkin, When = "solved:photo", Scenes = new[]
				{
					new DarkScene("* LUMPKIN: You're warm! I'm not supposed to stand next to warm.", "* LUMPKIN: I'm going to, though.") { When = "lump1" },
					new DarkScene("* LUMPKIN: Where is she? I was in the middle of something!", "* LUMPKIN: I bet she's worried. She worries. Come on!") { Sets = "lump1" },
				},
			});
			m.Hang(Big("OldPhoto"), 98f, 110f).Hang(Big("PhotoBoard"), 166f, 110f).Hang(Big("Portrait"), 246f, 111f);
			string list = string.Join(", ", on.AsEnumerable().Reverse().Select(i => bits[i].name));
			Look(m, 98f, 106f, 50f, $"* (The old picture, top to bottom: {list}.)", "* (Pack him from the FEET UP, it says underneath. He's only snow.)");
			Look(m, 166f, 106f, 40f, "* (HAVE YOUR PICTURE TAKEN WITH A FRIEND. FRIEND NOT SUPPLIED.)", "* (There's a hole for your face. The snowman's side hasn't got one.)");
			Look(m, 246f, 106f, 60f, "* (Under the sheet: somebody tall in white, hand in hand with somebody in pink.)", "* (It's dated the day before he melted.)");
			return m;
		}

		/// <summary>He's on a sledge now, and a sledge doesn't stop because somebody wants it to.</summary>
		private static ChapterMap Slope(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/slope");
			var (rows, start, mark) = Sledge.Draw(dice, () => new Plan(22, 13).Fill(3, 4, 15, 7).Fill(4, 1, 2, 3).Fill(4, 0, 2, 1, '7').Fill(18, 6, 3, 2).Fill(18, 6, 1, 2, 'G').Fill(21, 6, 1, 2, '8'), 4, 7);
			var m = new ChapterMap("slope", Outside(dark), rows);
			m.Way('7', "quiet").Way('8', "photo").Gate("solved:slope", "* (You could go on. He can't.)");
			m.With(new Sledge("slope", start, mark)
			{
				Done = new DarkScene("* (He fits through there exactly. Somebody's measured.)"),
				Said = new[]
				{
					new DarkScene("* (Slosh.)\n* (It sounded a bit like: again.)") { When = "!slosh1", Sets = "slosh1" },
					new DarkScene("* (Slosh.)\n* (That was definitely: again.)") { When = "slosh1&!slosh2", Sets = "slosh2" },
				},
			});
			var sledge = (Sledge)m.Gadgets[^1];
			sledge.Again = new[]
			{
				new DarkScene("* (Nobody could push him out of there.)", "* (He's back at the top. He looks like he walked.)") { When = "!again1", Sets = "again1" },
				new DarkScene("* (Back at the top. He's doing it on purpose.)") { When = "!again2", Sets = "again2" },
				new DarkScene("* (Back at the top.)"),
			};
			m.Hang(Big("Slopesign"), 250f, 81f);
			Look(m, 250f, 78f, 30f, "* (SLEDGES DON'T STOP. PLAN FOR THAT.)", "* (Underneath, smaller: HE KNOWS.)");
			return m;
		}

		/// <summary>The pond's own ending: he's been awake for all of it.</summary>
		private static ChapterMap Race()
		{
			const string Up = "spared:Keepsake", Down = "beat:Keepsake";
			return Ending("machine", Up, "solved:photo", Down, new()
			{
				["Keepsake"] = new[] { new DarkScene("* MISS KEEPSAKE: He's lost an arm twice since breakfast. We put it back.", "* MISS KEEPSAKE: You just put it back, dear. Did you know that?") },
				["Lumpkin"] = new[]
				{
					new DarkScene("* LUMPKIN: She's got wheels! Nobody ever told me she's got wheels!") { When = Up },
					new DarkScene("* LUMPKIN: She always hums. Even when she's asleep.", "* LUMPKIN: I'll wait. She's just slow."),
				},
				["Flinka"] = new[]
				{
					new DarkScene("* FLINKA: He remembers! He says four seconds, and that he won!") { When = Up },
					new DarkScene("* FLINKA: He keeps asking me why it's quiet, and I, and I can't."),
				},
				["Halfdan"] = new[]
				{
					new DarkScene("* HALFDAN: I'm the finish line! I've got experience!") { When = Up },
					new DarkScene("* HALFDAN: The lad asked if she won. I said yes."),
				},
				["Drifton"] = new[]
				{
					new DarkScene("* DRIFTON: He's still faster than me...", "* DRIFTON: Oh, that's good. That's really good.") { When = Up },
					new DarkScene("* DRIFTON: I told him to slow down. Then I thought, no...", "* DRIFTON: You run. I'll think of something to say to you."),
				},
				["Tagsby"] = new[]
				{
					new DarkScene("* TAGSBY: RETURNS: 1. ACTION: returned. I've filled it IN.") { When = Up },
					new DarkScene("* TAGSBY: The form's got one box. It says RETURNED.", "* TAGSBY: It hasn't got a box for THIS."),
				},
			},
				new DarkScene("* LUMPKIN: Three, two, one, go!", "* MISS KEEPSAKE: You went on two, dear.") { When = Up + "&!back1", Sets = "back1" },
				new DarkScene("* LUMPKIN: Again! You as well, warm one! From the top!") { When = Up + "&!back2", Sets = "back2" },
				new DarkScene("* LUMPKIN: Did we win? It's gone really quiet.") { When = Down + "&!back1", Sets = "back1" });
		}

		private static ChapterMap Tents(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/tents");
			int close = dice.Next(3);
			var plan = new Plan(21, 9).Fill(3, 5, 15, 2).Fill(8, 7, 2, 1).Fill(8, 8, 2, 1, '6').Set(17, 5, 'c').Set(3, 6, 'E');
			var m = new ChapterMap("tents", Outside(dark), plan.Rows);
			m.Way('6', "hub").Chests("coldtents");
			m.Hang(Big("Pine2"), 228f, 104f);
			for (int i = 0; i < 3; i++)
			{
				float x = 106f + i * 82f - (i == close ? 9f * Math.Sign(i - 0.5f) : 0f);
				m.Hang(Big("Tent" + i), x, 107f);
				Look(m, x, 106f, 40f, i == close ? "* (This one's standing a bit closer than the others. Nobody's in.)" : dice.Pick(new[] { "* (Three feet to the next one. There's a tape measure.)", "* (Somebody in there is snoring at arm's length.)", "* (A hot water bottle, full of ice.)" }));
			}
			Person(m, 'E', new DarkCast { Key = "DriftonTents", Kind = Drifton, When = "spared:Drifton", Facing = 1, Scenes = new[] { new DarkScene("* DRIFTON: That one's mine. It moved in the night. I didn't move it...", "* DRIFTON: I didn't move it back either.") } });
			return m;
		}

		private static ChapterMap Gap(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/gap");
			int row = dice.Between(8, 10);
			var plan = new Plan(27, 15).Fill(1, 9, 3, 2).Fill(3, 8, 3, 5).Fill(6, 7, 11, 7, 'y').Fill(17, row, 3, 2, 'y').Fill(20, 8, 3, 5).Fill(23, 9, 3, 2).Fill(0, 9, 1, 2, '9').Fill(26, 9, 1, 2, '6').Set(4, 8, 'S').Set(3, 10, 'P');
			var ice = Shore(plan, Spots(6, 7, 11, 7), (6, 7), (7, 7), (16, 7), (15, 7), (6, 13), (7, 13), (16, 13), (15, 13));
			var m = new ChapterMap("gap", Outside(dark), plan.Rows);
			m.Way('9', "hub").Way('6', "quiet");
			// What he came in. It's been here as long as he has
			m.Hang(Big("Ship"), 232f, 150f);
			Look(m, 232f, 152f, 180f, "* (A ship. Everyone else got off.)", "* (Five shields. One of them says: BACK IN A MINUTE.)");
			m.Say('S', "* (The ice hums a bit, if you listen.)\n* (You feel like holding on.)");
			// (What stops them from going round him is behind him)
			var him = new Point(18, row + 1);
			var halfdan = new DarkCast
			{
				Key = "Halfdan", Kind = Halfdan, When = "!beat:Halfdan&!spared:Halfdan", Feet = ChapterMap.Middle(him) - new Vector2(0f, 5f),
				Scenes = new[]
				{
					new DarkScene("* HALFDAN: Further back! Get a run at it!")
					{
						When = "met:Halfdan", Ask = "* (Or you could just lean on him.)", Yes = "Lean", No = "Run at it",
						IfYes = new DarkScene("* HALFDAN: IT'S COMING LOOSE! EVERYBODY DOWN!") { Fights = true },
					},
					new DarkScene("* HALFDAN: CHAAAAAAAAAAAAAA-"),
				},
			};
			On(m, halfdan);
			var pond = Pond.Make("gap", m, dice, ice.Concat(Spots(17, row, 3, 2)).ToList(), new Point(17, row + 1), 8, 3, 5, him, halfdan, leaves: true, always: new Point(18, row));
			pond.Bumped = new[]
			{
				new DarkScene("* HALFDAN: OOF.", "* HALFDAN: Again! That moved something!") { When = "!met:Halfdan", Sets = "met:Halfdan&touches+1" },
				new DarkScene("* HALFDAN: IT'S COMING LOOSE! EVERYBODY DOWN!") { When = "!beat:Halfdan&!spared:Halfdan", Fights = true },
			};
			pond.Tracks = dark;
			m.With(pond);
			return m;
		}

		/// <summary>
		/// A sheet of ice with blocks frozen into it, and sometimes somebody. Drawn lots for till it takes the right number of slides and
		/// there's nowhere on it one can't get off again.
		/// </summary>
		private sealed class Pond : SlickFloor
		{
			private readonly Point[] rocks;
			private readonly Point? him;
			private readonly DarkCast who;
			private readonly bool leaves;
			/// <summary>What happens when they slide into whoever's on it.</summary>
			public DarkScene[] Bumped = Array.Empty<DarkScene>();
			/// <summary>With the lights out, the ice shines where somebody has been.</summary>
			public bool Tracks;
			private readonly List<Vector2> been = new();

			private Pond(string key, IEnumerable<Point> ice, Point[] rocks, Point? him, DarkCast who, bool leaves) : base(key, ice)
			{
				(this.rocks, this.him, this.who, this.leaves) = (rocks, him, who, leaves);
				Bump = hit =>
				{
					if (hit == him && who?.Here == true && DarkStory.Pick(Bumped) is DarkScene s)
						DarkStory.Play(s, who);
				};
			}

			/// <param name="him">Somebody stands there. What's left of him is a block of ice, unless he <paramref name="leaves"/>.</param>
			public static Pond Make(string key, ChapterMap m, Dice dice, List<Point> ice, Point to, int count, int least, int most, Point? him = null, DarkCast who = null, bool leaves = false, Point? always = null)
			{
				var slick = ice.ToHashSet();
				var floor = Enumerable.Range(0, m.Height).SelectMany(y => Enumerable.Range(0, m.Width).Select(x => new Point(x, y))).Where(p => m.At(p.X, p.Y) is '.' or 'y' or 'P').ToHashSet();
				Point first = floor.Where(p => !slick.Contains(p)).OrderBy(p => p.X).First();
				// Rows that would take them straight over get something in the way
				var rows = floor.Where(p => !slick.Contains(p) && p.X < to.X && slick.Contains(p + new Point(1, 0))).Where(p =>
				{
					Point at = p + new Point(1, 0);
					while (slick.Contains(at))
						at.X++;
					return floor.Contains(at) || at.X > to.X;
				}).Select(p => p.Y).Where(y => him == null || leaves || him.Value.Y != y).ToList();
				Point[] best = null;
				int bestOff = int.MaxValue;
				for (int go = 0; go < 1500 && bestOff > 0; go++)
				{
					var spots = dice.Shuffle(ice.Where(p => p != him && p != to && p.X < to.X - 1));
					var stops = rows.Select(y => spots.First(p => p.Y == y)).ToList();
					if (always is Point one)
						stops.Add(one);
					var rocks = stops.Concat(spots.Where(p => !stops.Contains(p)).Take(count - stops.Count)).ToArray();
					var open = floor.Where(p => p != him && !rocks.Contains(p)).ToHashSet();
					if (Far(open, slick, first, to) is not int far)
						continue;
					// He has to be worth bumping into
					if (him != null && !leaves && Far(open.Append(him.Value).ToHashSet(), slick, first, to) is int without && without <= far)
						continue;
					int off = Math.Max(0, Math.Max(least - far, far - most));
					if (off < bestOff && All(open, slick, first).All(p => Far(open, slick, p, to) != null))
						(best, bestOff) = (rocks, off);
				}
				if (best == null)
					throw new InvalidOperationException($"{m.Name}: no way over the ice comes out");
				return new Pond(key, ice, best, him, who, leaves) { To = to };
			}

			private static IEnumerable<(Point at, int slides)> From(HashSet<Point> open, HashSet<Point> slick, Point p)
			{
				foreach (Way w in Ways)
				{
					Point d = Dir(w), at = p + d;
					if (!open.Contains(at))
						continue;
					bool slid = slick.Contains(at);
					while (slick.Contains(at) && open.Contains(at + d))
						at += d;
					yield return (at, slid ? 1 : 0);
				}
			}

			/// <summary>The fewest slides, or null.</summary>
			private static int? Far(HashSet<Point> open, HashSet<Point> slick, Point from, Point to)
			{
				var best = new Dictionary<Point, int> { [from] = 0 };
				var next = new PriorityQueue<Point, int>();
				next.Enqueue(from, 0);
				while (next.TryDequeue(out Point at, out int so))
				{
					if (at == to)
						return so;
					foreach ((Point p, int slides) in From(open, slick, at))
						if (!best.TryGetValue(p, out int was) || so + slides < was)
							next.Enqueue(p, best[p] = so + slides);
				}
				return null;
			}

			private static HashSet<Point> All(HashSet<Point> open, HashSet<Point> slick, Point from)
			{
				var seen = new HashSet<Point> { from };
				var next = new Queue<Point>(seen);
				while (next.TryDequeue(out Point at))
					foreach ((Point p, _) in From(open, slick, at))
						if (seen.Add(p))
							next.Enqueue(p);
				return seen;
			}

			private bool Block => him != null && !leaves && who?.Here != true;

			public override bool Blocks(RectangleF r) => !DarkStory.AllOpen && (rocks.Any(p => Square(p).Touches(r)) || Block && Square(him.Value).Touches(r));

			public override void Enter()
			{
				base.Enter();
				been.Clear();
			}

			public override void Update(Vector2 feet, bool walking, Way? held)
			{
				base.Update(feet, walking, held);
				if (Tracks && Room.At(Under(feet).X, Under(feet).Y) == 'y' && (been.Count == 0 || Vector2.Distance(been[^1], feet) > 5f) && been.Count < 600)
					been.Add(feet);
			}

			public override void Draw(int age)
			{
				foreach (Point p in Block ? rocks.Append(him.Value) : rocks)
				{
					var foot = new Vector2(p.X * T + 10f, p.Y * T + 18f);
					Map.Actors.Add((foot.Y, () => Big("Block" + (p.X + p.Y * 3) % 4).Draw(foot, false)));
				}
			}

			public override void DrawOver(Vector2 player, int age)
			{
				foreach (Vector2 p in been)
					DrDraw.Sb.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)p.X - 2, (int)p.Y - 2, 4, 2), new Color(143, 195, 230) * 0.6f);
			}

			public override bool Holds(ref Vector2 feet, Way? held)
			{
				bool stays = base.Holds(ref feet, held);
				// (Standing still on the ice is being held, too)
				if (stays && Under(feet) == To && Vector2.Distance(feet, Middle(To.Value)) < 1f && !Solved)
					Solve();
				return stays;
			}

			public override IEnumerable<PuzzleStep> Solution()
			{
				Point at = Under(DarkWorldSystem.Pos);
				foreach (Way w in Solve(at, To.Value) ?? new())
				{
					Point d = Dir(w), rest = at + d;
					bool Ice(Point p) => Room.At(p.X, p.Y) == 'y';
					if (!Ice(at) && !Ice(rest))
						yield return PuzzleStep.Line(Middle(rest));
					else
					{
						while (Ice(rest) && Bare(rest + d) && !Room.Blocked(Square(rest + d, 1f)))
							rest += d;
						for (int i = 0; i < 60 && Under(DarkWorldSystem.Pos) == at; i++)
							yield return PuzzleStep.Hold(w, 1);
						yield return PuzzleStep.Hold(w, 1);
						for (int i = 0; i < 400 && Vector2.Distance(DarkWorldSystem.Pos, Middle(rest)) > 0.6f; i++)
							yield return PuzzleStep.Wait(1);
					}
					at = rest;
				}
				yield return PuzzleStep.Wait(4);
			}

			public override IEnumerable<DarkScene> Scenes() => base.Scenes().Concat(Bumped);
		}
	}
}
