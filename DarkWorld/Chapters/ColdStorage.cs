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
	/// Cold Storage: any room in the snow. Everybody in it is made of snow or stuck in ice, and nobody's allowed to touch anybody:
	/// somebody once hugged a snowman, and he's been in a bucket ever since. Miss Keepsake, the ice machine, keeps the bucket and
	/// the rule. Then someone at 98.6 degrees walks in. (A melted snowman is all still there. You only have to pack him again.)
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
			rooms.Add(Yard(r, aisles));
			rooms.Add(Engine(r));
			rooms.Add(Fountain(r));
			return new DarkPlace("dock", rooms);
		}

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
			m.Way('1', "aisle1").Gate("tagged|beat:Tagsby|spared:Tagsby", "* (Shut. A sign says: HAVE YOU BEEN\nMEASURED?)");
			m.Say('i', "* (COLD STORAGE. No running.)\n* (No fires. NO HUGGING.)", "* (Somebody has underlined HUGGING.)");
			m.Say('B', "* (A crate of mittens. For handling, not for wearing.)", "* (They're all left ones.)");
			m.Say('b', "* (Blocks of ice. They've been stacked three feet from each other. Nearly.)");
			m.Say('p', "* (A fish, frozen solid.)\n* (It's winking at you.)", "* (Or it was blinking at the time.)");
			m.Put('Z', r.Objects.FirstOrDefault(o => o.Family is not (ObjectFamily.Door or ObjectFamily.Trap) && o.Id > 0),
				new DarkScene("* (It's yours, all right. It's frozen to the floor.)", "* (There's a tag on it: 31 DEGREES.\nGOOD.)"));
			m.Put('A', new DarkCast
			{
				Key = "Tagsby", Kind = Tagsby, When = "!beat:Tagsby",
				Scenes = new[]
				{
					new DarkScene("* TAGSBY: Did you know penguins huddle? Thousands of us. All touching.", "* TAGSBY: I'd forgotten. I'd forgotten my own FEET were cold.") { When = "spared:Tagsby" },
					new DarkScene("* TAGSBY: Three feet from everybody, please. My feet, not yours.") { When = "tagged" },
					new DarkScene("* TAGSBY: Halt! Thermometer! Under the tongue!", "* TAGSBY: Ninety-eight point SIX? You're not a visitor, you're a STOVE!")
					{
						Sets = "tagged",
						Ask = "* TAGSBY: Will you be touching\nanyone today?", Yes = "Maybe", No = "No",
						IfYes = new DarkScene("* TAGSBY: MAYBE? Nobody's EVER said maybe!", "* TAGSBY: Hold still. You're getting a tag.") { Fights = true },
						IfNo = new DarkScene("* TAGSBY: Good. In you go. Don't lean on anything. Or anyone."),
					},
				},
			});
			return m;
		}

		private static ChapterMap Aisle(DarkRecipe r, int i, int of)
		{
			// Dug into the ice when the room was down there itself
			bool grown = r.Depth > 0.35f && i > 0, last = i == of - 1;
			string name = $"aisle{i + 1}", back = i == 0 ? "dock" : $"aisle{i}", next = last ? "yard" : $"aisle{i + 2}";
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
			m.Say('B', dice.Pick(new[] { "* (Carrots. Sorted by whose nose they are.)", "* (Coal. EYES, says the lid. Under that: BUTTONS.)", "* (Scarves, in a locked box. The label says: DANGEROUSLY COSY.)", "* (Top hats. They all have a name in them.)" }),
				dice.Pick(new[] { "* (The lid's frozen on again.)", "* (You breathed on it. Now it's wet. You tiptoe away.)" }));
			m.Say('b', "* (Blocks of ice. Your hand sticks to one for a moment. It seems to like it.)");
			m.Say('p', "* (A fish in a block of ice. It looks surprised.)");
			m.Say('S', "* (You're leaving wet footprints.)\n* (You feel very warm in here.)");
			var things = r.Objects.Where(o => o.Id > 0).ToList();
			if (things.Count > 0)
			{
				RoomObject o = dice.Pick(things);
				m.Put('Z', o, new DarkScene(o.Count > 1 ? $"* (There were {o.Count} of these upstairs. Down here they stand well apart.)" : "* (You've got one just like it. Yours isn't shivering.)", "* (You keep your hands in your pockets.)"));
			}
			if (i == 0)
				m.Put('A', Flinx());
			if (last)
			{
				m.Chests("cold");
				m.Put('E', Umbrella());
			}
			m.Foes.AddRange(RoomFoes.Pick(r, "cold/" + name, 2 + (r.Size > 300 ? 1 : 0), ObjectFamily.Door));
			return m;
		}

		private static DarkCast Flinx() => new()
		{
			Key = "Flinka", Kind = Flinka, When = "!beat:Flinka",
			Scenes = new[]
			{
				new DarkScene("* FLINKA: You're still SOLID. You're still ALL THERE.", "* FLINKA: I checked twice.") { When = "spared:Flinka" },
				new DarkScene("* FLINKA: Stay back! I'm WARM!", "* FLINKA: I hugged somebody once. He went everywhere.", "* FLINKA: So I live out here now. I hug the wall. The wall's fine about it.")
				{
					Ask = "* (She's extremely fluffy.)", Yes = "Hug her", No = "Wave",
					IfYes = new DarkScene("* FLINKA: No no no, not again! ...You're warm too? Oh no. Oh, YES.") { Fights = true },
					IfNo = new DarkScene("* FLINKA: A wave! From there! That's very safe of you."),
				},
			},
		};

		private static DarkCast Umbrella() => new()
		{
			Key = "Drifton", Kind = Drifton, When = "!beat:Drifton",
			Scenes = new[]
			{
				new DarkScene("* DRIFTON: I stood next to you and I only lost an eyebrow.", "* DRIFTON: Worth it. I never liked that eyebrow.") { When = "spared:Drifton" },
				new DarkScene("* DRIFTON: Is it sunny? Is it getting sunny? Is that YOU?", "* DRIFTON: My little brother went out without an umbrella.", "* DRIFTON: Well. It wasn't the sun that got him. But you can't fight a hug.")
				{
					Ask = "* (He's made of snow. He's\nsweating.)", Yes = "Step closer", No = "Step back",
					IfYes = new DarkScene("* DRIFTON: That's FAR ENOUGH! I've got snowballs! I'm MADE of them!") { Fights = true },
					IfNo = new DarkScene("* DRIFTON: Thank you. Bit more. Bit more. Lovely."),
				},
			},
		};

		private static ChapterMap Yard(DarkRecipe r, int aisles)
		{
			char from = (char)('1' + aisles);
			var m = new ChapterMap("yard", skin, new[]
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
			m.Say('b', "* (Snow, neatly bagged. Somebody has written ARMS on one.)").Say('S', "* (Someone swept here today.)\n* (You feel careful.)");
			RoomObject lamp = r.First(ObjectFamily.Light);
			static RoomObject Thing(int id) => new(ItemID.Search.GetName(id), ObjectFamily.Other, 1);
			void Set(char mark, RoomObject what, DarkScene says)
			{
				if (what != null && what.Id > 0)
					m.Put(mark, what, says);
				else
					m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(m.Mark(mark).X - 8f, m.Mark(mark).Y - 14f, 16f, 14f)) { Scenes = new[] { says } });
			}
			Set('Y', Thing(ItemID.WaterBucket), new DarkScene("* (A bucket of water. There's a carrot floating in it.)", "* (LUMPKIN, it says. DO NOT SPILL. DO NOT DRINK. DO NOT STIR.)"));
			Set('T', Thing(ItemID.TopHat), new DarkScene("* (A hat on a stand. It's been brushed today.)", "* (There's a bit of snow in it. Nobody's thrown that out.)"));
			Set('L', lamp, new DarkScene(lamp != null ? "* (Yours, from upstairs. They've put it out, and hung up a sign: SORRY.)" : "* (A cold ring on the floor. Something used to burn here.)"));
			m.Put('H', new DarkCast
			{
				Key = "Halfdan", Kind = Halfdan, When = "!beat:Halfdan",
				Scenes = new[]
				{
					new DarkScene("* HALFDAN: I can feel my toes! All six!", "* HALFDAN: Go on up. She talks to the bucket at night, you know. She's not all ice.") { When = "spared:Halfdan" },
					new DarkScene("* HALFDAN: CHAAAAA-", "* HALFDAN: ...sorry. Froze in the middle of a word. It's been nine hundred years.", "* HALFDAN: A bit of warmth would shake the rest out. But nobody will stand near me.")
					{
						Ask = "* (There's an icicle on his nose.)", Yes = "Stand close", No = "Keep away",
						IfYes = new DarkScene("* HALFDAN: Oh, that's nice. Oh! It's coming loose! Get DOWN!") { Fights = true },
						IfNo = new DarkScene("* HALFDAN: No, no. Rules are rules. -AAAAAAA..."),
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
			m.Way('8', "yard").Way('9', "fountain");
			m.Gate("beat:Keepsake|spared:Keepsake", "* (Frozen shut. The hum gets louder when you touch it.)");
			m.Say('b', "* (Fresh ice. One block a minute.\nClunk.)").Say('B', "* (Square snowmen. Dozens. She's tried freezing the bucket. They all came out square.)");
			m.Put('A', new DarkCast
			{
				Key = "Keepsake", Kind = Keepsake, When = "!beat:Keepsake&!spared:Keepsake",
				Scenes = new[]
				{
					new DarkScene("* MISS KEEPSAKE: You came back. That's still close enough, dear.")
					{
						When = "met:Keepsake",
						Then = new DarkScene { Ask = "* (Get past her?)", Yes = "Fight on", No = "Not yet", IfYes = new DarkScene { Fights = true } },
					},
					new DarkScene("* MISS KEEPSAKE: That's close enough, dear.",
						"* MISS KEEPSAKE: I made a snowman once. Lumpkin. I gave him my best hat.",
						"* MISS KEEPSAKE: Somebody hugged him. It took four seconds. He's in the bucket.",
						"* MISS KEEPSAKE: So now nobody touches anybody. And everybody's STILL HERE.",
						r.Has(ObjectFamily.Light) ? "* MISS KEEPSAKE: And you walk in at ninety-eight degrees. You keep FIRE in your HOUSE." : "* MISS KEEPSAKE: And you walk in at ninety-eight degrees. BREATHING on people.",
						"* MISS KEEPSAKE: Hold still. I'll bring you down to something sensible.")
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
				"######..L.........######",
				"##########...###########",
				"##########...###########",
				"##########999###########");
			m.Way('9', "engine");
			m.Put('A', new DarkCast
			{
				Key = "KeepsakeAfter", Kind = Keepsake, When = "spared:Keepsake", Facing = 1,
				Scenes = new[]
				{
					new DarkScene("* MISS KEEPSAKE: I poured him out on the snow, and we packed him up again. All of us.",
						"* MISS KEEPSAKE: It was him the whole time. He was only ever water, dear.",
						"* MISS KEEPSAKE: Mind the step. And... come here a moment. Quickly. There."),
				},
			});
			m.Put('L', new DarkCast
			{
				Key = "LumpkinAfter", Kind = Lumpkin, When = "spared:Keepsake", Facing = 1,
				Scenes = new[]
				{
					new DarkScene("* LUMPKIN: Hi! I was a BUCKET!", "* LUMPKIN: I'm shorter. Someone stirred me. Who wants a hug?") { When = "spared:Flinka" },
					new DarkScene("* LUMPKIN: Hi! I was a BUCKET!", "* LUMPKIN: Is the fluffy one here? I never got to hug her back."),
				},
			});
			m.Put('E', new DarkCast
			{
				Key = "FlinkaAfter", Kind = Flinka, When = "spared:Flinka", Facing = 1,
				Scenes = new[]
				{
					new DarkScene("* FLINKA: He says it was the best four seconds of his life.", "* FLINKA: And HER back is warm! Ice machines are always warm at the back! She never said!") { When = "spared:Keepsake" },
					new DarkScene("* FLINKA: The humming stopped. Everything's dripping.", "* FLINKA: ...Somebody hold the bucket. Please. I can't. I'm warm."),
				},
			});
			m.Put('H', new DarkCast
			{
				Key = "HalfdanAfter", Kind = Halfdan, When = "spared:Halfdan",
				Scenes = new[]
				{
					new DarkScene("* HALFDAN: -AAARGE!", "* HALFDAN: Oh. Everyone's having a sit-down. Is there room for one more?") { When = "spared:Keepsake" },
					new DarkScene("* HALFDAN: -AAARGE!", "* HALFDAN: ...Oh. I'm late."),
				},
			});
			m.Put('Y', new DarkCast
			{
				Key = "DriftonAfter", Kind = Drifton, When = "spared:Drifton",
				Scenes = new[]
				{
					new DarkScene("* DRIFTON: That's my brother! He used to be the TALL one!", "* DRIFTON: I've given him my umbrella. I'm not crying, I'm thawing.") { When = "spared:Keepsake" },
					new DarkScene("* DRIFTON: I've got the bucket. I've got him.", "* DRIFTON: Does anyone know how much of him was snow?"),
				},
			});
			return m;
		}

		// ---------------------------------------------------------------- who works there

		// (Not everyone's drawn yet: the rest wear the Terraria sprite they come from)
		private const string Art = "MercyMode/DarkWorld/Foes/Cold/";
		public static readonly FoeKind Tagsby = new() { Key = "Tagsby", Name = "TAGSBY", Tough = 1.2f, Costume = Costume.OfNpc(NPCID.Penguin, headOnly: false), Fight = () => new TagsbyEnemy() };
		public static readonly FoeKind Flinka = new() { Key = "Flinka", Name = "FLINKA", Tough = 1.4f, Gait = Gait.Hop, Costume = Costume.OfNpc(NPCID.SnowFlinx, headOnly: false), Fight = () => new FlinkaEnemy() };
		public static readonly FoeKind Drifton = new() { Key = "Drifton", Name = "DRIFTON", Tough = 1.5f, Sprite = Art + "Drifton", Fight = () => new DriftonEnemy() };
		// (He's only there to be talked to)
		public static readonly FoeKind Lumpkin = new() { Key = "Lumpkin", Name = "LUMPKIN", Costume = Costume.OfNpc(NPCID.MisterStabby), Fight = () => new DriftonEnemy() };
		public static readonly FoeKind Halfdan = new() { Key = "Halfdan", Name = "HALFDAN", Tough = 1.9f, Strong = 1.1f, Costume = Costume.OfNpc(NPCID.UndeadViking), Fight = () => new HalfdanEnemy() };
		public static readonly FoeKind Keepsake = new() { Key = "Keepsake", Name = "MISS KEEPSAKE", Tough = 4f, Strong = 1.2f, Boss = true, Sprite = Art + "Keepsake", Fight = () => new KeepsakeEnemy() };
	}

	/// <summary>The penguin on the door: everyone who comes in gets measured, and a tag.</summary>
	public class TagsbyEnemy : DarkEnemy
	{
		protected override string Arrival => "* TAGSBY took your temperature!";
		protected override string CheckText => "* Takes temperatures. His own is a secret.";
		protected override string[] Bubbles => new[] { "Say AAAH!", "Three feet!", "[shake]TOO WARM![/shake]", "No leaning!", "Mittens OFF!" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} says you're running a fever.", "* {0} sees a fever.", "Cool off", "Eat some\nsnow",
				"* You eat a handful of snow. {0} writes down 98.5. He's so proud of you.", "* You eat snow. You were fine. Now you've got the hiccups."),
			new("* {0} is cold, and won't say so.", "* {0} is shivering.", "Huddle", "Stand\nnext to him",
				"* You stand side by side, facing the wind. {0} doesn't write this down.", "* You sidle up. {0} blows his whistle. He has a whistle."),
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
		protected override string CheckText => "* The warmest thing in here. Was. Then you came in.";
		protected override string[] Bubbles => new[] { "[wave]HUG![/wave]", "Sorry! Sorry!", "Am I too warm?", "Incoming!", "[tremble]Don't melt![/tremble]" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} is afraid she'll melt you.", "* {0} fears melting you.", "Reassure", "Show you're\nsolid",
				"* You knock on your own head. Solid. {0} comes a step closer.", "* You say you won't melt. {0} hadn't thought of that. Now she has."),
			new("* {0}'s fur is full of ice.", "* {0}'s fur is icy.", "Brush", "Comb out\nthe ice",
				"* You comb it out, bit by bit. {0} is twice the size and very pleased.", "* You brush her the wrong way. {0} is a perfect sphere."),
			new("* {0} is holding out both arms.", "* {0} wants a hug.", "Hug", "Just\ndo it",
				"* You hug her. It's like a loaf of bread. {0} hums.", "* You go in too fast. {0} sees a snowman, and panics."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new Bouncers((p, v) => Shots.Npc(NPCID.SnowFlinx, p, v, 0.7f, 0.9f, new Vector2(16f), rotate: false), Hard ? 26 : 36).Lasting(TurnTicks),
			// They only want to be close
			() => new Homing(Fluff, Hard ? 24 : 34) { Speed = Hard ? 1.9f : 1.6f, Turn = 0.03f, SteerTicks = 80 }.Lasting(TurnTicks),
			// Group hug
			() => new ClosingRing(Fluff, Hard ? 60 : 78) { Count = 14, GapSize = 4 }.Lasting(TurnTicks));
	}

	/// <summary>A snowman of the Frost Legion, retired. He carries an umbrella indoors.</summary>
	public class DriftonEnemy : DarkEnemy
	{
		protected override string Arrival => "* DRIFTON opened his umbrella!";
		protected override string CheckText => "* Three snowballs, and a lot of nerves.";
		protected override string[] Bubbles => new[] { "Is it HOT in here?", "Stay in the shade!", "[tremble]Drip.[/tremble]", "That was my GOOD arm!", "No sudden suns!" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0}'s nose is slipping.", "* {0}'s nose slips.", "Nose", "Push it\nback in",
				"* You push the carrot back in, quick as you can. {0} can smell again!", "* You push his nose in. It was in. Now it's out the back."),
			new("* A drip runs down {0}'s forehead.", "* {0} is dripping.", "Fan", "Fan him\ndown",
				"* You flap your cloak till the drip freezes. {0} calls it an earring.", "* You flap. {0}'s umbrella turns inside out."),
			new("* {0} has lost some weight round the middle.", "* {0} is getting thin.", "Pack", "Pack more\nsnow on",
				"* You pat fresh snow on him. It sticks. It's him now. {0} thinks about that.", "* You pack more on. {0} can't see his buttons any more."),
		};
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new Lobs((p, v) => ColdShots.Snow(p, v, 8f), Hard ? 24 : 34) { MakeSplash = (p, v) => ColdShots.Snow(p, v, 4f), Splash = 2 }.Lasting(TurnTicks),
			// His fort, one wall at a time
			() => new Walls((p, v) => Shots.Item(ItemID.SnowBlock, p, v, 1f, 1f, new Vector2(13f)), Hard ? 56 : 74) { Spacing = 17f, GapSize = 48f, FirstGapAway = true, Side = 0, Speed = Hard ? 2f : 1.6f }.Lasting(TurnTicks),
			() => new Splitter((p, v) => ColdShots.Snow(p, v, 11f), (p, v) => ColdShots.Snow(p, v, 4f), Hard ? 40 : 52) { Ring = true, Count = Hard ? 8 : 6, ShardSpeed = 1.9f }.Lasting(TurnTicks));
	}

	/// <summary>A viking who froze in the middle of a charge, and of the word.</summary>
	public class HalfdanEnemy : DarkEnemy
	{
		protected override string Arrival => "* HALFDAN started to thaw!";
		protected override string CheckText => "* Froze in the middle of a charge. Still cross about it.";
		protected override string[] Bubbles => new[] { "[shake]-AAAAA-[/shake]", "My knee! It bends!", "[tremble]Brrrrr.[/tremble]", "Mind the axe!", "What year is it?" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} is stuck on the same letter.", "* {0} is stuck: AAAA.", "Finish it", "Say the\nrest",
				"* \"-AARGE,\" you say. {0} points at you. YES. THAT. THANK you.", "* You guess the rest. \"-AIR?\" {0} is not charging a chair."),
			new("* {0} can't feel his hands.", "* {0} has numb hands.", "Rub", "Warm his\nhands",
				"* You rub his hands between yours. Bone, mostly. {0} wiggles a finger.", "* You grab his hand. It comes off. He asks for it back."),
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

	/// <summary>The boss: the ice machine that runs the place. She throws everything she's tried to make him out of.</summary>
	public class KeepsakeEnemy : DarkEnemy
	{
		/// <summary>What she's made of him so far, and what she's got to make more of him.</summary>
		private static Bullet Kept(Vector2 p, Vector2 v) =>
			Shots.Item(Main.rand.Next(new int[] { ItemID.IceBlock, ItemID.IceBlock, ItemID.SnowBlock, ItemID.Coal, ItemID.Carrot }), p, v, 1f, 1f, new Vector2(14f));

		protected override string Arrival => "* MISS KEEPSAKE shut the lid!";
		protected override string CheckText => "* Ice machine. Hasn't touched anyone since the bucket.";
		protected override string[] Bubbles => new[] { "Hold still, dear.", "Three FEET!", "Not near the bucket!", "[shake]Clunk.[/shake]", "Cool. DOWN.", "Hands to yourself!" };
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} is thick with frost. She can hardly move.", "* {0} is frosted up.", "Defrost", "Chip the\nice off",
				"* You chip it off, gently. There's a small mitten print under it. She looks away.", "* You chip at her. There's no ice there. That was HER, dear."),
			new("* {0} is humming far too loud.", "* {0} hums too loud.", "Unplug", "Give her\na minute",
				"* You switch her off for a minute. Nobody melts. It's so quiet. She lets you do it.", "* You reach for the plug. {0} slaps your hand."),
			new("* {0} looks back at the bucket.", "* {0} eyes the bucket.", "Remember", "Ask about\nLumpkin",
				"* You ask what he was like. Loud, she says. Always running. {0} nearly laughs.", "* You mention the bucket. {0} moves it further from you."),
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
