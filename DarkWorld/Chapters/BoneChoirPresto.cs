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
	/// between, and every turn it's a little quicker. There's one thing it can't keep up with: somebody who rests. Three rests
	/// running and it's asleep on its feet; anything in between, and it has to be put down again.
	/// </summary>
	public class PrestoEnemy : DarkEnemy
	{
		private const int Fast = 18, Slow = 46;
		/// <summary>MERCY for the first rest, the second in a row, the third.</summary>
		private static readonly float[] naps = { 14f, 32f, 60f };
		private int running, last = -9, beat = 32;

		protected override string Arrival => "* PRESTO is on its feet!";
		protected override string CheckText => "* Winds itself up. Nobody's ever asked it to.";
		protected override string[] Bubbles => running switch
		{
			0 => new[] { "Tick! Tock! TICK!", "Keep UP!", "[shake]Faster![/shake]", "NO breaks!" },
			1 => new[] { "What was THAT?", "Why aren't you MOVING?" },
			_ => new[] { "Tick. ...Tock.", "...where was I" },
		};

		/// <summary>How it's doing, which is all it ever says about itself.</summary>
		private string How => Mercy >= 100f ? "* PRESTO is asleep on its feet." : Now() switch
		{
			0 => beat <= 24 ? "* PRESTO is going so fast it hums." : "* PRESTO goes a little faster. It's got nobody to stop for.",
			1 => "* PRESTO missed a tick. It hopes nobody saw.",
			_ => "* PRESTO's eyes keep closing. It opens them again, on the beat.",
		};

		/// <summary>Rests in a row, if the last one was just now.</summary>
		private int Now() => last >= Turn - 1 ? running : 0;

		internal override string Answer => "Rest";
		// (For whoever reads all of a fight's words)
		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} goes a little faster. It's got nobody to stop for.", "* {0} is speeding up.", "Rest", "Do nothing\nfor a turn", "* You sit down. {0} looks at you, and misses a tick.", "* You sit down again. {0}'s ticks have gaps in them now."),
			new("* {0} missed a tick. It hopes nobody saw.", "* {0} missed a tick.", "Wind", "Turn\nits key", "* You give the key a turn. {0} says THANK YOU, and is off.", "* You sit for a third time, and close your eyes. So does {0}."),
			new("* {0}'s eyes keep closing. It opens them again, on the beat.", "* {0} is nodding off.", "Hold arm", "Catch it\nby the neck", "* You hold it still. For one tick there's no tick. Then it drags you along.", "* You sit down, but {0}'s wide awake again. It'll take a few in a row."),
		};

		public override string EncounterText => Arrival + "\n" + How;
		public override string FlavorText() => BattleSystem.Instance.Encounters.Count(e => e.Alive) > 1 ? base.FlavorText() : How;

		private void Gain(float by)
		{
			float before = Mercy;
			Mercy = before + by;
			BattleSystem.Instance.ShowMercyGain(Mercy - before);
		}

		private List<string> Said(string text)
		{
			var lines = new List<string> { string.Format(text, Name) };
			if (Mercy >= 100f)
				lines.Add(SpareableLine);
			return lines;
		}

		private List<string> Rest()
		{
			bool broken = last >= 0 && Now() == 0;
			(running, last) = (Math.Min(3, Now() + 1), Turn);
			beat = Math.Min(Slow, beat + 9);
			Gain(naps[running - 1]);
			Trouble[] t = Troubles;
			return Said(running switch { 1 => broken ? t[2].Bad : t[0].Good, 2 => t[0].Bad, _ => t[1].Bad });
		}

		private List<string> Fuss(string text, float mercy, int quicker)
		{
			(running, last) = (0, -1);
			beat = Math.Clamp(beat - quicker, Fast, Slow);
			Gain(mercy);
			return Said(text);
		}

		public override List<ActOption> Acts(BattleSystem battle)
		{
			// (The names and what they say come out of the list above; checking, praying and PACIFY are everybody's)
			List<ActOption> acts = base.Acts(battle);
			Trouble[] t = Troubles;
			acts[0].Run = b => new List<string> { $"* {Name} - AT {Damage} DF {Npc.defense}\n{CheckText}", "* (It's never seen anybody sit out two in a row. You could show it three.)" };
			acts[1].Run = b => Rest();
			acts[2].Run = b => Fuss(t[1].Good, 3f, 6);
			acts[3].Run = b => Fuss(t[2].Good, 8f, 0);
			return acts;
		}

		public override EnemyAttack NextAttack(BattleSystem battle)
		{
			if (Now() == 0)
				beat = Math.Max(Fast, beat - (Hard ? 5 : 4));
			int every = beat;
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
		protected static Bullet Bar(Func<int, Vector2> where, float turn, int beat, int life) => new()
		{
			Position = where(0), HitSize = new Vector2(9f), Lifetime = life, DamageMult = 0.8f,
			OnUpdate = b => b.Position = where(b.Age),
			OnDraw = b =>
			{
				Vector2 d = new((float)Math.Cos(turn), (float)Math.Sin(turn)), p = b.Position;
				DrDraw.Line(p - d * 9f, p + d * 9f, 8f, line);
				DrDraw.Line(p - d * 7.5f, p + d * 7.5f, 4f, b.Age % beat < Jump ? Color.White : brass);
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
		private const int Cells = 6;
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
				battle.Spawn(Bar(age => new Vector2(x - Jumps(age, beat) * wide, y), MathHelper.PiOver2, beat, beat * (Cells + 1)));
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
