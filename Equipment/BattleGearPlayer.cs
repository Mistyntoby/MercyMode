using System;
using Terraria.ModLoader;

namespace MercyMode.Equipment
{
	/// <summary>Which Deltarune equipment the player is wearing, and what it adds up to in a battle.</summary>
	public class BattleGearPlayer : ModPlayer
	{
		/// <summary>Pink Ribbon: Deltarune's own number.</summary>
		public const float RibbonGrazeSize = 1.2f;
		/// <summary>
		/// TensionBow. Deltarune's is +10%, but a graze there gives several times more TP than the 1 it gives here
		/// (<see cref="Battle.BattleConstants.GrazeTP"/>): 0.1 TP a bullet would never be noticed.
		/// </summary>
		public const float BowGrazeTP = 1.5f;
		/// <summary>Dealmaker: Deltarune's own number.</summary>
		public const float DealmakerShare = 0.3f;
		/// <summary>GreenApron: Deltarune's own number, a share of max HP.</summary>
		public const float ApronHeal = 0.16f;

		public bool PinkRibbon, TensionBow, Dealmaker, GreenApron;

		public override void ResetEffects() => PinkRibbon = TensionBow = Dealmaker = GreenApron = false;

		/// <summary>The side of the square around the SOUL that grazes bullets.</summary>
		public float GrazeSize => Battle.BattleConstants.GrazeSize * (PinkRibbon ? RibbonGrazeSize : 1f);

		/// <summary>TP for each bullet grazed.</summary>
		public float GrazeTP => Battle.BattleConstants.GrazeTP * (TensionBow ? BowGrazeTP : 1f);

		/// <summary>HP that DEFEND gives back.</summary>
		public int DefendHeal => GreenApron ? (int)Math.Round(Player.statLifeMax2 * ApronHeal) : 0;
	}
}
