using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MercyMode.DarkWorld;
using Terraria;

namespace MercyMode.Battle
{
	/// <summary>Battles with the Dark World's own enemies, over the room they were met in.</summary>
	public partial class BattleSystem
	{
		/// <summary>Starts one (singleplayer only; the caller made the NPCs). False if it can't.</summary>
		internal static bool StartDark(List<NPC> foes)
		{
			if (Active || !DarkWorldSystem.Active || !MercyMode.IsSingleplayer || foes.Count == 0 || Main.LocalPlayer.dead)
				return false;
			Instance.Start(foes[0], "touch", foes);
			return true;
		}

		/// <summary>The glide starts and ends where they stand in the room, not where the player's body is in the world.</summary>
		private void CaptureDarkPositions()
		{
			if (!DarkWorldSystem.Active)
				return;
			ComputeScreenTransform();
			Vector2 There(Vector2 screen) => new((screen.X - drOx) / drScale, (screen.Y - drOy) / drScale);
			heroWorldScreen = There(DarkWorldSystem.OnScreen(DarkWorldSystem.Feet));
			heroWorldScale = DarkWorldSystem.HeroScale * DarkWorldSystem.Zoom / drScale;
			foreach (BattleEnemy en in enemies)
				if (DarkFoes.Standing(en.E.Npc) is Vector2 at)
				{
					en.WorldScreen = There(DarkWorldSystem.OnScreen(at));
					en.WorldScale = DarkFoe.Scale * DarkWorldSystem.Zoom / drScale;
					en.WorldRotation = 0f;
				}
		}
	}
}
