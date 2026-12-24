using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.ID;
using MercyMode.Battle;
using Phase = MercyMode.Battle.BattleSystem.Phase;

namespace MercyMode.Lab
{
	/// <summary>The TP spells: which weapon gives which, what they cost and deal, and how that compares to FIGHT.</summary>
	public partial class LabSystem
	{
		private static MercyPlayer Tp => P.GetModPlayer<MercyPlayer>();

		/// <summary>Empties the lab player's bag and puts these in it, the first one in hand.</summary>
		private static void Carry(params int[] items)
		{
			for (int i = 0; i < 50; i++)
				P.inventory[i] = new Item();
			for (int i = 0; i < items.Length; i++)
			{
				P.inventory[i].SetDefaults(items[i]);
				if (P.inventory[i].maxStack > 1)
					P.inventory[i].stack = 100;
			}
			P.selectedItem = 0;
		}

		/// <summary>Back to what the lab's player starts with, no summons, for the next scenario.</summary>
		private static void CarryUsual()
		{
			foreach (Projectile p in Main.ActiveProjectiles)
				if (p.owner == P.whoAmI)
					p.Kill();
			Carry(ItemID.CopperBroadsword, ItemID.LesserHealingPotion);
			P.inventory[1].stack = 5;
			Tp.TP = 0f;
		}

		/// <summary>Opens the n-th enemy's ACT list and moves to the spell at its end.</summary>
		private static IEnumerable HighlightSpell(int enemy)
		{
			yield return Choose(1);
			yield return PickEnemy(enemy);
			yield return Until(() => B.LabPhase == Phase.ActSelect, "the ACT list", skipText: false);
			int last = B.LabActs.Count - 1, guard = 0;
			while (B.LabListIndex != last)
			{
				Check(++guard < 10, $"couldn't move the ACT cursor to the spell ({B.LabListIndex} of {last})");
				yield return Press(B.LabListIndex + 2 <= last ? Keys.Down : B.LabListIndex > last ? Keys.Left : Keys.Right);
			}
		}

		/// <summary>Casts it; <paramref name="pressAt"/>: also press Z that many ticks into the spell.</summary>
		private static IEnumerable CastSpell(int enemy, int pressAt = -1)
		{
			yield return HighlightSpell(enemy);
			yield return Press(Keys.Z);
			Check(B.LabPhase == Phase.Spell, $"the spell didn't start (phase {B.LabPhase})");
			if (pressAt >= 0)
			{
				yield return Until(() => B.LabPhaseTicks >= pressAt, "the press", skipText: false);
				yield return Press(Keys.Z);
			}
			yield return Until(() => B.LabPhase != Phase.Spell, "the spell ending", 60 * 5, skipText: false);
		}

		private static void EndIt()
		{
			foreach (var (e, _) in B.LabEnemies)
				foreach (NPC m in e.Members().ToList())
					m.active = false;
		}

