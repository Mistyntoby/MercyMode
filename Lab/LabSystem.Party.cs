using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using MercyMode.Battle;
using Phase = MercyMode.Battle.BattleSystem.Phase;

namespace MercyMode.Lab
{
	/// <summary>Town NPCs in the party: joining, their actions, being the target, DOWN and up again, and the balance.</summary>
	public partial class LabSystem
	{
		private static TownPartyPlayer Party => P.GetModPlayer<TownPartyPlayer>();

		/// <summary>Puts these town NPCs in the world and the party (none: a solo player).</summary>
		private static void SetParty(params int[] types)
		{
			foreach (NPC n in Main.npc)
				if (n.active && n.townNPC)
					n.active = false;
			Party.Members.Clear();
			foreach (int type in types)
			{
				NPC npc = Main.npc[NPC.NewNPC(P.GetSource_FromThis(), (int)P.Center.X - 200, (int)P.Center.Y, type)];
				Party.Toggle(npc);
			}
		}

		/// <summary>FIGHTs the first enemy with the first weapon, pressing Z through the whole bar.</summary>
		private IEnumerable FightOnce()
		{
			yield return Choose(0);
			yield return Until(() => B.LabPhase == Phase.WeaponSelect, "the weapon list", skipText: false);
			yield return Press(Keys.Z);
			yield return PickEnemy(0);
			yield return Until(() => B.LabPhase == Phase.FightBar, "the FIGHT bar", skipText: false);
			while (B.LabPhase == Phase.FightBar)
				yield return Press(Keys.Z);
		}

		/// <summary>Uses the n-th ACT on the first enemy.</summary>
		private IEnumerable ActOnce(int index)
		{
			yield return Choose(1);
			yield return PickEnemy(0);
			yield return Until(() => B.LabPhase == Phase.ActSelect, "the ACT list", skipText: false);
			for (int i = 0; i < index / 2; i++)
				yield return Press(Keys.Down);
			if (index % 2 == 1)
				yield return Press(Keys.Right);
			Check(B.LabListIndex == index, $"the ACT cursor is on {B.LabListIndex}, not {index}");
			yield return Press(Keys.Z);
		}

