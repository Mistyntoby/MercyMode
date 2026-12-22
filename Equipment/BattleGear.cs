using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace MercyMode.Equipment
{
	/// <summary>
	/// Deltarune equipment: accessories that only do something in a battle. They only go in the two battle slots
	/// (<see cref="BattleGearSlot"/>), so they never compete with a normal accessory, and can't be reforged (two extra
	/// slots of Warding would be a buff to the whole game, not to battles).
	/// </summary>
	public abstract class BattleGear : ModItem
	{
		/// <summary>Turns this piece's effect on (called every tick it's worn).</summary>
		protected abstract void Wear(BattleGearPlayer gear);

		public override void SetDefaults()
		{
			Item.width = 28;
			Item.height = 28;
			Item.accessory = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.sellPrice(silver: 50);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) => Wear(player.GetModPlayer<BattleGearPlayer>());

		public override bool CanEquipAccessory(Player player, int slot, bool modded)
			=> modded && LoaderManager.Get<AccessorySlotLoader>().Get(slot, player) is BattleGearSlot;

		public override bool? PrefixChance(int pre, UnifiedRandom rand) => false;
	}

	/// <summary>Bullets count as grazed from further away (Deltarune's GrazeArea: 20% wider and taller).</summary>
	public class PinkRibbon : BattleGear
	{
		protected override void Wear(BattleGearPlayer gear) => gear.PinkRibbon = true;

		public override void AddRecipes() => CreateRecipe()
			.AddIngredient(ItemID.Silk, 5)
			.AddIngredient(ItemID.PinkPricklyPear)
			.AddTile(TileID.Loom)
			.Register();
	}

	/// <summary>Each graze gives more TP.</summary>
	public class TensionBow : BattleGear
	{
		protected override void Wear(BattleGearPlayer gear) => gear.TensionBow = true;

		public override void AddRecipes() => CreateRecipe()
			.AddIngredient(ItemID.Silk, 5)
			.AddIngredient(ItemID.FallenStar, 5)
			.AddTile(TileID.Loom)
			.Register();
	}

	/// <summary>More money from a battle won.</summary>
	public class Dealmaker : BattleGear
	{
		protected override void Wear(BattleGearPlayer gear) => gear.Dealmaker = true;

		public override void AddRecipes()
		{
			foreach (int bar in new int[] { ItemID.GoldBar, ItemID.PlatinumBar })
				CreateRecipe()
					.AddIngredient(bar, 5)
					.AddIngredient(ItemID.Lens, 2)
					.AddIngredient(ItemID.Amethyst, 3)
					.AddIngredient(ItemID.Topaz, 3)
					.AddTile(TileID.Anvils)
					.Register();
		}
	}

	/// <summary>DEFEND also heals.</summary>
	public class GreenApron : BattleGear
	{
		protected override void Wear(BattleGearPlayer gear) => gear.GreenApron = true;

		public override void AddRecipes() => CreateRecipe()
			.AddIngredient(ItemID.Silk, 8)
			.AddIngredient(ItemID.Emerald, 3)
			.AddIngredient(ItemID.LifeCrystal)
			.AddTile(TileID.Loom)
			.Register();
	}
}
