using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld
{
	/// <summary>What the Dark Fountain sequence does to the local player (moved, locked, safe).</summary>
	public class DarkFountainPlayer : ModPlayer
	{
		private bool Mine => Player.whoAmI == Main.myPlayer;
		private bool hunched;

		public override void SetControls()
		{
			if (!Mine || !DarkFountain.LocksPlayer)
				return;
			Player.controlLeft = Player.controlRight = Player.controlUp = Player.controlDown = false;
			Player.controlJump = Player.controlUseItem = Player.controlUseTile = Player.controlThrow = false;
			Player.controlHook = Player.controlMount = Player.controlQuickHeal = Player.controlQuickMana = false;
			Player.controlSmart = Player.controlTorch = Player.controlMap = Player.controlInv = false;
		}

		public override bool CanUseItem(Item item) => !(Mine && DarkFountain.LocksPlayer);

		public override void PostUpdate()
		{
			if (!Mine)
				return;
			if (DarkFountain.Straining(out Vector2 head, out Vector2 body) || hunched)
			{
				// (Zero again on the first tick after it)
				hunched = head != Vector2.Zero;
				Player.headPosition = head;
				Player.bodyPosition = body;
			}
			if (!DarkFountain.Active)
				return;
			Player.direction = DarkFountain.Facing;
			if (DarkFountain.HoldingKnife)
				Player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, DarkFountain.ArmRotation);
		}

		public override void FrameEffects()
		{
			if (Mine && DarkFountain.HoldingKnife)
				Player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, DarkFountain.ArmRotation);
		}

		/// <summary>
		/// In the flash the player is stark white and black, like Kris: every piece Terraria is about to draw swapped for a
		/// two-colour version of itself, faded as the beam needs.
		/// </summary>
		public override void TransformDrawData(ref PlayerDrawSet drawInfo)
		{
			if (Mine && DarkWorldSystem.DrawingPlayer)
			{
				DarkFall.Recolour(ref drawInfo);
				return;
			}
			if (!Mine)
				return;
			// No afterimages (some armor leaves them): in the flash each would be another solid white player
			if (DarkFountain.Active && drawInfo.shadow != 0f)
			{
				drawInfo.DrawDataCache.Clear();
				return;
			}
			if (!DarkFountain.Ghost(out Color tint))
				return;
			for (int i = 0; i < drawInfo.DrawDataCache.Count; i++)
			{
				DrawData d = drawInfo.DrawDataCache[i];
				if (d.texture == null)
					continue;
				d.texture = Battle.WhiteMask.Stark(d.texture);
				d.color = tint;
				d.shader = 0;
				drawInfo.DrawDataCache[i] = d;
			}
		}

		public override void PostUpdateEquips()
		{
			// Enemies leave you alone while the darkness does its thing, and while you're in the Dark World
			if (Mine && DarkFountain.Active)
				System.Array.Fill(Player.npcTypeNoAggro, true);
		}

		public override bool CanBeHitByNPC(NPC npc, ref int cooldownSlot) => !(Mine && DarkFountain.Active);

		public override bool CanBeHitByProjectile(Projectile proj) => !(Mine && DarkFountain.Active);

		public override bool ImmuneTo(PlayerDeathReason damageSource, int cooldownCounter, bool dodgeable) => Mine && DarkFountain.Active;

		public override void OnEnterWorld()
		{
			if (!Mine)
				return;
			DarkFountain.Reset();
			RoomBuilder.Forget();
		}
	}
}
