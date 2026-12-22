using System;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MercyMode.Battle
{
	/// <summary>
	/// Small bonuses for how a battle went, on top of the normal loot (a spared enemy already drops what a kill would):
	/// SPARE gives a short Lucky buff, a battle won without taking a hit gives extra coins, and grazing adds a little to
	/// those coins. Kept well under what the enemies drop, so battles don't beat ordinary farming.
	/// </summary>
	public partial class BattleSystem
	{
		/// <summary>The no-hit bonus, as a share of what the battle's enemies are worth in coins.</summary>
		public const float NoHitShare = 0.5f;
		/// <summary>Per bullet grazed, a share of the enemies' worth (only with the no-hit bonus), up to <see cref="GrazeShareMax"/>.</summary>
		public const float GrazeShare = 0.02f;
		public const float GrazeShareMax = 0.5f;
		/// <summary>The least a no-hit bonus pays (enemies worth nothing still give something): 10 copper.</summary>
		public const int NoHitMinimum = 10;
		/// <summary>The SPARE bonus: Terraria's Lucky buff (better loot luck), for two minutes (five for a boss).</summary>
		public const int SpareLuckTicks = 2 * 60 * 60, SpareBossLuckTicks = 5 * 60 * 60;

		private int rewardHits, rewardGrazes, rewardSpares;
		private bool rewardSparedBoss;
		/// <summary>Enemies this battle actually beat or spared (one that despawned or vanished doesn't count).</summary>
		private readonly System.Collections.Generic.HashSet<BattleEnemy> rewardBeaten = new();
		private long rewardWorth;
		private bool rewardsOn;

		/// <summary>The last battle's bonus, for the lab ("" when there was none).</summary>
		internal string LabLastReward = "";

		/// <summary>A new battle: counts start over. Test battles (the command, -test kits), duels and boulders give nothing.</summary>
		private void ResetRewards(string reason)
		{
			rewardHits = rewardGrazes = rewardSpares = 0;
			rewardSparedBoss = false;
			rewardBeaten.Clear();
			rewardWorth = enemies.Sum(e => (long)Math.Max(0f, e.E.Npc?.value ?? 0f));
			rewardsOn = reason != "command" && !testRun && duelWith < 0 && encounter is not global::MercyMode.Battle.Encounters.BoulderEncounter;
		}

		private void NoteRewardHit() => rewardHits++;

		private void NoteRewardGraze() => rewardGrazes++;

		private void NoteRewardSpare(BattleEnemy who)
		{
			rewardSpares++;
			rewardSparedBoss |= who.E.IsBoss;
			rewardBeaten.Add(who);
		}

		private void NoteRewardBeaten(BattleEnemy who) => rewardBeaten.Add(who);

		/// <summary>The battle is over (not lost): pays out if every enemy was beaten or spared.</summary>
		private void GiveRewards()
		{
			LabLastReward = "";
			// The Dealmaker pays even with the bonuses turned off in the config: wearing it is asking for it
			bool bonuses = ModContent.GetInstance<MercyConfig>()?.BattleRewards != false;
			bool dealmaker = Player.GetModPlayer<Equipment.BattleGearPlayer>().Dealmaker;
			if (!rewardsOn || Player.dead || !bonuses && !dealmaker)
				return;
			if (enemies.Count == 0 || enemies.Any(e => !rewardBeaten.Contains(e)))
				return;
			var said = new System.Collections.Generic.List<string>();
			long noHitCoins = 0;
			if (bonuses && rewardSpares > 0)
			{
				Player.AddBuff(BuffID.Lucky, rewardSparedBoss ? SpareBossLuckTicks : SpareLuckTicks);
				said.Add("LUCKY");
			}
			if (bonuses && rewardHits == 0)
			{
				float share = NoHitShare + Math.Min(GrazeShareMax, rewardGrazes * GrazeShare);
				noHitCoins = Math.Max(NoHitMinimum, (long)(rewardWorth * share));
				GiveCoins(noHitCoins);
				said.Add("NO HIT +" + CoinText(noHitCoins));
			}
			if (dealmaker)
			{
				// 30% of what the enemies drop and of the no-hit bonus
				long extra = (long)((rewardWorth + noHitCoins) * Equipment.BattleGearPlayer.DealmakerShare);
				if (extra > 0)
				{
					GiveCoins(extra);
					said.Add("DEALMAKER +" + CoinText(extra));
				}
			}
			if (said.Count == 0)
				return;
			LabLastReward = string.Join(", ", said);
			if (!Main.dedServ)
				CombatText.NewText(Player.Hitbox, MercyMode.MercyYellow, string.Join("  ", said), dramatic: noHitCoins > 0);
			Mod.Logger.Info($"Battle rewards: {LabLastReward} (grazes {rewardGrazes}, worth {rewardWorth})");
		}

		private void GiveCoins(long copper)
		{
			int[] split = Utils.CoinsSplit(copper);
			int[] types = { ItemID.CopperCoin, ItemID.SilverCoin, ItemID.GoldCoin, ItemID.PlatinumCoin };
			var source = Player.GetSource_FromThis("MercyMode:BattleReward");
			for (int i = 0; i < 4; i++)
				if (split[i] > 0)
					Player.QuickSpawnItem(source, types[i], split[i]);
		}

		/// <summary>"1g 20s 5c".</summary>
		private static string CoinText(long copper)
		{
			int[] s = Utils.CoinsSplit(copper);
			string text = (s[3] > 0 ? s[3] + "p " : "") + (s[2] > 0 ? s[2] + "g " : "") + (s[1] > 0 ? s[1] + "s " : "") + (s[0] > 0 ? s[0] + "c" : "");
			return text.Trim();
		}
	}
}
