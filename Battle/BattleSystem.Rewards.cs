using System;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MercyMode.Battle
{
	/// <summary>
	/// Small bonuses for playing a battle well, on top of the normal loot (a spared enemy already drops what a killed one
	/// would). Kept modest so battles don't beat ordinary farming:
	/// - no hit taken: half the enemies' coin value again;
	/// - grazing: 2.5% of their coin value per bullet grazed, up to 20 bullets (+50%);
	/// - sparing every enemy: Lucky (better loot luck) for 2 minutes, 5 after sparing a boss.
	/// Only for a battle won on your own screen: not a loss, a duel, a boulder, a -test run or a battle watched from
	/// the side.
	/// </summary>
	public partial class BattleSystem
	{
		private int hitsTaken, grazeCount;

		/// <summary>The last battle's rewards, as told in chat (the lab reads it).</summary>
		internal string LastReward { get; private set; }

		public const float NoHitShare = 0.5f, GrazeShare = 0.025f;
		public const int GrazeCap = 20;
		public const int LuckyTicks = 2 * 60 * 60, LuckyBossTicks = 5 * 60 * 60;

		private void ResetRewards()
		{
			hitsTaken = 0;
			grazeCount = 0;
			LastReward = null;
		}

		/// <summary>The bonus coins, in copper, for enemies worth this much.</summary>
		public static long BonusCoins(float value, bool noHit, int grazes)
		{
			float share = (noHit ? NoHitShare : 0f) + GrazeShare * Math.Clamp(grazes, 0, GrazeCap);
			return (long)Math.Round(Math.Max(0f, value) * share);
		}

		private void GiveRewards(bool lost)
		{
			if (lost || !battleOver || Player.dead || duelWith >= 0 || boulderEnc != null || testRun || spectating || enemies.Count == 0)
				return;
			if (ModContent.GetInstance<MercyConfig>()?.BattleRewards == false)
				return;
			float value = enemies.Sum(e => e.E.Npc?.value ?? 0f);
			bool noHit = hitsTaken == 0;
			long coins = BonusCoins(value, noHit, grazeCount);
			bool allSpared = enemies.All(e => e.Override is SpareAnimation);
			var parts = new System.Collections.Generic.List<string>();
			if (coins > 0)
			{
				var source = Player.GetSource_Misc("MercyMode:BattleReward");
				int[] split = Utils.CoinsSplit(coins);
				for (int i = 0; i < split.Length; i++)
					if (split[i] > 0)
						Player.QuickSpawnItem(source, ItemID.CopperCoin + i, split[i]);
				string why = noHit && grazeCount > 0 ? $"no hits, {Math.Min(grazeCount, GrazeCap)} grazes"
					: noHit ? "no hits" : $"{Math.Min(grazeCount, GrazeCap)} grazes";
				parts.Add($"+{Main.ValueToCoins(coins)} ({why})");
			}
			if (allSpared)
			{
				bool boss = enemies.Any(e => e.E.IsBoss);
				Player.AddBuff(BuffID.Lucky, boss ? LuckyBossTicks : LuckyTicks);
				parts.Add("Lucky, for showing mercy");
			}
			if (parts.Count == 0)
				return;
			LastReward = "* Battle bonus: " + string.Join(", ", parts);
			Main.NewText(LastReward, MercyMode.MercyYellow);
		}
	}
}
