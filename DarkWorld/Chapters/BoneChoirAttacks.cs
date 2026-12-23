using System;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using Terraria;
using Terraria.ID;

namespace MercyMode.DarkWorld.Chapters
{
	// The Bone Choir's own attacks: a keyboard, a voice, and a bar of four with a rest in it.

	public static class ChoirShots
	{
		public static readonly Color Bone = new(240, 232, 208), High = new(255, 120, 190), Low = new(120, 190, 255);

		/// <summary>A quaver.</summary>
		public static Bullet Note(Vector2 pos, Vector2 vel, Color color, float size = 1f) => new()
		{
			Position = pos, Velocity = vel, Color = color, Scale = size, HitSize = new Vector2(8f) * size, DamageMult = 0.75f, SoundOnSpawn = true,
			OnDraw = b =>
			{
				Vector2 p = b.Position;
				float s = b.Scale;
				DrDraw.Rect(p.X + 2f * s, p.Y - 13f * s, 2f * s, 13f * s, b.Color);
				DrDraw.Rect(p.X + 4f * s, p.Y - 13f * s, 4f * s, 3f * s, b.Color);
				DrDraw.Rect(p.X + 6f * s, p.Y - 10f * s, 2f * s, 4f * s, b.Color);
				DrDraw.Ball(p, 4.5f * s, b.Color);
				DrDraw.Rect(p.X - 2f * s, p.Y - 2f * s, 2f * s, 2f * s, Color.White);
			},
		};
	}

	/// <summary>
	/// The box is a keyboard. A chord lights up its keys, always the one the SOUL is on, and they come down; two keys next to
	/// each other stay up, never far away.
	/// </summary>
	public class Keyboard : RepeatingAttack
	{
		private const int Keys = 6;
		public int Warn = 32, Hold = 10;

		public Keyboard(int every = 54)
		{
			Every = every;
			StopBeforeEnd = 50;
		}

		protected override void Spawn(BattleSystem battle, int index)
		{
			Rectangle box = battle.Box;
			float wide = box.Width / (float)Keys;
			int on = Math.Clamp((int)((battle.SoulCenter.X - box.Left) / wide), 0, Keys - 1);
			// The two that stay up start two to the left of it or one to the right
			bool left = on >= 2 && (on > Keys - 3 || Main.rand.NextBool());
			int free = left ? on - 2 : on + 1;
			for (int k = 0; k < Keys; k++)
			{
				if (k == free || k == free + 1)
					continue;
				var key = new Rectangle((int)(box.Left + k * wide), box.Top, (int)wide, box.Height);
				int warn = Warn;
				battle.Spawn(new Bullet
				{
					Position = key.Center.ToVector2(), HitSize = new Vector2(key.Width - 6, key.Height), Lifetime = warn + Hold, Harmful = false, DestroyOnHit = false, DamageMult = 0.9f,
					OnUpdate = b =>
					{
						b.Harmful = b.Age >= warn;
						if (b.Age == warn && k == (free == 0 ? 2 : 0))
							AttackSfx.Vanilla(SoundID.Item47, 0.6f, Main.rand.NextFloat(-0.5f, 0.5f));
					},
					OnDraw = b =>
					{
						if (b.Age < warn)
						{
							// It fills from the top as it's about to come down
							DrDraw.Outline(key.X + 1, key.Y, key.Width - 2, key.Height, ChoirShots.Bone * 0.7f, 2f);
							DrDraw.Rect(key.X + 1, key.Y, key.Width - 2, key.Height * (b.Age / (float)warn), ChoirShots.Bone * 0.25f);
							return;
						}
						DrDraw.Rect(key.X + 1, key.Y, key.Width - 2, key.Height, ChoirShots.Bone);
						DrDraw.Rect(key.X + 1, key.Bottom - 8, key.Width - 2, 8, new Color(150, 136, 128));
					},
				});
			}
		}
	}

	/// <summary>One held note, wavering: a line of quavers that swings from the top of the box to the bottom and back.</summary>
	public class Vibrato : RepeatingAttack
	{
		public float Speed = 2.2f, Swing = 0.036f;
		private float phase = float.NaN;

		/// <summary>Wide enough apart that the SOUL fits through between two of them: it has to, each time it swings by.</summary>
		public Vibrato(int every = 12)
		{
			Every = every;
			StopBeforeEnd = 90;
		}

