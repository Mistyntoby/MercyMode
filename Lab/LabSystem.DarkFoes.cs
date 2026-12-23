using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MercyMode.Battle;
using MercyMode.Battle.Encounters;
using MercyMode.DarkWorld;
using Terraria;
using Terraria.DataStructures;

namespace MercyMode.Lab
{
	/// <summary>The Dark World's enemies: noticing, chasing, the battle over the room, and what's left of it after.</summary>
	public partial class LabSystem
	{
		private IEnumerable IntoField()
		{
			yield return Until(() => !BattleSystem.Active, "no battle", 60 * 10);
			ClearEnemies();
			DarkFountain.Reset();
			DarkFoes.Off = false;
			Heal();
			DarkPlace place = TextMap.Original();
			DarkMap field = place.Rooms["field"];
			field.Start = field.Arrivals["1"];
			DarkWorldSystem.NextPlace = new DarkPlace("field", place.Rooms.Values);
			string why = DarkFountain.EnterDirectly(P);
			Check(why == null, $"couldn't enter ({why})");
			yield return Until(() => !DarkFall.Active, "landing", 60 * 20);
			yield return Wait(15);
			yield return Press(Keys.X);
			yield return Press(Keys.Z);
		}

		/// <summary>The video's script, in the original rooms: it has to get through its battles by the keys alone.</summary>
		private IEnumerable DarkTourRun()
		{
			DarkWorldSystem.NextPlace = TextMap.Original();
			foreach (object o in DarkTour.Play(s => Log("    " + s)))
			{
				yield return o;
				BattleSystem.OldScriptKeys.Clear();
				BattleSystem.OldScriptKeys.UnionWith(BattleSystem.ScriptKeys);
			}
			Check(DarkTour.Fought.SequenceEqual(new[] { 1, 2 }), $"battles: {string.Join(", ", DarkTour.Fought)}");
			Check(DarkFoes.In(DarkWorldSystem.Map).Count == 0, "someone's left");
			DarkFountain.Reset();
		}

		/// <summary>Text up, all of it, and then Z (and Left or Right first, for a choice).</summary>
		private IEnumerable Answer(Keys? first = null)
		{
			Check(DarkWorldSystem.Text.Split('\n').Length <= (DarkTalk.Asking ? 2 : 3), $"too long for the box: {DarkWorldSystem.Text}");
			yield return Press(Keys.X);
			yield return Wait(2);
			if (first is Keys k)
				yield return Press(k);
			yield return Press(Keys.Z);
			yield return Wait(2);
		}

		private static int Has(int type) => P.inventory.Where(i => !i.IsAir && i.type == type).Sum(i => i.stack)
			+ Main.item.Where(i => i.active && i.type == type).Sum(i => i.stack);

