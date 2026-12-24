using System;
using System.Collections;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using MercyMode.Equipment;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using Phase = MercyMode.Battle.BattleSystem.Phase;

namespace MercyMode.Lab
{
	public partial class LabSystem
	{
		/// <summary>One bullet that keeps a set distance to the right of the SOUL's middle.</summary>
		private sealed class GrazeProbe : EnemyAttack
		{
			/// <summary>From the SOUL's middle to the bullet's near edge.</summary>
			public float Gap;
			public Bullet Shot;

			public override void Update(BattleSystem battle, int tick)
			{
				if (tick != 5)
					return;
				Shot = new Bullet { HitSize = new Vector2(8f, 8f) };
				void Follow(Bullet b) => b.Position = battle.LabSoul + new Vector2(BattleConstants.SoulSize / 2f) + new Vector2(Gap + 4f, 0f);
				Follow(Shot);
				Shot.OnUpdate = Follow;
				battle.Spawn(Shot);
			}
		}

		private static Item Worn(int slot) => slot == 0 ? ModContent.GetInstance<BattleGearSlot1>().FunctionalItem : ModContent.GetInstance<BattleGearSlot2>().FunctionalItem;

		/// <summary>
		/// Puts pieces in the battle slots and runs Terraria's equipment pass. The lab's player never gets that far on its
		/// own: its update stops at the biome check (no screen filters on a server), before accessories count.
		/// </summary>
		private static void Wear(int first = 0, int second = 0)
		{
			ModContent.GetInstance<BattleGearSlot1>().FunctionalItem = new Item(first);
			ModContent.GetInstance<BattleGearSlot2>().FunctionalItem = new Item(second);
			P.GetModPlayer<BattleGearPlayer>().ResetEffects();
			P.UpdateEquips(P.whoAmI);
		}

		/// <summary>Right-clicks an item in the inventory, like a player equipping it. Returns what's left in its place.</summary>
		private static Item RightClickEquip(int type)
		{
			P.inventory[20] = new Item(type);
			ItemSlot.SwapEquip(P.inventory, ItemSlot.Context.InventoryItem, 20);
			Item left = P.inventory[20];
			P.inventory[20] = new Item();
			return left;
		}

