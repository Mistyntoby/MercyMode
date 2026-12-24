using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// Dinner: a long table in the middle of a warm house, and nobody at it. The rooms round it have the guests: three who
	/// are still at breakfast, one who's been sold. Then everybody has to sit where they want to, and one chair is left over.
	/// </summary>
	public sealed partial class EmptyHouse
	{
		private const string TockDone = "beat:Tock|spared:Tock|solved:serve";
		private const string Freed = "sold|beat:Clasp|spared:Clasp";

		private static IEnumerable<DarkMap> Dinner(DarkRecipe r)
		{
			List<Thing> guests = Guests(r);
			var stock = House(r,
				("Clock", "* (It says half past seven.)\n* (It says it like it's your fault.)"), ("Bookcase", "* (Cookbooks. All of them say\n\"serves one\".)"),
				("Cupboard", "* (The good plates. One's glued.)\n* (Nobody's going to tell you.)"), ("Barrel", "* (VINTAGE, it says. It's water.)\n* (It's old water.)"),
				("Sofa", "* (Your coins are down the side.)\n* (They've kept them for you.)"), ("Coats", "* (Everybody's coat is here.)\n* (Nobody's ever left.)"),
				("Globe", "* (Someone has circled your house.)\n* (Nothing else is on it.)"), ("Candles", "* (Five candles.)\n* (One's only pretending.)"),
				("Dresser", "* (It's full of odd socks.)\n* (They're very happy together.)"), ("Boxes", "* (KITCHEN, it says.)\n* (There's a wall in it.)"),
				("Chest", "* (A chest to keep chests in.)"), ("Bed", "* (The guest bed.)\n* (No guest's ever been that tired.)"), ("Table", "* (A small table, for small talk.)"),
				("Statue", "* (Armour. It's been told a secret.)\n* (You can tell.)"));
			// (These two are what somebody sits next to)
			stock.Keep("Stove", "Toaster", "Lantern");
			yield return FrontHall(r, violet, stock, "dining", new[]
			{
				new DarkScene("* SETTLEY: Everyone's waiting for\nthe Owner. I haven't said a word.") { When = "spared:Settley" },
				new DarkScene("* SETTLEY: Dinner's down the path.\nIt's always been there.", "* SETTLEY: I'd show you the way,\nbut I'm holding the hall.") { When = "met:Settley" },
				Announce(new DarkScene("* SETTLEY: You again. The clock\nsaid you'd be late.", "* SETTLEY: The Owner isn't here\nyet. He's got a chair, you know.") { When = "been" }),
				Announce(new DarkScene("* SETTLEY: Good evening. It is\nalways evening.", "* SETTLEY: I am the footman.\nAlso the chair.", "* SETTLEY: We're expecting the\nOwner for dinner. Any night now.")),
			});
			yield return Dining(r, guests, stock);
			yield return Breakfast(r, guests, stock);
			yield return Doors(r, guests, stock);
			yield return Counter(r, guests[3], stock);
			yield return Last(r, violet, stock, "dining", '4',
				('A', new DarkCast
				{
					Key = "TockAfter", Kind = Tock, When = "spared:Tock", Facing = 1,
					Scenes = new[] { new DarkScene("* OLD TOCK: Seven thirty-one.\nI'd forgotten that one.", "* OLD TOCK: Go on. Out with you.\nHouses are for leaving, too.", "* OLD TOCK: Eleven seconds. That's\nhow long you stay, on average.", "* OLD TOCK: I count, so somebody\ndoes.") },
				}),
				('D', new DarkCast
				{
					Key = "SettleyAfter", Kind = Settley, When = "spared:Settley",
					Scenes = new[]
					{
						new DarkScene("* SETTLEY: The Owner, leaving!\nThe Owner, LEAVING!", "* SETTLEY: ...I've waited years to\nannounce that properly.") { When = "spared:Tock|solved:serve" },
						new DarkScene("* SETTLEY: It's very quiet without\nthe ticking."),
					},
				}));
		}

		/// <summary>The fourth of them isn't always for sale: sometimes it's only hiding.</summary>
		private static bool Hides(DarkRecipe r) => r.Dice("house/fourth").Chance(0.5f);

		private static readonly RoomPiece longTop = Big("LongTop", 262, 28);
		private static readonly RoomPiece[] dishes = ServePuzzle.Dishes.Select(d => Big("Dish" + d, 12, 6)).ToArray();

		private static DarkScene Announce(DarkScene hello)
		{
			hello.Sets = "met:Settley";
			hello.Ask = "* Are you the guest?";
			(hello.Yes, hello.No) = ("I guess", "I'm not");
			hello.IfYes = new DarkScene("* SETTLEY: Splendid. Then I must\nannounce you. LOUDLY.") { Fights = true };
			hello.IfNo = new DarkScene("* SETTLEY: Ah. A burglar, then.\nIt's all down the path.");
			return hello;
		}

		/// <summary>A chair, and under the lamp a bit of light to sit in. </summary>
		/// <param name="low">Where a high one would be in front of something, which then seems to stand on it.</param>
		private static Action<int, Vector2> Sittable(ChapterMap m, int lamp, int seats, Func<int, bool> low, Dice dice)
		{
			string[] row = Deck.Row(dice, "Seat", Chairs, Chairs), given = new string[seats];
			var left = row.OrderBy(c => c is "Seat1" or "Seat5" ? 2 : c == "Seat6" ? 1 : 0).ToList();
			foreach (int seat in Enumerable.Range(0, seats).OrderByDescending(low))
				(given[seat], left) = (left[0], left.Skip(1).ToList());
			RoomPiece[] chairs = given.Select(c => Big(c, 22, 10)).ToArray();
			return (n, feet) =>
			{
				if (n == lamp)
					for (int y = -11; y <= 11; y++)
					{
						float half = (float)Math.Floor(21f * (float)Math.Sqrt(1f - y * y / 132f));
						DrDraw.Rect((float)Math.Round(feet.X) - half, (float)Math.Round(feet.Y) - 5f + y, half * 2f, 1f, new Color(255, 226, 190) * 0.42f);
					}
				chairs[n % chairs.Length].Draw(feet, false, tint: m.Tint, rose: m.Rose);
			};
		}

		private static ChapterMap Dining(DarkRecipe r, List<Thing> guests, Deck stock)
		{
			Dice dice = r.Dice("house/dining");
			const int Y = 8;
			var p = new FloorPlan(30, 16).Fill(5, 6, 24, 11).Fill(7, 12, 22, 12)
				.Fill(5, 0, 6, 5).Fill(5, 0, 6, 0, '1').Fill(0, 11, 4, 12).Fill(0, 11, 0, 12, '2').Fill(25, 10, 29, 11).Fill(29, 10, 29, 11, '3')
				.Fill(23, 0, 24, 5).Fill(23, 4, 24, 4, 'G').Fill(23, 0, 24, 0, '4')
				.Put(23, 6, 'T').Put(24, 9, 'K').Put(21, 12, 'S').Put(22, 7, 'x');
			ChapterMap m = violet.Room("dining", p.Rows);
			m.Way('1', "hall").Way('2', "doors").Way('3', "breakfast").Way('4', "fountain");
			m.Gate(TockDone, "* (Nobody leaves before dinner.)");
			m.Say('S', "* (The table's set for everyone.)\n* (You feel expected.)");

			// Seven chairs behind the table: what each is under or in front of is up on the wall over it
			var seats = Enumerable.Range(0, 7).Select(i => new Point(8 + i * 2, Y)).ToArray();
			int lamp = dice.Between(0, 6), stove;
			do
				stove = dice.Between(0, 6);
			while (Math.Abs(stove - lamp) < 2);
			var things = Clear(m, dice, "TK");
			float Over(int seat) => seats[seat].X * DarkMap.Tile + 10f;
			m.Hang(Big("Lantern"), Over(lamp), 110f);
			things.Take(Over(lamp), 110f, 34f, 93f);
			m.Stand(Big("Stove", 45, 12), Over(stove), 131f, true, "* (The soup. It's been on since\nthe house was built.)", "");
			things.Take(Over(stove), 131f, 50f, 75f);
			m.Stand(Big("LongTable", 262, 28), Over(3), 219f, true, "* (Seven places. The cards say\nOWNER, FRIEND, FRIEND, FRIEND...)", "");
			things.Take(Over(3), 219f, 284f, 60f);
			// (Three at most: the two high chairs need a place with nothing behind them)
			stock.Along(m, things, "h", 3);

			var table = new SeatPuzzle.Table(false, lamp, (stove, "the stove"));
			Guest[] all = guests.Select(Seated).ToArray();
			var home = new[] { new Point(9, 12), new Point(12, 12), new Point(16, 12), new Point(19, 12) };
			SeatPuzzle sit = SeatPuzzle.Make("table", dice, seats, home, all, table);
			sit.DrawSeat = Sittable(m, lamp, seats.Length, i => i == stove || !things.Free(Over(i), 140f, 24f, 24f), r.Dice("house/chairs/" + m.Name));
			sit.Come = i => DarkStory.Is(i == 3 ? Freed : "solved:breakfast");
			sit.Needs = "solved:breakfast&sold&met:Tock";
			string first = all[0].Name;
			sit.Done = new DarkScene($"* {first}: Nobody move. It's perfect.", "* OLD TOCK: There's a chair left.\nThere's ALWAYS a chair left.", "* OLD TOCK: Well? Whose is it?");
			m.With(sit);

			bool hides = Hides(r);
			var tock = new DarkCast
			{
				Key = "Tock", Kind = Tock, When = "!beat:Tock&!spared:Tock&!solved:serve",
				Scenes = new[]
				{
					new DarkScene("* OLD TOCK: You ate it. In front\nof me. With a SPOON.") { When = "ate:serve", Fights = true },
					new DarkScene("* OLD TOCK: Sit, sit. It's all\ngetting cold.") { When = "solved:chair" },
					new DarkScene("* OLD TOCK: One chair left over.\nAsk THEM whose it is.") { When = "solved:table" },
					new DarkScene("* OLD TOCK: They all want to sit\nsomewhere. Of COURSE they do.") { When = $"met:Tock&solved:breakfast&{Freed}" },
					new DarkScene(hides ? $"* OLD TOCK: The {all[3].Name}'s hiding.\nIn the doors. ONE sign's honest." : $"* OLD TOCK: The {all[3].Name}'s missing.\nMadam will have it. Past the doors.") { When = "met:Tock&solved:breakfast" },
					new DarkScene("* OLD TOCK: Three of them are at\nbreakfast. STILL.", hides ? $"* OLD TOCK: And the {all[3].Name}'s hiding\nbehind a door. AGAIN." : $"* OLD TOCK: And the {all[3].Name}'s been\nsold. Past the doors.") { When = "met:Tock" },
					new DarkScene("* OLD TOCK: Half past seven.\nDinner is at half past seven.", "* OLD TOCK: I stopped it there.\nThe Owner's only a LITTLE late.",
						$"* {first} (far off): WE'RE STILL ON\nTHE TOAST!", "* OLD TOCK: NOBODY SITS UNTIL\nEVERYBODY SITS. Go and get them.") { Sets = "met:Tock" },
				},
			};
			m.Put('T', tock);

			SeatPuzzle you = SeatPuzzle.Make("chair", dice, seats, home, all, table, sit.Answer);
			you.After = sit;
			you.DoneBy = tock;
			you.Done = new DarkScene("* (You sit down. It fits.)", "* OLD TOCK: ...That's the Owner's\nchair.", $"* {first}: Oh no. He's stopped\nticking.")
			{
				Then = new DarkScene("* OLD TOCK: You came. You came to\nDINNER.", "* OLD TOCK: Then we SERVE. I've\nkept it warm for YEARS.") { Moves = new[] { DarkMove.Wait(30), DarkMove.Walk("Tock", 'x', 1f), DarkMove.Wait(20) } },
			};
			m.With(you);

			string last = all[^1].Name;
			var serve = new ServePuzzle("serve", sit, you, r.Dice("house/serve"))
			{
				Cloth = 191f, DoneBy = tock, Settles = true,
				DrawBefore = () => longTop.Draw(new Vector2(Over(3), 219f), false, tint: m.Tint, rose: m.Rose),
				DrawDish = (n, at) => dishes[n].Draw(at, false, tint: m.Tint, rose: m.Rose),
				Oops = new Func<string, string>[]
				{
					_ => "Ooh. For me? It is now.",
					him => $"This was the {him}'s. It WAS.",
					_ => "I take what comes past. You could always feed me first.",
				},
				Crash = new[]
				{
					new DarkScene("* (It goes off the end.)\n* (The end was very clean before.)") { When = "missed:serve<=1" },
					new DarkScene("* (Off the end again.)", $"* {first}: The floor's had two\nhelpings.") { When = "missed:serve<=2" },
					new DarkScene("* (Off the end.)", $"* {last}: Count us, then count\nplates. It's a small table."),
				},
				Last = new DarkScene("* (That's everybody.)\n* (One plate left. It's yours.)", "* (Old Tock is looking at it.)\n* (He's looking at it very hard.)"),
				Back = new DarkScene("* (Everybody's full.)\n* (It comes back round to you.)"),
				Eaten = new DarkScene("* (You eat it. It's very good.)\n* (It's very quiet.)", "* OLD TOCK: ...No, no. I'm only\nstanding here. I only COOKED.", "* OLD TOCK: You're late for\neverything but THAT.") { Sets = "ate:serve", Fights = true },
				Done = new DarkScene("* (You slide it down to Old Tock.)", "* OLD TOCK: ...That's yours.", "* OLD TOCK: It's hot. I've never\nhad it while it was HOT.", $"* {first}: Sit DOWN, you old clock.", "* (Somewhere in him, something\nstarts to tick.)", "* OLD TOCK: Seven thirty-one.\nThe door's open. It's late.", "* OLD TOCK: ...Come back when\nyou're hungry."),
			};
			string greedy = all[serve.Hungry].Name;
			serve.Before = new[]
			{
				new DarkScene("* OLD TOCK: Starters! Every plate\nhas a name on it.", "* OLD TOCK: You're in the middle.\nPass them DOWN."),
				new DarkScene("* OLD TOCK: The mains!", $"* {last}: Manners are for starters. I'm having whatever comes first."),
				new DarkScene("* OLD TOCK: Pudding. I've run out\nof names.", $"* {greedy}: I'll have two. I've been\nwaiting longer.", "* OLD TOCK: You've ALL been\nwaiting the SAME."),
			};
			m.With(serve);
			m.Put('x', new DarkCast
			{
				Key = "TockEats", Kind = Tock, When = "solved:serve",
				Scenes = new[] { new DarkScene("* OLD TOCK: Eleven seconds.\nThat's how long it stays hot.", "* OLD TOCK: I counted. Worth it.") },
			});
			m.Put('K', new DarkCast
			{
				Key = "KnocksIn", Kind = Knocks, When = "spared:Knocks",
				Scenes = new[] { new DarkScene("* MR. KNOCKS: I'm in. I don't know\nwhat to do with my hands.", $"* {first}: Try pockets.") },
			});
			Finish(m, things, dice, stock, "h", 1);
			return m;
		}

		private static ChapterMap Breakfast(DarkRecipe r, List<Thing> guests, Deck stock)
		{
			Dice dice = r.Dice("house/breakfast");
			var p = new FloorPlan(21, 15).Fill(6, 6, 16, 12).Fill(0, 9, 5, 10).Fill(0, 9, 0, 10, '3');
			ChapterMap m = violet.Room("breakfast", p.Rows);
			m.Paper = 4;
			m.Way('3', "dining");
			// Round the table, clockwise
			var seats = new[] { new Point(10, 8), new Point(12, 8), new Point(14, 9), new Point(12, 11), new Point(10, 11), new Point(8, 9) };
			// (Not across from each other: there'd be two ways to do it, whatever anybody wants)
			int stove = dice.Next(2), lamp = dice.Pick(new[] { 2, 3, 4, 5 }.Where(l => l != stove + 3).ToList());
			var things = Clear(m, dice);
			float by = (stove == 0 ? 9.6f : 13.3f) * DarkMap.Tile;
			m.Stand(Big("Toaster", 48, 12), by, 131f, true, "* (Toast. There's a wall of it.)", "");
			things.Take(by, 131f, 62f, 63f);
			m.Stand(Big("RoundTable", 62, 18), 230f, 209f, true, "* (Marmalade. It's been passed\nround so long that it's dizzy.)", "");
			things.Take(230f, 209f, 74f, 46f);
			stock.Along(m, things, "k", 4);
			Guest[] three = guests.Take(3).Select(Seated).ToArray();
			var sit = SeatPuzzle.Make("breakfast", dice, seats, new[] { new Point(7, 11), new Point(15, 7), new Point(15, 11) }, three, new SeatPuzzle.Table(true, lamp, (stove, "the toaster")));
			sit.DrawSeat = Sittable(m, lamp, seats.Length, i => i is not (2 or 5), r.Dice("house/chairs/" + m.Name));
			sit.Leaves = true;
			sit.Done = new DarkScene($"* {three[0].Name}: There. NOW it's breakfast.", $"* {three[1].Name}: It's half past seven.\nIn the evening.", $"* {three[2].Name}: ...I'll get my coat.");
			m.With(sit);
			Finish(m, things, dice, stock, "k", 1, 6);
			return m;
		}

		private static ChapterMap Doors(DarkRecipe r, List<Thing> guests, Deck stock)
		{
			Dice dice = r.Dice("house/doors");
			// Along, down and along again; where it turns is never the same
			int turn = dice.Between(12, 15), wide = 32 + Math.Min(4, r.Size / 120), deep = dice.Between(12, 14);
			var p = new FloorPlan(wide, deep + 5).Fill(turn, 6, wide - 1, 8).Fill(wide - 1, 7, wide - 1, 8, '2').Fill(turn, 6, turn + 3, deep + 1).Fill(0, deep - 1, turn + 3, deep + 1).Fill(0, deep, 0, deep + 1, '5')
				.Put(dice.Between(5, 9), deep, 'K');
			ChapterMap m = violet.Room("doors", p.Fill(wide - 1, 6, wide - 1, 6, '#').Fill(0, deep - 1, 0, deep - 1, '#').Rows);
			m.Lively = true;
			m.Way('2', "dining").Way('5', "counter");
			var things = Clear(m, dice, "K");
			// Doors, mostly, and no two of them the same
			List<string> doors = dice.Shuffle(new[] { "Door", "SmallDoor", "BoardedDoor", "HalfDoor" });
			var row = new List<DoorPuzzle.Door>();
			float x = (turn + 5) * DarkMap.Tile;
			for (int i = 0; i < 4 && x < (wide - 4) * DarkMap.Tile; i++, x += 40f + 8f + dice.Next(24))
			{
				float foot = 130f + dice.Next(4);
				row.Add(new(new Vector2(x, foot), doors[i] switch { "SmallDoor" => "small door", "BoardedDoor" => "boarded one", "HalfDoor" => "half door", _ => "plain door" }));
				m.Stand(Big(doors[i], 40, 10), x, foot, true, doors[i] switch { "SmallDoor" => "* (A very small door.)\n* (There's a very small mat.)", "BoardedDoor" => "* (NO KNOCKING, it says.)\n* (There are knuckle marks.)", "HalfDoor" => "* (There's nobody behind it.)\n* (\"Yes there is,\" say the boots.)", _ => "* (It opens on another door.)" }, "");
				things.Take(x, 133f, 44f, 66f);
			}
			stock.Along(m, things, "h", 4);
			// He's been knocking all night. Nobody's ever knocked back
			bool hides = Hides(r);
			string lost = guests[3].Name;
			var knocks = new DarkCast
			{
				Key = "Knocks", Kind = Knocks, When = "!beat:Knocks&!spared:Knocks", Facing = 1,
				Scenes = new[]
				{
					new DarkScene(hides ? new[] { $"* MR. KNOCKS: The {lost}'s behind one.\nONE of the signs is honest.", "* MR. KNOCKS: I'd look, but then\nI'd have to KNOCK. On a STRANGER." }
						: new[] { "* MR. KNOCKS: Nobody ever knocks on\nME, you know. I'd be so ready." }) { When = "met:Knocks" },
					new DarkScene("* MR. KNOCKS: Knock knock.", "* SETTLEY (far off): It's OPEN,\nMr. Knocks! Since SPRING!", "* MR. KNOCKS: I know. I like to\nbe asked.") { Sets = "met:Knocks" },
				},
			};
			m.Put('K', knocks);
			m.With(new DoorPuzzle("doors", row.ToArray(), r.Dice("house/signs"), hides)
			{
				DoneBy = knocks,
				Knocked = new[]
				{
					new DarkScene("* (You knock. It's only polite.)", "* MR. KNOCKS: WHO'S THERE? Is it\nme? Is it FOR me?", "* MR. KNOCKS: Don't GO! I've only\njust been KNOCKED for!") { When = "!beat:Knocks&!spared:Knocks", Fights = true },
				}.Concat(hides ? new[] { new DarkScene("* (A broom. It asks you to close\nthe door. It's changing.)") } : Array.Empty<DarkScene>()).ToArray(),
				Done = new DarkScene($"* {lost}: You LOOKED for me!", $"* {lost}: I was hiding in case I\nwasn't invited. Am I invited?", "* (You nod. It runs all the way\nto the table.)") { Sets = "sold" },
			});
			m.Foes.AddRange(RoomFoes.Pick(r, "doors", 2, ObjectFamily.Door));
			Finish(m, things, dice, stock, "h", 2, 12);
			return m;
		}

		private static ChapterMap Counter(DarkRecipe r, Thing sold, Deck stock)
		{
			Dice dice = r.Dice("house/counter");
			var p = new FloorPlan(19, 12).Fill(4, 5, 13, 8).Fill(6, 9, 12, 9).Fill(14, 7, 18, 8).Fill(18, 7, 18, 8, '5').Put(8, 7, 'C').Put(11, 7, 'D').Put(5, 8, 'c');
			ChapterMap m = violet.Room("counter", p.Rows);
			m.Way('5', "doors").Chests("house");
			var things = Clear(m, dice, "C");
			stock.Along(m, things, "s", 5);
			string prize = Prize(r);
			bool hides = Hides(r);
			m.Put('C', new DarkCast
			{
				Key = "Clasp", Kind = Clasp, When = "!beat:Clasp",
				Scenes = new[]
				{
					new DarkScene("* LADY CLASP: The little chest is\non me, darling. Don't tell me.") { When = "spared:Clasp" },
					new DarkScene($"* LADY CLASP: A {sold.Name} ran past\nearlier. I'd nearly PRICED it.", prize != null ? $"* LADY CLASP: Never mind. I have\na {prize}." : "* LADY CLASP: Never mind. I've got\neverything ELSE.") { When = hides ? "!sold" : "sold&!sold", Sets = "met:Clasp" },
					new DarkScene(hides ? "* LADY CLASP: Browse, darling.\nTouch nothing." : "* LADY CLASP: I've framed the dust.") { When = "sold", Ask = "* (She's looking at your shoes.)", Yes = "Fight", No = "Leave", IfYes = new DarkScene("* LADY CLASP: Shoes OFF, darling.") { Fights = true } },
					new DarkScene("* LADY CLASP: Darling! Browse!\nTouch nothing.", prize != null ? $"* LADY CLASP: I have it all. Even\na {prize}." : "* LADY CLASP: The Owner gives me\nEVERYTHING. Never says a word.",
						$"* {sold.Name}: Excuse me. I was only\nlooking for the toilet.", "* LADY CLASP: It walked in. So\nit's STOCK.")
					{
						Ask = $"* Trade her something for the {sold.Name}?", Yes = "Trade", No = "It's mine",
						IfYes = new DarkScene("* LADY CLASP: That speck of dust\non your sleeve. Is it REAL?", "* LADY CLASP: It's been OUTSIDE.\nTake the thing. TAKE it.", $"* {sold.Name}: I'm worth DUST?") { Sets = "sold" },
						IfNo = new DarkScene("* LADY CLASP: Yours? Whatever you\nput down, darling, you gave to ME.") { Fights = true },
					},
				},
			});
			if (!hides)
				m.Put('D', new DarkCast
			{
				Key = "Lot", Kind = new FoeKind { Key = "Lot", Name = sold.Name, Costume = Costume.OfThing(sold.Item) }, When = "!sold&!beat:Clasp&!spared:Clasp",
				Scenes = new[] { new DarkScene($"* {sold.Name}: I've got a price on me.\nI thought it'd be higher.") },
			});
			Finish(m, things, dice, stock, "s", 2, 6);
			return m;
		}

		/// <summary>Something out of the real chest, if its name's short enough to boast with.</summary>
		private static string Prize(DarkRecipe r) => r.Loot.Select(n => Terraria.ID.ItemID.Search.TryGetId(n, out int id) ? Terraria.Lang.GetItemNameValue(id) : "").FirstOrDefault(n => n.Length is > 0 and <= 22);
	}
}
