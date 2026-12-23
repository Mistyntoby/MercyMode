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
	public sealed partial class TheHoard : DarkChapter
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

		private const string BrimfulDone = "beat:Brimful|spared:Brimful";

		/// <summary>They want something back; they're what's been put away (HoardDeposit.cs); they're in on the robbery (HoardNight.cs).</summary>
		public override string[] Maps => new[] { "customer", "deposit", "night" };
		/// <summary>Only the far columns of coins: the same way out of the bank goes on for two or three rooms.</summary>
		public override string[] Common => new[] { "Hoard/FarLast", "Hoard/FarNight" };

		public override DarkPlace Build(DarkRecipe r)
		{
			if (r.Map == "deposit")
				return Deposit(r);
			if (r.Map == "night")
				return Night(r);
			// (The ticket for the hall comes from the lobby's counter)
			var hall = new TicketLine(r.Dice("hoard/hall"), "hall", 3);
			return new DarkPlace("lobby", new List<DarkMap> { Lobby(r, hall), Hall(r, hall), Vaults(r), Waiting(r), LastDoor(r), GrandVault(r), Fountain(r) });
		}

		// ---------------------------------------------------------------- the rooms

		/// <summary>Something in a room, drawn in the player's own pixels (tools/art/hoard_bank.py).</summary>
		private static RoomPiece Own(string name, int width = 0, int deep = 0, float floats = 0f, float far = 0f, float sways = 0f) => new("Hoard/" + name, width, deep) { Single = true, Floats = floats, Far = far, Sways = sways };

		private static ChapterMap Lobby(DarkRecipe r, TicketLine next)
		{
			// The door they want is behind the counter from the first minute. Two people are waiting, out of the real chests
			var line = new TicketLine(r.Dice("hoard/lobby"), "lobby", 2);
			string[] name = { Guest(r, 0).Label, Guest(r, 1).Label };
			bool turned = r.Dice("hoard/lobby/places").Chance(0.5f);
			var people = new[]
			{
				Queuer(r, 0, turned ? new Vector2(292.5f, 147f) : new Vector2(253.5f, 151.5f), line.Scenes(0, name[0], $"{name[1]} has the {line.Serving}! Nobody's had the heart to say.", "Oh, that's a good one. I can really wait with this.", "I've got years. YEARS. I feel so calm.")),
				Queuer(r, 1, turned ? new Vector2(253.5f, 151.5f) : new Vector2(292.5f, 147f), line.Scenes(1, name[1], "I'm being kept for something big. And you?", "Take it. If I got called I'd have to GO somewhere.", "Don't tell them where you got that.")),
			};
			var top = new CoinTop(new Vector2(210f, 147f), 124f, 54f, Way: (x, y) => x is >= 234 and < 286 && y >= 147);
			var skin = new BankSkin(BankFloor.Lobby, top, new Color(132, 170, 160)) { Line = line, People = people, Board = new Vector2(219f, 36f), Rope = new Vector2(260f, 205.5f), Shut = Own("Barrier") };
			var m = new ChapterMap("lobby", skin,
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#######.......#######",
				"######.........######",
				"#####...........#####",
				"######...P.....######",
				"#########.....#######",
				"############GG#######",
				"############11#######")
			{ LightSize = 0.42f, LightTint = new Color(214, 236, 226) };
			m.Way('1', "hall").Gate(line.Done, "* (ONE AT A TIME.)\n* (So far it's been none at a time.)");
			m.Arrivals["1"] = new Vector2(260f, 190f);
			// There's no wall. The vault door stands there anyway, and the money goes up further than anybody's looked
			m.Behind(Own("FarLobby", far: 0.12f), 210f, 262.5f).Behind(Own("Column0", far: 0.12f, sways: 1.5f), 96f, 181.5f).Behind(Own("Column1", far: 0.12f, sways: 1.5f), 355.5f, 199.5f);
			m.Behind(Own("Vault"), 139.5f, 109.5f).Behind(Own("Serving"), 219f, 51f);
			m.Hang(Own("Crest"), 201f, 178.5f, "* (You're all standing on a coin.\nThis side's trodden flat.)");
			m.Stand(Own("Plant", 27, 9), 156f, 181.5f, true, "* (A money tree. It grew one coin\nand got told to stop showing off.)", "");
			m.Stand(Own("Rope", 75, 6), 273f, 168f, true, "* (It's a very good queue.\nIt only needs to move.)", "");
			m.Stand(Own("Machine", 24, 9), 120f, 153f, true, "", "");
			m.Things[^1] = m.Things[^1] with { Kind = ThingKind.Talk, Scenes = line.Machine("* (It won't give you another.\nIt says you've had yours.)") };
			m.Stand(Own("Counter", 93, 15), 174f, 132f, true, $"* (BANK OF BRIMFUL.)\n* ({Branch(r.Biome)})", "");
			m.Pools.Add((x, y) =>
			{
				float d = (float)Math.Sqrt(Math.Pow((x - 200f) / 66f, 2) + Math.Pow((y - 158f) / 24f, 2));
				return d < 0.62f ? 0.22f : d < 1f ? 0.1f : 0f;
			});
			foreach (DarkCast who in people)
				Place(m, who);
			// He's behind the counter, so they talk across it
			var silver = new DarkCast
			{
				Key = "Silver", Kind = Silver, When = "!beat:Silver", Facing = -1, Loose = true, Feet = new Vector2(198f, 109.5f),
				Scenes = new[]
				{
					new DarkScene("* MR. SILVER: One copper more\nand we'd be a real silver.", "* MR. SILVER: But then who\nwould I talk to?") { When = "spared:Silver" },
					new DarkScene("* MR. SILVER: Window 9!\nFollow the hands. Everybody\nloves the hands.") { When = line.Done },
					new DarkScene($"* MR. SILVER: Number {line.Serving}! It's\nreally {line.Serving}! Somebody CAME!", "* MR. SILVER: Say something\nbankish. No, YOU say it.",
						"* MR. SILVER: ...Hello. I am one\nordinary silver coin.")
					{
						When = line.Ready, Sets = $"{line.Done}&{next.After(0)}",
						Ask = "* MR. SILVER: Putting something in?", Yes = "Taking out", No = "Looking",
						IfYes = new DarkScene("* MR. SILVER: OUT? He said OUT.\nWho's got the legs? RUN, legs!") { Fights = true },
						IfNo = new DarkScene("* MR. SILVER: Oh! Then you need\na ticket.", $"* (He gives you a new ticket.)\n* ({next.Start:#,0}.)"),
					},
					new DarkScene($"* MR. SILVER: Ticket, please.\nWe're serving number {line.Serving}.", "* MR. SILVER: We've been serving\nit for nine years.") { When = "!met:Silver", Sets = "met:Silver" },
					new DarkScene($"* MR. SILVER: Is that a {line.Serving}? Hold it\nup to the left eye."),
				},
			};
			m.Cast.Add(silver);
			m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(177f, 129f, 42f, 8f)) { Scenes = silver.Scenes, Who = silver, When = silver.When });
			return m;
		}

		private static readonly string[] always = { "Gel", "Rope", "Bottle", "Acorn", "StoneBlock", "Cobweb", "Mushroom", "Torch" };

		/// <summary>Who's waiting: things out of the real chests, then the room's own, then what everybody has too much of. Nobody's there twice.</summary>
		private static RoomObject Guest(DarkRecipe r, int n) => r.Loot.Where(l => ItemID.Search.TryGetId(l, out _)).Select(l => new RoomObject(l, ObjectFamily.Other, 1))
			.Concat(r.Objects.Where(o => o.Id > 0)).Concat(always.Select(l => new RoomObject(l, ObjectFamily.Other, 1)))
			.Where(o => o.Label is { Length: > 0 and <= 20 }).DistinctBy(o => o.Label).ElementAt(n);

		/// <summary>Them, in a coat, with it on their head, or on their back, or in both arms.</summary>
		private static DarkCast Queuer(DarkRecipe r, int n, Vector2 feet, DarkScene[] scenes)
		{
			RoomObject what = Guest(r, n);
			string body = (n % 3) switch { 0 => CostumeBody.Dandy, 1 => CostumeBody.Warden, _ => CostumeBody.Porter };
			return new DarkCast
			{
				Key = "Queue" + n, Feet = feet, Scenes = scenes, Facing = n % 2 == 0 ? -1 : 1,
				Kind = new FoeKind { Key = "queue:" + what.Item, Name = "CUSTOMER", Costume = Costume.OfItem(what.Id, body, n), Fight = () => new SipEnemy() },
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

		private static ChapterMap Hall(DarkRecipe r, TicketLine line)
		{
			// A window every so often, all of them shut, a hand on each pointing at the next. The ninth is a door
			string[] name = { Guest(r, 2).Label, Guest(r, 3).Label, Guest(r, 4).Label };
			// Who's first in the queue isn't who wants to swap first
			int[] spot = r.Dice("hoard/hall/places").Next(3) switch { 0 => new[] { 1, 0, 2 }, 1 => new[] { 1, 2, 0 }, _ => new[] { 2, 0, 1 } };
			Vector2 At(int i) => new(new[] { 198f, 366f, 534f }[spot[i]], 145.5f);
			var people = new[]
			{
				Queuer(r, 2, At(0), line.Scenes(0, name[0], "I moved up a whole step in spring. I still think about it.", $"Look at me! Further back than {name[2]}!", $"{name[2]} says I'm showing off. I AM.", true)),
				Queuer(r, 3, At(1), line.Scenes(1, name[1], $"{name[0]} has been telling me about that step. Every day.", "Oh, it FITS. Feel that. It even smells right.", $"{name[0]}! LOOK what I got! ...{name[0]} is asleep.", true)),
				Queuer(r, 4, At(2), line.Scenes(2, name[2], "Don't stand so close. They'll think we're getting somewhere.", $"You want THIS one? That's the one that gets called! You're so brave.", "Tell us what it's like. On the other side.", true)),
			};
			// A long one, two people deep: a coin on a stack from the side it doesn't have
			var top = new CoinTop(new Vector2(372f, 147f), 366f, 42f, 8f, (x, y) => x < 60 && y is >= 129 and < 171);
			var m = new ChapterMap("hall", new BankSkin(BankFloor.Hall, top, new Color(204, 160, 160)) { Line = line, People = people, Board = new Vector2(690f, 34.5f), Rope = new Vector2(690f, 118.5f), Shut = Own("Shutter") },
				"#####################################",
				"#####################################",
				"#####################################",
				"#####################################",
				"##################################22#",
				"##################################GG#",
				"##..................................#",
				"1...................................#",
				"1...................................#",
				"#####################################",
				"#####################################",
				"#####################################")
			{ LightSize = 0.42f, LightTint = new Color(250, 222, 214) };
			m.Way('1', "lobby").Way('2', "vaults").Gate(line.Done, "* (It's shut. There's a hoof print\nin it, about shin high.)");
			m.Arrivals["2"] = new Vector2(696f, 138f);
			m.Behind(Own("FarHall", far: 0.12f, sways: 1.5f), 372f, 262.5f);
			// (Not a stamp along a wall: every one's its own shape, and they aren't evenly spaced)
			float[] window = { 66f, 150f, 243f, 327f, 408f, 492f, 577.5f };
			for (int n = 2; n <= 8; n++)
				m.Hang(Own("Window" + n), window[n - 2], n is 3 or 6 ? 120f : 118.5f);
			m.Hang(Own("Door"), 690f, 118.5f);
			m.Hang(Own("Runner"), 345f, 171f);
			Look(m, window[0], "* (Window 2. PLEASE USE WINDOW 3.)");
			Look(m, window[1], "* (Window 3. There's a chair with\na hat on it. The hat's on duty.)");
			Look(m, window[2], "* (Window 4. PLEASE USE WINDOW 5.)");
			Look(m, window[3], "* (Window 5. They ran out of\nbricks, and then of interest.)");
			Look(m, window[4], "* (Window 6. PLEASE USE WINDOW 7.)", "* (Somebody's added: DON'T.)");
			Look(m, window[5], "* (Window 7. Stuck half way.\nSo is the broom.)");
			Look(m, window[6], "* (Window 8. PLEASE USE WINDOW 9.\nIt's a door.)");
			foreach (DarkCast who in people)
				Place(m, who);
			Place(m, Guard(line));
			return m;
		}

		/// <summary>Something on the wall, read from under it.</summary>
		private static void Look(ChapterMap m, float x, string text, string more = "", float wide = 60f, float foot = 120f) =>
			m.Things.Add(new DarkThing(ThingKind.Look, new RectangleF(x - wide / 2f, foot - 14f, wide, 14f), text, more));

		private static ChapterMap Vaults(DarkRecipe r)
		{
			// The more they've put away upstairs, the further it goes on
			bool big = r.Count(ObjectFamily.Storage) >= 4 || r.Size >= 350;
			int wide = big ? 36 : 27;
			Dice dice = r.Dice("hoard/vaults");
			var rows = new string[15];
			for (int y = 0; y < rows.Length; y++)
			{
				var row = Enumerable.Repeat(y is >= 6 and <= 10 ? '.' : '#', wide).ToArray();
				row[0] = row[wide - 1] = '#';
				if (y is 8 or 9)
					row[wide - 1] = '3';
				if (y >= 11)
					row[4] = row[5] = y == 14 ? '2' : '.';
				if (y == 7)
					row[wide - 4] = 'c';
				if (y == 9)
					row[16] = 'Z'; // between two piles, or nobody would ever see it
				rows[y] = new string(row);
			}
			float far = wide * 20f;
			var top = new CoinTop(new Vector2(far / 2f, 162f), far / 2f - 12f, 66f, 7f, (x, y) => x is >= 78 and < 122 && y > 162 || x > far - 60f && y is >= 156 and < 204);
			var m = new ChapterMap("vaults", new BankSkin(BankFloor.Vaults, top, new Color(206, 176, 128)), rows)
				{ Lively = true, LightSize = 0.5f, LightTint = new Color(250, 226, 180) };
			m.Way('2', "hall").Way('3', "waiting").Chests("hoard");
			m.Behind(Own("FarVaults", far: 0.12f, sways: 1.5f), far / 2f, 262.5f);
			// Shelves with a lot of dark between them
			for (int i = 0; i * 165 + 100 < far; i++)
			{
				m.Hang(Own("Shelves" + i % 4), 84f + 165f * i, 118.5f);
				Look(m, 84f + 165f * i, new[] { "* (A boat. The label says\nFOR WHEN THERE'S A SEA.)", "* (A present. FROM ME, TO ME,\nLATER.)", "* (A teddy bear, never hugged.)\n* (Mint condition.)", "* (A jar with one bean in it.)\n* (The jar next to it is labelled\nOTHER BEAN.)" }[i % 4], "", 84f);
			}
			// Towers of the same thing, two rows of them, never quite where they were
			var kinds = new List<(string art, int width, string says, string more)>
			{
				("Dirt", 72, "* (999 blocks of dirt.)\n* (Tagged: JUST IN CASE.)", "* (There's a second tag.)\n* (JUST IN CASE OF WHAT?)"),
				("Neat", 72, "* (999 more blocks of dirt.)", "* (Somebody stacked these with a\nruler. Look how proud they are.)"),
				("Wood", 81, "* (999 logs, all leaning the same\nway.)", "* (They're listening to something.)"),
				("Rolled", 81, "* (999 logs. Some have left.)", "* (They got as far as the floor.)"),
				("Bars", 81, "* (998 bars. Something about that\nis bothering you.)", "* (It's bothering the bars too.)"),
				("Chairs", 45, "* (999 chairs.)\n* (Nobody's allowed to sit.)", ""),
			};
			for (int row = 0; row < 2; row++)
				for (float x = row == 0 ? 165f : 247.5f; x < far - 90f; x += 165f)
				{
					var k = dice.Pick(kinds);
					kinds.Remove(k);
					m.Stand(Own(k.art, k.width, 12), x + dice.Between(-3, 3) * 1.5f, row == 0 ? 160.5f : 214.5f, true, k.says, "");
					m.Things[^1] = m.Things[^1] with { More = k.more };
					if (kinds.Count == 0)
						break;
				}
			var things = r.Objects.Where(o => o.Id > 0).ToList();
			if (things.Count > 0)
				m.Put('Z', dice.Pick(things), new DarkScene("* (You have one of these upstairs.)", "* (This one is tagged: COLLATERAL.)"));
			m.Foes.AddRange(RoomFoes.Pick(r, "vaults", big ? 6 : 5));
			return m;
		}

		/// <summary>She's got the number, and one coin, and she's not telling anybody about the coin.</summary>
		private static DarkCast Guard(TicketLine line) => new()
		{
			Key = "Snout", Kind = Snout, When = "!beat:Snout", Feet = new Vector2(637.5f, 142.5f),
			Scenes = new[]
			{
				new DarkScene("* SGT. SNOUT: If anyone asks, I\nsearched you. Thoroughly.", "* SGT. SNOUT: I didn't hear a\nrattle. Did you hear a rattle?") { When = "spared:Snout" },
				new DarkScene("* SGT. SNOUT: Through the door,\ncitizen. Mind the coin.", "* SGT. SNOUT: What coin? WHO\nsaid coin?") { When = line.Done },
				new DarkScene($"* SGT. SNOUT: {line.Serving}? It can't be {line.Serving}.\nI've never had to OPEN it.", "* SGT. SNOUT: Take this one for\nthe waiting room. It's a 1!", "* (She gives you a new ticket. It\nreally is a 1.)")
				{
					When = line.Ready, Sets = line.Done,
					Ask = "* SGT. SNOUT: Any hammers on you?", Yes = "A few", No = "None",
					IfYes = new DarkScene("* SGT. SNOUT: A FEW?!\n* (She pulls the alarm. It's her.)") { Fights = true },
					IfNo = new DarkScene("* SGT. SNOUT: Good. Good.\nNever say that word again."),
				},
				new DarkScene("* SGT. SNOUT: Halt! Empty your\npockets! No, not OUT. In. IN!", $"* SGT. SNOUT: This is window 9.\nWindow 9 is for number {line.Serving}.") { When = "!met:Snout", Sets = "met:Snout" },
				new DarkScene($"* SGT. SNOUT: That's not a {line.Serving}.\nI know a {line.Serving} when I see one.", "* SGT. SNOUT: I've watched that\nboard since I was a piglet."),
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

		private const string Given = "sip:ticket";

		private static ChapterMap Waiting(DarkRecipe r)
		{
			// The puzzle turned round: they've got the first number there is, the board says nought, and nobody here will swap
			var sip = new DarkCast
			{
				Key = "Sip", Kind = Sip, When = "!beat:Sip", Feet = new Vector2(300f, 156f),
				Scenes = new[]
				{
					new DarkScene("* LAST SIP: You look terrible.\nIs this it? Is it TIME?", "* LAST SIP: ...Go on. A small one.\n* (It's cherry.)") { When = "spared:Sip&!sipped", Sets = "sipped", Heals = true },
					new DarkScene("* LAST SIP: I got USED! Did you\nall see that? I got USED!") { When = "sipped" },
					new DarkScene("* LAST SIP: I'm number ONE.\nI've never been a number.", "* LAST SIP: So is it now? Is it\nan emergency?")
					{
						When = Given, Ask = "* (It's staring at your HP.)", Yes = "Emergency!", No = "Not today",
						IfYes = new DarkScene("* LAST SIP: REALLY?! Wait. Prove\nit. I have to be SURE.") { Fights = true },
						IfNo = new DarkScene("* LAST SIP: No. No, of course.\nBetter save me."),
					},
					new DarkScene("* LAST SIP: I'm being saved for\nan emergency.", "* LAST SIP: There have been\neleven so far. None of them was\nthe one.")
						{ When = "!met:Sip", Sets = "met:Sip" },
					new DarkScene("* LAST SIP: They never gave me a\nticket. You don't get one if\nyou're only just in case.")
					{
						Ask = "* (Give it your number 1?)", Yes = "Give it", No = "Keep it",
						IfYes = new DarkScene("* LAST SIP: For ME? To KEEP?", "* (Behind the curtain, somebody\ndrops a cup.)", "* (The board goes up by one.)") { Sets = Given },
						IfNo = new DarkScene("* LAST SIP: No, no. It suits you."),
					},
				},
			};
			string[] name = { Guest(r, 5).Label, Guest(r, 6).Label };
			DarkScene Say(int i, string line) => new(TicketLine.Pages(name[i], line));
			static DarkScene With(DarkScene scene, string when, string sets = null)
			{
				(scene.When, scene.Sets) = (when, sets);
				return scene;
			}
			var one = Queuer(r, 5, new Vector2(136.5f, 154.5f), new[]
			{
				With(Say(0, $"It went UP. I saw it. {name[1]}, did you see it?"), Given),
				With(Say(0, "Number 1? You'll be next, then. You've been next for nine years."), "!waited:0", "waited:0"),
				Say(0, "Swap? Mine's 9,001. I couldn't do that to you."),
			});
			var two = Queuer(r, 6, new Vector2(211.5f, 175.5f), new[]
			{
				With(Say(1, "I missed it! I was reading! What's a 1 look like?"), Given),
				new DarkScene(TicketLine.Pages(name[1], "It says here they've invented the door.").Concat(TicketLine.Pages(name[0], "Don't tell me how it ends.")).ToArray()) { When = "!waited:1", Sets = "waited:1" },
				Say(1, "I'd ask the bottle. It hasn't got one."),
			});
			var top = new CoinTop(new Vector2(210f, 153f), 132f, 54f, 3.4f, (x, y) => x < 120 && y is >= 135 and < 177 || x is >= 290 and < 350 && y > 160);
			var m = new ChapterMap("waiting", new BankSkin(BankFloor.Waiting, top, new Color(190, 178, 124))
				{
					Board = new Vector2(102f, 48f), Says = () => DarkStory.Is(Given) ? "1" : "0", Held = () => DarkStory.Is(Given) ? 0 : 1,
					Others = new (DarkCast, Func<int>)[] { (sip, () => DarkStory.Is(Given) ? 1 : 0), (one, () => 9001), (two, () => 9002) },
					Rope = new Vector2(320f, 210f), Shut = Own("Stile1"),
				},
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"####S............####",
				"3................####",
				"3................####",
				"####.............####",
				"###############GG####",
				"###############44####")
			{ LightSize = 0.42f, LightTint = new Color(244, 234, 200) };
			m.Way('3', "vaults").Way('4', "last").Gate(Given, "* (It only turns for the number on\nthe board.)");
			m.Arrivals["4"] = new Vector2(320f, 190.5f);
			m.Behind(Own("FarWaiting", far: 0.12f, sways: 1.5f), 210f, 262.5f).Behind(Own("Board0"), 102f, 63f).Behind(Own("Fortune"), 316.5f, 78f);
			m.Hang(Own("Reception"), 244.5f, 121.5f).Hang(Own("Stile0"), 320f, 210f);
			m.Say('S', "* (Everyone in here's waiting for\nyou.)\n* (You feel needed.)");
			m.Stand(Own("Sofa", 90, 14), 165f, 127.5f, true, "* (A sofa with a dent in it.)\n* (The dent has a reservation.)", "");
			m.Stand(Own("Fern", 21, 9), 252f, 195f, true, "* (It's plastic. It's dying anyway.)", "");
			m.Stand(Own("Table", 42, 9), 160.5f, 190.5f, true, "* (Magazines. The newest one is\nabout the invention of the door.)", "");
			Look(m, 244f, "* (BACK IN FIVE MINUTES.)", "* (There's a cup of tea in there.\nIt has a skin like a drum.)", 66f, 121f);
			Look(m, 330f, "* (OUR FORTUNE, year by year.)\n* (It's a very straight line.\nIt's lying on the floor.)", "", 24f, 121f);
			foreach (DarkCast who in new[] { one, two, sip })
				Place(m, who);
			return m;
		}

		private static ChapterMap LastDoor(DarkRecipe r)
		{
			var wheels = new FortuneLock("fortune", r.Dice("hoard/fortune"), 111f, 42f, 55.5f) { Done = new DarkScene("* (0000.)\n* (Every bolt in it goes at once.)") };
			var top = new CoinTop(new Vector2(210f, 153f), 132f, 54f, 3.4f, (x, y) => x is >= 114 and < 166 && y > 160);
			var m = new ChapterMap("last", new BankSkin(BankFloor.Last, top, new Color(160, 186, 210)) { Rope = new Vector2(300f, 120f), Shut = Own("Bolts") },
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"##############55#####",
				"##############GG#####",
				"####.............####",
				"####.............####",
				"####.............####",
				"#####...........#####",
				"######..#############",
				"######44#############")
			{ LightSize = 0.42f, LightTint = new Color(206, 226, 244) };
			m.Way('4', "waiting").Way('5', "grand").Gate("solved:fortune|spared:Turnkey", "* (Three bolts, and no keyhole.\nJust the wheels.)");
			m.Arrivals["5"] = new Vector2(300f, 136f);
			m.Behind(Own("FarLast", far: 0.12f, sways: 1.5f), 210f, 262.5f);
			m.Hang(Own("Drums"), 174f, 120f).Hang(Own("Way"), 300f, 120f).With(wheels);
			m.Stand(Own("Keys", 60, 12), 225f, 193.5f, true, "* (Keys. Hundreds. Every one\nthey've tried.)", "* (There's no keyhole.)");
			Look(m, 265f, "* (OUR FORTUNE, it says, under the\nlittle chests. Turn to match.)", "", 14f, 121f);
			Place(m, new DarkCast
			{
				Key = "Turnkey", Kind = Turnkey, When = "!beat:Turnkey", Feet = new Vector2(309f, 171f),
				Scenes = new[]
				{
					new DarkScene("* TURNKEY: I turned! All the way\nround! And I'm still HERE!", "* TURNKEY: Go on in. I've got\nother doors to see to. ALL of\nthem.") { When = "spared:Turnkey" },
					new DarkScene("* TURNKEY: You did it without me.\nOh, thank you. Thank you.") { When = "solved:fortune" },
					new DarkScene("* TURNKEY: Please don't look at\nme like I'm a key.", $"* TURNKEY: It says {wheels.Boast} because\nthat's what he TELLS people.", "* TURNKEY: Nobody's ever put in\nwhat's really in there.") { When = "!met:Turnkey", Sets = "met:Turnkey" },
					new DarkScene("* TURNKEY: Golden keys work once.\nThen, poof. So I just stand here.")
					{
						Ask = "* (He'd fit this door exactly.)", Yes = "Turn him", No = "Let him be",
						IfYes = new DarkScene("* TURNKEY: You're holding me.\nWhy are you HOLDING me?!") { Fights = true },
						IfNo = new DarkScene("* TURNKEY: Nobody ever says that\nto a key."),
					},
				},
			});
			return m;
		}

		private static ChapterMap GrandVault(DarkRecipe r)
		{
			// The biggest room there is, with nothing in it
			var top = new CoinTop(new Vector2(210f, 171f), 144f, 66f, 2f, (x, y) => x is >= 184 and < 236 && y > 171);
			var m = new ChapterMap("grand", new BankSkin(BankFloor.Last, top, new Color(160, 186, 210)) { Rope = new Vector2(210f, 129f), Shut = Own("Chair", 45, 9) },
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"##########6##########",
				"##########G##########",
				"######.........######",
				"####.............####",
				"####.............####",
				"####.............####",
				"#####...........#####",
				"#########...#########",
				"#########...#########",
				"#########555#########")
			{ LightSize = 0.5f, LightTint = new Color(196, 214, 240) };
			m.Way('5', "last").Way('6', "fountain");
			m.Arrivals["6"] = new Vector2(210f, 138f);
			m.Gate(BrimfulDone, "* (His chair's in the way of the\nback door. So is he.)");
			m.Behind(Own("FarLast", far: 0.12f, sways: 1.5f), 210f, 262.5f).Behind(Own("Boxes"), 210f, 213f);
			m.Hang(Own("Dropped"), 283.5f, 195f, "");
			m.Things.Add(new DarkThing(ThingKind.Look, new RectangleF(273f, 186f, 21f, 12f), "* (A copper on the floor. It looks\nembarrassed.)"));
			Look(m, 150f, "* (You look in a box. It's empty.)", "* (So is the next one.)\n* (So are all of them.)", 50f, 121f);
			Look(m, 270f, "* (A box with a label. MY FIRST\nCOPPER.)", "* (It's not in there.)", 50f, 121f);
			string first = Kept(r, 0)?.Label;
			Place(m, new DarkCast
			{
				Key = "Brimful", Kind = Brimful, When = "!beat:Brimful&!spared:Brimful", Feet = new Vector2(210f, 172.5f),
				Scenes = new[]
				{
					new DarkScene("* MR. BRIMFUL: Back again?\nThe answer is LATER.")
					{
						When = "met:Brimful",
						Then = new DarkScene
						{
							Ask = "* (Ask for a withdrawal?)", Yes = "Insist", No = "Later",
							IfYes = new DarkScene { Fights = true },
						},
					},
					new DarkScene("* MR. BRIMFUL: Our best customer!\nWelcome to the GRAND VAULT!", "* MR. BRIMFUL: Behold! It goes on\nfor... Please don't open those.",
						first is { Length: > 0 and <= 20 } ? $"* MR. BRIMFUL: You'd like what\nback? Your {first}?" : "* MR. BRIMFUL: You'd like\nsomething BACK?",
						"* MR. BRIMFUL: There's a form. I'll\nfile it for you. Under L.", "* (L is for LATER.)\n* (There's only the one drawer.)", "* MR. BRIMFUL: No. NO. Nothing\nleaves this bank!")
					{
						Sets = "met:Brimful", Fights = true,
					},
				},
			});
			return m;
		}

		private static ChapterMap Fountain(DarkRecipe r)
		{
			var top = new CoinTop(new Vector2(210f, 141f), 134f, 60f, 2f, (x, y) => x is >= 184 and < 236 && y > 141);
			var m = new ChapterMap("fountain", new BankSkin(BankFloor.Last, top, new Color(160, 186, 210)) { Light = new Vector2(210f, 100f) },
				"#####################",
				"#####################",
				"#####################",
				"#####################",
				"#######.ffFff.#######",
				"#####...........#####",
				"####..A.......D..####",
				"####.............####",
				"#####...W...L...#####",
				"#######.......#######",
				"#########...#########",
				"#########666#########")
			{ LightSize = 0.42f, LightTint = new Color(206, 226, 244) };
			m.Behind(Own("FarLast", far: 0.12f, sways: 1.5f), 210f, 262.5f);
			// It's got nobody in it when everybody's been fought, and the money still wants to go
			m.Hang(Own("Trail"), 210f, 189f);
			m.Stand(Own("Lean0", 24, 9), 114f, 126f, true, "* (It isn't falling over.\nIt's leaning in.)", "");
			m.Stand(Own("Lean1", 24, 9), 309f, 127.5f, true, "* (This one hasn't made its mind\nup yet.)", "");
			m.Way('6', "grand");
			m.Put('A', new DarkCast
			{
				Key = "BrimfulAfter", Kind = Brimful, When = "spared:Brimful", Facing = 1,
				Scenes = new[]
				{
					new DarkScene("* MR. BRIMFUL: Somebody left a key\nin me once. And went away.", "* MR. BRIMFUL: So I locked\neverything. I thought that was\nthe job.",
						"* MR. BRIMFUL: Now I've got one\ncopper. Listen.\n* (Clink.)", "* MR. BRIMFUL: Take your things.\nGo on, before I count them."),
				},
			});
			m.Put('D', new DarkCast
			{
				Key = "SilverAfter", Kind = Silver, When = "spared:Silver",
				Scenes = new[]
				{
					new DarkScene("* MR. SILVER: He paid us! One\ncopper! We gave it back.", "* MR. SILVER: He needed it more.\nThe vote was 99 to nothing.") { When = "spared:Brimful" },
					new DarkScene("* MR. SILVER: The bank's shut.\nWe've never been out of the coat."),
				},
			});
			m.Put('L', new DarkCast
			{
				Key = "SipAfter", Kind = Sip, When = "sipped",
				Scenes = new[] { new DarkScene("* LAST SIP: I'm half empty now.\nBest day of my life.") },
			});
			RoomObject kept = Kept(r, 0);
			PutKept(m, 'W', kept, new DarkScene($"* (Your {kept?.Label},\non its way out.)", "* (You promise you'll use it.)\n* (You both know how that goes.)"),
				new DarkScene("* (A ticket on the floor.)\n* (9,003.)"));
			return m;
		}

		// ---------------------------------------------------------------- who works there

		// (Drawn by tools/art/hoard_cast.py)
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

		protected override string Arrival => "* TURNKEY can't look!";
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