		/// <summary>The things in the rooms: a chest once, the vending machine, a sign, the star and people.</summary>
		private IEnumerable DarkThings()
		{
			yield return IntoField();
			DarkFoes.Off = true;
			DarkMap map = DarkWorldSystem.Map;
			DarkThing Thing(ThingKind kind, string text = "", string more = "") => new(kind, new RectangleF(10f, 10f, 20f, 20f), text, more);
			foreach (DarkMap m in DarkWorldSystem.Place.Rooms.Values)
				foreach (DarkThing t in m.Things)
				{
					Check(DarkRoute.Beside(m, t) != null, $"{m.Name}: nobody can get to the {t.Kind} at {t.Box.X},{t.Box.Y}");
					Log($"    {m.Name}: {t.Kind} can be used");
				}
			Check(DarkBits.Count > 0 && DarkBits.OnFloor, "a skitter in a wall");
			for (int i = 0; i < 1200; i++)
				DarkBits.Update(map, DarkWorldSystem.Pos + new Vector2(i / 4 % 90, 0f));
			Check(DarkBits.OnFloor, "a skitter ran into a wall");
			P.GetModPlayer<DarkChests>().Opened.Clear();
			int bands = Has(Terraria.ID.ItemID.BandofRegeneration);
			DarkTalk.Look(map, Thing(ThingKind.Chest));
			Check(Has(Terraria.ID.ItemID.BandofRegeneration) == bands + 1, "the chest gave nothing");
			yield return Answer();
			Check(DarkWorldSystem.Text.Contains("gold"), "the rest of what was in the chest");
			yield return Answer();
			Check(DarkWorldSystem.Text == "", "the text should close");
			DarkTalk.Look(map, Thing(ThingKind.Chest));
			Check(Has(Terraria.ID.ItemID.BandofRegeneration) == bands + 1 && DarkWorldSystem.Text.Contains("empty"), "the chest gave twice");
			yield return Answer();
			var saved = new Terraria.ModLoader.IO.TagCompound();
			P.GetModPlayer<DarkChests>().SaveData(saved);
			P.GetModPlayer<DarkChests>().LoadData(new());
			P.GetModPlayer<DarkChests>().LoadData(saved);
			Check(P.GetModPlayer<DarkChests>().Opened.Count == 1, "the opened chest wasn't remembered");

			// Broke, then with money, then changing their mind
			(int item, int price) = DarkTalk.Goods;
			foreach (Item i in P.inventory)
				if (i.IsACoin)
					i.TurnToAir();
			int had = Has(item);
			DarkTalk.Look(map, Thing(ThingKind.Shop));
			yield return Answer();
			Check(DarkTalk.Asking, "the vending machine should ask");
			yield return Answer();
			Check(Has(item) == had && DarkWorldSystem.Text.Contains("afford"), $"sold something for nothing (\"{DarkWorldSystem.Text}\")");
			yield return Answer();
			P.inventory[50].SetDefaults(Terraria.ID.ItemID.GoldCoin);
			DarkTalk.Look(map, Thing(ThingKind.Shop));
			yield return Answer();
			yield return Answer(Keys.Right);
			Check(Has(item) == had && DarkWorldSystem.Text == "" && P.inventory[50].type == Terraria.ID.ItemID.GoldCoin, "said no, and it sold anyway");
			DarkTalk.Look(map, Thing(ThingKind.Shop));
			yield return Answer();
			yield return Answer();
			long left = Terraria.Utils.CoinsCount(out _, P.inventory);
			Check(Has(item) == had + 1, "paid for nothing");
			Check(left == Item.buyPrice(gold: 1) - price, $"it should cost {price}, {left} is left of a gold coin");
			yield return Answer();

			DarkTalk.Look(map, Thing(ThingKind.Sign, "* (A sign.)", "* (Small print.)"));
			yield return Answer();
			yield return Answer();
			Check(DarkWorldSystem.Text.Contains("Small print"), "reading the sign should show the rest");
			yield return Answer();
			P.statLife = 20;
			DarkTalk.Look(map, Thing(ThingKind.Star, "* (Stars.)"));
			Check(P.statLife == P.statLifeMax2, "the star should heal");
			yield return Answer();
			Check(DarkTalk.Asking, "and offer to save");
			yield return Answer(Keys.Right);
			DarkThing person = Thing(ThingKind.Look, "* Hi.", "* Hi again.");
			DarkTalk.Look(map, person);
			Check(DarkWorldSystem.Text == "* Hi.", "first time");
			yield return Answer();
			DarkTalk.Look(map, person);
			Check(DarkWorldSystem.Text == "* Hi again.", "second time");
			yield return Answer();
			DarkWorldSystem.Exit();
			yield return Until(() => DarkFountain.Phase == FountainPhase.None, "being back", 60 * 5);
		}

		/// <summary>Walks up to an enemy until the battle starts.</summary>
		private IEnumerable Bump(DarkFoe foe)
		{
			bool noticed = false;
			for (int i = 0; i < 60 * 40 && !BattleSystem.Active; i++)
			{
				noticed |= DarkFoes.In(DarkWorldSystem.Map).Any(f => f.Now == DarkFoe.Mood.Notice);
				if (i % 20 == 0 && Vector2.Distance(foe.Pos, DarkWorldSystem.Pos) > 60f)
				{
					Vector2 to = foe.Pos;
					int n = 0;
					foreach (object o in DarkRoute.WalkTo(to))
					{
						if (BattleSystem.Active || ++n > 60)
							break;
						noticed |= DarkFoes.In(DarkWorldSystem.Map).Any(f => f.Now == DarkFoe.Mood.Notice);
						yield return o;
					}
					down.Clear();
					DarkWorldSystem.ScriptKeys.Clear();
				}
				yield return null;
			}
			Check(BattleSystem.Active, $"never got to {foe.Kind}: it's at {foe.Pos} ({foe.Now}), the player at {DarkWorldSystem.Pos}");
			Log($"    {foe.Kind}: noticed {noticed}, battle with {string.Join(", ", B.LabEnemies.Select(e => $"{e.E.Name} {e.E.Life} HP {e.E.Damage} AT"))}");
			Check(noticed, "it never noticed the player");
			Check(B.LabEnemies.All(e => e.E is DarkEnemy), "the wrong kind of battle");
		}

