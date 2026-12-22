using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MercyMode.DarkWorld
{
	/// <summary>A room with an open Dark Fountain in it: dark until someone seals it.</summary>
	public sealed class DarkRoom
	{
		public Room Room;
		/// <summary>Where the knife went in.</summary>
		public Vector2 Stab;
		/// <summary>Which Dark World its fountain made. Moving the furniture afterwards doesn't change it.</summary>
		public DarkThemeKind Theme;

		/// <summary>One tile's worth of the room's edge: a tile inside, and which way is out.</summary>
		internal readonly List<(Point t, Point dir)> Edge = new();
		/// <summary>The openings in the edge and how far each has started leaking, 0 to 1.</summary>
		internal readonly Dictionary<(Point t, Point dir), Leak> Leaks = new();

		internal sealed class Leak
		{
			/// <summary>How many tiles of the edge it takes up, from its first one.</summary>
			public int Length;
			public bool Open;
			public float Level;
		}

		public DarkRoom(Room room, Vector2 stab, DarkThemeKind theme = DarkThemeKind.None)
		{
			Room = room;
			Stab = stab;
			Theme = theme;
			foreach (Point t in room.Tiles)
				foreach (Point d in new[] { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) })
					if (!room.Set.Contains(new Point(t.X + d.X, t.Y + d.Y)))
						Edge.Add((t, d));
		}
	}

	/// <summary>
	/// The rooms that stay dark after their player has left the Dark World, until the fountain in there is sealed. They're
	/// saved with the world. Walking into one goes back down; right after coming out one can walk around in it, so as not to
	/// fall straight in again. The tiles that are dark never change: a broken wall or an open door just lets some of it leak
	/// out, like the supply closet in chapter 1 (obj_darkdoor, its numbers re-implemented).
	/// </summary>
	public class DarkRooms : ModSystem
	{
		private static readonly List<DarkRoom> all = new();
		/// <summary>The one they've just come out into: they can stand in it until they leave it.</summary>
		private static DarkRoom letOut;
		private static int inside, clock;
		/// <summary>They've just loaded in or respawned. A bed in a dark room shouldn't drop them straight back down.</summary>
		private static bool justSpawned = true;
		/// <summary>Ticks inside a dark room before it takes them.</summary>
		public const int TakesAfter = 12;

		public static IReadOnlyList<DarkRoom> All => all;
		public static bool Any => all.Count > 0;

		public static DarkRoom At(Point t)
		{
			foreach (DarkRoom r in all)
				if (r.Room.Set.Contains(t))
					return r;
			return null;
		}

		/// <summary>This room is dark from now on.</summary>
		public static void Keep(Room room, Vector2 stab, DarkThemeKind theme = DarkThemeKind.None)
		{
			if (room == null || Of(room) != null)
				return;
			// (The walls have changed since: this one takes the old one's place)
			all.RemoveAll(r => r.Room.Set.Overlaps(room.Set));
			all.Add(new DarkRoom(room, stab, theme));
		}

		private static DarkRoom Of(Room room) => all.Find(r => r.Room == room);

		public static void Remove(Room room) => all.RemoveAll(r => r.Room == room);

		public static int Clear()
		{
			int n = all.Count;
			all.Clear();
			letOut = null;
			inside = 0;
			return n;
		}

		/// <summary>They're back from the Dark World and standing in it.</summary>
		public static void LetOut(Room room) => letOut = Of(room);

		// ================================================================== saved with the world

		public override void ClearWorld()
		{
			Clear();
			justSpawned = true;
		}

		public override void SaveWorldData(TagCompound tag)
		{
			var list = new List<TagCompound>();
			foreach (DarkRoom r in all)
			{
				var runs = new List<int>();
				foreach (Point t in r.Room.Tiles)
				{
					if (r.Room.Set.Contains(new Point(t.X - 1, t.Y)))
						continue;
					int n = 1;
					while (r.Room.Set.Contains(new Point(t.X + n, t.Y)))
						n++;
					runs.AddRange(new[] { t.X, t.Y, n });
				}
				list.Add(new TagCompound { ["x"] = r.Stab.X, ["y"] = r.Stab.Y, ["theme"] = r.Theme.ToString(), ["platforms"] = r.Room.PlatformsAsWalls, ["runs"] = runs.ToArray() });
			}
			if (list.Count > 0)
				tag["darkRooms"] = list;
		}

		public override void LoadWorldData(TagCompound tag)
		{
			Clear();
			foreach (TagCompound t in tag.GetList<TagCompound>("darkRooms"))
			{
				int[] runs = t.GetIntArray("runs");
				var room = new Room { Enclosed = true, PlatformsAsWalls = t.GetBool("platforms") };
				int left = int.MaxValue, top = int.MaxValue, right = int.MinValue, bottom = int.MinValue;
				for (int i = 0; i + 2 < runs.Length; i += 3)
					for (int x = runs[i]; x < runs[i] + runs[i + 2]; x++)
					{
						var p = new Point(x, runs[i + 1]);
						if (!WorldGen.InWorld(p.X, p.Y, 2) || !room.Set.Add(p))
							continue;
						room.Tiles.Add(p);
						left = Math.Min(left, p.X);
						right = Math.Max(right, p.X + 1);
						top = Math.Min(top, p.Y);
						bottom = Math.Max(bottom, p.Y + 1);
					}
				if (room.Count == 0)
					continue;
				room.Bounds = new Rectangle(left, top, right - left, bottom - top);
				// (None for a room saved without a theme)
				Enum.TryParse(t.GetString("theme"), out DarkThemeKind theme);
				all.Add(new DarkRoom(room, new Vector2(t.GetFloat("x"), t.GetFloat("y")), theme));
			}
		}

		// ================================================================== running

		public override void PostUpdateEverything()
		{
			if (all.Count == 0)
				return;
			clock++;
			foreach (DarkRoom r in all)
				UpdateLeaks(r);
			Player p = Main.LocalPlayer;
			justSpawned |= p != null && p.dead;
			if (!MercyMode.IsSingleplayer || DarkFountain.Active || BattleSystem.Active || p == null || !p.active || p.dead)
			{
				inside = 0;
				return;
			}
			DarkRoom here = At(p.Center.ToTileCoordinates());
			if (justSpawned)
				letOut = here;
			justSpawned = false;
			if (here == null)
				letOut = null;
			if (here == null || here == letOut)
			{
				inside = 0;
				return;
			}
			if (++inside < TakesAfter)
				return;
			inside = 0;
			DarkFountain.GoBackIn(p, here);
		}

		/// <summary>Whether an edge of the room lets anything through.</summary>
		private static bool IsGap(Room room, Point t, Point dir)
		{
			int x = t.X + dir.X, y = t.Y + dir.Y;
			return WorldGen.InWorld(x, y, 2) && (RoomScanner.IsOpenDoor(x, y) || !RoomScanner.IsWall(x, y, room.PlatformsAsWalls))
				// (A block put in the doorway from the inside stops it too)
				&& !RoomScanner.IsWall(t.X, t.Y, room.PlatformsAsWalls);
		}

		private static void UpdateLeaks(DarkRoom r)
		{
			if (clock % 6 == 0)
			{
				foreach (DarkRoom.Leak l in r.Leaks.Values)
					l.Open = false;
				var gaps = new HashSet<(Point, Point)>();
				foreach ((Point t, Point dir) in r.Edge)
					if (IsGap(r.Room, t, dir))
						gaps.Add((t, dir));
				foreach ((Point t, Point dir) in gaps)
				{
					// Neighbouring tiles are one opening: a door is three of them
					var along = new Point(Math.Abs(dir.Y), Math.Abs(dir.X));
					if (gaps.Contains((new Point(t.X - along.X, t.Y - along.Y), dir)))
						continue;
					int n = 1;
					while (gaps.Contains((new Point(t.X + along.X * n, t.Y + along.Y * n), dir)))
						n++;
					if (!r.Leaks.TryGetValue((t, dir), out DarkRoom.Leak l))
						r.Leaks[(t, dir)] = l = new DarkRoom.Leak();
					l.Open = true;
					l.Length = n;
				}
			}
			List<(Point, Point)> gone = null;
			foreach (var (key, l) in r.Leaks)
			{
				// (0.01 a frame in the game)
				l.Level = MathHelper.Clamp(l.Level + (l.Open ? 0.005f : -0.05f), 0f, 1f);
				if (!l.Open && l.Level <= 0f)
					(gone ??= new()).Add(key);
			}
			if (gone != null)
				foreach (var key in gone)
					r.Leaks.Remove(key);
		}

		// ================================================================== drawing

		/// <summary>How dark it is around someone who's allowed to stand in there: they can still make out the walls and the door.</summary>
		public const float LetOutDark = 0.8f;

		/// <summary>For the lab: what's leaking.</summary>
		internal static IEnumerable<(Point tile, Point dir, int length, float level)> LeaksOf(DarkRoom r)
		{
			foreach (var ((t, dir), l) in r.Leaks)
				yield return (t, dir, l.Length, l.Level);
		}

		/// <summary>In front of the tiles, behind the players (batch begun, in the world).</summary>
		internal static void DrawBehindPlayers()
		{
			foreach (DarkRoom r in all)
			{
				foreach (var ((t, dir), l) in r.Leaks)
					DrawLeak(t, dir, l);
				if (!Busy(r))
					DrawRoom(r, r == letOut ? LetOutDark : 1f);
			}
		}

		/// <summary>And in front of everything in the world, unless they're allowed in there.</summary>
		internal static void DrawOverWorld()
		{
			foreach (DarkRoom r in all)
				if (!Busy(r) && r != letOut)
					DrawRoom(r, 1f);
		}

		/// <summary>The fountain is drawing this one itself.</summary>
		private static bool Busy(DarkRoom r) => DarkFountain.Active && DarkFountain.Room == r.Room;

		private static bool OnScreen(Rectangle world)
		{
			var screen = new Rectangle((int)Main.screenPosition.X - 32, (int)Main.screenPosition.Y - 32, Main.screenWidth + 64, Main.screenHeight + 64);
			return screen.Intersects(world);
		}

		private static void DrawRoom(DarkRoom r, float alpha)
		{
			Rectangle b = r.Room.Bounds;
			if (!OnScreen(new Rectangle(b.X * 16, b.Y * 16, b.Width * 16, b.Height * 16)))
				return;
			Color c = Color.Black * alpha;
			for (int y = b.Top; y < b.Bottom; y++)
				for (int x = b.Left; x < b.Right; x++)
				{
					int n = 0;
					while (x + n < b.Right && r.Room.Set.Contains(new Point(x + n, y)))
						n++;
					if (n == 0)
						continue;
					DrDraw.Rect(x * 16f - Main.screenPosition.X, y * 16f - Main.screenPosition.Y, n * 16f, 16f, c);
					x += n;
				}
		}

		// ================================================================== behind the walls

		/// <summary>
		/// The darkness behind the tiles on the room's edge, drawn between the background walls and the tiles. A door, a half
		/// block or a slope doesn't fill its tile, and even a full block's edge is see-through in places.
		/// </summary>
		internal static void DrawRims()
		{
			if (DarkFountain.Active && DarkFountain.Room != null)
			{
				DrawPastRim(DarkFountain.Room, DarkFountain.OutsideDark);
				DrawRim(DarkFountain.Room, t => DarkFountain.Fill(t) * DarkFountain.RoomDark);
			}
			foreach (DarkRoom r in all)
				if (!Busy(r))
				{
					float dark = r == letOut ? LetOutDark : 1f;
					DrawRim(r.Room, _ => dark);
				}
			// It gets darker around an opening, behind the door that's standing open
			foreach (DarkRoom r in all)
				foreach (var ((t, dir), l) in r.Leaks)
					DrawLeakShade(t, dir, l);
		}

		/// <summary>
		/// While everything outside is dark: the sky right past the walls too, which the soft edge of that darkness (drawn
		/// over the tiles) would leave showing as a thin line.
		/// </summary>
		private static void DrawPastRim(Room room, float dark)
		{
			if (dark <= 0f)
				return;
			Color c = Color.Black * dark;
			void Box(Point t, int x, int y, int w, int h) => DrDraw.Rect(t.X * 16f + x - Main.screenPosition.X, t.Y * 16f + y - Main.screenPosition.Y, w, h, c);
			var past = new HashSet<Point>();
			foreach (var (t, ways) in room.Rim)
			{
				// Open toward the outside: all of it. Otherwise its outer edges, a full block's are see-through in places
				Tile tile = Main.tile[t.X, t.Y];
				Rectangle near = RimPart(t, ways, room.PlatformsAsWalls);
				bool away = (tile.IsHalfBlock || tile.Slope != SlopeType.Solid) && near.Width * near.Height < 256;
				if (away)
					Box(t, 0, 0, 16, 16);
				for (int dx = -1; dx <= 1; dx++)
					for (int dy = -1; dy <= 1; dy++)
					{
						var n = new Point(t.X + dx, t.Y + dy);
						if (room.Set.Contains(n) || room.Rim.ContainsKey(n))
							continue;
						if (past.Add(n))
							Box(n, 0, 0, 16, 16);
						if (!away && (dx == 0 || dy == 0))
							Box(t, dx > 0 ? 12 : 0, dy > 0 ? 12 : 0, dx == 0 ? 16 : 4, dy == 0 ? 16 : 4);
					}
			}
		}

		private static void DrawRim(Room room, Func<Point, float> fill)
		{
			Rectangle b = room.Bounds;
			if (!OnScreen(new Rectangle(b.X * 16, b.Y * 16, b.Width * 16, b.Height * 16)))
				return;
			foreach (var (t, ways) in room.Rim)
			{
				float dark = 0f;
				foreach (Point w in ways)
					dark = Math.Max(dark, fill(new Point(t.X + w.X, t.Y + w.Y)));
				if (dark <= 0f)
					continue;
				Rectangle part = RimPart(t, ways, room.PlatformsAsWalls);
				if (part.Width > 0)
					DrDraw.Rect(t.X * 16f + part.X - Main.screenPosition.X, t.Y * 16f + part.Y - Main.screenPosition.Y, part.Width, part.Height, Color.Black * dark);
			}
		}

		/// <summary>
		/// How much of a tile on the edge has dark behind it, in its pixels: all of it when its open part is toward the room,
		/// otherwise the half (or quarter, at a corner) on the room's side, so none shows on the outside of a wall. Nothing
		/// for a hole: that leaks.
		/// </summary>
		internal static Rectangle RimPart(Point t, List<Point> ways, bool platformsAsWalls)
		{
			if (!WorldGen.InWorld(t.X, t.Y, 2) || !RoomScanner.IsWall(t.X, t.Y, platformsAsWalls))
				return Rectangle.Empty;
			Tile tile = Main.tile[t.X, t.Y];
			bool beside = false, open = false;
			foreach (Point w in ways)
			{
				if (w.X != 0 && w.Y != 0)
					continue;
				beside = true;
				open |= tile.IsHalfBlock ? w.Y <= 0 : tile.Slope switch
				{
					SlopeType.SlopeDownLeft => w.X > 0 || w.Y < 0,
					SlopeType.SlopeDownRight => w.X < 0 || w.Y < 0,
					SlopeType.SlopeUpLeft => w.X > 0 || w.Y > 0,
					SlopeType.SlopeUpRight => w.X < 0 || w.Y > 0,
					_ => false,
				};
			}
			// Doors, gates and platforms are see-through nearly all over
			bool thin = !Main.tileSolid[tile.TileType] || !Main.tileBlockLight[tile.TileType] || Main.tileFrameImportant[tile.TileType];
			if (beside && (open || thin))
				return new Rectangle(0, 0, 16, 16);
			int left = 16, top = 16, right = 0, bottom = 0;
			foreach (Point w in ways)
			{
				left = Math.Min(left, w.X > 0 ? 8 : 0);
				right = Math.Max(right, w.X < 0 ? 8 : 16);
				top = Math.Min(top, w.Y > 0 ? 8 : 0);
				bottom = Math.Max(bottom, w.Y < 0 ? 8 : 16);
			}
			return new Rectangle(left, top, right - left, bottom - top);
		}

		/// <summary>The closet's glow (spr_darkdoor's third picture is one flat colour).</summary>
		private static readonly Color Glow = new(41, 41, 52);
		private const int ReachMax = 16;
		private static Texture2D soft;

		/// <summary>
		/// The supply closet: everything around the open door gets darker, a dim sheet over the door swells and shrinks, and
		/// five more lie in front of it, 3 doors long, then 3/2, 3/3... It lies on the floor there; here it comes out sideways.
		/// </summary>
		private static void DrawLeak(Point t, Point dir, DarkRoom.Leak l)
		{
			if (!Opening(t, dir, l, out Vector2 from, out Vector2 middle, out int doorway))
				return;
			bool sideways = dir.X != 0;
			float wide = l.Length * 16f, amt = Swell, show = l.Level * (amt + 0.2f), door = DoorSize(l);

			// Row by row, each as far as the first wall
			for (int i = 0; i < l.Length; i++)
			{
				int x = t.X + dir.X * (1 + doorway) + (sideways ? 0 : i), y = t.Y + dir.Y * (1 + doorway) + (sideways ? i : 0), open = 0;
				while (open < ReachMax && WorldGen.InWorld(x, y, 2) && (RoomScanner.IsOpenDoor(x, y) || !RoomScanner.IsWall(x, y, false)))
				{
					open++;
					x += dir.X;
					y += dir.Y;
				}
				for (int n = 1; n < 6; n++)
				{
					float len = Math.Min(open * 16f, (3f / n + amt) * door);
					Vector2 at = from - Main.screenPosition + (sideways ? new Vector2(dir.X < 0 ? -len : 0f, i * 16f) : new Vector2(i * 16f, dir.Y < 0 ? -len : 0f));
					DrDraw.Rect(at.X, at.Y, sideways ? len : 16f, sideways ? 16f : len, Glow * show);
				}
			}
			for (int n = 2; n < 4; n++)
			{
				float grow = Math.Max(0f, amt * n), across = wide * (1f + grow), deep = 16f + door * grow * 2f;
				Vector2 size = sideways ? new Vector2(deep, across) : new Vector2(across, deep);
				Vector2 at = middle + new Vector2(dir.X, dir.Y) * 8f - Main.screenPosition - size / 2f;
				DrDraw.Rect(at.X, at.Y, size.X, size.Y, Glow * show);
			}
		}

		private static float Swell => (float)Math.Sin(clock / 32f) * 0.1f;
		private static float DoorSize(DarkRoom.Leak l) => MathHelper.Clamp(l.Length * 16f, 32f, 64f);

		/// <summary>
		/// Where a leak starts: the outside edge of the room at the opening's first tile, or past the doorway if a door stands
		/// open there (that's dark already, <see cref="DrawRims"/>). False when there's nothing to see.
		/// </summary>
		private static bool Opening(Point t, Point dir, DarkRoom.Leak l, out Vector2 from, out Vector2 middle, out int doorway)
		{
			doorway = RoomScanner.IsOpenDoor(t.X + dir.X, t.Y + dir.Y) ? 1 : 0;
			from = new Vector2((t.X + (dir.X > 0 ? 1 : 0) + dir.X * doorway) * 16f, (t.Y + (dir.Y > 0 ? 1 : 0) + dir.Y * doorway) * 16f);
			middle = from + (dir.X != 0 ? new Vector2(0f, l.Length * 8f) : new Vector2(l.Length * 8f, 0f));
			return l.Level > 0f && OnScreen(new Rectangle((int)middle.X - 260, (int)middle.Y - 260, 520, 520));
		}

		private static void DrawLeakShade(Point t, Point dir, DarkRoom.Leak l)
		{
			if (!Opening(t, dir, l, out _, out Vector2 middle, out _))
				return;
			soft ??= Soft();
			DrDraw.Sb.Draw(soft, middle - Main.screenPosition, null, Color.White * MathHelper.Clamp(0.6f * (l.Level + Swell), 0f, 1f), 0f, soft.Size() / 2f, DoorSize(l) * 8f / soft.Width, SpriteEffects.None, 0f);
		}

		/// <summary>Black in the middle, fading out.</summary>
		private static Texture2D Soft()
		{
			const int size = 128;
			var px = new Color[size * size];
			for (int y = 0; y < size; y++)
				for (int x = 0; x < size; x++)
				{
					float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(size / 2f)) / (size / 2f);
					px[y * size + x] = Color.Black * MathHelper.SmoothStep(1f, 0f, Math.Min(1f, d));
				}
			var tex = new Texture2D(Main.graphics.GraphicsDevice, size, size);
			tex.SetData(px);
			return tex;
		}

		public override void Unload()
		{
			Clear();
			Texture2D old = soft;
			soft = null;
			if (old != null)
				Main.QueueMainThreadAction(old.Dispose);
		}
	}

	/// <summary>
	/// The way back up without sealing anything: a little light where they landed in the first room. Z there asks first (they
	/// land right on it).
	/// </summary>
	public static class DarkWayOut
	{
		/// <summary>The question is on screen.</summary>
		public static bool Asking;

		private static bool Here => DarkWorldSystem.Place != null && DarkWorldSystem.Map == DarkWorldSystem.Place.Rooms[DarkWorldSystem.Place.First];

		/// <summary>Z: true if it was meant for the light.</summary>
		public static bool Try(Vector2 feet)
		{
			if (!Here || Vector2.Distance(feet, DarkWorldSystem.Map.Start) > 20f)
				return false;
			DarkWorldSystem.Show("* (A little light comes down from the room above.)\n* (Z: climb back up. X: stay.)");
			Asking = true;
			return true;
		}

		public static void Draw(int age)
		{
			if (!Here)
				return;
			Vector2 at = DarkWorldSystem.Map.Start;
			float breathe = 0.85f + 0.15f * (float)Math.Sin(age / 40f);
			for (int i = 0; i < 3; i++)
			{
				float half = 12f - i * 3f;
				DrDraw.Rect(at.X - half, at.Y - 260f, half * 2f, 260f, Color.White * (0.07f * breathe));
				DrDraw.Rect(at.X - half, at.Y - 1f, half * 2f, 3f - i, Color.White * (0.12f * breathe));
			}
			// Dust in it
			for (int i = 0; i < 7; i++)
			{
				float up = (age * (0.2f + i * 0.03f) + i * 37f) % 110f;
				DrDraw.Rect(at.X - 9f + (i * 53 % 18) + (float)Math.Sin(age / 50f + i) * 2f, at.Y - up, 1f, 1f, Color.White * (0.5f * (1f - up / 110f)));
			}
		}
	}
}
