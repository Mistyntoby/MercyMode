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
			var plan = new Plan(20, 11).Fill(3, 5, 13, 5).Fill(16, 6, 3, 2).Fill(19, 6, 1, 2, '1').Set(5, 8, 'P').Set(11, 5, 'E').Fill(8, 5, 1, 5, 'e');
			var m = new ChapterMap("lockers", Skin(dark), plan.Rows) { LightSize = 0.5f, LightTint = new Color(196, 226, 255) };
			m.Way('1', "corridor");
			m.Hang(Big("Bay" + dice.Next(3)), 112f, 109f).Hang(Big("Rack" + dice.Next(3)), 290f, 108f);
			Look(m, 90f, 106f, 40f, "* (Lockers. A name on each: COLD, COLDER, KEITH.)", "* (Your card's in the slot already. TOUCHES: {touches}.)");
			var mine = Wrapped(r);
			if (mine.Count > 0)
			{
				var (what, art) = dice.Pick(mine);
				m.Hang(Big(art), 120f, 102f);
			}
			Look(m, 290f, 104f, 40f, dice.Pick(new[] { "* (Mittens on strings. The strings are three feet long.)", "* (Somebody's lunch. It's a smaller lunch, frozen.)", "* (A photo of a beach, turned to the wall.)" }));
			m.Step('e', null, new DarkScene("* (One of the lockers is breathing.)", "* FLINKA: Occupied! It's occupied! I'm fine!") { When = "!breath&!beat:Flinka", Sets = "breath" });
			m.Put('E', new DarkCast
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
			int first = 6 + dice.Next(2), second = first + 6 + dice.Next(2), ice = second + 8 + dice.Next(2), tea = ice + 5 + dice.Next(3), end = tea + 6;
			bool high = dice.Chance(0.5f);
			var plan = new Plan(end + 5, 10).Fill(1, 5, end + 3, 3).Fill(first, 3, 2, 2).Fill(second, 3, 2, 2).Fill(tea, 3, 2, 2)
				.Fill(first, 2, 2, 1, swap ? '3' : '2').Fill(second, 2, 2, 1, swap ? '2' : '3').Fill(tea, 2, 2, 1, '4')
				.Fill(ice - 4, high ? 5 : 6, 2, 2, 'n').Fill(ice, 5, 1, 3, 'w').Fill(second - 3, 7, 2, 1, 'h').Fill(end, 5, 1, 3, 'G').Fill(0, 5, 1, 3, '1').Fill(end + 4, 5, 1, 3, '5');
			var m = new ChapterMap("corridor", Skin(dark), plan.Rows) { Lively = true };
			m.Way('1', "lockers").Way('2', "canteen").Way('3', "boiler").Way('4', "tea").Way('5', "laundry").Gate("solved:tea", "* (LAUNDRY. STAFF WHO HAVE HAD THEIR TEA ONLY.)");
			m.With(new WarmthPuzzle("corridor", new Point(ice + 2, 6)) { Chilled = new DarkScene("* (There's a draught. You've gone a bit blue.)"), Warmed = new DarkScene("* (A warm patch, by a pipe. Ninety-eight point six again.)") });
			string knock = "* (KNOCK, says the door. It says it on the inside, too.)";
			Look(m, (first + 2.8f) * T, 104f, 16f, new DarkScene("* (It's been propped open. With a hat.)") { When = "spared:Flinka" }, new DarkScene(knock));
			Look(m, (second + 2.8f) * T, 104f, 16f, new DarkScene("* (It's been propped open. With an umbrella.)") { When = "spared:Drifton" }, new DarkScene(knock));
			Look(m, (tea + 2.8f) * T, 104f, 16f, new DarkScene("* (It's been propped open. With a clipboard.)") { When = "spared:Tagsby" }, new DarkScene(knock));
			// A thing of theirs, in a glass case
			var mine = Wrapped(r);
			if (mine.Count > 0)
			{
				var (what, art) = dice.Pick(mine);
				float x = (ice + 2.2f) * T;
				string name = what.Label.ToUpperInvariant();
				m.Hang(Big(art), x, 108f);
				Look(m, x, 104f, 30f, $"* (LOST PROPERTY. ONE {(name.Length is > 0 and <= 20 ? name : "THING")}. OWNER: WARM.)", "* (It's yours. It's locked.)");
			}
			Air(m, dice, 0f, 165f, (0f, m.PixelW));
			m.Foes.AddRange(RoomFoes.Pick(r, "cold/corridor", 1, ObjectFamily.Door));
			return m;
		}

		private static ChapterMap Canteen(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/canteen");
			var plan = new Plan(20, 12).Fill(3, 5, 14, 5).Fill(9, 10, 2, 1).Fill(9, 11, 2, 1, '2').Set(14, 5, 'E').Set(5, 5, 'A');
			var m = new ChapterMap("canteen", Skin(dark), plan.Rows);
			m.Way('2', "corridor");
			m.Stand(Big("Conveyor", 126, 16), 196f, 160f, true, "* (A table twenty feet long, and one salt cellar.)", "* (You slide the salt along. It stops halfway.)");
			Look(m, 200f, 104f, 40f, $"* (TODAY: ICE.)\n* (TOMORROW: {dice.Pick(new[] { "SOUP", "TOAST", "SOMETHING HOT", "PIE" })}.)", "* (TOMORROW has been crossed out for some time.)");
			m.Hang(Big("Lamp"), 150f, 64f).Hang(Big("Lamp"), 262f, 72f);
			var seat = new DarkScene("* DRIFTON: Oh. You're sitting. You're... that's very next to me.", "* DRIFTON: I've got snowballs. I'm mostly snowballs...") { Fights = true, Sets = "touches+1" };
			m.Put('E', new DarkCast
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
				m.Put('A', new DarkCast { Key = "TagsbyCanteen", Kind = Tagsby, When = "spared:Tagsby", Facing = 1, Scenes = new[] { new DarkScene("* TAGSBY: Everyone's in ONE room. I've measured. It's just about legal.") } });
			return m;
		}

		private static ChapterMap Boiler(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/boiler");
			// Cold to get over the ice, warm again to get through the wall behind it
			int wind = 7 + dice.Next(2), ice = wind + 4 + dice.Next(2), wide = 4 + dice.Next(3), hot = ice + wide + 1, wall = hot + 4;
			var plan = new Plan(wall + 8, 11).Fill(3, 5, wall + 2, 4).Fill(4, 9, 2, 1).Fill(4, 10, 2, 1, '3').Fill(wind, 5, 2, 2, 'n').Fill(ice, 5, wide, 4, 'y').Fill(hot, dice.Chance(0.5f) ? 5 : 7, 2, 2, 'h')
				.Fill(wall, 5, 1, 4, 'w').Set(wall + 3, 5, 'c').Set(3, 5, 'A');
			var m = new ChapterMap("boiler", Skin(dark), plan.Rows);
			m.Way('3', "corridor").Chests("coldboiler");
			m.Hang(Big("WarmBack"), (hot + 1) * T, 105f).Hang(Big("Works"), (ice + wide / 2f) * T, 104f);
			Look(m, (hot + 1) * T, 104f, 30f, "* (The boiler. It hasn't been on for years. Its back's still warm.)", "* (Somebody has left a cushion here.)");
			m.With(new Fan("fan3", (wind + 1) * T, 84f, !dark));
			m.With(new WarmthPuzzle("boiler", new Point(wall + 2, 6)) { Warm = true, Chilled = Chill(dark), Warmed = new DarkScene("* (Ninety-eight point six again.)"), Wrong = Cracked("boiler") });
			m.Put('A', new DarkCast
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
			int row = 6 + dice.Next(2), first = 5 + dice.Next(3);
			var marks = new[] { new Point(first, row), new Point(first + 3, row), new Point(first + 6, row) };
			var plan = new Plan(22, 12).Fill(3, 5, 13, 5).Fill(8, 10, 2, 1).Fill(8, 11, 2, 1, '4').Fill(16, 6, 5, 2).Fill(21, 6, 1, 2, '8').Set(15, 5, 'A');
			var m = new ChapterMap("tea", Skin(dark), plan.Rows);
			m.Way('4', "corridor").Way('8', "dormitory");
			m.Hang(Big("Rack" + dice.Next(3)), 110f, 109f).Hang(Big("Lamp"), 190f, 66f);
			Look(m, 190f, 106f, 50f, "* (TEA AT FOUR.)\n* (There's no clock.)", "* (Everyone's being very fair about it.)");
			m.Put('A', new DarkCast { Key = "TagsbyTea", Kind = Tagsby, When = "spared:Tagsby", Scenes = new[]
			{
				new DarkScene("* TAGSBY: Marvellous. Same time tomorrow. Whatever time it IS.") { When = "solved:tea" },
				new DarkScene("* TAGSBY: One to a mark, please. There's no tea. That's not the POINT."),
			} });
			var queue = ColdQueue.Make("tea", m, dice, new Point(8, 9), marks, Array.Empty<Point>(), Spots(5, 6, 9, 3), 2, 4, 7);
			queue.Done = new DarkScene("* (A very good queue. Somewhere, a door unlocks out of respect.)");
			m.With(queue);
			return m;
		}

		private static ChapterMap Dormitory(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/beds");
			var plan = new Plan(19, 11).Fill(1, 6, 3, 2).Fill(3, 5, 13, 5).Fill(0, 6, 1, 2, '8').Set(9, 7, 'S').Set(14, 8, 'E');
			var m = new ChapterMap("dormitory", Skin(dark), plan.Rows);
			m.Way('8', "tea");
			m.Hang(Big("WrapBed"), 104f, 110f).Hang(Big("WrapBed"), 272f, 111f).Hang(Big("Lamp"), 188f, 68f);
			m.Say('S', "* (It's quiet. Somebody has folded their blanket.)\n* (You feel like holding on.)");
			Look(m, 188f, 106f, 60f, "* (Scratches on the floor. The beds have been moved.)", "* (All of them, the same night.)");
			Look(m, 104f, 106f, 40f, dice.Pick(new[] { "* (Made very neatly. The pillow has a pillow.)", "* (There's a sleep mask on the lamp.)", "* (A bedtime book: THERMOMETERS OF THE WORLD.)" }));
			m.Put('E', new DarkCast { Key = "FlinkaBeds", Kind = Flinka, When = "spared:Flinka", Scenes = new[] { new DarkScene("* FLINKA: They used to be in a row, all in a row, and it was so warm.", "* FLINKA: I mean cold. I mean it was nice.") } });
			return m;
		}

		private static ChapterMap Laundry(DarkRecipe r, bool dark)
		{
			Dice dice = r.Dice("cold/laundry");
			// The hot pipe's this side of the ice, so one goes past it or has to go back; behind it there's another, for him
			int hot = 5 + dice.Next(2), wind = hot + 5 + dice.Next(2), ice = wind + 4, wide = 4 + dice.Next(4), far = ice + wide;
			bool near = dice.Chance(0.5f);
			var plan = new Plan(far + 14, 11).Fill(1, 5, far + 8, 4).Fill(hot, near ? 5 : 7, 3, 2, 'h').Fill(wind, 4, 3, 1, 'n').Fill(ice, 5, wide, 4, 'y').Fill(far + 3, 5, 2, 2, 'h')
				.Fill(far + 9, 6, 4, 2).Fill(far + 10, 6, 1, 2, 'G').Fill(0, 6, 1, 2, '5').Fill(0, 5, 1, 1, '#').Fill(0, 8, 1, 1, '#').Fill(far + 13, 6, 1, 2, '6').Set(far + 8, 6, 'H');
			var m = new ChapterMap("laundry", Skin(dark), plan.Rows) { Lively = true };
			m.Way('5', "corridor").Way('6', "quiet").Gate("beat:Halfdan|spared:Halfdan", "* (Frozen shut, round somebody.)");
			m.Hang(Big("WarmBack"), (hot + 1.5f) * T, 104f).With(new Fan("fan4", (wind + 1.5f) * T, 78f, !dark)).Hang(Big("Rack" + dice.Next(3)), (ice + wide / 2f) * T, 104f);
			Look(m, (hot + 1.5f) * T, 104f, 40f, "* (A dryer. It's the only one that works, so it's out of bounds.)");
			var close = new DarkScene("* HALFDAN: Oh, that's nice. That's very nice.", "* HALFDAN: THERE IT GOES! EVERYBODY DOWN!") { Fights = true, Sets = "touches+1" };
			m.Put('H', new DarkCast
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
