using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Deltarune;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// A plain little knife. It stabs like a shortsword; its real use is the Dark Fountain: jump, then right click
	/// while holding it inside a closed-in room. Looks like Deltarune's own knife when the player has the game
	/// (<see cref="UseRealSprite"/>); DarkKnife.png is original art for everyone else.
	/// </summary>
	public class DarkKnife : ModItem
	{
		/// <summary>The middle of the handle, near enough the same spot in both looks.</summary>
		public static readonly Vector2 Grip = new(9f, 30f);

		private static Asset<Texture2D> realLook;

		/// <summary>
		/// Swaps the item's texture for Deltarune's knife (chapter 5's spr_stolen_knife, lying flat, handle left), turned to
		/// point up-right like Terraria's blades so the inventory, the stab and the ground all draw it. Nearest pixel, to keep
		/// it crisp. Main thread only.
		/// </summary>
		public static void UseRealSprite(DrSprite knife)
		{
			if (knife == null || Main.dedServ)
				return;
			const float scale = 0.7f; // 55 px long in the game: as long as the original art here
			int w = knife.Width, h = knife.Height;
			var from = new Color[w * h];
			knife.Frame(0).GetData(from);

			float turn = (float)Math.Sqrt(0.5);
			int size = (int)Math.Ceiling((w + h) * turn * scale) + 1;
			var to = new Color[size * size];
			for (int y = 0; y < size; y++)
			{
				for (int x = 0; x < size; x++)
				{
					float dx = (x + 0.5f - size / 2f) / scale, dy = (y + 0.5f - size / 2f) / scale;
					int u = (int)Math.Floor((dx - dy) * turn + w / 2f), v = (int)Math.Floor((dx + dy) * turn + h / 2f);
					if (u >= 0 && u < w && v >= 0 && v < h)
						to[y * size + x] = from[v * w + u];
				}
			}

			using var turned = new Texture2D(Main.graphics.GraphicsDevice, size, size);
			turned.SetData(to);
			using var png = new MemoryStream();
			turned.SaveAsPng(png, size, size);
			png.Position = 0;
			Asset<Texture2D> old = realLook;
			realLook = Main.Assets.CreateUntracked<Texture2D>(png, "MercyMode/DarkKnife.png");
			TextureAssets.Item[ModContent.ItemType<DarkKnife>()] = realLook;
			old?.Dispose();
		}

		public override void Unload()
		{
			Asset<Texture2D> look = realLook;
			realLook = null;
			if (look != null)
				Main.QueueMainThreadAction(look.Dispose);
		}

		public override void SetDefaults()
		{
			Item.width = 28;
			Item.height = 28;
			Item.useStyle = ItemUseStyleID.Thrust;
			Item.useTime = 12;
			Item.useAnimation = 12;
			Item.damage = 12;
			Item.knockBack = 3f;
			Item.DamageType = DamageClass.Melee;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = false;
			Item.useTurn = false;
			Item.rare = ItemRarityID.Purple;
			Item.value = Item.sellPrice(silver: 50);
		}

		// Right click: the Dark Fountain. No keybind, so nothing to come out unbound; Terraria already skips it when the
		// click opened a door or a chest, or landed on a menu.
		public override bool AltFunctionUse(Player player) => player.whoAmI == Main.myPlayer && !DarkFountain.Active;

		public override bool CanUseItem(Player player)
		{
			if (player.altFunctionUse != 2)
				return true;
			if (player.whoAmI == Main.myPlayer)
			{
				string why = DarkFountain.TryBegin(player);
				if (!string.IsNullOrEmpty(why))
					DarkFountain.Say(why);
			}
			// Never the ordinary stab as well
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddRecipeGroup(RecipeGroupID.IronBar, 3)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
