using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace MercyMode.DarkWorld
{
	/// <summary>A closed-in pocket of open tiles found by <see cref="RoomScanner"/>.</summary>
	public sealed class Room
	{
		public bool Enclosed;
		/// <summary>Why the room isn't usable (shown to the player), or "" when it is.</summary>
		public string Reason = "";
		/// <summary>Every open tile inside the room, in the order the fill reached them.</summary>
		public readonly List<Point> Tiles = new();
		public readonly HashSet<Point> Set = new();
		/// <summary>Open doors on the room's edge. They count as walls, and get shut when the darkness comes.</summary>
		public readonly List<Point> OpenDoors = new();
		/// <summary>Whether platforms had to count as walls to close the room (a floor or ceiling made of platforms).</summary>
		public bool PlatformsAsWalls;
		public Rectangle Bounds;

		public bool Contains(int x, int y) => Set.Contains(new Point(x, y));
		public int Count => Tiles.Count;

		private Dictionary<Point, List<Point>> rim;
		/// <summary>The tiles around the room, corners included, and which ways the room is from each.</summary>
		public Dictionary<Point, List<Point>> Rim
		{
			get
			{
				if (rim != null)
					return rim;
				rim = new();
				foreach (Point t in Tiles)
					for (int dx = -1; dx <= 1; dx++)
						for (int dy = -1; dy <= 1; dy++)
						{
							var n = new Point(t.X + dx, t.Y + dy);
							if (Set.Contains(n))
								continue;
							if (!rim.TryGetValue(n, out List<Point> ways))
								rim[n] = ways = new();
							ways.Add(new Point(-dx, -dy));
						}
				return rim;
			}
		}
	}

	/// <summary>
	/// Finds the room the player stands in: a flood fill over open tiles, from the player's tile, that has to stop at
	/// walls before it runs out of room. Rules:
	/// - Solid tiles are walls (closed doors and tall gates included). Actuated tiles are open.
	/// - Open doors are walls too (Terraria's housing check says the same), and get shut when the darkness comes.
	/// - Platforms: first they're open, so a shelf in the middle of the room doesn't cut it in two. If the room only
	///   closes up with platforms as walls (a platform floor over a drop, a platform door in the ceiling), the scan runs
	///   again with platforms as walls.
	/// - Background walls aren't needed: the darkness only cares about being boxed in.
	/// - Bigger than <see cref="MaxTiles"/> is "not a room" (a cave, the sky): the fill gives up there.
	/// </summary>
	public static class RoomScanner
	{
		/// <summary>About a 60x40 hall. Big enough for a real base room, small enough to stop fast in a cave.</summary>
		public const int MaxTiles = 2400;
		/// <summary>A room needs some space in it (a 1x3 gap behind a door isn't one).</summary>
		public const int MinTiles = 12;

		public static Room Scan(Point start, int maxTiles = MaxTiles)
		{
			Room room = Fill(start, maxTiles, platformsAsWalls: false);
			if (!room.Enclosed && room.Reason != NoSpaceReason)
			{
				Room strict = Fill(start, maxTiles, platformsAsWalls: true);
				// Only take it when it actually closes the room: otherwise the first answer explains the problem better
				if (strict.Enclosed)
					room = strict;
			}
			return room;
		}

		private const string NoSpaceReason = "There's no room to stand in here.";

		/// <summary>The tile the scan starts from: the player's middle, or the open tile above their feet.</summary>
		public static Point StartFor(Player p)
		{
			Point mid = p.Center.ToTileCoordinates();
			if (!IsWall(mid.X, mid.Y, true))
				return mid;
			Point feet = (p.Bottom - new Vector2(0f, 8f)).ToTileCoordinates();
			return feet;
		}

		public static bool IsPlatform(int x, int y)
		{
			if (!WorldGen.InWorld(x, y))
				return false;
			Tile t = Main.tile[x, y];
			return t.HasTile && !t.IsActuated && TileID.Sets.Platforms[t.TileType];
		}

		public static bool IsOpenDoor(int x, int y)
		{
			if (!WorldGen.InWorld(x, y))
				return false;
			Tile t = Main.tile[x, y];
			return t.HasTile && !t.IsActuated && IsOpenDoorType(t.TileType);
		}

		/// <summary>Vanilla's open door and tall gate (their CloseDoorID isn't set), and modded open doors.</summary>
		private static bool IsOpenDoorType(ushort type) =>
			type == TileID.OpenDoor || type == TileID.TallGateOpen || TileID.Sets.CloseDoorID[type] >= 0;

		/// <summary>Whether the darkness stops at this tile.</summary>
		public static bool IsWall(int x, int y, bool platformsAsWalls)
		{
			Tile t = Main.tile[x, y];
			if (!t.HasTile || t.IsActuated)
				return false;
			ushort type = t.TileType;
			if (TileID.Sets.Platforms[type])
				return platformsAsWalls;
			if (Main.tileSolid[type])
				return true;
			// Open doors and gates, and anything Terraria's housing check counts as a wall (closed tall gates)
			return IsOpenDoorType(type) || TileID.Sets.HousingWalls[type];
		}

		private static Room Fill(Point start, int maxTiles, bool platformsAsWalls)
		{
			var room = new Room { PlatformsAsWalls = platformsAsWalls };
			// Keep a margin from the world's edge: reaching it means the room is open to the outside
			if (!WorldGen.InWorld(start.X, start.Y, 2) || IsWall(start.X, start.Y, platformsAsWalls))
			{
				room.Reason = NoSpaceReason;
				return room;
			}

			var queue = new Queue<Point>();
			queue.Enqueue(start);
			room.Set.Add(start);
			var doors = new HashSet<Point>();
			int minX = start.X, maxX = start.X, minY = start.Y, maxY = start.Y;
			while (queue.Count > 0)
			{
				Point p = queue.Dequeue();
				room.Tiles.Add(p);
				minX = System.Math.Min(minX, p.X);
				maxX = System.Math.Max(maxX, p.X);
				minY = System.Math.Min(minY, p.Y);
				maxY = System.Math.Max(maxY, p.Y);
				if (room.Tiles.Count > maxTiles)
				{
					room.Reason = "This place is too big. The darkness needs a closed-in room.";
					return Finish(room, minX, minY, maxX, maxY);
				}
				for (int d = 0; d < 4; d++)
				{
					int nx = p.X + (d == 0 ? 1 : d == 1 ? -1 : 0);
					int ny = p.Y + (d == 2 ? 1 : d == 3 ? -1 : 0);
					var n = new Point(nx, ny);
					if (room.Set.Contains(n))
						continue;
					if (!WorldGen.InWorld(nx, ny, 2))
					{
						room.Reason = "The room is open to the outside.";
						return Finish(room, minX, minY, maxX, maxY);
					}
					if (IsWall(nx, ny, platformsAsWalls))
					{
						if (IsOpenDoor(nx, ny))
							doors.Add(n);
						continue;
					}
					room.Set.Add(n);
					queue.Enqueue(n);
				}
			}

			if (room.Tiles.Count < MinTiles)
			{
				room.Reason = NoSpaceReason;
				return Finish(room, minX, minY, maxX, maxY);
			}
			room.Enclosed = true;
			room.OpenDoors.AddRange(doors);
			return Finish(room, minX, minY, maxX, maxY);
		}

		private static Room Finish(Room room, int minX, int minY, int maxX, int maxY)
		{
			room.Bounds = new Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1);
			return room;
		}

		/// <summary>Shuts every open door on the room's edge (a door with someone in the doorway stays open).</summary>
		public static void CloseDoors(Room room)
		{
			foreach (Point d in room.OpenDoors)
			{
				if (!IsOpenDoor(d.X, d.Y))
					continue;
				if (Main.tile[d.X, d.Y].TileType == TileID.TallGateOpen)
					WorldGen.ShiftTallGate(d.X, d.Y, closing: true);
				else
					WorldGen.CloseDoor(d.X, d.Y);
			}
		}
	}
}
