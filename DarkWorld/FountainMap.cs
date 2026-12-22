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

		/// <summary>One of our own, without any of the game's pictures, to seal a fountain in front of.</summary>
		public static FountainMap Plain()
		{
			var map = new FountainMap { Name = "seal", PixelW = 320f, PixelH = 240f };
			map.Start = map.Arrivals["in"] = new Vector2(160f, 222f);
			return map;
		}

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
			FountainLook look = DarkSeal.Look ?? FountainLook.At(age);
			float t = look.Time;
			Color main = look.Colour, floor = look.Floor;
			Box(0, 0, 640, 480, floor);
			float rise = -(look.Rise * 40f % 280f), sway = 12f * (float)Math.Sin(t / 16f);
			if (sprites.Count == 0)
			{
				PlainFountain(main, rise, sway, look.Inside);
				Box(0, Foot, 640, 480, floor);
				return;
			}
			// Two sheets of the same pattern sliding past each other
			RawSprite sheet = sprites["bg_fountain1"];
			float w = sheet.Width * 2f, h = sheet.Height * 2f;
			foreach ((float dir, float across, float alpha) in new[] { (-1f, -t, 0.7f), (1f, look.Across, 0.3f) })
			{
				float ox = (across % w + w) % w - w, oy = (dir * t % h + h) % h - h;
				for (float y = oy; y < Foot; y += h)
					for (float x = ox; x < 640f; x += w)
						// (The sides are painted over; only what's between them shows)
						if (x < 420f && x + w > 220f)
							DrDraw.Sb.Draw(Texture("bg_fountain1"), new Vector2(x, y) * Half, null, main * (alpha * look.Inside), 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
			}
			Box(0, 0, 220, Foot, Color.Black);
			Box(420, 0, 640, Foot, Color.Black);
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

		/// <summary>A column of light with waves going up it, swaying at the sides.</summary>
		private static void PlainFountain(Color main, float rise, float sway, float inside)
		{
			Box(0, 0, 640, Foot, Color.Black);
			Box(220, 0, 420, Foot, main * (0.35f * inside));
			for (float y = rise; y < Foot; y += 28f)
			{
				float wave = 10f * (float)Math.Sin(y / 40f);
				Box(240f + wave, y, 400f + wave, Math.Min(Foot, y + 10f), main * (0.35f * inside));
			}
			for (int side = -1; side <= 1; side += 2)
				for (int i = -1; i <= 1; i++)
				{
					float x = 320f + side * 100f + i * sway;
					Box(x - 8f, 0f, x + 8f, Foot, main * (i == 0 ? 1f : 0.5f));
				}
			Box(212f, Foot - 12f, 428f, Foot, main);
		}

		public override void DrawOver(Vector2 cam, Vector2 view, Vector2 player, int age) { }

		public override void Dispose()
		{
			foreach (Texture2D t in textures.Values)
				t.Dispose();
			textures.Clear();
		}
	}

	/// <summary>Where obj_darkfountain is in its colours and its movement.</summary>
	public sealed class FountainLook
	{
		/// <summary>siner and hscroll: they run together until it's being sealed.</summary>
		public float Time, Across;
		/// <summary>bgsiner: 7 is once around.</summary>
		public float Rise;
		/// <summary>eyebody: how much shows between its sides.</summary>
		public float Inside = 1f;
		/// <summary>adjust: 0 as usual, 1 its colours draining to white, 2 slowing to a stop on a white floor.</summary>
		public int Part;
		private float slow;
		private Vector3 colour, floor;

		public Color Colour => new(colour);
		public Color Floor => new(floor);

		/// <summary>As it usually is, this many ticks in (two to one of the game's frames).</summary>
		public static FountainLook At(int ticks)
		{
			float t = 100f + ticks / 2f;
			return new FountainLook
			{
				Time = t,
				Across = t,
				Rise = t * 0.0625f,
				colour = FountainMap.Hsv(t / 4f, 160f + 60f * (float)Math.Sin(t / 32f), 255f).ToVector3(),
				floor = FountainMap.Hsv(t / 4f, 255f, 60f + 40f * (float)Math.Sin(t / 16f)).ToVector3(),
			};
		}

		/// <summary>Part of a frame, while it's being sealed (before that it keeps the colours it had).</summary>
		public void Step(float frame)
		{
			static float Toward(float part, float frame) => 1f - (float)Math.Pow(1f - part, frame);
			Time += frame;
			Across += frame;
			if (Part == 0)
			{
				colour = FountainMap.Hsv(Time / 4f, 160f + 60f * (float)Math.Sin(Time / 32f), 255f).ToVector3();
				floor = FountainMap.Hsv(Time / 4f, 255f, 60f + 40f * (float)Math.Sin(Time / 16f)).ToVector3();
			}
			else if (Part == 1)
			{
				colour = Vector3.Lerp(colour, Vector3.One, Toward(0.06f, frame));
				floor = Vector3.Lerp(floor, Vector3.Zero, Toward(0.06f, frame));
				Inside *= (float)Math.Pow(0.98f, frame);
			}
			else
			{
				slow = Math.Min(1f, slow + 0.02f * frame);
				Time -= slow * frame;
				Rise -= slow / 16f * frame;
				floor = Vector3.Lerp(floor, Vector3.One, Toward(0.03f, frame));
			}
			Rise += 0.0625f * frame;
		}
	}
}
