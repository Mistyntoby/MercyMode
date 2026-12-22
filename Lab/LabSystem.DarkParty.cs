using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MercyMode.Battle;
using MercyMode.DarkWorld;
using Terraria.ID;
using Phase = MercyMode.Battle.BattleSystem.Phase;

namespace MercyMode.Lab
{
	/// <summary>The town NPC party and the TP spells in a battle over a Dark World room.</summary>
	public partial class LabSystem
	{
		/// <summary>Into the field, and a battle with the first two enemies there.</summary>
		private IEnumerable DarkPair()
		{
			yield return IntoField();
			var pair = DarkFoes.In(DarkWorldSystem.Map);
			for (int i = 0; i < 60 * 30 && !BattleSystem.Active; i++)
			{
				pair[0].Pos = DarkWorldSystem.Pos + new Vector2(System.Math.Max(4f, 60f - i), 0f);
				pair[1].Pos = pair[0].Pos + new Vector2(24f, 0f);
				yield return null;
			}
			Check(BattleSystem.Active && B.LabEnemies.Count == 2, $"expected a battle with 2, got {B.LabEnemies.Count}");
			yield return Menu();
		}

		/// <summary>Casts the weapon's spell on the first enemy, and returns everything said until the enemies' turn.</summary>
		private IEnumerable CastSpell(List<string> said)
		{
			Heal();
			Tp.TP = 100f;
			said.Clear();
			yield return HighlightSpell(0);
			yield return Press(Keys.Z);
			yield return ReadUntil(said, Phase.EnemyTalk, Phase.EnemyIntro, Phase.EnemyTurn, Phase.Outro, Phase.None);
		}

		private IEnumerable DarkPartyRun()
		{
			var said = new List<string>();
			string Said() => string.Join(" | ", said).Replace("\n", " ");
			try
			{
				SetParty(NPCID.ArmsDealer, NPCID.Dryad);
				foreach (var (spell, items) in new (Spell, int[])[]
				{
					(Spell.BigShot, new int[] { ItemID.WoodenBow, ItemID.WoodenArrow }),
					(Spell.IceShock, new int[] { ItemID.WaterBolt }),
					(Spell.RudeBuster, new int[] { ItemID.CopperBroadsword }),
				})
				{
					Carry(items);
					yield return DarkPair();
					Check(B.LabPartners.Count == 2, $"{B.LabPartners.Count} partners came along");
					Check(B.CurrentSpell() == spell, $"the spell is {B.CurrentSpell()}, not {spell}");
					var foes = Living();
					foreach (var f in foes)
						f.Npc.lifeMax = f.Npc.life = 100000;
					yield return CastSpell(said);
					Log($"    {spell}: {Said()}; hurt by {string.Join(", ", foes.Select(f => 100000 - f.Npc.life))}");
					Check(foes[0].Npc.life < 100000, $"{spell} didn't hurt its target");
					Check(foes[1].Npc.life < 100000 == (spell == Spell.BigShot), $"{spell} on the other one: {100000 - foes[1].Npc.life}");
					Check(Said().Contains("took a shot"), "the Arms Dealer didn't shoot along");

					// A partner takes the hit, not the player
					yield return Until(() => B.LabPhase == Phase.EnemyTurn, "the enemies' turn");
					B.LabAimAt(0);
					int life = P.statLife, partner = B.LabPartners[0].Life;
					B.LabHitSoul();
					Check(B.LabPartners[0].Life < partner && P.statLife == life, "the partner should have taken the hit");

					// The Dryad on a DEFEND, then the same spell ends it
					yield return Menu();
					float mercy = foes[0].Mercy;
					yield return Choose(4);
					yield return Until(() => B.LabPhase is Phase.EnemyIntro or Phase.EnemyTurn, "the enemies' turn");
					Check(foes[0].Mercy > mercy, "the Dryad didn't raise MERCY");
					foreach (var f in foes)
						f.Npc.life = 1;
					for (int i = 0; i < 4 && BattleSystem.Active; i++)
					{
						yield return Menu();
						if (!BattleSystem.Active || Living().Count == 0)
							break;
						yield return CastSpell(said);
					}
					yield return WaitForEnd();
					yield return Wait(3);
					Check(DarkWorldSystem.Active, "the battle threw the player out of the Dark World");
					Check(DarkFoes.In(DarkWorldSystem.Map).Count == 1, $"both should be gone, and the third still there ({DarkFoes.In(DarkWorldSystem.Map).Count})");
					DarkFountain.Reset();
				}

				// Team ACT, for both
				SetParty();
				Carry(ItemID.BlandWhip, ItemID.ImpStaff);
				yield return DarkPair();
				var both = Living();
				yield return CastSpell(said);
				Log($"    Team ACT: {Said()}; MERCY {string.Join(", ", both.Select(f => f.Mercy))}");
				Check(both.All(f => f.Mercy >= 50f), "Team ACT should raise MERCY for both");
				CarryUsual();
				yield return Menu();
				while (BattleSystem.Active && Living().Count > 0)
				{
					yield return FightAndKill(0);
					yield return Until(() => B.LabPhase is Phase.Menu or Phase.None, "the next turn", 60 * 60);
				}
			}
			finally
			{
				SetParty();
				CarryUsual();
				DarkFountain.Reset();
				DarkFoes.Off = true;
			}
			yield return Wait(5);
		}
	}
}