		/// <summary>
		/// The Deltarune equipment: only the battle slots take it (and take nothing else), then each piece's effect in a
		/// battle, with and without it.
		/// </summary>
		private IEnumerable GearTest()
		{
			int ribbon = ModContent.ItemType<PinkRibbon>(), bow = ModContent.ItemType<TensionBow>(),
				deal = ModContent.ItemType<Dealmaker>(), apron = ModContent.ItemType<GreenApron>();
			var gear = P.GetModPlayer<BattleGearPlayer>();
			Item[] armor = P.armor.Select(i => i.Clone()).ToArray();
			try
			{
				// ---- slots ----
				Wear();
				RightClickEquip(ribbon);
				Check(Worn(0).type == ribbon, $"right click put the ribbon elsewhere (slot 1 has {Worn(0).Name})");
				RightClickEquip(bow);
				Check(Worn(1).type == bow, "the second piece didn't go in the second slot");
				Item back = RightClickEquip(apron);
				Check(Worn(0).type == apron && back.type == ribbon, $"with both slots full, slot 1 has {Worn(0).Name} and {back.Name} came back");
				Check(P.armor.Skip(3).All(i => i.ModItem is not BattleGear), "a piece went into a normal accessory slot");
				RightClickEquip(ItemID.HermesBoots);
				Check(P.armor[3].type == ItemID.HermesBoots, "a normal accessory didn't go in a normal slot");

				var slots = LoaderManager.Get<AccessorySlotLoader>();
				int first = ModContent.GetInstance<BattleGearSlot1>().Type, second = ModContent.GetInstance<BattleGearSlot2>().Type;
				Wear(ribbon);
				Check(ItemSlot.PickItemMovementAction(P.armor, ItemSlot.Context.EquipAccessory, 4, new Item(bow)) == -1, "a normal slot takes a piece by hand");
				Check(ItemSlot.PickItemMovementAction(P.armor, ItemSlot.Context.EquipAccessoryVanity, 14, new Item(bow)) == -1, "a vanity slot takes a piece by hand");
				Check(slots.ModSlotCheck(new Item(bow), second, -10), "the second battle slot refuses a piece by hand");
				Check(!slots.ModSlotCheck(new Item(ribbon), second, -10), "two of the same piece can be worn");
				Check(!slots.ModSlotCheck(new Item(ItemID.CloudinaBottle), first, -10), "a battle slot takes a normal accessory");
				Item reforged = new Item(ribbon);
				Check(!reforged.Prefix(-3) && !reforged.Prefix(-1) && reforged.prefix == 0, "a piece can be reforged");

				// ---- where the slots are drawn: together, clear of the dyes and of the shield, on any screen height ----
				foreach (float scale in new[] { 0.85f, 1f })
					for (int rows = 2; rows <= 10; rows++)
					{
						const int width = 1920;
						float top = 428f, step = 56f * scale, size = 52f * scale, shield = top + (rows + 2) * step + 4f;
						Vector2 a = BattleGearSlot.PlaceFor(0, width, scale, top, shield), b = BattleGearSlot.PlaceFor(1, width, scale, top, shield);
						Check(a.X == b.X && Math.Abs(b.Y - a.Y - step) < 0.01f, "the battle slots aren't one above the other");
						Check(a.X + 47f <= width - 92 - 94, "the battle slots overlap the dyes");
						Check(a.Y >= top && b.Y + size <= shield, $"with {rows} accessory rows the battle slots leave the page or cover the shield");
					}

				// ---- worn ----
				Wear(ribbon, bow);
				Check(gear.PinkRibbon && gear.TensionBow && !gear.Dealmaker && !gear.GreenApron, "the worn pieces aren't the ones that count");
				Wear();
				Check(!gear.PinkRibbon && !gear.TensionBow, "a piece taken off still counts");

				// ---- grazing: 27 px off is outside the normal area (25) and inside the ribbon's (30) ----
				float tp = 0f;
				IEnumerable Graze(float gap, int a, int b)
				{
					Wear(a, b);
					GrazeProbe probe = null;
					yield return ForcedTurn(() => probe = new GrazeProbe { Gap = gap });
					float before = P.GetModPlayer<MercyPlayer>().TP;
					yield return Wait(30);
					Check(probe?.Shot != null && !probe.Shot.Dead, "the probe's bullet never came or was gone");
					tp = P.GetModPlayer<MercyPlayer>().TP - before;
					Log($"  bullet {gap} px away, {(a == 0 ? "nothing" : new Item(a).Name)}{(b == 0 ? "" : " and " + new Item(b).Name)}: +{tp:0.00} TP");
					yield return EndForced();
					yield return Wait(200);
					P.GetModPlayer<MercyPlayer>().TP = 0f;
				}
				yield return Graze(27f, 0, 0);
				Check(tp == 0f, "a bullet out of the normal graze area was grazed");
				yield return Graze(27f, ribbon, 0);
				Check(Math.Abs(tp - 1f) < 0.01f, "the ribbon didn't reach the bullet");
				yield return Graze(33f, ribbon, 0);
				Check(tp == 0f, "the ribbon reaches too far");
				yield return Graze(20f, bow, 0);
				Check(Math.Abs(tp - 1.5f) < 0.01f, "the bow didn't give half as much TP again");
				yield return Graze(27f, ribbon, bow);
				Check(Math.Abs(tp - 1.5f) < 0.01f, "the ribbon and the bow don't add up");

				// ---- GreenApron ----
				foreach (bool worn in new[] { false, true })
				{
					Wear(worn ? apron : 0);
					yield return StartWith(NPCID.Zombie);
					yield return Menu();
					P.statLife = 100;
					B.SetBattleLife(100);
					yield return Wait(2);
					yield return Choose(4);
					int healed = P.statLife - 100, want = worn ? (int)Math.Round(P.statLifeMax2 * 0.16f) : 0;
					Log($"  DEFEND {(worn ? "with" : "without")} the apron: +{healed} HP of {P.statLifeMax2}");
					Check(healed == want, $"DEFEND healed {healed}, not {want}");
					yield return Wait(5);
					Check(P.statLife == 100 + want, "the heal didn't last");
					yield return EndForced();
					yield return Wait(200);
				}

				// ---- Dealmaker: a no-hit spare, paid 30% on top; still paid with the bonuses off ----
				var cfg = ModContent.GetInstance<MercyConfig>();
				bool savedRewards = cfg.BattleRewards;
				try
				{
					foreach (bool bonuses in new[] { true, false })
					{
						cfg.BattleRewards = bonuses;
						Wear(deal);
						ClearEnemies();
						NPC z = SpawnNear(NPCID.Zombie, 120, -10);
						z.value = 1000f;
						Check(BattleTrigger.StartFromHotkey(P, z.Center), "the battle didn't start");
						yield return Until(() => BattleSystem.Active, "the battle starting", 60 * 5);
						yield return Menu();
						foreach (var e in Living())
							e.Mercy = 100f;
						yield return Spare(0);
						yield return WaitForEnd();
						Log($"  bonuses {(bonuses ? "on" : "off")}: \"{B.LabLastReward}\"");
						// 1000 copper, and 500 for no hits: 30% is 450 (300 without the bonus)
						string want = bonuses ? "LUCKY, NO HIT +5s, DEALMAKER +4s 50c" : "DEALMAKER +3s";
						Check(B.LabLastReward == want, $"paid \"{B.LabLastReward}\", not \"{want}\"");
						yield return Wait(200);
					}
				}
				finally
				{
					cfg.BattleRewards = savedRewards;
				}
			}
			finally
			{
				Wear();
				for (int i = 0; i < armor.Length; i++)
					P.armor[i] = armor[i];
			}
		}
	}
}
