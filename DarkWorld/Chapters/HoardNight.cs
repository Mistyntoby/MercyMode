using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// The Hoard's third map. It's three in the morning, the bank's shut, and the coppers out of Mr. Silver's coat have dug
	/// for nine years to rob it. They've got a model of the place on a table (HoardModel.cs). There's nothing in the vault,
	/// so they have to vote on what they came for.
	/// </summary>
	public sealed partial class TheHoard
	{
		private static DarkPlace Night(DarkRecipe r) => new("alley", new List<DarkMap> { Alley(r), Dugout(r), Tunnel(r), NightShift(r), Office(r), Emptied(r), Dawn(r) });

		/// <summary>One of the ninety-nine, on its own feet.</summary>
		/// <summary>The other ninety-five: they only ever stand there and push.</summary>
		private static readonly FoeKind Queue = new() { Key = "Queue", Name = "THE OTHER 95", Sprite = Art + "Queue" };
		private static readonly FoeKind Penny = new() { Key = "Penny", Name = "SILVER 34", Sprite = Art + "Penny" };
		/// <summary>All of them in the one coat, and no two of a mind.</summary>
		public static readonly FoeKind Crew = new() { Key = "Crew", Name = "THE 99", Tough = 3.4f, Strong = 1.1f, Boss = true, Sprite = Art + "Silver", Fight = () => new CrewEnemy() };

		private const string CrewDone = "beat:Crew|spared:Crew";

		/// <summary>What they say, each by its number.</summary>
		private static void Copper(ChapterMap m, int picture, float x, float bottom, params DarkScene[] scenes)
		{
			m.Stand(Own("Copper" + picture, 18, 6), x, bottom, true, "", "");
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(x - 12f, bottom - 15f, 24f, 18f)) { Scenes = scenes });
		}

		private static ChapterMap Alley(DarkRecipe r)
		{
			var top = new CoinTop(new Vector2(204f, 165f), 168f, 46.5f, 7f);
			var m = new ChapterMap("alley", Skin(new Color(136, 140, 178), new Color(120, 124, 170), top),
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"###..............####",
				"##............k.G1###",
				"##...P........k.G1###",
				"###..............####",
				"#####################",
				"#####################")
			{ LightSize = 0.42f, LightTint = new Color(214, 218, 246) };
			m.Way('1', "dugout").Gate("crew", "* (There's a hand in it.)");
			m.Arrivals["1"] = new Vector2(290f, 175f);
			m.Behind(Own("FarAlley", far: 0.12f, sways: 1.5f), 210f, 262.5f);
			m.Hang(Own("StaffDoor"), 174f, 126f);
			Look(m, 174f, "* (STAFF ONLY.)", "* (There's a queue painted on the\nground, in case there's ever two.)", 45f, 126f);
			m.Hang(Own("Hole"), 339f, 189f);
			m.Stand(Own("Bins", 66, 12), 81f, 145.5f, true, "* (Two bins. Somebody's emptied one\ninto the other.)", "* (Nobody here can throw anything\naway.)");
			m.Stand(Own("Lamp", 18, 6), 255f, 138f, true, "* (A street lamp.)\n* (There isn't a street.)", "");
			m.Stand(Own("Boxed", 48, 12), 147f, 205.5f, true, "* (A cardboard box. THIS WAY UP.)\n* (It's upside down.)", "* (It says so on the bottom, too.)");
			var hand = new DarkScene("* (A hand comes up out of the hole.\nIt's holding a spoon.)", "* ???: Shh! Only one of us is down\nhere.", "* ???: No it isn't. It's 99. We took\nthe coat off for this.")
			{
				When = "!crew", Ask = "* ???: You're tall. Are you a\nprofessional?", Yes = "Yes", No = "I fell",
				IfYes = new DarkScene("* ???: Knew it.\n* (You hear 98 others say they\nknew it.)") { Sets = "crew" },
				IfNo = new DarkScene("* ???: You came in through the SKY.\nThat IS a professional.") { Sets = "crew" },
			};
			var known = new DarkScene("* (A hand comes up out of the hole.\nIt waves.)", "* ???: It's the professional! We\nput it all back so we could do it\nagain.", "* ???: Bring your hands. We've still\nonly got the spoon.") { When = "been&!crew", Sets = "crew" };
			m.Step('k', null, known, hand);
			return m;
		}

		/// <summary>The rows of a room like this, twelve high: floor between, two rows of 'V' over every gap, and a way out at each end.</summary>
		private static string[] Apart(int wide, ModelTable.Gap[] gaps, char left, char right, params (int x, int y, char c)[] marks)
		{
			var rows = Enumerable.Range(0, 12).Select(y => Enumerable.Repeat(y is >= 6 and <= 9 ? '.' : '#', wide).ToArray()).ToArray();
			for (int y = 0; y < 12; y++)
				for (int x = 0; x < wide; x++)
				{
					bool gone = gaps.Any(g => x * 20 >= g.From && x * 20 < g.To);
					if (gone)
						rows[y][x] = y == 9 ? 'V' : '#';
					else if (rows[y][x] == '.' && (x == 0 || x == wide - 1 || y == 6 && (x == 1 || x == wide - 2)))
						rows[y][x] = y is 8 or 9 ? x == 0 ? left : right : '#';
				}
			foreach ((int x, int y, char c) in marks)
				rows[y][x] = c;
			return rows.Select(row => new string(row)).ToArray();
		}

		/// <summary>The floors between the gaps, each on a stack of its own.</summary>
		private static CoinTop Islands(int wide, ModelTable.Gap[] gaps)
		{
			var tops = new List<CoinTop>();
			float from = 13.5f;
			foreach (float to in gaps.Select(g => g.From).Append(wide * 20f - 13.5f))
			{
				tops.Add(new CoinTop(new Vector2((from + to) / 2f, 165f), (to - from) / 2f, 48f, 9f));
				from = gaps.FirstOrDefault(g => g.From == to)?.To ?? from;
			}
			return tops[0] with { More = tops.Skip(1).ToArray(), Way = (x, y) => y is >= 160 and < 202 && (x < 40 || x > wide * 20 - 40) };
		}

		/// <summary>Something that's in the model as well.</summary>
		private static void Both(ChapterMap m, ModelTable model, string art, int width, int deep, float x, float bottom, string says, string more = "")
		{
			if (deep == 0)
			{
				m.Hang(Own(art), x, bottom);
				Look(m, x, says, more, width, 126f);
			}
			else
			{
				m.Stand(Own(art, width, deep), x, bottom, true, says, "");
				m.Things[^1] = m.Things[^1] with { More = more };
			}
			model.Mark(art, x, bottom);
		}

		private static readonly Color table = new(188, 132, 92);

		private static ChapterMap Dugout(DarkRecipe r)
		{
			var gaps = new ModelTable.Gap[] { new(240f, 320f, 2) };
			CoinTop top = Islands(21, gaps);
			var floor = new Color(184, 146, 128);
			var model = new ModelTable("dugout", new ModelTable.Thing[] { new("Spoon", 2) }, gaps, new[] { new Vector2(138f, 162f) }, top, floor, table)
			{
				How = new DarkScene("* SILVER 34: That's our model of the\nbank. It took us a year.", "* SILVER 34: It's a bit TOO good.\nMind your sleeves.", "* (Left and right to point. Z to\npick up and put down. Down to\nleave.)") { Sets = "how" },
				Done = new DarkScene("* SILVER 34: All we've ever done\nwith that spoon is dig.", "* SILVER 12: It's never done THAT."),
			};
			var m = new ChapterMap("dugout", OnWood(floor, new Color(150, 104, 84), top), Apart(21, gaps, '1', '2'))
				{ LightSize = 0.42f, LightTint = new Color(250, 222, 200) };
			m.Way('1', "alley").Way('2', "tunnel");
			m.Behind(Own("FarDugout", far: 0.12f, sways: 1.5f), 210f, 262.5f);
			m.With(model);
			Both(m, model, "Coat", 30, 9, 48f, 145.5f, "* (A coat on a hook. It looks lost\nwithout 99 people in it.)");
			Both(m, model, "Bunks", 60, 0, 361.5f, 126f, "* (A bunk bed. It's 99 bunks high.)", "* (You can't see the top. There's a\nvoice up there, wanting water.)");
			Copper(m, 1, 222f, 151.5f, new DarkScene("* SILVER 34: Spoon goes in the\nmodel. Model goes in the bank.\nIt's simple.") { When = "how" }, new DarkScene("* SILVER 34: Have a look at the\ntable. Don't breathe on it."));
			Copper(m, 0, 75f, 199.5f,
				new DarkScene("* SILVER 12: The little one? That's\nonly in there for scale.", "* SILVER 12: We glued it down. It\nkept wandering off.") { When = "how&!scale", Sets = "scale" },
				new DarkScene("* SILVER 12: Did 34 say hello?\n...No. Don't tell me."));
			return m;
		}

		private static ChapterMap Tunnel(DarkRecipe r)
		{
			const int wide = 29;
			var top = new CoinTop(new Vector2(290f, 162f), 277f, 45f, 9f, (x, y) => In(x, y, -1f, 141f, 60f, 180f) || In(x, y, 520f, 141f, 600f, 180f));
			var rows = Enumerable.Range(0, 12).Select(y => y is < 6 or > 9 ? new string('#', wide) : y is 7 or 8 ? "2" + new string('.', wide - 2) + "3" : "##" + new string('.', wide - 4) + "##").ToArray();
			rows[6] = rows[6][..25] + "c" + rows[6][26..];
			var m = new ChapterMap("tunnel", OnWood(new Color(170, 150, 112), new Color(136, 104, 76), top), rows) { Lively = true, LightSize = 0.44f, LightTint = new Color(246, 232, 200) };
			m.Way('2', "dugout").Way('3', "shift").Chests("hoard/tunnel");
			m.Behind(Own("FarTunnel", far: 0.12f, sways: 1.5f), 290f, 262.5f);
			m.Hang(Own("Tally"), 91.5f, 127.5f);
			Look(m, 91.5f, "* (Tally marks. Nine years of them.)", "* (Every fifth one's a little face.\nThey got worse at faces.)", 75f, 126f);
			m.Hang(Own("Up0"), 187.5f, 126f);
			Look(m, 187.5f, "* (A hole, going up. You put your\nhead through.)", "* (It's the lobby. They're still\nwaiting. You say sorry and come\nback down.)", 45f, 126f);
			m.Hang(Own("Up1"), 354f, 126f);
			Look(m, 354f, "* (Another one. You put your head\nthrough.)", "* (It's the sea.)\n* (They've crossed this one out.)", 45f, 126f);
			m.Hang(Own("Props"), 268.5f, 126f);
			Look(m, 268.5f, "* (Holding up the roof.)\n* (There isn't a roof.)", "", 60f, 126f);
			m.Stand(Own("Cart", 60, 12), 159f, 199.5f, true, "* (A cart full of dirt.)\n* (It's tagged. JUST IN CASE.)", "");
			m.Stand(Own("Sign", 33, 9), 442.5f, 144f, true, "* (An arrow. BANK.)\n* (The other arrow. MORE BANK.)", "");
			m.Stand(Own("Spoons", 33, 9), 486f, 198f, true, "* (A row of little crosses. Here\nlie the handles of spoons.)", "* (The last one says: SOON.)");
			Copper(m, 2, 318f, 196.5f, new DarkScene("* SILVER 71: Is it lunch?") { When = "!lunch", Sets = "lunch" }, new DarkScene("* SILVER 71: Wake me for lunch.\n* (It's asleep.)"));
			m.Foes.AddRange(RoomFoes.Pick(r, "tunnel", 4));
			return m;
		}

		private const string Past = "past|beat:Snout|spared:Snout";

		private static ChapterMap NightShift(DarkRecipe r)
		{
			// Not a guard to get past: one to keep talking, while ninety-nine coins go by behind him
			var top = new CoinTop(new Vector2(280f, 159f), 267f, 54f, 7f, (x, y) => In(x, y, -1f, 141f, 60f, 180f) || In(x, y, 500f, 141f, 570f, 180f));
			var m = new ChapterMap("shift", new BankSkin(BankFloor.Of(new Color(154, 144, 176)), top, new Color(168, 152, 196)) { Rope = new Vector2(519f, 180f), Shut = Own("Grille") },
				"############################",
				"############################",
				"############################",
				"############################",
				"############################",
				"############################",
				"###a.............e.......###",
				"3......k.................G4#",
				"3......k.................G4#",
				"###......................###",
				"####....................####",
				"############################")
			{ LightSize = 0.44f, LightTint = new Color(234, 224, 250) };
			m.Way('3', "tunnel").Way('4', "office").Gate(Past, "* (He'd hear you open it.)");
			m.Arrivals["4"] = new Vector2(480f, 172f);
			m.Behind(Own("FarShift", far: 0.12f, sways: 1.5f), 280f, 262.5f);
			for (int i = 0; i < 3; i++)
				m.Hang(Own("Night" + i), new[] { 105f, 252f, 402f }[i], 118.5f);
			Look(m, 105f, "* (Deposit boxes, asleep. They've\nbeen tucked in.)", "", 90f);
			Look(m, 252f, "* (One of them's snoring.)\n* (It's empty. It's very good at\nit.)", "", 90f);
			Look(m, 402f, "* (A box with a night light in.)", "* (It's fine. It just likes to know\nwhere the walls are.)", 90f);
			m.Stand(Own("Stool", 45, 9), 390f, 178.5f, true, "* (A stool, a flask, and a book.\nBEDTIME STORIES FOR ONE COIN.)", "");
			m.Hang(Own("Blanket"), 186f, 189f, "");
			var penny = new DarkCast { Key = "Penny", Kind = Penny, When = "hush&!went", Loose = true, Feet = m.Mark('a'), Facing = 1 };
			var other = new DarkCast { Key = "Penny2", Kind = Penny, When = "one&!went", Loose = true, Feet = m.Mark('a'), Facing = 1 };
			m.Cast.Add(penny);
			m.Cast.Add(other);
			var sneeze = new DarkScene("* (You sneeze. It goes CLANG.)", "* SGT. SNOUT: Bless you!\nWrap up warm.", "* (That's the last of them. The lock\nclicks, very politely.)") { Sets = "past&went" };
			var bank = new DarkScene("* SGT. SNOUT: The BANK said that?\nThe bank's never said anything!", "* SGT. SNOUT: IT'S AWAKE! ALARM!\n* (The alarm is also him.)") { Sets = "went", Fights = true };
			DarkScene Drops() => new("* (Clink clink clink. CLANG.)", "* SGT. SNOUT: ...THAT wasn't her.")
			{
				Moves = new[] { DarkMove.Walk("Penny2", 'e', 2.4f), DarkMove.Turn("Snout", 1), DarkMove.Wait(20), DarkMove.Turn("Snout", -1) },
				Ask = "* SGT. SNOUT: What went clang?", Yes = "Me", No = "The bank", IfYes = sneeze, IfNo = bank,
			};
			Place(m, new DarkCast
			{
				Key = "Snout", Kind = Snout, When = "!beat:Snout", Feet = new Vector2(342f, 168f),
				Scenes = new[]
				{
					new DarkScene("* SGT. SNOUT: That's the best night\nshift I've ever had.") { When = "spared:Snout" },
					new DarkScene("* SGT. SNOUT: Goodnight, citizen.\n* (Clink.)\n* SGT. SNOUT: She says it too.") { When = "past" },
					new DarkScene("* SGT. SNOUT: The bank TALKED!") { When = "went", Fights = true },
					new DarkScene("* SGT. SNOUT: Halt! It's three in\nthe morning! Business?")
					{
						When = "hush", Ask = "* (34 is behind him, waving.)", Yes = "Just a chat", No = "No",
						IfNo = new DarkScene("* SGT. SNOUT: Then have none of it\nmore quietly."),
						IfYes = new DarkScene("* SGT. SNOUT: ...With ME?", "* SGT. SNOUT: Nobody's ever up. I\ntell her stories. She knows how\nthey all end.")
						{
							Sets = "one",
							Then = new DarkScene("* (Clink clink clink clink clink.)", "* SGT. SNOUT: Did you hear that?")
							{
								Moves = new[] { DarkMove.Walk("Penny", 'e', 1.8f), DarkMove.Turn("Snout", 1), DarkMove.Wait(20), DarkMove.Turn("Snout", -1) },
								Ask = "* (He puts a hoof on his slot.)", Yes = "Your coin", No = "My coins",
								IfYes = new DarkScene("* SGT. SNOUT: Is she cold? She\nsounds cold.", "* SGT. SNOUT: ...She's fine.\nShe's excited. We've got a guest.") { Then = Drops() },
								IfNo = new DarkScene("* SGT. SNOUT: You've got MORE than\none?", "* SGT. SNOUT: Do they get on?") { Then = Drops() },
							},
						},
					},
					new DarkScene("* SGT. SNOUT: ...and the little\ncoin was never spent. The end."),
				},
			});
			m.Step('k', null, new DarkScene("* SGT. SNOUT: All quiet, coin.", "* SGT. SNOUT: I SAID, all quiet.\n* (Clink.)\n* SGT. SNOUT: Thank you.", "* (Psst. It's 34, by the wall. He\npoints at him. He makes a mouth\nwith his hand.)") { When = "!hush", Sets = "hush" });
			return m;
		}

		/// <summary>Which gaps are long: every one of them needs something out of a gap that's been crossed already.</summary>
		private static readonly int[][] gone = { new[] { 2, 1, 2 }, new[] { 2, 2, 1 }, new[] { 1, 2, 1 }, new[] { 2, 1, 1 }, new[] { 1, 1, 2 } };

		private static ChapterMap Office(DarkRecipe r)
		{
			int[] needs = gone[r.Dice("hoard/office").Next(gone.Length)];
			var gaps = new ModelTable.Gap[3];
			float x = 240f;
			for (int g = 0; g < 3; x += new[] { 220f, 100f, 0f }[g], g++)
				(gaps[g], x) = (new(x, x + needs[g] * 40f, needs[g]), x + needs[g] * 40f);
			int wide = (int)(gaps[2].To / 20f) + 8;
			CoinTop top = Islands(wide, gaps);
			var floor = new Color(150, 168, 132);
			float second = gaps[0].To + 110f, third = gaps[1].To + 50f, last = gaps[2].To + 72f;
			var model = new ModelTable("office", new ModelTable.Thing[] { new("Seven", 1), new("Spoon", 2) }, gaps, new[] { new Vector2(138f, 162f), new Vector2(second, 162f) }, top, floor, table)
			{
				How = new DarkScene("* SILVER 7: I'm not in this one as a\npiece. I'm in it as a FLOOR.", "* SILVER 7: I've always wanted to be\nbigger.") { Sets = "seven" },
				Wrong = new[]
				{
					new DarkScene("* SILVER 7: I'm not long enough for\nthat one. It's nobody's fault.", "* SILVER 7: The spoon is. Ask the\nspoon.") { When = "missed:office>=3" },
					new DarkScene("* (He's back in the tray.)\n* SILVER 7: Let's do that again.\nLet's never do that again.") { When = "missed:office>=2" },
					new DarkScene("* (He falls for quite a while.)", "* (Clink.)"),
				},
			};
			var m = new ChapterMap("office", new BankSkin(BankFloor.Of(floor), top, new Color(168, 184, 140)) { Rope = new Vector2(last + 24f, 126f), Shut = Own("VaultShut") }, Office(wide, gaps))
				{ LightSize = 0.46f, LightTint = new Color(232, 242, 210) };
			m.Way('4', "shift").Way('5', "emptied").Gate("inside", "* (A vault door as thick as you\nare. It's a bit cold.)");
			m.Arrivals["5"] = new Vector2(last + 24f, 146f);
			m.Behind(Own("FarOffice", far: 0.12f, sways: 1.5f), wide * 10f, 262.5f);
			m.With(model);
			Both(m, model, "Removed", 33, 9, 48f, 208.5f, "* (FLOOR REMOVED FOR SAFE KEEPING.)\n* (It was getting worn.)");
			Both(m, model, "Portrait", 45, 0, second, 76.5f, "* (His portrait. He's had it painted\nlooking full.)");
			Both(m, model, "Desk", 63, 12, third, 145.5f, "* (His desk. IN. OUT. LATER.)", "* (LATER goes up to the ceiling.\nOUT's got a spider in it.)");
			m.Hang(Own("VaultOpen"), last + 24f, 126f);
			model.Mark("VaultShut", last + 24f, 126f);
			Copper(m, 4, 219f, 199.5f, new DarkScene("* SILVER 34: Two bits of bridge and\nthree holes.", "* SILVER 34: We had a vote. We\ndecided it's your problem.") { When = "missed:office<2" }, new DarkScene("* SILVER 34: Do you still NEED the\none behind you?"));
			Place(m, new DarkCast
			{
				Key = "Turnkey", Kind = Turnkey, When = "", Feet = new Vector2(last - 27f, 157.5f),
				Scenes = new[]
				{
					new DarkScene("* TURNKEY: Go on. I'll be here. On\nthe inside. Of the outside.") { When = "inside" },
					new DarkScene("* TURNKEY: I'm the inside man. I'm\ninside. That's all I agreed to.", "* TURNKEY: You want the vault.\nThey all want the vault.")
					{
						Ask = "* (He looks at the door, and then\nat you.)", Yes = "Open it", No = "Is it hard?",
						IfYes = new DarkScene("* TURNKEY: It IS open. It's always\nbeen open. I leaned on it once.", "* TURNKEY: Don't tell them. They\ndug for nine YEARS.") { Sets = "inside" },
						IfNo = new DarkScene("* TURNKEY: It's not even shut. I\nleaned on it once.", "* TURNKEY: Please don't tell them.\nThey're so proud of the tunnel.") { Sets = "inside" },
					},
				},
			});
			return m;
		}

		/// <summary>The office's rows: the way on is in the wall at the back.</summary>
		private static string[] Office(int wide, ModelTable.Gap[] gaps)
		{
			string[] rows = Apart(wide, gaps, '4', '.');
			int door = (int)((gaps[2].To + 72f + 24f) / 20f);
			for (int y = 0; y < rows.Length; y++)
			{
				char[] row = rows[y].ToCharArray();
				row[^1] = row[^2] = '#';
				if (y is 4 or 5)
					row[door] = row[door - 1] = y == 4 ? '5' : 'G';
				rows[y] = new string(row);
			}
			return rows;
		}

		private static ChapterMap Emptied(DarkRecipe r)
		{
			var gaps = new ModelTable.Gap[] { new(240f, 320f, 2) };
			CoinTop two = Islands(35, gaps);
			var floor = new Color(148, 162, 200);
			var crew = new DarkCast
			{
				Key = "Crew", Kind = Crew, When = "argued&!beat:Crew", Feet = new Vector2(468f, 175.5f),
				Scenes = new[]
				{
					new DarkScene("* MR. SILVER: I had a thought just\nnow.", "* MR. SILVER: Nobody argued.") { When = "silver" },
					new DarkScene("* MR. SILVER: Motion carried! We're\ngoing out! All of us!", "* MR. SILVER: What was the motion?\n* (Nobody wrote it down.)")
					{
						When = "spared:Crew", Ask = "* (There's 99 of them. You've got\na copper.)", Yes = "Give it", No = "Keep it",
						IfYes = new DarkScene("* (Clink.)", "* (99 coppers hold their breath.)", "* MR. SILVER: ...I'm silver.", "* MR. SILVER: I'm REAL silver! Did\nyou hear that? Did...", "* MR. SILVER: Hello?") { Sets = "silver" },
						IfNo = new DarkScene("* MR. SILVER: Good. We'd have had to\nvote on it."),
					},
					new DarkScene("* MR. SILVER: Order! ORDER!\n* (Somebody's biting somebody.)") { Fights = true },
				},
			};
			var model = new ModelTable("emptied", Array.Empty<ModelTable.Thing>(), gaps, new[] { new Vector2(138f, 162f) }, two, floor, table)
			{
				Self = true, DoneBy = crew,
				How = new DarkScene("* (The tray's empty. There's a note.\nGONE AHEAD. LOVE, 99.)", "* (The glue's come off the little\none.)") { Sets = "glue" },
				Done = new DarkScene("* SILVER 34: Look at it. It's so...", "* SILVER 12: Empty. It's empty.", "* SILVER 34: We dug for nine years.\nWith a SPOON.", "* SILVER 12: I say we go home.", "* SILVER 34: I say we go OUT.", "* (They vote. It's 49 to 49, and one\nof them's asleep.)")
					{ Then = new DarkScene("* (They get in the coat, to have it\nout properly.)") { Sets = "argued", Fights = true } },
			};
			string[] rows = Apart(35, gaps, '5', '.');
			for (int y = 0; y < rows.Length; y++)
				rows[y] = rows[y][..^2] + (y == 4 ? "##" : "##");
			rows[4] = rows[4][..28] + "66" + rows[4][30..];
			rows[5] = rows[5][..28] + "GG" + rows[5][30..];
			var m = new ChapterMap("emptied", new BankSkin(BankFloor.Of(floor), two, new Color(164, 176, 216)) { Rope = new Vector2(580f, 126f), Shut = Own("BackShut") }, rows)
				{ LightSize = 0.5f, LightTint = new Color(210, 220, 250) };
			m.Way('5', "office").Way('6', "dawn").Gate(CrewDone, "* (The way out. They'd rather settle\nthis first.)");
			m.Arrivals["6"] = new Vector2(580f, 146f);
			m.Behind(Own("FarEmptied", far: 0.12f, sways: 1.5f), 350f, 262.5f);
			m.With(model);
			Both(m, model, "Shelf", 105, 0, 402f, 126f, "* (Shelves, for the fortune.)", "* (There's a mark in the dust, for\nwhere the bigger shelf goes.)");
			Both(m, model, "Throne", 39, 9, 516f, 144f, "* (A little chair, to sit and look\nat it from.)", "* (The seat's worn right through.)");
			m.Hang(Own("BackOpen"), 580f, 126f);
			model.Mark("BackShut", 580f, 126f);
			Place(m, crew);
			var looking = new[] { new DarkScene("* (It's looking at the shelves.)") };
			foreach (var (n, x, y) in new[] { (0, 441f, 153f), (1, 477f, 168f), (2, 453f, 186f), (3, 501f, 198f) })
				Place(m, new DarkCast { Key = "Crowd" + n, Kind = Penny, When = "!argued", Feet = new Vector2(x, y), Facing = n % 2 == 0 ? 1 : -1, Scenes = looking });
			Place(m, new DarkCast { Key = "TheRest", Kind = Queue, When = "!argued", Feet = new Vector2(640.5f, 171f), Facing = 1, Scenes = new[] { new DarkScene("* (The other 95.)\n* (They're all pushing to see.)") } });
			Place(m, new DarkCast
			{
				Key = "Brimful", Kind = new FoeKind { Key = "Brimful", Name = "MR. BRIMFUL", Sprite = Art + "Brimful", Fight = () => new BrimfulEnemy() }, When = CrewDone, Feet = new Vector2(393f, 157.5f), Facing = 1,
				Scenes = new[]
				{
					new DarkScene("* MR. BRIMFUL: 96... 97... no.\nStand STILL.") { When = "counted&!silver&spared:Crew" },
					new DarkScene("* MR. BRIMFUL: One.", "* MR. BRIMFUL: ...That's one more\nthan I've ever got to.") { When = "silver" },
					new DarkScene("* MR. BRIMFUL: Who's there? It's\nALL here! Don't look!", "* MR. BRIMFUL: ...Wait. There's money\nin here.", "* MR. BRIMFUL: There's 99 of it!\nWould they mind? Just once?", "* MR. BRIMFUL: One. Two. Three...") { When = "spared:Crew", Sets = "counted" },
					new DarkScene("* MR. BRIMFUL: I heard a clink.\nWas there money in here?", "* (He looks on every shelf.)"),
				},
			});
			return m;
		}

		private static ChapterMap Dawn(DarkRecipe r)
		{
			var top = new CoinTop(new Vector2(210f, 147f), 150f, 63f, 2.4f, (x, y) => In(x, y, 184f, 147f, 236f, 260f));
			var m = new ChapterMap("dawn", new BankSkin(BankFloor.Of(new Color(196, 164, 186)), top, new Color(210, 172, 190)) { Light = new Vector2(210f, 100f) },
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#######.ffFff.#######",
				"#####...........#####",
				"####.............####",
				"####.............####",
				"#####.W.........#####",
				"######.........######",
				"#########...#########",
				"#########666#########")
			{ LightSize = 0.46f, LightTint = new Color(255, 226, 226) };
			m.Way('6', "emptied");
			m.Behind(Own("FarDawn", far: 0.12f, sways: 1.5f), 210f, 262.5f);
			m.Stand(Own("Bench", 57, 9), 108f, 132f, true, "* (A bench. IN MEMORY OF SITTING\nDOWN.)", "");
			m.Stand(Own("Spoil", 57, 12), 318f, 135f, true, "* (All the dirt they ever dug. It\nnever got smaller.)", "* (Somebody's put a flag on top. It's\na spoon.)");
			Place(m, new DarkCast
			{
				Key = "SilverOut", Kind = Silver, When = "spared:Crew", Feet = new Vector2(282f, 171f),
				Scenes = new[]
				{
					new DarkScene("* SILVER 34: Do you know how QUIET\nit is in there?", "* SILVER 100: Hello! I'm new!") { When = "broken" },
					new DarkScene("* MR. SILVER: It's nice, being one\nthing. I don't have to ask.", "* MR. SILVER: ...")
					{
						When = "silver", Ask = "* MR. SILVER: Can you break a\nsilver?", Yes = "I can", No = "Not on me",
						IfYes = new DarkScene("* (You count out a hundred coppers.\nThey all talk at once.)") { Sets = "broken" },
						IfNo = new DarkScene("* MR. SILVER: No, no. It was only a\nthought. My own one."),
					},
					new DarkScene("* MR. SILVER: Outside won, 98 to\none. 71 voted for lunch."),
				},
			});
			RoomObject kept = Kept(r, 0);
			PutKept(m, 'W', kept, new DarkScene($"* (Your {kept?.Label}.\nIt was the getaway driver.)", "* (Nobody told it they'd be walking.)"),
				new DarkScene("* (Wheel tracks. Somebody was meant\nto drive.)"));
			return m;
		}
	}
}
