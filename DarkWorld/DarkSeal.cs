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
	/// Sealing the Dark Fountain, after obj_fountainkris and obj_darkfountain_event (their numbers re-implemented): whoever
	/// does it walks up to the fountain as a black shape lit from behind, their SOUL rises out of them, the fountain's colours
	/// drain away and it slows to a stop, light bursts out of the SOUL, and it all goes white, then black. Then every sound is
	/// cut off and an ordinary room fades in: like the game, nobody sees the darkness leave.
	///
	/// It always plays in the fountain's room. Anyone who is somewhere else in the Dark World goes black for a moment and
	/// sees it from there (<see cref="Begin"/> with someone else as the sealer; there's nobody else yet, the Dark World is
	/// single-player, so for now only /darkworld seal does that). Counted in the game's frames, 30 a second, in halves.
	/// </summary>
	public static class DarkSeal
	{
		private enum Part { Wait, Black, Walk, Stand, Text, Shine }

		public static bool Active { get; private set; }
		/// <summary>The fountain's room is on screen with them in it.</summary>
		public static bool OnStage => Active && part != Part.Wait;
		/// <summary>The one sealing it.</summary>
		private static Player sealer;
		/// <summary>The viewer isn't the one doing it: no text to press through.</summary>
		private static bool watching;
		private static Part part;
		private static int ticks;
		private static Vector2 feet;
		private static int facing = 1;
		private static FountainMap plain;
		/// <summary>The game's clock for the SOUL and the lights (t, siner, rs, ds2, ds3).</summary>
		private static float time, soul, soulY, rays, white, black;
		private static bool used, revived;

		/// <summary>How the fountain looks as it's sealed; null while it's its usual self.</summary>
		public static FountainLook Look { get; private set; }

		/// <summary>One plain colour for the character being drawn, or null.</summary>
		private static Color? paint;

		// In room pixels / 2: where Kris stops (feet), and the SOUL over them
		private static readonly Vector2 Spot = new(160f, 168f);
		private const float SoulX = 159.5f, SoulY = 149.5f;
		private const int BlackTicks = 16, StandTicks = 60;

		/// <summary>The fountain is being sealed by someone: from wherever the viewer is in the Dark World.</summary>
		public static void Begin(Player who, bool elsewhere = false)
		{
			if (Active || !DarkWorldSystem.Active)
				return;
			Active = true;
			sealer = who;
			watching = elsewhere;
			facing = 1;
			ticks = 0;
			time = -10f;
			soul = rays = white = black = 0f;
			soulY = SoulY;
			used = revived = false;
			Look = null;
			// Already in front of it: they walk up from where they are
			if (!elsewhere && DarkWorldSystem.Map is FountainMap)
			{
				feet = DarkWorldSystem.Pos;
				facing = DarkWorldSystem.Facing;
				part = Part.Walk;
			}
			else
				part = Part.Wait;
		}

		// Its sounds, by role, so they can be cut off: the game does that before it leaves the room (snd_free_all). Played through,
		// the last is over about two seconds before that; this is for leaving early
		private static readonly List<(string role, SoundEffectInstance sound)> sounds = new();
		/// <summary>What was still playing when it ended (for the demo's log).</summary>
		internal static string CutOff = "";

		private static void Sound(string role, Terraria.Audio.SoundStyle fallback)
		{
			if (Main.dedServ)
				return;
			SoundEffectInstance s = DeltaruneAssets.CreateInstance(role, out _);
			if (s == null)
			{
				DarkFountain.Sound(role, fallback, Main.LocalPlayer.Center);
				return;
			}
			s.Play();
			sounds.Add((role, s));
		}

		public static void Stop()
		{
			CutOff = "";
			foreach (var (role, s) in sounds)
			{
				if (s.State == SoundState.Playing)
					CutOff += role + " ";
				s.Stop();
				s.Dispose();
			}
			sounds.Clear();
			Active = false;
			sealer = null;
			Look = null;
		}

		internal static FountainMap Stage()
		{
			foreach (DarkMap m in DarkWorldSystem.Place.Rooms.Values)
				if (m is FountainMap f)
					return f;
			return plain ??= FountainMap.Plain();
		}

		private static void To(Part next)
		{
			part = next;
			ticks = 0;
		}

		/// <summary>One tick. True while it's running: nothing else in the Dark World moves.</summary>
		public static bool Update()
		{
			if (!Active)
				return false;
			ticks++;
			switch (part)
			{
				case Part.Wait:
					// Out to black, over to the fountain's room, and back up with the sealer walking in
					black = Math.Min(1f, ticks / (float)BlackTicks);
					if (ticks < BlackTicks)
						break;
					feet = new Vector2(Spot.X, 214f);
					DarkWorldSystem.Show(Stage(), feet);
					To(Part.Black);
					break;
				case Part.Black:
					black = 1f - Math.Min(1f, ticks / (float)BlackTicks);
					Step();
					if (ticks >= BlackTicks)
						To(Part.Walk);
					break;
				case Part.Walk:
					if (Step())
						To(Part.Stand);
					break;
				case Part.Stand:
					if (ticks < StandTicks)
						break;
					if (!watching)
						DarkWorldSystem.Show("* (It was as if your very SOUL was glowing...)");
					To(Part.Text);
					break;
				case Part.Text:
					// (The text box holds everything up until it's closed)
					if (watching && ticks < StandTicks)
						break;
					DarkMusic.Want(null);
					Look = DarkWorldSystem.LookNow();
					Sound("sealshine", SoundID.Item29);
					To(Part.Shine);
					break;
				case Part.Shine:
					Shine();
					break;
			}
			return true;
		}

		/// <summary>Toward the spot, slowly. True once there.</summary>
		private static bool Step()
		{
			Vector2 left = Spot - feet;
			const float speed = 0.5f;
			if (left.Length() <= speed)
			{
				feet = Spot;
				return true;
			}
			feet += Vector2.Normalize(left) * speed;
			return false;
		}

		private static void Shine()
		{
			const float frame = 0.5f;
			time += frame;
			soul += 1.5f * frame;
			if (time >= 20f && !used)
			{
				used = true;
				Sound("sealuse", SoundID.Item4);
			}
			if (time >= 70f && time <= 240f)
			{
				Look.Part = 1;
				soulY -= 0.5f * frame;
			}
			if (time >= 240f && time < 245f)
			{
				Look.Part = 2;
				time = 300f;
			}
			if (time >= 390f && time < 395f)
			{
				time = 400f;
				soul = 3f;
				if (!revived)
				{
					revived = true;
					Sound("sealbeam", SoundID.Item122);
				}
			}
			if (time >= 400f)
				rays += 0.5f * frame;
			if (time >= 450f)
				white += 0.02f * frame;
			if (time >= 520f)
				black += 0.01f * frame;
			Look.Step(frame);
			if (time >= 650f)
			{
				DarkWorldSystem.Exit(isSealed: true);
			}
		}

		/// <summary>Where it's up to, for the lab's log.</summary>
		internal static bool Shining => Active && part == Part.Shine;
		internal static string State => $"{part} {time:0}, feet {feet}";

		// ================================================================== drawing

		/// <summary>The pieces of the character about to be drawn, in one colour (DarkFountainPlayer.TransformDrawData).</summary>
		public static void Recolour(ref PlayerDrawSet info)
		{
			if (paint is not Color c)
				return;
			for (int i = 0; i < info.DrawDataCache.Count; i++)
			{
				DrawData d = info.DrawDataCache[i];
				if (d.texture == null)
					continue;
				d.texture = WhiteMask.Of(d.texture);
				d.color = c;
				d.shader = 0;
				info.DrawDataCache[i] = d;
			}
		}

		/// <summary>
		/// Someone in the fountain's room, lit from behind (obj_fountainkris): the light just over the top of them, their long
		/// shadow coming this way, and them, black. Also while they're only walking around in there.
		/// </summary>
		public static void Backlit(SpriteBatch sb, Matrix m, float z, Player who, Color light, Vector2 at, int dir, int pose)
		{
			Player before = DarkWorldSystem.Hero;
			try
			{
				DarkWorldSystem.Hero = who;
				Shape(light, at - new Vector2(0f, 2f), Vector2.One);
				Shape(Color.Black, at - new Vector2(0f, 4f), new Vector2(1f, -3f));
				Shape(Color.Black, at, Vector2.One);
			}
			finally
			{
				DarkWorldSystem.Hero = before;
				paint = null;
			}

			void Shape(Color c, Vector2 feet, Vector2 stretch)
			{
				paint = c;
				DarkWorldSystem.DrawHero(sb, m, z, feet, dir, pose, 0f, 0f, stretch, null);
			}
		}

		/// <summary>Over the fountain's room; the batch is begun with <paramref name="m"/> before and after.</summary>
		public static void Draw(SpriteBatch sb, Matrix m, float z)
		{
			if (!Active)
				return;
			if (part != Part.Wait)
			{
				Color light = (Look ?? DarkWorldSystem.LookNow()).Colour;
				bool walking = part is Part.Walk or Part.Black;
				int pose = walking ? 6 + (int)(ticks * 0.13f) % 14 : 0;
				Backlit(sb, m, z, sealer, light, feet, facing, pose);
			}
			if (part == Part.Shine)
			{
				if (time >= 400f)
					for (int i = 1; i < 12; i++)
					{
						float a = MathHelper.Clamp(rays / 16f - i / 12f, 0f, 1f), half = (i * i + rays * i) / 2f;
						DrDraw.Rect(160f - half, -2f, half * 2f, 252f, Color.White * a);
					}
				Heart(0.5f, soul / 8f);
				Heart(soul / 8f, 1.6f - soul / 16f);
				Heart(soul / 16f, 1.6f - soul / 24f);
			}
			if (white > 0f)
				DrDraw.Rect(-1000f, -20f, 2320f, 300f, Color.White * Math.Min(1f, white));
			if (black > 0f)
				DrDraw.Rect(-10000f, -10000f, 20000f, 20000f, Color.Black * Math.Min(1f, black));
		}

		private static void Heart(float scale, float alpha)
		{
			if (alpha <= 0f || scale <= 0f)
				return;
			Color c = Color.White * Math.Min(1f, alpha);
			if (DrDraw.Sprite("spr_heart_centered", 0, SoulX, soulY, Color.White, new Vector2(scale), 0f, Math.Min(1f, alpha)))
				return;
			Texture2D tex = Fallback();
			DrDraw.Sb.Draw(tex, new Vector2(SoulX, soulY), null, c, 0f, tex.Size() / 2f, scale, SpriteEffects.None, 0f);
		}

		private static Texture2D heart;

		/// <summary>A red heart of our own, 15 across.</summary>
		private static Texture2D Fallback()
		{
			if (heart != null && !heart.IsDisposed)
				return heart;
			const int size = 15;
			var px = new Color[size * size];
			for (int y = 0; y < size; y++)
				for (int x = 0; x < size; x++)
				{
					float u = (x - 7f) / 6.2f, v = (6.5f - y) / 6.2f, a = u * u + v * v - 1f;
					px[y * size + x] = a * a * a - u * u * v * v * v <= 0f ? Color.Red : Color.Transparent;
				}
			heart = new Texture2D(Main.graphics.GraphicsDevice, size, size);
			heart.SetData(px);
			return heart;
		}
	}
}
