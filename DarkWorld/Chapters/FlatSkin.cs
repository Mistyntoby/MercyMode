using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using ReLogic.Content;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// A room the way Deltarune draws a small one: a plain floor of one colour, and nothing but black round it. What makes it
	/// a room is the big things in it (<see cref="ChapterMap.Stand"/>, <see cref="ChapterMap.Hang"/>).
	/// </summary>
	public sealed class FlatSkin : TileSkin
	{
		private const int T = DarkMap.Tile, Board = 10;
		private readonly Color floor, mark;

		/// <param name="mark">The odd scratch in the floor.</param>
		public FlatSkin(string path, Color floor, Color mark) : base(path) => (this.floor, this.mark) = (floor, mark);

		private static bool Open(ChapterMap m, int x, int y) => m.At(x, y) is not ('#' or '/');

		public override void Draw(ChapterMap m, Vector2 cam, Vector2 view, int age)
		{
			for (int y = 0; y < m.Height; y++)
				for (int x = 0; x < m.Width; x++)
				{
					float px = x * T, py = y * T;
					int n = (x * 37 + y * 61 + x * y * 7) % 97;
					if (m.At(x, y) == '/')
						// Each board ends where it likes
						for (int i = 0; i < T / Board; i++)
						{
							int w = 3 + (n * 5 + i * 11) % 15;
							DrDraw.Rect(Open(m, x - 1, y) ? px : px + T - w, py + i * Board, w, Board, floor);
						}
					if (!Open(m, x, y))
						continue;
					DrDraw.Rect(px, py, T, T, floor);
					if (n % 7 == 3)
						DrDraw.Rect(px + 2 + n % 11, py + 4 + n % 13, 6f, 1f, mark);
					// Its corners are a little round
					foreach ((int dx, int dy) in new[] { (-1, -1), (1, -1), (-1, 1), (1, 1) })
						if (y + dy < m.Height && m.At(x + dx, y) == '#' && m.At(x, y + dy) == '#')
						{
							DrDraw.Rect(dx < 0 ? px : px + T - 2, dy < 0 ? py : py + T - 1, 2f, 1f, Color.Black);
							DrDraw.Rect(dx < 0 ? px : px + T - 1, dy < 0 ? py : py + T - 2, 1f, 2f, Color.Black);
						}
				}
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

		public void Draw(Vector2 feet, bool lines)
		{
			sheet ??= ModContent.Request<Texture2D>("MercyMode/DarkWorld/Tiles/" + Path, AssetRequestMode.ImmediateLoad);
			Texture2D t = sheet.Value;
			int w = Deep > 0 ? t.Width / 2 : t.Width;
			DrDraw.Sb.Draw(t, new Vector2((float)Math.Round(feet.X - w / 4f), feet.Y - t.Height / 2f), new Rectangle(lines ? w : 0, 0, w, t.Height), Color.White, 0f, Vector2.Zero, 0.5f, SpriteEffects.None, 0f);
		}
	}
}
