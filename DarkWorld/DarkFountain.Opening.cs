using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using MercyMode.Deltarune;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// How the opening looks: the twinkles, the white beam and the black-and-white world, and the darkness itself (white-edged
	/// black balls, Deltarune's spr_kris_fountain_ball, that merge into one cloud).
	/// </summary>
	public partial class DarkFountain
	{
		/// <summary>World pixels to one of Deltarune's here (Kris's height to the player's).</summary>
		public const float K = 1.25f;

		/// <summary>One ball of darkness rising out of the crack (obj_fountainball).</summary>
		private struct Ball
		{
			public Vector2 Pos, Vel, Pull;
			public float Scale;
		}

		private struct Twinkle
		{
			public Vector2 Pos;
			public int Age;
		}

		/// <summary>A streak of light along the floor under the beam (obj_afterimage of the twinkle, stretching out).</summary>
		private struct Streak
		{
			public Vector2 Pos, Scale;
			public float Alpha;
		}

		private static readonly List<Ball> balls = new();
		private static readonly List<Twinkle> twinkles = new();
		private static readonly List<Streak> streaks = new();
		/// <summary>The ceiling over the crack, where the column of darkness ends.</summary>
		private static float ceilingY;
		/// <summary>A ball has reached the ceiling, so the darkness can start to spread.</summary>
		private static bool columnUp;
		/// <summary>Ticks since the beam snapped shut and the darkness started coming.</summary>
		private static int sinceRelease;
		private static bool hopping, hopped;
		private static Vector2 hopVel;

		private static float R(float a, float b) => a + (float)rand.NextDouble() * (b - a);

		/// <summary>Frames (Deltarune's, 30 a second) into the beam. It's white to 90, black by 150, and lets go at 180.</summary>
		private static float BeamFrame => Phase == FountainPhase.Beam ? Age / 2f : 0f;
		private const float InvertAt = 90f, ReleaseAt = 180f;

		private static float Ramp(float v, float from, float length) => MathHelper.Clamp((v - from) / length, 0f, 1f);

		/// <summary>How far the world has gone black and white: in over 5 frames as the beam forms, out just before it lets go.</summary>
		private static float FlashAlpha
		{
			get
			{
				if (Phase != FountainPhase.Stab && Phase != FountainPhase.Beam)
					return 0f;
				float t = Phase == FountainPhase.Stab ? Age / 2f : StabTicks / 2f + BeamFrame;
				return 0.9f * Math.Min(Ramp(t, 4f, 5f), 1f - Ramp(t, 174f, 5f));
			}
		}

		public static bool HoldingKnife => Phase is FountainPhase.Hover or FountainPhase.Plunge or FountainPhase.Stab or FountainPhase.Beam;

		/// <summary>
		/// Whether the player is drawn stark black and white, and tinted how: white at the stab, a faint grey in the white
		/// beam, then pale yellow as the beam goes black.
		/// </summary>
		public static bool Ghost(out Color tint)
		{
			tint = Color.White;
			if (Phase == FountainPhase.Stab)
				return true;
			if (Phase != FountainPhase.Beam || BeamFrame > ReleaseAt)
				return false;
			float b = BeamFrame;
			if (b < 3f)
				return true;
			float faint = b < 6f ? 0f : 0.3f - 1f / (b / 2f + 1f);
			float inverted = b > InvertAt ? 1f - 30f / (b - InvertAt) : 0f;
			tint = inverted > faint ? new Color(255, 255, 224) * inverted : Color.White * Math.Max(0f, faint);
			return true;
		}

		/// <summary>
		/// The line, the beam as it forms and the beam as it snaps shut go over the player, like Kris: they disappear into it.
		/// In between they show through it, so it's behind them.
		/// </summary>
		private static bool BeamCoversPlayer => Phase == FountainPhase.Stab || Phase == FountainPhase.Beam && (BeamFrame < 6f || BeamFrame > ReleaseAt);

		/// <summary>
		/// Hunched over the knife and shaking until the beam lets go (Kris's last two frames of the stab swap every 2 frames).
		/// Where the head and the body are moved to, in world pixels.
		/// </summary>
		public static bool Straining(out Vector2 head, out Vector2 body)
		{
			head = body = Vector2.Zero;
			if (Phase != FountainPhase.Stab && (Phase != FountainPhase.Beam || BeamFrame > ReleaseAt))
				return false;
			bool shake = Phase == FountainPhase.Beam && Age / 4 % 2 == 1;
			body = new Vector2(0f, 4f);
			head = new Vector2(2f * Facing, shake ? 8f : 6f);
			return true;
		}

		// ================================================================== moving

		private static void UpdateEffects(Player p)
		{
			// The twinkles sweep across the player while they hang, one a frame, each with its sound
			if (Phase == FountainPhase.Hover && Age > ShineTicks && Age % 2 == 0)
			{
				int n = (Age - ShineTicks) / 2;
				twinkles.Add(new Twinkle { Pos = p.Center + new Vector2((-58f + n * 6f) * Facing, -15f + R(0f, 20f)) * K });
				Sound("fountainspark", SoundID.MaxMana, p.Center);
			}
			for (int i = twinkles.Count - 1; i >= 0; i--)
			{
				Twinkle t = twinkles[i];
				if (++t.Age >= 8)
					twinkles.RemoveAt(i);
				else
					twinkles[i] = t;
			}

			if (Phase == FountainPhase.Beam && BeamFrame <= ReleaseAt && Age % 10 == 0)
				streaks.Add(new Streak { Pos = StabWorld + new Vector2(-4f, 4f) * K, Scale = new Vector2(4f, 1f), Alpha = 0.8f });
			for (int i = streaks.Count - 1; i >= 0; i--)
			{
				Streak s = streaks[i];
				s.Alpha -= 0.02f;
				s.Scale *= new Vector2((float)Math.Sqrt(1.15f + R(0f, 0.02f)), (float)Math.Sqrt(1.05f + R(0f, 0.02f)));
				s.Pos += new Vector2(-0.2f, 0.2f) * K;
				if (s.Alpha <= 0f)
					streaks.RemoveAt(i);
				else
					streaks[i] = s;
			}

			bool rising = Phase == FountainPhase.Beam && BeamFrame > ReleaseAt || Phase is FountainPhase.Bubbles or FountainPhase.Flood;
			sinceRelease = rising ? sinceRelease + 1 : 0;
			if (rising && Age % 2 == 0)
			{
				float ang = MathHelper.ToRadians(R(85f, 95f)), pull = R(0.06f, 0.08f);
				balls.Add(new Ball
				{
					Pos = StabWorld,
					Vel = new Vector2(R(-1f, 1f), R(-1.5f, -0.5f)),
					Pull = new Vector2((float)Math.Cos(ang), -(float)Math.Sin(ang)) * pull,
					Scale = 0.05f,
				});
			}
			for (int i = balls.Count - 1; i >= 0; i--)
			{
				Ball b = balls[i];
				b.Scale += 0.005f;
				float speed = b.Vel.Length();
				if (speed > 0f)
					b.Vel *= Math.Max(0f, speed - 0.025f) / speed;
				b.Vel += b.Pull * 0.5f;
				b.Pos += b.Vel * (0.5f * K);
				float radius = BallRadius * b.Scale * K;
				if (b.Pos.Y - radius <= ceilingY)
					columnUp = true;
				if (b.Pos.Y < ceilingY - radius - 4f)
					balls.RemoveAt(i);
				else
					balls[i] = b;
			}

			// Kris hops back out of the darkness a while after it starts
			if (rising && !hopped && sinceRelease >= 180)
			{
				hopped = hopping = true;
				hopVel = new Vector2(-1.3f * Facing, -5f);
			}

			// The world outside goes dark as the knife comes up, and comes back as the room drains
			bool light = Phase == FountainPhase.Drain && Age > DrainTicks - 46;
			OutsideDark = MathHelper.Clamp(OutsideDark + (light ? -1f / 44f : 1f / 45f), 0f, 1f);

			UpdateNoise();
		}

		private static void Hop(Player p)
		{
			hopVel.Y = Math.Min(hopVel.Y + 0.35f, 10f);
			Vector2 step = Collision.TileCollision(p.position, hopVel, p.width, p.height, false, false);
			p.position += step;
			if (hopVel.Y > 0f && step.Y < hopVel.Y - 0.01f)
				hopping = false;
			else if (hopVel.Y < 0f && step.Y > hopVel.Y + 0.01f)
				hopVel.Y = 0f;
		}

		// ---- the rumble (snd_deep_noise, looping) ----

		private static SoundEffectInstance noise;
		private static float noiseVolume, noiseLevel;

		private static void StartNoise()
		{
			StopNoise();
			if (Main.dedServ)
				return;
			noise = DeltaruneAssets.CreateLoop("fountainnoise", out noiseVolume);
			noiseLevel = 0f;
			noise?.Play();
		}

		private static void UpdateNoise()
		{
			if (noise == null)
				return;
			bool on = Phase is FountainPhase.Bubbles or FountainPhase.Flood or FountainPhase.Full;
			noiseLevel = MathHelper.Clamp(noiseLevel + (on ? 0.1f : -1f / FadeOutTicks), 0f, 1f);
			noise.Volume = noiseVolume * noiseLevel;
		}

		private static void StopNoise()
		{
			noise?.Stop();
			noise?.Dispose();
			noise = null;
		}

		private static void ClearEffects()
		{
			balls.Clear();
			twinkles.Clear();
			streaks.Clear();
			columnUp = hopping = hopped = false;
			sinceRelease = 0;
			if (!Active)
				OutsideDark = 0f;
			StopNoise();
			Texture2D old = snapshot;
			snapshot = null;
			snapshotTried = false;
			if (old != null)
				Main.QueueMainThreadAction(old.Dispose);
		}

		// ================================================================== the darkness

		private const float BallRadius = 24.5f;
		private static Texture2D disc;

		/// <summary>Deltarune's ball of darkness (white, tinted), or a drawn disc the same size.</summary>
		private static Texture2D BallTexture(out Vector2 origin)
		{
			DrSprite s = DeltaruneAssets.Sprite("spr_kris_fountain_ball");
			if (s != null)
			{
				origin = new Vector2(s.Width / 2f, s.Height / 2f);
				return s.Frame(0);
			}
			const int size = 49;
			if (disc == null || disc.IsDisposed)
			{
				disc = new Texture2D(Main.graphics.GraphicsDevice, size, size);
				var data = new Color[size * size];
				for (int y = 0; y < size; y++)
					for (int x = 0; x < size; x++)
						data[y * size + x] = Vector2.Distance(new Vector2(x, y), new Vector2(24f)) <= BallRadius ? Color.White : Color.Transparent;
				disc.SetData(data);
			}
			origin = new Vector2(size / 2f);
			return disc;
		}

		/// <summary>
		/// The darkness is painted here first, at half size (so its edges are as chunky as Terraria's pixels), then only the
		/// room's tiles are copied from it to the screen: round edges inside the room, never a pixel outside it.
		/// </summary>
		private static RenderTarget2D canvas;
		/// <summary>The part of the world the canvas covers, in tiles.</summary>
		private static Rectangle canvasTiles;
		private static bool canvasReady;
		private const int CanvasMaxTiles = 256;
		/// <summary>The room's tiles as horizontal runs (x, y, length), to copy in as few pieces as possible.</summary>
		private static readonly List<(int x, int y, int n)> runs = new();

		private static void FindRuns()
		{
			runs.Clear();
			foreach (Point t in Room.Tiles)
			{
				if (Room.Set.Contains(new Point(t.X - 1, t.Y)))
					continue;
				int n = 1;
				while (Room.Set.Contains(new Point(t.X + n, t.Y)))
					n++;
				runs.Add((t.X, t.Y, n));
			}
			int left = int.MaxValue, top = int.MaxValue, right = int.MinValue, bottom = int.MinValue;
			foreach (var (x, y, n) in runs)
			{
				left = Math.Min(left, x);
				right = Math.Max(right, x + n);
				top = Math.Min(top, y);
				bottom = Math.Max(bottom, y + 1);
			}
			// A very long room: the stretch around the crack (the rest just goes dark tile by tile)
			if (right - left > CanvasMaxTiles)
			{
				left = Math.Clamp(StabTile.X - CanvasMaxTiles / 2, left, right - CanvasMaxTiles);
				right = left + CanvasMaxTiles;
			}
			if (bottom - top > CanvasMaxTiles)
			{
				top = Math.Clamp(StabTile.Y - CanvasMaxTiles / 2, top, bottom - CanvasMaxTiles);
				bottom = top + CanvasMaxTiles;
			}
			canvasTiles = new Rectangle(left, top, right - left, bottom - top);
			canvasReady = false;
		}

		private static void DropCanvas()
		{
			RenderTarget2D old = canvas;
			canvas = null;
			canvasReady = false;
			if (old != null)
				Main.QueueMainThreadAction(old.Dispose);
		}

		private static bool DarknessShowing => Room != null && fillAt.Count > 0
			&& (balls.Count > 0 || Phase is FountainPhase.Flood or FountainPhase.Full or FountainPhase.FadeOut or FountainPhase.FadeIn or FountainPhase.Drain);

		/// <summary>Before the frame is drawn: every ball in white a little bigger, then every ball in black, so only the
		/// outside edge of the whole cloud is left white.</summary>
		private static void PaintDarkness(GameTime _)
		{
			if (Main.gameMenu || !DarknessShowing)
			{
				canvasReady = false;
				return;
			}
			GraphicsDevice gd = Main.graphics.GraphicsDevice;
			int w = canvasTiles.Width * 8, h = canvasTiles.Height * 8;
			if (canvas == null || canvas.IsDisposed || canvas.IsContentLost || canvas.Width != w || canvas.Height != h)
			{
				canvas?.Dispose();
				canvas = new RenderTarget2D(gd, w, h, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
			}
			SpriteBatch sb = Main.spriteBatch;
			RenderTargetBinding[] before = gd.GetRenderTargets();
			gd.SetRenderTarget(canvas);
			gd.Clear(Color.Transparent);
			sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone);
			try
			{
				Texture2D tex = BallTexture(out Vector2 mid);
				Vector2 corner = new(canvasTiles.X * 16f, canvasTiles.Y * 16f);
				for (int pass = 0; pass < 2; pass++)
				{
					bool white = pass == 0;
					Color c = white ? Color.White : Color.Black;
					void Blob(Vector2 world, float radius)
					{
						if (radius > 0f)
							sb.Draw(tex, (world - corner) / 2f, null, c, 0f, mid, (radius / 2f + (white ? 1.2f : 0f)) / BallRadius, SpriteEffects.None, 0f);
					}
					foreach (Ball b in balls)
						Blob(b.Pos, BallRadius * b.Scale * K);
					// The flood: a ball on every other tile, swelling as the darkness gets there and breathing a little
					float time = Main.GameUpdateCount / 16f;
					foreach (var (t, _) in fillAt)
					{
						if (((t.X + t.Y) & 1) != 0 || !canvasTiles.Contains(t))
							continue;
						float f = Fill(t);
						if (f <= 0f || f >= 1f && Deep(t))
							continue;
						float size = 20f + (t.X * 7 + t.Y * 13 & 7) * 1.6f + (float)Math.Sin(t.X * 1.3f + t.Y + time) * 2f;
						Blob(new Vector2(t.X * 16f + 8f, t.Y * 16f + 8f), size * (float)Math.Sqrt(f));
					}
				}
				foreach (var (t, _) in fillAt)
					if (canvasTiles.Contains(t) && Fill(t) >= 1f)
						sb.Draw(Terraria.GameContent.TextureAssets.MagicPixel.Value, new Rectangle((t.X - canvasTiles.X) * 8, (t.Y - canvasTiles.Y) * 8, 8, 8), new Rectangle(0, 0, 1, 1), Color.Black);
				canvasReady = true;
			}
			finally
			{
				sb.End();
				gd.SetRenderTargets(before);
			}
		}

		/// <summary>Everything around this tile is dark too, so its ball wouldn't show.</summary>
		private static bool Deep(Point t)
		{
			for (int d = 0; d < 4; d++)
			{
				var n = new Point(t.X + (d == 0 ? 2 : d == 1 ? -2 : 0), t.Y + (d == 2 ? 2 : d == 3 ? -2 : 0));
				if (Room.Set.Contains(n) && Fill(n) < 1f)
					return false;
			}
			return true;
		}

		private static void DrawDarkness(float alpha)
		{
			if (!DarknessShowing)
				return;
			foreach (var (x, y, n) in runs)
			{
				Vector2 at = S(new Vector2(x * 16f, y * 16f));
				if (at.Y < -16 || at.Y > Main.screenHeight + 16 || at.X > Main.screenWidth + 16 || at.X + n * 16f < -16)
					continue;
				int from = Math.Max(x, canvasTiles.Left), to = Math.Min(x + n, canvasTiles.Right);
				bool onCanvas = canvasReady && canvas != null && !canvas.IsDisposed && y >= canvasTiles.Top && y < canvasTiles.Bottom && to > from;
				if (onCanvas)
					DrDraw.Sb.Draw(canvas, S(new Vector2(from * 16f, y * 16f)), new Rectangle((from - canvasTiles.X) * 8, (y - canvasTiles.Y) * 8, (to - from) * 8, 8),
						Color.White * alpha, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
				for (int i = x; i < x + n; i++)
				{
					if (onCanvas && i >= from && i < to)
						continue;
					float f = Fill(new Point(i, y));
					if (f > 0f)
						DrDraw.Rect(at.X + (i - x) * 16f, at.Y, 16f, 16f, Color.Black * (f * alpha));
				}
			}
		}

		// ================================================================== the dark outside, and over the player

		/// <summary>How dark the world outside the room is, 0 to 1. From in here there's only the room, like Deltarune's.</summary>
		public static float OutsideDark { get; private set; }

		/// <summary>
		/// How much of the darkness is drawn over the player as well as behind them: none while it billows up (they stand in
		/// front of it), all of it by the time it comes down on them, so they go into it like everything else.
		/// </summary>
		public static float OverPlayer => Phase switch
		{
			FountainPhase.Flood => Ramp(Age, 10f, 50f),
			// Left without sealing it: it clears around them enough to find the door
			FountainPhase.Drain when !Sealed => 1f - Ramp(Age, 0f, 40f),
			FountainPhase.Full or FountainPhase.FadeOut or FountainPhase.FadeIn or FountainPhase.Drain => 1f,
			_ => 0f,
		};

		/// <summary>The walls go last, once the room is full: then there's nothing but dark, and the Dark World opens out of it.</summary>
		public static float AllDark => Phase switch
		{
			FountainPhase.Full => Ramp(Age, 6f, 34f),
			FountainPhase.FadeOut => 1f,
			_ => 0f,
		};

		private static Texture2D outside;
		private static Room outsideOf;
		private const int OutsideMargin = 5;
		private static Rectangle outsideTiles;

		/// <summary>A pixel per tile, black where it's outside: clear in the room and its walls, dark right past them.</summary>
		private static void BuildOutside()
		{
			if (outsideOf == Room && outside != null && !outside.IsDisposed)
				return;
			outsideOf = Room;
			outside?.Dispose();
			int left = int.MaxValue, top = int.MaxValue, right = int.MinValue, bottom = int.MinValue;
			foreach (Point t in Room.Tiles)
			{
				left = Math.Min(left, t.X);
				right = Math.Max(right, t.X + 1);
				top = Math.Min(top, t.Y);
				bottom = Math.Max(bottom, t.Y + 1);
			}
			outsideTiles = new Rectangle(left - OutsideMargin, top - OutsideMargin, right - left + OutsideMargin * 2, bottom - top + OutsideMargin * 2);
			var px = new Color[outsideTiles.Width * outsideTiles.Height];
			Array.Fill(px, Color.Black);
			const int reach = OutsideMargin - 1;
			foreach (Point t in Room.Tiles)
				for (int dy = -reach; dy <= reach; dy++)
					for (int dx = -reach; dx <= reach; dx++)
					{
						float far = (float)Math.Sqrt(dx * dx + dy * dy);
						byte dark = (byte)(255f * MathHelper.Clamp((far - 1.42f) / 0.5f, 0f, 1f));
						ref Color c = ref px[(t.Y + dy - outsideTiles.Y) * outsideTiles.Width + t.X + dx - outsideTiles.X];
						if (dark < c.A)
							c = new Color(0, 0, 0, dark);
					}
			outside = new Texture2D(Main.graphics.GraphicsDevice, outsideTiles.Width, outsideTiles.Height);
			outside.SetData(px);
		}

		private static void DropOutside()
		{
			Texture2D old = outside;
			outside = null;
			outsideOf = null;
			if (old != null)
				Main.QueueMainThreadAction(old.Dispose);
		}

		/// <summary>The darkness over the player, then the dark outside, with the beam standing out against it.</summary>
		private static void DrawOverWorld()
		{
			SpriteBatch sb = Main.spriteBatch;
			Matrix zoom = Main.GameViewMatrix.TransformationMatrix, oldTransform = DrDraw.Transform;
			SpriteBatch oldSb = DrDraw.Sb;
			DrDraw.Sb = sb;
			DrDraw.Transform = zoom;
			void Begin(SamplerState sampler, Matrix m) =>
				sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, sampler, DepthStencilState.None, RasterizerState.CullNone, null, m);
			try
			{
				if (OverPlayer > 0f)
				{
					Begin(SamplerState.PointClamp, zoom);
					DrawDarkness(OverPlayer);
					sb.End();
				}
				if (OutsideDark > 0f)
				{
					BuildOutside();
					Texture2D pixel = Terraria.GameContent.TextureAssets.MagicPixel.Value;
					var one = new Rectangle(0, 0, 1, 1);
					Color c = Color.White * OutsideDark, black = Color.Black * OutsideDark;
					Vector2 a = S(new Vector2(outsideTiles.Left * 16f, outsideTiles.Top * 16f)), b = S(new Vector2(outsideTiles.Right * 16f, outsideTiles.Bottom * 16f));
					const float far = 10000f;
					Begin(SamplerState.LinearClamp, zoom);
					sb.Draw(outside, a, null, c, 0f, Vector2.Zero, 16f, SpriteEffects.None, 0f);
					void Fill(float x0, float y0, float x1, float y1)
					{
						if (x1 > x0 && y1 > y0)
							sb.Draw(pixel, new Vector2(x0, y0), one, black, 0f, Vector2.Zero, new Vector2(x1 - x0, y1 - y0), SpriteEffects.None, 0f);
					}
					Fill(-far, -far, far, a.Y);
					Fill(-far, b.Y, far, far);
					Fill(-far, a.Y, a.X, b.Y);
					Fill(b.X, a.Y, far, b.Y);
					sb.End();
					// The beam goes up through the ceiling and out of sight (from over the player's head while they're in front of it)
					if (Phase == FountainPhase.Beam)
					{
						Begin(SamplerState.PointClamp, zoom);
						DrawBeam(BeamCoversPlayer ? float.MaxValue : S(Main.LocalPlayer.Top).Y - 12f);
						sb.End();
					}
				}
				if (AllDark > 0f)
				{
					Begin(SamplerState.PointClamp, Matrix.Identity);
					sb.Draw(Terraria.GameContent.TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth * 2, Main.screenHeight * 2), new Rectangle(0, 0, 1, 1), Color.Black * AllDark);
					sb.End();
				}
			}
			finally
			{
				DrDraw.Sb = oldSb;
				DrDraw.Transform = oldTransform;
			}
		}

		// ================================================================== the black-and-white world

		private static Texture2D snapshot;
		private static bool snapshotTried;

		/// <summary>
		/// Deltarune swaps the room for a black-and-white drawing of it. This makes that drawing from whatever is on screen:
		/// white, with black wherever a pixel is darker than its surroundings (outlines, gaps, shadows). Taken once, as the
		/// flash starts; the camera doesn't move until it's over.
		/// </summary>
		private static void TakeSnapshot()
		{
			if (snapshotTried)
				return;
			snapshotTried = true;
			try
			{
				GraphicsDevice gd = Main.graphics.GraphicsDevice;
				RenderTargetBinding[] targets = gd.GetRenderTargets();
				int w, h;
				Color[] px;
				if (targets.Length > 0 && targets[0].RenderTarget is Texture2D rt)
				{
					w = rt.Width;
					h = rt.Height;
					px = new Color[w * h];
					rt.GetData(px);
				}
				else
				{
					w = gd.PresentationParameters.BackBufferWidth;
					h = gd.PresentationParameters.BackBufferHeight;
					px = new Color[w * h];
					gd.GetBackBufferData(px);
				}
				// Half size: Terraria's own pixels are 2x2
				int sw = w / 2, sh = h / 2;
				var light = new float[sw * sh];
				var sum = new double[(sw + 1) * (sh + 1)];
				for (int y = 0; y < sh; y++)
				{
					double row = 0;
					for (int x = 0; x < sw; x++)
					{
						Color c = px[y * 2 * w + x * 2];
						float l = Math.Max(c.R, Math.Max(c.G, c.B)) * 0.5f + (c.R + c.G + c.B) / 6f;
						light[y * sw + x] = l;
						row += l;
						sum[(y + 1) * (sw + 1) + x + 1] = sum[y * (sw + 1) + x + 1] + row;
					}
				}
				const int reach = 11;
				var result = new Color[sw * sh];
				for (int y = 0; y < sh; y++)
				{
					int y0 = Math.Max(0, y - reach), y1 = Math.Min(sh, y + reach + 1);
					for (int x = 0; x < sw; x++)
					{
						int x0 = Math.Max(0, x - reach), x1 = Math.Min(sw, x + reach + 1);
						double around = (sum[y1 * (sw + 1) + x1] - sum[y0 * (sw + 1) + x1] - sum[y1 * (sw + 1) + x0] + sum[y0 * (sw + 1) + x0]) / ((x1 - x0) * (y1 - y0));
						float l = light[y * sw + x];
						result[y * sw + x] = l > 14f && l > around * 0.87 ? Color.White : Color.Black;
					}
				}
				snapshot = new Texture2D(gd, sw, sh);
				snapshot.SetData(result);
			}
			catch (Exception e)
			{
				ModContent.GetInstance<MercyMode>().Logger.Warn("Dark Fountain: couldn't copy the screen for the flash: " + e.Message);
			}
		}

		private static void DrawFlash(SpriteBatch sb)
		{
			float a = FlashAlpha;
			if (a <= 0f)
				return;
			// Straight onto the screen, whatever the zoom
			sb.End();
			sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, null, Matrix.Identity);
			if (snapshot != null && !snapshot.IsDisposed)
				sb.Draw(snapshot, Vector2.Zero, null, Color.White * a, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
			else
				DrDraw.Rect(0f, 0f, Main.screenWidth * 2f, Main.screenHeight * 2f, Color.White * (a * 0.8f));
			sb.End();
			sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
		}

		// ================================================================== the beam

		// Half-width and height of the ellipse on its first frames (obj_kris_fountain: the width halves, the height triples)
		private static readonly float[] FormWidth = { 127f, 63f, 31f, 20f, 20f, 20f, 40f, 50f };
		private static readonly float[] FormHeight = { 1f, 3f, 9f, 27f, 81f, 243f, 297f, 300f };

		/// <param name="above">Only the part of it above this height on screen.</param>
		private static void DrawBeam(float above)
		{
			if (Phase == FountainPhase.Stab)
			{
				if (above < Main.screenHeight)
					return;
				// Twice as wide every frame, a pixel either way
				float reach = Math.Min(127f, (float)Math.Pow(2, Age / 2f) - 1f) * K;
				Vector2 c = S(StabWorld);
				DrDraw.Rect(c.X - reach, c.Y - 2f, reach * 2f, 4f, Color.White);
				return;
			}
			if (Phase != FountainPhase.Beam)
				return;
			float b = BeamFrame, w, h;
			int i = (int)b;
			if (i < FormWidth.Length - 1)
			{
				w = MathHelper.Lerp(FormWidth[i], FormWidth[i + 1], b - i);
				h = MathHelper.Lerp(FormHeight[i], FormHeight[i + 1], b - i);
			}
			else if (b <= ReleaseAt)
			{
				// It flickers a little: a new size every frame, and on the way to it in between
				h = 297f + MathHelper.Lerp(new Random(i * 7919).Next(16), new Random((i + 1) * 7919).Next(16), b - i);
				w = h / 6f;
			}
			else
			{
				h = 312f * (float)Math.Pow(3, b - ReleaseAt);
				w = 50f * (float)Math.Pow(0.5, b - ReleaseAt);
			}
			Color core = Color.Lerp(Color.White, Color.Black, Ramp(b, InvertAt, 60f));
			// Deltarune's reaches past the top of its screen, still widening. Ours stretches to do the same on a taller one
			Vector2 foot = S(StabWorld);
			float tall = Math.Max(K, foot.Y * 1.7f / 300f), wide = K * MathHelper.Clamp(tall / K, 1f, 1.5f);
			h = Math.Min(h * tall, 100000f);
			w *= wide;
			Ellipse(foot, w + 2.5f * K, h, Color.White, above);
			Ellipse(foot, w, h, core, above);
		}

		/// <summary>An ellipse standing on a point, in rows of Terraria's 2-pixel pixels, only as much as is on screen.</summary>
		private static void Ellipse(Vector2 foot, float halfWidth, float height, Color color, float above)
		{
			float bottom = foot.Y + 2f, half = Math.Max(1f, (height + 2f) / 2f), middle = bottom - half;
			float top = Math.Max(bottom - half * 2f, -4f);
			for (float y = bottom - 2f; y > top - 2f; y -= 2f)
			{
				if (y > Main.screenHeight || y > above)
					continue;
				float d = (y + 1f - middle) / half;
				float w = (float)Math.Round(halfWidth * (float)Math.Sqrt(Math.Max(0f, 1f - d * d)) / 2f) * 2f;
				if (w > 0f)
					DrDraw.Rect(foot.X - w, y, w * 2f, 2f, color);
			}
		}

		// ================================================================== small things

		/// <summary>The crack in the floor: white, then black as the beam turns, gone once the darkness covers it.</summary>
		private static void DrawCrack()
		{
			if (Phase is not (FountainPhase.Stab or FountainPhase.Beam or FountainPhase.Bubbles or FountainPhase.Flood))
				return;
			float a = Phase == FountainPhase.Flood ? 1f - MathHelper.Clamp(Age / 40f, 0f, 1f) : 1f;
			Color c = (Phase == FountainPhase.Beam ? Color.Lerp(Color.White, Color.Black, Ramp(BeamFrame, InvertAt, 60f) * (1f - Ramp(BeamFrame, ReleaseAt - 13f, 5f))) : Color.White) * a;
			if (a <= 0f)
				return;
			Vector2 at = S(StabWorld);
			// The bottom of a 40x65 Kris frame; the middle of the stab is at 18,57 in it
			DrSprite s = DeltaruneAssets.Sprite("spr_kris_make_fountain_crack_alone");
			if (s != null)
			{
				DrDraw.Sb.Draw(WhiteMask.Of(s.Frame(0)), at - new Vector2(18f, 57f) * K, null, c, 0f, Vector2.Zero, K, SpriteEffects.None, 0f);
				return;
			}
			// Drawn: jagged lines along the floor from the stab, the same shape every time for this spot
			var r = new Random(StabTile.X * 7919 + StabTile.Y);
			for (int side = -1; side <= 1; side += 2)
			{
				Vector2 p = at + new Vector2(0f, 1f);
				float len = 14f + (float)r.NextDouble() * 12f;
				for (float went = 0f; went < len;)
				{
					float seg = 3f + (float)r.NextDouble() * 4f;
					Vector2 next = p + new Vector2(side * seg, ((float)r.NextDouble() - 0.4f) * 3f);
					DrDraw.Line(p, next, 2f, c);
					if (r.NextDouble() < 0.35)
						DrDraw.Line(next, next + new Vector2(side * 3f, 3f + (float)r.NextDouble() * 3f), 1f, c);
					p = next;
					went += seg;
				}
			}
			DrDraw.Rect(at.X - 2f, at.Y - 1f, 4f, 4f, c);
		}

		private static void Star(Vector2 at, float size, Color color)
		{
			DrDraw.Line(at - new Vector2(size, 0f), at + new Vector2(size, 0f), 1.5f, color);
			DrDraw.Line(at - new Vector2(0f, size), at + new Vector2(0f, size), 1.5f, color);
		}

		private static void DrawTwinkles()
		{
			foreach (Twinkle t in twinkles)
			{
				Vector2 at = S(t.Pos);
				if (!DrDraw.Sprite("spr_kris_make_fountain_flash", t.Age / 4, at.X, at.Y, Color.White, 2f))
					Star(at, t.Age < 4 ? 8f : 4f, Color.White);
			}
			// The swing of the knife on the way down
			if (Phase == FountainPhase.Plunge)
			{
				Player p = Main.LocalPlayer;
				Vector2 c = S(p.Center);
				float len = Math.Min(70f, Age * 14f);
				for (int i = 0; i < 12; i++)
				{
					float k = i / 12f;
					DrDraw.Rect(c.X + Facing * (12f + (float)Math.Sin(k * MathHelper.Pi) * 7f) - 3f * (1f - k), c.Y + 16f - k * len, 6f * (1f - k), len / 12f + 1f, Color.White);
				}
			}
		}

		private static void DrawStreaks()
		{
			foreach (Streak s in streaks)
			{
				Vector2 at = S(s.Pos);
				if (!DrDraw.Sprite("spr_kris_make_fountain_flash", 0, at.X, at.Y, Color.White, s.Scale * K, 0f, s.Alpha))
					DrDraw.Rect(at.X - 4.5f * s.Scale.X * K, at.Y - s.Scale.Y * K, 9f * s.Scale.X * K, 2f * s.Scale.Y * K, Color.White * s.Alpha);
			}
		}

		/// <summary>The knife in the player's hand, held up while they hang, pointing down as they drop.</summary>
		private static void DrawKnife()
		{
			if (!HoldingKnife)
				return;
			Player p = Main.LocalPlayer;
			Vector2 hand = p.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, ArmRotation);
			if (Straining(out _, out Vector2 body))
				hand += body;
			Texture2D tex = Terraria.GameContent.TextureAssets.Item[ModContent.ItemType<DarkKnife>()].Value;
			Color color = Lighting.GetColor(hand.ToTileCoordinates());
			if (Ghost(out Color tint))
			{
				tex = WhiteMask.Stark(tex);
				color = tint;
			}
			// The sprite's blade points up-right: a quarter and a half turn points it straight down. The handle (bottom
			// left of the sprite) sits in the hand
			Main.spriteBatch.Draw(tex, S(hand), null, color, MathHelper.Pi * 0.75f, DarkKnife.Grip, 1f, SpriteEffects.None, 0f);
			// A glint on the blade as they reach the top
			if (Phase == FountainPhase.Hover && Age < ShineTicks)
			{
				Vector2 tip = S(hand + new Vector2(0f, 14f));
				if (!DrDraw.Sprite("spr_kris_shine", Age * 5 / ShineTicks, tip.X, tip.Y, Color.White, 2f))
					Star(tip, 8f * (1f - Math.Abs(Age - 9f) / 9f), Color.White);
			}
		}
	}
}
