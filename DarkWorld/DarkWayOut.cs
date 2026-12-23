using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using MercyMode.Deltarune;
using Terraria;
using Terraria.ID;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// The way back up without sealing anything: the pillar of light in the game's Dark Worlds (chapter 5's obj_dw_leave, its
	/// numbers re-implemented), where they landed in the first room. Z in it: they step to its middle, sink a little, rise
	/// faster and faster out of the top of the screen, and it all goes white. The room above fades in out of the white.
	/// It's counted in the game's frames, 30 a second, in halves. In the game touching it is enough; here it stands in the
	/// way of the rest of the room, so it takes a key, and a question while they're still where they landed.
	/// </summary>
	public static class DarkWayOut
	{
		/// <summary>The question is on screen.</summary>
		public static bool Asking;
		/// <summary>On their way up: nothing else moves, and only this draws them.</summary>
		public static bool Rising { get; private set; }

		private static int ticks;
		private static Vector2 from;

		private const int StepTicks = 22;
		/// <summary>Half the pillar's foot, and how far the pillar goes up from the middle of it.</summary>
		private const float FootW = 50f, FootH = 17.5f, Tall = 224f;
		/// <summary>The pillar ends this much inside the light on the floor; and where in its picture it stops being straight.</summary>
		private const float Inside = 0.92f;
		private const int Straight = 208;

		private struct Speck
		{
			// (In the game's pixels, two to a map pixel)
			public Vector2 Pos, Vel;
			public float Alpha;
		}

		private static readonly List<Speck> specks = new();
		private static readonly Random rand = new();

		private static bool Here => DarkWorldSystem.Place != null && DarkWorldSystem.Map == DarkWorldSystem.Place.Rooms[DarkWorldSystem.Place.First];

		/// <summary>Z: true if it was meant for the light.</summary>
		public static bool Try(Vector2 feet)
		{
			if (!Here)
				return false;
			Vector2 off = (feet - DarkWorldSystem.Map.Start) / new Vector2(FootW * DarkWorldSystem.Map.LightSize - 5f, FootH * DarkWorldSystem.Map.LightSize);
			if (off.LengthSquared() > 1f)
				return false;
			if (feet != DarkWorldSystem.Map.Start)
			{
				Rise();
				return true;
			}
			// A key pressed once too often on the landing's text shouldn't send them straight back
			DarkWorldSystem.Show("* (A light shines down from the room above.)\n* (Z: rise up into it. X: stay.)");
			Asking = true;
			return true;
		}

		public static void Rise()
		{
			Asking = false;
			Rising = true;
			ticks = 0;
			from = DarkWorldSystem.Pos;
			DarkMusic.Want(null);
		}

		public static void Stop()
		{
			Asking = Rising = false;
			specks.Clear();
		}

		/// <summary>One tick. True while they're on their way up.</summary>
		public static bool Update()
		{
			if (!Here)
			{
				specks.Clear();
				return false;
			}
			UpdateSpecks();
			if (!Rising)
				return false;
			ticks++;
			if (ticks == StepTicks)
				DarkFountain.Sound("ascend", SoundID.Item29, Main.LocalPlayer.Center);
			if (White >= 1.2f)
				DarkWorldSystem.Exit(white: true);
			return true;
		}

		/// <summary>Frames since they left the ground.</summary>
		private static float Up => Math.Max(0f, (ticks - StepTicks) / 2f);
		/// <summary>fake_v / 80: how white it is, from under 0 to 1.2.</summary>
		private static float White => Rising ? (-10f + 0.5f * Up + 0.01f * Up * (Up + 1f)) / 80f : 0f;

		private static void UpdateSpecks()
		{
			// One every other frame
			if (Main.GameUpdateCount % 4 == 0)
				specks.Add(new Speck
				{
					Pos = DarkWorldSystem.Map.Start * 2f + new Vector2((float)(rand.NextDouble() * 2 - 1) * FootW * 2f * DarkWorldSystem.Map.LightSize, -(float)rand.NextDouble() * 480f),
					Vel = new Vector2((float)rand.NextDouble() * 2f - 1f, -2f),
					Alpha = 1f,
				});
			for (int i = specks.Count - 1; i >= 0; i--)
			{
				Speck s = specks[i];
				float v = s.Vel.Length();
				if (v > 0f)
					s.Vel *= Math.Max(0f, v - 0.035f) / v;
				s.Pos += s.Vel / 2f;
				s.Alpha -= 0.025f;
				if (s.Alpha <= 0f)
					specks.RemoveAt(i);
				else
					specks[i] = s;
			}
		}

		// ================================================================== drawing

		/// <summary>The light on the floor, and them on their way up in it: behind whoever is walking around.</summary>
		public static void Draw(SpriteBatch sb, Matrix m, float z, int age)
		{
			if (!Here)
				return;
			Pillar(age, top: false);
			if (!Rising)
				return;
			Vector2 middle = DarkWorldSystem.Map.Start + new Vector2(0f, 7f);
			if (ticks < StepTicks)
			{
				float k = Math.Min(1f, ticks / 20f);
				bool walking = k < 1f && Vector2.Distance(from, middle) > 2f;
				DarkWorldSystem.DrawHero(sb, m, z, Vector2.Lerp(from, middle, k), DarkWorldSystem.Facing, walking ? 6 + ticks / 4 % 14 : 0, 0f, 0f, Vector2.One, null);
				return;
			}
			// A little down first, then up: 1 a frame, less 0.2 every frame
			float n = Up;
			DarkWorldSystem.DrawHero(sb, m, z, middle + new Vector2(0f, (n - 0.1f * n * (n + 1f)) / 2f), DarkWorldSystem.Facing, 5, 0f, 0f, Vector2.One, null);
		}

		/// <summary>The light itself, in front of them, and the white.</summary>
		public static void DrawOver(int age)
		{
			if (!Here)
				return;
			Pillar(age, top: true);
			foreach (Speck s in specks)
				DrDraw.Rect(s.Pos.X / 2f, s.Pos.Y / 2f, 1f, 1f, DarkWorldSystem.Map.LightTint * s.Alpha);
			float white = White;
			if (white > 0f)
				DrDraw.Additive(() => DrDraw.Rect(-10000f, -10000f, 20000f, 20000f, Color.White * Math.Min(1f, white)));
		}

		/// <summary>Three on top of each other, each narrower, swaying. Dimmer from further off.</summary>
		private static void Pillar(int age, bool top)
		{
			Vector2 at = DarkWorldSystem.Map.Start;
			Color tint = DarkWorldSystem.Map.LightTint;
			float far = Rising ? 0f : Math.Clamp((Vector2.Distance(at, DarkWorldSystem.Pos) * 2f - 30f) / 1500f, 0f, 0.3f);
			for (int i = 0; i < 3; i++)
			{
				float sway = (float)Math.Sin(Math.Sin(i / 4f + age / 20f));
				float size = DarkWorldSystem.Map.LightSize, wide = (1f - 0.15f * i + sway * 0.05f) * size;
				float alpha = top ? (0.4f - far + sway * 0.01f) / 3f : (0.7f - far + sway * 0.01f) / 2f;
				if (DeltaruneAssets.Sprite("spr_dtrans_lightpillar") is not DrSprite s)
					Shape(at, wide, FootH * size * (top ? Inside : 1f), top, tint * alpha);
				else if (!top)
					DrDraw.Sprite("spr_dtrans_lightpillar", 0, at.X, at.Y, tint, new Vector2(wide, size), 0f, alpha);
				else
				{
					// The straight part goes up as far as ever; only its round foot is as flat as the light it stands in
					Texture2D t = s.Frame(1);
					float foot = size * Inside, above = 224f - Straight, joint = at.Y - above * foot;
					DrDraw.Sb.Draw(t, new Vector2(at.X, joint), new Rectangle(0, 0, t.Width, Straight), tint * alpha, 0f, new Vector2(s.Origin.X, Straight), new Vector2(wide, (joint - at.Y + Tall) / Straight), SpriteEffects.None, 0f);
					DrDraw.Sb.Draw(t, new Vector2(at.X, joint), new Rectangle(0, Straight, t.Width, t.Height - Straight), tint * alpha, 0f, new Vector2(s.Origin.X, 0f), new Vector2(wide, foot), SpriteEffects.None, 0f);
				}
			}
		}

		/// <summary>Our own, without the game's picture: an oval, or a straight pillar with the front half of one at its foot.</summary>
		private static void Shape(Vector2 at, float wide, float tall, bool top, Color c)
		{
			if (top)
				DrDraw.Rect(at.X - FootW * wide, at.Y - Tall, FootW * wide * 2f, Tall, c);
			for (int y = top ? 0 : -(int)tall; y < (int)tall; y++)
			{
				float v = (y + 0.5f) / tall, half = FootW * wide * (float)Math.Sqrt(Math.Max(0f, 1f - v * v));
				DrDraw.Rect(at.X - half, at.Y + y, half * 2f, 1f, c);
			}
		}
	}
}