		private IEnumerable Spells()
		{
			yield return StartWith(NPCID.EyeofCthulhu);
			yield return Menu();
			Encounter eye = B.LabTarget;

			// The weapon in hand decides
			foreach (var (items, want) in new (int[], Spell)[]
			{
				(new int[] { ItemID.CopperBroadsword }, Spell.RudeBuster),
				(new int[] { ItemID.Spear }, Spell.RudeBuster),
				(new int[] { ItemID.WaterBolt }, Spell.IceShock),
				(new int[] { ItemID.WoodenBow, ItemID.WoodenArrow }, Spell.BigShot),
				(new int[] { ItemID.WoodenBow }, Spell.BigShot),
				(new int[] { ItemID.Minishark, ItemID.MusketBall }, Spell.BigShot),
				(new int[] { ItemID.Shuriken }, Spell.BigShot),
				(new int[] { ItemID.BlandWhip }, Spell.TeamAct),
				(new int[] { ItemID.ImpStaff, ItemID.CopperBroadsword }, Spell.TeamAct),
				(new int[] { ItemID.CopperPickaxe, ItemID.ImpStaff }, Spell.TeamAct),
				(new int[] { ItemID.CopperPickaxe, ItemID.WaterBolt }, Spell.IceShock),
				(new int[] { }, Spell.RudeBuster),
			})
			{
				Carry(items);
				Check(B.CurrentSpell() == want, $"{string.Join("+", items.Select(i => Lang.GetItemNameValue(i)))} gives {B.CurrentSpell()}, expected {want}");
			}
			Carry(ItemID.BlandWhip);
			Check(B.LabActs[^1].Locked, "Team ACT is open with no summon to do it");

			// Not enough TP: it stays in the list and costs nothing
			Carry(ItemID.CopperBroadsword);
			Tp.TP = BattleSystem.RudeBusterCost - 1f;
			yield return HighlightSpell(0);
			yield return Press(Keys.Z);
			yield return Wait(5);
			Check(B.LabPhase == Phase.ActSelect && Tp.TP == BattleSystem.RudeBusterCost - 1f, $"cast without the TP (phase {B.LabPhase}, TP {Tp.TP})");
			yield return Press(Keys.X);
			yield return Press(Keys.X);
			yield return Menu();

			// Each damage spell on the Eye, and Rude Buster again pressed on time and too early
			var dealt = new Dictionary<string, int>();
			foreach (var (label, items, cost, power, press) in new (string, int[], float, float, int)[]
			{
				("Rude Buster", new int[] { ItemID.CopperBroadsword }, BattleSystem.RudeBusterCost, BattleSystem.RudeBusterPower, -1),
				("Rude Buster, timed", new int[] { ItemID.CopperBroadsword }, BattleSystem.RudeBusterCost, BattleSystem.RudeBusterTimedPower, 34),
				("Rude Buster, early", new int[] { ItemID.CopperBroadsword }, BattleSystem.RudeBusterCost, BattleSystem.RudeBusterPower, 24),
				("IceShock", new int[] { ItemID.WaterBolt }, BattleSystem.IceShockCost, BattleSystem.IceShockPower, -1),
				("BIG SHOT", new int[] { ItemID.WoodenBow, ItemID.WoodenArrow }, BattleSystem.BigShotCost, BattleSystem.BigShotPower, -1),
			})
			{
				Carry(items);
				P.statMana = 0;
				int ammo = P.inventory[1].stack;
				Tp.TP = 60f;
				eye.Mercy = 60f;
				foreach (NPC m in eye.Members())
					m.life = m.lifeMax;
				float turn = B.LabPerfectTurn;
				int before = eye.Life;
				yield return CastSpell(0, press);
				// (Rude Buster lands when its bolt gets there)
				Check(B.LabSpellImpact is >= 36 and <= 60, $"{label} landed at tick {B.LabSpellImpact}");
				dealt[label] = before - eye.Life;
				Log($"  {label}: lands at tick {B.LabSpellImpact}, {dealt[label]} damage, {dealt[label] / turn:0.00}x a perfect FIGHT ({turn:0}), TP 60 -> {Tp.TP:0}, MERCY 60 -> {eye.Mercy:0}");
				Check(Tp.TP == 60f - cost, $"{label} left {Tp.TP} TP");
				Check(eye.Mercy == 30f, $"{label} left the boss's MERCY at {eye.Mercy}, expected it halved");
				Check(P.inventory[1].stack == ammo, $"{label} used ammo");
				// (Crits are averaged in, and defense comes off)
				Check(dealt[label] > turn * power * 0.85f && dealt[label] < turn * power * 1.2f, $"{label} dealt {dealt[label] / turn:0.00} turns, expected about {power}");
				Check(B.LabPhase is Phase.EnemyTalk or Phase.EnemyIntro or Phase.EnemyTurn or Phase.Message, $"no enemy turn after {label}: {B.LabPhase}");
				yield return Menu();
			}
			Check(dealt["Rude Buster, timed"] > dealt["Rude Buster"], "a timed Rude Buster hits no harder");
			Check(dealt["Rude Buster, early"] == dealt["Rude Buster"], "pressing early still counted");

			// The killing blow
			Carry(ItemID.WaterBolt);
			Tp.TP = 100f;
			foreach (NPC m in eye.Members())
				m.life = 1;
			yield return CastSpell(0);
			Check(B.LabPhase == Phase.Message && B.LabText.Contains("YOU WON"), $"expected the win text, got {B.LabPhase} \"{B.LabText}\"");
			yield return WaitForEnd();
			CarryUsual();
		}

