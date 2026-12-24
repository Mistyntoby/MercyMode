using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using MercyMode.Battle.Encounters;
using Terraria;
using Terraria.ID;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// The metronome, once there's nothing left for it to go by. Everything it throws moves on the tick and hangs there in
	/// between, and every turn it's a little quicker. Only somebody who rests slows it down (<see cref="RestRule"/>).
	/// </summary>
	public class PrestoEnemy : DarkEnemy
	{
		protected override string Arrival => "* PRESTO is on its feet!";
		protected override string CheckText => "* Winds itself up. Nobody's ever asked it to.";
		protected override string[] Bubbles => new[] { "Tick! Tock! TICK!", "Keep UP!", "[shake]Faster![/shake]", "NO breaks!", "Why aren't you MOVING?" };
		protected override SpareRule MakeRule() => new RestRule();

		public override EnemyAttack NextAttack(BattleSystem battle)
		{
			int every = Math.Max(RestRule.Fast, ((RestRule)Rule).Beat - (Hard ? 4 : 0));
			return Cycle(
				() => new TickRows(every).Lasting(TurnTicks),
				() => new TickArm(every).Lasting(TurnTicks),
				() => new TickRings(every).Lasting(TurnTicks));
		}
	}

	/// <summary>What Presto's attacks have in common: a clock, and things that only move when it ticks.</summary>
	public abstract class OnTheTick : RepeatingAttack
	{
		/// <summary>How many of the game's frames a jump takes: the rest of the beat it hangs still.</summary>
		protected const int Jump = 6;
		private static readonly Color line = new(18, 12, 34), brass = new(255, 214, 120), steel = new(150, 164, 200);

		protected OnTheTick(int beat) => (Every, StopBeforeEnd) = (beat, Math.Max(40, beat));

		protected void Tick(int index) => AttackSfx.Vanilla(SoundID.MenuTick, 0.9f, index % 2 == 0 ? 0.3f : -0.2f);

		/// <summary>How far along it is after so many frames, in jumps: whole ones but for a moment after every tick.</summary>
		protected static float Jumps(int age, int beat) => age / beat + Math.Min(1f, age % beat / (float)Jump);

		/// <summary>A tick you can see: a brass bar, bright while it moves. Where it goes is for the attack to say.</summary>
		protected static Bullet Bar(Func<int, Vector2> where, float turn, int beat, int life, float half = 9f) => new()
		{
			Position = where(0), HitSize = half > 9f ? new Vector2(9f, half * 2f - 5f) : new Vector2(9f), Lifetime = life, DamageMult = 0.8f,
			OnUpdate = b => b.Position = where(b.Age),
			OnDraw = b =>
			{
				Vector2 d = new((float)Math.Cos(turn), (float)Math.Sin(turn)), p = b.Position;
				DrDraw.Line(p - d * half, p + d * half, 8f, line);
				DrDraw.Line(p - d * (half - 1.5f), p + d * (half - 1.5f), 4f, b.Age % beat < Jump ? Color.White : brass);
			},
		};

		protected static void Ball(Vector2 p, float r)
		{
			DrDraw.Ball(p, r + 2f, line);
			DrDraw.Ball(p, r, steel);
			DrDraw.Ball(p + new Vector2(-r * 0.3f, -r * 0.3f), r * 0.4f, Color.White);
		}
	}

	/// <summary>Bars in a row, from the right, a cell at a time. There's a hole in each, and the next one's hole is beside it.</summary>
	public class TickRows : OnTheTick
	{
		private const int Cells = 5;
		private int hole = -1;

		public TickRows(int beat) : base(beat) { }

		protected override void Spawn(BattleSystem battle, int index)
		{
			Tick(index);
			// (A row every other tick, so that there's a cell's room to change over in)
			if (index % 2 != 0)
				return;
			Rectangle box = battle.Box;
			float tall = box.Height / (float)Cells, wide = box.Width / (float)Cells;
			hole = hole < 0 ? Math.Clamp((int)((battle.SoulCenter.Y - box.Top) / tall) + (Main.rand.NextBool() ? 1 : -1), 0, Cells - 1) : Math.Clamp(hole + (Main.rand.NextBool() ? 1 : -1) * (Main.rand.NextBool(3) ? 2 : 1), 0, Cells - 1);
			int beat = Every;
			for (int c = 0; c < Cells; c++)
			{
				if (c == hole)
					continue;
				float y = box.Top + (c + 0.5f) * tall, x = box.Right + wide / 2f;
				battle.Spawn(Bar(age => new Vector2(x - Jumps(age, beat) * wide, y), MathHelper.PiOver2, beat, beat * (Cells + 1), tall / 2f - 1f));
			}
		}
	}

	/// <summary>The arm itself, from over the box: left, down the middle, right, and back. Where it goes next is there to see before it goes.</summary>
	public class TickArm : OnTheTick
	{
		private const int Balls = 7;
		private int at;

		public TickArm(int beat) : base(beat)
		{
			// (It has to be all there for its last tick too)
			StopBeforeEnd = 0;
			Scripted = true;
		}

		private static Vector2 Along(Rectangle box, int stop, float far)
		{
			float turn = (stop - 1) * 0.62f;
			return new Vector2(box.Center.X, box.Top - 26f) + new Vector2((float)Math.Sin(turn), (float)Math.Cos(turn)) * far * (box.Height + 34f) * (stop == 1 ? 1f : 1.12f);
		}

		/// <summary>0 1 2 1 0 1 2...</summary>
		private static int Stop(int n) => n % 4 is var k && k == 3 ? 1 : k;

		protected override void Spawn(BattleSystem battle, int index)
		{
			Tick(index);
			Rectangle box = battle.Box;
			if (index == 0)
				// It starts as far away from the SOUL as it can
				at = battle.SoulCenter.X < box.Center.X ? 2 : 0;
			int beat = Every, from = Stop(at + index), to = Stop(at + index + 1);
			for (int i = 1; i <= Balls; i++)
			{
				float far = i / (float)Balls;
				bool end = i == Balls;
				Vector2 now = Along(box, from, far), next = Along(box, to, far);
				// (The first one waits a tick before it's real)
				battle.Spawn(new Bullet
				{
					Position = now, HitSize = new Vector2(end ? 20f : 9f), Lifetime = beat - 1, DestroyOnHit = false, Harmful = index > 0, DamageMult = 0.9f,
					OnDraw = b =>
					{
						if (b.Age > beat / 3)
							DrDraw.Ball(next, end ? 5f : 2f, new Color(255, 90, 110) * 0.7f);
						float solid = index > 0 ? 1f : 0.4f;
						if (end)
							Ball(b.Position, 13f);
						else
							DrDraw.Ball(b.Position, 5f, new Color(170, 184, 216) * solid);
					},
				});
			}
			// Notes that fall by the tick as well, so nobody gets to sit in a corner
			if (index % 2 == 0)
			{
				float x = MathHelper.Clamp(battle.SoulCenter.X, box.Left + 8f, box.Right - 8f), step = box.Height / 5f;
				battle.Spawn(Bar(age => new Vector2(x, box.Top - step / 2f + Jumps(age, beat) * step), 0f, beat, beat * 6));
			}
		}
	}

	/// <summary>The hours, all twelve but three, closing in a step at a time. The way out is where there aren't any.</summary>
	public class TickRings : OnTheTick
	{
		private const int Hours = 12, Steps = 5;
		private int gap = -1;

		public TickRings(int beat) : base(beat) { }

		protected override void Spawn(BattleSystem battle, int index)
		{
			Tick(index);
			if (index % 4 != 0)
				return;
			Rectangle box = battle.Box;
			Vector2 mid = battle.SoulCenter;
			mid = new Vector2(MathHelper.Clamp(mid.X, box.Left + 30f, box.Right - 30f), MathHelper.Clamp(mid.Y, box.Top + 30f, box.Bottom - 30f));
			// The gap is towards the most room
			Vector2 room = box.Center.ToVector2() - mid;
			int to = room.Length() < 12f ? Main.rand.Next(Hours) : (int)Math.Round(Math.Atan2(room.Y, room.X) / MathHelper.TwoPi * Hours);
			gap = (to + Hours) % Hours;
			int beat = Every;
			for (int h = 0; h < Hours; h++)
			{
				int off = Math.Abs((h - gap + Hours + Hours / 2) % Hours - Hours / 2);
				if (off <= 1)
					continue;
				float turn = h * MathHelper.TwoPi / Hours;
				var d = new Vector2((float)Math.Cos(turn), (float)Math.Sin(turn));
				battle.Spawn(Bar(age => mid + d * Math.Max(0f, 104f - Jumps(age, beat) * 104f / Steps), turn, beat, beat * Steps));
			}
		}
	}
}