		private IEnumerable PartyBattle()
		{
			try
			{
				SetParty(NPCID.Nurse, NPCID.ArmsDealer);
				// A third one doesn't fit, and someone without a job can't come
				var dryad = Main.npc[NPC.NewNPC(P.GetSource_FromThis(), (int)P.Center.X - 200, (int)P.Center.Y, NPCID.Dryad)];
				var guide = Main.npc[NPC.NewNPC(P.GetSource_FromThis(), (int)P.Center.X - 200, (int)P.Center.Y, NPCID.Guide)];
				Log("  " + Party.Toggle(dryad));
				Log("  " + Party.Toggle(guide));
				Check(Party.Members.SequenceEqual(new[] { (int)NPCID.Nurse, NPCID.ArmsDealer }), "the party isn't the Nurse and the Arms Dealer");
				// Saved and loaded with the character
				var tag = new TagCompound();
				Party.SaveData(tag);
				Party.Members.Clear();
				Party.LoadData(tag);
				Check(Party.Members.Count == 2, "the party didn't survive a save and load");

				yield return StartWith(NPCID.Zombie);
				Check(B.LabPartners.Count == 2 && B.LabPartners.All(p => p.Life == 300), $"partners: {string.Join(", ", B.LabPartners)}");
				Check(BattleSystem.PartyToughness == 1.5f, $"toughness {BattleSystem.PartyToughness}");
				NPC zombie = B.LabTarget.Npc;
				zombie.lifeMax = zombie.life = 100000;
				yield return Menu();

				// Healthy, and an ACT: the Nurse and the Arms Dealer have nothing to do
				int life = zombie.life;
				yield return ActOnce(0);
				var seen = new List<string>();
				yield return ReadUntil(seen, Phase.EnemyIntro, Phase.EnemyTurn);
				Check(zombie.life == life, "someone shot the zombie on an ACT turn");
				Check(!seen.Any(l => l.Contains("patched") || l.Contains("shot")), "a partner acted with nothing to do: " + string.Join(" | ", seen));

				// Hurt, and a FIGHT: a heal and a shot
				yield return Menu();
				P.statLife = 200;
				B.SetBattleLife(200);
				yield return FightOnce();
				yield return Until(() => B.LabPhase != Phase.FightResult, "the end of the FIGHT", skipText: false);
				seen.Clear();
				yield return ReadUntil(seen, Phase.EnemyIntro, Phase.EnemyTurn);
				string said = string.Join(" | ", seen.Select(l => l.Replace("\n", " ")));
				Log($"  hurt and fighting: {said}; HP {P.statLife}");
				Check(said.Contains("patched up Lab"), "the Nurse didn't heal the player");
				Check(said.Contains("took a shot"), "the Arms Dealer didn't shoot");
				Check(P.statLife == 275, $"HP is {P.statLife}, expected 200 + 15% of 500");

				// The next turn the Nurse is still getting ready
				yield return Menu();
				P.statLife = 200;
				B.SetBattleLife(200);
				yield return ActOnce(0);
				seen.Clear();
				yield return ReadUntil(seen, Phase.EnemyIntro, Phase.EnemyTurn);
				Check(!seen.Any(l => l.Contains("patched")), "the Nurse healed two turns in a row");

				// A damage spell is in the ACT list but counts as attacking
				yield return Menu();
				P.GetModPlayer<MercyPlayer>().TP = 100f;
				yield return ActOnce(B.LabTarget.Acts(B).Count);
				yield return Until(() => B.LabPhase == Phase.Spell, "the spell", skipText: false);
				seen.Clear();
				yield return ReadUntil(seen, Phase.EnemyIntro, Phase.EnemyTurn);
				Check(seen.Any(l => l.Contains("took a shot")), "the Arms Dealer didn't shoot after a damage spell");
				P.GetModPlayer<MercyPlayer>().TP = 0f;
				yield return Menu();
				zombie.active = false;
				yield return WaitForEnd();
				Check(B.LabPartners.Count == 0, "partners left over after the battle");
			}
			finally
			{
				SetParty();
			}
		}

		private IEnumerable PartyDown()
		{
			try
			{
				SetParty(NPCID.Dryad);
				yield return StartWith(NPCID.Zombie);
				NPC zombie = B.LabTarget.Npc;
				zombie.lifeMax = zombie.life = 100000;
				yield return Menu();
				yield return Choose(4);
				yield return Until(() => B.LabPhase == Phase.EnemyTurn, "the enemy turn");
				B.LabAimAt(0);
				int hp = P.statLife;
				B.LabHitSoul();
				Log($"  a hit on the Dryad: {B.LabPartners[0].Life}/{B.LabPartners[0].MaxLife}, player {P.statLife}/{hp}");
				Check(B.LabPartners[0].Life < B.LabPartners[0].MaxLife && P.statLife == hp, "the hit didn't go to the Dryad alone");
				B.LabSetPartnerLife(0, 1);
				B.LabHitSoul();
				Check(B.LabPartners[0].Life == -150, $"DOWN at {B.LabPartners[0].Life}, expected -150");
				Check(B.LabPartnerTarget == -1, "the enemies still aim at someone who is DOWN");
				B.LabHitSoul();
				Check(P.statLife < hp, "with the Dryad DOWN the hit didn't go to the player");

				int turns = 0;
				while (true)
				{
					yield return Menu();
					turns++;
					if (B.LabPartners[0].Life > 0)
						break;
					Check(turns < 8, "the Dryad never got back up");
					Heal();
					float mercy = B.LabTarget.Mercy;
					yield return Choose(4);
					yield return Until(() => B.LabPhase == Phase.EnemyTurn, "the enemy turn");
					Check(B.LabTarget.Mercy == mercy, "the Dryad acted while DOWN");
					Check(B.LabPartnerTarget == -1, "the enemies aimed at the Dryad while DOWN");
				}
				Log($"  back up at the start of turn {turns} after going DOWN, with {B.LabPartners[0].Life} HP");
				Check(turns is >= 3 and <= 5, $"back up after {turns} turns");
				float before = B.LabTarget.Mercy;
				yield return Choose(4);
				yield return Until(() => B.LabPhase is Phase.EnemyIntro or Phase.EnemyTurn, "the enemy turn");
				Log($"  the Dryad's MERCY: {before:0} -> {B.LabTarget.Mercy:0}");
				Check(B.LabTarget.Mercy > before, "the Dryad didn't raise MERCY once back up");
				zombie.active = false;
				yield return WaitForEnd();
			}
			finally
			{
				SetParty();
			}
		}

