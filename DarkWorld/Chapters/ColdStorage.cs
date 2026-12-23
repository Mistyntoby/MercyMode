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
	/// Cold Storage: any room in the snow. It's where everything goes that's being saved for later: the good potion, the cake,
	/// the perfect battle cry. Whatever gets used is gone, so the ice machine who runs the place has seen to it that later never
	/// comes. (Everybody in there says they want to be kept. Nobody's asked them twice.)
	/// </summary>
	public sealed class ColdStorage : DarkChapter
	{
		public override string Title => "Cold Storage";

		public override float Score(DarkRecipe r)
		{
			// Snow is enough by itself. Anywhere else it takes a room full of frozen things
			float s = r.Biome == DarkBiome.Snow ? 16f : 0f;
			int frozen = r.Objects.Where(IsCold).Sum(o => o.Count);
			s += Math.Min(s > 0f ? 2f : 12f, frozen * 3f);
			return r.Objects.Any(o => o.Item == "IceMachine") ? s + 4f : s;
		}

		private static bool IsCold(RoomObject o) => new[] { "Ice", "Frozen", "Snow", "Frost", "Icicle" }.Any(w => o.Item.StartsWith(w, StringComparison.Ordinal) || o.Item.Contains("/" + w));

		public override string Arrival(DarkRecipe r) => r.Night
			? "* (You fell into a strange, dark place.)\n* (You can see your breath.)"
			: "* (You fell into a strange, dark place.)\n* (Somewhere, a fridge hums.)";

		private static readonly TileSkin skin = new("MercyMode/DarkWorld/Tiles/ColdStorage");

		public override DarkPlace Build(DarkRecipe r)
		{
			// The bigger the room was, the more aisles
			int aisles = r.Size < 140 ? 1 : r.Size < 420 ? 2 : 3;
			var rooms = new List<DarkMap> { Dock(r) };
			for (int i = 0; i < aisles; i++)
				rooms.Add(Aisle(r, i, aisles));
			rooms.Add(Occasion(r, aisles));
			rooms.Add(Engine(r));
			rooms.Add(Fountain(r));
			return new DarkPlace("dock", rooms);
		}

		/// <summary>Something out of the real chests, if there's a name short enough to say: "Life Crystal".</summary>
		private static RoomObject Treasure(DarkRecipe r) =>
			r.Loot.Select(n => new RoomObject(n, ObjectFamily.Other, 1)).FirstOrDefault(o => o.Label.Length is > 0 and <= 20);

		private static string Treat => ItemID.Search.GetName(ItemID.SliceOfCake);

		// ---------------------------------------------------------------- the rooms

		private static ChapterMap Dock(DarkRecipe r)
		{
			var m = new ChapterMap("dock", skin,
				"########################",
				"##########111###########",
				"##########...###########",
				"##########...###########",
				"##########GGG###########",
				"####................####",
				"####t.........A....t####",
				"####................####",
				"##...B............B...##",
				"##..BB..rrrrrrrr..BB..##",
				"##......rrrrrrrr......##",
				"##..Z...rrrPrrrr...p..##",
				"##......rrrrrrrr......##",
				"####................####",
				"####..i..........b..####",
				"########################",
				"########################");
			m.Way('1', "aisle1").Gate("tagged|beat:Tagsby|spared:Tagsby", "* (Staff and items only.)\n* (You're not staff.)");
			m.Say('i', "* (COLD STORAGE. Items in: here.)\n* (Items out: )", "* (Nobody ever painted the rest.)");
			m.Say('B', "* (A crate. It says LATER on it.)", "* (So do all the others.)");
			m.Say('b', "* (Blocks of ice, for keeping ice.)");
			m.Say('p', "* (A fish, frozen solid. The tag\nsays: FOR FRIDAY.)", "* (It doesn't say which Friday.)");
			m.Put('Z', r.Objects.FirstOrDefault(o => o.Family is not (ObjectFamily.Door or ObjectFamily.Trap) && o.Id > 0),
				new DarkScene("* (It's yours. There's a tag on it:\nDO NOT USE. FOR LATER.)", "* (That's your handwriting.)"));
			m.Put('A', new DarkCast
			{
				Key = "Tagsby", Kind = Tagsby, When = "!beat:Tagsby",
				Scenes = new[]
				{
					new DarkScene("* TAGSBY: I made a stamp that says TODAY.", "* TAGSBY: I've stamped the desk, the door and both my feet.") { When = "spared:Tagsby" },
					new DarkScene("* TAGSBY: You've been filed. In you go, and try not to thaw.") { When = "tagged" },
					new DarkScene("* TAGSBY: Item! On the scale! Hands where I can weigh them!", "* TAGSBY: One adventurer. Slightly used. Best before... hmm.")
					{
						Sets = "tagged",
						Ask = "* TAGSBY: Best before when?", Yes = "Today", No = "Later",
						IfYes = new DarkScene("* TAGSBY: TODAY? There IS no stamp for today!", "* TAGSBY: Hold still. I'll have to do it BY HAND.") { Fights = true },
						IfNo = new DarkScene("* TAGSBY: Later. Correct. It's the only stamp we have.", "* TAGSBY: Your aisle's straight ahead."),
					},
				},
			});
			return m;
		}

		private static ChapterMap Aisle(DarkRecipe r, int i, int of)
		{
			// Dug into the ice when the room was down there itself
			bool grown = r.Depth > 0.35f && i > 0, last = i == of - 1;
			string name = $"aisle{i + 1}", back = i == 0 ? "dock" : $"aisle{i}", next = last ? "occasion" : $"aisle{i + 2}";
			char from = (char)('1' + i), to = (char)('2' + i);
			// Up from the dock, along, and up again at the end
			bool sideways = i == 1;
			var maker = new RoomMaker
			{
				Shape = grown ? RoomMaker.Style.Cave : i == 2 ? RoomMaker.Style.Walk : RoomMaker.Style.Hall,
				// (The only aisle has everyone in it, so it needs the room)
				Width = 26 + 2 * Math.Min(3, r.Size / 150) + (of == 1 ? 4 : 0), Height = sideways ? 18 : 22,
				South = sideways ? "" : from.ToString(), West = sideways ? from.ToString() : "",
				North = last ? to.ToString() : "", East = last ? "" : to.ToString(),
				Holds = (last ? "cE" : "") + (i == 0 ? "A" : "") + (i == 1 ? "S" : "") + "Z",
				Clutter = "oBbBp", Lots = of == 1 ? 3 : 5 + i, Carpet = sideways,
			};
			// (Some small ones come out with no corner to put an enemy in: another go. Looked at empty, so who's still standing
			// around in it can't change the outcome)
			string[] rows = null;
			for (int go = 0; go < 6; go++)
			{
				rows = maker.Make(r, $"cold/{name}/{go}");
				if (DarkFoes.Spots(new ChapterMap(name, skin, rows).Way(from, back).Way(to, next), 2).Count == 2)
					break;
			}
			var m = new ChapterMap(name, skin, rows) { Lively = true };
			m.Way(from, back).Way(to, next);
			Dice dice = r.Dice("cold/props" + i);
			m.Say('B', dice.Pick(new[] { "* (Potions. Forty of them. FOR A HARD FIGHT, says the tag.)", "* (Bombs. The tag says: FOR WHEN I REALLY NEED BOMBS.)", "* (Seeds. The tag says: SPRING.)", "* (Fancy candles. NOT FOR BURNING.)" }),
				dice.Pick(new[] { "* (The dust on it is frozen too.)", "* (Nobody's lifted the lid in years.)" }));
			m.Say('b', "* (Blocks of ice, stacked by age. The oldest is a bit smug.)");
			m.Say('p', "* (A fish in a block of ice. It looks surprised.)");
			m.Say('S', "* (Your breath hangs in the air.)\n* (You feel well preserved.)");
			var things = r.Objects.Where(o => o.Id > 0).ToList();
			if (things.Count > 0)
			{
				RoomObject o = dice.Pick(things);
				m.Put('Z', o, new DarkScene(o.Count > 1 ? $"* (You've got {o.Count} of these at home. This one's the SPARE.)" : "* (You've got one just like it. This one's for BEST.)", "* (It's never been touched.)"));
			}
			if (i == 0)
				m.Put('A', Flinx());
			if (last)
			{
				m.Chests("cold");
				m.Put('E', Bottle());
			}
			m.Foes.AddRange(RoomFoes.Pick(r, "cold/" + name, 2 + (r.Size > 300 ? 1 : 0), ObjectFamily.Door));
			return m;
		}

		private static DarkCast Flinx() => new()
		{
			Key = "Flinka", Kind = Flinka, When = "!beat:Flinka",
			Scenes = new[]
			{
				new DarkScene("* FLINKA: Somebody hugged me. ON PURPOSE.", "* FLINKA: I'm not saving that one. I'm having it right now.") { When = "spared:Flinka" },
				new DarkScene("* FLINKA: Stay back! I'm WARM!", "* FLINKA: They keep me out here so I don't melt anybody.", "* FLINKA: It's fine. I've got a hug saved up. It's getting quite big.")
				{
					Ask = "* (She's extremely fluffy.)", Yes = "Hug her", No = "Wave",
					IfYes = new DarkScene("* FLINKA: No no no, you'll THAW! ...Okay. ONE. Brace yourself!") { Fights = true },
					IfNo = new DarkScene("* FLINKA: A wave! That's nearly a hug. I'm keeping it."),
				},
			},
		};

		private static DarkCast Bottle() => new()
		{
			Key = "Sipsworth", Kind = Sipsworth, When = "!beat:Sipsworth",
			Scenes = new[]
			{
				new DarkScene("* SIPSWORTH: I'm half empty.", "* SIPSWORTH: It's the best half of my life.") { When = "spared:Sipsworth" },
				new DarkScene("* SIPSWORTH: Careful! I'm for emergencies.", "* SIPSWORTH: You carried my brother for years. You died with him in your pocket.", "* SIPSWORTH: Eleven times. Never opened. We were all so PROUD.")
				{
					Ask = "* (You're a little thirsty.)", Yes = "Uncork him", No = "Save him",
					IfYes = new DarkScene("* SIPSWORTH: THIS is your emergency? This? PROVE it!") { Fights = true },
					IfNo = new DarkScene("* SIPSWORTH: Quite right. The next one, then.", "* SIPSWORTH: It's always the next one."),
				},
			},
		};

		private static ChapterMap Occasion(DarkRecipe r, int aisles)
		{
			char from = (char)('1' + aisles);
			var m = new ChapterMap("occasion", skin, new[]
			{
				"##########################",
				"###########888############",
				"###########...############",
				"###########...############",
				"####..................####",
				"####t..........H.....t####",
				"####..................####",
				"###...rrrrrrrrrrrrrr...###",
				"###...rrrrrrrrrrrrrr...###",
				"###...rrTrrrYrrrLrrr...###",
				"###...rrrrrrrrrrrrrr...###",
				"###...rrrrrrrrrrrrrr...###",
				"###.o................o.###",
				"###...S...........b....###",
				"####..................####",
				"###########...############",
				"###########...############",
				"###########111############",
			}.Select(s => s.Replace('1', from)).ToArray());
			m.Way(from, $"aisle{aisles}").Way('8', "engine");
			m.Say('b', "* (Party hats. The box has never been opened.)").Say('S', "* (Everything's ready for a party.)\n* (You feel a bit early.)");
			RoomObject table = r.First(ObjectFamily.Table), prize = Treasure(r);
			void Set(char mark, RoomObject what, DarkScene says)
			{
				if (what != null && what.Id > 0)
					m.Put(mark, what, says);
				else
					m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(m.Mark(mark).X - 8f, m.Mark(mark).Y - 14f, 16f, 14f)) { Scenes = new[] { says } });
			}
			Set('T', table, new DarkScene(table != null ? "* (Your table, with the GOOD cloth on. It's still in its wrapper.)" : "* (There's a space marked TABLE. You were going to get a nice one.)"));
			Set('Y', new RoomObject(Treat, ObjectFamily.Other, 1), new DarkScene("* (Cake. It says: FOR A SPECIAL OCCASION.)", "* (There are nine more tags under that one.)"));
			Set('L', prize, new DarkScene(prize != null ? $"* (Your {prize.Label}. TOO GOOD TO USE.)" : "* (A shelf for your best thing. The tag says: STILL LOOKING.)"));
			m.Put('H', new DarkCast
			{
				Key = "Halfdan", Kind = Halfdan, When = "!beat:Halfdan",
				Scenes = new[]
				{
					new DarkScene("* HALFDAN: I nearly shouted it! It was RIGHT there!", "* HALFDAN: Go on up. She's by the fan. She's always by the fan.") { When = "spared:Halfdan" },
					new DarkScene("* HALFDAN: Hush! I'm holding in a battle cry.", "* HALFDAN: Nine hundred years. It's a really good one.", "* HALFDAN: It has to be the right battle. Not the mammoth. Not the OTHER mammoth.")
					{
						Ask = "* (He's holding his breath.)", Yes = "En garde", No = "Not today",
						IfYes = new DarkScene("* HALFDAN: Is it this one? It might be this one! I'll warm up!") { Fights = true },
						IfNo = new DarkScene("* HALFDAN: Pffffff. That's all right. I've got plenty of breath saved."),
					},
				},
			});
			return m;
		}

		private static ChapterMap Engine(DarkRecipe r)
		{
			var m = new ChapterMap("engine", skin,
				"########################",
				"##########999###########",
				"##########...###########",
				"##########...###########",
				"##########GGG###########",
				"######............######",
				"######.o........o.######",
				"####......rrr.......####",
				"####t.....rrr......t####",
				"###.......rAr........###",
				"###.......rrr........###",
				"###..o....rrr.....o..###",
				"###.......rrr........###",
				"####b.....rrr......B####",
				"######....rrr.....######",
				"##########...###########",
				"##########...###########",
				"##########888###########");
			m.Way('8', "occasion").Way('9', "fountain");
			m.Gate("beat:Keepsake|spared:Keepsake", "* (Frozen shut. The hum gets louder when you touch it.)");
			m.Say('b', "* (Spare ice. For the spare ice.)").Say('B', "* (A crate marked NOW. It's nailed shut.)");
			RoomObject prize = Treasure(r);
			m.Put('A', new DarkCast
			{
				Key = "Keepsake", Kind = Keepsake, When = "!beat:Keepsake&!spared:Keepsake",
				Scenes = new[]
				{
					new DarkScene("* MISS KEEPSAKE: Back again, dear? You haven't aged a day. Good.")
					{
						When = "met:Keepsake",
						Then = new DarkScene { Ask = "* (Get past her?)", Yes = "Fight on", No = "Not yet", IfYes = new DarkScene { Fights = true } },
					},
					new DarkScene("* MISS KEEPSAKE: Shut the door, dear. You're letting the NOW in.",
						"* MISS KEEPSAKE: You all say it. \"I'll save this for later.\" So I save it.",
						"* MISS KEEPSAKE: And then somebody comes and USES it. And it's gone.",
						"* MISS KEEPSAKE: So I had a word with later. It isn't coming.",
						prize != null ? $"* MISS KEEPSAKE: I'll put you beside your {prize.Label}." : "* MISS KEEPSAKE: I've cleared you a lovely spot, right at the front.",
						"* MISS KEEPSAKE: You'll keep, dear. You'll KEEP.")
					{
						Sets = "met:Keepsake", Fights = true,
					},
				},
			});
			return m;
		}

		private static ChapterMap Fountain(DarkRecipe r)
		{
			var m = new ChapterMap("fountain", skin,
				"########################",
				"########################",
				"########################",
				"########........########",
				"#####....ffFff.....#####",
				"####................####",
				"###...A..........H...###",
				"##..o..............o..##",
				"##....................##",
				"##....E..........Y....##",
				"###..................###",
				"####.o............o.####",
				"######............######",
				"##########...###########",
				"##########...###########",
				"##########999###########");
			m.Way('9', "engine");
			RoomObject prize = Treasure(r);
			m.Put('A', new DarkCast
			{
				Key = "KeepsakeAfter", Kind = Keepsake, When = "spared:Keepsake", Facing = 1,
				Scenes = new[]
				{
					new DarkScene("* MISS KEEPSAKE: We cut the cake. It was gone in four minutes.",
						"* MISS KEEPSAKE: But nobody will stop talking about it. So I suppose it kept.",
						prize != null ? $"* MISS KEEPSAKE: Go home, dear. Use your {prize.Label}." : "* MISS KEEPSAKE: Go home, dear. Open something nice."),
				},
			});
			m.Put('E', new DarkCast
			{
				Key = "FlinkaAfter", Kind = Flinka, When = "spared:Flinka", Facing = 1,
				Scenes = new[]
				{
					new DarkScene("* FLINKA: Did you know her back is warm? Fridges are ALWAYS warm at the back.", "* FLINKA: She never told anyone. We're sitting back to back now.") { When = "spared:Keepsake" },
					new DarkScene("* FLINKA: The humming stopped. Everything's dripping.", "* FLINKA: ...Was that me?"),
				},
			});
			m.Put('H', new DarkCast
			{
				Key = "HalfdanAfter", Kind = Halfdan, When = "spared:Halfdan",
				Scenes = new[]
				{
					new DarkScene("* HALFDAN: I shouted it! In front of everyone!", "* HALFDAN: It was \"CAKE\".") { When = "spared:Keepsake" },
					new DarkScene("* HALFDAN: So that was the big battle. And I missed it.", "* HALFDAN: I was saving my breath."),
				},
			});
			m.Put('Y', new DarkCast
			{
				Key = "SipsworthAfter", Kind = Sipsworth, When = "spared:Sipsworth",
				Scenes = new[]
				{
					new DarkScene("* SIPSWORTH: Somebody stubbed a toe. It was an EMERGENCY.", "* SIPSWORTH: I was magnificent. I'm empty! They can FILL me again! Did you know?") { When = "spared:Keepsake" },
					new DarkScene("* SIPSWORTH: No one to save me for anyone now.", "* SIPSWORTH: Would you like a sip? Before I'm warm."),
				},
			});
			return m;
		}

		// ---------------------------------------------------------------- who works there

		// (No drawings yet: until there are, everyone wears the Terraria sprite they come from)
		public static readonly FoeKind Tagsby = new() { Key = "Tagsby", Name = "TAGSBY", Tough = 1.2f, Costume = Costume.OfNpc(NPCID.Penguin), Fight = () => new TagsbyEnemy() };
		public static readonly FoeKind Flinka = new() { Key = "Flinka", Name = "FLINKA", Tough = 1.4f, Gait = Gait.Hop, Costume = Costume.OfNpc(NPCID.SnowFlinx), Fight = () => new FlinkaEnemy() };
		public static readonly FoeKind Sipsworth = new() { Key = "Sipsworth", Name = "SIPSWORTH", Tough = 1.5f, Costume = Costume.OfItem(ItemID.GreaterHealingPotion, CostumeBody.Coat, 1), Fight = () => new SipsworthEnemy() };
		public static readonly FoeKind Halfdan = new() { Key = "Halfdan", Name = "HALFDAN", Tough = 1.9f, Strong = 1.1f, Costume = Costume.OfNpc(NPCID.UndeadViking), Fight = () => new HalfdanEnemy() };
		public static readonly FoeKind Keepsake = new() { Key = "Keepsake", Name = "MISS KEEPSAKE", Tough = 4f, Strong = 1.2f, Boss = true, Costume = Costume.OfItem(ItemID.IceMachine, CostumeBody.Cape, 2), Fight = () => new KeepsakeEnemy() };
	}

	/// <summary>The penguin on the desk: everything that comes in gets a tag.</summary>
	public class TagsbyEnemy : DarkEnemy
	{
		protected override string Arrival => "* TAGSBY took a number!";
		protected override string CheckText => "* Desk clerk. Has filed himself twice, for practice.";
		protected override string[] Bubbles => new[] { "NEXT!", "Sign here. And here.", "[shake]STAMP![/shake]", "No walk-ins!", "This side up!" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} can't find the form for you.", "* {0} lost a form.", "Fill in", "Do the\npaperwork",
				"* You fill it in, in your best writing. {0} holds it to his heart.", "* You fill in a form. It was the wrong colour. {0} is unwell."),
			new("* {0}'s stamp has run dry.", "* {0}'s stamp is dry.", "Ink", "Find some\nink",
				"* You find him some ink. {0} stamps the air, for joy.", "* You ink the stamp. It was full. {0} has blue feet now."),
			new("* {0} slipped, and hopes nobody saw.", "* {0} slipped over.", "Slide", "Slide\nalong",
				"* You slide too, on purpose. {0} says it's called a shortcut.", "* You slide past. {0} was standing up. He isn't now."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			// Down the ice on his belly
			() => new LaneDash((p, v) => Shots.Npc(NPCID.Penguin, p, v, 1f, 1f, new Vector2(18f, 14f), rotate: false), Hard ? 42 : 56) { Speed = Hard ? 7.5f : 6.2f }.Lasting(TurnTicks),
			() => new GapRows(ColdShots.Tag, Hard ? 40 : 52) { Spacing = 19f, GapSize = 50f }.Lasting(TurnTicks),
			// Stamped
			() => new Slam((p, v) => Shots.Item(ItemID.IceBlock, p, v, 1.8f, 1.1f, new Vector2(28f)), ColdShots.Tag, Hard ? 56 : 72) { Width = 34f, Shards = 2 }.Lasting(TurnTicks));
	}

	/// <summary>A flinx: the one warm thing in the building.</summary>
	public class FlinkaEnemy : DarkEnemy
	{
		private static Bullet Fluff(Vector2 p, Vector2 v) => DarkShots.Fluff(p, v, Main.rand.NextFloat(5f, 8f));

		protected override string Arrival => "* FLINKA opened her arms!";
		protected override string CheckText => "* A year's worth of hugs in one flinx. Handle with care.";
		protected override string[] Bubbles => new[] { "[wave]HUG![/wave]", "Sorry! Sorry!", "Am I too warm?", "Incoming!", "[tremble]Don't melt![/tremble]" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} is afraid she'll melt you.", "* {0} fears melting you.", "Reassure", "Show you're\nsolid",
				"* You knock on your own head. Solid. {0} comes a step closer.", "* You say you won't melt. {0} hadn't thought of that. Now she has."),
			new("* {0}'s fur is full of ice.", "* {0}'s fur is icy.", "Brush", "Comb out\nthe ice",
				"* You comb it out, bit by bit. {0} is twice the size and very pleased.", "* You brush her the wrong way. {0} is a perfect sphere."),
			new("* {0} is holding out both arms.", "* {0} wants a hug.", "Hug", "Just\ndo it",
				"* You hug her. It's like a loaf of bread. {0} hums.", "* You hug her too early. {0} wasn't ready and panics."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new Bouncers((p, v) => Shots.Npc(NPCID.SnowFlinx, p, v, 0.7f, 0.9f, new Vector2(16f), rotate: false), Hard ? 26 : 36).Lasting(TurnTicks),
			// They only want to be close
			() => new Homing(Fluff, Hard ? 24 : 34) { Speed = Hard ? 1.9f : 1.6f, Turn = 0.03f, SteerTicks = 80 }.Lasting(TurnTicks),
			// Group hug
			() => new ClosingRing(Fluff, Hard ? 60 : 78) { Count = 14, GapSize = 4 }.Lasting(TurnTicks));
	}

	/// <summary>The potion nobody ever drank.</summary>
	public class SipsworthEnemy : DarkEnemy
	{
		private static readonly Color Red = new(255, 80, 110);

		protected override string Arrival => "* SIPSWORTH popped his cork!";
		protected override string CheckText => "* Heals 150 HP. Has healed 0 so far.";
		protected override string[] Bubbles => new[] { "Is it an emergency?", "Not a DROP!", "Vintage!", "[shake]Shaken![/shake]", "Read the label!" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} is fizzing. The pressure's terrible.", "* {0} is fizzing.", "Loosen", "Ease the\ncork",
				"* Psssst. {0} sighs for a full minute. He'd held that in for years.", "* You loosen the cork. {0} was flat. He takes it personally."),
			new("* {0} wants his label read out loud.", "* {0} shows his label.", "Read", "Read his\nlabel",
				"* You read it out. \"Good for you.\" {0} asks you to read that bit again.", "* You read the small print. \"May cause sickness.\" {0} is hurt."),
			new("* {0} asks if you're feeling all right.", "* {0} asks how you are.", "Ouch", "Say it\nhurts",
				"* You say your knee hurts. {0}'s eyes light up. Somebody NEEDS him.", "* You say ouch. {0} has heard that one from every hypochondriac."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new Splitter((p, v) => Shots.Item(ItemID.GreaterHealingPotion, p, v, 1f, 1f, new Vector2(14f), rotate: true), (p, v) => Shots.Ball(p, v, Red, 0.7f, 0.9f), Hard ? 40 : 52).Lasting(TurnTicks),
			() => new Lobs((p, v) => Shots.Item(ItemID.GreaterHealingPotion, p, v, 1f, 0.9f, new Vector2(12f)), Hard ? 24 : 34) { MakeSplash = (p, v) => Shots.Ball(p, v, Red, 0.6f, 0.8f), Splash = 2 }.Lasting(TurnTicks),
			// Corks, and what comes after them
			() => new Combo(TurnTicks,
				new Ricochet((p, v) => DarkShots.Pixel(p, v, new Color(200, 140, 90), 9f), Hard ? 44 : 58) { Speed = Hard ? 3f : 2.5f },
				new Battle.Rain((p, v) => Shots.Ball(p, v, Red, 0.6f, 0.8f), Hard ? 14 : 20) { FromBelow = true }));
	}

	/// <summary>A viking who froze mid-charge, holding his breath.</summary>
	public class HalfdanEnemy : DarkEnemy
	{
		protected override string Arrival => "* HALFDAN breathed in!";
		protected override string CheckText => "* Froze in the middle of a charge. Still cross about it.";
		protected override string[] Bubbles => new[] { "[tremble]Hhhhhhh...[/tremble]", "Is it now?", "Not yet!", "For... no. Wait.", "[shake]RAAA-[/shake] ahem." };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} is turning blue. Bluer.", "* {0} holds his breath.", "Breathe", "Breathe\ntogether",
				"* In. Out. {0} hadn't done the second bit since the ice age.", "* You breathe loudly. {0} loses count of his."),
			new("* {0} wonders if this is a worthy battle.", "* {0} doubts this battle.", "Boast", "Talk\nit up",
				"* You say they'll sing about this one. {0} asks what key.", "* You boast. {0} once knew a man who boasted. Mammoth."),
			new("* {0}'s beard is frozen to his shield.", "* {0}'s beard is stuck.", "Thaw", "Breathe\non it",
				"* You breathe on it till it comes loose. {0} pretends that was the plan.", "* You breathe on his axe. It's foggy now. {0} can't see his face."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new RubbleLine(Hard ? 62 : 78) { Warn = Hard ? 24 : 30 }.Lasting(TurnTicks),
			() => new Ricochet((p, v) => Shots.Item(ItemID.IronAxe, p, v, 0.9f, 1f, new Vector2(16f), rotate: true), Hard ? 30 : 40) { Speed = Hard ? 2.9f : 2.4f }.Lasting(TurnTicks),
			// The charge he never finished
			() => new Combo(TurnTicks,
				new LaneDash((p, v) => Shots.Npc(NPCID.UndeadViking, p, v, 0.8f, 1.1f, new Vector2(18f, 26f), rotate: false), Hard ? 60 : 76) { Speed = Hard ? 7f : 6f, LaneWidth = 34f },
				new Battle.Rain((p, v) => ColdShots.Snow(p, v, 5f), Hard ? 18 : 26)));
	}

	/// <summary>The boss: the ice machine that runs the place. She throws things she'd never throw away.</summary>
	public class KeepsakeEnemy : DarkEnemy
	{
		private static readonly int[] usual = { ItemID.GreaterHealingPotion, ItemID.SliceOfCake, ItemID.IceBlock, ItemID.Bomb, ItemID.FallenStar };

		/// <summary>The player's own things, off the shelf; what anyone would save if there's nothing in their chests.</summary>
		private static Bullet Kept(Vector2 p, Vector2 v)
		{
			var own = (DarkChapters.Recipe?.Loot ?? new List<string>()).Select(n => ItemID.Search.TryGetId(n, out int id) ? id : 0).Where(id => id > 0).Concat(usual).Take(5).ToList();
			int item = own[Main.rand.Next(own.Count)];
			Bullet b = Shots.Item(item, p, v, 1f, 1f, new Vector2(14f));
			// (A sword is a lot bigger than a coin)
			if (b.Source is Rectangle s)
				b.Scale = Math.Min(1f, 18f / Math.Max(1, Math.Max(s.Width, s.Height)));
			return b;
		}

		protected override string Arrival => "* MISS KEEPSAKE shut the lid!";
		protected override string CheckText => "* Nothing she's kept has ever gone bad. Or gone anywhere.";
		protected override string[] Bubbles => new[] { "Hold still, dear.", "Mind the draught.", "You'll [wave]keep.[/wave]", "[shake]NOT YET![/shake]", "Later, dear.", "Lid ON." };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} is thick with frost. She can hardly move.", "* {0} is frosted up.", "Defrost", "Chip the\nice off",
				"* You chip it off, gently. There are flowers painted under there. She'd forgotten.", "* You chip at her. There's no ice there. That was HER, dear."),
			new("* {0} is humming far too loud.", "* {0} hums too loud.", "Unplug", "Give her\na minute",
				"* You switch her off for a minute. Nothing melts. Nothing at all. She listens to it.", "* You reach for the plug. {0} slaps your hand."),
			new("* {0} asks what's left once it's all used up.", "* {0} is afraid.", "Remember", "Tell her\nof a cake",
				"* You tell her about a cake you had once. It's been gone for years. You can still taste it.", "* You start a story. {0} asks you to save it for later."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new ColdShelves(Kept, Hard ? 46 : 58) { Keep = Hard ? 58 : 70 }.Lasting(TurnTicks),
			() => new Blizzard { Make = (p, v) => ColdShots.Snow(p, v, 7f), Push = Hard ? 0.8f : 0.65f, SnowEvery = Hard ? 8 : 11 }.Lasting(TurnTicks),
			() => new IceFloor { MakeSide = Kept, IcicleEvery = Hard ? 18 : 24, SideEvery = Hard ? 54 : 68 }.Lasting(TurnTicks),
			// Hold still, dear
			() => new Combo(TurnTicks,
				new FrostStare(Hard ? 84 : 104),
				new AimedBursts((p, v) => ColdShots.Snow(p, v, 5f), Hard ? 40 : 52) { Count = 1, Speed = 2.6f }));
	}
}
