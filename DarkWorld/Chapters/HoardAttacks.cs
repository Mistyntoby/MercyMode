using System;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using Terraria;
using Terraria.ID;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// A stack of coins as tall as the box, beside the SOUL. It sways, and then it falls over towards where the SOUL was: get
	/// behind it. Harmless until it starts to fall.
	/// </summary>
	public class CoinTopple : RepeatingAttack
	{
		public Func<Vector2, Vector2, Bullet> Make;
		public int Warn = 46, Fall = 24, Lie = 12;
		public float Spacing = 12f;

		public CoinTopple(Func<Vector2, Vector2, Bullet> make, int every)
		{
			Make = make;
			Every = every;
			StopBeforeEnd = 90;
		}

		protected override void Spawn(BattleSystem battle, int index)
		{
			Rectangle box = battle.Box;
			float soul = battle.SoulCenter.X;
			// On the side with room behind it to run to
			int way = soul - box.Left > box.Right - soul ? 1 : soul - box.Left < box.Right - soul ? -1 : Main.rand.NextBool() ? 1 : -1;
			float x = MathHelper.Clamp(soul - way * 30f, box.Left + 34, box.Right - 34);
			var foot = new Vector2(x, box.Bottom - 6);
			int warn = Warn, fall = Fall;
			AttackSfx.Appear();
			int coins = (int)((box.Height - 10) / Spacing);
			for (int i = 0; i < coins; i++)
			{
				float up = i * Spacing;
				bool leader = i == 0;
				Bullet b = Make(foot - new Vector2(0f, up), Vector2.Zero);
				b.Harmful = false;
				b.Alpha = 0f;
				b.RotateWithVelocity = false;
				b.DestroyOnHit = false;
				b.Lifetime = warn + fall + Lie;
				b.OnUpdate += c =>
				{
					float t = MathHelper.Clamp((c.Age - warn) / (float)fall, 0f, 1f);
					// It leans away first, more and more
					float sway = c.Age < warn ? -0.09f * c.Age / warn * (float)Math.Abs(Math.Sin(c.Age * 0.16f)) : 0f;
					float lean = way * (sway + t * t * MathHelper.PiOver2);
					c.Position = foot + new Vector2((float)Math.Sin(lean), -(float)Math.Cos(lean)) * up;
					// Whatever falls past the edge of the box is gone
					bool inside = c.Position.X > battle.Box.Left && c.Position.X < battle.Box.Right;
					c.Harmful = c.Age >= warn && inside;
					c.Alpha = !inside ? 0f : c.Age < warn ? Math.Min(0.6f, c.Age / 20f) : 1f;
					if (leader && c.Age == warn)
						AttackSfx.Fire();
					if (leader && c.Age == warn + fall)
					{
						AttackSfx.Impact();
						battle.ShakeScreen(2);
					}
				};
				battle.Spawn(b);
			}
		}
	}

	/// <summary>A safe's dial: rings that turn as they close in, one way and then the other. Follow the gap round.</summary>
	public class CombinationDial : RepeatingAttack
	{
		public Func<Vector2, Vector2, Bullet> Make;
		public int Count = 18, GapSize = 5;
		public float Radius = 122f, Speed = 1.05f;
		/// <summary>How far it turns a tick.</summary>
		public float Turn = 0.013f;
		private readonly int first = Main.rand.NextBool() ? 1 : -1;

		public CombinationDial(Func<Vector2, Vector2, Bullet> make, int every)
		{
			Make = make;
			Every = every;
			StopBeforeEnd = 110;
		}

		protected override void Spawn(BattleSystem battle, int index)
		{
			float start = Main.rand.NextFloat(MathHelper.TwoPi), turn = Turn * first * (index % 2 == 0 ? 1 : -1);
			float radius = Radius, speed = Speed;
			AttackSfx.Appear();
			for (int i = GapSize; i < Count; i++)
			{
				float own = start + MathHelper.TwoPi * i / Count;
				Vector2 At(int age) => battle.Box.Center.ToVector2() + (own + turn * age).ToRotationVector2() * (radius - speed * age);
				Bullet b = Make(At(0), Vector2.Zero);
				b.Lifetime = (int)((radius - 5f) / speed);
				b.OnUpdate += p => p.Position = At(p.Age);
				battle.Spawn(b);
			}
		}
	}

	/// <summary>All that's in him: one copper coin rolls across the floor, slowly.</summary>
	public class LastCopper : EnemyAttack
	{
		public override void Update(BattleSystem battle, int tick)
		{
			if (tick != 1)
				return;
			Rectangle box = battle.Box;
			Bullet coin = Shots.Item(ItemID.CopperCoin, new Vector2(box.Left - 14, box.Bottom - 10), new Vector2(1.3f, 0f), 1f, 0.3f, new Vector2(10f));
			coin.OnUpdate += b => b.Rotation += 0.13f;
			battle.Spawn(coin);
		}
	}

	/// <summary>
	/// A vote. A row of them comes over from one side with room for one SOUL in it, and the next row comes from the other,
	/// with the room somewhere else.
	/// </summary>
	public class CrossTheFloor : RepeatingAttack
	{
		public Func<Vector2, Vector2, Bullet> Make;
		public float Speed = 1.7f;
		private int free = -1;

		public CrossTheFloor(Func<Vector2, Vector2, Bullet> make, int every)
		{
			Make = make;
			Every = every;
			StopBeforeEnd = 70;
		}

		protected override void Spawn(BattleSystem battle, int index)
		{
			Rectangle box = battle.Box;
			const float apart = 19f;
			int rows = (int)((box.Height - 8) / apart), way = index % 2 == 0 ? 1 : -1;
			int was = free;
			do
				free = Main.rand.Next(rows - 1);
			while (free == was);
			for (int i = 0; i < rows; i++)
				if (i != free && i != free + 1)
					battle.Spawn(Make(new Vector2(way > 0 ? box.Left - 20 : box.Right + 20, box.Top + 13 + i * apart), new Vector2(way * Speed, 0f)));
		}
	}
}
