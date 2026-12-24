using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using Terraria;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// Cold Storage's rooms: a slab of floor hanging in the dark with snow along its front edge, and far behind it more snow, falling
	/// upward. Worked out from the map's tiles in the player's own pixels, so nothing in it shows a grid. It also has thin ice, wind
	/// and warm patches, stars, chests and gates, and a shade when the power's out.
	/// </summary>
	public sealed class ColdSkin : TileSkin
	{
		/// <summary>Whose floor it is. Every one of them has its own colour.</summary>
		public enum Wall { Panels, Paper, Works, Night, Staff }

		/// <summary>What's behind the room: a wall if it's indoors, hills if it isn't.</summary>
		public enum Back { None, Sheet, Stacks, Tiles, Boards, Bricks, Paper, Plates, Hills }

		private const int T = DarkMap.Tile, Breaths = 5;
		/// <summary>Map pixels to a drawn one: the player's size.</summary>
		public const float Grain = 1.5f;
		private static Color Hex(uint rgb) => new((int)(rgb >> 16 & 255), (int)(rgb >> 8 & 255), (int)(rgb & 255));

		private static readonly Color snow = Hex(0xe6f1ff), snowShade = Hex(0xadc6ee);
		private static readonly Color ice = Hex(0xa4dcee), iceLight = Hex(0xe2f6ff), iceDeep = Hex(0x7cbfdc), glow = Hex(0xf6dcc0);
		private static RoomPiece Piece(string name) => new("Cold/" + name) { Single = true };
		private static readonly RoomPiece shut = Piece("ChestShut"), open = Piece("ChestOpen"), curtain = Piece("Curtain"), curtainLow = Piece("CurtainLow");
		private static readonly RoomPiece[] far = Enumerable.Range(0, 3).Select(i => Piece("Far" + i)).ToArray();

		private readonly bool dark;
		private readonly Color floor, scuff, rim, near, under;
		/// <summary>From here on something's shining, brighter with every step.</summary>
		public float Glow { get; init; } = float.MaxValue;

		/// <summary>Laid in slabs as wide as this, in map pixels. 0: nobody laid it.</summary>
		public int Slabs { get; init; }

		public Back Behind { get; init; }

		private Texture2D[] drawn;
		private ChapterMap of;
		private int version;

		public ColdSkin(Wall wall, bool dark) : base("MercyMode/DarkWorld/Tiles/House")
		{
			this.dark = dark;
			(floor, scuff, rim, near, under) = wall switch
			{
				Wall.Paper => (Hex(0xb88aa0), Hex(0x9f7189), Hex(0xcda5b6), Hex(0x744a66), Hex(0x3d2741)),
				Wall.Works => (Hex(0x6a7ca8), Hex(0x586a96), Hex(0x8496c0), Hex(0x3f4d7a), Hex(0x232c4d)),
				Wall.Night => (Hex(0x6f9fb6), Hex(0x5b8aa3), Hex(0x8cbacd), Hex(0x3f6783), Hex(0x213a54)),
				Wall.Staff => (Hex(0xa294cc), Hex(0x8d7eba), Hex(0xbfb3e2), Hex(0x625596), Hex(0x342c5c)),
				_ => (Hex(0x7f9ccb), Hex(0x6c88b8), Hex(0x9ab5de), Hex(0x4a639a), Hex(0x283860)),
			};
		}

		public override void Draw(ChapterMap m, Vector2 cam, Vector2 view, int age)
		{
			Rising(cam, view, age);
			if (drawn == null || of != m || version != m.Version || drawn[0].IsDisposed)
			{
				foreach (Texture2D t in drawn ?? Array.Empty<Texture2D>())
					t.Dispose();
				drawn = new Texture2D[m.Pools.Count > 0 ? Breaths : 1];
				(int w, int h) = Size(m);
				Color[] plain = Paint(m);
				for (int i = 0; i < drawn.Length; i++)
				{
					drawn[i] = new Texture2D(Main.graphics.GraphicsDevice, w, h);
					drawn[i].SetData(Lit(m, plain, 0.5f + 0.7f * i / (Breaths - 1)));
				}
				(of, version) = (m, m.Version);
			}
			// The light swells and fades, a step at a time, once in six seconds
			double breath = 0.5 + 0.5 * Math.Sin(age / 60.0 * Math.PI * 2 / 6);
			DrDraw.Sb.Draw(drawn[(int)Math.Round(breath * (drawn.Length - 1))], Vector2.Zero, null, Color.White, 0f, Vector2.Zero, Grain, SpriteEffects.None, 0f);
			// (Half the dark goes under everybody, so they keep their colours)
			if (dark)
				m.Actors.Add((-9999f, () => Shade(m)));
			foreach (Point p in m.All('S'))
				m.DrawSave(p.X, p.Y);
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
					RoomPiece part = m.At(p.X, p.Y - 1) == 'G' ? curtainLow : curtain;
					m.Actors.Add((foot.Y, () => part.Draw(foot, false)));
				}
		}

		/// <summary>Snow a long way off, going back up. It comes along with them a third of the way.</summary>
		private static void Rising(Vector2 cam, Vector2 view, int age)
		{
			const int Wide = 46, Tall = 42;
			float left = cam.X * 0.66f, climb = age * 0.09f;
			for (int x = (int)Math.Floor(left / Wide) - 1; x * Wide < left + view.X + Wide; x++)
			{
				// Every column at its own pace
				float up = climb * (0.7f + 0.6f * Luck(x, 3));
				for (int y = (int)Math.Floor((cam.Y + up) / Tall) - 1; y * Tall < cam.Y + up + view.Y + Tall; y++)
				{
					float luck = Luck(x, y + 50);
					if (luck < 0.2f)
						continue;
					float sway = 4f * (float)Math.Sin(age * 0.012f + x * 2 + y * 3);
					var at = new Vector2(x * Wide + Luck(y, x) * 34f + sway + cam.X - left, y * Tall + Luck(x + 9, y) * 30f - up);
					far[luck > 0.84f ? 0 : luck > 0.55f ? 1 : 2].Draw(Snap(at), false);
				}
			}
		}

		private static Vector2 Snap(Vector2 v) => new((float)Math.Round(v.X / Grain) * Grain, (float)Math.Round(v.Y / Grain) * Grain);

		public override void DrawOver(ChapterMap m, Vector2 player)
		{
			if (dark)
				Shade(m);
		}

		/// <summary>
		/// The power's out: half of a shade, once under everybody and once over them. Indoors somebody's on a bicycle, and it comes
		/// and goes with the pedals. It goes on well past the room, and it's plain black, so it has no edge to see.
		/// </summary>
		private void Shade(ChapterMap m)
		{
			float all = Behind == Back.Hills ? 0.3f : 0.34f - 0.26f * Math.Abs((float)Math.Sin(Main.GameUpdateCount * 0.04f));
			DrDraw.Rect(-1000f, -1000f, m.PixelW + 2000f, m.PixelH + 2000f, Color.Black * (1f - (float)Math.Sqrt(1f - all)));
		}

		// ---------------------------------------------------------------- the picture

		/// <summary>The same number for the same place, 0 to 1.</summary>
		private static float Luck(int a, int b) => (uint)Dice.Mix(a + 311, b + 97, 13) % 1000 / 1000f;

		internal static (int w, int h) Size(ChapterMap m) => ((int)Math.Ceiling(m.Width * T / Grain), (int)Math.Ceiling(m.Height * T / Grain));

		/// <summary>Where there's floor, a drawn pixel at a time.</summary>
		private static bool[] Slab(ChapterMap m)
		{
			(int w, int h) = Size(m);
			var on = new bool[w * h];
			bool At(int a, int b) => m.At(Math.Clamp(a, 0, m.Width - 1), Math.Clamp(b, 0, m.Height - 1)) != '#';
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
				{
					// Straight, but by hand: the edge wanders, and corners are round
					float mx = Math.Max(0f, (x + 0.5f) * Grain + 1.6f * (float)Math.Sin(y * 0.13f + 1f)), my = Math.Max(0f, (y + 0.5f) * Grain + 1.6f * (float)Math.Sin(x * 0.09f));
					int tx = (int)(mx / T), ty = (int)(my / T);
					float ix = mx - tx * T, iy = my - ty * T;
					bool here = At(tx, ty), l = At(tx - 1, ty), r = At(tx + 1, ty), u = At(tx, ty - 1), d = At(tx, ty + 1);
					bool Out(float ax, float ay) => (ax - 11f) * (ax - 11f) + (ay - 11f) * (ay - 11f) > 121f && ax < 11f && ay < 11f;
					if (here)
						here = !(!l && !u && Out(ix, iy) || !r && !u && Out(T - ix, iy) || !l && !d && Out(ix, T - iy) || !r && !d && Out(T - ix, T - iy));
					else
						// And inner ones fill up a little
						here = l && u && At(tx - 1, ty - 1) && ix + iy < 6f || r && u && At(tx + 1, ty - 1) && T - ix + iy < 6f || l && d && At(tx - 1, ty + 1) && ix + T - iy < 6f || r && d && At(tx + 1, ty + 1) && T - ix + T - iy < 6f;
					on[y * w + x] = here;
				}
			return on;
		}

		public override bool[] Ground(ChapterMap m)
		{
			bool[] slab = Slab(m);
			int wide = Size(m).w, w = (int)m.PixelW;
			var on = new bool[w * (int)m.PixelH];
			for (int i = 0; i < on.Length; i++)
				on[i] = slab[(int)(i / w / Grain) * wide + (int)(i % w / Grain)];
			return on;
		}

		/// <summary>The floor, a drawn pixel at a time. Nothing where there isn't any.</summary>
		internal Color[] Paint(ChapterMap m)
		{
			(int w, int h) = Size(m);
			bool[] on = Slab(m);
			var px = new Color[w * h];
			for (int x = 0; x < w; x++)
				for (int y = 0; y < h; y++)
				{
					if (!on[y * w + x])
						continue;
					bool top = y > 0 && !on[(y - 1) * w + x];
					px[y * w + x] = top ? rim : Ground(m, x, y);
					// In front: a lip of snow, and what the floor is made of
					if (y + 1 >= h || on[(y + 1) * w + x])
						continue;
					int lip = 1 + (int)(1.6f + 1.4f * Math.Sin(x * 0.11f) + 0.8f * Math.Sin(x * 0.31f + 1f)), deep = 4 + (int)Math.Round(Math.Sin(x * 0.07f + 2f) * 1.2f);
					for (int i = 0; i < Math.Max(1, lip); i++)
						if (y - i >= 0 && on[(y - i) * w + x])
							px[(y - i) * w + x] = snow;
					for (int i = 1; i <= deep + 4 && y + i < h && !on[(y + i) * w + x]; i++)
						px[(y + i) * w + x] = i == 1 ? snowShade : i <= deep ? near : under;
				}
			if (Behind != Back.None)
				PaintBack(m, on, px, w, h);
			return px;
		}

		/// <summary>
		/// What stands behind the floor, in every column from the floor's back edge up. Dimmer than the floor and anything on it.
		/// A wall is as high as itself all along, however the floor steps; hills go up and down with it.
		/// </summary>
		private void PaintBack(ChapterMap m, bool[] on, Color[] px, int w, int h)
		{
			int none = int.MaxValue;
			var top = new int[w];
			for (int x = 0; x < w; x++)
			{
				top[x] = none;
				for (int y = 0; y < h && top[x] == none; y++)
					if (on[y * w + x])
						top[x] = y;
			}
			// Where most of the back edge is. A way out at the back goes on up through it
			int main = top.Where(y => y != none && y > 20).GroupBy(y => y / 4).OrderByDescending(g => g.Count()).First().Min(), seed = m.Name.Sum(c => c);
			void Dot(int x, int y, Color c)
			{
				if (x >= 0 && x < w && y >= 0 && y < h && !on[y * w + x])
					px[y * w + x] = c;
			}
			if (Behind == Back.Hills)
			{
				var at = new float[w];
				for (int x = 0; x < w; x++)
				{
					// (Past the end of the floor they run out)
					int near = Enumerable.Range(0, w).OrderBy(i => Math.Abs(i - x)).First(i => top[i] != none);
					at[x] = top[near] <= 20 ? main : top[near];
				}
				for (int layer = 0; layer < 2; layer++)
					for (int x = 0; x < w; x++)
					{
						int off = 0;
						while (off < 60 && (x - off < 0 || top[x - off] == none) && (x + off >= w || top[x + off] == none))
							off++;
						float mean = Enumerable.Range(-20, 41).Average(i => at[Math.Clamp(x + i, 0, w - 1)]), s = seed * 1.7f + layer * 40f;
						float high = layer == 0 ? 30f + 9f * (float)Math.Sin(x * 0.045f + s) + 4f * (float)Math.Sin(x * 0.11f + s * 2f) : 12f + 6f * (float)Math.Sin(x * 0.07f + s) + 2f * (float)Math.Sin(x * 0.19f + s);
						high -= off * (layer == 0 ? 1.3f : 0.7f);
						if (high <= 0f || off >= 34)
							continue;
						int from = (int)(mean - high), to = off == 0 ? top[x] : (int)(at[x] + 7f - off * 0.3f - Luck(x, 7) * 5f);
						if (off == 0 && top[x] <= 20)
							to = main;
						for (int y = from; y < to; y++)
							Dot(x, y, y == from ? (layer == 0 ? Hex(0x3a5583) : Hex(0x7fa3c4)) : layer == 0 ? Hex(0x1f3054) : (y - from > 5 && (x + y * 11) % 53 < 7 && y % 5 == 0) ? Hex(0x41628a) : Hex(0x2f4a72));
						// A fir here and there on the ridge
						int cell = x / 19;
						if (layer == 0 && Luck(cell + seed, 11) > 0.45f)
						{
							int mid = cell * 19 + 9, tall = 13 + (int)(Luck(cell + seed, 12) * 12f), away = Math.Abs(x - mid);
							for (int up = 0; up < tall; up++)
								if (away <= (tall - up) % 7 * 0.45f + (tall - up) * 0.2f)
									Dot(x, from + 2 - up, x < mid && (tall - up) % 7 >= 4 ? Hex(0x3a5583) : Hex(0x182643));
						}
					}
				return;
			}
			int tallness = Behind switch { Back.Sheet => 38, Back.Stacks => 52, Back.Plates => 50, Back.Paper => 54, _ => 55 }, level = Math.Max(3, main - tallness);
			// Where a good stretch of the floor steps up, so does the wall. (A nook for one thing isn't a stretch)
			var roofs = Enumerable.Repeat(level, w).ToArray();
			bool Up(int x) => x < w && top[x] != none && top[x] > 20 && top[x] < main - 9 && !Doorway(m, x);
			for (int x = 0; x < w && Behind != Back.Stacks; x++)
			{
				int end = x;
				while (Up(end))
					end++;
				if (end - x >= 60)
					Array.Fill(roofs, Math.Max(3, level - (main - top[(x + end) / 2])), x, end - x);
				x = Math.Max(x, end);
			}
			for (int x = 0; x < w; x++)
			{
				if (top[x] == none)
					continue;
				int roof = roofs[x];
				bool through = top[x] <= 20, door = !through && top[x] < main - 9 && Behind != Back.Stacks && Doorway(m, x);
				int foot = through ? main : top[x];
				for (int y = roof; y < foot; y++)
				{
					Color? c = door && y > main - 48 ? Hex(0x0b0a18) : WallAt(x, y - roof, main - roof, seed);
					// (A strip along the bottom, and the shadow it stands in)
					if (Behind != Back.Stacks && !door && foot - y <= 4 && foot >= main - 2)
						c = foot - y == 4 ? rim : near;
					if (c is Color to)
						Dot(x, y, to);
				}
				// Under something that sticks out over the back edge there's more of it
				for (int y = foot; y < main + 14; y++)
					if (!through && px[y * w + x].A == 0 && !on[y * w + x] && Enumerable.Range(y, 20).Any(i => i < h && on[i * w + x]) && WallAt(x, y - roof, main - roof, seed) is Color more)
						Dot(x, y, more);
				// Frost along the top, and it hangs over
				if (Behind == Back.Stacks)
					continue;
				int thick = 2 + (int)Math.Round(1.2 * Math.Sin(x * 0.13 + seed) + 0.9 * Math.Sin(x * 0.37));
				if (Luck(x / 3, seed) > 0.86f)
					thick += 2 + (int)(Luck(x / 3, seed + 1) * 4f) - Math.Abs(x % 3 - 1) * 2;
				for (int i = -1; i < Math.Max(1, thick); i++)
					Dot(x, roof + i, i < 1 ? snow : snowShade);
				// The end of a higher stretch has a side to it
				if (x > 0 && x < w - 1 && Math.Max(roofs[x - 1], roofs[x + 1]) > roof)
					for (int y = roof; y < level; y++)
						Dot(x, y, y == roof ? snow : rim);
			}
			// A path that goes out through it goes between two posts, and it's in their shade there
			for (int x = 1; x < w - 1; x++)
			{
				bool Out(int at) => top[at] != none && top[at] <= 20;
				if (Behind == Back.Stacks || !Out(x))
					continue;
				for (int y = level; y < main; y++)
					if (on[y * w + x])
						px[y * w + x] = Color.Lerp(px[y * w + x], Hex(0x1f3054), y < level + 6 ? 0.65f : 0.4f);
				foreach (int side in new[] { -1, 1 })
					if (!Out(x + side))
						for (int i = 0; i < 6; i++)
							for (int y = level - 5; y < main + 1; y++)
								if (x + side * i is int at && at >= 0 && at < w)
									px[y * w + at] = y < level - 2 ? snow : i is 0 or 5 ? Hex(0x0b0a18) : i == (side < 0 ? 4 : 1) ? Hex(0x7f95c8) : Hex(0x4a5c90);
			}
		}

		/// <summary>Is the bit of floor that sticks out at the back here a way out? It's dark in there, not more wall.</summary>
		private static bool Doorway(ChapterMap m, int x)
		{
			for (int y = 0; y < m.Height; y++)
				if (m.At((int)((x + 0.5f) * Grain / T), y) is char c && c != '#')
					return char.IsDigit(c);
			return false;
		}

		/// <summary>A wall, a drawn pixel at a time, from its top left. Null: one can see through it.</summary>
		private Color? WallAt(int x, int y, int tall, int seed)
		{
			switch (Behind)
			{
				case Back.Sheet:
					// Corrugated, bolted on in lengths
					if (y is 9 or 10 || y == tall - 12)
						return x % 16 == 7 && y != 10 ? Hex(0x7f95c8) : Hex(0x243055);
					return (x % 6) switch { 0 => Hex(0x4a5c90), 1 or 2 => Hex(0x3a4a7a), 3 => Hex(0x32406c), _ => Hex(0x2a365e) };
				case Back.Stacks:
				{
					// The next aisle's shelves, a long way up, and what's on them
					int bay = x / 38, ix = x % 38, shelf = y / 13, iy = y % 13;
					if (ix < 3)
						return ix == 0 ? Hex(0x3f5080) : Hex(0x2e3c66);
					if (iy >= 11)
						return iy == 11 ? Hex(0x3a4a78) : Hex(0x27345a);
					float luck = Luck(bay * 5 + (ix - 3) / 9 + seed, shelf + 3);
					int thing = (ix - 3) % 9, high = 4 + (int)(luck * 6f);
					if (luck < 0.25f || thing == 8 || 11 - iy > high)
						return Hex(0x111833);
					return 11 - iy == high ? Hex(0x33426e) : thing == 3 && luck > 0.6f ? Hex(0x5a3a60) : Hex(0x222d50);
				}
				case Back.Tiles:
				{
					int dado = tall * 2 / 5;
					if (y == dado || y == dado + 1)
						return y == dado ? Hex(0x8a78bc) : Hex(0x342b5c);
					if (y < dado)
						return (y + x / 40) % 11 == 6 && Luck(x / 5, y) > 0.75f ? Hex(0x4c4182) : Hex(0x54488c);
					int row = (y - dado - 2) / 8, ty = (y - dado - 2) % 8, tx = x % 9;
					if (ty == 7 || tx == 8)
						return Hex(0x362d60);
					return Luck(x / 9 + seed, row) > 0.9f ? Hex(0x5d4d90) : ty == 0 ? Hex(0x57498a) : Hex(0x483d78);
				}
				case Back.Boards:
				{
					int board = x / 10, bx = x % 10;
					if (y == 14 || y == 15)
						return y == 14 ? Hex(0x77659f) : Hex(0x3a2f5e);
					if (bx == 9)
						return Hex(0x382d5a);
					bool knot = Luck(board + seed, 21) > 0.6f && Math.Abs(bx - 4) + Math.Abs(y - 20 - (int)(Luck(board, 5) * 20f)) < 2;
					return knot ? Hex(0x3f3364) : bx == 0 ? Hex(0x63528c) : Luck(board + seed, 3) > 0.5f ? Hex(0x54467e) : Hex(0x4d4076);
				}
				case Back.Bricks:
				{
					int row = y / 6, bx = (x + row % 2 * 6) % 12;
					if (y % 6 == 5 || bx == 11)
						return Hex(0x37284f);
					return Luck((x + row % 2 * 6) / 12 + seed, row) switch { > 0.85f => Hex(0x6d4a72), < 0.2f => Hex(0x4b3560), _ => y % 6 == 0 ? Hex(0x634668) : Hex(0x573d64) };
				}
				case Back.Paper:
				{
					// Hers: stripes, and a small flower down every other one
					int sx = x % 18, dado = tall - 15;
					if (y >= dado)
						return y == dado ? Hex(0xa87a92) : sx % 9 == 0 ? Hex(0x4d2d49) : Hex(0x5d3955);
					bool light = sx < 9;
					if (light && Math.Abs(sx - 4) + Math.Abs(y % 13 - 6) < 2)
						return Hex(0xa87a92);
					return light ? Hex(0x744a66) : Hex(0x67405c);
				}
				default:
				{
					int cx = x % 27, cy = y % 17;
					if (cx == 26 || cy == 16)
						return Hex(0x1d2645);
					return (cx is 2 or 23) && (cy is 2 or 13) ? Hex(0x5c6da0) : cy == 0 || cx == 0 ? Hex(0x3a4872) : Hex(0x303c64);
				}
			}
		}

		/// <summary>With the light that lies on it.</summary>
		internal Color[] Lit(ChapterMap m, Color[] plain, float much)
		{
			if (m.Pools.Count == 0)
				return plain;
			(int w, int h) = Size(m);
			var px = (Color[])plain.Clone();
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
				{
					Color c = px[y * w + x];
					if (c.A == 0 || c == near || c == under || c == snowShade)
						continue;
					float most = 0f, least = 0f;
					foreach (Func<int, int, float> pool in m.Pools)
					{
						float v = pool((int)((x + 0.5f) * Grain), (int)((y + 0.5f) * Grain));
						(most, least) = (Math.Max(most, v), Math.Min(least, v));
					}
					if (least < 0f)
						px[y * w + x] = Color.Lerp(c, under, -least);
					else if (most > 0f)
						px[y * w + x] = Color.Lerp(c, Hex(0xeaf2ff), most * much);
				}
			return px;
		}

		/// <summary>The staff side with the heating on: all of the floor has gone a bit pink.</summary>
		private static bool Hot => DarkStory.Flags.Contains(HeatPuzzle.Heat);

		private Color Ground(ChapterMap m, int x, int y)
		{
			float mx = (x + 0.5f) * Grain, my = (y + 0.5f) * Grain;
			// (What's in it has edges that wander)
			char c = m.At((int)Math.Floor((mx + 2.4f * Math.Sin(y * 0.31f) + 1.2f * Math.Sin(y * 0.85f + 2f)) / T), (int)Math.Floor((my + 2f * Math.Sin(x * 0.25f)) / T));
			switch (c)
			{
				case 'u':
					// What was ice, with the heating on: water, a ripple here and there
					return y % 6 == 2 && (x + y * 7 + (int)(2f * Math.Sin(x * 0.4f))) % 23 < 8 ? Hex(0x7fb0d8) : (x + y * 3) % 41 == 0 ? Hex(0x34558c) : Hex(0x446aa3);
				case 'y':
					// Long scratches, all much the same way
					int run = (x + y * 2) % 37;
					return run == 0 && (y / 6 + x / 21) % 3 == 0 ? iceLight : run == 17 && (y / 5 + x / 15) % 4 == 1 ? iceDeep : ice;
				case 'n':
					return y % 7 == 3 && (x + y * 13) % 29 < 11 ? snow : Color.Lerp(floor, snow, 0.22f);
				case 'h':
					return (x + (int)(2.4f * Math.Sin(y * 0.45f))) % 10 == 4 && (y + x / 10 * 4) % 10 < 6 ? glow : Color.Lerp(floor, Hex(0xd8809a), 0.62f);
			}
			int step = Math.Clamp(1 + (int)Math.Floor(Math.Max(-9999f, mx - Glow + (my - 130f) * 0.5f) / 58f), 0, 3);
			Color Warm(Color a) => step > 0 ? Color.Lerp(a, Hex(0xe8b7c8), step * 0.16f) : Hot ? Color.Lerp(a, Hex(0xe08fa0), 0.3f) : a;
			if (Slabs > 0)
			{
				// Every other row half a slab along, and here and there a gap in the line where it has filled up
				int wide = (int)(Slabs / Grain), tall = wide * 2 / 5, row = y / tall, along = x + row % 2 * wide / 2;
				if ((y % tall == 0 || along % wide == 0) && Luck(x / 7, y / 7) > 0.18f)
					return Warm(scuff);
				if (Luck(along / wide, row + 60) > 0.7f)
					return Warm(Color.Lerp(floor, scuff, 0.45f));
			}
			// The odd dent
			int cx = x / 23, cy = y / 17;
			int ox = x - cx * 23 - (int)(Luck(cx, cy) * 14), oy = y - cy * 17 - (int)(Luck(cy, cx + 9) * 14);
			return Warm(Luck(cx + 5, cy + 3) > 0.72f && oy == 0 && ox >= 0 && ox < 3 + (int)(Luck(cx, cy + 40) * 4) ? scuff : floor);
		}
	}
}
