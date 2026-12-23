using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// Lights Out: something's been eating the house, a spoon first and then the stairs, so the watchman has put the lights out
	/// and hung up portraits that see. One long way through, from one watched hall to the next.
	/// </summary>
	public sealed partial class EmptyHouse
	{
		private static IEnumerable<DarkMap> LightsOut(DarkRecipe r)
		{
			var stock = new Stock(r.Dice("house/stock"),
				("Clock", "* (Ten past something.)\n* (The something's been eaten.)"), ("Bookcase", "* (Somebody's eaten the endings.)"), ("Cupboard", "* (One spoon short.)\n* (The forks are holding hands.)"),
				("Barrel", "* (Empty. It's been licked.)"), ("Sofa", "* (There's a bite out of it.)\n* (It's hiding it with a cushion.)"), ("Coats", "* (All the left sleeves are gone.)"),
				("Globe", "* (Somebody's eaten the north.)\n* (It was mostly icing.)"), ("Candles", "* (They're out. They're whispering.)"), ("Dresser", "* (The mirror's too dark to use.)\n* (Someone waves anyway.)"),
				("Boxes", "* (MIDNIGHT SNACKS, it says.)\n* (It was full on Sunday.)"), ("Stove", "* (Cold. The soup's gone.)\n* (So's the ladle.)"), ("Door", "* (The bottom half's been eaten.)\n* (It's still locked.)"),
				("Chest", "* (Teeth marks. Not its own.)"), ("Bed", "* (Somebody's under it.)\n* (\"No,\" says somebody.)"), ("Table", "* (Three legs. It had four at tea.)"), ("Statue", "* (The armour's holding its breath.)"));
			yield return FrontHall(r, night, "watch1", new[]
			{
				new DarkScene("* SETTLEY: I told the watch you're\nwith me. He's written it down.") { When = "spared:Settley" },
				new DarkScene("* SETTLEY: Down the path. Mind the\nstep. There was one yesterday.") { When = "met:Settley" },
				Hushed(new DarkScene("* SETTLEY: You again. You've picked\na bad night for it.", "* SETTLEY: The stairs have been\neaten. The watch is beside himself.") { When = "been" }),
				Hushed(new DarkScene("* SETTLEY: Good evening. I assume.\nIt's rather dark to tell.", "* SETTLEY: Something's eating the\nhouse, so the watch put us out.", "* SETTLEY: He says he sees better\nwithout all the light in the way.")),
			});
			Dice dice = r.Dice("house/times");
			// Plain: one of them, slow and honest
			int slow = dice.Between(120, 150);
			yield return Watched(r, stock, "watch1", "hall", '1', "guard", '2', 34, new[] { new WatchPuzzle.Watcher(10, 24, (slow, dice.Between(70, 95))) }, null);
			yield return Guard(r, stock);
			// Harder: three with a time each, and the last one's a liar
			int late = dice.Between(0, 60);
			yield return Watched(r, stock, "watch2", "guard", '3', "passage", '4', 46, new[]
			{
				new WatchPuzzle.Watcher(7, 14, (dice.Between(95, 115), 60)),
				new WatchPuzzle.Watcher(18, 26, (dice.Between(80, 95), 45), (dice.Between(120, 140), 80)) { Late = late },
				new WatchPuzzle.Watcher(30, 38, (dice.Between(105, 125), 55), (20, 50)) { Late = late / 2 },
			}, null);
			yield return Passage(r, stock);
			yield return Larder(r, stock);
			// Turned round: this one never blinks. It's him
			yield return Watched(r, stock, "watch3", "passage", '6', "steps", '7', 46, new[] { new WatchPuzzle.Watcher(9, 38) { When = "!beat:Unblink" } }, new[] { 6, 12, 17, 22, 27, 32 });
			yield return BackStairs(r, night, "watch3", '7', "king", '8', "* (Half the stairs are back.)\n* (You feel a draught of courage.)");
			yield return KingsLarder(r, stock);
			yield return Last(r, night, "king", '9',
				('D', new DarkCast
				{
					Key = "UnblinkAfter", Kind = Unblink, When = "spared:Unblink",
					Scenes = new[] { new DarkScene("* UNBLINK: Go on up. I'll hold the\nlight.", "* UNBLINK: ...There. That was a\nblink. That one was for you.") },
				}),
				('A', new DarkCast
				{
					Key = "SettleyAfter", Kind = Settley, When = "spared:Settley", Facing = 1,
					Scenes = new[]
					{
						new DarkScene("* SETTLEY: He gave the stairs back.\nI counted. One's a loaf.") { When = "spared:King" },
						new DarkScene("* SETTLEY: Nothing's been eaten for\na minute now. I miss the noise."),
					},
				}));
		}

		private static DarkScene Hushed(DarkScene hello)
		{
			hello.Sets = "met:Settley";
			hello.Ask = "* Shall he announce you?";
			(hello.Yes, hello.No) = ("Loudly", "Please no");
			hello.IfYes = new DarkScene("* SETTLEY: INTRUDER! Oh. Sorry.\nThat's the wrong card.", "* SETTLEY: I've started now. I do\nhave to finish.") { Fights = true };
			hello.IfNo = new DarkScene("* SETTLEY: Quietly, then. The\nportraits are on his side.");
			return hello;
		}

		private static readonly RoomPiece[] eyes = { Big("Eye0"), Big("Eye1"), Big("Eye2") }, feathers = { Big("Feather0"), Big("Feather1") };
		private static readonly RoomPiece iris = Big("Iris"), cloth = Big("EyeCloth"), cushion = Big("Cushion");

		/// <summary>Hangs a watched hall's portraits, with the light out of an open eye on what it sees.</summary>
		private static void Portraits(WatchPuzzle w, Func<int, Vector2> at, float top, float bottom)
		{
			w.DrawEye = (n, state, player) =>
			{
				Vector2 foot = at(n);
				if (w.Eyes.Length > n && !DarkStory.Is(w.Eyes[n].When))
				{
					cloth.Draw(foot, false);
					return;
				}
				if (state == 2)
				{
					WatchPuzzle.Watcher e = w.Eyes[n];
					Color light = new Color(190, 220, 255) * 0.13f;
					float from = foot.Y - 22f, left = e.From * DarkMap.Tile, right = (e.To + 1) * DarkMap.Tile;
					for (float y = from; y < bottom; y += 1f)
					{
						// (Wide open by the time it's at the floor)
						float t = Math.Min(1f, (y - from) / (top - from));
						DrDraw.Rect((float)Math.Round(MathHelper.Lerp(foot.X - 5f, left, t)), y, (float)Math.Round(MathHelper.Lerp(10f, right - left, t)), 1f, y < top ? light * 0.6f : light * 2f);
					}
				}
				eyes[state].Draw(foot, false);
				if (state == 2)
				{
					Vector2 to = player - new Vector2(0f, 16f) - (foot - new Vector2(0f, 22f));
					float far = Math.Max(1f, to.Length());
					iris.Draw(foot + new Vector2((float)Math.Round(to.X / far * 6f), -15f + (float)Math.Round(to.Y / far * 3f)), false);
				}
			};
			w.DrawCushion = (n, feet, ago) =>
			{
				cushion.Draw(feet + new Vector2(0f, ago < 8 ? ago / 2 % 2 * 2 - 1 : 0f), false);
				for (int i = 0; ago < 70 && i < 5; i++)
				{
					float t = ago - i * 3;
					if (t > 0f)
						feathers[i % 2].Draw(feet + new Vector2((float)Math.Round((i - 2) * 5f + Math.Sin(t / 9f + i * 2f) * 7f), (float)Math.Round(-20f + t * 0.55f)), false);
				}
			};
		}

		/// <summary>A straight hall from left to right, watched here and there.</summary>
		private static ChapterMap Watched(DarkRecipe r, Stock stock, string name, string back, char west, string next, char east, int wide, WatchPuzzle.Watcher[] who, int[] cushions)
		{
			Dice dice = r.Dice("house/" + name);
			const int Top = 8;
			bool first = back == "hall";
			var p = new FloorPlan(wide, 14).Fill(first ? 2 : 0, Top, wide - 1, Top + 2).Fill(wide - 1, Top, wide - 1, Top + 2, east);
			if (first)
				p.Fill(3, 0, 4, Top).Fill(3, 0, 4, 0, west);
			else
				p.Fill(0, Top, 0, Top + 2, west);
			ChapterMap m = night.Room(name, p.Rows);
			m.Way(west, back).Way(east, next);
			var things = Clear(m, dice);
			var watch = new WatchPuzzle(name, who.Max(e => e.To) + 2, cushions?.Select(x => new Point(x, Top - 1)).ToArray(), who) { Row = Top + 1 };
			Vector2 At(int n) => new((who[n].From + who[n].To + 1) * DarkMap.Tile / 2f, Top * DarkMap.Tile - 50f);
			Portraits(watch, At, Top * DarkMap.Tile, (Top + 3) * DarkMap.Tile);
			for (int n = 0; n < who.Length; n++)
			{
				things.Take(At(n).X, At(n).Y, 70f, 60f);
				// What it sees begins and ends at a pillar
				foreach (float x in new[] { who[n].From * DarkMap.Tile - 13f, (who[n].To + 1) * DarkMap.Tile + 13f })
					if (things.Free(x, Top * DarkMap.Tile + 8f, 30f, 92f))
					{
						if (cushions == null)
							m.Stand(Big("Pillar", 28, 10), x, Top * DarkMap.Tile + 8f, true, "", "");
						else
							m.Hang(Big("Pillar", 28, 1), x, Top * DarkMap.Tile - 1f);
						things.Take(x, Top * DarkMap.Tile + 8f, 32f, 92f);
					}
			}
			foreach (int x in cushions ?? Array.Empty<int>())
				things.Take(x * DarkMap.Tile + 10f, Top * DarkMap.Tile + 14f, 40f, 60f);
			string said = cushions == null ? "* (You're walked back to where you\ncould still be somebody else.)" : "* (He never blinks. He has a\nweakness for feathers, though.)";
			watch.Wrong = new[] { new DarkScene(said) { When = $"missed:{name}=1" } };
			m.With(watch);
			stock.Along(m, things, 6, against: cushions != null);
			Finish(m, things, dice, 1, 9);
			return m;
		}

		private static ChapterMap Guard(DarkRecipe r, Stock stock)
		{
			Dice dice = r.Dice("house/guard");
			var p = new FloorPlan(22, 16).Fill(4, 5, 17, 12).Fill(6, 13, 14, 13).Fill(0, 8, 4, 9).Fill(0, 8, 0, 9, '2').Fill(17, 10, 21, 11).Fill(21, 10, 21, 11, '3').Put(12, 8, 'U');
			ChapterMap m = night.Room("guard", p.Rows);
			m.Way('2', "watch1").Way('3', "watch2");
			var things = Clear(m, dice, "U");
			// A leaky cushion under a portrait that's trying very hard: what the third hall is about, before anybody needs it
			int at = dice.Between(6, 8);
			var play = new WatchPuzzle("cushion", 999, new[] { new Point(at, 4) });
			Portraits(play, _ => new Vector2(at * DarkMap.Tile + 10f, 58f), 100f, 100f);
			Action<int, Vector2, int> feather = play.DrawCushion;
			play.DrawCushion = (n, feet, ago) =>
			{
				feather(n, feet, ago);
				eyes[ago < 150 ? 0 : ago < 180 ? 1 : 2].Draw(new Vector2(at * DarkMap.Tile + 10f, 62f), false);
				if (ago >= 180)
					iris.Draw(new Vector2(at * DarkMap.Tile + 12f, 47f), false);
			};
			m.With(play);
			things.Take(at * DarkMap.Tile + 10f, 114f, 60f, 110f);
			stock.Along(m, things, 6);
			m.Put('U', new DarkCast
			{
				Key = "Unblink", Kind = Unblink, When = "!beat:Unblink",
				Scenes = new[]
				{
					new DarkScene("* UNBLINK: I closed it. For a whole\nsecond. Nothing got eaten.") { When = "spared:Unblink" },
					new DarkScene("* UNBLINK: Still here. I saw that.") { When = "met:Unblink", Ask = "* (His eye is very, very red.)", Yes = "Stare", No = "Walk on", IfYes = new DarkScene("* UNBLINK: Oh, you want a\nstaring contest?") { Fights = true } },
					new DarkScene(r.Night ? "* UNBLINK: Halt! Night watch." : "* UNBLINK: Halt! Night watch.\nIt's day up there? Not here.", "* UNBLINK: Something's eating the\nhouse. A spoon on Monday.", "* UNBLINK: The stairs on Tuesday.\nI liked the stairs.")
					{
						Sets = "met:Unblink", Ask = "* Are you the thief?", Yes = "Maybe", No = "No",
						IfYes = new DarkScene("* UNBLINK: That's what a thief\nwould say! Or a MAYBE!") { Fights = true },
						IfNo = new DarkScene("* UNBLINK: That's what a thief\nwould say. Go on. I'm WATCHING."),
					},
				},
			});
			Finish(m, things, dice, 1, 6);
			return m;
		}

		private static ChapterMap Passage(DarkRecipe r, Stock stock)
		{
			Dice dice = r.Dice("house/passage");
			int a = dice.Between(9, 13), low = dice.Between(15, 17), side = dice.Between(a + 9, a + 12), wide = 36 + Math.Min(6, r.Size / 90);
			var p = new FloorPlan(wide, low + 5).Fill(0, 7, a + 3, 9).Fill(0, 7, 0, 9, '4').Fill(a, 7, a + 3, low + 2).Fill(a, low, wide - 1, low + 2).Fill(wide - 1, low, wide - 1, low + 2, '6').Fill(side, 6, side + 1, low).Fill(side, 6, side + 1, 6, '5');
			ChapterMap m = night.Room("passage", p.Rows);
			m.Lively = true;
			m.Way('4', "watch2").Way('5', "larder").Way('6', "watch3");
			var things = Clear(m, dice);
			stock.Along(m, things, 8);
			m.Foes.AddRange(RoomFoes.Pick(r, "passage", 2 + (r.Size > 300 ? 1 : 0)));
			Finish(m, things, dice, 2, 12);
			return m;
		}

		private static ChapterMap Larder(DarkRecipe r, Stock stock)
		{
			Dice dice = r.Dice("house/larder");
			var p = new FloorPlan(17, 15).Fill(3, 5, 13, 10).Fill(7, 11, 8, 14).Fill(7, 14, 8, 14, '5').Put(11, 7, 'K').Put(4, 9, 'c');
			ChapterMap m = night.Room("larder", p.Rows);
			m.Way('5', "passage").Chests("house");
			var things = Clear(m, dice, "K");
			stock.Along(m, things, 5, false, "Bed", "Sofa");
			m.Put('K', new DarkCast
			{
				Key = "Knocks", Kind = Knocks, When = "!beat:Knocks",
				Scenes = new[]
				{
					new DarkScene("* MR. KNOCKS: Shh. I'm at home.") { When = "spared:Knocks" },
					new DarkScene("* MR. KNOCKS: Knock kn... Shh!", "* MR. KNOCKS: I'm hiding. He ate my\nother door. I was behind it.")
					{
						Ask = "* Let him stay in here?", Yes = "Stay", No = "Shoo",
						IfYes = new DarkScene("* MR. KNOCKS: And YOU'LL stay? For\nEVER? Oh, how LOVELY!") { Fights = true },
						IfNo = new DarkScene("* MR. KNOCKS: Fair. It IS a larder.\nI'd only go off."),
					},
				},
			});
			Finish(m, things, dice, 1, 6);
			return m;
		}

		/// <summary>A small way up to the last of it, with a star.</summary>
		private static ChapterMap BackStairs(DarkRecipe r, Look look, string back, char west, string next, char north, string star, string more = "")
		{
			Dice dice = r.Dice("house/stairs");
			var p = new FloorPlan(17, 20).Fill(0, 13, 10, 14).Fill(0, 13, 0, 14, west).Fill(4, 11, 12, 16).Fill(9, 0, 10, 12).Fill(9, 0, 10, 0, north).Put(6, 15, 'S');
			ChapterMap m = look.Room("steps", p.Rows);
			m.Way(west, back).Way(north, next).Say('S', star, more);
			var things = Clear(m, dice);
			foreach (float side in new[] { 164f, 236f })
			{
				m.Stand(Big("Pillar", 28, 10), side, 230f, true, "", "");
				things.Take(side, 230f, 32f, 92f);
			}
			m.Stand(Big("Candles", 36, 12), 122f, 231f, true, "", "");
			things.Take(122f, 231f, 40f, 66f);
			Finish(m, things, dice, 0, 12);
			return m;
		}

		private static ChapterMap KingsLarder(DarkRecipe r, Stock stock)
		{
			Dice dice = r.Dice("house/king");
			var p = new FloorPlan(30, 21).Fill(3, 6, 26, 15).Fill(5, 16, 24, 16).Fill(14, 16, 15, 20).Fill(14, 20, 15, 20, '8').Fill(14, 0, 15, 5).Fill(14, 5, 15, 5, 'G').Fill(14, 0, 15, 0, '9').Put(15, 9, 'W').Put(18, 10, 'V');
			ChapterMap m = night.Room("king", p.Rows);
			m.Way('8', "steps").Way('9', "fountain");
			m.Gate("beat:King|spared:King", "* (Locked. The key's inside him.)");
			var things = Clear(m, dice, "WV");
			// What's left of Monday to Thursday
			string[] left = { "* (Tuesday. There's a stair in it.)", "* (Spoons. One's been put back.)", "" };
			int n = 0;
			foreach (int x in dice.Shuffle(new[] { 7, 10, 20, 23 }).Take(3))
			{
				float at = x * DarkMap.Tile + dice.Next(9), foot = 268f + dice.Next(9);
				m.Stand(Big("Leftovers", 70, 16), at, foot, true, left[n++], "");
				things.Take(at, foot, 80f, 46f);
			}
			stock.Along(m, things, 6);
			m.Put('W', new DarkCast
			{
				Key = "King", Kind = King, When = "!beat:King&!spared:King",
				Scenes = new[]
				{
					new DarkScene { When = "met:King", Ask = "* (The king is looking at you.)", Yes = "Bow", No = "Back away", IfYes = new DarkScene("* SURGE: Oh, he LIKES you! Hold on\nto something!") { Fights = true }, IfNo = new DarkScene("* SURGE: Smart. He's still busy\nwith a wardrobe.") },
					new DarkScene("* SURGE: Dude. You're not on the\nlist.", "* SURGE: The list is what he eats\nnext.", "* THE KING: ...", "* SURGE: ...Okay. Now you're on\nthe list.") { Sets = "met:King", Fights = true },
				},
			});
			m.Put('V', new DarkCast
			{
				Key = "KingAfter", Kind = King, When = "spared:King",
				Scenes = new[]
				{
					new DarkScene("* SURGE: He says sorry about the\nstairs. He's keeping the spoon.", "* SURGE: Nobody told him about\ndinner. There's DINNER?"),
				},
			});
			Finish(m, things, dice, 1, 9);
			return m;
		}
	}
}
