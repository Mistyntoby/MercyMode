using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MercyMode.Lab
{
	/// <summary>
	/// A lab-only boss that dies the way many modded ones do (Calamity's Devourer of Gods, Supreme Calamitas...): its
	/// CheckDead says no, it goes invulnerable at 1 HP, and its AI plays the death out before it really dies. Only loaded
	/// in the headless lab (scenario "modded-death").
	/// </summary>
	public class LabDyingBoss : ModNPC
	{
		public override string Texture => "Terraria/Images/NPC_" + NPCID.Zombie;

		public override bool IsLoadingEnabled(Mod mod) => LabSystem.Enabled;

		/// <summary>Took the lethal hit and is playing its death.</summary>
		public bool Dying;
		private bool finishing;

		public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 3;

		public override void SetDefaults()
		{
			NPC.width = 34;
			NPC.height = 46;
			NPC.lifeMax = 2000;
			NPC.damage = 30;
			NPC.defense = 0;
			NPC.boss = true;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.aiStyle = -1;
			NPC.value = 1000;
		}

		public override bool CheckDead()
		{
			if (finishing)
				return true;
			NPC.life = 1;
			NPC.dontTakeDamage = true;
			NPC.active = true;
			Dying = true;
			return false;
		}

		public override void AI()
		{
			NPC.velocity = Vector2.Zero;
			if (Dying && ++NPC.ai[0] > 30)
			{
				finishing = true;
				NPC.dontTakeDamage = false;
				NPC.StrikeInstantKill();
			}
		}
	}
}
