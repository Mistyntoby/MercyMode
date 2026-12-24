using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// The Dark World's enemies as Terraria knows them. They walk about as <see cref="DarkFoe"/>s; one of these only exists
	/// while it's being fought, so the battle has HP, loot and a sprite to work with. All of them are this mod's own.
	/// </summary>
	public abstract class DarkFoeNpc : ModNPC
	{
		/// <summary>HP and damage compared to the others.</summary>
		protected abstract float Tough { get; }
		protected abstract float Strong { get; }

		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 4;
			// Never met in the world, so there'd be no way to fill in its page
			NPCID.Sets.NPCBestiaryDrawModifiers hide = new() { Hide = true };
			NPCID.Sets.NPCBestiaryDrawOffset[Type] = hide;
		}

		public override void SetDefaults()
		{
			NPC.width = 40;
			NPC.height = 44;
			NPC.aiStyle = -1;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.knockBackResist = 0f;
			NPC.lifeMax = 100;
			NPC.damage = 18;
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
		}

		/// <summary>How far into the game the world is: HP, damage, defense and coins of an ordinary enemy there.</summary>
		private static (int life, int damage, int defense, int silver) Stage() =>
			NPC.downedMoonlord ? (5200, 105, 40, 60)
			: NPC.downedPlantBoss ? (2200, 82, 30, 35)
			: Main.hardMode ? (900, 58, 20, 18)
			: NPC.downedBoss3 ? (320, 34, 12, 7)
			: NPC.downedBoss1 || NPC.downedBoss2 ? (190, 25, 8, 4)
			: (110, 17, 4, 2);

		/// <summary>Sizes it for the world it's fought in. (Set directly: Terraria's own scaling is for its own numbers.)</summary>
		public void Fit()
		{
			var (life, damage, defense, silver) = Stage();
			float mode = Main.masterMode ? 1.6f : Main.expertMode ? 1.3f : 1f;
			NPC.lifeMax = NPC.life = (int)(life * Tough * mode);
			NPC.damage = NPC.defDamage = (int)(damage * Strong * mode);
			NPC.defense = NPC.defDefense = defense;
			NPC.value = Item.buyPrice(silver: silver);
		}

		public override void FindFrame(int frameHeight)
		{
			NPC.frameCounter++;
			NPC.frame.Y = (int)(NPC.frameCounter / 14) % 2 * frameHeight;
		}

		/// <summary>Left in the world by accident (the battle was cut off): it doesn't stay.</summary>
		public override void AI()
		{
			NPC.velocity = Vector2.Zero;
			NPC.active = false;
		}
	}

	/// <summary>Any <see cref="FoeKind"/> that has no NPC of its own: it's told which one it is as the battle starts.</summary>
	public class Darkner : DarkFoeNpc
	{
		public FoeKind Kind { get; private set; }
		protected override float Tough => Kind?.Tough ?? 1f;
		protected override float Strong => Kind?.Strong ?? 1f;
		// (Terraria wants one for the type; each kind is drawn from its own)
		public override string Texture => "MercyMode/DarkWorld/Foes/Chair";

		public void Become(FoeKind kind)
		{
			Kind = kind;
			NPC.GivenName = kind.Name;
			NPC.boss = false;
		}
	}

	/// <summary>A pop-up window on legs.</summary>
	public class Naglet : DarkFoeNpc
	{
		protected override float Tough => 0.9f;
		protected override float Strong => 0.95f;
	}

	/// <summary>An extension cord that thinks it's a snake.</summary>
	public class Cordell : DarkFoeNpc
	{
		protected override float Tough => 1.25f;
		protected override float Strong => 1.1f;
	}

	/// <summary>A cooling fan that got away.</summary>
	public class Whirrby : DarkFoeNpc
	{
		protected override float Tough => 1f;
		protected override float Strong => 1f;
	}
}
