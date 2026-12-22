using System;
using Microsoft.Xna.Framework;
using MercyMode.Battle;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// What Cyber World's sky draws besides its pictures, after obj_parallaxer_layer_cyber and obj_parallaxer_cyber_2
	/// (their numbers re-implemented): the green grid behind the city, the haze at its foot and the dark under it.
	/// Screens are given in map pixels, the numbers are the game's, in room pixels.
	/// </summary>
	public static class CyberSky
	{
		private const float Half = 0.5f;
		private static readonly Color Navy = new(0, 0, 128), Lime = new(0, 255, 0);

		private static void Box(float x0, float y0, float x1, float y1, Color c) => DrDraw.Rect(x0 * Half, y0 * Half, (x1 - x0) * Half, (y1 - y0) * Half, c);
		private static void Line(float x0, float y0, float x1, float y1, Color c) => DrDraw.Line(new Vector2(x0, y0) * Half, new Vector2(x1, y1) * Half, Half, c);

		/// <summary>Behind the buildings: a navy glow at the top, a fan of green lines and the rings that rise through it.</summary>
		public static void Grid(DarkMap map, RectangleF screen, int age)
		{
			float t = age / 2f, top = screen.Y / Half, left = screen.X / Half, right = (screen.X + screen.W) / Half, bottom = (screen.Y + screen.H) / Half;
			for (int i = 0; i < 19; i++)
				Box(left, top, right, top + i * 15f, Color.Lerp(Navy, Color.Black, i * 0.05f) * 0.1f);
			Color green = Lime * (0.5f + 0.1f * (float)Math.Sin(t / 12f));
			// The middle of the screen, falling a little behind the camera
			float mid = left * 0.95f + (right - left) / 2f;
			for (int i = 0; i < 8; i++)
				foreach (int side in new[] { 1, -1 })
					for (int j = 0; j < 5; j++)
					{
						float x0 = mid + side * i * j * j * 8f, x1 = mid + side * i * (j + 1) * (j + 1) * 8f, y = top + 320f - 70f * j;
						Line(x0, y, x1, y - 70f, green);
						Line(x0 - side, y, x1 - side, y - 70f, green);
					}
			for (int i = 0; i < 19; i++)
			{
				float at = Ring(i, t), wide = Math.Abs(420f - at / 2f), y0 = top + at, y1 = top + 600f;
				if (y0 > bottom)
					continue;
				Vector2 last = default;
				for (int k = 0; k <= 48; k++)
				{
					float a = MathHelper.TwoPi * k / 48f;
					var p = new Vector2(mid + wide * (float)Math.Cos(a), (y0 + y1) / 2f + (y1 - y0) / 2f * (float)Math.Sin(a));
					if (k > 0)
						Line(last.X, last.Y, p.X, p.Y, green);
					last = p;
				}
			}
			float height = map.PixelH / Half;
			Box(left, height - 240f, right, height, Color.Black);
		}

		/// <summary>
		/// How far down ring number i is after some frames. The game moves each one 0.5% of the way to -400 every frame, and
		/// back down by 14640 once it's past -100.
		/// </summary>
		private static float Ring(int i, float t)
		{
			const double far = 14640 + 300, near = 300;
			double rate = -Math.Log(0.995), round = Math.Log(far / near) / rate;
			double begun = Math.Log(far / (600.0 + 40 * i * i)) / rate;
			return (float)(far * Math.Exp(-rate * ((begun + t) % round)) - 400.0);
		}

		/// <summary>In front of the city: haze along the bottom of the screen, and in some rooms nothing but dark further down.</summary>
		public static void Haze(RectangleF screen, bool dark)
		{
			float top = screen.Y / Half, left = screen.X / Half, right = (screen.X + screen.W) / Half, bottom = (screen.Y + screen.H) / Half;
			Box(left, top + 360f - top / 40f, right, bottom, Color.Lerp(new Color(64, 64, 64), Navy, 0.3f));
			for (int i = 0; i < 6; i++)
				Box(left, top + 340f + i * 20f, right, bottom, Color.Black * 0.3f);
			if (!dark)
				return;
			// (1, 3 and 5 layers of a tile that's 20% black)
			Box(left, 244f, right, 280f, Color.Black * 0.2f);
			Box(left, 280f, right, 320f, Color.Black * 0.488f);
			Box(left, 320f, right, 360f, Color.Black * 0.672f);
			if (bottom > 360f)
				Box(left, 360f, right, bottom, Color.Black);
		}
	}
}
