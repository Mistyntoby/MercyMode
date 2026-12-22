using System.Linq;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MercyMode.Equipment
{
	/// <summary>
	/// An accessory slot that only takes <see cref="BattleGear"/>. There are two, like Deltarune's two armor slots. They
	/// stay out of the way until the player has a piece, and are shared between loadouts.
	/// </summary>
	public abstract class BattleGearSlot : ModAccessorySlot
	{
		public override bool DrawVanitySlot => false;
		public override bool DrawDyeSlot => false;
		public override bool HasEquipmentLoadoutSupport => false;
		public override string FunctionalTexture => "MercyMode/Equipment/BattleGearSlot";

		public override bool CanAcceptItem(Item checkItem, AccessorySlotType context)
			=> context == AccessorySlotType.FunctionalSlot && checkItem.ModItem is BattleGear;

		public override bool IsHidden() => !HasGear(Player);

		public override void OnMouseHover(AccessorySlotType context)
		{
			if (FunctionalItem.IsAir)
				Main.hoverItemName = Language.GetTextValue("Mods.MercyMode.BattleGear.SlotHover");
		}

		/// <summary>Whether they wear, carry or are holding on the cursor any battle equipment.</summary>
		private static bool HasGear(Player player)
			=> Main.mouseItem.ModItem is BattleGear
				|| Worn<BattleGearSlot1>().ModItem is BattleGear || Worn<BattleGearSlot2>().ModItem is BattleGear
				|| player.inventory.Any(i => i.ModItem is BattleGear);

		private static Item Worn<T>() where T : BattleGearSlot => ModContent.GetInstance<T>().FunctionalItem;
	}

	public class BattleGearSlot1 : BattleGearSlot
	{
		// Both slots full: right-clicking another piece swaps it in here (no slot at all was found: -1)
		public override bool ModifyDefaultSwapSlot(Item item, int accSlotToSwapTo)
			=> accSlotToSwapTo < 0 && item.ModItem is BattleGear;
	}

	public class BattleGearSlot2 : BattleGearSlot
	{
	}
}
