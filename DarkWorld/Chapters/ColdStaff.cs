using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// Cold Storage's third map, the Staff Side: where they all live, a door every few steps along one corridor, and one dial for
	/// the heating of all of it (the boiler room, the tea room, the laundry). What gets the player through is what the others can't
	/// stand, and at the end of it is somebody who can't stand up. Nothing in here is about the bucket.
	/// </summary>
	public sealed partial class ColdStorage
	{
		private static DarkMap[] StaffRooms(DarkRecipe r) => new DarkMap[]
		{
			Lockers(r), Corridor(r), Canteen(r), Boiler(r), Tea(r), Dormitory(r), Laundry(r), Kitchen(r), Medium(r),
		};

		private static ChapterMap Lockers(DarkRecipe r)
		{
			Dice dice = r.Dice("cold/lockers");
			var plan = new Plan(16, 9).Fill(3, 5, 9, 3).Fill(12, 6, 3, 2).Fill(15, 6, 1, 2, '1').Set(4, 7, 'P').Set(6, 5, 'E').Fill(5, 6, 1, 2, 'e');
			var m = new ChapterMap("lockers", Skin(false, ColdSkin.Wall.Staff, back: ColdSkin.Back.Tiles), plan.Rows) { LightSize = 0.5f, LightTint = new Color(196, 226, 255) };
			m.Way('1', "corridor");
			m.Hang(Big("Lockers"), 120f, 110f);
			Look(m, 86f, 106f, 36f, "* (Lockers. A name on each: COLD, COLDER, KEITH.)", "* (Your card's in the slot already. TOUCHES: {touches}.)");
			var mine = Share(r, 0, 2);
			if (mine.Count > 0)
			{
				var (what, art) = dice.Pick(mine);
				Adrift(m, art, 208f, 111f);
				Look(m, 208f, 106f, 30f, Label(what));
			}
			Look(m, 158f, 106f, 20f, dice.Pick(new[] { "* (Mittens on strings. The strings are three feet long.)", "* (Somebody's lunch. It's a smaller lunch, frozen.)", "* (A photo of a beach, turned to the wall.)" }));
			m.Step('e', null, new DarkScene("* (One of the lockers is breathing.)", "* FLINKA: Occupied! It's occupied! I'm fine!") { When = "!heat&!breath&!beat:Flinka", Sets = "breath" });
			Person(m, 'E', new DarkCast
			{
				Key = "Flinka", Kind = Flinka, When = "!beat:Flinka&!heat|spared:Flinka",
				Scenes = new[]
				{
					new DarkScene("* FLINKA: I squeezed him because he looked cold, and he's a snowman!", "* FLINKA: He's meant to look cold!", "* FLINKA: So now I point. Pointing's all anybody does here.") { When = "spared:Flinka&!squeezed", Sets = "squeezed" },
					Fluffy()[0],
					new DarkScene("* FLINKA: It's cosy, it touches you on four sides, it doesn't mind, it's a locker.")
					{
						Ask = "* (Shut the door again?)", Yes = "Leave it", No = "Gently",
						IfYes = new DarkScene("* FLINKA: Leave it, yes, no, a bit, a crack. Is it cold out there? It's not cold in here."),
						IfNo = new DarkScene("* FLINKA: Oh, that's, yes. That's the good stuff."),
					},
				},
			});
			return m;
		}

		private static ChapterMap Corridor(DarkRecipe r)
		{
			Dice dice = r.Dice("cold/corridor");
			// The doors: canteen and boiler room this side of the ice, tea on the other
			bool swap = dice.Chance(0.5f);
			int first = 3 + dice.Next(2), second = first + 5 + dice.Next(2), ice = second + 5, tea = ice + 5, end = tea + 4;
			var plan = new Plan(end + 5, 10).Fill(1, 5, end + 3, 3).Fill(first, 4, 2, 1).Fill(second, 4, 2, 1).Fill(tea, 4, 2, 1)
				.Fill(first, 3, 2, 1, swap ? '3' : '2').Fill(second, 3, 2, 1, swap ? '2' : '3').Fill(tea, 3, 2, 1, '4')
				.Fill(ice, 5, 1, 3, 'w').Fill(end, 5, 1, 3, 'G').Fill(0, 5, 1, 3, '1').Fill(end + 4, 5, 1, 3, '5').Set(ice - 1, 5, 'E').Fill(ice - 3, 5, 1, 3, 'z');
			var m = new ChapterMap("corridor", Skin(false, ColdSkin.Wall.Staff, back: ColdSkin.Back.Boards), plan.Rows) { Lively = true };
			m.Way('1', "lockers").Way('2', "canteen").Way('3', "boiler").Way('4', "tea").Way('5', "laundry").Gate("solved:tea", "* (LAUNDRY. STAFF WHO HAVE HAD THEIR TEA ONLY.)");
			m.With(new HeatPuzzle("corridor", new Point(ice + 2, 6)) { Needs = HeatPuzzle.Heat });
			// It's a small locker, and she's a large warm animal: with the heating on she's out here
			var hot = new DarkCast
			{
				Key = "Flinka", Kind = Flinka, When = "heat&!beat:Flinka&!spared:Flinka", Scenes = new[]
				{
					new DarkScene("* FLINKA: Don't come any closer, I'm boiling, I'm going to hug something!") { Fights = true, Sets = "touches+1" },
				},
			};
			Person(m, 'E', hot);
			m.Step('z', hot, new DarkScene("* FLINKA: It's warm! It's never warm! It's like being hugged by a whole building!", "* FLINKA: I had to come out, mind out, I can't, I've got my arms out!") { When = "heat&!steam&!beat:Flinka&!spared:Flinka", Sets = "steam&touches+1", Fights = true });
			foreach ((int at, int which) in new[] { (first, swap ? 1 : 0), (second, swap ? 0 : 1), (tea, 2) })
				m.Hang(Big("Frame" + which), (at + 1) * T, 105f);
			string knock = "* (KNOCK, says the door. It says it on the inside, too.)";
			Look(m, (first + 2.8f) * T, 104f, 16f, new DarkScene("* (It's been propped open. With a hat.)") { When = "spared:Flinka" }, new DarkScene(knock));
			Look(m, (second + 2.8f) * T, 104f, 16f, new DarkScene("* (It's been propped open. With an umbrella.)") { When = "spared:Drifton" }, new DarkScene(knock));
			Look(m, (tea + 2.8f) * T, 104f, 16f, new DarkScene("* (It's been propped open. With a clipboard.)") { When = "spared:Tagsby" }, new DarkScene(knock));
			// A thing of theirs, in a glass case
			var mine = Share(r, 1, 2);
			if (mine.Count > 0)
			{
				var (what, art) = dice.Pick(mine);
				float x = (ice + 2.2f) * T;
				string name = what.Label.ToUpperInvariant();
				Adrift(m, art, x, 111f);
				Look(m, x, 104f, 30f, $"* (LOST PROPERTY. ONE {(name.Length is > 0 and <= 20 ? name : "THING")}. OWNER: WARM.)", "* (It's yours. It's locked.)");
			}
			m.Foes.AddRange(RoomFoes.Pick(r, "cold/corridor", 1, ObjectFamily.Door));
			return m;
		}

		private static ChapterMap Canteen(DarkRecipe r)
		{
			Dice dice = r.Dice("cold/canteen");
			var plan = new Plan(16, 11).Fill(3, 5, 10, 4).Fill(4, 9, 2, 1).Fill(4, 10, 2, 1, '2').Set(12, 6, 'E');
			var m = new ChapterMap("canteen", Skin(false, ColdSkin.Wall.Staff, back: ColdSkin.Back.Tiles), plan.Rows);
			m.Way('2', "corridor");
			m.Stand(Big("Table", 88, 14), 168f, 154f, true, "* (A table twenty feet long, and one salt cellar.)", "* (You slide the salt along. It stops halfway.)");
			m.Hang(Big("Hatch"), 152f, 111f);
			Look(m, 152f, 106f, 90f, $"* (TODAY: ICE.)\n* (TOMORROW: {dice.Pick(new[] { "SOUP", "TOAST", "SOMETHING HOT", "PIE" })}.)", "* (TOMORROW has been crossed out for some time.)");
			var seat = new DarkScene("* DRIFTON: Oh. You're sitting. You're... that's very next to me.", "* DRIFTON: I've got snowballs. I'm mostly snowballs...") { Fights = true, Sets = "touches+1" };
			Person(m, 'E', new DarkCast
			{
				Key = "Drifton", Kind = Drifton, When = "!beat:Drifton",
				Scenes = new[]
				{
					new DarkScene("* DRIFTON: I sat next to someone. It was the end seat. But still...") { When = "spared:Drifton" },
					new DarkScene("* DRIFTON: Is it me? It's me, isn't it. I used to reach the table...") { When = "heat&heats>=3" },
					new DarkScene("* DRIFTON: Has it gone warm? Don't look under my chair...") { When = "heat" },
					new DarkScene("* DRIFTON: Could you pass the salt. No, don't pass it... slide it.", "* (It stops halfway. So does the conversation.)", "* (The chair next to him is free. They're all free.)") { When = "!salt", Sets = "salt" },
					new DarkScene("* (You sit down next to him.)") { Then = seat },
				},
			});
			m.Hang(Big("Stool"), 231f, 170f);
			// Nobody asks. There's a chair, and there's sitting on it
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(216f, 156f, 30f, 14f)) { When = "!beat:Drifton&!spared:Drifton", Scenes = new[] { new DarkScene("* (You sit down.)") { Then = seat } } });
			return m;
		}

		private static ChapterMap Boiler(DarkRecipe r)
		{
			Dice dice = r.Dice("cold/boiler");
			// Over the ice to the dial, and then the ice is a pond, and the way back is where the wall was. Which is which is up to the dice
			bool turned = dice.Chance(0.5f);
			int wide = 4 + dice.Next(3), right = 8 + wide, wet = turned ? 8 : 5, dry = turned ? 5 : 8, wall = 8 + dice.Next(wide);
			var plan = new Plan(right + 9, 12).Fill(3, 5, 5, 5).Fill(right, 5, 8, 5).Fill(8, wet, wide, 2, 'y').Fill(8, dry, wide, 2).Fill(wall, dry, 1, 2, 'w')
				.Fill(4, 10, 2, 1).Fill(4, 11, 2, 1, '3').Set(right + 7, 9, 'c').Set(right + 5, 7, 'A');
			var m = new ChapterMap("boiler", Skin(false, ColdSkin.Wall.Staff, back: ColdSkin.Back.Bricks), plan.Rows);
			m.Way('3', "corridor").Chests("coldboiler");
			m.Hang(Big("Boiler"), (right + 4.6f) * T, 109f);
			Look(m, (right + 4.6f) * T, 106f, 60f,
				new DarkScene("* (The boiler. It's going like a train.)") { When = "heat" },
				new DarkScene("* (The boiler. It hasn't been on for years. There's a deckchair-shaped mark by it.)"));
			m.With(new HeatPuzzle("boiler", new Point(4, 8), new Point(right + 1, 5))
			{
				Warm = true,
				Turned = new[]
				{
					new DarkScene("* (Something under the floor goes THUNK.)", "* (You're warm. That's nice.)\n* (Down the corridor somebody says: oh no.)") { When = "heat&!thunk", Sets = "thunk" },
				},
			});
			Person(m, 'A', new DarkCast
			{
				Key = "Tagsby", Kind = Tagsby, When = "!beat:Tagsby", Facing = -1,
				Scenes = new[]
				{
					new DarkScene("* TAGSBY: You can stand there. A bit nearer. For the READING.") { When = "spared:Tagsby" },
					new DarkScene("* TAGSBY: WHO put that on? It's against every RULE there is!", "* TAGSBY: ...Five more minutes. Then I'm very ANGRY.") { When = "heat" },
					// (Nobody asks: he's been seen, and that's that)
					new DarkScene("* TAGSBY: This is an INSPECTION. That's an inspection chair.", "* TAGSBY: I'm checking that it's cold. I've been checking since LUNCH.", "* TAGSBY: Stop LOOKING at my flippers!") { When = "inspected", Fights = true, Sets = "touches+1" },
					new DarkScene("* TAGSBY: This is an INSPECTION. Move along.", "* (He's holding his flippers up to the boiler. The boiler's off.)") { Sets = "inspected" },
				},
			});
			return m;
		}

		/// <summary>A plan with a heated floor in it, its first place's corner on a tile.</summary>
		private static Plan Heated(Plan plan, HeatFloor f, int x, int y)
		{
			foreach (var t in f.Tiles())
				plan.Fill(x + t.x, y + t.y, t.w, t.h, t.c);
			return plan;
		}

		private static Point[] DialsOf(HeatFloor f, int x, int y) => f.Dials.Select(d => HeatFloor.Dial(d) + new Point(x, y)).ToArray();

		private static ChapterMap Tea(DarkRecipe r)
		{
			Dice dice = r.Dice("cold/tea");
			// In at the bottom, tea at the top
			var f = HeatFloor.Make("tea", dice, 3, new Point(0, 1), new Point(2, 0), false, 2, 1, 2);
			var plan = Heated(new Plan(22, 12), f, 3, 5).Fill(4, 10, 2, 1).Fill(4, 11, 2, 1, '4').Fill(19, 5, 2, 2).Fill(21, 5, 1, 2, '8');
			var m = new ChapterMap("tea", Skin(false, ColdSkin.Wall.Staff, back: ColdSkin.Back.Boards), plan.Rows);
			m.Way('4', "corridor").Way('8', "dormitory");
			m.Hang(Big("Teapot"), 340f, 109f);
			Look(m, 340f, 104f, 70f,
				new DarkScene("* (It's hot! It's actual tea!)", "* (Nobody who works here can drink it.)") { When = "heat" },
				new DarkScene("* (TEA AT FOUR, says a note. There's no clock.)", "* (You hold the cup till it's only cold, and drink it.)"));
			m.With(new HeatPuzzle("tea", new Point(16, 6), DialsOf(f, 3, 5))
			{
				Done = new DarkScene("* (You've had your tea.)\n* (Somewhere a door unlocks, out of respect.)"),
				Turned = new[]
				{
					new DarkScene("* (All over the building people sit down again.)") { When = "!heat&!sat", Sets = "sat" },
				},
			});
			return m;
		}

		private static ChapterMap Dormitory(DarkRecipe r)
		{
			Dice dice = r.Dice("cold/beds");
			var plan = new Plan(18, 10).Fill(1, 6, 2, 3).Fill(3, 5, 12, 4).Fill(0, 6, 1, 3, '8').Set(9, 7, 'S').Set(12, 8, 'E');
			var m = new ChapterMap("dormitory", Skin(false, ColdSkin.Wall.Staff, back: ColdSkin.Back.Boards), plan.Rows);
			m.Way('8', "tea");
			m.Stand(Big("Bunk0", 45, 30), 92f, 134f, true, "", "").Stand(Big("Bunk1", 45, 30), 268f, 134f, true, "", "").Hang(Big("Bunk2"), 176f, 110f);
			m.Hang(Big("Moon"), 222f, 76f);
			Light(m, 216f, 128f, 36f, 13f);
			m.Say('S', "* (It's quiet. Somebody has folded their blanket.)\n* (You feel like holding on.)");
			Look(m, 176f, 106f, 50f, "* (Scratches on the floor. The beds have been moved.)", "* (All of them, the same night.)");
			Look(m, 92f, 134f, 36f, dice.Pick(new[] { "* (Made very neatly. The pillow has a pillow.)", "* (There's a sleep mask on the pillow.)", "* (A bedtime book: THERMOMETERS OF THE WORLD.)" }));
			Person(m, 'E', new DarkCast { Key = "FlinkaBeds", Kind = Flinka, When = "spared:Flinka", Scenes = new[] { new DarkScene("* FLINKA: They used to be in a row, all in a row, and it was so warm.", "* FLINKA: I mean cold. I mean it was nice.") } });
			return m;
		}

		private static ChapterMap Laundry(DarkRecipe r)
		{
			Dice dice = r.Dice("cold/laundry");
			// He's in the way out, and he only comes loose with the heating on
			var f = HeatFloor.Make("laundry", dice, 4, new Point(0, 0), new Point(3, 1), true, 3, 2, 4);
			var plan = Heated(new Plan(31, 12), f, 3, 5).Fill(0, 5, 1, 2, '5').Fill(1, 5, 2, 2).Fill(25, 8, 5, 2).Fill(27, 8, 1, 2, 'G').Fill(30, 8, 1, 2, '6').Set(25, 8, 'H');
			var m = new ChapterMap("laundry", Skin(false, ColdSkin.Wall.Staff, back: ColdSkin.Back.Tiles), plan.Rows) { Lively = true };
			m.Way('5', "corridor").Way('6', "machine").Gate("beat:Halfdan|spared:Halfdan", "* (Frozen shut, round somebody.)");
			m.Hang(Big("Dryer"), 128f, 106f).Hang(Big("Washing"), 330f, 104f);
			Look(m, 330f, 102f, 40f, "* (Everybody's washing, pegged three feet apart where there was room.)", "* (Two of the socks are touching. Nobody has reported it.)");
			Look(m, 128f, 104f, 30f, "* (A dryer. It's the only one that works, so it's out of bounds.)");
			Person(m, 'H', new DarkCast
			{
				Key = "Halfdan", Kind = Halfdan, When = "!beat:Halfdan&!spared:Halfdan",
				Scenes = new[]
				{
					new DarkScene("* HALFDAN: Is that the heating? Oh, that's nice. That's very nice.", "* HALFDAN: THERE IT GOES! EVERYBODY DOWN!") { When = "heat", Fights = true },
					new DarkScene("* HALFDAN: You're as bad as the wall. Come back when it's summer.") { When = "met:Halfdan" },
					new DarkScene("* HALFDAN: CHAAAAAAAAAAAAAA-", "* HALFDAN: They put me in here to dry. It's the freezer.") { Sets = "met:Halfdan" },
				},
			});
			m.With(new HeatPuzzle("laundry", new Point(23, 9), DialsOf(f, 3, 5)) { Warm = true });
			m.Foes.AddRange(RoomFoes.Pick(r, "cold/laundry", 1, ObjectFamily.Door));
			return m;
		}

		/// <summary>
		/// Hers. With the heating on she's on the floor, the door's open, and nobody has to do anything. There's a dial.
		/// </summary>
		private static ChapterMap Kitchen(DarkRecipe r)
		{
			var plan = new Plan(27, 11).Fill(1, 7, 6, 2).Fill(6, 6, 15, 4).Fill(21, 7, 5, 2).Fill(0, 7, 1, 2, '6').Fill(26, 7, 1, 2, '9').Fill(22, 7, 1, 2, 'G').Fill(24, 7, 1, 2, 'q').Fill(9, 6, 1, 4, 'k')
				.Fill(12, 7, 7, 2, 'y').Set(15, 8, 'y');
			var m = new ChapterMap("machine", Skin(false, ColdSkin.Wall.Works, back: ColdSkin.Back.Plates), plan.Rows);
			m.Way('6', "laundry").Way('9', "fountain").Gate(BossDone + "|heat", "* (Frozen shut. The hum gets louder when you touch it.)");
			m.Hang(Big("Works"), 350f, 130f);
			Look(m, 350f, 124f, 40f, new DarkScene("* (Water comes down the chute. It used to be ice.)") { When = "heat" }, new DarkScene("* (Fresh ice. One block a minute. Clunk.)"));
			var handle = new DarkScene("* MISS KEEPSAKE: No handle, no heating. Nobody gets warm, and nobody gets smaller.", "* MISS KEEPSAKE: You're holding on to it, dear. Let go.") { Fights = true };
			var her = new DarkCast
			{
				Key = "Keepsake", Kind = KeepsakeStaff, When = "!beat:Keepsake&!spared:Keepsake",
				Scenes = new[]
				{
					new DarkScene("* MISS KEEPSAKE: Go on, dear. It's open.", "* (There's more of her on the floor than there was.)") { When = "heat" },
					new DarkScene("* MISS KEEPSAKE: The handle, dear.") { Fights = true },
				},
			};
			// (In the wet, where there's no letter left for a mark)
			her.Feet = new Vector2(15.5f * T, 8f * T + 14f);
			On(m, her);
			m.Step('k', her,
				new DarkScene("* MISS KEEPSAKE: Mind the wet, dear.", "* MISS KEEPSAKE: I'd get up, only I'm not sure which bit to start with.", "* MISS KEEPSAKE: The door's open. It doesn't freeze shut when it's nice out.") { When = "heat&!met:Keepsake&!beat:Keepsake&!spared:Keepsake", Sets = "met:Keepsake" },
				new DarkScene("* MISS KEEPSAKE: Somebody's had the heating on. I've lost a corner.", "* MISS KEEPSAKE: And then somebody turned it off again. Was that you?", "* MISS KEEPSAKE: I'll have the handle off that dial now.") { When = "!heat&!met:Keepsake&!beat:Keepsake&!spared:Keepsake", Sets = "met:Keepsake&told", Then = handle });
			// With the heating on there's less of her above the floor
			m.With(new Prop("sunk", Big("Sunk"), new Vector2(15.5f * T, 8f * T + 15f), "heat&!beat:Keepsake&!spared:Keepsake"));
			m.With(new HeatPuzzle("kitchen", null, new Point(7, 6))
			{
				Shallow = true, TurnedBy = her,
				Turned = new[]
				{
					new DarkScene("* (Clunk. A while later, so does she.)", "* MISS KEEPSAKE: That's better. Thank you, dear.", "* MISS KEEPSAKE: You could have just gone by.", "* MISS KEEPSAKE: I'll have the handle off that dial now.") { When = "!heat&!told&!beat:Keepsake&!spared:Keepsake", Sets = "told&met:Keepsake&!past", Then = handle },
					new DarkScene("* MISS KEEPSAKE: The handle, dear.") { When = "!heat&!beat:Keepsake&!spared:Keepsake", Sets = "!past", Fights = true },
				},
			});
			m.Step('q', null, new DarkScene("* MISS KEEPSAKE: Goodbye, dear. Do shut the door, there's a draught.") { When = "heat&!past&!beat:Keepsake&!spared:Keepsake", Sets = "past" });
			return m;
		}

		/// <summary>The fountain, for a building that's found out what the third mark on the dial is for. Or hasn't.</summary>
		private static ChapterMap Medium(DarkRecipe r)
		{
			const string Up = "spared:Keepsake", Past = "past&!spared:Keepsake&!beat:Keepsake";
			return Ending("machine", Up, "past|beat:Keepsake", new()
			{
				["Keepsake"] = new[] { new DarkScene("* MISS KEEPSAKE: It has a middle, dear. It's always had a middle.", "* MISS KEEPSAKE: I never turned it slowly enough to find out.") },
				["Flinka"] = new[]
				{
					new DarkScene("* FLINKA: I sat next to somebody for a whole minute and nobody went anywhere!") { When = Up },
					new DarkScene("* FLINKA: It's lovely, it's so warm, it's, where's everybody going?") { When = Past },
					new DarkScene("* FLINKA: Is it on? Is it off? Who does the dial now, who does it?"),
				},
				["Halfdan"] = new[]
				{
					new DarkScene("* HALFDAN: Warm on the left, cold on the right. I've turned round twice.") { When = Up },
					new DarkScene("* HALFDAN: I can feel my feet!", "* HALFDAN: ...Why is nobody else pleased?") { When = Past },
					new DarkScene("* HALFDAN: Nobody's told me to shut the door. I've been standing here waiting."),
				},
				["Drifton"] = new[]
				{
					new DarkScene("* DRIFTON: I'm only dripping a bit. It's sort of...", "* DRIFTON: Company.") { When = Up },
					new DarkScene("* DRIFTON: I'm mostly umbrella now. Don't mind me...") { When = Past },
					new DarkScene("* DRIFTON: She used to turn it down before I'd even noticed..."),
				},
				["Tagsby"] = new[]
				{
					new DarkScene("* TAGSBY: It SAYS medium. On the dial. Nobody ever ASKED me what it says.") { When = Up },
					new DarkScene("* TAGSBY: Ninety-eight point six. EVERYBODY. That's not a PASS.") { When = Past },
					new DarkScene("* TAGSBY: I'll do the dial. I'll DO it. ...Which way is it?"),
				},
			},
				new DarkScene("* MISS KEEPSAKE: Come in, dear. It's cold by the wall and warm by the light.", "* MISS KEEPSAKE: Stand where you like.") { When = Up + "&!back1", Sets = "back1" },
				new DarkScene("* DRIFTON: Is anyone sitting there?", "* FLINKA: No! Yes! I mean sit, sit down!") { When = Up + "&spared:Drifton&spared:Flinka&!back2", Sets = "back2" },
				new DarkScene("* (You can still hear her dripping.)") { When = Past + "&!back1", Sets = "back1" },
				new DarkScene("* (It isn't warm and it isn't cold. Nobody's doing it.)") { When = "beat:Keepsake&!back1", Sets = "back1" });
		}
	}
}
