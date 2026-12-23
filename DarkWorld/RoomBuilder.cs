using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// /darkworld build: a plain stone room around the player, closed enough for the Dark Fountain. It never breaks
	/// anything: solid tiles in the way become part of the walls, and if furniture, a tree or a door stands where a wall
	/// has to go it tries a smaller room, then gives up. Only the tiles it placed come out again with /darkworld unbuild.
	/// </summary>
	public static class RoomBuilder
	{
		/// <summary>Inside sizes to try, biggest first. The player stands on the floor in the middle.</summary>
		private static readonly Point[] Sizes = { new(20, 9), new(16, 9), new(12, 8), new(9, 7) };

		/// <summary>What the last rooms placed, and with which tile (cleared on entering a world).</summary>
		private static readonly Dictionary<Point, ushort> placed = new();

		public static void Forget() => placed.Clear();

		/// <summary>Builds the room. Null when it worked, otherwise why not.</summary>
		public static string Build(Player p)
		{
			if (!MercyMode.IsSingleplayer)
				return "This only works in single-player.";
			if (DarkFountain.Active || Battle.BattleSystem.Active)
				return "Something else is going on.";
			if (RoomScanner.Scan(RoomScanner.StartFor(p)).Enclosed)
				return "You're already in a closed room.";
			// The floor is the row under the feet
			int floor = (int)((p.Bottom.Y + 2f) / 16f), mid = (int)(p.Center.X / 16f);
			foreach (Point size in Sizes)
			{
				var inside = new Rectangle(mid - size.X / 2, floor - size.Y, size.X, size.Y);
				List<Point> gaps = Gaps(inside);
				if (gaps == null)
					continue;
				var mine = new List<Point>();
				foreach (Point g in gaps)
					if (Place(g, TileID.Stone))
						mine.Add(g);
				if (RoomScanner.Scan(RoomScanner.StartFor(p)).Enclosed)
				{
					// Two torches on the floor, if there's room for them
					foreach (int x in new[] { inside.Left + 2, inside.Right - 3 })
						if (!Main.tile[x, floor - 1].HasTile)
							Place(new Point(x, floor - 1), TileID.Torches);
					return null;
				}
				Remove(mine);
			}
			return "Can't fit a room here without breaking something. Try a more open spot.";
		}

		/// <summary>Takes out what <see cref="Build"/> placed, wherever it's still there. Returns how many tiles.</summary>
		public static int Unbuild()
		{
			var all = new List<Point>(placed.Keys);
			// Torches first: they'd drop as items when the floor under them goes
			all.Sort((a, b) => (placed[a] == TileID.Torches ? 0 : 1).CompareTo(placed[b] == TileID.Torches ? 0 : 1));
			return Remove(all);
		}

		/// <summary>The wall tiles still missing around <paramref name="inside"/>, or null when something's in the way.</summary>
		private static List<Point> Gaps(Rectangle inside)
		{
			var gaps = new List<Point>();
			for (int x = inside.Left - 1; x <= inside.Right; x++)
				for (int y = inside.Top - 1; y <= inside.Bottom; y++)
				{
					if (x >= inside.Left && x < inside.Right && y >= inside.Top && y < inside.Bottom)
						continue;
					if (!WorldGen.InWorld(x, y, 10))
						return null;
					if (RoomScanner.IsWall(x, y, false) && !RoomScanner.IsOpenDoor(x, y))
						continue;
					Tile t = Main.tile[x, y];
					// Grass and flowers can go; anything else that isn't a wall stays where it is
					if (t.HasTile && !Main.tileCut[t.TileType])
						return null;
					gaps.Add(new Point(x, y));
				}
			return gaps;
		}

		private static bool Place(Point at, ushort type)
		{
			if (Main.tile[at.X, at.Y].HasTile)
				WorldGen.KillTile(at.X, at.Y, noItem: true);
			WorldGen.PlaceTile(at.X, at.Y, type, mute: true, forced: true);
			Tile t = Main.tile[at.X, at.Y];
			if (!t.HasTile || t.TileType != type)
				return false;
			placed[at] = type;
			return true;
		}

		private static int Remove(List<Point> tiles)
		{
			int n = 0;
			foreach (Point at in tiles)
			{
				Tile t = Main.tile[at.X, at.Y];
				if (placed.TryGetValue(at, out ushort type) && t.HasTile && t.TileType == type)
				{
					WorldGen.KillTile(at.X, at.Y, noItem: true);
					n++;
				}
				placed.Remove(at);
			}
			return n;
		}
	}
}
