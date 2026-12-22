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
			if (!Mine || !DarkFountain.Active)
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
		/// The hunch over the knife. Here and not in an update: Terraria zeroes the heights every time it draws a player, just
		/// before this. <see cref="TransformDrawData"/> puts them back.
		/// </summary>
		public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
		{
			if (!Mine || DarkWorldSystem.DrawingPlayer || !DarkFountain.Straining(out Vector2 head, out Vector2 body))
				return;
			hunched = true;
			Player.headPosition = head;
			Player.bodyPosition = body;
		}

		private bool hunched;

		/// <summary>
		/// In the flash the player is stark white and black, like Kris: every piece Terraria is about to draw swapped for a
		/// two-colour version of itself, faded as the beam needs.
		/// </summary>
		public override void TransformDrawData(ref PlayerDrawSet drawInfo)
		{
			if (hunched)
			{
				hunched = false;
				Player.headPosition = Player.bodyPosition = Vector2.Zero;
			}
			// (The battle screen draws them its own way, afterimages and all)
			if (Battle.BattleSystem.DrawingHero)
				return;
			if (DarkWorldSystem.DrawingPlayer)
			{
				DarkSeal.Recolour(ref drawInfo);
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

		public override bool ImmuneTo(PlayerDeathReason damageSource, int cooldownCounter, bool dodgeable) =>
			Mine && DarkFountain.Active && !Battle.BattleSystem.HurtingPlayer;

		public override void OnEnterWorld()
		{
			if (!Mine)
				return;
			DarkFountain.Reset();
			RoomBuilder.Forget();
		}
	}
}
