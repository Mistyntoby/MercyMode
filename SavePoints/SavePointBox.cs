using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using MercyMode.DarkWorld;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace MercyMode.SavePoints
{
	/// <summary>
	/// A SAVE point's text, in Deltarune's text box along the bottom of the screen, one "* " line at a time. The world is
	/// still running, so unlike the game's box it never holds the player: pages turn by themselves (or on another right
	/// click), and it's gone as soon as they walk off, get hurt or a battle opens.
	/// </summary>
	public class SavePointBox : ModSystem
	{
		/// <summary>How long a finished page stays, and how far the player can go from the star (pixels).</summary>
		public const int HoldTicks = 110;
		public const float Reach = 12 * 16f;

		private static string[] pages = Array.Empty<string>();
		private static int page, shown, age, held;
		private static Vector2 star;
		private static bool saved;

		public static bool Open => page < pages.Length;
		/// <summary>The page on screen, wrapped, or "".</summary>
		public static string Text => Open ? pages[page] : "";

		/// <param name="text">One page per line of text.</param>
		/// <param name="at">The star.</param>
		/// <param name="spawnSet">The last page says the spawn was set: it gets the game's save sound.</param>
		public static void Show(string text, Vector2 at, bool spawnSet)
		{
			pages = Pages(text);
			star = at;
			saved = spawnSet;
			page = 0;
			StartPage();
		}

		public static string[] Pages(string text)
		{
			string[] lines = text.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < lines.Length; i++)
				lines[i] = DrDraw.WrapColumns(lines[i], DrDraw.WriterColumns);
			return lines;
		}

		public static void Close() => pages = Array.Empty<string>();

		/// <summary>Finishes the page being typed, or turns it.</summary>
		public static void Advance()
		{
			if (!Open)
				return;
			if (shown < Text.Length)
			{
				shown = Text.Length;
				return;
			}
			page++;
			StartPage();
		}

		private static void StartPage()
		{
			shown = age = held = 0;
			if (saved && Open && page == pages.Length - 1)
				DarkFountain.Sound("save", SoundID.Item29, Main.LocalPlayer.Center);
		}

		public override void OnWorldUnload() => Close();

		public override void PostUpdateEverything()
		{
			if (!Open)
				return;
			Player p = Main.LocalPlayer;
			if (p.dead || BattleSystem.Active || DarkFountain.Active || DarkWorldSystem.Active || Vector2.Distance(p.Center, star) > Reach)
			{
				Close();
				return;
			}
			age++;
			if (shown < Text.Length)
			{
				// Deltarune's writer: a letter a frame, 30 a second
				if (age % 2 == 0)
				{
					if (DrDraw.WriterSounds(Text[shown]))
						DarkFountain.Sound("text", SoundID.MenuTick, p.Center);
					shown++;
				}
			}
			else if (++held >= HoldTicks)
				Advance();
		}

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
		{
			if (!Open)
				return;
			// Under the inventory and the cursor
			int index = layers.FindIndex(l => l.Name == "Vanilla: Inventory");
			if (index < 0)
				return;
			layers.Insert(index, new LegacyGameInterfaceLayer("MercyMode: SAVE Point Text", () =>
			{
				Draw(Main.spriteBatch);
				return true;
			}, InterfaceScaleType.None));
		}

		private static void Draw(SpriteBatch sb)
		{
			if (!Open)
				return;
			// The game's 640x480 screen along the bottom of ours, at a whole scale (2 at 1080p) so the letters stay crisp
			float scale = Math.Max(1f, (float)Math.Floor(Main.screenHeight / 540f));
			Matrix m = Matrix.CreateScale(scale, scale, 1f)
				* Matrix.CreateTranslation((float)Math.Round((Main.screenWidth - 640f * scale) / 2f), Main.screenHeight - 480f * scale, 0f);
			SpriteBatch oldSb = DrDraw.Sb;
			Matrix oldT = DrDraw.Transform;
			DrDraw.Sb = sb;
			DrDraw.Transform = m;
			sb.End();
			sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, m);
			try
			{
				DrDraw.DarkBox(24f, 312f, 616f, 478f, age / 20);
				DrDraw.Write(Text, shown, 58f, 340f, Color.White, DrDraw.WriterH, DrDraw.DarkWriterV);
			}
			finally
			{
				DrDraw.Sb = oldSb;
				DrDraw.Transform = oldT;
				sb.End();
				sb.Begin(SpriteSortMode.Deferred, null, null, null, null, null, Matrix.Identity);
			}
		}
	}

	/// <summary>Getting hurt closes the text: it covers part of a screen the player needs.</summary>
	public class SavePointPlayer : ModPlayer
	{
		public override void OnHurt(Player.HurtInfo info)
		{
			if (Player.whoAmI == Main.myPlayer)
				SavePointBox.Close();
		}
	}
}
