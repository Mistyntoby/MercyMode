using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using MercyMode.Deltarune;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// The fall into the Dark World, after chapter 2's obj_dw_transition (its numbers re-implemented): squares of light rush
	/// past, streaks fly up, a white line passes up the player and brings their colours back, then they curl up, drop
	/// off the screen and land in the Dark World. In its 320x240 pixels (the screen's 240 tall here too, and as wide as it is).
	/// It moves in Deltarune's frames, 30 a second, and is drawn halfway between them on the ticks in between, so it's as long
	/// as the game's but smooth at 60. One change from it: they fall in from the top, where Kris jumps up from a doorway. The long version plays once per visit to a world, the game's own quick one
	/// after that.
	/// </summary>
	public static class DarkFall
	{
		private enum Part { Squares, Turn, Drift, Change, Smear, Drop, Land }

		public static bool Active { get; private set; }
		/// <summary>How much of the Dark World is still hidden behind black, 0 to 1.</summary>
		public static float Cover { get; private set; }
		/// <summary>The long version has played in this world already.</summary>
		private static bool seen;
		private static bool quick;

		private static Part part;
		private static int ticks, frame, timer, squares, squareTimer, squareSounds, streakSound;
		private static float brightness, size0, shake, changeTop;
		/// <summary>What was true a frame ago, to draw between the two.</summary>
		private static (Vector2 feet, float size0, float brightness, float changeTop, float shake, float cover, int timer) was;
		/// <summary>How far from the last frame to this one, for the tick being drawn: half, then all of it.</summary>
		private static float Between => ticks % 2 == 0 ? 0.5f : 1f;
		private static float Mid(float from, float to) => MathHelper.Lerp(from, to, Between);
		/// <summary>Frames into the part, with the halves.</summary>
		private static float Time => Mid(was.timer, timer);

		/// <summary>How they come in: from over the top of the screen, slowing down for this many frames to about its middle.</summary>
		private const int FallIn = 27;
		private const float InFrom = -6f, InTo = 72f;

		/// <summary>The feet, in Deltarune pixels from the middle of the screen's top edge.</summary>
		private static Vector2 feet;
		private static float speed, slow;
		private static Vector2 landing;
		private static bool streaking, showSquares;
		private static readonly Random rand = new();

		private struct Streak
		{
			public float X, Y, Speed;
		}

		private struct Speck
		{
			public Vector2 Pos, Vel;
			public float Alpha;
		}

		private static readonly List<Streak> streaks = new();
		private static readonly List<Speck> specks = new();

		/// <summary>Head to toe, with room for hair and hats.</summary>
		private const float Tall = 53f * DarkWorldSystem.HeroScale;
		private const float SquareW = 44f, SquareH = 54f, SquareY = 91f;

		public static void Begin(Vector2 landAt)
		{
			Stop();
			Active = true;
			quick = seen;
			seen = true;
			Cover = 1f;
			landing = landAt;
			part = Part.Squares;
			ticks = frame = timer = squareSounds = streakSound = 0;
			squareTimer = 3;
			squares = quick ? 3 : 6;
			showSquares = true;
			brightness = 0f;
			size0 = 1f;
			shake = 0f;
			feet = new Vector2(0f, InFrom);
			// (Slowing by the same amount every frame, it covers just this much)
			slow = 2f * (InTo - InFrom) / (FallIn * (FallIn + 1));
			speed = slow * (FallIn + 1);
			changeTop = Tall;
			streaking = false;
			Remember();
		}

		private static void Remember() => was = (feet, size0, brightness, changeTop, shake, Cover, timer);

		public static void Stop()
		{
			Active = false;
			Cover = 0f;
			streaks.Clear();
			specks.Clear();
			drone?.Stop();
			drone?.Dispose();
			drone = null;
		}

		/// <summary>Where it's up to, for the lab's log.</summary>
		internal static string State => $"{part} {timer}, feet {feet.Y:0}, speed {speed:0.0}, lands at {landing.Y:0}";

		public static void ForgetSeen() => seen = false;

		// ================================================================== running

		private static SoundEffectInstance drone;
		private static float droneVolume, droneLevel, dronePitch;

		private static void Sound(string role, Terraria.Audio.SoundStyle fallback, float pitch = 0f)
		{
			if (!Main.dedServ)
				DarkFountain.Sound(role, fallback, Main.LocalPlayer.Center, pitch);
		}

		/// <summary>GameMaker's pitch is a speed (1 is normal), XNA's is in octaves.</summary>
		private static float Octaves(float ratio) => MathHelper.Clamp((float)Math.Log2(Math.Max(0.01f, ratio)), -1f, 1f);

		private static void UpdateDrone()
		{
			if (drone == null)
				return;
			bool on = part < Part.Drop;
			droneLevel = MathHelper.Clamp(droneLevel + (on ? 1f / 60f : -1f / 30f), 0f, 1f);
			dronePitch = Math.Min(1f, dronePitch + (quick ? 2f : 1f) / 80f);
			drone.Volume = droneVolume * droneLevel;
			drone.Pitch = Octaves(dronePitch);
		}

		private static void Next(Part next)
		{
			part = next;
			timer = was.timer = 0;
		}

		/// <summary>One tick. Every other one is a frame.</summary>
		public static void Update(float halfWidth)
		{
			if (!Active || ++ticks % 2 != 0)
				return;
			Remember();
			frame++;
			timer++;
			int fast = quick ? 1 : 0;
			brightness = Math.Min(1f, frame / 20f);
			size0 += quick ? 0.5f : 0.25f;
			UpdateDrone();
			UpdateBits(halfWidth);

			// Slowing to a stop, then sinking very slowly
			if (slow != 0f && speed != 0f)
				speed = Math.Abs(speed) <= slow ? 0f : speed - Math.Sign(speed) * slow;

			switch (part)
			{
				case Part.Squares:
					if (++squareTimer >= (quick ? 3 : 6) && squareSounds < squares)
					{
						squareTimer = 0;
						squareSounds++;
						Sound("fallsquare", SoundID.Item24);
					}
					if (timer > FallIn)
					{
						slow = 0f;
						speed += 0.005f;
					}
					if (timer >= (quick ? 30 : 80))
					{
						Next(Part.Turn);
						streaking = true;
						if (!Main.dedServ)
						{
							drone = DeltaruneAssets.CreateLoop("falldrone", out droneVolume);
							droneLevel = dronePitch = 0f;
							if (drone != null)
							{
								drone.Pitch = -1f;
								drone.Play();
							}
						}
					}
					break;
				case Part.Turn:
					timer += fast;
					if (timer >= 35)
						Next(Part.Drift);
					break;
				case Part.Drift:
					timer += fast;
					if (timer >= 23)
						Next(Part.Change);
					break;
				case Part.Change:
					if (timer >= 4 && changeTop > 0f)
					{
						changeTop -= quick ? 2f : 0.5f;
						if (changeTop <= 3f)
							changeTop = 0f;
						else
							specks.Add(new Speck
							{
								Pos = feet + new Vector2(-10f + (float)rand.NextDouble() * 20f, changeTop - Tall),
								Vel = new Vector2((float)rand.NextDouble() * 2f - 1f, -2f),
								Alpha = 1f,
							});
					}
					if (timer >= (quick ? 40 : 130))
					{
						if (quick)
							streaking = false;
						changeTop = 0f;
						speed = -0.2f;
						slow = 0.01f;
						Next(Part.Smear);
					}
					break;
				case Part.Smear:
					// Up a little, then down hard
					if (timer < 8)
						speed -= 0.5f;
					else if (timer < 12)
					{
						slow = 0f;
						speed += 1f;
					}
					else if (timer < 14)
						speed += 4f;
					else
					{
						speed = 13f;
						slow = 0f;
						showSquares = false;
						Next(Part.Drop);
					}
					break;
				case Part.Drop:
					if (quick && timer < 30)
						timer = 30;
					if (timer == 14)
						streaking = false;
					// Off the bottom, and back in from the top over where they'll land
					if (timer == 30)
						was.feet = feet = new Vector2(landing.X, -14f - 13f);
					if (timer == 39)
						Sound("fallflip", SoundID.Item1);
					if (timer > 30 && feet.Y + speed >= landing.Y)
					{
						feet = landing;
						speed = 0f;
						// (The game's is 8, for its little sprites; on a Terraria character that's a blur)
						shake = 3f;
						streaking = false;
						streaks.Clear();
						Next(Part.Land);
						if (quick)
							timer = 14;
						if (drone != null)
						{
							drone.Stop();
							drone.Dispose();
							drone = null;
						}
					}
					break;
				case Part.Land:
					if (shake != 0f)
						shake = -(shake - Math.Sign(shake));
					if (timer == 27)
						Sound("fallland", SoundID.Item29);
					if (timer >= 30)
						Cover = Math.Max(0f, Cover - (quick ? 0.1f : 0.05f));
					if (timer >= 55)
						Stop();
					break;
			}
			feet.Y += speed;
		}

		private static void UpdateBits(float halfWidth)
		{
			if (streaking)
			{
				// One down each side every frame, mostly near the edges (more of them on a wide screen)
				float inner = 90f, wide = Math.Max(20f, halfWidth - inner);
				int n = Math.Max(1, (int)Math.Round(wide / 70f));
				for (int i = 0; i < n; i++)
					for (int side = -1; side <= 1; side += 2)
						streaks.Add(new Streak
						{
							X = side * (inner + (float)Math.Sin(rand.NextDouble() * Math.PI / 2) * wide),
							Y = 260f,
							Speed = 16f + (float)rand.NextDouble() * 4f,
						});
				if (++streakSound >= 4)
				{
					streakSound = 0;
					Sound("falltwinkle", SoundID.MaxMana with { Volume = 0.5f }, Octaves(0.6f + (float)rand.NextDouble() * 0.6f));
				}
			}
			for (int i = streaks.Count - 1; i >= 0; i--)
			{
				Streak s = streaks[i];
				s.Y -= s.Speed;
				if (s.Y < -190f)
					streaks.RemoveAt(i);
				else
					streaks[i] = s;
			}
			for (int i = specks.Count - 1; i >= 0; i--)
			{
				Speck s = specks[i];
				float v = s.Vel.Length();
				if (v > 0f)
					s.Vel *= Math.Max(0f, v - 0.07f) / v;
				s.Pos += s.Vel;
				s.Alpha -= 0.05f;
				if (s.Alpha <= 0f)
					specks.RemoveAt(i);
				else
					specks[i] = s;
			}
		}

		// ================================================================== drawing

		private enum Look { Normal, Dim, White }

		private static Look look;

		/// <summary>
		/// The player's pieces as they're about to be drawn (DarkFountainPlayer.TransformDrawData): a dim shape until the line
		/// has passed them, plain white for the line itself.
		/// </summary>
		public static void Recolour(ref PlayerDrawSet info)
		{
			if (look == Look.Normal)
				return;
			for (int i = 0; i < info.DrawDataCache.Count; i++)
			{
				DrawData d = info.DrawDataCache[i];
				if (d.texture == null)
					continue;
				if (look == Look.White)
				{
					d.texture = WhiteMask.Of(d.texture);
					d.color = Color.White;
				}
				else
				{
					float a = Math.Min(1f, frame / 8f);
					d.color = new Color((byte)(d.color.R * 0.3f * a), (byte)(d.color.G * 0.3f * a), (byte)(d.color.B * 0.5f * a), d.color.A);
				}
				d.shader = 0;
				info.DrawDataCache[i] = d;
			}
		}

		/// <summary>Draws over the (covered) Dark World. The batch is begun with <paramref name="m"/>: Deltarune pixels, x from the middle.</summary>
		public static void Draw(SpriteBatch sb, Matrix m, float z, float halfWidth)
		{
			if (Cover > 0f)
				DrDraw.Rect(-halfWidth - 2f, -2f, halfWidth * 2f + 4f, 244f, Color.Black * Mid(was.cover, Cover));
			if (showSquares)
				DrawSquares(sb);
			foreach (Streak s in streaks)
				DrDraw.Rect(s.X, s.Y + s.Speed * (1f - Between), 2f, 184f, Color.White * 0.5f);

			int dir = DarkWorldSystem.Facing;
			Vector2 at = Vector2.Lerp(was.feet, feet, Between);
			float time = Time, top = Mid(was.changeTop, changeTop);
			switch (part)
			{
				case Part.Squares:
					Hero(sb, m, z, at, dir, Look.Dim);
					break;
				case Part.Turn:
					// Round once, like Kris turning to face us
					float turn = (float)Math.Cos(MathHelper.TwoPi * Math.Min(1f, time / 35f));
					Hero(sb, m, z, at, turn < 0f ? -dir : dir, Look.Dim, new Vector2(Math.Max(0.25f, Math.Abs(turn)), 1f));
					break;
				case Part.Drift:
					Hero(sb, m, z, at, dir, Look.Dim);
					break;
				case Part.Change:
					float line = at.Y - Tall + top;
					if (top > 0f)
						Hero(sb, m, z, at, dir, Look.Dim, clip: (-100f, line));
					Hero(sb, m, z, at, dir, Look.Normal, clip: (line, 340f));
					if (top > 0f && timer >= 4)
						Hero(sb, m, z, at, dir, Look.White, clip: (line, line + 1f));
					break;
				case Part.Smear:
					Hero(sb, m, z, at, dir, Look.Normal, Shape(time, (0f, 1f, 1f), (3f, 0.92f, 1.12f), (7f, 0.92f, 1.12f), (10f, 1.1f, 0.88f), (12f, 1.1f, 0.88f), (14f, 0.8f, 1.3f)));
					break;
				case Part.Drop:
					// Curled up and spinning, with two fading copies behind
					// (a quarter turn every 2 frames)
					float spin = time / 2f * MathHelper.PiOver2 * dir;
					Hero(sb, m, z, at - new Vector2(0f, speed * 2f), dir, Look.Normal, spin: spin, fade: 0.75f);
					Hero(sb, m, z, at - new Vector2(0f, speed), dir, Look.Normal, spin: spin, fade: 0.5f);
					Hero(sb, m, z, at, dir, Look.Normal, spin: spin);
					break;
				case Part.Land:
					// Down low where they hit, then up
					Hero(sb, m, z, at + new Vector2(Mid(was.shake, shake), 0f), dir, Look.Normal, Shape(time, (49f, 1.12f, 0.72f), (54f, 1f, 1f)), standing: true);
					break;
			}
			foreach (Speck s in specks)
				DrDraw.Rect(s.Pos.X - s.Vel.X * (1f - Between), s.Pos.Y - s.Vel.Y * (1f - Between), 2f, 2f, Color.White * (s.Alpha + 0.05f * (1f - Between)));
		}

		/// <summary>Squashed and stretched: from one shape to the next by the frames given.</summary>
		private static Vector2 Shape(float time, params (float at, float x, float y)[] keys)
		{
			for (int i = 1; i < keys.Length; i++)
				if (time < keys[i].at)
				{
					float k = MathHelper.Clamp((time - keys[i - 1].at) / (keys[i].at - keys[i - 1].at), 0f, 1f);
					return new Vector2(MathHelper.SmoothStep(keys[i - 1].x, keys[i].x, k), MathHelper.SmoothStep(keys[i - 1].y, keys[i].y, k));
				}
			return new Vector2(keys[^1].x, keys[^1].y);
		}

		private static void DrawSquares(SpriteBatch sb)
		{
			DrSprite door = DeltaruneAssets.Sprite("spr_doorblack");
			Texture2D tex = door?.Frame(0) ?? Terraria.GameContent.TextureAssets.MagicPixel.Value;
			Rectangle src = door != null ? tex.Bounds : new Rectangle(0, 0, 1, 1);
			for (int i = 0; i < squares; i++)
			{
				float size = Mid(was.size0, size0) - i * 2f;
				if (size <= 0f)
					continue;
				float light = MathHelper.Clamp((5f - size * 0.8f) * Mid(was.brightness, brightness), 0f, 1f);
				// (Black ones have gone past; there's only black behind them)
				if (light <= 0f)
					continue;
				sb.Draw(tex, new Vector2(0f, SquareY), src, Color.Lerp(Color.Black, Color.White, light), -MathHelper.ToRadians(size), src.Size() / 2f,
					new Vector2(SquareW * size / src.Width, SquareH * size / src.Height), SpriteEffects.None, 0f);
				// The game's is an outline; drawn without it, a square with a smaller black one inside
				if (door == null)
					sb.Draw(tex, new Vector2(0f, SquareY), src, Color.Black, -MathHelper.ToRadians(size), src.Size() / 2f,
						new Vector2((SquareW - 4f) * size, (SquareH - 4f) * size), SpriteEffects.None, 0f);
			}
		}

		private static void Hero(SpriteBatch sb, Matrix m, float z, Vector2 at, int dir, Look how, Vector2? squash = null, float spin = 0f, float fade = 0f,
			bool standing = false, (float top, float bottom)? clip = null)
		{
			look = how;
			try
			{
				DarkWorldSystem.DrawHero(sb, m, z, at, dir, standing ? 0 : 5, spin, fade, squash ?? Vector2.One, clip);
			}
			finally
			{
				look = Look.Normal;
			}
		}
	}
}
