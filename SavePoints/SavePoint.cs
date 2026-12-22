using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using MercyMode.DarkWorld;
using MercyMode.Deltarune;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace MercyMode.SavePoints
{
	/// <summary>The SAVE point as an item: put it down anywhere there's floor.</summary>
	public class SavePoint : ModItem
	{
		public override void SetDefaults()
		{
			Item.DefaultToPlaceableTile(ModContent.TileType<SavePointTile>());
			Item.width = 32;
			Item.height = 32;
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.FallenStar, 5)
				.AddIngredient(ItemID.LifeCrystal)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	/// <summary>
	/// A placed SAVE point, 2x2. Right click: full heal (not in a boss fight or an event, <see cref="HealLock"/>), spawn set
	/// here, and a line about the place (<see cref="SavePointText"/>). Drawn as Deltarune's own star when the player has the
	/// game; SavePointTile.png is original art for everyone else.
	/// </summary>
	public class SavePointTile : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileFrameImportant[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileLavaDeath[Type] = false;
			Main.tileLighted[Type] = true;
			TileID.Sets.DisableSmartCursor[Type] = true;
			TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
			TileObjectData.newTile.LavaDeath = false;
			TileObjectData.newTile.CoordinateHeights = new[] { 16, 16 };
			TileObjectData.addTile(Type);
			AnimationFrameHeight = 36;
			DustType = DustID.YellowTorch;
			AddMapEntry(new Color(255, 230, 90), CreateMapEntryName());
		}

		public override bool HasSmartInteract(int i, int j, Terraria.GameContent.ObjectInteractions.SmartInteractScanSettings settings) => true;

		public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;

		public override void MouseOver(int i, int j)
		{
			Player p = Main.LocalPlayer;
			p.noThrow = 2;
			p.cursorItemIconEnabled = true;
			p.cursorItemIconID = ModContent.ItemType<SavePoint>();
		}

		public override bool RightClick(int i, int j)
		{
			// While its text is up, a click reads on (Z in the game) rather than starting over
			if (SavePointBox.Open)
				SavePointBox.Advance();
			else
				Use(Main.LocalPlayer, i, j);
			return true;
		}

		/// <summary>Touching the star: heal, spawn, text.</summary>
		public static void Use(Player p, int i, int j)
		{
			if (BattleSystem.Active || DarkFountain.Active || DarkWorldSystem.Active)
				return;
			Point spawn = SpawnAt(i, j);
			string locked = HealLock(p);
			string text;
			if (locked == null)
			{
				int missing = p.statLifeMax2 - p.statLife;
				if (missing > 0)
					p.Heal(missing);
				DarkFountain.Sound("heal", SoundID.Item4, p.Center);
				text = SavePointText.For(p);
			}
			else
			{
				DarkFountain.Sound("cantselect", SoundID.MenuClose, p.Center);
				text = SavePointText.Line(locked);
			}

			bool set = false;
			if (!Player.CheckSpawn(spawn.X, spawn.Y))
				text += "\n" + SavePointText.Line("Blocked");
			else if (p.SpawnX != spawn.X || p.SpawnY != spawn.Y)
			{
				p.ChangeSpawn(spawn.X, spawn.Y);
				text += "\n" + SavePointText.Line("SpawnSet");
				set = true;
			}
			SavePointBox.Show(text, new Vector2(spawn.X * 16f + 8f, spawn.Y * 16f - 16f), set);
		}

		/// <summary>Where to respawn for any tile of a star: Terraria keeps the floor tile under the feet, as with beds.</summary>
		public static Point SpawnAt(int i, int j)
		{
			Tile tile = Main.tile[i, j];
			return new Point(i - tile.TileFrameX % 36 / 18, j - tile.TileFrameY % 36 / 18 + 2);
		}

		/// <summary>
		/// Why the star won't heal right now (a key in the SavePoint texts), or null. Without this a star in the arena is an
		/// endless health bar. Counted: a boss anywhere, a lunar pillar's area, and an event the player is standing in.
		/// </summary>
		public static string HealLock(Player p)
		{
			// The Eater of Worlds' segments aren't flagged as a boss
			foreach (NPC n in Main.ActiveNPCs)
				if (n.boss || n.type is NPCID.EaterofWorldsHead or NPCID.EaterofWorldsBody or NPCID.EaterofWorldsTail)
					return "BossLock";
			if (p.ZoneTowerSolar || p.ZoneTowerVortex || p.ZoneTowerNebula || p.ZoneTowerStardust || p.ZoneOldOneArmy)
				return "EventLock";
			if (!p.ZoneOverworldHeight && !p.ZoneSkyHeight)
				return null;
			if (Main.pumpkinMoon || Main.snowMoon || Main.eclipse)
				return "EventLock";
			// An invasion marches in from the edge of the world: only once it's here (Terraria's own 3000 px)
			if (Main.invasionType > 0 && Main.invasionSize > 0 && Math.Abs(Main.invasionX * 16.0 - p.Center.X) < 3000.0)
				return "EventLock";
			return null;
		}

		// ---------------------------------------------------------------- drawing

		private static DrSprite Real => DeltaruneAssets.Sprite("spr_savepoint");

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
		{
			r = 0.8f;
			g = 0.72f;
			b = 0.3f;
		}

		public override void AnimateTile(ref int frame, ref int frameCounter)
		{
			// 6 frames a second, the game's own rate for its star
			if (++frameCounter >= 10)
			{
				frameCounter = 0;
				frame = (frame + 1) % 6;
			}
		}

		public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
		{
			if (Real == null)
				return true;
			Tile tile = Main.tile[i, j];
			if (tile.TileFrameX == 0 && tile.TileFrameY == 0 && TileDrawing.IsVisible(tile))
				Main.instance.TilesRenderer.AddSpecialLegacyPoint(i, j);
			return false;
		}

		public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
		{
			DrSprite star = Real;
			if (star == null)
				return;
			// Doubled like Terraria's own pixels (40x38: a little over the 2x2 tiles), standing on the floor
			Vector2 off = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
			var at = new Vector2(i * 16 + 16, j * 16 + 32) - Main.screenPosition + off;
			Texture2D frame = star.Frame((int)(Main.GameUpdateCount / 10));
			spriteBatch.Draw(frame, new Vector2((int)at.X, (int)at.Y), null, Color.White, 0f, new Vector2(star.Width / 2f, star.Height), 2f, SpriteEffects.None, 0f);
		}
	}

	/// <summary>Which line a SAVE point says: the place the player stands in, most particular first.</summary>
	public static class SavePointText
	{
		/// <summary>Every place with a line of its own (Localization: SavePoint).</summary>
		public static readonly string[] Places =
		{
			"Shimmer", "Temple", "Dungeon", "Underworld", "Meteor", "Graveyard", "Hive", "Mushroom", "Granite", "Marble",
			"Corruption", "Crimson", "Hallow", "UndergroundJungle", "Jungle", "UndergroundSnow", "Snow", "UndergroundDesert",
			"Desert", "Ocean", "Sky", "Cavern", "Underground", "BloodMoon", "Town", "Rain", "Night", "Forest",
		};

		public static string Line(string key) => Language.GetTextValue("Mods.MercyMode.SavePoint." + key);

		public static string For(Player p) => Line(Place(p));

		public static string Place(Player p)
		{
			bool below = p.ZoneDirtLayerHeight || p.ZoneRockLayerHeight;
			if (p.ZoneShimmer) return "Shimmer";
			if (p.ZoneLihzhardTemple) return "Temple";
			if (p.ZoneDungeon) return "Dungeon";
			if (p.ZoneUnderworldHeight) return "Underworld";
			if (p.ZoneMeteor) return "Meteor";
			if (p.ZoneGraveyard) return "Graveyard";
			if (p.ZoneHive) return "Hive";
			if (p.ZoneGlowshroom) return "Mushroom";
			if (p.ZoneGranite) return "Granite";
			if (p.ZoneMarble) return "Marble";
			if (p.ZoneCorrupt) return "Corruption";
			if (p.ZoneCrimson) return "Crimson";
			if (p.ZoneHallow) return "Hallow";
			if (p.ZoneJungle) return below ? "UndergroundJungle" : "Jungle";
			if (p.ZoneSnow) return below ? "UndergroundSnow" : "Snow";
			if (p.ZoneUndergroundDesert) return "UndergroundDesert";
			if (p.ZoneDesert) return "Desert";
			if (p.ZoneBeach) return "Ocean";
			if (p.ZoneSkyHeight) return "Sky";
			if (p.ZoneRockLayerHeight) return "Cavern";
			if (p.ZoneDirtLayerHeight) return "Underground";
			if (Main.bloodMoon) return "BloodMoon";
			if (p.townNPCs >= 3f) return "Town";
			if (Main.raining) return "Rain";
			return Main.dayTime ? "Forest" : "Night";
		}
	}

	/// <summary>
	/// Lets the player respawn at a star. Terraria only takes beds, and only inside a proper room; a SAVE point works out in
	/// the open, as long as there's space to stand. A star that's gone falls back to the world's spawn, like a broken bed.
	/// </summary>
	public class SavePointSpawn : ModSystem
	{
		public override void Load() => On_Player.CheckSpawn += CheckSpawn;

		private static bool CheckSpawn(On_Player.orig_CheckSpawn orig, int x, int y)
		{
			if (!WorldGen.InWorld(x, y, 10) || Main.tile[x, y - 1] is not { HasTile: true } tile || tile.TileType != ModContent.TileType<SavePointTile>())
				return orig(x, y);
			for (int i = x - 1; i <= x + 1; i++)
				for (int j = y - 3; j < y; j++)
				{
					Tile t = Main.tile[i, j];
					if (t.HasUnactuatedTile && Main.tileSolid[t.TileType] && !Main.tileSolidTop[t.TileType])
						return false;
				}
			return true;
		}
	}
}
