using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace MercyMode.Battle
{
	/// <summary>
	/// Things put away: a row of them slides in along a shelf and freezes there, each in its block of ice, with room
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

	/// <summary>An attack with something else going on in the box.</summary>
	public abstract class Around : EnemyAttack
	{
		private readonly EnemyAttack inner;

		protected Around(EnemyAttack inner)
		{
			this.inner = inner;
			(FullScreen, Grow, Soul, WaitForBullets, Duration) = (inner.FullScreen, inner.Grow, inner.Soul, inner.WaitForBullets, inner.Duration);
			// (Grazing mustn't cut short what they're in the middle of)
			Scripted = true;
		}

		public override void Update(BattleSystem battle, int tick) => inner.Update(battle, tick);
	}

	/// <summary>Twice in a turn a tag flutters down that's theirs: a blue stamp, and it wants to be caught.</summary>
	public class Handed : Around
	{
		private readonly Action caught;
		private static readonly Color Blue = new(70, 130, 255);

		public Handed(EnemyAttack inner, Action caught) : base(inner) => this.caught = caught;

		public override void Update(BattleSystem battle, int tick)
		{
			base.Update(battle, tick);
			if (tick != 36 && tick != Duration / 2)
				return;
			Rectangle box = battle.Box;
			// On the other side of the box from them
			float x = battle.SoulCenter.X > box.Center.X ? box.Left + box.Width * Main.rand.NextFloat(0.14f, 0.36f) : box.Left + box.Width * Main.rand.NextFloat(0.64f, 0.86f);
			var tag = new Bullet
			{
				Position = new Vector2(x, box.Top + 8f), HitSize = new Vector2(16f, 12f), Harmful = false, Lifetime = 400,
				OnDraw = b => ColdShots.DrawTag(b.Position, Blue, Age(b)),
			};
			tag.OnUpdate = b =>
			{
				b.Velocity = new Vector2((float)Math.Cos(b.Age * 0.06f) * 0.9f, 0.62f);
				Rectangle at = b.Hitbox;
				at.Inflate(6, 6);
				if (at.Contains(battle.SoulCenter.ToPoint()))
				{
					b.Dead = true;
					caught();
					AttackSfx.Vanilla(SoundID.Item37, 0.6f, 0.5f);
				}
				else if (b.Position.Y > battle.Box.Bottom - 5f)
					b.Dead = true;
			};
			battle.Spawn(tag);
			AttackSfx.Appear();
		}

		private static float Age(Bullet b) => 1f + 2f * (float)Math.Abs(Math.Sin(b.Age * 0.12f));
	}

	/// <summary>
	/// Lumpkin, running about in the box. Anything that would hit him has melted by then, and whoever's right beside him is just as
	/// safe: all there is to it is keeping up.
	/// </summary>
	public class Runner : Around
	{
		public const float Safe = 27f, Beside = 34f, Lane = 24f;
		/// <summary>It's a race: he goes for it.</summary>
		public bool Fast;
		private readonly Action<float> after;
		private Vector2 at, to;
		private int near, all, corner, turn = 1;

		public Runner(EnemyAttack inner, Action<float> after) : base(inner) => this.after = after;

		public override void Update(BattleSystem battle, int tick)
		{
			base.Update(battle, tick);
			Rectangle box = battle.Box;
			if (tick <= 1 || at == Vector2.Zero)
				at = to = new Vector2(box.Right - Lane, box.Center.Y);
			Vector2 way = to - at;
			if (way.Length() < 4f)
			{
				// Laps, close to the edge: from the middle nobody keeps up with him. Sometimes he turns round
				if (Main.rand.NextBool(4))
					turn = -turn;
				corner = (corner + turn + 4) % 4;
				to = new Vector2(corner is 0 or 3 ? box.Right - Lane : box.Left + Lane, corner is 0 or 1 ? box.Top + Lane + 6f : box.Bottom - Lane + 6f);
			}
			// (He goes in bursts. He's three feet tall)
			float speed = (Fast ? 1.25f : 0.85f) + (tick % 105 < 26 ? 0.8f : 0f);
			at += way.SafeNormalize(Vector2.Zero) * Math.Min(speed, way.Length());
			at = Vector2.Clamp(at, new Vector2(box.Left + 12f, box.Top + 18f), new Vector2(box.Right - 12f, box.Bottom - 8f));
			foreach (Bullet b in battle.Bullets)
				if (b.Harmful && !b.Waiting && Vector2.Distance(b.Position, at) < Safe)
					b.Dead = true;
			all++;
			if (Vector2.Distance(battle.SoulCenter, at) < Beside)
				near++;
			after(near / (float)all);
			Vector2 here = at;
			bool left = way.X < 0f, with = Vector2.Distance(battle.SoulCenter, at) < Beside;
			battle.DrawOverBullets(() => Draw(here, left, with, tick));
		}

		private static void Draw(Vector2 at, bool left, bool with, int tick)
		{
			// Where it's safe: drips, going round
			for (int i = 0; i < 12; i++)
			{
				Vector2 p = at + (i * MathHelper.TwoPi / 12f + tick * 0.02f).ToRotationVector2() * Safe;
				DrDraw.Rect(p.X - 1f, p.Y - 1f, 2f, 2f, Shots.Ice * (with ? 1f : 0.45f));
			}
			float hop = Math.Abs((float)Math.Sin(tick * 0.25f)) * 3f, side = left ? -1f : 1f, x = at.X, y = at.Y - hop;
			Color shade = new(150, 190, 235), black = new(30, 32, 60);
			DrDraw.Ball(new Vector2(x, y + 2f), 7f, black);
			DrDraw.Ball(new Vector2(x, y + 2f), 6f, shade);
			DrDraw.Ball(new Vector2(x - 1f, y + 1f), 4.5f, Color.White);
			DrDraw.Ball(new Vector2(x + side, y - 7f), 5.5f, black);
			DrDraw.Ball(new Vector2(x + side, y - 7f), 4.5f, Color.White);
			DrDraw.Rect(x + side - 6f, y - 12f, 12f, 2f, black);
			DrDraw.Rect(x + side - 4f, y - 18f, 8f, 6f, new Color(74, 95, 155));
			DrDraw.Rect(x + side - 4f, y - 14f, 8f, 2f, new Color(216, 87, 122));
			DrDraw.Rect(x + side * 2f - 1f, y - 9f, 2f, 2f, black);
			DrDraw.Rect(left ? x - 10f : x + 4f, y - 7f, 6f, 2f, new Color(255, 150, 60));
		}
	}

	/// <summary>
	/// The dial's in the box, and touching it turns it. Every other thing thrown is ice, and the rest is steam: with the heating
	/// off only the ice hurts, with it on only the steam. A bar over the box says how the time's been shared out.
	/// </summary>
	public class Dialled : Around
	{
		/// <summary>How far off half and half still counts as the middle.</summary>
		public const float Middle = 0.16f;
		private static readonly Color Steam = new(255, 140, 80);
		private readonly Action<float> after;
		private readonly HashSet<Bullet> seen = new();
		private bool warm, armed;
		private int hot, all, turned = -99;

		public Dialled(EnemyAttack inner, Action<float> after) : base(inner) => this.after = after;

		public override void Update(BattleSystem battle, int tick)
		{
			base.Update(battle, tick);
			Rectangle box = battle.Box;
			var dial = new Vector2(box.Center.X, box.Top + box.Height * 0.3f);
			foreach (Bullet b in battle.Bullets)
				if (b.Harmful && b.HitTest == null && seen.Add(b))
					Mark(b, seen.Count % 2 == 0);
			bool on = Vector2.Distance(battle.SoulCenter, dial) < 15f;
			if (on && armed)
			{
				(warm, turned) = (!warm, tick);
				AttackSfx.Vanilla(SoundID.Item37, 0.7f, warm ? 0.3f : -0.3f);
			}
			// (They have to get off it before it turns again)
			armed = !on && (armed || Vector2.Distance(battle.SoulCenter, dial) > 20f);
			all++;
			if (warm)
				hot++;
			float share = hot / (float)all;
			after(share);
			(bool w, int since) = (warm, tick - turned);
			battle.DrawOverBullets(() => Draw(dial, box, w, since, share));
		}

		/// <summary>Ice looks like what it is; steam's a puff. What can't hurt just now is only just there.</summary>
		private void Mark(Bullet b, bool steam)
		{
			Action<Bullet> draw = b.OnDraw, update = b.OnUpdate;
			float r = Math.Clamp(Math.Max(b.HitSize.X, b.HitSize.Y) / 2f + 1f, 4f, 11f);
			b.Harmful = steam == warm;
			b.OnUpdate = s =>
			{
				update?.Invoke(s);
				s.Harmful = steam == warm;
			};
			b.OnDraw = s =>
			{
				if (steam != warm)
				{
					DrDraw.Ball(s.Position, r * 0.7f, (steam ? Steam : Shots.Ice) * 0.28f);
					return;
				}
				if (steam)
				{
					DrDraw.Ball(s.Position, r + 1f, new Color(150, 50, 40));
					DrDraw.Ball(s.Position, r, Steam);
					DrDraw.Ball(s.Position - new Vector2(1f, 2f), r * 0.55f, new Color(255, 225, 180));
				}
				else if (draw != null)
					draw(s);
				else
					s.DrawSprite();
			};
		}

		private static void Draw(Vector2 at, Rectangle box, bool warm, int since, float share)
		{
			float swell = since < 12 ? 3f - since / 4f : 0f;
			Color tint = warm ? Steam : Shots.Ice;
			DrDraw.Ball(at, 13f + swell, Color.White);
			DrDraw.Ball(at, 11f + swell, warm ? new Color(140, 56, 70) : new Color(43, 54, 99));
			DrDraw.Line(at, at + new Vector2(warm ? 7f : -7f, -5f), 2f, Color.White);
			DrDraw.Rect(at.X - 1f, at.Y - 10f, 2f, 3f, new Color(240, 196, 140));
			float wide = 90f, left = box.Center.X - wide / 2f, top = box.Top - 16f;
			DrDraw.Rect(left - 2f, top - 2f, wide + 4f, 10f, Color.Black);
			DrDraw.Rect(left, top, wide / 2f, 6f, Shots.Ice * 0.55f);
			DrDraw.Rect(left + wide / 2f, top, wide / 2f, 6f, Steam * 0.55f);
			DrDraw.Rect(left + wide * (0.5f - Middle), top, wide * Middle * 2f, 6f, new Color(240, 230, 200));
			DrDraw.Rect(left + wide * share - 2f, top - 3f, 4f, 12f, tint);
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
			OnDraw = b => DrawTag(b.Position, Stamp),
		};

		/// <param name="glow">How wide it shines, if it's worth looking at.</param>
		public static void DrawTag(Vector2 at, Color stamp, float glow = 0f)
		{
			float x = at.X, y = at.Y;
			if (glow > 0f)
				DrDraw.Outline(x - 8f - glow, y - 6f - glow, 16f + glow * 2f, 12f + glow * 2f, Color.White, 1);
			DrDraw.Rect(x - 8f, y - 6f, 16f, 12f, Color.Black);
			DrDraw.Rect(x - 7f, y - 5f, 14f, 10f, Paper);
			DrDraw.Rect(x - 5f, y - 1f, 2f, 2f, Color.Black);
			DrDraw.Rect(x - 1f, y - 2f, 6f, 4f, stamp);
		}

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
