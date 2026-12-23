using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// A room the way Deltarune draws a small one: a plain floor of one colour, and nothing but black round it. What makes it
	/// a room is the big things in it (<see cref="ChapterMap.Stand"/>, <see cref="ChapterMap.Hang"/>).
	/// The map's tiles only say roughly where the floor is: its edge is one bending line through them, a map pixel to a step.
	/// </summary>
	public class FlatSkin : TileSkin
	{
		private const int T = DarkMap.Tile;
		private readonly Color floor, mark, rim;

		private Texture2D drawn;
		private ChapterMap of;
		private int version;

		/// <summary>How far a corner is rounded off, and how far the edge wanders, in map pixels.</summary>
		public int Round { get; init; } = 17;
		public float Wander { get; init; } = 2.5f;

		/// <param name="mark">The odd scratch in the floor.</param>
		/// <param name="rim">Between the floor and the black, where the edge bends.</param>
		public FlatSkin(string path, Color floor, Color mark, Color rim) : base(path) => (this.floor, this.mark, this.rim) = (floor, mark, rim);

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
		}

		/// <summary>The whole floor, a pixel to a map pixel.</summary>
		private Color[] Paint(ChapterMap m)
		{
			int w = m.Width * T, h = m.Height * T;
			var on = new float[w * h];
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
				{
					// (Slow waves of different lengths, so no two stretches of an edge are the same)
					float dx = Wander * ((float)Math.Sin(y * 0.047f + 1.3f) + 0.6f * (float)Math.Sin(y * 0.113f + x * 0.021f)), dy = Wander * 0.6f * (float)Math.Sin(x * 0.041f + 0.7f);
					int tx = (int)Math.Floor((x + dx) / T), ty = Math.Clamp((int)Math.Floor((y + dy) / T), 0, m.Height - 1);
					on[y * w + x] = Floor(m.At(tx, ty)) ? 1f : 0f;
				}
			on = Soften(Soften(on, w, h), w, h);
			var paint = new Color[w * h];
			bool On(int x, int y) => on[Math.Clamp(y, 0, h - 1) * w + Math.Clamp(x, 0, w - 1)] > 0.5f;
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
				{
					if (On(x, y))
						paint[y * w + x] = Texel(m, x, y);
					// The pixel in the crook of a step
					else if ((On(x - 1, y) || On(x + 1, y)) && (On(x, y - 1) || On(x, y + 1)))
						paint[y * w + x] = rim;
				}
			for (int ty = 0; ty < m.Height; ty++)
				for (int tx = 0; tx < m.Width; tx++)
				{
					// (Scrambled well: anything regular in here shows as a grid)
					uint n = (uint)(tx * 73856093 ^ ty * 19349663 ^ m.Name.Length * 83492791);
					n = (n ^ n >> 13) * 1274126177u;
					n ^= n >> 16;
					int px = tx * T + (int)(n >> 3) % 17, py = ty * T + (int)(n >> 9) % 19;
					if (n % 8 != 3)
						continue;
					for (int i = 0; i < 3 + (int)(n >> 15) % 5; i++)
						if (On(px + i - 3, py) && On(px + i + 3, py) && px + i < w && py < h)
							paint[(py + (i > 4 ? 1 : 0)) * w + px + i] = mark;
				}
			return paint;
		}

		private static bool Floor(char c) => c != '#';

		/// <summary>The floor's own colour at a map pixel; a skin with a pattern changes it.</summary>
		protected virtual Color Texel(ChapterMap m, int x, int y) => floor;

		private float[] Soften(float[] a, int w, int h)
		{
			var across = new float[a.Length];
			var down = new float[a.Length];
			int r = Round / 2;
			for (int y = 0; y < h; y++)
			{
				float sum = 0f;
				for (int i = -r - 1; i < r; i++)
					sum += a[y * w + Math.Clamp(i, 0, w - 1)];
				for (int x = 0; x < w; x++)
				{
					sum += a[y * w + Math.Min(x + r, w - 1)] - a[y * w + Math.Max(x - r - 1, 0)];
					across[y * w + x] = sum / (r * 2 + 1);
				}
			}
			for (int x = 0; x < w; x++)
			{
				float sum = 0f;
				for (int i = -r - 1; i < r; i++)
					sum += across[Math.Clamp(i, 0, h - 1) * w + x];
				for (int y = 0; y < h; y++)
				{
					sum += across[Math.Min(y + r, h - 1) * w + x] - across[Math.Max(y - r - 1, 0) * w + x];
					down[y * w + x] = sum / (r * 2 + 1);
				}
			}
			return down;
		}
	}

	/// <summary>
	/// A big thing in a room: a picture in DarkWorld/Tiles, a pixel of it a map pixel. One that can stand in a room has a
	/// second picture beside the first, of only its lines.
	/// </summary>
	/// <param name="Width">How wide it stands, in map pixels.</param>
	/// <param name="Deep">How much floor it takes, from its foot up. 0: it's flat.</param>
	public sealed record RoomPiece(string Path, int Width = 0, int Deep = 0)
	{
		private Asset<Texture2D> sheet;

		/// <param name="until">Nothing of it below here.</param>
		public void Draw(Vector2 feet, bool lines, float until = float.MaxValue)
		{
			sheet ??= ModContent.Request<Texture2D>("MercyMode/DarkWorld/Tiles/" + Path, AssetRequestMode.ImmediateLoad);
			Texture2D t = sheet.Value;
			int w = Deep > 0 ? t.Width / 2 : t.Width;
			DrDraw.Sb.Draw(t, new Vector2((float)Math.Round(feet.X - w / 4f), feet.Y - t.Height / 2f), new Rectangle(lines ? w : 0, 0, w, (int)Math.Min(t.Height, (until - feet.Y) * 2f + t.Height)), Color.White, 0f, Vector2.Zero, 0.5f, SpriteEffects.None, 0f);
		}
	}
}
