using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using Terraria;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// Cold Storage's rooms: packed snow for a floor with a bank of it along the front, and a lit wall of insulated panels all the
	/// way up, frost growing on it. It's worked out from the map's tiles, a map pixel at a time, so nothing in it shows a grid.
	/// It also has thin ice, wind and warm patches, stars, chests and gates, and the dark when the power's out.
	/// </summary>
	public sealed class ColdSkin : TileSkin
	{
		public enum Wall { Panels, Paper, Works, Night }

		private const int T = DarkMap.Tile, Hole = 62;
		private static Color Hex(uint rgb) => new((int)(rgb >> 16 & 255), (int)(rgb >> 8 & 255), (int)(rgb & 255));

		private static readonly Color snow = Hex(0xecf7ff), snowShade = Hex(0xcbe1f1), snowLine = Hex(0x7ea3c6), beyond = Hex(0x111b30), beyond2 = Hex(0x1a2843);
		private static readonly Color ice = Hex(0x8fc3e6), iceLight = Hex(0xd9f0ff), iceDeep = Hex(0x6fa3d2), wind = Hex(0xe2f0fa), warm = Hex(0xd9b9c8);
		private static readonly RoomPiece spot = new("Cold/SaveSpot"), shut = new("Cold/ChestShut"), open = new("Cold/ChestOpen"), curtain = new("Cold/Curtain");

		private readonly Wall wall;
		private readonly bool dark;
		private readonly Color floor, trod, scuff, plain, lit, seam, low;
		/// <summary>From here on something's shining, brighter with every step.</summary>
		public float Glow { get; init; } = float.MaxValue;

		private static Texture2D night;
		private Texture2D drawn;
		private ChapterMap of;
		private int version;

		public ColdSkin(Wall wall, bool dark) : base("MercyMode/DarkWorld/Tiles/House")
		{
			(this.wall, this.dark) = (wall, dark);
			(floor, trod, scuff, plain, lit, seam, low) = wall switch
			{
				// Hers is papered, and swept
				Wall.Paper => (Hex(0xe6d3d8), Hex(0xd9c0c8), Hex(0xc0a0ac), Hex(0x8a5f74), Hex(0x986b7f), Hex(0x67435a), Hex(0xad8293)),
				Wall.Works => (Hex(0xb9cfe2), Hex(0xa3bdd5), Hex(0x8ca9c6), Hex(0x33496f), Hex(0x3b547d), Hex(0x223353), Hex(0x2a3e62)),
				Wall.Night => (Hex(0xc6dcec), Hex(0xaecadf), Hex(0x96b4cf), Hex(0x1c2c4d), Hex(0x22355b), Hex(0x2c4673), Hex(0x3a5480)),
				_ => (Hex(0xc6dcec), Hex(0xaecadf), Hex(0x96b4cf), Hex(0x3a587f), Hex(0x43668e), Hex(0x273f65), Hex(0x2f4a70)),
			};
		}

		public override void Draw(ChapterMap m, Vector2 cam, Vector2 view, int age)
		{
			if (drawn == null || of != m || version != m.Version || drawn.IsDisposed)
			{
				drawn?.Dispose();
				drawn = new Texture2D(Main.graphics.GraphicsDevice, m.Width * T, m.Height * T);
				drawn.SetData(Paint(m));
				(of, version) = (m, m.Version);
			}
			DrDraw.Sb.Draw(drawn, Vector2.Zero, Color.White);
			foreach (Point p in m.All('S'))
			{
				spot.Draw(new Vector2(p.X * T + T / 2f, p.Y * T + T), false);
				TextMap.DrawStar(p.X * T + T / 2f, p.Y * T + T / 2f, age);
			}
			foreach (Point p in m.All('c'))
			{
				bool taken = m.Things.Any(t => t.Kind == ThingKind.Chest && (int)(t.Box.X / T) == p.X && (int)(t.Box.Y / T) == p.Y && DarkTalk.IsOpen(t.Text));
				var foot = new Vector2(p.X * T + T / 2f, p.Y * T + T);
				m.Actors.Add((foot.Y, () => (taken ? open : shut).Draw(foot, false)));
			}
			if (!m.GateOpen)
				foreach (Point p in m.All('G'))
				{
					var foot = new Vector2(p.X * T + T / 2f, p.Y * T + T);
					m.Actors.Add((foot.Y, () => curtain.Draw(foot, false)));
				}
		}

		public override void DrawOver(ChapterMap m, Vector2 player)
		{
			if (!dark)
				return;
			night ??= Night();
			DrDraw.Sb.Draw(night, new Vector2((float)Math.Round(player.X), (float)Math.Round(player.Y - 16f)), null, Color.White, 0f, new Vector2(night.Width / 2f, night.Height / 2f), 2f, SpriteEffects.None, 0f);
		}

		/// <summary>Nearly black, with a round hole in it: two hard edges, no blur.</summary>
		private static Texture2D Night()
		{
			const int W = 500, H = 280;
			var px = new Color[W * H];
			for (int y = 0; y < H; y++)
				for (int x = 0; x < W; x++)
				{
					float dx = x - W / 2f + 0.5f, dy = y - H / 2f + 0.5f, far = 2f * (float)Math.Sqrt(dx * dx + dy * dy) + 3f * (float)Math.Sin(Math.Atan2(dy, dx) * 7f);
					px[y * W + x] = beyond * (far < Hole ? 0f : far < Hole + 24 ? 0.5f : 0.84f);
				}
			var t = new Texture2D(Main.graphics.GraphicsDevice, W, H);
			t.SetData(px);
			return t;
		}

		// ---------------------------------------------------------------- the picture

		/// <summary>The same number for the same place, 0 to 1.</summary>
		private static float Luck(int a, int b) => (uint)Dice.Mix(a + 311, b + 97, 13) % 1000 / 1000f;

		/// <summary>A line of lumps, each its own width and height: how high it is at a place. Lumps meet in a crease.</summary>
		private static float Lumps(int x, int salt, int wide, float high)
		{
			int i = (int)Math.Floor(x / (float)wide);
			float best = 0f;
			for (int j = i - 1; j <= i + 1; j++)
			{
				float middle = (j + 0.5f + (Luck(j, salt) - 0.5f) * 0.6f) * wide, half = wide * (0.62f + 0.3f * Luck(j, salt + 1)), d = (x - middle) / half;
				if (d * d < 1f)
					best = Math.Max(best, high * (0.55f + 0.45f * Luck(j, salt + 2)) * (float)Math.Sqrt(1f - d * d));
			}
			return best;
		}

		internal Color[] Paint(ChapterMap m)
		{
			int w = m.Width * T, h = m.Height * T;
			var on = new bool[w * h];
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
				{
					// Straight, but by hand: it strays a pixel for a stretch
					int dx = Luck(y / 13, 5) > 0.6f ? 1 : 0, dy = Luck(x / 23, 6) > 0.6f ? 1 : 0, tx = Math.Max(0, x - dx) / T, ty = Math.Max(0, y - dy) / T;
					bool At(int a, int b) => a < 0 || a >= m.Width ? m.At(Math.Clamp(a, 0, m.Width - 1), b) != '#' : m.At(a, Math.Clamp(b, 0, m.Height - 1)) != '#';
					bool here = At(tx, ty);
					if (here)
					{
						// Corners lose a few pixels
						int ix = Math.Max(0, x - dx) % T, iy = Math.Max(0, y - dy) % T;
						bool left = !At(tx - 1, ty), right = !At(tx + 1, ty), up = !At(tx, ty - 1), down = !At(tx, ty + 1);
						int cut = left && up ? ix + iy : right && up ? T - 1 - ix + iy : left && down ? ix + T - 1 - iy : right && down ? T * 2 - 2 - ix - iy : 99;
						here = cut > 5;
					}
					on[y * w + x] = here;
				}
			// Where the wall comes down to; past the ends it goes on as it was
			var foot = new int[w];
			for (int x = 0; x < w; x++)
			{
				foot[x] = -1;
				for (int y = 0; y < h && foot[x] < 0; y++)
					if (on[y * w + x])
						foot[x] = y;
			}
			for (int x = 1; x < w; x++)
				if (foot[x] < 0)
					foot[x] = foot[x - 1];
			for (int x = w - 2; x >= 0; x--)
				if (foot[x] < 0)
					foot[x] = foot[x + 1];

			var px = new Color[w * h];
			int[] deep = Deep(on, w, h);
			var bank = new int[w];
			for (int x = 0; x < w; x++)
				bank[x] = 6 + (int)Lumps(x, 40, 26, 9f);
			for (int x = 0; x < w; x++)
			{
				int since = 999;
				for (int y = 0; y < h; y++)
				{
					int i = y * w + x;
					if (on[i])
					{
						since = 0;
						px[i] = Ground(m, x, y, deep[i]);
						continue;
					}
					since++;
					if (y < foot[x])
						px[i] = Back(x, y, foot, w);
					else if (since <= bank[x])
						px[i] = since == bank[x] ? snowLine : since > bank[x] - 4 ? snowShade : snow;
					else
						px[i] = Luck(x / 7 + y, y / 2) > 0.985f ? beyond2 : beyond;
				}
			}
			Banks(px, on, foot, w, h);
			return px;
		}

		/// <summary>Snow swept up against the sides, and the lip of the bank in front.</summary>
		private void Banks(Color[] px, bool[] on, int[] foot, int w, int h)
		{
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
				{
					int i = y * w + x;
					if (on[i])
					{
						// In front: the top of the lumps comes up over the floor's edge
						int lip = 1 + (int)Lumps(x, 40, 26, 5f);
						if (y + lip < h && !on[(y + lip) * w + x])
							px[i] = snow;
						else if (y + lip + 1 < h && !on[(y + lip + 1) * w + x])
							px[i] = scuff;
						// At the back: what's blown in under the wall
						else if (y - foot[x] < (int)Lumps(x, 70, 41, 6f) - 1)
							px[i] = snowShade;
						continue;
					}
					if (y < foot[x])
						continue;
					int side = 4 + (int)Lumps(y, 50, 21, 6f), near = 0;
					for (int d = 1; d <= side && near == 0; d++)
						if (x - d >= 0 && on[i - d] || x + d < w && on[i + d])
							near = d;
					if (near > 0 && px[i] != snow && px[i] != snowShade)
						px[i] = near == side ? snowLine : near > side - 3 ? snowShade : snow;
				}
		}

		/// <summary>How far in from the floor's edge every pixel is, roughly.</summary>
		private static int[] Deep(bool[] on, int w, int h)
		{
			// Five to a pixel straight and seven slantwise, so corners come out round
			var d = new int[w * h];
			int At(int x, int y) => x < 0 || x >= w || y >= h ? 999 : y < 0 ? 0 : d[y * w + x];
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
					if (on[y * w + x])
						d[y * w + x] = Math.Min(Math.Min(At(x - 1, y), At(x, y - 1)) + 5, Math.Min(At(x - 1, y - 1), At(x + 1, y - 1)) + 7);
			for (int y = h - 1; y >= 0; y--)
				for (int x = w - 1; x >= 0; x--)
					if (on[y * w + x])
						d[y * w + x] = Math.Min(d[y * w + x], Math.Min(Math.Min(At(x + 1, y), At(x, y + 1)) + 5, Math.Min(At(x - 1, y + 1), At(x + 1, y + 1)) + 7));
			for (int i = 0; i < d.Length; i++)
				d[i] /= 5;
			return d;
		}

		private Color Ground(ChapterMap m, int x, int y, int deep)
		{
			// Trodden where people walk, and loose along the sides
			Color floor = deep > 9 + (int)(Lumps(x, 77, 37, 9f) + Lumps(y, 78, 23, 5f)) ? trod : this.floor;
			// (What's in it has edges that wander)
			char c = m.At((int)Math.Floor((x + 2.4f * Math.Sin(y * 0.21f) + 1.2f * Math.Sin(y * 0.57f + 2f)) / T), (int)Math.Floor((y + 2f * Math.Sin(x * 0.17f)) / T));
			switch (c)
			{
				case 'y':
					// Long scratches, all much the same way
					int run = (x + y * 2) % 47;
					return run < 2 && (y / 9 + x / 31) % 3 == 0 ? iceLight : run is 20 or 21 && (y / 7 + x / 23) % 4 == 1 ? iceDeep : ice;
				case 'n':
					return y % 9 == 4 && (x + y * 13) % 41 < 17 ? wind : floor;
				case 'h':
					return (x + (int)(3f * Math.Sin(y * 0.3f))) % 14 is 5 or 6 && (y + x / 14 * 5) % 13 < 8 ? warm : floor;
			}
			Color g = floor, s = scuff;
			if (Bright(x, y) is int step and > 0)
				(g, s) = (Color.Lerp(floor, Hex(0xf3d3e0), step * 0.27f), Color.Lerp(scuff, Hex(0xd9b0c8), step * 0.27f));
			// Where a trolley went, and small dents
			int track = y - 5 * (int)Math.Round(Math.Sin(x * 0.006f + 1f) * 2f);
			if (wall != Wall.Paper && (track % 67 is 31 or 39) && Luck(x / 17, track / 67) > 0.45f)
				return s;
			int cx = x / 29, cy = y / 23;
			int ox = x - cx * 29 - (int)(Luck(cx, cy) * 20), oy = y - cy * 23 - (int)(Luck(cy, cx + 9) * 18);
			return Luck(cx + 5, cy + 3) > 0.62f && oy is 0 or 1 && ox >= oy * 2 && ox < 5 + (int)(Luck(cx, cy + 40) * 5) - oy && Luck(cx + 5, cy + 3) > 0.62f ? s : g;
		}

		private int Bright(int x, int y) => x < Glow ? 0 : Math.Clamp(1 + (int)((x - Glow + (y - 160) * 0.5f) / 62f), 0, 3);

		private Color Back(int x, int y, int[] foot, int w)
		{
			int up = foot[x] - y;
			if (wall == Wall.Night)
			{
				// Hills of it, a long way off, and snow coming down
				float near = 14f + Lumps(x, 90, 190, 44f), far = 34f + Lumps(x, 95, 260, 62f);
				if (up < near)
					return up > near - 2f ? low : seam;
				if (up < far)
					return lit;
				int fx = x / 17, fy = y / 15;
				return Luck(fx, fy) > 0.55f && x % 17 == (int)(Luck(fy, fx) * 16) && y % 15 is var v && v == (int)(Luck(fx + 3, fy) * 14) ? Luck(fx, fy) > 0.85f ? snow : low : plain;
			}
			// A corner, where the wall steps back
			for (int d = 1; d <= 4; d++)
				if (x - d >= 0 && Math.Abs(foot[x - d] - foot[x]) > 8 || x + d < w && Math.Abs(foot[x + d] - foot[x]) > 8)
					return d == 1 ? seam : low;
			int glow = Bright(x, y + up);
			Color Lit(Color c) => glow > 0 ? Color.Lerp(c, Hex(0xd597b3), glow * 0.11f) : c;
			// Skirting
			if (up <= 1)
				return seam;
			if (up <= 8)
				return Lit(up == 8 ? lit : up > 3 && up < 6 && (x * 7 + 3) % 41 < 2 ? seam : low);
			// Panels, no two of a width. Paper has stripes instead
			int panel = 0, from = 0;
			for (int wide = 38; from + wide <= x; wide = 40 + (int)(Luck(panel, 21) * 34))
			{
				from += wide;
				panel++;
			}
			int at = x - from;
			if (wall == Wall.Paper)
			{
				int stripe = (x + 400) % 26;
				if (up is 9 or 10)
					return seam;
				if (up < 34)
					return up == 33 ? lit : at < 1 ? seam : low;
				if (up is 34 or 35)
					return seam;
				// A small flake on every other stripe, up and down in turn
				int fy = (y + x / 26 % 2 * 15) % 31, fx = stripe - 6;
				if (Math.Abs(fx) + Math.Abs(fy - 9) is 0 or 2 || fx == 0 && fy is > 5 and < 13)
					return low;
				return stripe < 13 ? plain : lit;
			}
			// Frost: up from the floor by the seams, and down from the pipe
			float frost = 6f + Lumps(x, 60, 33, 20f) * (Luck(panel, 8) > 0.35f ? 1f : 0.35f);
			if (up < frost)
				return Lit(up > frost - 2f ? Hex(0x86abd0) : wall == Wall.Works ? Hex(0x56779f) : Hex(0x6b92ba));
			if (y is >= 9 and < 18)
				return y is 9 or 17 ? seam : (x + 13) % 97 < 6 ? low : y < 12 ? Hex(0x86abd0) : plain;
			if (y < 30 && y < 18 + Lumps(x, 65, 9, 11f) * (Luck(x / 46, 66) > 0.5f ? 1f : 0f))
				return Lit(Hex(0x86abd0));
			if (at < 1)
				return seam;
			if (at < 3)
				return Lit(lit);
			// A rail across, dents, and the odd panel that has been changed
			int rail = y - 58;
			if (rail is >= 0 and < 5 && wall == Wall.Panels)
				return rail is 0 or 4 ? seam : Lit(low);
			if (Luck(panel, 30) > 0.72f && y > 18)
				return Lit((y / 2 + at) % 9 == 0 && Luck(panel, 31) > 0.5f ? low : lit);
			int dx = at - 12 - (int)(Luck(panel, 33) * 18), dy = y - 74 - (int)(Luck(panel, 34) * 22);
			return Luck(panel, 35) > 0.5f && dy is 0 or 1 && dx >= 0 && dx < 9 - dy * 3 && Luck(panel, 35) > 0.5f ? Lit(low) : Lit(plain);
		}
	}
}
