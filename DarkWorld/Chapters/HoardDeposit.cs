using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// The Hoard's other map. Here they aren't a customer: they're what somebody put away, with a tag on, and the staff keep
	/// kindly filing them. They climb out of a drawer, get about by the tubes, and take the tag off to be let out.
	/// </summary>
	public sealed partial class TheHoard
	{
		private static readonly int[] drawers = { 41, 57, 63, 74 };
		/// <summary>The number on the tag; next door is one more.</summary>
		private static int Drawer(DarkRecipe r) => r.Dice("hoard/drawer").Pick(drawers.ToList());

		private static DarkPlace Deposit(DarkRecipe r) => new("drawer", new List<DarkMap> { InDrawer(r), Shelf(r), Sorting(r), Gloves(r), Dispatch(r), Behind(r), FrontDoors(r), Outside(r) });

		private static readonly Color brass = new(176, 124, 76), shine = new(232, 224, 176);

		/// <summary>Floor between here and there. The walkways between the tubes' floors only come down once those are done.</summary>
		private static bool In(int x, int y, float x0, float y0, float x1, float y1) => x >= x0 && x < x1 && y >= y0 && y < y1;

		private static BankSkin Skin(Color floor, Color ridge, CoinTop top) => new(BankFloor.Of(floor), top, ridge);
		private static BankSkin OnWood(Color floor, Color wood, CoinTop top) => new(BankFloor.Of(floor), top, wood) { Edge = (x, down) => CoinTop.Plank(wood, x, down) };

		private static ChapterMap InDrawer(DarkRecipe r)
		{
			int n = Drawer(r);
			var top = new CoinTop(new Vector2(201f, 165f), 105f, 45f, 9f, (x, y) => In(x, y, 294f, 141f, 420f, 180f));
			var m = new ChapterMap("drawer", OnWood(new Color(176, 148, 184), new Color(140, 100, 150), top),
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#####........k.######",
				"#####....P...k......1",
				"#####........k......1",
				"#####........k.######",
				"#####################",
				"#####################")
			{ LightSize = 0.4f, LightTint = new Color(232, 210, 246) };
			m.Way('1', "shelf");
			m.Behind(Own("FarDrawer", far: 0.12f, sways: 1.5f), 210f, 262.5f);
			m.Hang(Own("Drawer" + n), 201f, 126f);
			Look(m, 201f, $"* (A drawer, from the inside.\nIt says {n}, backwards.)", "* (The keyhole's as big as your\nhead.)", 90f, 126f);
			m.Hang(Own("Ruler"), 361.5f, 180f);
			m.Hang(Own("Pin"), 171f, 196.5f, "* (A safety pin. Somebody undid it.\nIt wasn't you.)");
			m.Stand(Own("Matchbox", 72, 15), 141f, 163.5f, true, "* (A matchbox with the covers\nturned down. It's still warm.)", "");
			m.Stand(Own("Button", 39, 9), 258f, 196.5f, true, "* (A spare button. It's for a coat\nthat's gone.)", "");
			// Next door, through the wood. They never see who it is till later
			var knock = new[]
			{
				new DarkScene($"* (There's a tag on your toe.)\n* ({n}. RETURNED.)", $"* ???: {n}? AGAIN? You got OUT, and\nyou came BACK?", "* ???: Tell me all of it. Slowly.\nNo, I'll wait. I'm good at it.") { When = "been&!knock", Sets = "knock" },
				new DarkScene($"* (There's a tag on your toe.)\n* ({n}. JUST IN CASE.)", $"* ???: Is somebody in {n}? There's\nnever anybody in {n}!", $"* ???: I'm {n + 1}!")
				{
					When = "!knock", Sets = "knock", Ask = "* ???: What are you for?", Yes = "Fighting", No = "Not sure",
					IfYes = new DarkScene("* ???: Ooh. They'll save you for\na BIG one. You'll be here ages!"),
					IfNo = new DarkScene("* ???: That's fine! I know what\nI'm for, and look at me."),
				},
				new DarkScene("* (You knock on the wood.)\n* ???: Occupied! ...I've always\nwanted to say that."),
			};
			m.Step('k', null, knock[0], knock[1]);
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(99f, 168f, 18f, 27f)) { Scenes = knock });
			return m;
		}

		private static ChapterMap Shelf(DarkRecipe r)
		{
			int n = Drawer(r);
			var top = new CoinTop(new Vector2(315f, 159f), 303f, 45f, 9f, (x, y) => In(x, y, -1f, 141f, 60f, 180f) || In(x, y, 570f, 141f, 700f, 180f));
			var m = new ChapterMap("shelf", OnWood(new Color(204, 168, 128), new Color(168, 112, 76), top),
				"################################",
				"################################",
				"################################",
				"################################",
				"################################",
				"################################",
				"##............................##",
				"1..............................2",
				"1..............................2",
				"##............................##",
				"################################",
				"################################")
			{ Lively = true, LightSize = 0.42f, LightTint = new Color(255, 226, 184) };
			m.Way('1', "drawer").Way('2', "sorting");
			m.Behind(Own("FarShelf", far: 0.12f, sways: 1.5f), 315f, 262.5f);
			// All of it's the size it is upstairs, and they aren't
			void Big(string art, float x, float wide, string says, string more = "")
			{
				m.Hang(Own(art), x, 126f);
				Look(m, x, says, more, wide, 126f);
			}
			Big("Clock", 78f, 54f, "* (An alarm clock. It went off nine\nyears ago.)", "* (It's stopped shouting. It still\nmeans it.)");
			Big("Jar", 174f, 60f, "* (A jar. FOR SPARE JARS.)");
			Big("Boot", 270f, 72f, "* (One boot, as big as a house.)", "* (Somebody's looking for this.\nSomebody's hopping.)");
			Big("JarLit", 366f, 60f, "* (There's a light on in there.)", "* JAR: Occupied.");
			Big("Cup", 462f, 66f, "* (The good cup. It's got a crack\nfrom being kept safe.)");
			Big("Spool", 552f, 48f, "* (Red thread, miles of it.)\n* (It goes down over the edge.)", "* (Somewhere down there it's holding\na sock together.)");
			Place(m, new DarkCast
			{
				Key = "Snout", Kind = Snout, When = "!beat:Snout", Feet = new Vector2(411f, 169.5f),
				Scenes = new[]
				{
					new DarkScene("* SGT. SNOUT: I put a cushion in.\nIt isn't regulation.", "* SGT. SNOUT: Don't tell the jars.") { When = "spared:Snout|cushion" },
					new DarkScene("* SGT. SNOUT: Jar. Jar. Boot. Jar.", "* SGT. SNOUT: ...That one had legs.", $"* SGT. SNOUT: You! {n}! Back in\nyour drawer!")
					{
						When = "!met:Snout", Sets = "met:Snout",
						Ask = "* SGT. SNOUT: Is it the drawer?\nIs it too small?", Yes = "A bit", No = "I'm leaving",
						IfYes = new DarkScene("* SGT. SNOUT: I can get a cushion.\nWait here. Not HERE. In there.") { Sets = "cushion" },
						IfNo = new DarkScene("* SGT. SNOUT: LEAVING? Nothing\nleaves! It's in the NAME!\n* (There's no name.)") { Fights = true },
					},
					new DarkScene("* SGT. SNOUT: Jar. Boot. YOU.") { Fights = true },
				},
			});
			m.Foes.AddRange(RoomFoes.Pick(r, "shelf", 5));
			return m;
		}

		/// <summary>One bit of floor with a tube on it.</summary>
		private static CoinTop Bit(float x, float y, float across, float down) => new(new Vector2(x, y), across, down, 3.2f);

		private static ChapterMap Sorting(DarkRecipe r)
		{
			// Three bits of floor, one flap. The first ride's always wrong
			bool Done() => DarkStory.Is("solved:sorting");
			var top = new CoinTop(new Vector2(78f, 186f), 66f, 30f, 3.2f, (x, y) => In(x, y, -1f, 162f, 30f, 198f) || In(x, y, 370f, 162f, 430f, 198f) || Done() && (In(x, y, 130f, 180f, 312f, 216f) || In(x, y, 180f, 100f, 219f, 216f)))
				{ More = new[] { Bit(199.5f, 82.5f, 60f, 25.5f), Bit(340.5f, 186f, 48f, 30f) } };
			var m = new ChapterMap("sorting", Skin(new Color(140, 182, 180), new Color(150, 200, 192), top),
				"#####################",
				"#####################",
				"#####################",
				"#######......########",
				"#######....c.########",
				"#########VV##########",
				"#########VV##########",
				"#########VV##########",
				"2......##VV####.....3",
				"2......VVVVVVVV.....3",
				"#......VVVVVVVV....##",
				"#####################")
			{ LightSize = 0.4f, LightTint = new Color(206, 240, 236) };
			m.Way('2', "shelf").Way('3', "gloves").Chests("hoard/tubes");
			m.Start = new Vector2(60f, 178f);
			m.Behind(Own("FarTubes", far: 0.12f, sways: 1.5f), 200f, 262.5f);
			m.With(TubeNet.Small("sorting", r.Dice("hoard/sorting"), new(60f, 160f), new(199.5f, 60f), new(340.5f, 160f), new(130.5f, 107.5f), new Color(56, 100, 116), shine, brass));
			Place(m, new DarkCast
			{
				Key = "Turnkey", Kind = Turnkey, When = "", Feet = new Vector2(120f, 190.5f),
				Scenes = new[]
				{
					new DarkScene("* TURNKEY: You went IN them. And\nyou've still got all your arms.") { When = "solved:sorting" },
					new DarkScene("* TURNKEY: Those holes go places.\nI don't like that in a hole.", "* TURNKEY: One pip, one flap. I\nwrote it down so I'd never have\nto go and look.") { When = "!met:Turnkey", Sets = "met:Turnkey" },
					new DarkScene("* TURNKEY: Pull the lever THEN get\nin. Not that I'd know.", "* TURNKEY: Not that I've dreamed\nabout it."),
				},
			});
			return m;
		}

		private static ChapterMap Gloves(DarkRecipe r)
		{
			int n = Drawer(r);
			var top = new CoinTop(new Vector2(210f, 162f), 132f, 51f, 2f, (x, y) => In(x, y, -1f, 141f, 120f, 180f) || In(x, y, 300f, 141f, 430f, 180f));
			var m = new ChapterMap("gloves", Skin(new Color(158, 168, 124), new Color(170, 180, 124), top),
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"######.........######",
				"3...................4",
				"3...................4",
				"######.........######",
				"#####################",
				"#####################")
			{ LightSize = 0.42f, LightTint = new Color(236, 242, 204) };
			m.Way('3', "sorting").Way('4', "dispatch");
			m.Behind(Own("FarGloves", far: 0.12f, sways: 1.5f), 210f, 262.5f).Behind(Own("Heap"), 195f, 132f);
			Look(m, 195f, "* (Single gloves. All the ones that\never got lost.)", "* (They're warm. They've been\nholding each other.)", 150f, 126f);
			m.Stand(Own("Pointer", 27, 9), 312f, 138f, true, "* (This one knows the way out.)\n* (It's never been.)", "");
			Place(m, new DarkCast
			{
				Key = "Sip", Kind = Sip, When = "", Feet = new Vector2(165f, 171f), Facing = 1,
				Scenes = new[]
				{
					new DarkScene($"* LAST SIP: {n}! It's me, {n + 1}!\nYou're so much taller than your\nknock.", "* GLOVE: Is that my other one?", "* LAST SIP: That's a whole person.", "* GLOVE: Does it have a spare?") { When = "!met:Sip", Sets = "met:Sip" },
					new DarkScene("* LAST SIP: They sent me here by\nmistake. They said sorry! To ME!") { When = "!sip:sorry", Sets = "sip:sorry" },
					new DarkScene("* LAST SIP: If you find the door,\ndon't hold it for me. I mean it.", "* GLOVE: I can't hold anything.\nI'd need the other one."),
				},
			});
			m.Stand(Own("Glove", 24, 9), 219f, 172.5f, true, "", "");
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(204f, 160f, 30f, 16f))
			{
				Scenes = new[]
				{
					new DarkScene("* (Hold its hand?)") { When = "!glove", Ask = "* GLOVE: Are you a left?", Yes = "Yes", No = "I'm a whole", IfYes = new DarkScene("* GLOVE: Me too.\n* (You both think about that.)") { Sets = "glove" }, IfNo = new DarkScene("* GLOVE: Show-off.") { Sets = "glove" } },
					new DarkScene("* GLOVE: I had a hand once. It took\nme everywhere."),
				},
			});
			return m;
		}

		private static ChapterMap Dispatch(DarkRecipe r)
		{
			// Five of them and three flaps, all on one screen. He's gone to work one coin to a floor
			bool Done() => DarkStory.Is("solved:dispatch");
			// (All of it in 231 high, which is what a screen shows)
			var at = new[] { new Vector2(60f, 188.5f), new Vector2(60f, 82.5f), new Vector2(199.5f, 188.5f), new Vector2(340.5f, 82.5f), new Vector2(340.5f, 188.5f) };
			CoinTop Floor(Vector2 v) => Bit(v.X, v.Y, 49.5f, v.Y < 100f ? 22.5f : 31.5f);
			var top = new CoinTop(at[0], 49.5f, 31.5f, 3.2f, (x, y) => In(x, y, -1f, 181f, 24f, 217f) || In(x, y, 376f, 181f, 430f, 217f)
				|| Done() && (In(x, y, 90f, 181f, 310f, 217f) || In(x, y, 21f, 90f, 58f, 180f) || In(x, y, 342f, 90f, 379f, 180f))) { More = at.Skip(1).Select(Floor).ToArray() };
			var m = new ChapterMap("dispatch", Skin(new Color(132, 160, 190), new Color(146, 180, 208), top),
				"#####################",
				"#####################",
				"#####################",
				"#....##########....##",
				"#....##########....##",
				"##V##############V###",
				"##V##############V###",
				"##V##############V###",
				"#....###....###....##",
				"4....VVV....VVV.....5",
				"4....VVV....VVV.....5",
				"#####################")
			{ LightSize = 0.42f, LightTint = new Color(204, 222, 246) };
			m.Way('4', "gloves").Way('5', "behind");
			m.Start = new Vector2(40f, 185f);
			m.Behind(Own("FarLabels", far: 0.05f, sways: 1.5f), 200f, 258f);
			m.With(TubeNet.Big("dispatch", r.Dice("hoard/dispatch"), new TubeNet.Stop[] { new(60f, 160f), new(60f, 61.5f), new(199.5f, 160f), new(340.5f, 61.5f), new(340.5f, 160f) },
				new Vector2[] { new(130.5f, 73.5f), new(199.5f, 73.5f), new(270f, 73.5f) }, new Color(56, 84, 124), shine, brass));
			// By the order they get to them, and not by where he is, since nobody knows which way round they'll go
			for (int i = 0; i < at.Length; i++)
			{
				string here = "coin:" + i;
				// (Upstairs in front of the door, clear of the levers on both sides of it)
				float side = i is 1 or 3 ? 0f : i == 4 ? -24f : 24f;
				m.Stand(Own("Copper" + i, 18, 6), at[i].X + side, at[i].Y + 13.5f, true, "", "");
				m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(at[i].X + side - 12f, at[i].Y - 1.5f, 24f, 18f))
				{
					Scenes = new[]
					{
						new DarkScene("* (It's counting, quietly.)\n* (At 99 it starts again.)") { When = here },
						new DarkScene("* MR. SILVER: One of us at every\nstop. We've never been so far\napart. It's horrible.") { When = "!coins:1", Sets = "coins:1&" + here },
						new DarkScene("* SILVER 34: Tell 12 I said hello.") { When = "!coins:2", Sets = "coins:2&" + here },
						new DarkScene("* SILVER 12: 34 said that?\nOut loud?") { When = "!coins:3", Sets = "coins:3&" + here },
						new DarkScene("* (34's leaning out of the tube.)")
						{
							When = "!coins:4", Sets = "coins:4&" + here, Ask = "* SILVER 34: Well? What did he say?", Yes = "Hello", No = "Nothing",
							IfYes = new DarkScene("* SILVER 34: He's NEVER said\nhello. I'm going over there."),
							IfNo = new DarkScene("* SILVER 34: That's him. That's\nexactly him. I'm going over."),
						},
						new DarkScene("* SILVER 71: Is it lunch?\nWhich of us has the lunch?"),
					},
				});
			}
			return m;
		}

		private static ChapterMap Behind(DarkRecipe r)
		{
			int n = Drawer(r);
			var top = new CoinTop(new Vector2(210f, 180f), 183f, 45f, 9f, (x, y) => In(x, y, -1f, 162f, 60f, 198f) || In(x, y, 360f, 162f, 430f, 198f));
			var m = new ChapterMap("behind", new BankSkin(BankFloor.Of(new Color(118, 150, 134)), top, new Color(122, 160, 138)) { Rope = new Vector2(385.5f, 198f), Shut = Own("Flapdoor") },
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"##.................##",
				"5..................G6",
				"5...............S..G6",
				"##................###",
				"#####################")
			{ LightSize = 0.42f, LightTint = new Color(212, 238, 220) };
			m.Way('5', "dispatch").Way('6', "doors").Gate("solved:out", $"* (The flap's down. It says {n}'s\nstill in {n}.)");
			m.Behind(Own("FarBack", far: 0.12f, sways: 1.5f), 210f, 262.5f);
			m.Arrivals["6"] = new Vector2(366f, 182f);
			// The tag's homesick. It has to go round the loop and be let out of it the other way
			Vector2[] away = { new(60f, 76.5f), new(60f, -12f) }, round = { new(231f, 27f), new(310.5f, 27f), new(310.5f, 118.5f), new(231f, 118.5f) };
			var refused = new DarkScene("* (It sniffs your tag.)\n* (It spits you out.)")
			{
				Then = new DarkScene($"* ({n} GOES IN {n}.)")
				{
					Ask = "* (Take the tag off?)", Yes = "Take it off", No = "Leave it",
					IfYes = new DarkScene("* (There's a pale ring where the\ntag was.)", "* (No tube's going to take you now.\nBut it'd take the tag.)") { Sets = "untagged" },
				},
			};
			m.With(TubeNet.Loop("out", new(150f, 140f), new(150f, 76.5f), new(231f, 76.5f), away, round, new Color(48, 88, 84), shine, brass, "untagged", refused, DrawTag));
			((TubeNet)m.Gadgets[^1]).Done = new DarkScene("* (A bell, a long way up.)", $"* SGT. SNOUT: {n}'s checked out!\nOpen the doors!", "* SGT. SNOUT: Don't look at me.\nI'm not crying, that's the coin.");
			m.Stand(Own("Backside", 120, 15), 318f, 160.5f, true, "* (The counter, from the side with\nthe lunch in it.)", "");
			m.Stand(Own("Book", 33, 9), 267f, 213f, true, "", "");
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(249f, 201f, 36f, 15f))
			{
				Scenes = new[]
				{
					new DarkScene($"* (It's your handwriting.)\n* (You'd know that {n / 10} anywhere.)") { When = "book" },
					new DarkScene("* (Everybody who's ever left\nsomething. It's a long book.)"),
				},
			});
			Place(m, new DarkCast
			{
				Key = "Silver", Kind = Silver, When = "", Feet = new Vector2(220.5f, 177f), Facing = -1,
				Scenes = new[]
				{
					new DarkScene("* MR. SILVER: We hope it's nice.\nWherever you're not in a drawer.") { When = "solved:out" },
					new DarkScene("* MR. SILVER: It's homesick.\nGive it a turn round the loop.", "* MR. SILVER: 34 says turn it while\nit's in there. 12 says hello.") { When = "untagged" },
					new DarkScene("* MR. SILVER: Leaving? Then we need\nwhoever left you here.", "* (He turns the pages. It takes 98\nof him. There's a gap.)", $"* MR. SILVER: Here. {n}. That's\nfunny.\n* (He turns the book round.)", "* (It's your handwriting.)") { When = "!book", Sets = "book" },
					new DarkScene("* MR. SILVER: The tube there says\nOUT. We've never dared."),
				},
			});
			return m;
		}

		/// <summary>It, on its way round without them: paper, a hole, a bit of string.</summary>
		private static void DrawTag(Vector2 at)
		{
			float x = (float)Math.Floor(at.X / 1.5f) * 1.5f, y = (float)Math.Floor(at.Y / 1.5f) * 1.5f;
			DrDraw.Rect(x - 7.5f, y - 6f, 15f, 12f, new Color(26, 20, 40));
			DrDraw.Rect(x - 6f, y - 4.5f, 12f, 9f, new Color(239, 232, 188));
			DrDraw.Rect(x - 4.5f, y - 1.5f, 1.5f, 1.5f, new Color(26, 20, 40));
			DrDraw.Rect(x - 1.5f, y - 1.5f, 6f, 1.5f, new Color(200, 88, 72));
			DrDraw.Rect(x - 12f, y - 1.5f, 6f, 1.5f, new Color(200, 88, 72));
		}

		private static ChapterMap FrontDoors(DarkRecipe r)
		{
			int n = Drawer(r);
			var top = new CoinTop(new Vector2(210f, 168f), 132f, 57f, 2f, (x, y) => In(x, y, -1f, 162f, 120f, 198f));
			var m = new ChapterMap("doors", new BankSkin(BankFloor.Of(new Color(140, 148, 200)), top, new Color(152, 160, 216)) { Rope = new Vector2(210f, 127.5f), Shut = Own("Shut") },
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#########777#########",
				"#########GGG#########",
				"######.........######",
				"#####...........#####",
				"6............Q..#####",
				"6...............#####",
				"#######.......#######",
				"#####################")
			{ LightSize = 0.46f, LightTint = new Color(210, 214, 250) };
			m.Way('6', "behind").Way('7', "outside").Gate("spared:Brimful", "* (Two bars across it. He's put\nthem on the inside.)");
			m.Arrivals["7"] = new Vector2(210f, 138f);
			m.Behind(Own("FarNight", far: 0.12f, sways: 1.5f), 210f, 262.5f);
			m.Hang(Own("Doors"), 210f, 127.5f).Hang(Own("Mat"), 210f, 211.5f, "* (WELCOME. It's upside down.)\n* (No. You're on the inside.)");
			// No fight here: he's in the way, until he isn't (BarredDoors)
			var brimful = new DarkCast { Key = "Brimful", Kind = Brimful, When = "!spared:Brimful", Feet = new Vector2(210f, 150f) };
			m.Cast.Add(brimful);
			m.With(new BarredDoors("bars", brimful)
			{
				Settles = true,
				DoneBy = brimful,
				Again = new DarkScene($"* MR. BRIMFUL: {n}! You went out\nALREADY! Was it not ENOUGH?", "* MR. BRIMFUL: I've put the bars\nback. I've oiled my KNEES.", "* (One lifts from the left end.\nThe other from the right.)") { Sets = "met:Brimful" },
				Hello = new DarkScene($"* MR. BRIMFUL: {n}! You're not\nout, I'm LOOKING at you!", "* MR. BRIMFUL: Do you know what's\nout there? HANDS. They'd pick\nyou UP!", "* MR. BRIMFUL: These bars stay\nDOWN. And I stay HERE.", "* (One lifts from the left end.\nThe other from the right.)") { Sets = "met:Brimful" },
				Ran = new[]
				{
					new DarkScene("* MR. BRIMFUL: DOWN! Hff. I\nhaven't run since... I haven't\nrun.", "* MR. BRIMFUL: But I'm awake now!\nI'll be there before you are!\nHff. EVERY time!"),
					new DarkScene("* (Something falls out of him.)\n* (It's the key somebody left.)", "* MR. BRIMFUL: Leave it. LEAVE\nIT. I've got two hands and\nthere's two bars.", "* MR. BRIMFUL: Go on, then! Come\nand take them off me!"),
				},
				InTheWay = new[]
				{
					new DarkScene("* (He's in the way. All of him.)"),
					new DarkScene("* (He got here first. He looks\nvery pleased, and very purple.)"),
					new DarkScene("* (He sees you come, and holds on\ntighter. The door creaks.)"),
				},
				Hints = new[]
				{
					new DarkScene("* (He's in the way. He does turn\nround about as fast as a safe.)"),
					new DarkScene("* (He's here first again. He'd\nneed a sit down after one more\ndash like that.)"),
					new DarkScene("* (He only holds that tight while\nyou're this close.)"),
				},
				Done = new DarkScene("* (He looks for you. You're all\nthe way back there.)", "* MR. BRIMFUL: ...You're not even\npulling.", "* MR. BRIMFUL: Then what am I\nholding?")
				{
					Then = new DarkScene("* (He puts one bar down. Then the\nother. Then he can't think what\nto do with his hands.)", "* (He picks up the key. He doesn't\nput it back in.)")
					{
						Sets = "bars:down",
						Then = new DarkScene { Moves = new[] { DarkMove.Walk("Brimful", 'Q'), DarkMove.Turn("Brimful", -1), DarkMove.Wait(20) }, Then = new DarkScene { Sets = "spared:Brimful" } },
					},
				},
			});
			Place(m, new DarkCast
			{
				Key = "BrimfulDoor", Kind = Brimful, When = "spared:Brimful", Feet = m.Mark('Q'),
				Scenes = new[]
				{
					new DarkScene("* MR. BRIMFUL: ...What's it like?")
					{
						When = "!lid", Sets = "lid", Ask = "* MR. BRIMFUL: Being out.", Yes = "Bright", No = "Cold",
						IfYes = new DarkScene("* MR. BRIMFUL: Hm.\nI'd need a hat."), IfNo = new DarkScene("* MR. BRIMFUL: Hm.\nI've got a lid."),
					},
					new DarkScene("* (He's standing by the door. It's\nthe furthest he's been.)"),
				},
			});
			return m;
		}

		private static ChapterMap Outside(DarkRecipe r)
		{
			int n = Drawer(r);
			var top = new CoinTop(new Vector2(210f, 147f), 141f, 63f, 2.4f, (x, y) => In(x, y, 184f, 147f, 236f, 260f));
			var m = new ChapterMap("outside", new BankSkin(BankFloor.Of(new Color(140, 156, 206)), top, new Color(152, 168, 220)) { Light = new Vector2(210f, 100f) },
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#######.ffFff.#######",
				"#####...........#####",
				"####.............####",
				"####..........D..####",
				"#####.W.........#####",
				"######.........######",
				"#########...#########",
				"#########777#########")
			{ LightSize = 0.46f, LightTint = new Color(206, 218, 250) };
			m.Way('7', "doors");
			m.Behind(Own("FarNight", far: 0.12f, sways: 1.5f), 210f, 262.5f);
			m.Stand(Own("Stop", 21, 6), 312f, 129f, true, "* (NEXT ONE: SOON.)\n* (Somebody's crossed out LATER.)", "");
			m.Stand(Own("Suitcase", 57, 12), 114f, 138f, true, "* (It's packed. It has been since\nthe day it got here.)", "");
			m.Put('D', new DarkCast
			{
				Key = "SipOut", Kind = Sip, When = "met:Sip",
				Scenes = new[]
				{
					new DarkScene($"* LAST SIP: {n}! They let me out to\nwave! This is me waving!", $"* LAST SIP: Then it's back to {n + 1}.\nUnless it's an emergency.") { When = "!sip:wave", Sets = "sip:wave" },
					new DarkScene("* LAST SIP: ...Is it one?")
					{
						When = "!sipped", Ask = "* (It's staring at your HP.)", Yes = "It is", No = "Not today",
						IfYes = new DarkScene("* LAST SIP: I KNEW it.\n* (It's cherry.)") { Sets = "sipped", Heals = true }, IfNo = new DarkScene("* LAST SIP: No. No, of course.\nI'll keep waving."),
					},
					new DarkScene("* LAST SIP: I'm half empty now.\nBest day of my life."),
				},
			});
			RoomObject kept = Kept(r, 0);
			PutKept(m, 'W', kept, new DarkScene($"* (Your {kept?.Label}.\nIt walked out behind you.)", "* (There's a pale ring where its\ntag was, too.)"),
				new DarkScene($"* (A tag on the ground. {n}.)\n* (You leave it there.)"));
			return m;
		}
	}
}
