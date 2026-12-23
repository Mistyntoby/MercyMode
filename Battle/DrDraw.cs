using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent;
using MercyMode.Deltarune;

namespace MercyMode.Battle
{
	/// <summary>
	/// Drawing in Deltarune's 640x480 space. The sprite batch is begun with a matrix that maps it onto the
	/// screen, so every coordinate here is a Deltarune pixel.
	/// </summary>
	public static class DrDraw
	{
		public static SpriteBatch Sb;
		/// <summary>The battle screen's transform the batch is begun with (for switching blend modes mid-draw).</summary>
		public static Matrix Transform = Matrix.Identity;

		/// <summary>Draws with additive blending (glows), then goes back to the battle's normal batch.</summary>
		public static void Additive(Action draw, SamplerState sampler = null)
		{
			if (Sb == null)
				return;
			Sb.End();
			Sb.Begin(SpriteSortMode.Deferred, BlendState.Additive, sampler ?? SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Transform);
			try
			{
				draw();
			}
			finally
			{
				Sb.End();
				Sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Transform);
			}
		}

		/// <summary>
		/// For looking at a room without a screen (the lab, tools/art/room_preview.py): while this is there, what would be drawn is
		/// written down in it instead.
		/// </summary>
		internal static List<string> Traced;
		internal static void Trace(params object[] what) => Traced.Add(string.Join(" ", what.Select(o => o is float f ? f.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) : o.ToString())));

		private static Texture2D glow;

		/// <summary>A soft round glow (made once): bright in the middle, fading to nothing at the edge.</summary>
		public static void Glow(Vector2 at, float radius, Color color)
		{
			if (Main.dedServ || radius <= 0f)
				return;
			if (glow == null || glow.IsDisposed)
			{
				const int size = 64;
				glow = new Texture2D(Main.instance.GraphicsDevice, size, size);
				var data = new Color[size * size];
				for (int y = 0; y < size; y++)
					for (int x = 0; x < size; x++)
					{
						float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(size / 2f)) / (size / 2f);
						float a = MathHelper.Clamp(1f - d, 0f, 1f);
						a *= a;
						data[y * size + x] = Color.White * a;
					}
				glow.SetData(data);
			}
			Sb.Draw(glow, at, null, color, 0f, new Vector2(32f), radius / 32f, SpriteEffects.None, 0f);
		}

		private static Texture2D ball;

		/// <summary>
		/// A shaded round bullet (made once, so it never depends on the Deltarune files): a dark rim, a lit body and a
		/// highlight, tinted by <paramref name="color"/>.
		/// </summary>
		public static void Ball(Vector2 at, float radius, Color color)
		{
			if (Main.dedServ || radius <= 0f)
				return;
			if (ball == null || ball.IsDisposed)
			{
				const int size = 16;
				ball = new Texture2D(Main.instance.GraphicsDevice, size, size);
				var data = new Color[size * size];
				var c = new Vector2(size / 2f);
				for (int y = 0; y < size; y++)
					for (int x = 0; x < size; x++)
					{
						var p = new Vector2(x + 0.5f, y + 0.5f);
						float d = Vector2.Distance(p, c) / (size / 2f);
						if (d > 1f)
							continue;
						// Lit from the top left; the rim darker, a small bright spot
						float light = 1f - Vector2.Distance(p, c + new Vector2(-2.5f, -2.5f)) / size;
						byte v = d > 0.82f ? (byte)90 : (byte)MathHelper.Clamp(150 + light * 140f, 0f, 255f);
						if (Vector2.Distance(p, c + new Vector2(-2.5f, -2.5f)) < 1.6f)
							v = 255;
						data[y * size + x] = new Color(v, v, v, (byte)255);
					}
				ball.SetData(data);
			}
			Sb.Draw(ball, at, null, color, 0f, new Vector2(8f), radius / 8f, SpriteEffects.None, 0f);
		}

		private static readonly Rectangle Pixel = new(0, 0, 1, 1);

		public static void Rect(float x, float y, float w, float h, Color color)
		{
			if (w <= 0 || h <= 0)
				return;
			if (Traced != null)
			{
				Trace("rect", x, y, w, h, color.PackedValue);
				return;
			}
			Sb.Draw(TextureAssets.MagicPixel.Value, new Vector2(x, y), Pixel, color, 0f, Vector2.Zero, new Vector2(w, h), SpriteEffects.None, 0f);
		}

		/// <summary>A straight line of some thickness from a to b (beams, telegraphs).</summary>
		public static void Line(Vector2 a, Vector2 b, float thickness, Color color)
		{
			Vector2 d = b - a;
			float length = d.Length();
			if (length <= 0f || thickness <= 0f)
				return;
			if (Traced != null)
			{
				Trace("line", a.X, a.Y, b.X, b.Y, thickness, color.PackedValue);
				return;
			}
			Sb.Draw(TextureAssets.MagicPixel.Value, a, Pixel, color, (float)Math.Atan2(d.Y, d.X), new Vector2(0f, 0.5f),
				new Vector2(length, thickness), SpriteEffects.None, 0f);
		}

		/// <summary>GameMaker's draw_rectangle(..., outline = true) with a 1 px line, or thicker.</summary>
		public static void Outline(float x, float y, float w, float h, Color color, float t = 1f)
		{
			Rect(x, y, w, t, color);
			Rect(x, y + h - t, w, t, color);
			Rect(x, y, t, h, color);
			Rect(x + w - t, y, t, h, color);
		}

		/// <summary>Draws a Deltarune sprite like draw_sprite_ext. Returns false if it isn't loaded.</summary>
		public static bool Sprite(string name, int frame, float x, float y, Color color, float scale = 1f, float rotation = 0f, float alpha = 1f)
		{
			DrSprite s = DeltaruneAssets.Sprite(name);
			if (s == null)
				return false;
			Sb.Draw(s.Frame(frame), new Vector2(x, y), null, color * alpha, rotation, s.Origin, scale, SpriteEffects.None, 0f);
			return true;
		}

		public static bool Sprite(string name, int frame, float x, float y, Color color, Vector2 scale, float rotation = 0f, float alpha = 1f)
		{
			DrSprite s = DeltaruneAssets.Sprite(name);
			if (s == null)
				return false;
			Sb.Draw(s.Frame(frame), new Vector2(x, y), null, color * alpha, rotation, s.Origin, scale, SpriteEffects.None, 0f);
			return true;
		}

		/// <summary>Draws part of a sprite frame (for bars that fill up).</summary>
		public static bool SpritePart(string name, int frame, float x, float y, Rectangle source, Color color)
		{
			DrSprite s = DeltaruneAssets.Sprite(name);
			if (s == null)
				return false;
			Sb.Draw(s.Frame(frame), new Vector2(x + source.X, y + source.Y) - s.Origin, source, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
			return true;
		}

		// 7x6 heart for when the real sprites aren't there
		private static readonly string[] HeartShape = {
			".XX.XX.",
			"XXXXXXX",
			"XXXXXXX",
			".XXXXX.",
			"..XXX..",
			"...X...",
		};

		/// <summary>Fallback heart, top-left at (x, y), size x size.</summary>
		public static void HeartShapeAt(float x, float y, float size, Color color)
		{
			float px = size / 7f;
			for (int row = 0; row < HeartShape.Length; row++)
				for (int col = 0; col < HeartShape[row].Length; col++)
					if (HeartShape[row][col] == 'X')
						Rect(x + col * px, y + row * px + px * 0.5f, px, px, color);
		}

		// ---- text ----

		public const string BigFont = "fnt_mainbig";
		public const string SmallFont = "fnt_main";

		/// <summary>Height of one line of text in a font, in Deltarune pixels.</summary>
		public static int LineHeight(string font)
		{
			DrFont f = DeltaruneAssets.Font(font);
			if (f != null)
				return f.LineHeight;
			return font == BigFont ? 32 : 16;
		}

		private static float FallbackScale(string font) => font == BigFont ? 1.05f : 0.55f;

		public static float Measure(string text, string font)
		{
			DrFont f = DeltaruneAssets.Font(font);
			if (f == null)
			{
				// No fonts on a dedicated server (the headless lab): a fixed width per character
				if (Main.dedServ)
					return text.Length * (font == BigFont ? 16f : font == BubbleFont ? 9f : 8f);
				return FontAssets.MouseText.Value.MeasureString(text).X * FallbackScale(font);
			}
			float w = 0;
			foreach (char c in text)
				if (f.Glyphs.TryGetValue(c, out var g))
					w += g.Shift;
			return w;
		}

		/// <summary>Draws text like draw_text with the given Deltarune font. '\n' starts a new line.</summary>
		/// <summary>Text fading from one colour to another along it (a name that's both spareable and TIRED).</summary>
		public static void GradientText(string text, float x, float y, Color from, Color to, string font = BigFont, float scale = 1f)
		{
			if (string.IsNullOrEmpty(text))
				return;
			for (int i = 0; i < text.Length; i++)
			{
				float cx = x + Measure(text.Substring(0, i), font) * scale;
				Color c = Color.Lerp(from, to, text.Length > 1 ? i / (float)(text.Length - 1) : 0f);
				Text(text[i].ToString(), cx, y, c, font, scale);
			}
		}

		public static void Text(string text, float x, float y, Color color, string font = BigFont, float scale = 1f)
		{
			DrFont f = DeltaruneAssets.Font(font);
			if (f == null)
			{
				float s = FallbackScale(font) * scale;
				int line = 0;
				foreach (string l in text.Split('\n'))
				{
					Sb.DrawString(FontAssets.MouseText.Value, l, new Vector2(x, y + line * LineHeight(font) * scale), color, 0f, Vector2.Zero, s, SpriteEffects.None, 0f);
					line++;
				}
				return;
			}

			float cx = x, cy = y;
			foreach (char c in text)
			{
				if (c == '\n')
				{
					cx = x;
					cy += f.LineHeight * scale;
					continue;
				}
				if (!f.Glyphs.TryGetValue(c, out var g) && !f.Glyphs.TryGetValue('?', out g))
					continue;
				if (g.Width > 0 && g.Height > 0)
					Sb.Draw(f.Texture, new Vector2(cx + g.Offset * scale, cy), new Rectangle(g.X, g.Y, g.Width, g.Height), color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
				cx += g.Shift * scale;
			}
		}

		/// <summary>The enemies' speech bubble font.</summary>
		public const string BubbleFont = "fnt_dotumche";

		// Deltarune's text writer (obj_writer): every letter takes the same width, whatever the letter (scr_texttype)
		/// <summary>Writer spacing for the big font: a letter's width, and a line's height in battle and in the Dark World.</summary>
		public const float WriterH = 16f, BattleWriterV = 28f, DarkWriterV = 36f;
		/// <summary>Letters to a line in a text box (obj_writer's charline).</summary>
		public const int WriterColumns = 33;

		/// <summary>
		/// Text the way Deltarune's writer types it: evenly spaced letters, each with the one-pixel grey-to-navy shadow
		/// under it. Only the first <paramref name="shown"/> characters are drawn.
		/// </summary>
		public static void Write(string text, int shown, float x, float y, Color color, float hspace = WriterH, float vspace = BattleWriterV)
		{
			shown = Math.Min(shown, text.Length);
			DrFont f = DeltaruneAssets.Font(BigFont);
			if (f == null)
			{
				// Terraria's font isn't made for even spacing: its own, on the writer's lines
				string[] lines = text.Substring(0, Math.Max(0, shown)).Split('\n');
				for (int i = 0; i < lines.Length; i++)
					Text(lines[i], x, y + i * vspace, color);
				return;
			}
			Texture2D shadow = ShadowOf(f);
			float cx = x, cy = y;
			for (int i = 0; i < shown; i++)
			{
				if (text[i] == '\n')
				{
					cx = x;
					cy += vspace;
					continue;
				}
				if ((f.Glyphs.TryGetValue(text[i], out var g) || f.Glyphs.TryGetValue('?', out g)) && g.Width > 0 && g.Height > 0)
				{
					var src = new Rectangle(g.X, g.Y, g.Width, g.Height);
					Sb.Draw(shadow, new Vector2(cx + g.Offset + 1f, cy + 1f), src, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
					Sb.Draw(f.Texture, new Vector2(cx + g.Offset, cy), src, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
				}
				cx += hspace;
			}
		}

		/// <summary>The font recoloured for the writer's shadow: dark grey at the top of each letter to navy at the bottom.</summary>
		private static Texture2D ShadowOf(DrFont f)
		{
			if (f.Shadow != null && !f.Shadow.IsDisposed)
				return f.Shadow;
			int w = f.Texture.Width, h = f.Texture.Height;
			var from = new Color[w * h];
			var to = new Color[w * h];
			f.Texture.GetData(from);
			foreach (var g in f.Glyphs.Values)
				for (int gy = 0; gy < g.Height && g.Y + gy < h; gy++)
				{
					Color c = Color.Lerp(new Color(64, 64, 64), new Color(0, 0, 128), gy / (float)Math.Max(1, g.Height - 1));
					for (int gx = 0; gx < g.Width && g.X + gx < w; gx++)
					{
						int at = (g.Y + gy) * w + g.X + gx;
						to[at] = c * (from[at].A / 255f);
					}
				}
			f.Shadow = new Texture2D(Main.graphics.GraphicsDevice, w, h);
			f.Shadow.SetData(to);
			return f.Shadow;
		}

		/// <summary>Whether the writer's voice sounds on this letter (scr_textsound skips spaces and punctuation).</summary>
		public static bool WriterSounds(char c) => " \n^!.?,:/\\|*".IndexOf(c) < 0;

		/// <summary>
		/// Breaks text into lines of at most <paramref name="columns"/> letters, like the writer: once a "*" has been
		/// written, every line that doesn't start with its own is indented under the words.
		/// </summary>
		public static string WrapColumns(string text, int columns)
		{
			var result = new StringBuilder();
			bool aster = false;
			foreach (string paragraph in text.Split('\n'))
			{
				if (result.Length > 0)
					result.Append('\n');
				bool own = paragraph.StartsWith("*");
				string line = aster && !own ? "  " : "";
				aster |= own;
				bool empty = true;
				foreach (string word in paragraph.Split(' '))
				{
					if (empty)
						line += word;
					else if (line.Length + 1 + word.Length <= columns)
						line += " " + word;
					else
					{
						result.Append(line).Append('\n');
						line = (aster ? "  " : "") + word;
					}
					empty = false;
				}
				result.Append(line);
			}
			return result.ToString();
		}

		/// <summary>
		/// The Dark World's text box frame (scr_darkbox) around x0,y0 to x1,y1, with the jewels in its corners turning. A
		/// plain white border when the sprites aren't there.
		/// </summary>
		public static void DarkBox(float x0, float y0, float x1, float y1, int jewel)
		{
			DrSprite top = DeltaruneAssets.Sprite("spr_textbox_top"), left = DeltaruneAssets.Sprite("spr_textbox_left"),
				corner = DeltaruneAssets.Sprite("spr_textbox_topleft");
			if (top == null || left == null || corner == null)
			{
				Rect(x0 + 8, y0 + 8, x1 - x0 - 16, y1 - y0 - 16, Color.Black);
				Outline(x0 + 8, y0 + 8, x1 - x0 - 16, y1 - y0 - 16, Color.White, 6f);
				return;
			}
			Rect(x0 + 14, y0 + 14, x1 - x0 - 27, y1 - y0 - 27, Color.Black);
			float w = Math.Max(0f, x1 - x0 - 63), h = Math.Max(0f, y1 - y0 - 63);
			void Part(Texture2D t, float x, float y, Vector2 scale, SpriteEffects flip) =>
				Sb.Draw(t, new Vector2(x, y), null, Color.White, 0f, Vector2.Zero, scale, flip, 0f);
			Texture2D t0 = top.Frame(0), l0 = left.Frame(0), c0 = corner.Frame(jewel);
			float right = x1 + 1 - 32, bottom = y1 + 1 - 32;
			Part(t0, x0 + 32, y0, new Vector2(w / t0.Width, 2f), SpriteEffects.None);
			Part(t0, x0 + 32, bottom, new Vector2(w / t0.Width, 2f), SpriteEffects.FlipVertically);
			Part(l0, x0, y0 + 32, new Vector2(2f, h / l0.Height), SpriteEffects.None);
			Part(l0, right, y0 + 32, new Vector2(2f, h / l0.Height), SpriteEffects.FlipHorizontally);
			Part(c0, x0, y0, new Vector2(2f), SpriteEffects.None);
			Part(c0, right, y0, new Vector2(2f), SpriteEffects.FlipHorizontally);
			Part(c0, x0, bottom, new Vector2(2f), SpriteEffects.FlipVertically);
			Part(c0, right, bottom, new Vector2(2f), SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically);
		}

		/// <summary>Breaks text into lines no wider than maxWidth, keeping existing line breaks.</summary>
		public static string Wrap(string text, float maxWidth, string font = BigFont)
		{
			var result = new StringBuilder();
			foreach (string paragraph in text.Split('\n'))
			{
				if (result.Length > 0)
					result.Append('\n');
				// Continuation lines of a "* " line are indented like Deltarune's
				string indent = paragraph.StartsWith("* ") ? "  " : "";
				var line = new StringBuilder();
				foreach (string word in paragraph.Split(' '))
				{
					string candidate = line.Length == 0 ? word : line + " " + word;
					if (line.Length > 0 && Measure(candidate, font) > maxWidth)
					{
						result.Append(line).Append('\n');
						line.Clear().Append(indent).Append(word);
					}
					else
					{
						line.Clear().Append(candidate);
					}
				}
				result.Append(line);
			}
			return result.ToString();
		}

		/// <summary>Big damage numbers from spr_numbersfontbig (digits 0-9), or the font as a fallback.</summary>
		public static void Number(int value, float centerX, float y, Color color, float alpha = 1f)
		{
			string s = value.ToString();
			DrSprite digits = DeltaruneAssets.Sprite("spr_numbersfontbig");
			if (digits == null || digits.Frames.Length < 10)
			{
				Text(s, centerX - Measure(s, BigFont) / 2f, y, color * alpha);
				return;
			}
			float w = digits.Width * s.Length;
			float x = centerX - w / 2f;
			foreach (char c in s)
			{
				Sb.Draw(digits.Frame(c - '0'), new Vector2(x, y), null, color * alpha, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
				x += digits.Width;
			}
		}
	}
}