		protected override void Spawn(BattleSystem battle, int index)
		{
			Rectangle box = battle.Box;
			float reach = box.Height / 2f - 10f;
			// It starts out where the SOUL is
			if (float.IsNaN(phase))
				phase = (float)Math.Asin(MathHelper.Clamp((battle.SoulCenter.Y - box.Center.Y) / reach, -1f, 1f));
			float at = (float)Math.Sin(phase + index * Every * Swing);
			battle.Spawn(ChoirShots.Note(new Vector2(box.Right + 20f, box.Center.Y + at * reach), new Vector2(-Speed, 0f), Color.Lerp(ChoirShots.High, ChoirShots.Low, at * 0.5f + 0.5f)));
		}
	}

	/// <summary>
	/// The conductor's four in a bar. On one, two and three, bones fill two thirds of the box and the third that's left moves
	/// over by one. On four there's a rest: all of the box turns blue, and only whoever moves gets hurt.
	/// </summary>
	public class FourInABar : RepeatingAttack
	{
		public const int Beat = 44;
		public const int Bar = Beat * 4;
		private const int Hold = 7, Thirds = 3;
		public int Warn = 36;
		private int free = -1;

		public FourInABar()
		{
			Every = Beat;
			StopBeforeEnd = Beat;
			// (Grazes don't cut it short: the bar has to get to its rest)
			Scripted = true;
		}

		protected override void Spawn(BattleSystem battle, int index)
		{
			Rectangle box = battle.Box;
			int beat = index % 4, warn = Warn;
			Count(battle, box, beat);
			if (beat == 3)
			{
				battle.Spawn(new Bullet
				{
					Position = box.Center.ToVector2(), HitSize = new Vector2(box.Width, box.Height), Lifetime = warn + Hold, Harmful = false, DestroyOnHit = false, Sans = 1, DamageMult = 0.8f,
					OnUpdate = b => b.Harmful = b.Age >= warn,
					OnDraw = b => DrDraw.Rect(box.X, box.Y, box.Width, box.Height, SansBones.Blue * (b.Age >= warn ? 0.75f : 0.3f * b.Age / warn)),
				});
				return;
			}
			float wide = box.Width / (float)Thirds;
			// Away from the SOUL, by one
			int on = Math.Clamp((int)((battle.SoulCenter.X - box.Left) / wide), 0, Thirds - 1);
			free = on == 1 ? (free == 0 ? 2 : free == 2 ? 0 : Main.rand.NextBool() ? 0 : 2) : 1;
			for (int third = 0; third < Thirds; third++)
			{
				if (third == free)
					continue;
				var area = new Rectangle((int)(box.Left + third * wide), box.Top, (int)wide, box.Height);
				battle.Spawn(Shots.Warning(area, warn, ChoirShots.Bone));
				bool up = (third + index) % 2 == 0;
				for (int i = 0; i < 3; i++)
				{
					float x = area.X + (i + 0.5f) * wide / 3f;
					Bullet bone = SansBones.Make(new Vector2(x, box.Center.Y), Vector2.Zero, box.Height - 2f, 0);
					bone.StartDelay = warn;
					bone.Lifetime = Hold;
					bone.DestroyOnHit = false;
					bone.HitSize.X = 12f;
					// Out of the floor or the ceiling, all the way in two ticks
					bone.OnUpdate += b => b.Position.Y = box.Center.Y + (up ? 1f : -1f) * Math.Max(0, 2 - b.Age) * box.Height / 3f;
					battle.Spawn(bone);
				}
			}
		}

		/// <summary>The beat, over the box.</summary>
		private void Count(BattleSystem battle, Rectangle box, int beat)
		{
			string says = beat == 3 ? "REST" : (beat + 1).ToString();
			AttackSfx.Vanilla(SoundID.MenuTick, 0.9f, beat == 0 ? 0.4f : beat == 3 ? -0.6f : 0f);
			battle.Spawn(new Bullet
			{
				Position = box.Center.ToVector2(), Harmful = false, Lifetime = Warn + Hold,
				OnDraw = b => DrDraw.Text(says, box.Center.X - DrDraw.Measure(says, DrDraw.BigFont) / 2f, box.Top - 36f, beat == 3 ? SansBones.Blue : ChoirShots.Bone),
			});
		}
	}
}