		private IEnumerable DarkFoesRun()
		{
			yield return IntoField();
			var here = DarkFoes.In(DarkWorldSystem.Map);
			Log($"    {string.Join(", ", here.Select(f => $"{f.Kind} at {f.Pos}"))}; {DarkBits.Count} skitters");
			Check(here.Count == 3, $"expected 3 enemies in the field, there are {here.Count}");
			Check(here.All(f => Vector2.Distance(f.Pos, DarkWorldSystem.Pos) > 90f), "an enemy starts right on top of the way in");
			Check(DarkBits.Count > 0, "no skitters");

			// Every one of them: spared with the right ACTs, one battle after another
			while (DarkFoes.In(DarkWorldSystem.Map).Count > 0)
			{
				int before = DarkFoes.In(DarkWorldSystem.Map).Count;
				DarkFoe foe = DarkFoes.In(DarkWorldSystem.Map)[0];
				Heal();
				yield return Bump(foe);
				Vector2 at = DarkWorldSystem.Pos;
				int fought = B.LabEnemies.Count, turns = 0;
				bool shot = false;
				while (BattleSystem.Active)
				{
					yield return Menu();
					if (!BattleSystem.Active || Living().Count == 0)
						break;
					var target = (DarkEnemy)Living()[0];
					if (target.Mercy >= 100f)
					{
						yield return Spare(0);
						yield return Until(() => B.LabPhase is not (BattleSystem.Phase.EnemySelect or BattleSystem.Phase.Menu), "the spare", 60 * 20, skipText: false);
					}
					else
					{
						Check(++turns < 20, $"{target.Name} is still at {target.Mercy} MERCY after {turns} turns");
						string answer = target.Answer;
						Check(B.LabRawText.Contains(target.Name), $"the text doesn't say what's up with it: \"{B.LabRawText}\"");
						float was = target.Mercy;
						// A wrong ACT first, once, to see it's worth less
						List<ActOption> acts = target.Acts(B);
						ActOption act = acts.First(a => turns == 1 ? a.Name != answer && a.Name != "Check" : a.Name == answer);
						act.Run(B);
						float gained = target.Mercy - was;
						Check(turns == 1 ? gained <= DarkEnemy.WrongAct : gained > DarkEnemy.WrongAct || target.Mercy >= 100f, $"{act.Name} gave {gained} (the answer was {answer})");
						yield return Choose(4);
					}
					yield return Until(() => B.LabPhase is BattleSystem.Phase.EnemyTurn or BattleSystem.Phase.Menu or BattleSystem.Phase.None or BattleSystem.Phase.Outro, "the enemy's turn");
					while (BattleSystem.Active && B.LabPhase == BattleSystem.Phase.EnemyTurn)
					{
						shot |= B.Bullets.Count > 0;
						Heal();
						yield return null;
					}
				}
				Log($"    spared {fought} in {turns} ACTs");
				Check(shot, $"{foe.Kind} never attacked");
				yield return Wait(3);
				Check(DarkWorldSystem.Active, "the battle threw the player out of the Dark World");
				Check(DarkWorldSystem.Pos == at, $"the player moved during the battle ({at} to {DarkWorldSystem.Pos})");
				Check(DarkFoes.In(DarkWorldSystem.Map).Count == before - fought, $"{fought} spared, but {before} became {DarkFoes.In(DarkWorldSystem.Map).Count}");
				Check(!Main.npc.Any(n => n.active && n.ModNPC is DarkFoeNpc), "one of them is still in the world");
			}
			DarkWorldSystem.Exit();
			yield return Until(() => DarkFountain.Phase == FountainPhase.None, "being back", 60 * 5);

			// Every attack of each: makes bullets, and can hurt through the Dark World's own safety
			foreach (FoeKind kind in System.Enum.GetValues<FoeKind>())
			{
				yield return IntoField();
				DarkFoes.Only(DarkWorldSystem.Map, kind);
				yield return Bump(DarkFoes.In(DarkWorldSystem.Map)[0]);
				for (int turn = 0; turn < 3 && BattleSystem.Active; turn++)
				{
					Heal();
					yield return Menu();
					yield return Choose(4);
					yield return Until(() => B.LabPhase == BattleSystem.Phase.EnemyTurn, "the enemy's turn");
					string attack = B.LabAttack?.GetType().Name;
					int bullets = 0, hits = 0, life = P.statLife;
					while (B.LabPhase == BattleSystem.Phase.EnemyTurn)
					{
						bullets = System.Math.Max(bullets, B.Bullets.Count);
						if (P.statLife < life)
							hits++;
						Heal();
						life = P.statLife;
						yield return null;
					}
					Log($"    {kind} {attack}: up to {bullets} bullets, {hits} hits on a SOUL that doesn't move");
					Check(bullets > 0, $"{attack} made no bullets");
					Check(hits > 0, $"standing still beats {attack}");
				}
				// Beaten this time, with the first weapon
				while (BattleSystem.Active)
				{
					yield return Menu();
					if (!BattleSystem.Active || Living().Count == 0)
						break;
					yield return FightAndKill(0);
					yield return Until(() => B.LabPhase is BattleSystem.Phase.Menu or BattleSystem.Phase.None, "the next turn", 60 * 60);
				}
				yield return Wait(3);
				Check(DarkWorldSystem.Active && !DarkFoes.In(DarkWorldSystem.Map).Any(f => f.Kind == kind && f.Now == DarkFoe.Mood.Chase), $"{kind} should be gone after losing");
				DarkFountain.Reset();
			}

			// Losing: out of the Dark World, and nothing left behind
			yield return IntoField();
			yield return Bump(DarkFoes.In(DarkWorldSystem.Map)[0]);
			yield return Menu();
			B.SetBattleLife(1);
			P.statLife = 1;
			for (int i = 0; i < 60 * 120 && !P.dead; i++)
			{
				if (B.LabPhase == BattleSystem.Phase.Menu)
					yield return Choose(4);
				B.SetBattleLife(1);
				yield return null;
			}
			Check(P.dead, "nothing they did in two minutes hurt a SOUL that doesn't move");
			yield return Wait(5);
			Check(!DarkWorldSystem.Active && !BattleSystem.Active && !DarkFoes.Fighting, "losing should end the battle and the Dark World");
			Check(!Main.npc.Any(n => n.active && n.ModNPC is DarkFoeNpc), "the winner is still in the world");
			P.respawnTimer = 0;
			P.Spawn(PlayerSpawnContext.ReviveFromDeath);
			yield return Wait(5);

			// One close by joins in, and the text says what's up with both
			yield return IntoField();
			var pair = DarkFoes.In(DarkWorldSystem.Map);
			// (Kept beside it: left alone it would turn back for its own corner)
			for (int i = 0; i < 60 * 30 && !BattleSystem.Active; i++)
			{
				pair[0].Pos = DarkWorldSystem.Pos + new Vector2(System.Math.Max(4f, 60f - i), 0f);
				pair[1].Pos = pair[0].Pos + new Vector2(24f, 0f);
				yield return null;
			}
			Check(BattleSystem.Active, "two of them on top of the player and no battle");
			Check(B.LabEnemies.Count == 2, $"expected 2 in the battle, got {B.LabEnemies.Count}");
			Check(B.LabEnemies.All(e => B.LabRawText.Contains(e.E.Name)), $"the text should say what's up with both: \"{B.LabRawText}\"");
			yield return Menu();
			yield return FightAndKill(1);
			yield return Until(() => B.LabPhase is BattleSystem.Phase.Menu, "the next turn");
			yield return FightAndKill(0);
			yield return WaitForEnd();
			yield return Wait(3);
			Check(DarkWorldSystem.Active && DarkFoes.In(DarkWorldSystem.Map).Count == 1, "both should be gone, and the third still there");
			DarkFountain.Reset();
			DarkFoes.Off = true;
		}
	}
}
