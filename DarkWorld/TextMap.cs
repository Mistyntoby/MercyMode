using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using Terraria;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// A room made from text, a letter to a tile: '#' wall, '.' floor, 'P' start (floor), 'B' crate, 'S' glowing star,
	/// 'o' pillar, 'F' the foot of the fountain (the way out), 'f' the rest of the fountain's foot, '1' to '9' a way into the
	/// room given for that number (coming in at the same number there). Everything but floor and exits is solid. The art
	/// is drawn here, nothing from Deltarune: this is what players without Deltarune get.
	/// </summary>
	public sealed class TextMap : DarkMap
	{
		public readonly string[] Rows;
		public readonly int Width, Height;
		private readonly List<(float x, float bottom, float width)> fountains = new();

		public TextMap(string name, string[] rows, Dictionary<char, string> exits = null, string star = "", string crate = "")
		{
			Name = name;
			Rows = rows;
			Height = rows.Length;
			foreach (string r in rows)
				Width = Math.Max(Width, r.Length);
			PixelW = Width * Tile;
			PixelH = Height * Tile;
			Start = new Vector2(PixelW, PixelH) / 2f;
			var spots = new Dictionary<char, List<Point>>();
			for (int y = 0; y < Height; y++)
				for (int x = 0; x < rows[y].Length; x++)
				{
					char c = rows[y][x];
					var box = new RectangleF(x * Tile, y * Tile, Tile, Tile);
					switch (c)
					{
						case 'P':
							Start = new Vector2(x * Tile + Tile / 2f, y * Tile + Tile - 2f);
							break;
						case 'F' or 'f':
							Things.Add(new DarkThing(ThingKind.Fountain, box));
							break;
						case 'S':
							Things.Add(new DarkThing(ThingKind.Star, box, star));
							break;
						case 'B':
							Things.Add(new DarkThing(ThingKind.Look, box, crate));
							break;
						case >= '1' and <= '9' when exits != null && exits.ContainsKey(c):
							Exits.Add(new DarkExit(box, exits[c], c.ToString()));
							if (!spots.TryGetValue(c, out var list))
								spots[c] = list = new();
							list.Add(new Point(x, y));
							break;
					}
				}
			// Each run of f and F is one fountain
			for (int y = 0; y < Height; y++)
				for (int x = 0; x < Width; x++)
				{
					int from = x;
					while (At(x, y) is 'F' or 'f')
						x++;
					if (x > from)
						fountains.Add(((from + x) * Tile / 2f, (y + 1) * Tile, Math.Max(16f, (x - from) * Tile - 8f)));
				}
			foreach ((char c, List<Point> at) in spots)
			{
				Vector2 middle = Vector2.Zero;
				foreach (Point p in at)
					middle += new Vector2(p.X + 0.5f, p.Y + 0.5f) * Tile / at.Count;
				// A step and a half into the room, away from the edge the exit is on
				Vector2 inward = at[0].X == 0 ? Vector2.UnitX : at[0].X == Width - 1 ? -Vector2.UnitX : at[0].Y == 0 ? Vector2.UnitY : -Vector2.UnitY;
				Arrivals[c.ToString()] = middle + inward * Tile * 1.5f + new Vector2(0f, DarkWalk.BoxH / 2f);
			}
		}

		/// <summary>
		/// The lab's map (movement checks and the demo count on where things are): the fountain at the top, a star, crates
		/// and pillars, and a hall east with a side room.
		/// </summary>
		public static TextMap Test() => new("test", new[]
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
		}, star: "* (The darkness hums quietly.)\n* (You feel like this is only a test.)", crate: "* (A crate. It's locked tight.)");

		/// <summary>The Dark World for players without Deltarune: a landing, a winding field and the fountain's chamber.</summary>
		public static DarkPlace Original() => new("landing", new DarkMap[]
		{
			new TextMap("landing", new[]
			{
				"####################",
				"#####..........#####",
				"###..............###",
				"###..o........o..###",
				"###..............###",
				"#........P.........1",
				"#..................1",
				"###..............###",
				"###..o...B....o..###",
				"###..............###",
				"#####..........#####",
				"####################",
			}, new() { ['1'] = "field" }, crate: "* (A box of loose wires.)\n* (None of them are plugged into anything.)"),
			new TextMap("field", new[]
			{
				"########################################",
				"##########........############......####",
				"########............########..........##",
				"######......o..o......####......BB....##",
				"####....................##............##",
				"1.......................##....o....o..##",
				"1......BB..............................2",
				"####...................................2",
				"######......o..o........##....o....o..##",
				"########..............####......S.....##",
				"##########..........########..........##",
				"##############..##############......####",
				"##############..########################",
				"###########........#####################",
				"###########..B.....#####################",
				"###########........#####################",
				"########################################",
			}, new() { ['1'] = "landing", ['2'] = "fountain" },
				star: "* (A cold wind blows from the east.)\n* (Something enormous is humming there.)", crate: "* (It's humming.)\n* (You decide not to open it.)") { Lively = true, Foes = { FoeKind.Naglet, FoeKind.Whirrby, FoeKind.Cordell } },
			new TextMap("fountain", new[]
			{
				"######################",
				"######..........######",
				"####...ffffFfff...####",
				"###................###",
				"###................###",
				"##...o..........o...##",
				"##..................##",
				"##...o..........o...##",
				"2...................##",
				"2...................##",
				"####..............####",
				"######################",
			}, new() { ['2'] = "field" }),
		});

		public char At(int tx, int ty) => ty < 0 || ty >= Height || tx < 0 || tx >= Rows[ty].Length ? '#' : Rows[ty][tx];

		public char At(Vector2 px) => At((int)Math.Floor(px.X / Tile), (int)Math.Floor(px.Y / Tile));

		public static bool Solid(char c) => c is not ('.' or 'P' or >= '1' and <= '9');

		public override bool Blocked(RectangleF r)
		{
			int x0 = (int)Math.Floor(r.X / Tile), x1 = (int)Math.Floor((r.X + r.W - 0.001f) / Tile);
			int y0 = (int)Math.Floor(r.Y / Tile), y1 = (int)Math.Floor((r.Y + r.H - 0.001f) / Tile);
			for (int y = y0; y <= y1; y++)
				for (int x = x0; x <= x1; x++)
					if (Solid(At(x, y)))
						return true;
			return false;
		}

		// ---------------------------------------------------------------- drawing (DrDraw, already in map space)

		private static readonly Color Floor1 = new(14, 26, 52), Floor2 = new(18, 32, 62), FloorDot = new(36, 92, 120);
		private static readonly Color WallTop = new(6, 8, 20), WallFace = new(30, 44, 98), WallFaceDark = new(18, 28, 66), Edge = new(70, 220, 210);

		public override void Draw(Vector2 cam, Vector2 view, int age)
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
						case 'S':
							DrawStar(px + Tile / 2f, py + Tile / 2f, age);
							break;
					}
				}
			// Last: it's wider than its tiles' turn, and stands over the wall behind. (Its middle can be off the screen.)
			foreach ((float cx, float bottom, float w) in fountains)
				DrawFountain(cx, bottom, w, age);
			DrawActors(float.MinValue, DarkWorldSystem.Feet.Y);
		}

		private void DrawActors(float from, float to)
		{
			foreach ((float y, Action draw) in Actors.OrderBy(a => a.y))
				if (y > from && y <= to)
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

		/// <summary>A floating yellow star that bobs and glows (an original stand-in for a save point, and its size: 20 x 19).</summary>
		internal static void DrawStar(float cx, float cy, int age)
		{
			float bob = (float)Math.Sin(age / 20f) * 1.5f;
			DrDraw.Additive(() => DrDraw.Glow(new Vector2(cx, cy + bob), 20f, new Color(255, 230, 90) * 0.5f));
			for (int i = 0; i < 5; i++)
			{
				float a = -MathHelper.PiOver2 + i * MathHelper.TwoPi / 5f + age / 90f;
				DrDraw.Line(new Vector2(cx, cy + bob), new Vector2(cx, cy + bob) + a.ToRotationVector2() * 10f, 4f, new Color(255, 230, 90));
			}
			DrDraw.Rect(cx - 3, cy + bob - 3, 6, 6, Color.White);
		}

		/// <summary>The way out: a great pillar of darkness going up past the top of the room, light running up its edges.</summary>
		private const float Foot = 9f;

		internal static void DrawFountain(float cx, float bottom, float width, int age)
		{
			float w = width + (float)Math.Sin(age / 24f) * 2f, top = bottom - 320f;
			DrDraw.Additive(() => DrDraw.Glow(new Vector2(cx, bottom - 20f), width, new Color(70, 110, 220) * 0.35f));
			// Bands from the edges in: each narrower and darker, swaying on its own
			for (int i = 0; i < 5; i++)
			{
				float part = 1f - i * 0.12f, sway = (float)Math.Sin(age / 30f + i * 1.3f) * i;
				Color c = Color.Lerp(new Color(120, 220, 255), Color.Black, Math.Min(1f, i / 4f + 0.12f * i));
				DrDraw.Rect(cx - w * part / 2f + sway, top, w * part, 320f, c);
				// (It's round, so its foot is too)
				for (float y = 0f; y < Foot; y += 1.5f)
				{
					float half = w * part / 2f * (float)Math.Sqrt(1f - y * y / (Foot * Foot));
					DrDraw.Rect(cx - half + sway, bottom + y, half * 2f, 1.5f, c);
				}
			}
			for (int i = 0; i < 24; i++)
			{
				float t = (age * (0.6f + i % 5 * 0.15f) + i * 37f) % 200f;
				float sx = cx + (float)Math.Sin(i * 1.7f) * w * 0.4f;
				DrDraw.Rect(sx, bottom - t * 1.6f, 2, i % 3 == 0 ? 6 : 2, new Color(150, 230, 255) * (1f - t / 200f));
			}
			for (float x = -w / 2f - 3f; x < w / 2f + 3f; x += 1.5f)
			{
				float t = x / (w / 2f + 3f);
				DrDraw.Rect(cx + x, bottom + (float)Math.Round(Foot * Math.Sqrt(Math.Max(0f, 1f - t * t)) / 1.5f) * 1.5f - 1.5f, 1.5f, 3f, Edge);
			}
		}

		/// <summary>Things that draw over the player: pillar tops when the player walks behind them.</summary>
		public override void DrawOver(Vector2 cam, Vector2 view, Vector2 player, int age)
		{
			DrawActors(player.Y, float.MaxValue);
			int tx = (int)(player.X / Tile), ty = (int)(player.Y / Tile);
			for (int y = ty; y <= ty + 2; y++)
				for (int x = tx - 1; x <= tx + 1; x++)
					if (At(x, y) == 'o' && player.Y < y * Tile + 2)
						DrawPillar(x * Tile, y * Tile);
		}
	}
}
