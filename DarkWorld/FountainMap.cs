using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using MercyMode.Deltarune;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// The Dark Fountain, one screen big, after obj_darkfountain (its numbers re-implemented, its pictures from the player's
	/// install). The game only uses its room for cutscenes and has no walls there, so where one can walk is ours: its floor.
	/// </summary>
	public sealed class FountainMap : DarkMap
	{
		private static readonly string[] Pictures = { "bg_fountain1", "spr_fountainedge", "spr_fountainbottom" };
		private const float Half = 0.5f;
		/// <summary>The fountain, in room pixels: between its sides, and where its foot meets the floor (which is as wide as the room).</summary>
		private const int Left = 200, Right = 440, Foot = 280, Wide = 640;

		private readonly Dictionary<string, RawSprite> sprites = new();
		private readonly Dictionary<string, Texture2D> textures = new();

		private FountainMap() { }

		/// <summary>Null if this version of the game doesn't have the pictures.</summary>
		public static FountainMap Read(DataWin data, string name, string back, string backMarker, DarkTrack music)
		{
			var map = new FountainMap { Name = name, PixelW = 320f, PixelH = 240f, Music = music };
			foreach (string p in Pictures)
			{
				RawSprite s = data.ReadSprite(p);
				if (s == null || s.Frames.Count == 0)
					return null;
				map.sprites[p] = s;
			}
			data.ClearPageCache();
			map.Arrivals["in"] = new Vector2(160f, 222f);
			map.Exits.Add(new DarkExit(new RectangleF(0f, 236f, Wide * Half, 4f), back, backMarker));
			map.Things.Add(new DarkThing(ThingKind.Fountain, new RectangleF(Left * Half, 100f, (Right - Left) * Half, 46f)));
			return map;
		}

		public override bool Blocked(RectangleF r) => r.X < 0f || r.X + r.W > Wide * Half || r.Y < Foot * Half + 6f || r.Y + r.H > PixelH;

		/// <summary>GameMaker's make_color_hsv: all three from 0 to 255.</summary>
		public static Color Hsv(float h, float s, float v)
		{
			h = (h % 255f + 255f) % 255f / 255f * 6f;
			s = MathHelper.Clamp(s, 0f, 255f) / 255f;
			v = MathHelper.Clamp(v, 0f, 255f) / 255f;
			float f = h - (float)Math.Floor(h), p = v * (1f - s), q = v * (1f - s * f), t = v * (1f - s * (1f - f));
			return new Color((int)h switch
			{
				0 => new Vector3(v, t, p),
				1 => new Vector3(q, v, p),
				2 => new Vector3(p, v, t),
				3 => new Vector3(p, q, v),
				4 => new Vector3(t, p, v),
				_ => new Vector3(v, p, q),
			});
		}

		private Texture2D Texture(string name)
		{
			if (!textures.TryGetValue(name, out Texture2D t))
				textures[name] = t = DeltaruneAssets.MakeTexture(sprites[name].Frames[0]);
			return t;
		}

		/// <summary>In room pixels, like draw_sprite_ext at double size.</summary>
		private void Put(string name, float x, float y, Color color)
		{
			RawSprite s = sprites[name];
			DrDraw.Sb.Draw(Texture(name), new Vector2(x, y) * Half, null, color, 0f, new Vector2(s.OriginX, s.OriginY), 1f, SpriteEffects.None, 0f);
		}

		private static void Box(float x0, float y0, float x1, float y1, Color c) => DrDraw.Rect(x0 * Half, y0 * Half, (x1 - x0) * Half, (y1 - y0) * Half, c);

		public override void Draw(Vector2 cam, Vector2 view, int age)
		{
			// The game's frames, in halves so it moves every tick
			float t = 100f + age / 2f;
			Color main = Hsv(t / 4f, 160f + 60f * (float)Math.Sin(t / 32f), 255f), floor = Hsv(t / 4f, 255f, 60f + 40f * (float)Math.Sin(t / 16f));
			Box(0, 0, 640, 480, floor);
			// Two sheets of the same pattern sliding past each other
			RawSprite sheet = sprites["bg_fountain1"];
			float w = sheet.Width * 2f, h = sheet.Height * 2f;
			foreach ((float dir, float alpha) in new[] { (-1f, 0.7f), (1f, 0.3f) })
			{
				float ox = (dir * t % w + w) % w - w, oy = (dir * t % h + h) % h - h;
				for (float y = oy; y < Foot; y += h)
					for (float x = ox; x < 640f; x += w)
						// (The sides are painted over; only what's between them shows)
						if (x < 420f && x + w > 220f)
							DrDraw.Sb.Draw(Texture("bg_fountain1"), new Vector2(x, y) * Half, null, main * alpha, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
			}
			Box(0, 0, 220, Foot, Color.Black);
			Box(420, 0, 640, Foot, Color.Black);
			float rise = -(t * 2.5f % 280f), sway = 12f * (float)Math.Sin(t / 16f);
			for (float y = rise; y < Foot; y += 280f)
			{
				Put("spr_fountainedge", 220f - sway, y, main * 0.5f);
				Put("spr_fountainedge", 220f + sway, y, main * 0.5f);
				Put("spr_fountainedge", 220f, y, main);
			}
			// (The sheets and edges hang below the fountain's foot: the floor covers that)
			Box(0, Foot, 640, 480, floor);
			float bob = (float)Math.Sin(t / 16f);
			Put("spr_fountainbottom", 220f, -8f + 8f * bob, main * 0.3f);
			Put("spr_fountainbottom", 220f, -4f + 4f * bob, main * 0.5f);
			Put("spr_fountainbottom", 220f, 0f, main);
			// Past the room's edges on a wide screen (the sheets reach out there)
			Box(-640f, 0f, 0f, 480f, Color.Black);
			Box(Wide, 0f, Wide + 640f, 480f, Color.Black);
		}

		public override void DrawOver(Vector2 cam, Vector2 view, Vector2 player, int age) { }

		public override void Dispose()
		{
			foreach (Texture2D t in textures.Values)
				t.Dispose();
			textures.Clear();
		}
	}
}
