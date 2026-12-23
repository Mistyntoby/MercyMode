using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace MercyMode.Battle
{
	/// <summary>
	/// Things put away for later: a row of them slides in along a shelf and freezes there, each in its block of ice, with room
	/// for one more somewhere. They're solid to the touch. When the shelf's turn comes the ice shakes, cracks, and it all falls.
	/// </summary>
	public class ColdShelves : RepeatingAttack
	{
		public Func<Vector2, Vector2, Bullet> Make;
		/// <summary>Ticks it stays frozen, and how long of that it shakes.</summary>
		public int Keep = 70, Shake = 26;
		public float Spacing = 27f, Speed = 5f, Fall = 0.13f;
		private const int Shelves = 3;
		private const float Block = 20f;
		private int last = -1;

		public ColdShelves(Func<Vector2, Vector2, Bullet> make, int every = 60)
		{
			Make = make;
			Every = every;
			StopBeforeEnd = 130;
		}

		protected override void Spawn(BattleSystem battle, int index)
		{
			Rectangle box = battle.Box;
			// The first is at the SOUL's height; after that, any but the last one
			int shelf = index == 0 ? (int)MathHelper.Clamp((battle.SoulCenter.Y - box.Top) * Shelves / box.Height, 0, Shelves - 1) : (last + 1 + Main.rand.Next(Shelves - 1)) % Shelves;
			last = shelf;
			float y = box.Top + box.Height * (shelf + 0.5f) / Shelves;
			int from = index % 2 == 0 ? 1 : -1, slots = (int)((box.Width - 8f) / Spacing);
			float left = box.Center.X - (slots - 1) * Spacing / 2f;
			// Never right under the SOUL's own place, or staying put is the answer
			int soul = (int)Math.Round((battle.SoulCenter.X - left) / Spacing), gap = Main.rand.Next(slots);
			for (int i = 0; i < 20 && gap == soul; i++)
				gap = Main.rand.Next(slots);
			battle.Spawn(Shots.Warning(new Rectangle(box.Left, (int)(y - Block / 2f), box.Width, (int)Block), 30, Shots.Ice));
			AttackSfx.Appear();
			for (int i = 0; i < slots; i++)
				if (i != gap)
					battle.Spawn(Item(left + i * Spacing, y, from, box, i, index));
		}

		private Bullet Item(float x, float y, int from, Rectangle box, int slot, int index)
		{
			Bullet b = Make(new Vector2(from > 0 ? box.Right + 24f + slot * 3f : box.Left - 24f - slot * 3f, y), Vector2.Zero);
			b.StartDelay = 30;
			b.HitSize = new Vector2(Block - 5f);
			b.DestroyOnHit = false;
			b.RotateWithVelocity = false;
			b.OffscreenMargin = 200f;
			b.Lifetime = 400;
			int stopped = -1, keep = Keep, shake = Shake;
			float speed = Speed, fall = Fall;
			b.OnUpdate += s =>
			{
				if (stopped < 0)
				{
					float left = x - s.Position.X;
					s.Velocity = new Vector2(MathHelper.Clamp(left, -speed, speed), 0f);
					if (Math.Abs(left) > 0.5f)
						return;
					s.Position.X = x;
					s.Velocity = Vector2.Zero;
					stopped = s.Age;
					if (slot % 3 == 0)
						AttackSfx.Vanilla(SoundID.Item30, 0.25f, 0.5f);
					return;
				}
				if (s.Age - stopped != keep)
					return;
				s.Acceleration = new Vector2(0f, fall);
				s.Trail = 3;
				if (slot % 3 == 0)
					AttackSfx.Vanilla(SoundID.Item27, 0.4f, 0.2f);
			};
			b.OnDraw = s =>
			{
				int held = stopped < 0 ? 0 : s.Age - stopped;
				if (stopped >= 0 && held < keep)
				{
					// (Shaking is only for show: what hurts stays where it is)
					float off = held > keep - shake ? (float)Math.Sin(held * 1.7f + slot) * 1.5f : 0f;
					Vector2 at = s.Position;
					s.Position.X += off;
					s.DrawSprite();
					float a = Math.Min(1f, held / 8f), left = s.Position.X - Block / 2f, top = s.Position.Y - Block / 2f;
					DrDraw.Rect(left, top, Block, Block, Shots.Ice * (0.35f * a));
					DrDraw.Outline(left, top, Block, Block, (held > keep - shake && held / 3 % 2 == 0 ? Color.White : Shots.Ice) * a, 2);
					DrDraw.Line(new Vector2(left + 4f, top + 9f), new Vector2(left + 9f, top + 4f), 2f, Color.White * (0.8f * a));
					s.Position = at;
					return;
				}
				s.DrawSprite();
			};
			return b;
		}
	}

	/// <summary>What gets thrown about in Cold Storage.</summary>
	public static class ColdShots
	{
		private static readonly Color Paper = new(255, 244, 220), Stamp = new(255, 90, 90);

		/// <summary>A label with its hole and a red stamp on it.</summary>
		public static Bullet Tag(Vector2 pos, Vector2 vel) => new()
		{
			Position = pos, Velocity = vel, HitSize = new Vector2(12f, 9f), DamageMult = 0.8f, SoundOnSpawn = true, Color = Paper,
			OnDraw = b =>
			{
				float x = b.Position.X, y = b.Position.Y;
				DrDraw.Rect(x - 8f, y - 6f, 16f, 12f, Color.Black);
				DrDraw.Rect(x - 7f, y - 5f, 14f, 10f, Paper);
				DrDraw.Rect(x - 5f, y - 1f, 2f, 2f, Color.Black);
				DrDraw.Rect(x - 1f, y - 2f, 6f, 4f, Stamp);
			},
		};

		/// <summary>A snowball.</summary>
		public static Bullet Snow(Vector2 pos, Vector2 vel, float radius = 6f) => new()
		{
			Position = pos, Velocity = vel, HitSize = new Vector2(radius * 1.4f), DamageMult = 0.8f, SoundOnSpawn = true, Color = Color.White,
			OnDraw = b =>
			{
				DrDraw.Ball(b.Position, radius, new Color(150, 200, 240));
				DrDraw.Ball(b.Position - new Vector2(1f, 1f), radius - 1.5f, Color.White);
			},
		};
	}
}
