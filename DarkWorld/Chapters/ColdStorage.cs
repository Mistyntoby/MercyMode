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
			? "* (You fell into a strange, dark place.)\n" + (r.Map == "pond" ? "* (Something stopped humming.)" : "* (A bicycle squeaks, far off.)")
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
		public static readonly FoeKind Lumpkin = new() { Key = "Lumpkin", Name = "LUMPKIN", Sprite = Art + "Lumpkin", Fight = () => new LumpkinEnemy() };
		public static readonly FoeKind Halfdan = new() { Key = "Halfdan", Name = "HALFDAN", Tough = 1.9f, Strong = 1.1f, Sprite = Art + "Halfdan", Fight = () => new HalfdanEnemy() };
		public static readonly FoeKind Keepsake = new() { Key = "Keepsake", Name = "MISS KEEPSAKE", Tough = 4f, Strong = 1.2f, Boss = true, Sprite = Art + "Keepsake", Fight = () => new KeepsakeEnemy() };
		// (The same lady, about something else)
		public static readonly FoeKind KeepsakePond = new() { Key = "KeepsakePond", Name = "MISS KEEPSAKE", Tough = 4f, Strong = 1.2f, Boss = true, Sprite = Art + "Keepsake", Fight = () => new KeepsakeEnemy { What = KeepsakeEnemy.Over.Lumpkin } };
		public static readonly FoeKind KeepsakeStaff = new() { Key = "KeepsakeStaff", Name = "MISS KEEPSAKE", Tough = 4f, Strong = 1.2f, Boss = true, Sprite = Art + "Keepsake", Fight = () => new KeepsakeEnemy { What = KeepsakeEnemy.Over.Dial } };
	}

	/// <summary>The penguin on the door: everyone who comes in gets measured, and a tag.</summary>
	public class TagsbyEnemy : DarkEnemy
	{
		protected override string Arrival => "* TAGSBY says halt!";
		protected override string CheckText => "* Takes temperatures. His own is a secret.";
		protected override string[] Bubbles => new[] { "Say AAAH!", "Three feet!", "[shake]TOO WARM![/shake]", "No leaning!", "Mittens OFF!" };
		protected override SpareRule MakeRule() => new TagRule();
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
		protected override SpareRule MakeRule() => new HugRule();
		public override EnemyAttack NextAttack(BattleSystem battle) => Rule is HugRule { Close: true } hug
			// In her arms: closer every second
			? new ClosingRing(Fluff, (Hard ? 66 : 82) - hug.Seconds * 7) { Count = 14, GapSize = 4, Radius = 110f }.Lasting(TurnTicks)
			: Cycle(
			() => new Bouncers((p, v) => Shots.Npc(NPCID.SnowFlinx, p, v, 0.7f, 0.9f, new Vector2(16f), rotate: false), Hard ? 26 : 36).Lasting(TurnTicks),
			// They only want to be close
			() => new Homing(Fluff, Hard ? 24 : 34) { Speed = Hard ? 1.9f : 1.6f, Turn = 0.03f, SteerTicks = 80 }.Lasting(TurnTicks),
			// Group hug
			() => new ClosingRing(Fluff, Hard ? 60 : 78) { Count = 14, GapSize = 4 }.Lasting(TurnTicks));
	}

	/// <summary>A snowman of the Frost Legion, retired. He carries an umbrella indoors.</summary>
	public class DriftonEnemy : DarkEnemy
	{
		protected override string Arrival => "* DRIFTON takes cover!";
		protected override string CheckText => "* Three snowballs, and a lot of nerves.";
		protected override string[] Bubbles => new[] { "Is it HOT in here?", "Stay in the shade!", "[tremble]Drip.[/tremble]", "That was my GOOD arm!", "No sudden suns!" };
		protected override SpareRule MakeRule() => new ListenRule();
		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new Lobs((p, v) => ColdShots.Snow(p, v, 8f), Hard ? 24 : 34) { MakeSplash = (p, v) => ColdShots.Snow(p, v, 4f), Splash = 2 }.Lasting(TurnTicks),
			// His fort, one wall at a time
			() => new Walls((p, v) => Shots.Item(ItemID.SnowBlock, p, v, 1f, 1f, new Vector2(13f)), Hard ? 56 : 74) { Spacing = 17f, GapSize = 48f, FirstGapAway = true, Side = 0, Speed = Hard ? 2f : 1.6f }.Lasting(TurnTicks),
			() => new Splitter((p, v) => ColdShots.Snow(p, v, 11f), (p, v) => ColdShots.Snow(p, v, 4f), Hard ? 40 : 52) { Ring = true, Count = Hard ? 8 : 6, ShardSpeed = 1.9f }.Lasting(TurnTicks));
	}

	/// <summary>Lumpkin never fights in the story. If a battle's asked for by name, he'd like a go too.</summary>
	public class LumpkinEnemy : DriftonEnemy
	{
		protected override string Arrival => "* LUMPKIN wants a go!";
		protected override string CheckText => "* Three feet tall. Melted once. It's fine.";
	}

	/// <summary>A viking who froze in the middle of a charge, and of the word.</summary>
	public class HalfdanEnemy : DarkEnemy
	{
		protected override string Arrival => "* HALFDAN started to thaw!";
		protected override string CheckText => "* Froze in the middle of a charge. Still cross about it.";
		protected override string[] Bubbles => new[] { "[shake]-AAAAA-[/shake]", "My knee! It bends!", "[tremble]Brrrrr.[/tremble]", "Mind the axe!", "What year is it?" };
		protected override SpareRule MakeRule() => new RunUpRule();
		public override EnemyAttack NextAttack(BattleSystem battle) => Rule is RunUpRule { Steps: > 0 } run
			// With a run-up, and faster for every step of it
			? new Combo(TurnTicks,
				new LaneDash((p, v) => Shots.Npc(NPCID.UndeadViking, p, v, 0.8f, 1.1f, new Vector2(18f, 26f), rotate: false), (Hard ? 62 : 74) - run.Steps * 8) { Speed = 5.4f + run.Steps * 1.1f, LaneWidth = 34f },
				new Battle.Rain((p, v) => ColdShots.Snow(p, v, 5f), 32 - run.Steps * 5))
			: Cycle(
			() => new RubbleLine(Hard ? 62 : 78) { Warn = Hard ? 24 : 30 }.Lasting(TurnTicks),
			() => new Ricochet((p, v) => Shots.Item(ItemID.IronAxe, p, v, 0.9f, 1f, new Vector2(16f), rotate: true), Hard ? 30 : 40) { Speed = Hard ? 2.9f : 2.4f }.Lasting(TurnTicks),
			// The charge he never finished
			() => new Combo(TurnTicks,
				new LaneDash((p, v) => Shots.Npc(NPCID.UndeadViking, p, v, 0.8f, 1.1f, new Vector2(18f, 26f), rotate: false), Hard ? 60 : 76) { Speed = Hard ? 7f : 6f, LaneWidth = 34f },
				new Battle.Rain((p, v) => ColdShots.Snow(p, v, 5f), Hard ? 18 : 26)));
	}

	/// <summary>
	/// The boss: the ice machine that runs the place. In the warehouse she throws everything she's tried to make him out of; on the
	/// pond he's there himself; on the staff side it's about who has the dial.
	/// </summary>
	public class KeepsakeEnemy : DarkEnemy
	{
		public enum Over { Touches, Lumpkin, Dial }
		public Over What;

		/// <summary>What she's made of him so far, and what she's got to make more of him.</summary>
		private static Bullet Kept(Vector2 p, Vector2 v) =>
			Shots.Item(Main.rand.Next(new int[] { ItemID.IceBlock, ItemID.IceBlock, ItemID.SnowBlock, ItemID.Coal, ItemID.Carrot }), p, v, 1f, 1f, new Vector2(14f));

		protected override string Arrival => What switch { Over.Lumpkin => "* MISS KEEPSAKE: No!", Over.Dial => "* MISS KEEPSAKE drips!", _ => "* MISS KEEPSAKE hums!" };
		protected override string CheckText => What switch
		{
			Over.Lumpkin => "* Ice machine. Used to let him win. Not by much.",
			Over.Dial => "* Ice machine. There's a bit less of her today.",
			_ => "* Ice machine. Hasn't touched anyone since the bucket.",
		};
		protected override string[] Bubbles => What switch
		{
			Over.Lumpkin => new[] { "Careful, dear!", "Not so fast!", "Mind his arm!", "Is that YOU, dear?", "Don't drip on him.", "Slow down!" },
			Over.Dial => new[] { "Cool down, dear.", "Hands off it.", "[tremble]Drip.[/tremble]", "It's not a toy.", "There's a draught.", "Leave it be." },
			_ => new[] { "Hold still, dear.", "Three feet!", "Not near the bucket!", "[shake]Clunk.[/shake]", "Cool down.", "Hands to yourself!" },
		};
		protected override SpareRule MakeRule() => What switch { Over.Lumpkin => new RaceRule(), Over.Dial => new DialRule(), _ => new CountRule() };

		private EnemyAttack Shelves() => new ColdShelves(Kept, Hard ? 46 : 58) { Keep = Hard ? 58 : 70 }.Lasting(TurnTicks);

		public override EnemyAttack NextAttack(BattleSystem battle) => What switch
		{
			// She'd never aim at him: it comes from everywhere, for whoever isn't next to him
			Over.Lumpkin => Cycle(
				() => new Combo(TurnTicks, new Battle.Rain((p, v) => ColdShots.Snow(p, v, 5f), Hard ? 7 : 9), new AimedBursts((p, v) => ColdShots.Snow(p, v, 5f), Hard ? 40 : 52) { Count = 1, Speed = 2.4f }),
				() => new ClosingRing(Kept, Hard ? 52 : 66) { Count = 14, GapSize = 2 }.Lasting(TurnTicks),
				Shelves,
				() => new Combo(TurnTicks, new Homing((p, v) => ColdShots.Snow(p, v, 6f), Hard ? 20 : 28) { Speed = 1.7f, Turn = 0.03f, SteerTicks = 90 }, new Battle.Rain((p, v) => ColdShots.Snow(p, v, 4f), Hard ? 14 : 18))),
			Over.Dial => Cycle(
				() => new Battle.Rain(Kept, Hard ? 7 : 9).Lasting(TurnTicks),
				() => new AimedBursts((p, v) => ColdShots.Snow(p, v, 6f), Hard ? 24 : 32) { Count = 3, Speed = 2.3f }.Lasting(TurnTicks),
				() => new Lobs(Kept, Hard ? 16 : 22) { MakeSplash = (p, v) => ColdShots.Snow(p, v, 4f), Splash = 2 }.Lasting(TurnTicks),
				() => new Homing((p, v) => ColdShots.Snow(p, v, 6f), Hard ? 14 : 19) { Speed = 1.6f, Turn = 0.025f, SteerTicks = 70 }.Lasting(TurnTicks)),
			_ => Cycle(
				Shelves,
				() => new Blizzard { Make = (p, v) => ColdShots.Snow(p, v, 7f), Push = Hard ? 0.8f : 0.65f, SnowEvery = Hard ? 8 : 11 }.Lasting(TurnTicks),
				() => new IceFloor { MakeSide = Kept, IcicleEvery = Hard ? 18 : 24, SideEvery = Hard ? 54 : 68 }.Lasting(TurnTicks),
				// Hold still, dear
				() => new Combo(TurnTicks,
					new FrostStare(Hard ? 84 : 104),
					new AimedBursts((p, v) => ColdShots.Snow(p, v, 5f), Hard ? 40 : 52) { Count = 1, Speed = 2.6f })),
		};
	}
}