		/// <summary>The Arms Dealer lands the last hit: YOU WON, and the battle closes.</summary>
		private IEnumerable PartyDealerKill()
		{
			try
			{
				SetParty(NPCID.ArmsDealer);
				yield return StartWith(NPCID.Zombie, NPCID.Zombie);
				yield return Menu();
				foreach (var e in Living())
				{
					e.Npc.lifeMax = 100000;
					e.Npc.life = 100000;
				}
				yield return FightOnce();
				foreach (var e in Living())
					e.Npc.life = 1;
				yield return Until(() => B.LabPhase != Phase.FightResult, "the end of the FIGHT", skipText: false);
				Check(Living().Count == 1, $"{Living().Count} left after the Arms Dealer's shot, expected 1");
				yield return Menu();
				Living()[0].Npc.life = 100000;
				yield return FightOnce();
				Living()[0].Npc.life = 1;
				var seen = new List<string>();
				yield return Until(() => B.LabPhase != Phase.FightResult, "the end of the FIGHT", skipText: false);
				yield return ReadUntil(seen, Phase.Outro, Phase.EnemyIntro, Phase.EnemyTurn, Phase.None);
				Log("  " + string.Join(" | ", seen.Select(l => l.Replace("\n", " "))));
				Check(seen.Any(l => l.Contains("YOU WON")), "no YOU WON after the Arms Dealer's last hit");
				yield return WaitForEnd();
			}
			finally
			{
				SetParty();
			}
		}

		/// <summary>A boss with parts: the Arms Dealer can break one, and a boss's bullets hurt a partner properly.</summary>
		private IEnumerable PartyBoss()
		{
			try
			{
				SetParty(NPCID.ArmsDealer, NPCID.Dryad);
				yield return StartWith(NPCID.SkeletronHead);
				yield return Menu();
				var boss = B.LabTarget;
				int parts = boss.TargetParts().Count;
				float before = boss.Mercy;
				yield return ActOnce(0);
				yield return Until(() => B.LabPhase == Phase.EnemyTurn, "the enemy turn");
				Log($"  the Dryad on a boss: MERCY {before:0.0} -> {boss.Mercy:0.0}");
				Check(boss.Mercy > before && boss.Mercy < before + 3f, "the Dryad's boss MERCY is off");
				B.LabAimAt(0);
				int full = B.LabPartners[0].Life;
				B.LabHitSoul();
				int taken = full - B.LabPartners[0].Life;
				Log($"  a boss bullet on the Arms Dealer: {taken} of {full}");
				Check(taken > 0 && taken < full, "the boss bullet did nothing, or downed a partner from full");

				// His shot breaks a hand
				B.LabAimAt(-1);
				yield return Menu();
				B.LabSetPartnerLife(0, full);
				NPC hand = boss.TargetParts().First(n => n.type == NPCID.SkeletronHand);
				foreach (NPC n in boss.TargetParts())
					n.lifeMax = n.life = 1000000;
				yield return Choose(0);
				yield return Until(() => B.LabPhase == Phase.WeaponSelect, "the weapon list", skipText: false);
				yield return Press(Keys.Z);
				yield return Until(() => B.LabPhase == Phase.EnemySelect, "the parts", skipText: false);
				int row = boss.TargetParts().IndexOf(hand);
				while (B.LabListIndex != row)
					yield return Press(Keys.Down);
				yield return Press(Keys.Z);
				yield return Until(() => B.LabPhase == Phase.FightBar, "the FIGHT bar", skipText: false);
				while (B.LabPhase == Phase.FightBar)
					yield return Press(Keys.Z);
				hand.life = 1;
				yield return Until(() => B.LabPhase == Phase.EnemyTurn, "the enemy turn");
				Log($"  parts {parts} -> {boss.TargetParts().Count} after his shot");
				Check(boss.TargetParts().Count == parts - 1 && boss.Alive, "his shot didn't break the hand");
				foreach (NPC m in boss.Members().ToList())
					m.active = false;
				yield return WaitForEnd();
			}
			finally
			{
				SetParty();
			}
		}

