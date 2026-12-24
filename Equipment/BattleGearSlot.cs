using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MercyMode.Equipment
{
	/// <summary>
	/// An accessory slot that only takes <see cref="BattleGear"/>. There are two, like Deltarune's two armor slots. They
	/// stay out of the way until the player has a piece, and are shared between loadouts.
	/// They have a place of their own, a fourth column left of the dyes. Under the accessories, tModLoader moves whatever
	/// doesn't fit the screen's height to a second column out on its own, which split the two up.
	/// </summary>
	public abstract class BattleGearSlot : ModAccessorySlot
	{
		public override bool DrawVanitySlot => false;
		public override bool DrawDyeSlot => false;
		public override bool HasEquipmentLoadoutSupport => false;
		public override string FunctionalTexture => "MercyMode/Equipment/BattleGearSlot";

		public override bool CanAcceptItem(Item checkItem, AccessorySlotType context)
			=> context == AccessorySlotType.FunctionalSlot && checkItem.ModItem is BattleGear;

		/// <summary>0 for the upper slot, 1 for the lower.</summary>
		protected abstract int Row { get; }

		public override Vector2? CustomLocation => PlaceFor(Row, Main.screenWidth, Main.inventoryScale,
			AccessorySlotLoader.DrawVerticalAlignment, AccessorySlotLoader.DefenseIconPosition.Y);

		/// <summary>
		/// Beside the first two accessories (the equipment page starts at <paramref name="top"/>, with three rows of armor
		/// first). The defense shield is in the same column, on the last accessory row: on a short screen the slots move up
		/// so there's always a row free above it.
		/// </summary>
		internal static Vector2 PlaceFor(int row, int screenWidth, float scale, float top, float shieldY)
		{
			float step = 56f * scale, y = top + 3f * step + 4f;
			// (No shield position yet on the very first frame)
			if (shieldY > top)
				y = Math.Min(y, shieldY - 3f * step);
			// 92 from the edge is the accessory column; vanity, dye and this one follow, 47 apart
			return new Vector2(screenWidth - 92 - 47 * 3, y + row * step);
		}

		// A slot with its own place also draws on the other equipment pages (pets, housing) unless hidden there
		public override bool IsHidden() => Main.EquipPage != 0 || !HasGear(Player);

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
		protected override int Row => 0;

		// Both slots full: right-clicking another piece swaps it in here (no slot at all was found: -1)
		public override bool ModifyDefaultSwapSlot(Item item, int accSlotToSwapTo)
			=> accSlotToSwapTo < 0 && item.ModItem is BattleGear;
	}

	public class BattleGearSlot2 : BattleGearSlot
	{
		protected override int Row => 1;
	}
}
