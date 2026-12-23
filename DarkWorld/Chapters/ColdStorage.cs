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
	public sealed partial class ColdStorage : DarkChapter
	{
		public override string Title => "Cold Storage";

		/// <summary>The one lamp there is a crate of.</summary>
		public override string[] Common => new[] { "Cold/Lamp" };

		public override float Score(DarkRecipe r)
		{
			// Snow is enough by itself. Anywhere else it takes a room full of frozen things
			float s = r.Biome == DarkBiome.Snow ? 16f : 0f;
			int frozen = r.Objects.Where(IsCold).Sum(o => o.Count);
			s += Math.Min(s > 0f ? 2f : 12f, frozen * 3f);
			return r.Objects.Any(o => o.Item == "IceMachine") ? s + 4f : s;
		}

		private static bool IsCold(RoomObject o) => new[] { "Ice", "Frozen", "Snow", "Frost", "Icicle" }.Any(w => o.Item.StartsWith(w, StringComparison.Ordinal) || o.Item.Contains("/" + w));

		public override string Arrival(DarkRecipe r) => PowerCut(r)
			? "* (You fell into a strange, dark place.)\n* (Something stopped humming.)"
			: "* (You fell into a strange, dark place.)\n" + (r.Map == "pond" ? "* (It's snowing. Upwards, a bit.)" : r.Map == "staff" ? "* (Something's breathing nearby.)" : "* (Somewhere, a fridge hums.)");

		/// <summary>The other kind of day down there: the lights are out and nothing hums. (The staff side has its heating for that.)</summary>
		private static bool PowerCut(DarkRecipe r) => r.Map != "staff" && r.Dice("cold/day").Chance(0.3f);

		// (Its rooms: ColdRooms.cs the warehouse, ColdPond.cs the pond, ColdStaff.cs the staff side)

		// ---------------------------------------------------------------- who works there

		private const string Art = "MercyMode/DarkWorld/Foes/Cold/";
		public static readonly FoeKind Tagsby = new() { Key = "Tagsby", Name = "TAGSBY", Tough = 1.2f, Sprite = Art + "Tagsby", Fight = () => new TagsbyEnemy() };
		public static readonly FoeKind Flinka = new() { Key = "Flinka", Name = "FLINKA", Tough = 1.4f, Gait = Gait.Hop, Sprite = Art + "Flinka", Fight = () => new FlinkaEnemy() };
		public static readonly FoeKind Drifton = new() { Key = "Drifton", Name = "DRIFTON", Tough = 1.5f, Sprite = Art + "Drifton", Fight = () => new DriftonEnemy() };
		// (He's only there to be talked to)
		public static readonly FoeKind Lumpkin = new() { Key = "Lumpkin", Name = "LUMPKIN", Sprite = Art + "Lumpkin", Fight = () => new DriftonEnemy() };
		public static readonly FoeKind Halfdan = new() { Key = "Halfdan", Name = "HALFDAN", Tough = 1.9f, Strong = 1.1f, Sprite = Art + "Halfdan", Fight = () => new HalfdanEnemy() };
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
