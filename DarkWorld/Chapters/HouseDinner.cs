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
		private const string TockDone = "beat:Tock|spared:Tock";
		private const string Freed = "sold|beat:Clasp|spared:Clasp";

		private static IEnumerable<DarkMap> Dinner(DarkRecipe r)
		{
			List<Thing> guests = Guests(r);
			var stock = new Stock(r.Dice("house/stock"),
				("Clock", "* (It says half past seven.)\n* (It says it like it's your fault.)"), ("Bookcase", "* (Cookbooks. All of them say\n\"serves one\".)"),
				("Cupboard", "* (The good plates. One's glued.)\n* (Nobody's going to tell you.)"), ("Barrel", "* (VINTAGE, it says. It's water.)\n* (It's old water.)"),
				("Sofa", "* (Your coins are down the side.)\n* (They've kept them for you.)"), ("Coats", "* (Everybody's coat is here.)\n* (Nobody's ever left.)"),
				("Globe", "* (Someone has circled your house.)\n* (Nothing else is on it.)"), ("Candles", "* (Five candles.)\n* (One's only pretending.)"),
				("Dresser", "* (It's full of odd socks.)\n* (They're very happy together.)"), ("Boxes", "* (KITCHEN, it says.)\n* (There's a wall in it.)"),
				("Stove", "* (It's warm. It's been warm\nthis whole time.)"), ("Door", "* (A door with a wall behind it.)\n* (The wall is very sorry.)"),
				("Chest", "* (A chest to keep chests in.)"), ("Bed", "* (The guest bed.)\n* (No guest's ever been that tired.)"), ("Table", "* (A small table, for small talk.)"),
				("Door", "* (This one's painted on.)\n* (Someone's worn the knob down.)"), ("Statue", "* (Armour. It's been told a secret.)\n* (You can tell.)"));
			yield return FrontHall(r, violet, "dining", new[]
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
			yield return Last(r, violet, "dining", '4',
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
						new DarkScene("* SETTLEY: The Owner, leaving!\nThe Owner, LEAVING!", "* SETTLEY: ...I've waited years to\nannounce that properly.") { When = "spared:Tock" },
						new DarkScene("* SETTLEY: It's very quiet without\nthe ticking."),
					},
				}));
		}

		private static DarkScene Announce(DarkScene hello)
		{
			hello.Sets = "met:Settley";
			hello.Ask = "* Are you the guest?";
			(hello.Yes, hello.No) = ("I guess", "I'm not");
			hello.IfYes = new DarkScene("* SETTLEY: Splendid. Then I must\nannounce you. LOUDLY.") { Fights = true };
			hello.IfNo = new DarkScene("* SETTLEY: Ah. A burglar, then.\nIt's all down the path.");
			return hello;
		}

		/// <summary>A chair, and under the lamp a bit of light to sit in.</summary>
		private static Action<int, Vector2> Chairs(ChapterMap m, int lamp)
		{
			RoomPiece chair = Big("Seat", 28, 12);
			return (n, feet) =>
			{
				if (n == lamp)
					for (int y = -11; y <= 11; y++)
					{
						float half = (float)Math.Floor(25f * (float)Math.Sqrt(1f - y * y / 132f));
						DrDraw.Rect((float)Math.Round(feet.X) - half, (float)Math.Round(feet.Y) - 5f + y, half * 2f, 1f, new Color(255, 226, 190) * 0.42f);
					}
				chair.Draw(feet, false, tint: m.Tint, rose: m.Rose);
			};
		}

		private static ChapterMap Dining(DarkRecipe r, List<Thing> guests, Stock stock)
		{
			Dice dice = r.Dice("house/dining");
			const int Y = 8;
			var p = new FloorPlan(30, 18).Fill(4, 5, 25, 14).Fill(5, 15, 24, 15)
				.Fill(5, 0, 6, 4).Fill(5, 0, 6, 0, '1').Fill(0, 12, 4, 13).Fill(0, 12, 0, 13, '2').Fill(25, 11, 29, 12).Fill(29, 11, 29, 12, '3')
				.Fill(23, 0, 24, 4).Fill(23, 4, 24, 4, 'G').Fill(23, 0, 24, 0, '4')
				.Put(23, 6, 'T').Put(24, 8, 'K').Put(5, 9, 'S').Put(22, 7, 'x');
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
			m.Hang(Big("Lantern"), Over(lamp), 98f);
			things.Take(Over(lamp), 98f, 40f, 96f);
			m.Stand(Big("Stove", 54, 14), Over(stove), 114f, true, "* (The soup. It's been on since\nthe house was built.)", "");
			things.Take(Over(stove), 114f, 58f, 122f);
			m.Stand(Big("LongTable", 268, 40), Over(3), 228f, true, "* (Seven places. The cards say\nOWNER, FRIEND, FRIEND, FRIEND...)", "");
			things.Take(Over(3), 228f, 290f, 60f);
			stock.Along(m, things, 5, false, "Stove", "Table", "Bed");

			var table = new SeatPuzzle.Table(false, lamp, (stove, "the stove"));
			Guest[] all = guests.Select(Seated).ToArray();
			var home = new[] { new Point(9, 14), new Point(12, 13), new Point(16, 14), new Point(19, 13) };
			SeatPuzzle sit = SeatPuzzle.Make("table", dice, seats, home, all, table);
			sit.DrawSeat = Chairs(m, lamp);
			sit.Come = i => DarkStory.Is(i == 3 ? Freed : "solved:breakfast");
			sit.Needs = "solved:breakfast&sold&met:Tock";
			string first = all[0].Name;
			sit.Done = new DarkScene($"* {first}: Nobody move. It's perfect.", "* OLD TOCK: There's a chair left.\nThere's ALWAYS a chair left.", "* OLD TOCK: Well? Whose is it?");
			m.With(sit);

			var tock = new DarkCast
			{
				Key = "Tock", Kind = Tock, When = "!beat:Tock&!spared:Tock",
				Scenes = new[]
				{
					new DarkScene { When = "solved:chair", Ask = "* (He's holding the door shut.)", Yes = "Fight", No = "Not yet", IfYes = new DarkScene { Fights = true } },
					new DarkScene("* OLD TOCK: One chair left over.\nAsk THEM whose it is.") { When = "solved:table" },
					new DarkScene("* OLD TOCK: They all want to sit\nsomewhere. Of COURSE they do.") { When = $"met:Tock&solved:breakfast&{Freed}" },
					new DarkScene($"* OLD TOCK: The {all[3].Name}'s missing.\nMadam will have it. Past the doors.") { When = "met:Tock&solved:breakfast" },
					new DarkScene("* OLD TOCK: Three of them are at\nbreakfast. STILL.", $"* OLD TOCK: And the {all[3].Name}'s been\nsold. Past the doors.") { When = "met:Tock" },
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
				Then = new DarkScene("* OLD TOCK: You came. You came to\nDINNER.", "* OLD TOCK: Then STAY. I'll hold\nthe door. I'll hold it for YEARS.") { Moves = new[] { DarkMove.Wait(30), DarkMove.Walk("Tock", 'x', 1f), DarkMove.Wait(20) }, Fights = true },
			};
			m.With(you);
			m.Put('K', new DarkCast
			{
				Key = "KnocksIn", Kind = Knocks, When = "spared:Knocks",
				Scenes = new[] { new DarkScene("* MR. KNOCKS: I'm in. I don't know\nwhat to do with my hands.", $"* {first}: Try pockets.") },
			});
			Finish(m, things, dice, 1);
			return m;
		}

		private static ChapterMap Breakfast(DarkRecipe r, List<Thing> guests, Stock stock)
		{
			Dice dice = r.Dice("house/breakfast");
			var p = new FloorPlan(22, 17).Fill(4, 5, 18, 13).Fill(6, 14, 16, 14).Fill(0, 9, 4, 10).Fill(0, 9, 0, 10, '3');
			ChapterMap m = violet.Room("breakfast", p.Rows);
			m.Way('3', "dining");
			// Round the table, clockwise
			var seats = new[] { new Point(10, 7), new Point(12, 7), new Point(14, 9), new Point(12, 11), new Point(10, 11), new Point(8, 9) };
			// (Not across from each other: there'd be two ways to do it, whatever anybody wants)
			int stove = dice.Next(2), lamp = dice.Pick(new[] { 2, 3, 4, 5 }.Where(l => l != stove + 3).ToList());
			var things = Clear(m, dice);
			float by = (stove == 0 ? 9.6f : 13.3f) * DarkMap.Tile;
			m.Stand(Big("Stove", 54, 14), by, 114f, true, "* (Toast. There's a wall of it.)", "");
			things.Take(by, 114f, 58f, 122f);
			m.Stand(Big("RoundTable", 72, 28), 230f, 203f, true, "* (Marmalade. It's been passed\nround so long that it's dizzy.)", "");
			things.Take(230f, 203f, 80f, 46f);
			stock.Along(m, things, 5, false, "Stove", "Table", "Bed");
			Guest[] three = guests.Take(3).Select(Seated).ToArray();
			var sit = SeatPuzzle.Make("breakfast", dice, seats, new[] { new Point(5, 12), new Point(17, 7), new Point(16, 13) }, three, new SeatPuzzle.Table(true, lamp, (stove, "the stove")));
			sit.DrawSeat = Chairs(m, lamp);
			sit.Leaves = true;
			sit.Done = new DarkScene($"* {three[0].Name}: There. NOW it's breakfast.", $"* {three[1].Name}: It's half past seven.\nIn the evening.", $"* {three[2].Name}: ...I'll get my coat.");
			m.With(sit);
			Finish(m, things, dice, 1, 6);
			return m;
		}

		private static ChapterMap Doors(DarkRecipe r, List<Thing> guests, Stock stock)
		{
			Dice dice = r.Dice("house/doors");
			// Along, down and along again; where it turns is never the same
			int turn = dice.Between(18, 24), wide = 40 + Math.Min(6, r.Size / 90), deep = dice.Between(14, 16);
			var p = new FloorPlan(wide, deep + 5).Fill(turn, 6, wide - 1, 8).Fill(wide - 1, 7, wide - 1, 8, '2').Fill(turn, 6, turn + 3, deep + 1).Fill(0, deep - 1, turn + 3, deep + 1).Fill(0, deep, 0, deep + 1, '5')
				.Put(dice.Between(7, 11), deep, 'K');
			ChapterMap m = violet.Room("doors", p.Fill(wide - 1, 6, wide - 1, 6, '#').Fill(0, deep - 1, 0, deep - 1, '#').Rows);
			m.Lively = true;
			m.Way('2', "dining").Way('5', "counter");
			var things = Clear(m, dice, "K");
			// Doors, mostly
			float x = (turn + 5) * DarkMap.Tile;
			for (int i = 0; i < 4 && x < (wide - 4) * DarkMap.Tile; i++, x += 50f + 8f + dice.Next(40))
			{
				m.Stand(Big("Door", 50, 12), x, 130f + dice.Next(4), true, new[] { "* (It opens on another door.)", "* (NO KNOCKING, it says.)\n* (There are knuckle marks.)", "", "* (There's nobody behind it.)\n* (\"Yes there is,\" says the door.)" }[i], "");
				things.Take(x, 133f, 54f, 92f);
			}
			stock.Along(m, things, 6, false, "Door");
			m.Put('K', new DarkCast
			{
				Key = "Knocks", Kind = Knocks, When = "!beat:Knocks&!spared:Knocks", Facing = 1,
				Scenes = new[]
				{
					new DarkScene("* MR. KNOCKS: Knock knock.", "* SETTLEY (far off): It's OPEN,\nMr. Knocks! Since SPRING!", "* MR. KNOCKS: I know. I like to\nbe asked.")
					{
						Ask = "* (He's brought his own door.)", Yes = "Come in", No = "Who's there",
						IfYes = new DarkScene("* MR. KNOCKS: Me? IN? Oh, you\nfirst! No, me! No, you! I INSIST!") { Fights = true },
						IfNo = new DarkScene("* MR. KNOCKS: ...I hadn't thought\nof the rest."),
					},
				},
			});
			m.Foes.AddRange(RoomFoes.Pick(r, "doors", 2, ObjectFamily.Door));
			Finish(m, things, dice, 2, 12);
			return m;
		}

		private static ChapterMap Counter(DarkRecipe r, Thing sold, Stock stock)
		{
			Dice dice = r.Dice("house/counter");
			var p = new FloorPlan(21, 15).Fill(3, 5, 15, 11).Fill(5, 12, 14, 12).Fill(15, 9, 20, 10).Fill(20, 9, 20, 10, '5').Put(8, 7, 'C').Put(12, 7, 'D').Put(4, 10, 'c');
			ChapterMap m = violet.Room("counter", p.Rows);
			m.Way('5', "doors").Chests("house");
			var things = Clear(m, dice);
			stock.Along(m, things, 6, false, "Table");
			string prize = Prize(r);
			m.Put('C', new DarkCast
			{
				Key = "Clasp", Kind = Clasp, When = "!beat:Clasp",
				Scenes = new[]
				{
					new DarkScene("* LADY CLASP: The little chest is\non me, darling. Don't tell me.") { When = "spared:Clasp" },
					new DarkScene("* LADY CLASP: I've framed the dust.") { When = "sold", Ask = "* (She's looking at your shoes.)", Yes = "Fight", No = "Leave", IfYes = new DarkScene("* LADY CLASP: Shoes OFF, darling.") { Fights = true } },
					new DarkScene("* LADY CLASP: Darling! Browse!\nTouch nothing.", prize != null ? $"* LADY CLASP: I have it all. Even\na {prize}." : "* LADY CLASP: The Owner gives me\nEVERYTHING. Never says a word.",
						$"* {sold.Name}: Excuse me. I was only\nlooking for the toilet.", "* LADY CLASP: It walked in. So\nit's STOCK.")
					{
						Ask = $"* Trade her something for the {sold.Name}?", Yes = "Trade", No = "It's mine",
						IfYes = new DarkScene("* LADY CLASP: That speck of dust\non your sleeve. Is it REAL?", "* LADY CLASP: It's been OUTSIDE.\nTake the thing. TAKE it.", $"* {sold.Name}: I'm worth DUST?") { Sets = "sold" },
						IfNo = new DarkScene("* LADY CLASP: Yours? Whatever you\nput down, darling, you gave to ME.") { Fights = true },
					},
				},
			});
			m.Put('D', new DarkCast
			{
				Key = "Lot", Kind = new FoeKind { Key = "Lot", Name = sold.Name, Costume = Costume.OfThing(sold.Item) }, When = "!sold&!beat:Clasp&!spared:Clasp",
				Scenes = new[] { new DarkScene($"* {sold.Name}: I've got a price on me.\nI thought it'd be higher.") },
			});
			Finish(m, things, dice, 2, 6);
			return m;
		}

		/// <summary>Something out of the real chest, if its name's short enough to boast with.</summary>
		private static string Prize(DarkRecipe r) => r.Loot.Select(n => Terraria.ID.ItemID.Search.TryGetId(n, out int id) ? Terraria.Lang.GetItemNameValue(id) : "").FirstOrDefault(n => n.Length is > 0 and <= 22);
	}
}
