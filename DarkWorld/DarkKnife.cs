using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// A plain little knife. It stabs like a shortsword; its real use is the Dark Fountain: jump, then right click
	/// while holding it inside a closed-in room. Original art (DarkKnife.png).
	/// </summary>
	public class DarkKnife : ModItem
	{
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
