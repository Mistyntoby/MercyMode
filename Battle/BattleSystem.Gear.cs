using Microsoft.Xna.Framework;
using MercyMode.Equipment;
using Terraria;
using Terraria.ID;

namespace MercyMode.Battle
{
	/// <summary>What Deltarune equipment does during a battle (its numbers are in <see cref="BattleGearPlayer"/>).</summary>
	public partial class BattleSystem
	{
		/// <summary>GreenApron: DEFEND gives back some HP.</summary>
		private void DefendHeal()
		{
			int amount = Player.GetModPlayer<BattleGearPlayer>().DefendHeal;
			if (amount <= 0 || downed || Player.statLife >= Player.statLifeMax2)
				return;
			amount = HealPlayer(amount);
			if (Main.netMode == NetmodeID.MultiplayerClient)
				NetMessage.SendData(MessageID.PlayerLifeMana, -1, -1, null, Player.whoAmI);
			PlayHealFx(amount);
		}

		/// <summary>The outline that flashes around a SOUL as it grazes, as big as that player's graze area.</summary>
		private static void DrawGrazeOutline(Player who, Vector2 at, float alpha)
		{
			float size = who.GetModPlayer<BattleGearPlayer>().GrazeSize, scale = size / BattleConstants.GrazeSize;
			if (!DrDraw.Sprite("spr_grazeappear", 0, at.X, at.Y, Color.White, scale, 0f, alpha))
				DrDraw.Outline(at.X - size / 2f, at.Y - size / 2f, size, size, Color.White * alpha, 2);
			else
				DrDraw.Sprite("spr_grazeappear", 3, at.X, at.Y, Color.White, scale, 0f, alpha - 0.2f);
		}
	}
}
