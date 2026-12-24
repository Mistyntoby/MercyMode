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
			var stock = House(r,
				("Clock", "* (Ten past something.)\n* (The something's been eaten.)"), ("Bookcase", "* (Somebody's eaten the endings.)"), ("Cupboard", "* (One spoon short.)\n* (The forks are holding hands.)"),
				("Barrel", "* (Empty. It's been licked.)"), ("Sofa", "* (There's a bite out of it.)\n* (It's hiding it with a cushion.)"), ("Coats", "* (All the left sleeves are gone.)"),
				("Globe", "* (Somebody's eaten the north.)\n* (It was mostly icing.)"), ("Candles", "* (They're out. They're whispering.)"), ("Dresser", "* (The mirror's too dark to use.)\n* (Someone waves anyway.)"),
				("Boxes", "* (MIDNIGHT SNACKS, it says.)\n* (It was full on Sunday.)"), ("Stove", "* (Cold. The soup's gone.)\n* (So's the ladle.)"),
				("Chest", "* (Teeth marks. Not its own.)"), ("Bed", "* (Somebody's under it.)\n* (\"No,\" says somebody.)"), ("Table", "* (Three legs. It had four at tea.)"), ("Statue", "* (The armour's holding its breath.)"));
			yield return FrontHall(r, night, stock, "watch1", new[]
			{
				new DarkScene("* SETTLEY: I told the watch you're\nwith me. He's written it down.") { When = "spared:Settley" },
				new DarkScene("* SETTLEY: You talk so NICELY. I'm\nso sorry. It's a reflex.", "* SETTLEY: INTRUDER! INTRUDER!\nTHIS WAY, EVERYONE!") { When = "warned", Fights = true },
				new DarkScene("* SETTLEY: Down the path. Mind the\nstep. There was one yesterday.", "* SETTLEY: And don't talk to me.\nIf I'm talked to, I ANNOUNCE.") { When = "met:Settley", Sets = "warned" },
				Hushed(new DarkScene("* SETTLEY: You again. You've picked\na bad night for it.", "* SETTLEY: The stairs have been\neaten. The watch is beside himself.") { When = "been" }),
				Hushed(new DarkScene("* SETTLEY: Good evening. I assume.\nIt's rather dark to tell.", "* SETTLEY: Something's eating the\nhouse, so the watch put us out.", "* SETTLEY: He says he sees better\nwithout all the light in the way.")),
			});
			Dice dice = r.Dice("house/times");
			// Plain: one of them, slow and honest
			int slow = dice.Between(120, 150);
			yield return Watched(r, stock, "watch1", "hall", '1', "guard", '2', 34, new[] { new WatchPuzzle.Watcher(10, 24, (slow, dice.Between(70, 95))) }, null);
			yield return Guard(r, stock);
			// Harder: three of them, and what they're up to is never the same. One's a liar, or they take turns, or they all look twice at once
			int late = dice.Between(0, 60), kind = r.Dice("house/watching").Next(3);
			(int, int)[][] times = kind switch
			{
				0 => new[] { new[] { (dice.Between(95, 115), 60) }, new[] { (dice.Between(80, 95), 45), (dice.Between(120, 140), 80) }, new[] { (dice.Between(105, 125), 55), (20, 50) } },
				1 => Enumerable.Repeat(new[] { (140, 70) }, 3).ToArray(),
				_ => Enumerable.Repeat(new[] { (100, 45), (35, 45) }, 3).ToArray(),
			};
			int[] start = kind switch { 0 => new[] { 0, late, late / 2 }, 1 => new[] { 0, 140, 70 }, _ => new[] { late, late, late } };
			yield return Watched(r, stock, "watch2", "guard", '3', "passage", '4', 46, new[] { (7, 14), (18, 26), (30, 38) }.Select((at, i) => new WatchPuzzle.Watcher(at.Item1, at.Item2, times[i]) { Late = start[i] }).ToArray(), null,
				kind switch { 0 => "* (One of them only pretends to\nshut its eye.)", 1 => "* (They take turns, left to right.)\n* (Walk right behind the look.)", _ => "* (They look twice, all at once.)\n* (Then they all have a rest.)" });
			yield return Passage(r, stock);
			yield return Larder(r, stock);
			// Turned round: this one never blinks. It's him
			yield return Watched(r, stock, "watch3", "passage", '6', "steps", '7', 46, new[] { new WatchPuzzle.Watcher(9, 38) { When = "!beat:Unblink" } }, new[] { 6, 12, 17, 22, 27, 32 });
			yield return BackStairs(r, night, stock, "watch3", '7', "king", '8', "* (Half the stairs are back.)\n* (You feel a draught of courage.)");
			yield return KingsLarder(r, stock);
			yield return Last(r, night, stock, "king", '9',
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
			hello.Then = new DarkScene("* SETTLEY: I won't announce you.\nQuietly, now. Down the path.");
			return hello;
		}

		private static readonly RoomPiece[] eyes = { Big("Eye0"), Big("Eye1"), Big("Eye2") }, feathers = { Big("Feather0"), Big("Feather1") };
		private static readonly RoomPiece iris = Big("Iris"), cloth = Big("EyeCloth"), cushion = Big("Cushion");

		/// <summary>A cushion's own tile is in the wall: this far down it's on the floor, up against it.</summary>
		private const float Down = 16f;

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
					float from = foot.Y - 22f;
					for (float y = from; y < bottom; y += 1f)
					{
						// (Wide open by the time it's at the floor)
						float t = Math.Min(1f, (y - from) / (top - from));
						// (And it goes on opening down there: its edge is where the pillar is half way across)
						float more = y < top ? 10f : 10f - 20f * (y - top) / (bottom - top), left = e.From * DarkMap.Tile + more, right = (e.To + 1) * DarkMap.Tile - more;
						DrDraw.Rect((float)Math.Round(MathHelper.Lerp(foot.X - 5f, left, t)), y, (float)Math.Round(MathHelper.Lerp(10f, right - left, t)), 1f, light * (y < top ? 1.1f : 1.6f));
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
				cushion.Draw(feet + new Vector2(0f, Down + (ago < 8 ? ago / 2 % 2 * 2 - 1 : 0f)), false);
				for (int i = 0; ago < 70 && i < 5; i++)
				{
					float t = ago - i * 3;
					if (t > 0f)
						feathers[i % 2].Draw(feet + new Vector2((float)Math.Round((i - 2) * 5f + Math.Sin(t / 9f + i * 2f) * 7f), (float)Math.Round(-20f + t * 0.55f)), false);
				}
			};
		}

		/// <summary>A straight hall from left to right, watched here and there.</summary>
		private static ChapterMap Watched(DarkRecipe r, Deck stock, string name, string back, char west, string next, char east, int wide, WatchPuzzle.Watcher[] who, int[] cushions, string hint = null)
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
			// (Only the plain ones come twice)
			string[] posts = who.Length == 1 ? Deck.Row(dice, "Pillar", Posts, 2) : new[] { "Pillar", "Pillar1", "Pillar3", "Pillar", "Pillar2", "Pillar3" };
			for (int n = 0, k = 0; n < who.Length; n++)
			{
				things.Take(At(n).X, At(n).Y, 56f, 46f);
				// What it sees begins and ends at a pillar
				foreach (float x in new[] { who[n].From * DarkMap.Tile - 13f, (who[n].To + 1) * DarkMap.Tile + 13f })
					if (things.Free(x, Top * DarkMap.Tile + 8f, 28f, 75f))
					{
						if (cushions == null)
							m.Stand(Big(posts[k++], 26, 10), x, Top * DarkMap.Tile + 8f, true, "", "");
						else
							m.Hang(Big(posts[k++], 26, 1), x, Top * DarkMap.Tile + 9f);
						things.Take(x, Top * DarkMap.Tile + 8f, 30f, 75f);
					}
			}
			foreach (int x in cushions ?? Array.Empty<int>())
				things.Take(x * DarkMap.Tile + 10f, Top * DarkMap.Tile + 14f, 40f, 60f);
			string said = cushions == null ? "* (You're walked back to where you\ncould still be somebody else.)" : "* (He never blinks. He has a\nweakness for feathers, though.)";
			watch.Wrong = new[] { new DarkScene(said) { When = $"missed:{name}=1" }, new DarkScene(hint ?? said) { When = $"missed:{name}=3" } };
			m.With(watch);
			stock.Along(m, things, stock.Theme(themes).ToString(), wide > 40 ? 5 : 3, against: cushions != null, star: true);
			Finish(m, things, dice, stock, "h", wide > 40 ? 3 : 2, 9);
			return m;
		}

		private static ChapterMap Guard(DarkRecipe r, Deck stock)
		{
			Dice dice = r.Dice("house/guard");
			var p = new FloorPlan(20, 13).Fill(4, 5, 14, 8).Fill(6, 9, 12, 9).Fill(0, 6, 4, 7).Fill(0, 6, 0, 7, '2').Fill(14, 7, 19, 8).Fill(19, 7, 19, 8, '3').Put(11, 8, 'U');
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
			things.Take(at * DarkMap.Tile + 10f, 114f, 54f, 100f);
			stock.Along(m, things, "w", 4);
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
			Finish(m, things, dice, stock, "wh", 1, 6);
			return m;
		}

		private static ChapterMap Passage(DarkRecipe r, Deck stock)
		{
			Dice dice = r.Dice("house/passage");
			int a = dice.Between(9, 13), low = dice.Between(13, 15), side = dice.Between(a + 9, a + 12), wide = 32 + Math.Min(4, r.Size / 120);
			var p = new FloorPlan(wide, low + 5).Fill(0, 7, a + 3, 9).Fill(0, 7, 0, 9, '4').Fill(a, 7, a + 3, low + 2).Fill(a, low, wide - 1, low + 2).Fill(wide - 1, low, wide - 1, low + 2, '6').Fill(side, 6, side + 1, low).Fill(side, 6, side + 1, 6, '5');
			ChapterMap m = night.Room("passage", p.Rows);
			m.Lively = true;
			m.Way('4', "watch2").Way('5', "larder").Way('6', "watch3");
			var things = Clear(m, dice);
			stock.Along(m, things, stock.Theme(themes).ToString(), 4, star: true);
			m.Foes.AddRange(RoomFoes.Pick(r, "passage", 2 + (r.Size > 300 ? 1 : 0)));
			Finish(m, things, dice, stock, "h", 2, 12);
			return m;
		}

		private static ChapterMap Larder(DarkRecipe r, Deck stock)
		{
			Dice dice = r.Dice("house/larder");
			var p = new FloorPlan(17, 12).Fill(4, 5, 12, 8).Fill(7, 9, 8, 11).Fill(7, 11, 8, 11, '5').Put(10, 8, 'K').Put(5, 8, 'c');
			ChapterMap m = night.Room("larder", p.Rows);
			m.Paper = 2;
			m.Way('5', "passage").Chests("house");
			var things = Clear(m, dice, "K");
			stock.Along(m, things, "l", 4);
			var knocks = new DarkCast
			{
				Key = "Knocks", Kind = Knocks, When = "!beat:Knocks",
				Scenes = new[]
				{
					new DarkScene("* MR. KNOCKS: Shh. I'm at home.") { When = "spared:Knocks" },
					new DarkScene("* MR. KNOCKS: After you. After YOU.\nAFTER YOU!") { When = "met:Knocks", Fights = true },
					new DarkScene("* MR. KNOCKS: Knock kn... Shh!", "* MR. KNOCKS: I'm hiding. He ate my\nother door. I was behind it.", "* MR. KNOCKS: Is it the chest?\nI was JUST about to open it."),
				},
			};
			m.Put('K', knocks);
			// Two hands on one lid
			foreach (var (x, y) in new[] { (4, 7), (5, 7), (6, 7), (4, 8), (6, 8) })
				m.Steps.Add((new RectangleF(x * DarkMap.Tile + 4f, y * DarkMap.Tile + 4f, 12f, 12f), new[]
				{
					new DarkScene("* (There's already a hand on the\nchest. It's green.)", "* MR. KNOCKS: Oh! After you.", "* MR. KNOCKS: No, no. After YOU.\nI won't hear of it. After YOU!") { When = "!met:Knocks&!beat:Knocks&!spared:Knocks", Sets = "met:Knocks", Fights = true },
				}, knocks));
			Finish(m, things, dice, stock, "l", 1, 6);
			return m;
		}

		/// <summary>A small way up to the last of it, with a star.</summary>
		private static ChapterMap BackStairs(DarkRecipe r, Look look, Deck deck, string back, char west, string next, char north, string star, string more = "")
		{
			Dice dice = r.Dice("house/stairs");
			var p = new FloorPlan(17, 16).Fill(0, 10, 10, 11).Fill(0, 10, 0, 11, west).Fill(5, 8, 13, 11).Fill(9, 0, 10, 8).Fill(9, 0, 10, 0, north).Put(7, 10, 'S');
			ChapterMap m = look.Room("steps", p.Rows);
			m.Way(west, back).Way(north, next).Say('S', star, more);
			var things = Clear(m, dice);
			var posts = new Queue<string>(Deck.Row(dice, "Pillar", Posts, 2));
			foreach (float side in new[] { 164f, 236f })
			{
				m.Stand(Big(posts.Dequeue(), 26, 10), side, 170f, true, "", "");
				things.Take(side, 170f, 30f, 75f);
			}
			Aside(m, things, deck, 124f, 171f);
			Finish(m, things, dice, deck, "h", 0, 12);
			return m;
		}

		/// <summary>
		/// What's left of the house, along a long floor, and him in the middle of it. It's a hunt, and he's the one hunting,
		/// till the player finds out that the portraits don't mind who it is that moves.
		/// </summary>
		private static ChapterMap KingsLarder(DarkRecipe r, Deck stock)
		{
			Dice dice = r.Dice("house/king");
			const int Top = 7, Low = 12, Wide = 38;
			var p = new FloorPlan(Wide, 17).Fill(3, Top, Wide - 4, Low).Fill(18, Low + 1, 19, 16).Fill(18, 16, 19, 16, '8').Fill(12, 0, 13, Top - 1).Fill(12, Top - 2, 13, Top - 2, 'G').Fill(12, 0, 13, 0, '9').Put(19, Top + 3, 'W').Put(25, Top + 2, 'V').Put(33, Top + 2, 'H');
			ChapterMap m = night.Room("king", p.Rows);
			m.Paper = 4;
			m.Way('8', "steps").Way('9', "fountain");
			m.Gate("beat:King|spared:King", "* (Locked. The key's inside him.)");
			var things = Clear(m, dice, "V");
			WatchPuzzle.Watcher At(int from, int n) => new(from, from + 7) { When = $"!hunt{n}" };
			var watchers = new[] { At(3, 0), At(15, 1), At(27, 2) };
			var king = new DarkCast
			{
				Key = "King", Kind = King, When = "!beat:King&!spared:King",
				Scenes = new[]
				{
					new DarkScene("* SURGE: Okay! OKAY! He'll stop!\nHe can't stop! Hold ON!") { When = "solved:hunt", Fights = true },
					new DarkScene("* (A dent, in the shape of a king.)") { When = "met:King" },
					new DarkScene("* SURGE: Dude. RUN."),
				},
			};
			m.Put('W', king);
			m.Put('V', new DarkCast
			{
				Key = "KingAfter", Kind = King, When = "spared:King",
				Scenes = new[]
				{
					new DarkScene("* SURGE: He says sorry about the\nstairs. He's keeping the spoon.", "* SURGE: Nobody told him about\ndinner. There's DINNER?"),
				},
			});
			float Foot(int n) => (watchers[n].From + watchers[n].To + 1) * DarkMap.Tile / 2f;
			var hunt = new HuntPuzzle("hunt", king, watchers)
			{
				Row = Low - 1, Starts = "met:King", Floor = new RectangleF(3 * DarkMap.Tile + 22f, Top * DarkMap.Tile + 24f, (Wide - 6) * DarkMap.Tile - 44f, (Low - Top + 1) * DarkMap.Tile - 28f),
				DoneBy = king,
				Caught = new[]
				{
					new DarkScene("* (The portrait looks at the king.)\n* (The king coughs up a stair.)", "* SURGE: Dude! It can't tell who's\nwho! It only sees who MOVES!"),
					new DarkScene("* (He coughs up Tuesday.)", "* SURGE: He's not mad. He's just\nfaster when he's empty."),
				},
				Grabbed = new[]
				{
					new DarkScene("* (He eats you.)\n* (He doesn't like you.)", "* SURGE: He says you taste of\noutside.") { When = "missed:hunt=1" },
					new DarkScene("* (He eats you.)\n* (It's roomy. There's a lamp.)", "* SURGE: The portraits like you,\nman. Go and stand by one!") { When = "missed:hunt=2" },
					new DarkScene("* (He eats you. You're used to it.)", "* SURGE: Let him COME to you! He\ncan't stand still! You can!") { When = "missed:hunt=3" },
					new DarkScene("* (He eats you, out of habit.)"),
				},
				Done = new DarkScene("* (Every eye in the room is on him.)", "* THE KING: ...", "* SURGE: He says it was like that\nwhen he got here.")
				{
					Then = new DarkScene("* SURGE: He's backing up. Oh no.\nHe's going to take a RUN at it!") { Fights = true },
				},
				Wrong = new[] { new DarkScene("* (It saw you.)\n* (The king got away with it.)") { When = "missed:hunt<=2" } },
			};
			Portraits(hunt, n => new Vector2(Foot(n), Top * DarkMap.Tile - 46f), Top * DarkMap.Tile, (Low + 1) * DarkMap.Tile);
			for (int n = 0; n < 3; n++)
				things.Take(Foot(n), Top * DarkMap.Tile - 46f, 56f, 46f);
			m.With(hunt);
			// He's seen them. That's all it takes
			for (int x = 3; x < Wide - 3; x++)
				m.Steps.Add((new RectangleF(x * DarkMap.Tile, Low * DarkMap.Tile, DarkMap.Tile, DarkMap.Tile), new[]
				{
					new DarkScene("* SURGE: Dude. You're not on the\nlist.", "* SURGE: The list is what he eats\nnext.", "* THE KING: ...", "* SURGE: ...Okay. Now you're on\nthe list.")
					{
						When = "!met:King",
						Then = new DarkScene("* SURGE: He's only taking a run-up.", "* SURGE: RUN!") { Moves = new[] { DarkMove.Walk("King", 'H', 2.5f), DarkMove.Wait(20) }, Sets = "met:King" },
					},
				}, king));
			// What's left of Monday to Thursday, up against the wall
			string Left(string what) => what switch { "Leftovers1" => "* (Monday. He didn't like the wheel.)", "Leftovers2" => "* (Tuesday. It's the stairs.)", _ => "* (Spoons. One's been put back.)" };
			string[] scraps = Deck.Row(dice, "Leftovers", 3, 3);
			int k = 0;
			foreach (int x in new[] { 6, 23, 32 })
			{
				float at = x * DarkMap.Tile + dice.Next(9), foot = Top * DarkMap.Tile + 9f + dice.Next(3);
				m.Stand(Big(scraps[k], 58, 12), at, foot, true, Left(scraps[k++]), "");
				things.Take(at, foot, 66f, 39f);
			}
			stock.Along(m, things, "k", 2);
			Finish(m, things, dice, stock, "kh", 1, 9);
			return m;
		}
	}
}
