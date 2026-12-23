using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// Cold Storage's third map, the Staff Side: where they all live, a door every few steps along one corridor. Being warm or cold
	/// leads it (the corridor, the boiler room, the laundry); there's one queue, for tea.
	/// </summary>
	public sealed partial class ColdStorage
	{
		private static DarkMap[] StaffRooms(DarkRecipe r, bool dark) => new DarkMap[]
		{
			Lockers(r, dark), Corridor(r, dark), Canteen(r, dark), Boiler(r, dark), Tea(r, dark), Dormitory(r, dark), Laundry(r, dark),
			Quiet(dark, "laundry", "machine", "* TAGSBY: Through HERS. There's no other way, I've measured."),
			Machine(r, dark, '7', "quiet", 5, "* MISS KEEPSAKE: You've been in all the rooms, dear. I heard the doors."), Fountain(r, dark),
		};

		private static ChapterMap Lockers(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/lockers");
			var plan = new Plan(16, 9).Fill(3, 5, 9, 3).Fill(12, 6, 3, 2).Fill(15, 6, 1, 2, '1').Set(4, 7, 'P').Set(6, 5, 'E').Fill(5, 6, 1, 2, 'e');
			var m = new ChapterMap("lockers", Skin(dark, ColdSkin.Wall.Staff, back: ColdSkin.Back.Tiles), plan.Rows) { LightSize = 0.5f, LightTint = new Color(196, 226, 255) };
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
			m.Step('e', null, new DarkScene("* (One of the lockers is breathing.)", "* FLINKA: Occupied! It's occupied! I'm fine!") { When = "!breath&!beat:Flinka", Sets = "breath" });
			Person(m, 'E', new DarkCast
			{
				Key = "Flinka", Kind = Flinka, When = "!beat:Flinka",
				Scenes = new[]
				{
					new DarkScene("* FLINKA: I squeezed him because he looked cold, and he's a snowman!", "* FLINKA: He's meant to look cold!", "* FLINKA: So now I point. Pointing's all anybody does here.") { When = "spared:Flinka&!squeezed", Sets = "squeezed" },
					Fluffy()[0],
					new DarkScene("* FLINKA: It's cosy, it touches you on four sides, it doesn't mind, it's a locker.")
					{
						Ask = "* (Shut the door again?)", Yes = "Leave it", No = "Gently",
						IfYes = new DarkScene("* FLINKA: You're looking at me. You're warm. You're looking at me WARMLY!") { Fights = true, Sets = "touches+1" },
						IfNo = new DarkScene("* FLINKA: Oh, that's, yes. That's the good stuff."),
					},
				},
			});
			return m;
		}

		private static ChapterMap Corridor(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/corridor");
			// The doors: canteen and boiler room this side of the ice, tea on the other
			bool swap = dice.Chance(0.5f);
			int first = 4 + dice.Next(2), second = first + 6 + dice.Next(2), ice = second + 7 + dice.Next(2), tea = ice + 5 + dice.Next(3), end = tea + 4;
			bool high = dice.Chance(0.5f);
			var plan = new Plan(end + 5, 10).Fill(1, 5, end + 3, 3).Fill(first, 4, 2, 1).Fill(second, 4, 2, 1).Fill(tea, 4, 2, 1)
				.Fill(first, 3, 2, 1, swap ? '3' : '2').Fill(second, 3, 2, 1, swap ? '2' : '3').Fill(tea, 3, 2, 1, '4')
				.Fill(ice - 4, high ? 5 : 6, 2, 2, 'n').Fill(ice, 5, 1, 3, 'w').Fill(second - 3, 7, 2, 1, 'h').Fill(end, 5, 1, 3, 'G').Fill(0, 5, 1, 3, '1').Fill(end + 4, 5, 1, 3, '5');
			var m = new ChapterMap("corridor", Skin(dark, ColdSkin.Wall.Staff, back: ColdSkin.Back.Boards), plan.Rows) { Lively = true };
			m.Way('1', "lockers").Way('2', "canteen").Way('3', "boiler").Way('4', "tea").Way('5', "laundry").Gate("solved:tea", "* (LAUNDRY. STAFF WHO HAVE HAD THEIR TEA ONLY.)");
			m.With(new WarmthPuzzle("corridor", new Point(ice + 2, 6)) { Chilled = new DarkScene("* (There's a draught. You've gone a bit blue.)"), Warmed = new DarkScene("* (A warm patch, by a pipe. Ninety-eight point six again.)") });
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

		private static ChapterMap Canteen(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/canteen");
			var plan = new Plan(16, 11).Fill(3, 5, 10, 4).Fill(4, 9, 2, 1).Fill(4, 10, 2, 1, '2').Set(12, 6, 'E').Set(3, 5, 'A');
			var m = new ChapterMap("canteen", Skin(dark, ColdSkin.Wall.Staff, back: ColdSkin.Back.Tiles), plan.Rows);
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
					new DarkScene(dark ? "* DRIFTON: Nobody light a candle. Please. We'll all just sit here..." : "* DRIFTON: Could you pass the salt. No, don't pass it... slide it.")
					{
						Ask = "* (The chair next to him is free. They're all free.)", Yes = "Sit there", No = "Slide it", IfYes = seat,
						IfNo = new DarkScene("* (It stops halfway. So does the conversation.)"),
					},
				},
			});
			// The one day they're all in the one room
			if (dark)
				Person(m, 'A', new DarkCast { Key = "TagsbyCanteen", Kind = Tagsby, When = "spared:Tagsby", Facing = 1, Scenes = new[] { new DarkScene("* TAGSBY: Everyone's in ONE room. I've measured. It's just about legal.") } });
			return m;
		}

		private static ChapterMap Boiler(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/boiler");
			// Cold to get over the ice, warm again to get through the wall behind it
			int wind = 6 + dice.Next(2), ice = wind + 3 + dice.Next(2), wide = 3 + dice.Next(3), hot = ice + wide + 1, wall = hot + 3;
			var plan = new Plan(wall + 6, 10).Fill(3, 5, wall + 2, 3).Fill(4, 8, 2, 1).Fill(4, 9, 2, 1, '3').Fill(wind, 5, 2, 2, 'n').Fill(ice, 5, wide, 3, 'y').Fill(hot, dice.Chance(0.5f) ? 5 : 6, 2, 2, 'h')
				.Fill(wall, 5, 1, 3, 'w').Set(wall + 3, 5, 'c').Set(3, 5, 'A');
			var m = new ChapterMap("boiler", Skin(dark, ColdSkin.Wall.Staff, back: ColdSkin.Back.Bricks), plan.Rows);
			m.Way('3', "corridor").Chests("coldboiler");
			m.Hang(Big("Boiler"), hot * T - 2f, 109f);
			Look(m, hot * T, 106f, 60f, "* (The boiler. It hasn't been on for years. Its back's still warm.)", "* (Somebody has left a cushion here.)");
			m.With(new Fan("fan3", (wind + 1) * T, 103f, !dark));
			m.With(new WarmthPuzzle("boiler", new Point(wall + 2, 6)) { Warm = true, Chilled = Chill(dark), Warmed = new DarkScene("* (Ninety-eight point six again.)"), Wrong = Cracked("boiler") });
			Person(m, 'A', new DarkCast
			{
				Key = "Tagsby", Kind = Tagsby, When = dark ? "!beat:Tagsby&!spared:Tagsby" : "!beat:Tagsby", Facing = 1,
				Scenes = new[]
				{
					new DarkScene("* TAGSBY: You can stand there. A bit nearer. For the READING.") { When = "spared:Tagsby" },
					new DarkScene("* TAGSBY: Lovely and COLD. That's a pass. I'll put you down as furniture.") { When = "cold" },
					new DarkScene("* TAGSBY: This is an INSPECTION. That's an inspection chair.", "* TAGSBY: I'm checking that it's cold. I've been checking since LUNCH.")
					{
						Ask = "* (He's holding his flippers up to the boiler.)", Yes = "Say so", No = "Say nothing",
						IfYes = new DarkScene("* TAGSBY: WARM? Me? You're the warm one! Stand STILL!") { Fights = true, Sets = "touches+1" },
						IfNo = new DarkScene("* TAGSBY: Good. Nothing to see. It's a very COLD boiler."),
					},
				},
			});
			return m;
		}

		private static ChapterMap Tea(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/tea");
			int row = 6 + dice.Next(2), first = 4 + dice.Next(3);
			var marks = new[] { new Point(first, row), new Point(first + 3, row), new Point(first + 6, row) };
			var plan = new Plan(19, 11).Fill(3, 5, 12, 4).Fill(8, 9, 2, 1).Fill(8, 10, 2, 1, '4').Fill(15, 6, 3, 2).Fill(18, 6, 1, 2, '8');
			var m = new ChapterMap("tea", Skin(dark, ColdSkin.Wall.Staff, back: ColdSkin.Back.Boards), plan.Rows);
			m.Way('4', "corridor").Way('8', "dormitory");
			m.Hang(Big("Teapot"), 146f, 111f);
			Look(m, 146f, 106f, 100f, "* (TEA AT FOUR. ONE TO A MARK, PLEASE.)\n* (There's no clock.)", "* (There's no tea, either. THAT'S NOT THE POINT, says a note.)");
			var queue = ColdQueue.Make("tea", m, dice, new Point(8, 8), marks, Array.Empty<Point>(), Spots(4, 6, 10, 2), 2, 3, 6);
			queue.Done = new DarkScene("* (A very good queue. Somewhere, a door unlocks out of respect.)");
			m.With(queue);
			return m;
		}

		private static ChapterMap Dormitory(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/beds");
			var plan = new Plan(18, 10).Fill(1, 6, 2, 3).Fill(3, 5, 12, 4).Fill(0, 6, 1, 3, '8').Set(9, 7, 'S').Set(12, 8, 'E');
			var m = new ChapterMap("dormitory", Skin(dark, ColdSkin.Wall.Staff, back: ColdSkin.Back.Boards), plan.Rows);
			m.Way('8', "tea");
			m.Stand(Big("Bunk0", 45, 30), 92f, 134f, true, "", "").Stand(Big("Bunk1", 45, 30), 268f, 134f, true, "", "").Hang(Big("Bunk2"), 176f, 110f);
			m.Hang(Big("Moon"), 222f, 76f);
			if (!dark)
				Light(m, 216f, 128f, 36f, 13f);
			m.Say('S', "* (It's quiet. Somebody has folded their blanket.)\n* (You feel like holding on.)");
			Look(m, 176f, 106f, 50f, "* (Scratches on the floor. The beds have been moved.)", "* (All of them, the same night.)");
			Look(m, 92f, 134f, 36f, dice.Pick(new[] { "* (Made very neatly. The pillow has a pillow.)", "* (There's a sleep mask on the pillow.)", "* (A bedtime book: THERMOMETERS OF THE WORLD.)" }));
			Person(m, 'E', new DarkCast { Key = "FlinkaBeds", Kind = Flinka, When = "spared:Flinka", Scenes = new[] { new DarkScene("* FLINKA: They used to be in a row, all in a row, and it was so warm.", "* FLINKA: I mean cold. I mean it was nice.") } });
			return m;
		}

		private static ChapterMap Laundry(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/laundry");
			// The hot pipe's this side of the ice, so one goes past it or has to go back; behind it there's another, for him
			int hot = 3 + dice.Next(2), wind = hot + 4 + dice.Next(2), ice = wind + 6, wide = 4 + dice.Next(3), far = ice + wide;
			bool near = dice.Chance(0.5f);
			var plan = new Plan(far + 13, 9).Fill(1, 5, far + 7, 3).Fill(hot, near ? 5 : 6, 3, 2, 'h').Fill(wind, 4, 3, 1, 'n').Fill(ice, 5, wide, 3, 'y').Fill(far + 3, 5, 2, 2, 'h')
				.Fill(far + 8, 6, 4, 2).Fill(far + 9, 6, 1, 2, 'G').Fill(0, 6, 1, 2, '5').Fill(far + 12, 6, 1, 2, '6').Set(far + 7, 6, 'H');
			var m = new ChapterMap("laundry", Skin(dark, ColdSkin.Wall.Staff, back: ColdSkin.Back.Tiles), plan.Rows) { Lively = true };
			m.Way('5', "corridor").Way('6', "quiet").Gate("beat:Halfdan|spared:Halfdan", "* (Frozen shut, round somebody.)");
			m.Hang(Big("Dryer"), (hot + 1.5f) * T, 106f).With(new Fan("fan4", (wind + 1.5f) * T, 84f, !dark, true)).Hang(Big("WarmBack"), (far + 4) * T, 107f).Hang(Big("Washing"), (ice + wide / 2f) * T, 108f);
			Look(m, (ice - 0.7f) * T, 104f, 20f, "* (Everybody's washing, pegged three feet apart where there was room.)", "* (Two of the socks are touching. Nobody has reported it.)");
			Look(m, (hot + 1.5f) * T, 104f, 40f, "* (A dryer. It's the only one that works, so it's out of bounds.)");
			var close = new DarkScene("* HALFDAN: Oh, that's nice. That's very nice.", "* HALFDAN: THERE IT GOES! EVERYBODY DOWN!") { Fights = true, Sets = "touches+1" };
			Person(m, 'H', new DarkCast
			{
				Key = "Halfdan", Kind = Halfdan, When = "!beat:Halfdan&!spared:Halfdan",
				Scenes = new[]
				{
					new DarkScene("* HALFDAN: You're as bad as the wall. Come back when you're a stove.") { When = "met:Halfdan&cold" },
					new DarkScene { When = "met:Halfdan", Ask = "* (He's stuck fast. You're not exactly cold.)", Yes = "Stand close", No = "Not yet", IfYes = close },
					new DarkScene("* HALFDAN: CHAAAAAAAAAAAAAA-", "* HALFDAN: They put me in here to dry. It's the freezer.") { Sets = "met:Halfdan" },
				},
			});
			m.With(new WarmthPuzzle("laundry", new Point(far + 6, 7)) { Warm = true, Chilled = Chill(dark), Warmed = new DarkScene("* (Ninety-eight point six again.)"), Wrong = Cracked("laundry") });
			m.Foes.AddRange(RoomFoes.Pick(r, "cold/laundry", 1, ObjectFamily.Door));
			return m;
		}
	}
}
