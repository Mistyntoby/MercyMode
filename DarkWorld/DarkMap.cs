using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using Terraria;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// A Dark World map: a grid of 20 px tiles (Deltarune's size), made from text so a new map is just a new string list.
	/// '#' wall, '.' floor, 'P' start (floor), 'B' crate, 'S' SAVE point (talk to it), 'F' fountain (the way out),
	/// 'o' pillar. Everything except floor is solid. The art is drawn here, nothing from Deltarune.
	/// </summary>
	public sealed class DarkMap
	{
		public const int Tile = 20;
		public readonly string[] Rows;
		public readonly int Width, Height;
		public readonly Vector2 Start;

		public DarkMap(string[] rows)
		{
			Rows = rows;
			Height = rows.Length;
			foreach (string r in rows)
				Width = Math.Max(Width, r.Length);
			Start = new Vector2(Width * Tile / 2f, Height * Tile / 2f);
			for (int y = 0; y < Height; y++)
				for (int x = 0; x < rows[y].Length; x++)
					if (rows[y][x] == 'P')
						Start = new Vector2(x * Tile + Tile / 2f, y * Tile + Tile - 2f);
		}

		/// <summary>
		/// The test map: a room with the fountain at the top, a star, crates and pillars, and a hall east with a side room.
		/// About 5 seconds across at Kris's walking speed.
		/// </summary>
		public static DarkMap Test() => new(new[]
		{
			"########################",
			"#######...F...##########",
			"#######.......##########",
			"####.............#######",
			"####.B...S.......#######",
			"####.............#######",
			"####....o...o.......####",
			"####................####",
			"####.............##..###",
			"####.BB...P......##.B###",
			"####.............##..###",
			"#######.......##########",
			"########################",
		});

		public char At(int tx, int ty) => ty < 0 || ty >= Height || tx < 0 || tx >= Rows[ty].Length ? '#' : Rows[ty][tx];

		public char At(Vector2 px) => At((int)Math.Floor(px.X / Tile), (int)Math.Floor(px.Y / Tile));

		public static bool Solid(char c) => c is not ('.' or 'P');

		public bool Blocked(RectangleF r)
		{
			int x0 = (int)Math.Floor(r.X / Tile), x1 = (int)Math.Floor((r.X + r.W - 0.001f) / Tile);
			int y0 = (int)Math.Floor(r.Y / Tile), y1 = (int)Math.Floor((r.Y + r.H - 0.001f) / Tile);
			for (int y = y0; y <= y1; y++)
				for (int x = x0; x <= x1; x++)
					if (Solid(At(x, y)))
						return true;
			return false;
		}

		/// <summary>The thing (crate, star, fountain) inside a rectangle that's closest to a point; '.' for none.</summary>
		public char Nearest(RectangleF r, Vector2 to)
		{
			char found = '.';
			float best = float.MaxValue;
			for (int y = (int)Math.Floor(r.Y / Tile); y * Tile < r.Y + r.H; y++)
				for (int x = (int)Math.Floor(r.X / Tile); x * Tile < r.X + r.W; x++)
				{
					char c = At(x, y);
					float far = Vector2.DistanceSquared(new Vector2(x + 0.5f, y + 0.5f) * Tile, to);
					if (c is 'B' or 'S' or 'F' && far < best)
						(found, best) = (c, far);
				}
			return found;
		}

		// ---------------------------------------------------------------- drawing (DrDraw, already in map space)

		private static readonly Color Floor1 = new(36, 20, 62), Floor2 = new(42, 24, 72), FloorDot = new(58, 34, 96);
		private static readonly Color WallTop = new(14, 8, 24), WallFace = new(64, 28, 104), WallFaceDark = new(44, 18, 74), Edge = new(170, 70, 230);

		public void Draw(Vector2 cam, Vector2 view, int age)
		{
			int x0 = Math.Max(0, (int)(cam.X / Tile) - 1), x1 = Math.Min(Width - 1, (int)((cam.X + view.X) / Tile) + 1);
			int y0 = Math.Max(0, (int)(cam.Y / Tile) - 1), y1 = Math.Min(Height - 1, (int)((cam.Y + view.Y) / Tile) + 1);
			for (int y = y0; y <= y1; y++)
				for (int x = x0; x <= x1; x++)
				{
					char c = At(x, y);
					float px = x * Tile, py = y * Tile;
					if (c == '#')
					{
						DrawWall(x, y, px, py);
						continue;
					}
					// Every non-wall tile has floor under it
					DrDraw.Rect(px, py, Tile, Tile, (x + y) % 2 == 0 ? Floor1 : Floor2);
					DrDraw.Rect(px + 4, py + 4, 2, 2, FloorDot);
					DrDraw.Rect(px + 13, py + 12, 2, 2, FloorDot);
					switch (c)
					{
						case 'B':
							DrawCrate(px, py);
							break;
						case 'o':
							DrawPillar(px, py);
							break;
						case 'F':
							DrawFountain(px + Tile / 2f, py + Tile, age);
							break;
					}
				}
			// Once the whole floor is there, for its light
			bottles.Clear();
			for (int y = y0; y <= y1; y++)
				for (int x = x0; x <= x1; x++)
					if (At(x, y) == 'S')
					{
						var foot = new Vector2(x * Tile + Tile / 2f, (y + 1) * Tile - 4f);
						bottles.Add((foot.Y, SaveBottle.InRoom(foot, DarkWorldSystem.Pos, at => At(at) != '#')));
					}
			foreach ((float y, Action draw) in bottles)
				if (y <= DarkWorldSystem.Pos.Y)
					draw();
		}

		/// <summary>Walls: a dark top; where floor is below, a front face; a bright edge where they meet the floor.</summary>
		private void DrawWall(int x, int y, float px, float py)
		{
			bool floorBelow = !IsWall(x, y + 1);
			DrDraw.Rect(px, py, Tile, Tile, floorBelow ? WallFace : WallTop);
			if (floorBelow)
			{
				// Bricks on the face
				DrDraw.Rect(px, py + 9, Tile, 1, WallFaceDark);
				DrDraw.Rect(px + (x % 2 == 0 ? 6 : 14), py, 1, 9, WallFaceDark);
				DrDraw.Rect(px + (x % 2 == 0 ? 12 : 3), py + 10, 1, 10, WallFaceDark);
				// The top edge of the face
				if (IsWall(x, y - 1))
					DrDraw.Rect(px, py, Tile, 2, Edge);
			}
			if (!IsWall(x - 1, y) && !floorBelow)
				DrDraw.Rect(px, py, 2, Tile, Edge);
			if (!IsWall(x + 1, y) && !floorBelow)
				DrDraw.Rect(px + Tile - 2, py, 2, Tile, Edge);
			if (!IsWall(x, y - 1))
				DrDraw.Rect(px, py, Tile, 2, Edge);
		}

		private bool IsWall(int x, int y) => At(x, y) == '#';

		private static void DrawCrate(float px, float py)
		{
			DrDraw.Rect(px + 1, py + 2, 18, 17, new Color(20, 10, 30));
			DrDraw.Rect(px + 2, py + 3, 16, 6, new Color(120, 70, 150));
			DrDraw.Rect(px + 2, py + 9, 16, 9, new Color(84, 44, 110));
			DrDraw.Rect(px + 9, py + 9, 2, 9, new Color(50, 24, 70));
		}

		private static void DrawPillar(float px, float py)
		{
			DrDraw.Rect(px + 3, py - 18, 14, 36, new Color(20, 10, 30));
			DrDraw.Rect(px + 4, py - 17, 12, 34, new Color(96, 50, 140));
			DrDraw.Rect(px + 4, py - 17, 12, 4, new Color(170, 110, 210));
			DrDraw.Rect(px + 13, py - 13, 3, 30, new Color(70, 34, 104));
		}

		/// <summary>The way out: a pillar of darkness rising off the top of the screen, with specks drifting up.</summary>
		private static void DrawFountain(float cx, float bottom, int age)
		{
			DrDraw.Additive(() => DrDraw.Glow(new Vector2(cx, bottom - 10f), 26f, new Color(120, 60, 200) * 0.4f));
			float w = 16f + (float)Math.Sin(age / 12f) * 1.5f;
			DrDraw.Rect(cx - w / 2f, bottom - 300f, w, 300f, Color.Black);
			DrDraw.Rect(cx - w / 2f - 1, bottom - 300f, 1, 300f, Color.White * 0.8f);
			DrDraw.Rect(cx + w / 2f, bottom - 300f, 1, 300f, Color.White * 0.8f);
			for (int i = 0; i < 6; i++)
			{
				float t = (age * 0.8f + i * 37f) % 120f;
				float sx = cx + (float)Math.Sin(i * 1.7f + age / 30f) * (w / 2f - 2f);
				DrDraw.Rect(sx, bottom - t * 2f, 2, 2, Color.White * (1f - t / 120f));
			}
			// The basin at its foot
			DrDraw.Rect(cx - 12f, bottom - 4f, 24f, 4f, new Color(20, 10, 30));
			DrDraw.Rect(cx - 11f, bottom - 4f, 22f, 1f, Edge);
		}

		/// <summary>The SAVE points on the screen, by their feet: some are behind the player and some in front.</summary>
		private readonly List<(float y, Action draw)> bottles = new();

		/// <summary>Things that draw over the player: pillar tops and SAVE points when the player walks behind them.</summary>
		public void DrawOver(Vector2 cam, Vector2 view, Vector2 player, int age)
		{
			int tx = (int)(player.X / Tile), ty = (int)(player.Y / Tile);
			for (int y = ty; y <= ty + 2; y++)
				for (int x = tx - 1; x <= tx + 1; x++)
					if (At(x, y) == 'o' && player.Y < y * Tile + 2)
						DrawPillar(x * Tile, y * Tile);
			foreach ((float y, Action draw) in bottles)
				if (y > DarkWorldSystem.Pos.Y)
					draw();
		}
	}
}