		/// <summary>The same slime spared and the same zombie fought, alone and with each party: turns shouldn't drop.</summary>
		private IEnumerable PartyBalance()
		{
			try
			{
				var parties = new (string Name, int[] Types)[]
				{
					("alone", new int[0]),
					("Nurse", new int[] { NPCID.Nurse }),
					("Arms Dealer", new int[] { NPCID.ArmsDealer }),
					("Dryad", new int[] { NPCID.Dryad }),
					("Nurse + Dryad", new int[] { NPCID.Nurse, NPCID.Dryad }),
					("Dealer + Dryad", new int[] { NPCID.ArmsDealer, NPCID.Dryad }),
				};
				int soloSpare = 0;
				float soloFight = 0f;
				foreach (var (name, types) in parties)
				{
					SetParty(types);
					yield return StartWith(NPCID.BlueSlime);
					NPC slime = B.LabTarget.Npc;
					var acts = B.LabTarget.Acts(B).Select((a, i) => (a.Name, a.TPCost, i)).Where(a => a.TPCost <= 0f && a.Name != "Check").ToList();
					int turns = 0;
					while (B.LabTarget.Mercy < 100f)
					{
						yield return Menu();
						Check(turns < 15, "never spareable");
						// The same party every turn: nobody DOWN for this measure
						yield return ActOnce(acts[turns % acts.Count].i);
						turns++;
						yield return Until(() => B.LabPhase is Phase.EnemyIntro or Phase.EnemyTurn, "the enemy turn");
					}
					slime.active = false;
					yield return WaitForEnd();

					// FIGHT: perfect-turn damage of the whole party against a tough zombie, one turn
					yield return StartWith(NPCID.Zombie);
					NPC zombie = B.LabTarget.Npc;
					zombie.lifeMax = zombie.life = 100000;
					zombie.defense = 0;
					yield return Menu();
					float hero = B.Weapons().Max(w => w.ShotDamage * w.Bolts) * BattleSystem.HitScale(B.LabTarget);
					// (The hits of a mashed bar vary: count the dealer's own from the text's number)
					yield return FightOnce();
					var seen = new List<string>();
					yield return Until(() => B.LabPhase != Phase.FightResult, "the end of the FIGHT", skipText: false);
					yield return ReadUntil(seen, Phase.EnemyIntro, Phase.EnemyTurn);
					var shot = System.Text.RegularExpressions.Regex.Match(string.Join(" ", seen), @"(\d+) damage");
					float total = hero + (shot.Success ? int.Parse(shot.Groups[1].Value) : 0);
					zombie.active = false;
					yield return WaitForEnd();
					if (types.Length == 0)
						(soloSpare, soloFight) = (turns, total);
					Log($"  {name}: spareable after {turns} ACT turns, {total:0} damage a perfect turn");
					Check(turns >= soloSpare, $"{name} spares faster than alone ({turns} < {soloSpare})");
					Check(total <= soloFight * 1.1f, $"{name} out-damages a solo player ({total:0} > {soloFight:0})");
				}
			}
			finally
			{
				SetParty();
			}
		}
	}
}
