using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace MercyMode.DarkWorld
{
	/// <summary>The kinds of Dark World a room can become. In this order when a room is exactly as much of two of them.</summary>
	public enum DarkThemeKind { None, Cyber, TV, Flower, Card }

	/// <summary>
	/// What a room's furniture says about its Dark World, like Deltarune's: the computer lab is Cyber World, the living room
	/// is TV World. Terraria has no computer, TV or board game, so these stand in for them:
	/// - Cyber World: logic gates, timers, teleporters and other machines, Martian furniture; wires help a little.
	/// - TV World: a sofa, plus something to look at or listen to (fireplace, music box, disco ball...). Neither is enough alone.
	/// - Flower Kingdom: flowers growing, potted, hanging or painted.
	/// - The card kingdom: a table with a seat on both sides, or the painting of goblins playing poker.
	/// Each find is worth points, a theme needs <see cref="Needed"/> of them, and the most points wins.
	/// </summary>
	public static class DarkThemes
	{
		public const int Needed = 6;
		/// <summary>Wires are worth a point per this many, up to <see cref="WirePoints"/>: a lamp's long wire isn't a computer lab.</summary>
		private const int WiresPerPoint = 10, WirePoints = 3;

		public static string Name(DarkThemeKind kind) => kind switch
		{
			DarkThemeKind.Cyber => "Cyber World",
			DarkThemeKind.TV => "TV World",
			DarkThemeKind.Flower => "Flower Kingdom",
			DarkThemeKind.Card => "the card kingdom",
			_ => "no special Dark World",
		};

		/// <summary>The line for landing in it.</summary>
		public static string Arrival(DarkThemeKind kind) => kind switch
		{
			DarkThemeKind.Cyber => "* (You fell into a strange, dark place.)\n* (Something hums, like a machine left on.)",
			DarkThemeKind.TV => "* (You fell into a strange, dark place.)\n* (You can almost hear an audience.)",
			DarkThemeKind.Flower => "* (You fell into a strange, dark place.)\n* (It smells like flowers.)",
			DarkThemeKind.Card => "* (You fell into a strange, dark place.)\n* (Somewhere, cards are being shuffled.)",
			_ => "* (You fell into a strange, dark place.)",
		};

		/// <summary>
		/// The rooms for a theme. Only Cyber World has its own so far, so the others go there too; without chapter 2 it's the
		/// original map.
		/// </summary>
		public static DarkPlace PlaceFor(DarkThemeKind kind) => kind switch
		{
			_ => CyberWorld.Place ?? TextMap.Original(),
		};

		/// <summary>What was found for each theme.</summary>
		public sealed class Reading
		{
			public DarkThemeKind Kind;
			private readonly Dictionary<DarkThemeKind, int> points = new();
			private readonly Dictionary<DarkThemeKind, SortedDictionary<string, int>> finds = new();

			public int Points(DarkThemeKind kind) => points.GetValueOrDefault(kind);

			internal void Add(DarkThemeKind kind, int worth, string what, int count = 1)
			{
				points[kind] = Points(kind) + worth;
				if (!finds.TryGetValue(kind, out var list))
					finds[kind] = list = new();
				list[what] = list.GetValueOrDefault(what) + count;
			}

			/// <summary>"sofa x2, fireplace", or "" when nothing pointed to it.</summary>
			public string Why(DarkThemeKind kind) =>
				finds.TryGetValue(kind, out var list) ? string.Join(", ", list.Select(f => f.Value > 1 ? $"{f.Key} x{f.Value}" : f.Key)) : "";
		}

		private static readonly Dictionary<int, int> machines = new()
		{
			[TileID.LogicGate] = 2, [TileID.LogicGateLamp] = 1, [TileID.LogicSensor] = 2, [TileID.Timers] = 2, [TileID.Teleporter] = 3,
			[TileID.PixelBox] = 1, [TileID.WireBulb] = 1, [TileID.WirePipe] = 1, [TileID.AnnouncementBox] = 2,
			[TileID.Switches] = 1, [TileID.Lever] = 1, [TileID.PressurePlates] = 1, [TileID.WeightedPressurePlate] = 1, [TileID.ProjectilePressurePad] = 1,
		};

		private static readonly HashSet<int> martian = new()
		{
			ItemID.MartianAstroClock, ItemID.MartianBathtub, ItemID.MartianBed, ItemID.MartianHoverChair, ItemID.MartianChandelier,
			ItemID.MartianChest, ItemID.MartianDresser, ItemID.MartianHolobookcase, ItemID.MartianHoverCandle, ItemID.MartianLamppost,
			ItemID.MartianLantern, ItemID.MartianPiano, ItemID.MartianSofa, ItemID.MartianTable, ItemID.MartianTableLamp,
			ItemID.MartianWorkBench, ItemID.MartianSink, ItemID.ToiletMartian,
		};

		/// <summary>The styles of <see cref="TileID.Benches"/> that are benches, not sofas.</summary>
		private static readonly HashSet<int> hardBenches = new() { 0, 21, 23 };

		/// <summary>Reads a room: everything standing or hanging in it, and what's built into its walls.</summary>
		public static Reading Read(Room room)
		{
			var r = new Reading();
			var seen = new HashSet<Point>();
			int wires = 0, sofas = 0, shows = 0;

			foreach (Point p in WithWalls(room))
			{
				Tile t = Main.tile[p.X, p.Y];
				if (t.RedWire || t.BlueWire || t.GreenWire || t.YellowWire)
					wires++;
				if (!t.HasTile)
					continue;
				int type = t.TileType;

				// Grass has no object data: one tile (or two tall), one flower
				if (type is TileID.Plants or TileID.Plants2)
				{
					if (IsFlower(t.TileFrameX / 18))
						r.Add(DarkThemeKind.Flower, 1, "flower");
					continue;
				}
				if (!Main.tileFrameImportant[type])
					continue;
				Point16 corner = TileObjectData.TopLeft(p.X, p.Y);
				Point at = corner == Point16.NegativeOne ? p : new Point(corner.X, corner.Y);
				if (!seen.Add(at))
					continue;

				if (machines.TryGetValue(type, out int worth))
				{
					r.Add(DarkThemeKind.Cyber, worth, "machine");
					continue;
				}
				int style = System.Math.Max(0, TileObjectData.GetTileStyle(t));
				int item = TileLoader.GetItemDropFromTypeAndStyle(type, style);
				if (martian.Contains(item))
					r.Add(DarkThemeKind.Cyber, 2, "Martian furniture");

				switch (type)
				{
					case TileID.Benches when !hardBenches.Contains(style):
						// The second sofa doesn't make it any more of a TV room
						r.Add(DarkThemeKind.TV, sofas++ == 0 ? 3 : 0, "sofa");
						break;
					case TileID.Fireplace:
						r.Add(DarkThemeKind.TV, 3, "fireplace");
						shows++;
						break;
					case TileID.MusicBoxes:
						r.Add(DarkThemeKind.TV, 3, "music box");
						shows++;
						break;
					case TileID.DiscoBall:
						r.Add(DarkThemeKind.TV, 3, "disco ball");
						shows++;
						break;
					case TileID.LavaLamp or TileID.PlasmaLamp:
						r.Add(DarkThemeKind.TV, 3, "novelty lamp");
						shows++;
						break;
					case TileID.Sunflower:
						r.Add(DarkThemeKind.Flower, 2, "sunflower");
						break;
					case TileID.ImmatureHerbs or TileID.MatureHerbs or TileID.BloomingHerbs:
						r.Add(DarkThemeKind.Flower, 1, "herb");
						break;
					// Style 0 is the empty pot
					case TileID.PotsSuspended when style > 0:
						r.Add(DarkThemeKind.Flower, 1, "hanging flower");
						break;
				}
				if (item is ItemID.SkyBlueFlower or ItemID.YellowMarigold)
					r.Add(DarkThemeKind.Flower, 1, "flower");
				else if (item is ItemID.Sunflowers or ItemID.Wildflowers)
					r.Add(DarkThemeKind.Flower, 2, "flower painting");
				else if (item == ItemID.GoblinsPlayingPoker)
					r.Add(DarkThemeKind.Card, Needed, "goblins playing poker");
				else if (IsKind(type, TileID.Tables) && SeatedBothSides(at))
					r.Add(DarkThemeKind.Card, Needed, "table for two");
			}

			if (wires >= WiresPerPoint)
				r.Add(DarkThemeKind.Cyber, System.Math.Min(wires / WiresPerPoint, WirePoints), "wire", wires);

			int best = 0;
			foreach (DarkThemeKind kind in System.Enum.GetValues<DarkThemeKind>())
			{
				if (r.Points(kind) < Needed || r.Points(kind) <= best || kind == DarkThemeKind.TV && (sofas == 0 || shows == 0))
					continue;
				best = r.Points(kind);
				r.Kind = kind;
			}
			return r;
		}

		/// <summary>The room's tiles, then the ring of wall tiles around them (planter boxes, timers and wires are often in it).</summary>
		internal static IEnumerable<Point> WithWalls(Room room)
		{
			foreach (Point p in room.Tiles)
				yield return p;
			var ring = new HashSet<Point>();
			foreach (Point p in room.Tiles)
				foreach (Point n in new[] { new Point(p.X + 1, p.Y), new Point(p.X - 1, p.Y), new Point(p.X, p.Y + 1), new Point(p.X, p.Y - 1) })
					if (!room.Set.Contains(n) && WorldGen.InWorld(n.X, n.Y) && ring.Add(n))
						yield return n;
		}

		private static HashSet<int> flowerStyles;

		/// <summary>Which short plants are flowers, not grass or mushrooms: the ones Terraria's wild flower seeds grow.</summary>
		private static bool IsFlower(int style)
		{
			flowerStyles ??= new HashSet<int>(ItemID.Sets.flowerPacketInfo[ItemID.FlowerPacketWild].stylesOnPurity);
			return flowerStyles.Contains(style);
		}

		/// <summary>A vanilla kind of furniture, or modded furniture that counts as it.</summary>
		private static bool IsKind(int type, int vanilla) =>
			type == vanilla || vanilla == TileID.Tables && type == TileID.Tables2 || TileLoader.GetTile(type)?.AdjTiles.Contains(vanilla) == true;

		/// <summary>A chair within a tile of both ends of the table.</summary>
		private static bool SeatedBothSides(Point table)
		{
			TileObjectData data = TileObjectData.GetTileData(Main.tile[table.X, table.Y]);
			int w = data?.Width ?? 3, floor = table.Y + (data?.Height ?? 2) - 1;
			return (Chair(table.X - 1, floor) || Chair(table.X - 2, floor)) && (Chair(table.X + w, floor) || Chair(table.X + w + 1, floor));
		}

		private static bool Chair(int x, int y) =>
			WorldGen.InWorld(x, y) && Main.tile[x, y].HasTile && IsKind(Main.tile[x, y].TileType, TileID.Chairs);
	}
}
