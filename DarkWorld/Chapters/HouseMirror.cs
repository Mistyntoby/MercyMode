using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// The Other Side: a pink house with a glass down the middle and the player's reflection in the other half. Lady Clasp has
	/// found it in the mirror, where they leave it every day, and she's selling it to somebody who'll stay at home.
	/// </summary>
	public sealed partial class EmptyHouse
	{
		private static IEnumerable<DarkMap> OtherSide(DarkRecipe r)
		{
			var stock = House(r,
				("Clock", "* (LOT 1. A clock. It's right\ntwice a day, and smug about it.)"), ("Bookcase", "* (LOT 2. Books. Slightly read.)"), ("Cupboard", "* (LOT 3. Plates, one careful\nowner, one careless one.)"),
				("Sofa", "* (LOT 4. A sofa. It remembers\nyou. It isn't saying how.)"), ("Barrel", "* (LOT 5. A barrel. What's in it\nis lot 5b.)"), ("Coats", "* (LOT 6. Coats. The pockets are\nsold separately.)"),
				("Globe", "* (LOT 7. The world.)\n* (Some wear.)"), ("Candles", "* (LOT 8. Five candles, or ten,\nif you count the mirror.)"), ("Dresser", "* (NOT FOR SALE. It's where she\nfinds them.)"),
				("Boxes", "* (SOLD, it says. SOLD, SOLD.)\n* (Nobody's come to collect.)"), ("Stove", "* (LOT 11. Warm. Runs on soup.)"),
				("Chest", "* (STAFF ONLY.)"), ("Bed", "* (LOT 14. A bed. Slept in, but\nnever for very long.)"), ("Table", "* (LOT 15. Laid for two. One of\nthem was the mirror.)"), ("Statue", "* (LOT 16. Armour. It's bidding.)"));
			// (Her dressing table; what's in the way in the glass rooms)
			stock.Keep("Dresser", "Globe", "Candles", "Barrel", "Vase", "Umbrellas", "Birdcage", "Gumballs", "Bust");
			yield return FrontHall(r, rose, stock, "glass1", new[]
			{
				new DarkScene("* SETTLEY: I've announced you both.\nOnly one of you said thank you.") { When = "spared:Settley" },
				new DarkScene("* SETTLEY: The auction's through the\nglass rooms. Do keep together.") { When = "met:Settley" },
				Which(new DarkScene("* SETTLEY: You again. And you,\nagain.", "* SETTLEY: You'd better hurry.\nOne of you is lot nine.") { When = "been" }),
				Which(new DarkScene("* SETTLEY: Good evening. And good\nevening to the other one.", "* SETTLEY: Madam's holding an\nauction. Things keep going missing.", "* SETTLEY: Then they come back with\na number on.")),
			});
			yield return Glass(r, stock, 1);
			yield return Backwards(r, stock);
			yield return Glass(r, stock, 2);
			yield return Vanity(r, stock);
			yield return Glass(r, stock, 3);
			yield return BackStairs(r, rose, stock, "glass3", '5', "auction", '6', "* (There are voices up there.)\n* (They're doing numbers.)", "* (You feel hard to put a price on.)");
			yield return Bidding(r, stock);
			ChapterMap end = Last(r, rose, stock, "auction", '7', ('A', new DarkCast
			{
				Key = "SettleyAfter", Kind = Settley, When = "spared:Settley", Facing = 1,
				Scenes = new[] { new DarkScene("* SETTLEY: The Owner, leaving! And\nthe Owner, staying!", "* SETTLEY: ...Would one of you hold\nthe door for the other?") },
			}));
			end.With(new EchoGadget("echo", 240f, null));
			yield return end;
		}

		private static DarkScene Which(DarkScene hello)
		{
			hello.Sets = "met:Settley";
			hello.Ask = "* Which of you is he announcing?";
			(hello.Yes, hello.No) = ("Me", "The other");
			hello.IfYes = new DarkScene("* SETTLEY: That's what the other\none said. There's only one way.") { Fights = true };
			hello.IfNo = new DarkScene("* SETTLEY: I thought so. You do\nlook like the copy.");
			return hello;
		}

		private static readonly RoomPiece glass = Big("Glass"), mine = Big("Feet0"), its = Big("Feet1");

		/// <summary>
		/// A room and its other half. Plain: a mark each, and a few things in the way. Harder: taller, with more in the way over
		/// there. Turned round: it has stopped copying, and does the opposite.
		/// </summary>
		private static ChapterMap Glass(DarkRecipe r, Deck deck, int which)
		{
			Dice dice = r.Dice("house/glass" + which);
			bool last = which == 3;
			int half = last ? 9 : 7, wide = 5 + half * 2 + 2, x0 = 2, x1 = x0 + half - 1, y0 = 5, y1 = which switch { 1 => 10, 2 => 17, _ => 12 };
			float middle = wide * DarkMap.Tile / 2f;
			var from = which switch { 1 => new Point(3, 6), 2 => new Point(5, 16), _ => new Point(6, 9) };
			// The same thing on both sides, as far as the glass knows
			DeckPiece pair = deck.Deal("h", p => p.Deep is > 0 and < 20 && p.Wide <= 50);
			// (Beside the doorway, and nothing's put in front of it on either side)
			int door = which == 2 ? 5 : 3;
			float spot = which == 2 ? (x0 + door) * DarkMap.Tile / 2f : ((door + 2) + x1 + 1) * DarkMap.Tile / 2f;
			bool Before(int x, int y) => y < y0 + 3 && Math.Min(Math.Abs(x * DarkMap.Tile + 10f - spot), Math.Abs((wide - 1 - x) * DarkMap.Tile + 10f - spot)) < pair.Across / 2f + 18f;
			for (int go = 0; go < 200; go++)
			{
				var p = new FloorPlan(wide, y1 + (which == 1 ? 7 : 5)).Fill(x0, y0, x1, y1).Fill(wide - 1 - x1, y0, wide - 1 - x0, y1);
				if (which == 1)
					p.Fill(3, 0, 4, y0).Fill(3, 0, 4, 0, '1').Fill(6, y1 + 1, 7, y1 + 6).Fill(6, y1 + 3, 7, y1 + 3, 'G').Fill(6, y1 + 6, 7, y1 + 6, '2');
				else if (which == 2)
					p.Fill(4, y1 + 1, 5, y1 + 4).Fill(4, y1 + 4, 5, y1 + 4, '3').Fill(5, 0, 6, y0).Fill(5, y0 - 1, 6, y0 - 1, 'G').Fill(5, 0, 6, 0, '4').Fill(0, 11, x0, 12).Fill(0, 11, 0, 12, '8');
				else
					p.Fill(5, y1 + 1, 6, y1 + 4).Fill(5, y1 + 4, 6, y1 + 4, '4').Fill(3, 0, 4, y0).Fill(3, y0 - 1, 4, y0 - 1, 'G').Fill(3, 0, 4, 0, '5').Fill(wide - 1 - x0, 8, wide - 1, 9);
				// Different furniture over there: that's all there is to it
				var plan = p.Rows.Select(l => l.ToCharArray()).ToArray();
				int here = which == 2 ? 4 : 2, there = which switch { 1 => 3, 2 => 7, _ => 4 };
				for (int side = 0; side < 2; side++)
					for (int i = 0; i < (side == 0 ? here : there); i++)
					{
						char c = which == 2 && dice.Chance(0.5f) ? 'B' : 'b';
						int w = c == 'B' ? 2 : 1, x = (side == 0 ? x0 : wide - 1 - x1) + dice.Next(half - w + 1), y = dice.Between(y0 + 1, y1 - 1);
						bool free = which != 2 || x > 5 || y is < 10 or > 13;
						for (int dx = 0; dx < w; dx++)
							free &= !Before(x + dx, y);
						// (Nor too close behind something else)
						for (int dx = -1; dx <= w; dx++)
							for (int dy = -2; dy <= 2; dy++)
								free &= y + dy < 0 || y + dy >= plan.Length || plan[y + dy][x + dx] is not ('b' or 'B');
						for (int dx = -1; dx <= w; dx++)
							for (int dy = -1; dy <= 1; dy++)
								free &= plan[y + dy][x + dx] is '.' or '#' && !(Math.Abs(x + dx - from.X) < 1 && Math.Abs(y + dy - from.Y) < 1);
						for (int dx = 0; free && dx < w; dx++)
							plan[y][x + dx] = c;
					}
				ChapterMap m = rose.Room("glass" + which, plan.Select(l => new string(l)).ToArray());
				// (Nothing that's in the way in one of them is in another)
				string[] Mixed(char c, params string[] arts) => Deck.Scatter(dice, m, c, arts);
				m.Letters = which switch
				{
					1 => new() { ['b'] = Mixed('b', "Pot", "Globe", "Birdcage") },
					2 => new() { ['B'] = Mixed('B', "Barrel", "Barrel1"), ['b'] = Mixed('b', "Candles", "Candles1", "Candles2", "Gumballs") },
					_ => new() { ['b'] = Mixed('b', "Vase", "Umbrellas", "Bust") },
				};
				var things = Clear(m, dice);
				if (m.Twins().Any())
					continue;
				// (Shut before the puzzle's made: or there'd be ways to do it that go through the gate)
				m.Gate("solved:glass" + which, "* (It only opens for two.)");
				GlassPuzzle g = GlassPuzzle.Make("glass" + which, m, dice, middle, from, which switch { 1 => 6, 2 => 14, _ => 9 }, which switch { 1 => 14, 2 => 40, _ => 30 }, last);
				if (g == null)
					continue;
				g.DrawMark = (at, other, on) => (other ? its : mine).Draw(new Vector2(at.X * DarkMap.Tile + 10f, at.Y * DarkMap.Tile + 18f), false, tint: Color.White * (on ? 1f : 0.75f));
				m.With(g);
				if (which == 1)
					m.Way('1', "hall").Way('2', "backwards");
				else if (which == 2)
					m.Way('3', "backwards").Way('4', "glass3").Way('8', "vanity");
				else
				{
					m.Way('4', "glass2").Way('5', "steps");
					g.Leaves = new Point(wide - 1, 8);
					g.Done = new DarkScene("* (It looks at you.)", "* (Then it goes out by its own door,\nand you don't.)");
				}
				for (int bottom = (y1 + 1) * DarkMap.Tile + 14; bottom > y0 * DarkMap.Tile; bottom -= 236)
					m.Hang(glass, middle, bottom);
				things.Take(middle, m.PixelH, 40f, m.PixelH);
				foreach (float x in new[] { spot, wide * DarkMap.Tile - spot })
				{
					m.Hang(deck.Art(pair), x, y0 * DarkMap.Tile + 11f);
					things.Take(x, y0 * DarkMap.Tile + 11f, pair.Across + 4f, pair.Tall);
				}
				foreach (float x in new[] { (x0 + half / 2f) * DarkMap.Tile, (wide - x0 - half / 2f) * DarkMap.Tile })
					Carpet(m, x, (y0 + y1 + 1.4f) * DarkMap.Tile / 2f, half * DarkMap.Tile / 2f - 22f, (y1 - y0 + 1) * DarkMap.Tile / 2f - 24f);
				Finish(m, things, dice, deck, "h", 1, 9);
				return m;
			}
			throw new InvalidOperationException($"no glass room {which} for {r.Seed}");
		}

		private static ChapterMap Backwards(DarkRecipe r, Deck stock)
		{
			Dice dice = r.Dice("house/backwards");
			int wide = 31 + Math.Min(4, r.Size / 120), dip = dice.Between(11, 13), a = dice.Between(9, 12), b = wide - dice.Between(10, 13);
			var p = new FloorPlan(wide, dip + 5).Fill(4, 0, 5, 7).Fill(4, 0, 5, 0, '2').Fill(3, 6, a + 2, 8).Fill(a, 6, a + 2, dip + 2).Fill(a, dip, b + 2, dip + 2).Fill(b, 6, b + 2, dip + 2).Fill(b, 6, wide - 4, 8).Fill(wide - 6, 0, wide - 5, 7).Fill(wide - 6, 0, wide - 5, 0, '3')
				.Put((a + b) / 2 + 1, dip + 1, 'K');
			ChapterMap m = rose.Room("backwards", p.Rows);
			m.Lively = true;
			m.Way('2', "glass1").Way('3', "glass2");
			var things = Clear(m, dice, "K");
			stock.Along(m, things, stock.Theme(themes).ToString(), 4, star: true);
			m.Put('K', new DarkCast
			{
				Key = "Knocks", Kind = Knocks, When = "!beat:Knocks&!spared:Knocks", Facing = 1,
				Scenes = new[]
				{
					new DarkScene("* MR. KNOCKS: Who's there?", "* MR. KNOCKS: No, wait. In here\nthat's MY line.")
					{
						Ask = "* (He's standing inside his door.)", Yes = "Knock knock", No = "...",
						IfYes = new DarkScene("* MR. KNOCKS: COME IN! Oh, I've\nALWAYS wanted to say it! COME IN!") { Fights = true },
						IfNo = new DarkScene("* MR. KNOCKS: Take your time. I'm\nthe one at home. It's marvellous."),
					},
				},
			});
			m.Foes.AddRange(RoomFoes.Pick(r, "backwards", 2 + (r.Size > 300 ? 1 : 0)));
			Finish(m, things, dice, stock, "h", 2, 12);
			return m;
		}

		private static ChapterMap Vanity(DarkRecipe r, Deck stock)
		{
			Dice dice = r.Dice("house/vanity");
			var p = new FloorPlan(18, 11).Fill(4, 5, 12, 8).Fill(13, 7, 17, 8).Fill(17, 7, 17, 8, '8').Put(6, 7, 'U').Put(5, 8, 'c');
			ChapterMap m = rose.Room("vanity", p.Rows);
			m.Way('8', "glass2").Chests("house");
			var things = Clear(m, dice);
			m.Stand(Big("Dresser", 39, 12), 130f, 111f, true, "* (LOT 10. One watchman.)\n* (He'd want to know.)", "");
			things.Take(130f, 111f, 43f, 66f);
			stock.Along(m, things, "d", 4);
			m.Put('U', new DarkCast
			{
				Key = "Unblink", Kind = Unblink, When = "!beat:Unblink",
				Scenes = new[]
				{
					new DarkScene("* UNBLINK: We agreed on a draw.\nHe suggested it.") { When = "spared:Unblink" },
					new DarkScene("* UNBLINK: Don't interrupt. He's\nabout to blink.", "* UNBLINK: Nine days I've had my\neye on him. He's GOOD.")
					{
						Ask = "* (It's a mirror.)", Yes = "Tell him", No = "Let him be",
						IfYes = new DarkScene("* UNBLINK: That's ME? Then who's\nbeen watching the HOUSE?!") { Fights = true },
						IfNo = new DarkScene("* UNBLINK: He moved! No. No, that\nwas me."),
					},
				},
			});
			Finish(m, things, dice, stock, "dh", 1, 6);
			return m;
		}

		private static ChapterMap Bidding(DarkRecipe r, Deck stock)
		{
			Dice dice = r.Dice("house/auction");
			var p = new FloorPlan(30, 19).Fill(6, 6, 23, 14).Fill(8, 15, 21, 15).Fill(14, 16, 15, 18).Fill(14, 18, 15, 18, '6').Fill(21, 0, 22, 5).Fill(21, 5, 22, 5, 'G').Fill(21, 0, 22, 0, '7')
				.Put(15, 8, 'C').Put(22, 10, 'K').Put(12, 8, 'D');
			// The public: a row of chairs with a way through the middle to her, the same on both sides
			foreach (int x in new[] { 9, 12, 17, 20 })
				p.Put(x, 11, 'b');
			ChapterMap m = rose.Room("auction", p.Rows);
			m.Letters = new() { ['b'] = Deck.Scatter(dice, m, 'b', Enumerable.Range(0, Chairs).Select(i => i == 0 ? "Seat" : "Seat" + i).ToArray()) };
			m.Way('6', "steps").Way('7', "fountain");
			m.Gate(AuctionDone, "* (THIS WAY OUT, LOT 13.)");
			bool late = r.Dice("house/late").Chance(0.5f);
			var bid = BidPuzzle.Make("bid", r.Dice("house/bid"), 300f, late, new[] { new Point(9, 12), new Point(12, 12), new Point(9, 14), new Point(12, 14) });
			(bid.Starts, bid.Waits, bid.Settles) = ("met:Auction", new Point(19, 9), true);
			bid.DrawCard = (n, at, on) => cards[n].Draw(at + new Vector2(0f, on ? 5f : 7f), false, tint: n == 0 ? m.Tint : Color.White, rose: m.Rose);
			bid.Twice = new DarkScene("* LADY CLASP: That one's been UP,\ndarling. I've already gasped at it.");
			bid.Low = (sum, said) => new DarkScene($"* LADY CLASP: {sum}? The gentleman\nsaid {said}. It goes UP, darling.");
			bid.Raise = (sum, said) => new[]
			{
				new DarkScene($"* LADY CLASP: {sum}! And the empty\nchair says {said}! It's KEEN!") { When = "beat:Knocks" },
				said == bid.Bids[1] ? new DarkScene($"* LADY CLASP: {sum}! From the LOT!\nMr. Knocks?", $"* MR. KNOCKS: {said}. I've found some\nin my other shoe.")
					: new DarkScene($"* LADY CLASP: {sum}! I'm FAINT!", $"* MR. KNOCKS: {said}. That's every\ndoor I know."),
			};
			bid.Lost = new[]
			{
				new DarkScene("* LADY CLASP: Is that all you've\ngot left? Oh, this is SAD.", "* LADY CLASP: From the top, darling.\nI'll pretend I've had a sip.") { When = "missed:bid<=2" },
				new DarkScene("* (Your reflection tugs its ear.)\n* (Don't spend the big ones early.)", "* LADY CLASP: From the top! It's\nSO much fun, being sold."),
			};
			bid.Done = new DarkScene("* MR. KNOCKS: I'm out. I'm out of\ndoors.", "* LADY CLASP: Going! Going! GONE!\nLot nine goes to... lot nine.", "* LADY CLASP: It's bought ITSELF?\nCan it DO that?", "* (Your reflection has put a SOLD\nsticker on itself. It's thrilled.)");
			var things = Clear(m, dice, "CKD");
			m.With(bid);
			m.Stand(Big("Easel", 36, 10), 354f, 178f, true, "* (LOT 9. It's a drawing of you.)\n* (She's got your nose right.)", "");
			things.Take(354f, 178f, 40f, 63f);
			stock.Along(m, things, "s", 6);
			m.Put('C', new DarkCast
			{
				Key = "Auction", Kind = Auction, When = "!beat:Auction&!spared:Auction",
				Scenes = new[]
				{
					new DarkScene("* LADY CLASP: To ITSELF!\nI've never been so moved. Or broke.", "* LADY CLASP: Go on, out. BOTH of\nyou. I need to lie down in me.") { When = "solved:bid" },
					new DarkScene(late ? "* LADY CLASP: On a number, darling.\nIt'll stand where you WERE." : "* LADY CLASP: On a number, darling.\nIt'll find its own.", "* LADY CLASP: Then hold them UP.\nEach card goes up once.")
					{
						When = "met:Auction", Ask = "* (Or you could shout OBJECTION.)", Yes = "Object!", No = "Bid",
						IfYes = new DarkScene("* LADY CLASP: Object? To ME? I am\nan OBJECT, darling!") { Fights = true },
					},
					Sale($"* LADY CLASP: {Word(bid.Bids[0])} doorknobs from\nthe back! From the empty chair!", "beat:Knocks"),
					Sale($"* MR. KNOCKS: {Word(bid.Bids[0])} doorknobs.", null),
				},
			});
			m.Put('D', new DarkCast
			{
				Key = "ClaspAfter", Kind = Auction, When = "spared:Auction",
				Scenes = new[] { new DarkScene("* LADY CLASP: Take it, then. It\nnever fetched a thing.", "* LADY CLASP: It only ever wanted\nto know where you go.") },
			});
			m.Put('K', new DarkCast
			{
				Key = "KnocksBids", Kind = Knocks, When = "!beat:Knocks",
				Scenes = new[]
				{
					new DarkScene("* MR. KNOCKS: I can't stay. I've\nfour doorknobs and nothing on them.") { When = AuctionDone },
					new DarkScene("* MR. KNOCKS: I'd have given it a\ngood home. Mine. When I get one."),
				},
			});
			Finish(m, things, dice, stock, "sh", 1, 9);
			return m;
		}

		private const string AuctionDone = "beat:Auction|spared:Auction|solved:bid";
		private static readonly RoomPiece[] cards = Enumerable.Range(0, 10).Select(n => Big("Card" + n)).ToArray();

		private static string Word(int n) => n switch { 3 => "Three", 4 => "Four", 5 => "Five", 6 => "Six", 7 => "Seven", _ => n.ToString() };

		private static DarkScene Sale(string bid, string when) => new("* LADY CLASP: Lot nine! One\nreflection, hardly used!", bid, "* LADY CLASP: You leave it in the\nmirror, darling. Every single day.", "* LADY CLASP: Going! Going! Unless\nsomebody has a NUMBER?", "* (Your reflection looks at the\ncards on the floor. So do you.)")
		{
			When = when, Sets = "met:Auction",
		};
	}
}
