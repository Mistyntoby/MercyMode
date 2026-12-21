using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameInput;
using Terraria.ModLoader;

namespace MercyMode.Battle
{
	/// <summary>
	/// Starting battles on purpose: the Start Battle key picks the eligible enemy closest to the cursor (within reach of
	/// the player and in sight), and the Battle Trigger setting decides whether touching or hitting still starts one.
	/// </summary>
	public class BattleHotkey : ModPlayer
	{
		/// <summary>How far from the player the key reaches.</summary>
		public const float Reach = 30 * 16f;

		public static BattleTriggerMode Mode => ModContent.GetInstance<MercyConfig>()?.BattleTrigger ?? BattleTriggerMode.Automatic;

		/// <summary>
		/// Whether touching or hitting this NPC starts a battle by itself under the current setting (boulders have their
		/// own path and always do).
		/// </summary>
		public static bool StartsOnContact(NPC npc) => Mode switch
		{
			BattleTriggerMode.Automatic => true,
			BattleTriggerMode.HotkeyForEnemies => EncounterRegistry.IsBossFight(EncounterRegistry.ResolveRoot(npc)),
			_ => false,
		};

		public override void ProcessTriggers(TriggersSet triggersSet)
		{
			if (MercyMode.StartBattleKey?.JustPressed != true || Player.whoAmI != Main.myPlayer || BattleSystem.Active)
				return;
			if (DarkWorld.DarkFountain.Active || DarkWorld.DarkWorldSystem.Active)
				return;
			if (Main.drawingPlayerChat || Main.editSign || Main.editChest || Main.blockInput)
				return;
			NPC target = Pick(Player, Main.MouseWorld);
			if (target == null)
			{
				CombatText.NewText(Player.Hitbox, MercyMode.Gray, "No enemy in reach");
				return;
			}
			BattleSystem.TryStart(target, Player, "hotkey");
		}

		/// <summary>The enemy the key would start a battle with: eligible, in reach and in sight, closest to the point.</summary>
		public static NPC Pick(Player player, Vector2 near)
		{
			NPC best = null;
			float bestDist = float.MaxValue;
			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (Vector2.Distance(npc.Center, player.Center) > Reach || !BattleSystem.CanStart(npc, player))
					continue;
				if (!Collision.CanHitLine(player.position, player.width, player.height, npc.position, npc.width, npc.height))
					continue;
				float d = Vector2.DistanceSquared(npc.Center, near);
				if (d < bestDist)
				{
					bestDist = d;
					best = npc;
				}
			}
			return best;
		}
	}
}
