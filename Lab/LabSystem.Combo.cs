using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework.Input;
using MercyMode.Battle;
using MercyMode.Equipment;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Phase = MercyMode.Battle.BattleSystem.Phase;

namespace MercyMode.Lab
{
	/// <summary>Equipment, TP spells and the town NPC party in the same battle.</summary>
	public partial class LabSystem
	{
		/// <summary>An ordinary battle (it pays rewards) against zombies worth this much each.</summary>
		private IEnumerable StartPaid(int zombies, float worth)
		{
			ClearEnemies();
			NPC first = null;
			for (int i = 0; i < zombies; i++)
			{
				NPC z = SpawnNear(NPCID.Zombie, 160 + i * 70, -40);
				z.value = worth;
				first ??= z;
			}
			BattleSystem.QueueStart(first, 20, "touch");
			yield return Until(() => BattleSystem.Active, "the battle starting", 60 * 5);
			yield return Menu();
			Check(Living().Count == zombies, $"{Living().Count} enemies in the battle, not {zombies}");
		}

		private IEnumerable Combo()
		{
			int apron = ModContent.ItemType<GreenApron>(), deal = ModContent.ItemType<Dealmaker>(), bow = ModContent.ItemType<TensionBow>();
			try
			{
				// ---- DEFEND heals first, then the Nurse only if it's still needed (never both when one was enough) ----
				SetParty(NPCID.Nurse);
				foreach (var (hp, want) in new[] { (300, 380), (150, 305) })
				{
					Wear(apron);
					yield return StartWith(NPCID.Zombie);
					yield return Menu();
					P.statLife = hp;
					B.SetBattleLife(hp);
					yield return Wait(2);
					yield return Choose(4);
					yield return Until(() => B.LabPhase is Phase.EnemyIntro or Phase.EnemyTurn, "the enemy turn");
					Log($"  GreenApron and the Nurse: DEFEND at {hp} of {P.statLifeMax2} -> {P.statLife}");
					Check(P.statLife == want, $"DEFEND at {hp} left {P.statLife} HP, not {want}");
					EndIt();
					yield return WaitForEnd();
					yield return Wait(200);
				}

				// ---- the bow's TP counts while the enemies go for a partner, and a hit on them spoils NO HIT ----
				Wear(bow);
				GrazeProbe probe = null;
				yield return ForcedTurn(() => probe = new GrazeProbe { Gap = 20f });
				B.LabAimAt(0);
				// (TP carries over from battle to battle, and a full bar can't gain any)
				Log($"  TP before the graze: {Tp.TP:0}");
				Tp.TP = 0f;
				float before = Tp.TP;
				yield return Wait(30);
				Check(probe?.Shot != null && System.Math.Abs(Tp.TP - before - 1.5f) < 0.01f, $"grazing for a partner gave {Tp.TP - before} TP");
				yield return EndForced();
				yield return Wait(200);

				// ---- Dealmaker: BIG SHOT takes out the whole group ----
				SetParty();
				Carry(ItemID.WoodenBow, ItemID.WoodenArrow);
				Wear(deal);
				yield return StartPaid(3, 1000f);
				foreach (var e in Living())
					e.Npc.life = 1;
				Tp.TP = 100f;
				yield return CastSpell(1);
				yield return WaitForEnd();
				Log($"  BIG SHOT on three: \"{B.LabLastReward}\"");
				// 3000 copper and 1500 for no hits: 30% is 1350
				Check(B.LabLastReward == "NO HIT +15s, DEALMAKER +13s 50c", $"three killed by BIG SHOT paid \"{B.LabLastReward}\"");
				yield return Wait(200);

				// ---- and when the Arms Dealer lands the last hit after a spell ----
				CarryUsual();
				SetParty(NPCID.ArmsDealer);
				Wear(deal);
				yield return StartPaid(2, 1000f);
				Living()[0].Npc.life = 1;
				Living()[1].Npc.life = 1;
				Tp.TP = 100f;
				yield return CastSpell(0);
				var seen = new List<string>();
				yield return ReadUntil(seen, Phase.Outro, Phase.EnemyIntro, Phase.EnemyTurn, Phase.None);
				Check(seen.Any(l => l.Contains("YOU WON")), "no YOU WON after the Arms Dealer's shot: " + string.Join(" | ", seen));
				yield return WaitForEnd();
				Log($"  Rude Buster, then the Arms Dealer: \"{B.LabLastReward}\"");
				Check(B.LabLastReward == "NO HIT +10s, DEALMAKER +9s", $"the Arms Dealer's kill paid \"{B.LabLastReward}\"");
				yield return Wait(200);

				// ---- a partner taking the hit isn't a no-hit win ----
				yield return StartPaid(1, 1000f);
				Living()[0].Npc.lifeMax = Living()[0].Npc.life = 100000;
				yield return Choose(4);
				yield return Until(() => B.LabPhase == Phase.EnemyTurn, "the enemy turn");
				B.LabAimAt(0);
				B.LabHitSoul();
				yield return Menu();
				Living()[0].Mercy = 100f;
				yield return Spare(0);
				yield return WaitForEnd();
				Log($"  the Arms Dealer was hit: \"{B.LabLastReward}\"");
				Check(B.LabLastReward == "LUCKY, DEALMAKER +3s", $"a win with a partner hit paid \"{B.LabLastReward}\"");
			}
			finally
			{
				BattleSystem.LabForcedAttack = null;
				SetParty();
				Wear();
				CarryUsual();
			}
		}
	}
}