		/// <summary>BIG SHOT hits the whole squad, the target hardest, and can win the battle outright.</summary>
		private IEnumerable SpellSquad()
		{
			Carry(ItemID.WoodenBow, ItemID.WoodenArrow);
			yield return StartWith(NPCID.Zombie, NPCID.Zombie, NPCID.Zombie);
			yield return Menu();
			var all = Living();
			Check(all.Count == 3, $"expected 3 zombies, got {all.Count}");
			Check(B.LabActs.Count == 7, $"expected 7 ACTs on a zombie, got {B.LabActs.Count}");
			foreach (Encounter e in all)
				foreach (NPC m in e.Members())
					m.life = m.lifeMax = 5000;
			Tp.TP = 100f;
			yield return CastSpell(1);
			int[] lost = all.Select(e => 5000 - e.Life).ToArray();
			Log($"  BIG SHOT on the second of three: {string.Join(", ", lost)}");
			Check(lost[1] > lost[0] && lost[0] > 0 && lost[2] > 0, "it should hit all three, the target hardest");
			Check(Living().Count == 3, "someone's missing");
			yield return Menu();

			// Only the target survives: the target stays the target
			foreach (NPC m in all[0].Members().Concat(all[2].Members()))
				m.life = 1;
			yield return CastSpell(1);
			Check(Living().Count == 1 && B.LabTarget == all[1], $"{Living().Count} left, target {B.LabTarget?.Name}");
			yield return Menu();
			Tp.TP = 100f;
			foreach (NPC m in all[1].Members())
				m.life = 1;
			yield return CastSpell(0);
			Check(B.LabPhase == Phase.Message && B.LabText.Contains("YOU WON"), $"expected the win text, got {B.LabPhase} \"{B.LabText}\"");
			yield return WaitForEnd();
			CarryUsual();
		}

		/// <summary>Team ACT calls a summon if none is out, and raises everyone's MERCY, less each time.</summary>
		private IEnumerable SpellTeam()
		{
			Carry(ItemID.BlandWhip, ItemID.ImpStaff);
			yield return StartWith(NPCID.Zombie, NPCID.Zombie);
			yield return Menu();
			var all = Living();
			Tp.TP = 100f;
			var said = new List<string>();
			yield return HighlightSpell(0);
			yield return Press(Keys.Z);
			yield return ReadUntil(said, Phase.EnemyTalk, Phase.EnemyIntro, Phase.EnemyTurn);
			Log($"  \"{string.Join(" / ", said).Replace("\n", " ")}\"; MERCY {string.Join(", ", all.Select(e => $"{e.Mercy:0}"))}; TP {Tp.TP:0}");
			Check(all.All(e => e.Mercy == 50f), "both should be at 50 MERCY");
			Check(Tp.TP == 100f - BattleSystem.TeamActCost, $"TP {Tp.TP}");
			// (The line names the summons that are out. The imp itself is gone a tick later: the lab's player never runs the
			// update that frees minion slots, so Terraria counts it twice and drops it)
			Check(said.Any(l => l.Contains("Flying Imp")), "no imp was called");
			yield return Menu();
			Tp.TP = 100f;
			yield return HighlightSpell(0);
			yield return Press(Keys.Z);
			yield return Until(() => B.LabPhase != Phase.ActSelect, "the act running", skipText: false);
			Check(all.All(e => e.Mercy == 75f), $"a repeat should give half: {all[0].Mercy}");
			yield return Menu();
			EndIt();
			yield return WaitForEnd();

			yield return Wait(200); // the grace after a battle
			yield return StartWith(NPCID.EyeofCthulhu);
			yield return Menu();
			Tp.TP = 100f;
			yield return HighlightSpell(0);
			yield return Press(Keys.Z);
			yield return Until(() => B.LabPhase != Phase.ActSelect, "the act running", skipText: false);
			Log($"  on a boss: MERCY {B.LabTarget.Mercy:0}");
			Check(B.LabTarget.Mercy == 15f, $"a boss should get 15, got {B.LabTarget.Mercy}");
			yield return Menu();
			EndIt();
			yield return WaitForEnd();
			CarryUsual();
		}

