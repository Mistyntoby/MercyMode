using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// A plain little knife. It stabs like a shortsword; its real use is the Dark Fountain: jump, then press the Dark
	/// Fountain key (K by default) while holding it inside a closed-in room. Original art (DarkKnife.png).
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

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddRecipeGroup(RecipeGroupID.IronBar, 3)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
