using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using MercyMode.Battle.Encounters;
using Terraria;
using Terraria.ID;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// The Hoard: a room full of chests. Everything in them was put away "for later", so down here it's a bank where nothing
	/// has ever been taken out, and it's all still waiting for its number to come up. The manager, Mr. Brimful, is a mimic the
	/// way Terraria makes them: an empty chest somebody left a key in. He's the only empty one in the bank, and he'd rather
	/// fight than have anyone look inside.
	/// </summary>
	public sealed class TheHoard : DarkChapter
	{
		public override string Title => "The Hoard";

		public override float Score(DarkRecipe r)
		{
			// One chest is furniture; it takes a few to make a bank, and something in them worth keeping
			int chests = r.Count(ObjectFamily.Storage);
			if (chests == 0)
				return 0f;
			int dear = r.Loot.Count(n => ItemID.Search.TryGetId(n, out int id) && ContentSamples.ItemsByType.TryGetValue(id, out Item i) && i.value >= Item.buyPrice(gold: 1));
			return Math.Min(12f, (chests - 1) * 3f) + r.Loot.Count * 0.5f + dear * 0.5f;
		}

		public override string Arrival(DarkRecipe r) => "* (You fell into a strange, dark place.)\n* (It smells of old coins.)";

		private static readonly TileSkin skin = new("MercyMode/DarkWorld/Tiles/Hoard");
		private const string BrimfulDone = "beat:Brimful|spared:Brimful";

		public override DarkPlace Build(DarkRecipe r)
		{
			// The more chests, the more vaults; a big room has one more
			int vaults = 1 + (r.Count(ObjectFamily.Storage) >= 4 ? 1 : 0) + (r.Size >= 350 ? 1 : 0);
			var rooms = new List<DarkMap> { Lobby(r) };
			string before = "lobby";
			for (int i = 0; i < vaults; i++)
			{
				string next = i + 1 < vaults ? $"vault{i + 2}" : "waiting";
				rooms.Add(Vault(r, i, vaults, before, (char)('1' + i), next, (char)('2' + i)));
				before = $"vault{i + 1}";
			}
			rooms.Add(Waiting(r, before, (char)('1' + vaults)));
			rooms.Add(Office());
			rooms.Add(GrandVault(r));
			rooms.Add(Fountain(r));
			return new DarkPlace("lobby", rooms);
		}

		// ---------------------------------------------------------------- the rooms

		private static RoomPiece Big(string name, int width = 0, int deep = 0) => new("Hoard/" + name, width, deep);

		private static ChapterMap Lobby(DarkRecipe r)
		{
			// The door they want is behind the counter from the first minute. Two people are waiting, out of the real chests
			var line = new TicketLine(r.Dice("hoard/lobby"), "lobby", 2);
			string[] name = { Guest(r, 0).Label, Guest(r, 1).Label };
			bool turned = r.Dice("hoard/lobby/places").Chance(0.5f);
			var people = new[]
			{
				Queuer(r, 0, turned ? new Vector2(386f, 201f) : new Vector2(340f, 197f), line.Scenes(0, name[0], $"{name[1]} has the {line.Serving}!\nNobody's had the heart to say.", "Oh, that's a good one.\nI can really wait with this.", "I've got years. YEARS.\nI feel so calm.")),
				Queuer(r, 1, turned ? new Vector2(340f, 197f) : new Vector2(386f, 201f), line.Scenes(1, name[1], "I'm being kept for\nsomething big. And you?", "Take it. If I got called\nI'd have to GO somewhere.", "Don't tell them where\nyou got that.")),
			};
			var m = new ChapterMap("lobby", new BankSkin(new Vector2[] { new(180f, 302f), new(176f, 222f), new(188f, 190f), new(206f, 164f), new(214f, 140f) }, new Vector2[] { new(214f, 156f), new(262f, 166f), new(318f, 172f), new(392f, 178f) })
				{ Line = line, People = people, Board = new Vector2(304f, 58f), Rope = new Vector2(180f, 219f), Wander = 0.8f },
				"########################",
				"########################",
				"########################",
				"########################",
				"########################",
				"##....................##",
				"##....................##",
				"##....................##",
				"##...........P........##",
				"##....................##",
				"##....................##",
				"########GG##############",
				"########..##############",
				"########..##############",
				"########11##############")
			{ LightSize = 0.5f, LightTint = new Color(214, 236, 226) };
			m.Way('1', "vault1").Gate(line.Done, "* (ONE AT A TIME.)\n* (So far it's been none at a time.)");
			m.Hang(Big("Lobby"), 240f, 112f).Hang(Big("Coin"), 160f, 196f, "* (A coin set in the floor. One side\nis trodden flat.)");
			m.Stand(Big("Seat", 78, 14), 87f, 131f, true, "* (The bag's asleep. It's saving\nthe seat for somebody.)", "");
			m.Stand(Big("Plant", 28, 12), 66f, 212f, true, "* (A money tree. It grew one coin\nand got told to stop showing off.)", "");
			m.Stand(Big("Rope", 84, 6), 363f, 214f, true, "* (It's a very good queue.\nIt only needs to move.)", "");
			m.Stand(Big("Machine", 26, 10), 300f, 138f, true, "", "");
			m.Things[^1] = m.Things[^1] with { Kind = ThingKind.Talk, Scenes = line.Machine("* (It won't give you another.\nIt says you've had yours.)") };
			m.Stand(Big("Counter", 148, 16), 209f, 140f, true, $"* (BANK OF BRIMFUL.)\n* ({Branch(r.Biome)})", "");
			foreach (DarkCast who in people)
				Place(m, who);
			// Up on the wall, read from under them
			m.Things.Add(new DarkThing(ThingKind.Look, new RectangleF(341f, 98f, 20f, 10f), "* (The clock has no hands. They're\nin box 12, for safety.)"));
			m.Things.Add(new DarkThing(ThingKind.Look, new RectangleF(388f, 98f, 24f, 10f), "* (OUR FOUNDER. He was never opened.)"));

			// He's behind the counter, so they talk across it
			var silver = new DarkCast
			{
				Key = "Silver", Kind = Silver, When = "!beat:Silver", Facing = -1, Feet = new Vector2(219f, 124f),
				Scenes = new[]
				{
					new DarkScene("* MR. SILVER: One copper more\nand we'd be a real silver.", "* MR. SILVER: But then who\nwould I talk to?") { When = "spared:Silver" },
					new DarkScene("* MR. SILVER: The queue's down\nthere. Everybody loves it.") { When = line.Done },
					new DarkScene($"* MR. SILVER: Number {line.Serving}! It's\nreally {line.Serving}! Somebody CAME!", "* MR. SILVER: Say something\nbankish. No, YOU say it.",
						"* MR. SILVER: ...Hello. I am one\nordinary silver coin.")
					{
						When = line.Ready, Sets = line.Done,
						Ask = "* MR. SILVER: Putting something in?", Yes = "Taking out", No = "Looking",
						IfYes = new DarkScene("* MR. SILVER: OUT? He said OUT.\nWho's got the legs? RUN, legs!") { Fights = true },
						IfNo = new DarkScene("* MR. SILVER: Then you'll want\nto wait. It's down the hall."),
					},
					new DarkScene($"* MR. SILVER: Ticket, please.\nWe're serving number {line.Serving}.", "* MR. SILVER: We've been serving\nit for nine years.") { When = "!met:Silver", Sets = "met:Silver" },
					new DarkScene($"* MR. SILVER: Is that a {line.Serving}? Hold it\nup to the left eye."),
				},
			};
			m.Cast.Add(silver);
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(191f, 137f, 56f, 8f)) { Scenes = silver.Scenes, Who = silver, When = silver.When });
			return m;
		}

		/// <summary>Who's waiting: something out of one of the real chests, or what everybody has too much of.</summary>
		private static RoomObject Guest(DarkRecipe r, int n) => Kept(r, n) is { Label.Length: > 0 and <= 20 } k ? k : new RoomObject(new[] { "Gel", "Rope", "Torch", "StoneBlock", "Acorn", "Bottle" }[n % 6], ObjectFamily.Other, 1);

		/// <summary>Them, in a coat, with it on their head.</summary>
		private static DarkCast Queuer(DarkRecipe r, int n, Vector2 feet, DarkScene[] scenes)
		{
			RoomObject what = Guest(r, n);
			return new DarkCast
			{
				Key = "Queue" + n, Feet = feet, Scenes = scenes,
				Kind = new FoeKind { Key = "queue:" + what.Item, Name = "CUSTOMER", Costume = Costume.OfItem(what.Id, CostumeBody.Dandy, n), Fight = () => new SipEnemy() },
			};
		}

		/// <summary>Someone who stands where they stand, off the grid.</summary>
		private static void Place(ChapterMap m, DarkCast who)
		{
			m.Cast.Add(who);
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(who.Box.X - 1f, who.Box.Y - 6f, who.Box.W + 2f, who.Box.H + 7f)) { Scenes = who.Scenes, Who = who, When = who.When });
		}

		/// <summary>Where the room was says which branch it is.</summary>
		private static string Branch(DarkBiome b) => b switch
		{
			DarkBiome.Snow => "Snow branch. Your assets are frozen.",
			DarkBiome.Desert => "Desert branch. No liquid assets.",
			DarkBiome.Jungle => "Jungle branch. Expect growth.",
			DarkBiome.Ocean => "Beach branch. Fully offshore.",
			DarkBiome.Corruption => "Corrupt branch. No comment.",
			DarkBiome.Crimson => "Crimson branch. Deep in the red.",
			DarkBiome.Hallow => "Hallowed branch. In gold we trust.",
			DarkBiome.Mushroom => "Mushroom branch. Any spore change?",
			DarkBiome.Dungeon => "Dungeon branch. Very long terms.",
			DarkBiome.Temple => "Temple branch. Closed for 900 years.",
			DarkBiome.Underworld => "Hell branch. The money is hot.",
			DarkBiome.Sky => "Sky branch. Our rates are high.",
			DarkBiome.Underground => "Lower branch. Low interest.",
			DarkBiome.Cavern => "Deep branch. Deeper pockets.",
			_ => "Forest branch. It's a real branch.",
		};

		private static ChapterMap Vault(DarkRecipe r, int i, int of, string back, char west, string next, char east)
		{
			// Far enough down, somebody has been digging
			bool dug = r.Depth > 0.45f && i == of - 1 && of > 1;
			string name = $"vault{i + 1}";
			var maker = new RoomMaker
			{
				Shape = dug ? RoomMaker.Style.Cave : i % 2 == 1 ? RoomMaker.Style.Walk : RoomMaker.Style.Hall,
				Width = 26 + 2 * Math.Min(4, r.Count(ObjectFamily.Storage)), Height = 18 + i % 2 * 2, West = west.ToString(), East = east.ToString(),
				Holds = (i == 0 ? "E" : "") + "Z" + (i == 1 ? "S" : "") + (dug ? "i" : ""), Clutter = "bBbp", Lots = 5 + i, Carpet = i == 0,
			};
			var m = new ChapterMap(name, skin, maker.Make(r, "hoard/" + name)) { Lively = true };
			m.Way(west, back).Way(east, next);
			m.Say('B', "* (999 blocks of dirt.)\n* (Tagged: JUST IN CASE.)", "* (There's a second tag.)\n* (JUST IN CASE OF WHAT?)");
			m.Say('b', "* (Deposit boxes, floor to ceiling.)\n* (Something in one says shh.)", "* (Box 41: wood. Box 42: wood.)\n* (Box 43: other wood.)");
			m.Say('p', "* (A bag of coins, fast asleep.)", "* (It's dreaming of a shop.)");
			m.Say('S', "* (Rows and rows of things you meant to use.)\n* (You feel well stocked.)");
			m.Say('i', "* (A tunnel. The spoon's still here.)\n* (Somebody was digging OUT.)");
			var things = r.Objects.Where(o => o.Id > 0).ToList();
			if (things.Count > 0)
				m.Put('Z', r.Dice("hoard/held" + i).Pick(things), new DarkScene("* (You have one of these upstairs.)", "* (This one is tagged: COLLATERAL.)"));
			if (i == 0)
				m.Put('E', Guard());
			m.Foes.AddRange(RoomFoes.Pick(r, name, 2 + (r.Size > 300 ? 1 : 0)));
			return m;
		}

		private static DarkCast Guard() => new()
		{
			Key = "Snout", Kind = Snout, When = "!beat:Snout",
			Scenes = new[]
			{
				new DarkScene("* SGT. SNOUT: If anyone asks, I searched you. Thoroughly.", "* SGT. SNOUT: I didn't hear a rattle. Did you hear a rattle?") { When = "spared:Snout" },
				new DarkScene("* SGT. SNOUT: Halt! Empty your pockets! No, not OUT. In. IN!", "* SGT. SNOUT: I have guarded this coin for nine years.\n* (Clink.)")
				{
					Ask = "* SGT. SNOUT: Any hammers on you?", Yes = "A few", No = "None",
					IfYes = new DarkScene("* SGT. SNOUT: A FEW?!\n* (She pulls the alarm. It's her.)") { Fights = true },
					IfNo = new DarkScene("* SGT. SNOUT: Good. Good. Never say that word again."),
				},
			},
		};

		/// <summary>An item out of one of the real chests, or null.</summary>
		private static RoomObject Kept(DarkRecipe r, int n)
		{
			string name = r.Loot.Where(l => ItemID.Search.TryGetId(l, out _)).ElementAtOrDefault(n);
			return name == null ? null : new RoomObject(name, ObjectFamily.Other, 1);
		}

		/// <summary>Something out of a chest on a mark, and what's there without one.</summary>
		private static void PutKept(ChapterMap m, char mark, RoomObject what, DarkScene with, DarkScene without)
		{
			if (what != null)
				m.Put(mark, what, with);
			else
				m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(m.Mark(mark).X - 8f, m.Mark(mark).Y - 14f, 16f, 14f)) { Scenes = new[] { without } });
		}

		private static ChapterMap Waiting(DarkRecipe r, string back, char west)
		{
			var m = new ChapterMap("waiting", skin, new[]
			{
				"##########################",
				"###########888############",
				"###########...############",
				"###########...############",
				"####..................####",
				"####t...i..........S.t####",
				"####..................####",
				"###....rrrrrrrrrrrr....###",
				"1......rTrrrWrrrXrr....###",
				"1......rrrrrrrrrrrr....###",
				"1......rrrrrrrrrrrr....###",
				"###....rrrrrrrrrrrr....###",
				"###...............L....###",
				"####b................p####",
				"####..................####",
				"##########################",
			}.Select(s => s.Replace('1', west)).ToArray());
			m.Way(west, back).Way('8', "office");
			m.Say('i', "* (WAITING ROOM.)\n* (NOW SERVING: NUMBER 3.)", "* (All it says is LATER.)");
			m.Say('b', "* (Magazines. The newest one is about the invention of the door.)");
			m.Say('p', "* (A bag of coins. It's reading.)");
			m.Say('S', "* (Everyone in here is waiting for you.)\n* (You feel needed.)");
			string[] said =
			{
				"* (Its ticket says 4,061.)\n* (It sits up when it sees you.)",
				"* (Its ticket says 4,062.)\n* (It has packed a little bag.)",
				"* (Its ticket says 9,000.)\n* (It asked if it could go first.)",
			};
			for (int i = 0; i < 3; i++)
			{
				RoomObject kept = Kept(r, i);
				string name = kept?.Label ?? "";
				PutKept(m, "TWX"[i], kept, new DarkScene($"* (From your chest: {name}.)", said[i]),
					new DarkScene("* (An empty seat. It's still warm.)"));
			}
			m.Put('L', new DarkCast
			{
				Key = "Sip", Kind = Sip, When = "!beat:Sip",
				Scenes = new[]
				{
					new DarkScene("* LAST SIP: You look terrible. Is this it? Is it TIME?", "* LAST SIP: ...Go on. A small one.\n* (It's cherry.)") { When = "spared:Sip&!sipped", Sets = "sipped", Heals = true },
					new DarkScene("* LAST SIP: I got USED! Did you all see that? I got USED!") { When = "sipped" },
					new DarkScene("* LAST SIP: I'm being saved for an emergency.", "* LAST SIP: There have been eleven so far. None of them was the one.",
						"* LAST SIP: They beat the last one with me still in the pocket.")
					{
						Ask = "* (It's staring at your HP.)", Yes = "Emergency!", No = "Not today",
						IfYes = new DarkScene("* LAST SIP: REALLY?! Wait. Prove it. I have to be SURE.") { Fights = true },
						IfNo = new DarkScene("* LAST SIP: No. No, of course. Better save me."),
					},
				},
			});
			return m;
		}

		private static ChapterMap Office()
		{
			var m = new ChapterMap("office", skin,
				"########################",
				"########################",
				"########################",
				"#####.....##############",
				"#####..c..##############",
				"#####.....##############",
				"######...###############",
				"######GGG###############",
				"####................####",
				"####t.....K..b..b..t####",
				"####................####",
				"###....rrrrrrrrr.....###",
				"###....rrrrrrrrr.......7",
				"###....rrrrrrrrr.......7",
				"###....rrrrrrrrr.......7",
				"####................####",
				"####.p..........i...####",
				"#########...############",
				"#########...############",
				"#########888############");
			m.Way('8', "waiting").Way('7', "grand");
			m.Gate("beat:Turnkey|spared:Turnkey", "* (Locked. The key is right there.)\n* (He won't look at you.)");
			m.Chests("hoard");
			m.Say('b', "* (A desk. The in tray is full.)\n* (There is no out tray.)");
			m.Say('p', "* (Somebody's lunch money.)\n* (It got away.)");
			m.Say('i', "* (EMPLOYEE OF THE MONTH.)\n* (Mr. Brimful, every month.)");
			m.Put('K', new DarkCast
			{
				Key = "Turnkey", Kind = Turnkey, When = "!beat:Turnkey",
				Scenes = new[]
				{
					new DarkScene("* TURNKEY: I turned! All the way round! And I'm still HERE!", "* TURNKEY: Take the chest. I've got other doors to see to. ALL of them.") { When = "spared:Turnkey" },
					new DarkScene("* TURNKEY: I'm a golden key. We work once. Then, poof.", "* TURNKEY: So I don't. It's a good job. I stand by the door.")
					{
						Ask = "* (There's a chest behind that door.)", Yes = "Please?", No = "Never mind",
						IfYes = new DarkScene("* TURNKEY: You're holding me. Why are you HOLDING me?!") { Fights = true },
						IfNo = new DarkScene("* TURNKEY: Thank you. Nobody ever says that to a key."),
					},
				},
			});
			return m;
		}

		private static ChapterMap GrandVault(DarkRecipe r)
		{
			// The biggest room there is, with nothing in it
			var m = new ChapterMap("grand", skin,
				"############################",
				"############999#############",
				"############...#############",
				"############...#############",
				"############GGG#############",
				"####....................####",
				"###t......rrrrrrr......t####",
				"###.......rrrArrr.......####",
				"###b......rrrrrrr......b####",
				"###.......rrrrrrr.......####",
				"7.........rrrrrrr.......####",
				"7.........rrrrrrr.......####",
				"7.........rrrrrrr.......####",
				"###b......rrrrrrr......b####",
				"###.......rrrrrrr.......####",
				"###t....................####",
				"####....i..............t####",
				"############################");
			m.Way('7', "office").Way('9', "fountain");
			m.Gate(BrimfulDone, "* (The door behind the manager.)\n* (He's sitting against it.)");
			m.Say('b', "* (You open a box. It's empty.)", "* (So is the next one.)\n* (So are all of them.)");
			m.Say('i', "* (GRAND VAULT. OUR FORTUNE: 0000000.)\n* (Someone drew a 1 in front.)");
			string first = Kept(r, 0)?.Label;
			m.Put('A', new DarkCast
			{
				Key = "Brimful", Kind = Brimful, When = "!beat:Brimful&!spared:Brimful",
				Scenes = new[]
				{
					new DarkScene("* MR. BRIMFUL: Back again? The answer is LATER.")
					{
						When = "met:Brimful",
						Then = new DarkScene
						{
							Ask = "* (Ask for a withdrawal?)", Yes = "Insist", No = "Later",
							IfYes = new DarkScene { Fights = true },
						},
					},
					new DarkScene("* MR. BRIMFUL: Our best customer! Welcome to the GRAND VAULT!", "* MR. BRIMFUL: Behold! It goes on for... Please don't open those.",
						first is { Length: > 0 and <= 24 } ? $"* MR. BRIMFUL: You'd like what back? Your {first}?" : "* MR. BRIMFUL: You'd like something BACK?",
						"* MR. BRIMFUL: You put it away for later. Sir. Madam. I AM later.", "* MR. BRIMFUL: Take one thing, and they'll take it all. And then what am I?",
						"* MR. BRIMFUL: No. NO. Nothing leaves this bank!")
					{
						Sets = "met:Brimful", Fights = true,
					},
				},
			});
			return m;
		}

		private static ChapterMap Fountain(DarkRecipe r)
		{
			var m = new ChapterMap("fountain", skin,
				"######################",
				"######################",
				"######################",
				"#######........#######",
				"####....ffFff.....####",
				"###................###",
				"###..A..........D..###",
				"##...o..........o...##",
				"##.........W........##",
				"##...o..........o...##",
				"###...........L....###",
				"####.....rrr......####",
				"#########...##########",
				"#########...##########",
				"#########999##########");
			m.Way('9', "grand");
			m.Put('A', new DarkCast
			{
				Key = "BrimfulAfter", Kind = Brimful, When = "spared:Brimful", Facing = 1,
				Scenes = new[]
				{
					new DarkScene("* MR. BRIMFUL: Somebody left a key in me once. And went away.", "* MR. BRIMFUL: So I locked everything. I thought that was the job.",
						"* MR. BRIMFUL: Now I've got one copper. Listen.\n* (Clink.)", "* MR. BRIMFUL: Take your things. USE them. That's what they're for."),
				},
			});
			m.Put('D', new DarkCast
			{
				Key = "SilverAfter", Kind = Silver, When = "spared:Silver",
				Scenes = new[]
				{
					new DarkScene("* MR. SILVER: He paid us! One copper! We gave it back.", "* MR. SILVER: He needed it more. The vote was 99 to nothing.") { When = "spared:Brimful" },
					new DarkScene("* MR. SILVER: The bank's shut.\nWe've never been out of the coat."),
				},
			});
			m.Put('L', new DarkCast
			{
				Key = "SipAfter", Kind = Sip, When = "sipped",
				Scenes = new[] { new DarkScene("* LAST SIP: I'm half empty now.\nBest day of my life.") },
			});
			RoomObject kept = Kept(r, 0);
			PutKept(m, 'W', kept, new DarkScene($"* (Your {kept?.Label}, on its way out.)", "* (You promise you'll use it.)\n* (You both know how that goes.)"),
				new DarkScene("* (A ticket on the floor.)\n* (Number 3.)"));
			return m;
		}

		// ---------------------------------------------------------------- who works there

		// (Drawn by tools/art/hoard_silver.py and hoard_people.py)
		private const string Art = "MercyMode/DarkWorld/Foes/Hoard/";
		public static readonly FoeKind Silver = new() { Key = "Silver", Name = "MR. SILVER", Tough = 1.3f, Sprite = Art + "Silver", Fight = () => new SilverEnemy() };
		public static readonly FoeKind Snout = new() { Key = "Snout", Name = "SGT. SNOUT", Tough = 1.5f, Sprite = Art + "Snout", Fight = () => new SnoutEnemy() };
		public static readonly FoeKind Sip = new() { Key = "Sip", Name = "LAST SIP", Tough = 1.3f, Sprite = Art + "Sip", Fight = () => new SipEnemy() };
		public static readonly FoeKind Turnkey = new() { Key = "Turnkey", Name = "TURNKEY", Tough = 1.6f, Strong = 1.1f, Sprite = Art + "Turnkey", Fight = () => new TurnkeyEnemy() };
		public static readonly FoeKind Brimful = new() { Key = "Brimful", Name = "MR. BRIMFUL", Tough = 4f, Strong = 1.2f, Boss = true, Sprite = Art + "Brimful", Fight = () => new BrimfulEnemy() };

		internal static Bullet Coin(int item, Vector2 p, Vector2 v) => Shots.Item(item, p, v, 1f, 0.8f, new Vector2(10f));
	}

	/// <summary>Ninety-nine coppers in a trenchcoat.</summary>
	public class SilverEnemy : DarkEnemy
	{
		protected override string Arrival => "* MR. SILVER rattled up!";
		protected override string CheckText => "* One silver coin. Definitely not 99 coppers in a coat.";
		protected override string[] Bubbles => new[] { "I am ONE coin.", "We... I mean I!", "Exact change!", "[shake]Rattle.[/shake]", "Hold the legs!" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0}'s coat pops a button. A copper looks out.", "* {0} lost a button.", "Button", "Do up\nhis coat",
				"* You do the button up. The copper winks at you. You saw nothing.", "* You button a buttoned coat. Somebody inside says ow."),
			new("* {0} is arguing. It's 49 to 49, one asleep.", "* {0} can't decide.", "Vote", "Break\nthe tie",
				"* You vote for the left leg. {0} can walk again.", "* You call a vote. Nobody asked for one. Now there are parties."),
			new("* {0} counts himself and comes up one short.", "* {0} is one short.", "Lend", "Lend him\na copper",
				"* You lend him one copper. For a second, {0} is a real silver.", "* {0} has enough people in this coat, thank you."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new CoinTopple((p, v) => TheHoard.Coin(ItemID.CopperCoin, p, v), Hard ? 74 : 92).Lasting(TurnTicks),
			() => new Bouncers((p, v) => TheHoard.Coin(ItemID.CopperCoin, p, v), Hard ? 20 : 28).Lasting(TurnTicks),
			// Everybody out of the coat, and back in
			() => new Converge((p, v) => TheHoard.Coin(ItemID.CopperCoin, p, v), Hard ? 54 : 68) { Count = Hard ? 9 : 7, Speed = 3.4f }.Lasting(TurnTicks));
	}

	/// <summary>A piggy bank on guard, with one coin to her name.</summary>
	public class SnoutEnemy : DarkEnemy
	{
		private static readonly Color Pink = new(255, 150, 180);

		protected override string Arrival => "* SGT. SNOUT raised the alarm!";
		protected override string CheckText => "* Guards a fortune of one coin. It's on the inside.";
		protected override string[] Bubbles => new[] { "[shake]OINK![/shake]", "Hooves up!", "That wasn't a rattle!", "No sudden hammers!", "Clink." };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} thinks she heard the word HAMMER.", "* {0} fears hammers.", "Promise", "Swear off\nhammers",
				"* You promise. No hammers, ever. {0}'s ears come back up.", "* You say \"no hammers\". She hadn't been thinking about them."),
			new("* {0} rattles with every step. She blames you.", "* {0} is rattling.", "Cough", "Cover up\nthe noise",
				"* You cough each time she rattles. {0} nods at you, very slightly.", "* You cough for no reason. {0} asks for a doctor's note."),
			new("* {0} wonders if her coin is still in there.", "* {0} misses her coin.", "Peek", "Look in\nthe slot",
				"* You look in the slot. It's there, and it's shiny. {0} sniffs.", "* You look in the slot. {0} was in the middle of a sentence."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new Ricochet((p, v) => Shots.Item(ItemID.PiggyBank, p, v, 0.8f, 0.9f, new Vector2(14f), rotate: true), Hard ? 28 : 38) { Speed = Hard ? 2.7f : 2.2f, Bounces = 3 }.Lasting(TurnTicks),
			// What she sees when she shuts her eyes
			() => new Slam((p, v) => Shots.Item(ItemID.IronHammer, p, v, 1.3f, 1.1f, new Vector2(26f)), (p, v) => Shots.Ball(p, v, Pink, 0.7f), Hard ? 56 : 72) { Width = 36f, Shards = 3 }.Lasting(TurnTicks),
			() => new Walkers((p, v) => TheHoard.Coin(ItemID.GoldCoin, p, v), Hard ? 28 : 40) { Speed = Hard ? 1.9f : 1.5f }.WithSoul(SoulMode.Blue).Lasting(TurnTicks));
	}

	/// <summary>The healing potion nobody ever drank.</summary>
	public class SipEnemy : DarkEnemy
	{
		private static readonly Color Cherry = new(255, 70, 100);

		protected override string Arrival => "* LAST SIP popped its cork!";
		protected override string CheckText => "* Best before: the last boss. The last boss was years ago.";
		protected override string[] Bubbles => new[] { "Is it NOW?", "Drink me! No, wait!", "[wave]Glug glug.[/wave]", "Save me for later!", "I'm the good one!" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} asks if this is the emergency.", "* {0} feels urgent.", "Calm", "Say it's\nfine",
				"* You say it's only a normal day. {0} puts its cork back in.", "* You say to stay calm. Now {0} is sure something's wrong."),
			new("* {0} has gone flat. All the red's at the bottom.", "* {0} has gone flat.", "Shake", "Shake it\nup",
				"* You give it a good shake. {0} fizzes. It's got its colour back!", "* You shake it. It was full of bubbles. There's some on you."),
			new("* {0} asks what happened to the other potions.", "* {0} misses the rest.", "Tell", "Tell it of\nthe others",
				"* You say they were brave, and quick, and cherry. {0} salutes.", "* You bring up the others. {0} was having a nice time."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new Lobs((p, v) => Shots.Item(ItemID.HealingPotion, p, v, 0.9f, 0.9f, new Vector2(13f), rotate: true), Hard ? 24 : 34) { MakeSplash = (p, v) => Shots.Ball(p, v, Cherry, 0.6f, 0.8f), Splash = 2 }.Lasting(TurnTicks),
			// Fizz
			() => new Battle.Rain((p, v) => Shots.Ball(p, v, Cherry, 0.7f, 1.2f), Hard ? 7 : 10) { FromBelow = true, Wobble = 0.9f, SpeedMin = 1.4f, SpeedMax = 2.4f }.Lasting(TurnTicks),
			() => new Splitter((p, v) => Shots.Item(ItemID.HealingPotion, p, v, 0.9f, 1f, new Vector2(13f), rotate: true), (p, v) => Shots.Ball(p, v, Cherry, 0.7f), Hard ? 44 : 58) { Ring = true, Count = 7 }.Lasting(TurnTicks));
	}

	/// <summary>A golden key: one door, and it's gone. It's in no hurry.</summary>
	public class TurnkeyEnemy : DarkEnemy
	{
		private static readonly Color Gold = new(255, 215, 80);

		protected override string Arrival => "* TURNKEY dug its teeth in!";
		protected override string CheckText => "* Works once. Has been very careful about it.";
		protected override string[] Bubbles => new[] { "Not the door!", "I only work ONCE!", "Try the window!", "[tremble]Is that a lock?[/tremble]", "Use a bomb!" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} saw the keyhole looking at him.", "* {0} saw a keyhole.", "Cover", "Hide the\nkeyhole",
				"* You stand in front of it. What keyhole? {0} breathes out.", "* You cover a keyhole. {0} hadn't noticed that one."),
			new("* {0} is writing his will. He owns one string.", "* {0} writes a will.", "Witness", "Sign as\nwitness",
				"* You sign it. He leaves you the string. {0} feels lighter.", "* You ask about the will. WHAT will? What do you KNOW?"),
			new("* {0} practises turning. A quarter, no further.", "* {0} is practising.", "Cheer", "Cheer\nhim on",
				"* You cheer. {0} does a HALF turn. He's shaking, but he's smiling.", "* You cheer. {0} was standing still. He feels judged."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new LaneDash((p, v) => Shots.Item(ItemID.GoldenKey, p, v, 1.2f, 1f, new Vector2(16f), rotate: true), Hard ? 40 : 54) { Speed = Hard ? 8f : 7f, AllowVertical = true }.Lasting(TurnTicks),
			// Doors with a keyhole in them
			() => new Walls((p, v) => DarkShots.Pixel(p, v, Gold, 9f), Hard ? 54 : 70) { Spacing = 12f, GapSize = 42f, Side = 0, FirstGapAway = true, Speed = Hard ? 2f : 1.6f }.Lasting(TurnTicks),
			() => new CombinationDial((p, v) => DarkShots.Pixel(p, v, Gold, 8f), Hard ? 66 : 84).Lasting(TurnTicks));
	}

	/// <summary>The boss: an empty chest with a key left in it. When he's calm there's one copper in him, and that's his attack.</summary>
	public class BrimfulEnemy : DarkEnemy
	{
		private static readonly Color Gold = new(255, 215, 80);

		// (The lab reads the words of enemies that aren't anywhere)
		private bool Calm => Npc is { active: true } && Mercy >= 100f;

		protected override string Arrival => "* MR. BRIMFUL shut the bank!";
		protected override string CheckText => "* The richest chest in the dark. Sounds hollow when you knock.";
		protected override string[] Bubbles => Calm
			? new[] { "Clink.", "It's mine. It's really mine." }
			: new[] { "MINE!", "Come back LATER!", "[shake]NO WITHDRAWALS![/shake]", "I'm FULL. Full, I say!", "Don't look inside!" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0}'s lid creaks open. It echoes in there.", "* {0} sounds hollow.", "Deposit", "Put\nsomething in",
				"* You drop a copper in. It rattles all the way down. {0} holds very still.", "* You go to put a coin in. {0} snaps shut. He's FULL, he says."),
			new("* {0} counts his fortune. He keeps stopping at zero.", "* {0} is counting.", "Count", "Count\nwith him",
				"* You count along. One. That was you. {0} has never got to one before.", "* You start counting. {0} tells you to mind your own zeros."),
			new("* {0} is chewing on an old key. It isn't his.", "* {0} chews a key.", "Ask", "Ask about\nthe key",
				"* Somebody left it in him, he says. They never said what for.", "* You ask about a key. WHAT KEY? {0} swallows something."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle)
		{
			if (Calm)
				return new LastCopper().Lasting(150);
			return Cycle(
				() => new Jaws((p, v) => Shots.Ball(p, v, Color.White, 0.9f, 1.1f), Hard ? 62 : 80) { GapSize = 42f }.Lasting(TurnTicks),
				// Everything goes in
				() => new BlackHole((p, v) => TheHoard.Coin(Main.rand.NextBool() ? ItemID.GoldCoin : ItemID.SilverCoin, p, v)) { DebrisEvery = Hard ? 11 : 15, Pull = Hard ? 0.95f : 0.8f }.Lasting(TurnTicks),
				() => new CombinationDial((p, v) => DarkShots.Pixel(p, v, Gold, 8f), Hard ? 56 : 72) { Turn = Hard ? 0.02f : 0.016f }.Lasting(TurnTicks),
				() => new Combo(TurnTicks,
					new CoinTopple((p, v) => TheHoard.Coin(ItemID.GoldCoin, p, v), Hard ? 90 : 110),
					new AimedBursts((p, v) => TheHoard.Coin(ItemID.SilverCoin, p, v), Hard ? 80 : 100) { Count = 1, Speed = 2f }));
		}
	}
}