		/// <summary>
		/// The costs, as numbers: a boss that takes 16 perfect FIGHT turns, played with the spell whenever there's TP for
		/// it, for different amounts of grazing; and DEFENDing just to cast must be slower than plain FIGHT.
		/// </summary>
		private IEnumerable SpellBalance()
		{
			const float fightTp = 150f / BattleConstants.HitTensionDivisor * BattleConstants.TensionToTP;
			const float defendTp = BattleConstants.DefendTension * BattleConstants.TensionToTP;
			static int Turns(float cost, float power, float graze, float start)
			{
				float hp = BattleSystem.BossTargetTurns, tp = start;
				int turns = 0;
				while (hp > 0.001f)
				{
					turns++;
					bool cast = tp >= cost;
					hp -= cast ? power : 1f;
					tp = Math.Min(100f, tp + (cast ? -cost : fightTp) + graze);
				}
				return turns;
			}
			foreach (var (name, cost, power) in new[]
			{
				("Rude Buster, timed", BattleSystem.RudeBusterCost, BattleSystem.RudeBusterTimedPower),
				("IceShock", BattleSystem.IceShockCost, BattleSystem.IceShockPower),
				("BIG SHOT", BattleSystem.BigShotCost, BattleSystem.BigShotPower),
			})
			{
				int none = Turns(cost, power, 0f, 0f), some = Turns(cost, power, 8f, 0f), lots = Turns(cost, power, 16f, 0f), full = Turns(cost, power, 8f, 100f);
				Log($"  {name}: a {BattleSystem.BossTargetTurns}-turn boss takes {none} (no grazing), {some} (8 TP a turn), {lots} (16 a turn), {full} (8, starting at 100 TP)");
				Check(some < BattleSystem.BossTargetTurns, $"{name} isn't worth its TP");
				Check(lots >= BattleSystem.BossTargetTurns * 0.7f, $"{name} makes FIGHT pointless ({lots} turns)");
				// With the TensionBow, and with the Pink Ribbon too (a graze box 20% wider and taller: at most 1.44 times the bullets)
				float bow = Equipment.BattleGearPlayer.BowGrazeTP, both = bow * Equipment.BattleGearPlayer.RibbonGrazeSize * Equipment.BattleGearPlayer.RibbonGrazeSize;
				int someBow = Turns(cost, power, 8f * bow, 0f), lotsBow = Turns(cost, power, 16f * bow, 0f), someBoth = Turns(cost, power, 8f * both, 0f), lotsBoth = Turns(cost, power, 16f * both, 0f);
				Log($"    TensionBow: {someBow} and {lotsBow}; with the Pink Ribbon too: {someBoth} and {lotsBoth}");
				Check(some - someBoth <= 2 && lots - lotsBoth <= 2, $"equipment speeds {name} up by more than 2 turns");
				Check(power < 1f + cost / defendTp, $"DEFENDing to cast {name} beats FIGHT");
			}
			yield return null;
		}
	}
}
