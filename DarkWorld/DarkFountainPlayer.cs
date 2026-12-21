using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld
{
	/// <summary>The Dark Fountain key, and what the sequence does to the local player (moved, locked, safe).</summary>
	public class DarkFountainPlayer : ModPlayer
	{
		public static ModKeybind FountainKey;

		public override void Load()
		{
			// Its own keybind (Settings > Controls), registered here so the battle keys stay untouched
			FountainKey = KeybindLoader.RegisterKeybind(Mod, "DarkFountain", "K");
		}

		public override void Unload() => FountainKey = null;

		private bool Mine => Player.whoAmI == Main.myPlayer;

		public override void ProcessTriggers(TriggersSet triggersSet)
		{
			if (!Mine || FountainKey == null || !FountainKey.JustPressed || DarkFountain.Active)
				return;
			if (Main.drawingPlayerChat || Main.editSign || Main.editChest || Main.ingameOptionsWindow || Main.playerInventory)
				return;
			// Only says something when the knife's in hand, so K stays quiet otherwise
			if (Player.HeldItem.type != ModContent.ItemType<DarkKnife>())
				return;
			string why = DarkFountain.TryBegin(Player);
			if (!string.IsNullOrEmpty(why))
				DarkFountain.Say(why);
		}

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
			if (!Mine || !DarkFountain.Ghost(out Color tint))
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
			if (Mine)
				DarkFountain.Reset();
		}
	}
}
