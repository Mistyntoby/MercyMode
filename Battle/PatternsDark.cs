using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace MercyMode.Battle
{
	/// <summary>Bullets of the Dark World's enemies, all drawn here.</summary>
	public static class DarkShots
	{
		public static readonly Color Current = new(140, 255, 255);

		/// <summary>A square of light.</summary>
		public static Bullet Pixel(Vector2 pos, Vector2 vel, Color color, float size = 7f) => new()
		{
			Position = pos, Velocity = vel, Color = color, HitSize = new Vector2(size - 1f), DamageMult = 0.75f, SoundOnSpawn = true,
			OnDraw = b =>
			{
				DrDraw.Rect(b.Position.X - size / 2f - 1f, b.Position.Y - size / 2f - 1f, size + 2f, size + 2f, b.Color * 0.35f);
				DrDraw.Rect(b.Position.X - size / 2f, b.Position.Y - size / 2f, size, size, b.Color);
				DrDraw.Rect(b.Position.X - size / 2f + 2f, b.Position.Y - size / 2f + 2f, size - 4f, size - 4f, Color.White);
			},
		};

		/// <summary>A crackling ball of current.</summary>
		public static Bullet Spark(Vector2 pos, Vector2 vel, float size) => new()
		{
			Position = pos, Velocity = vel, Color = Current, HitSize = new Vector2(size * 0.65f), DamageMult = 0.8f, SoundOnSpawn = true,
			OnDraw = b =>
			{
				for (int i = 0; i < 4; i++)
				{
					float a = b.Age / 2 * 1.9f + i * MathHelper.PiOver2 + (float)Math.Sin(b.Age / 2 * 3.1f + i) * 0.5f;
					Vector2 mid = b.Position + a.ToRotationVector2() * size * 0.3f;
					DrDraw.Line(b.Position, mid, 3f, b.Color);
					DrDraw.Line(mid, mid + (a + 0.9f).ToRotationVector2() * size * 0.3f, 2f, Color.White);
				}
				DrDraw.Ball(b.Position, size * 0.28f, Color.White);
			},
		};

		/// <summary>A plug, prongs first; <paramref name="dir"/> is the way it will go.</summary>
		public static Bullet Plug(Vector2 pos, Vector2 dir)
		{
			Vector2 ahead = dir == Vector2.Zero ? Vector2.UnitX : Vector2.Normalize(dir), across = new(-ahead.Y, ahead.X);
			return new Bullet
			{
				Position = pos, HitSize = new Vector2(20f, 14f), DamageMult = 1f, SoundOnSpawn = true,
				OnDraw = b =>
				{
					Vector2 p = b.Position;
					// The cable it drags behind it
					DrDraw.Line(p - ahead * 160f, p - ahead * 8f, 5f, new Color(24, 130, 96));
					DrDraw.Line(p - ahead * 160f, p - ahead * 8f, 2f, new Color(110, 235, 150));
					DrDraw.Line(p - ahead * 9f, p + ahead * 5f, 16f, new Color(92, 104, 160));
					DrDraw.Line(p - ahead * 9f + across * 5f, p + ahead * 5f + across * 5f, 3f, new Color(150, 166, 224));
					foreach (float s in new[] { -4f, 4f })
						DrDraw.Line(p + ahead * 5f + across * s, p + ahead * 14f + across * s, 3f, new Color(255, 245, 180));
				},
			};
		}

		/// <summary>A dust bunny.</summary>
		public static Bullet Fluff(Vector2 pos, Vector2 vel, float radius) => new()
		{
			Position = pos, Velocity = vel, Color = new Color(190, 184, 210), HitSize = new Vector2(radius * 1.4f), DamageMult = 0.75f, SoundOnSpawn = true,
			OnDraw = b =>
			{
				for (int i = 0; i < 9; i++)
				{
					float a = i * 0.698f + b.Age * 0.05f;
					DrDraw.Line(b.Position, b.Position + a.ToRotationVector2() * radius * (i % 2 == 0 ? 1.25f : 0.95f), 2f, b.Color * 0.8f);
				}
				DrDraw.Ball(b.Position, radius * 0.75f, b.Color);
			},
		};

		/// <summary>How far a point is from the piece of line between two others.</summary>
		public static float FromLine(Vector2 p, Vector2 a, Vector2 b)
		{
			Vector2 d = b - a;
			float t = d.LengthSquared() < 0.001f ? 0f : MathHelper.Clamp(Vector2.Dot(p - a, d) / d.LengthSquared(), 0f, 1f);
			return Vector2.Distance(p, a + d * t);
		}

		/// <summary>Something long and thin that hurts all along it. The SOUL counts as round.</summary>
		public static bool LineHits(Rectangle soul, Vector2 a, Vector2 b, float width) =>
			FromLine(soul.Center.ToVector2(), a, b) < width / 2f + soul.Width / 2f;
	}

	/// <summary>Empty windows open in the box, one of them over the SOUL, and load: once they have, they're solid for a moment.</summary>
	public class PopUps : RepeatingAttack
	{
		public int Windows = 2, Warn = 42, Hold = 20;

		public PopUps(int every)
		{
			Every = every;
			StopBeforeEnd = 70;
		}

		protected override void Spawn(BattleSystem battle, int index)
		{
			Rectangle box = battle.Box;
			for (int i = 0; i < Windows; i++)
			{
				int w = Main.rand.Next(48, 66), h = Main.rand.Next(38, 52);
				Vector2 at = i == 0 ? battle.SoulCenter : new Vector2(Main.rand.NextFloat(box.Left, box.Right), Main.rand.NextFloat(box.Top, box.Bottom));
				int x = (int)MathHelper.Clamp(at.X - w / 2f, box.Left + 2, box.Right - w - 2), y = (int)MathHelper.Clamp(at.Y - h / 2f, box.Top + 2, box.Bottom - h - 2);
				battle.Spawn(Window(new Rectangle(x, y, w, h)));
			}
			AttackSfx.Appear();
		}

		private Bullet Window(Rectangle r)
		{
			int warn = Warn;
			return new Bullet
			{
				Position = r.Center.ToVector2(), Harmful = false, Lifetime = Warn + Hold, DestroyOnHit = false, DamageMult = 1f,
				HitTest = (_, soul) => new Rectangle(r.X + 3, r.Y + 3, r.Width - 6, r.Height - 6).Intersects(soul),
				OnUpdate = b =>
				{
					if (b.Age != warn)
						return;
					b.Harmful = true;
					AttackSfx.Fire();
				},
				OnDraw = b =>
				{
					bool solid = b.Age >= warn;
					float open = Math.Min(1f, b.Age / 6f), load = Math.Min(1f, b.Age / (float)warn);
					float w = r.Width * open, h = r.Height * open, x = r.Center.X - w / 2f, y = r.Center.Y - h / 2f;
					Color bar = new(255, 96, 150);
					DrDraw.Rect(x, y, w, h, solid ? new Color(236, 240, 255) : new Color(70, 60, 110) * 0.45f);
					DrDraw.Rect(x, y, w, 8f * open, solid ? bar : bar * 0.6f);
					DrDraw.Rect(x + w - 8f, y + 1f, 6f * open, 6f * open, new Color(255, 220, 90) * (solid ? 1f : 0.7f));
					DrDraw.Outline(x, y, w, h, solid ? Color.White : bar, solid ? 2f : 1f);
					if (solid)
						return;
					// Its progress bar says when
					DrDraw.Outline(x + 6f, y + h / 2f, Math.Max(0f, w - 12f), 6f, Color.White * 0.8f, 1f);
					DrDraw.Rect(x + 7f, y + h / 2f + 1f, Math.Max(0f, w - 14f) * load, 4f, new Color(120, 240, 230));
				},
			};
		}
	}

	/// <summary>A mouse pointer follows the SOUL, stops, and clicks: pixels fly out from there.</summary>
	public class CursorHunt : EnemyAttack
	{
		public int Pixels = 8;
		private readonly int every;
		private Bullet cursor;

		public CursorHunt(int every) => this.every = every;

		public override void Update(BattleSystem battle, int tick)
		{
			if (cursor == null)
			{
				Rectangle box = battle.Box;
				cursor = new Bullet { Position = new Vector2(box.Right + 40, box.Top - 20), Harmful = false, Lifetime = Duration, OffscreenMargin = 300f, OnDraw = Draw };
				battle.Spawn(cursor);
			}
			int t = tick % every;
			// Follows until just before the click; then it's too late to change its mind
			if (t < every - 16)
				cursor.Position = Vector2.Lerp(cursor.Position, battle.SoulCenter, 0.07f);
			if (t != every - 1 || tick > Duration - 50)
				return;
			AttackSfx.Fire();
			battle.AddEffect(new Shockwave(cursor.Position, Color.White, 34f));
			// The click itself: only right under the pointer, and it's been standing still for a quarter of a second
			battle.Spawn(new Bullet
			{
				Position = cursor.Position, HitSize = new Vector2(22f), Lifetime = 8, DestroyOnHit = false,
				OnDraw = b => DrDraw.Ball(b.Position, 14f - b.Age, Color.White * (1f - b.Age / 9f)),
			});
			float turn = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < Pixels; i++)
			{
				Vector2 way = (turn + i * MathHelper.TwoPi / Pixels).ToRotationVector2();
				// Starts slow and close, so being on top of the click isn't a hit by itself
				Bullet b = DarkShots.Pixel(cursor.Position + way * 26f, way * 0.6f, i % 2 == 0 ? new Color(255, 96, 150) : new Color(120, 240, 230));
				b.Acceleration = way * 0.045f;
				battle.Spawn(b);
			}
		}

		private void Draw(Bullet b)
		{
			int t = b.Age % every;
			bool set = t >= every - 16;
			Vector2 p = b.Position;
			Color c = set ? new Color(255, 220, 90) : Color.White;
			// Corners that close in on the point, so it can be seen past the SOUL
			float r = set ? MathHelper.Lerp(30f, 12f, (t - (every - 16)) / 15f) : 26f;
			foreach (int x in new[] { -1, 1 })
				foreach (int y in new[] { -1, 1 })
				{
					Color edge = c * (set ? 1f : 0.55f);
					DrDraw.Rect(p.X + x * r - (x > 0 ? 8f : 0f), p.Y + y * r - 1f, 8f, 2f, edge);
					DrDraw.Rect(p.X + x * r - 1f, p.Y + y * r - (y > 0 ? 8f : 0f), 2f, 8f, edge);
				}
			// The outline first, all of it, and then point, edges and tail over that
			for (int i = 0; i < 14; i++)
				DrDraw.Rect(p.X - 2f, p.Y + i * 2f - 2f, Math.Max(2f, i * 1.6f) + 4f, 6f, Color.Black);
			DrDraw.Line(p + new Vector2(8f, 26f), p + new Vector2(14f, 38f), 8f, Color.Black);
			for (int i = 0; i < 14; i++)
				DrDraw.Rect(p.X, p.Y + i * 2f, Math.Max(2f, i * 1.6f), 2f, c);
			DrDraw.Line(p + new Vector2(8f, 24f), p + new Vector2(14f, 36f), 4f, c);
		}
	}

	/// <summary>Cables drop across the box, one of them over the SOUL, and then the current's switched on.</summary>
	public class LiveWires : RepeatingAttack
	{
		public int Wires = 2, Warn = 40, Hold = 16;

		public LiveWires(int every)
		{
			Every = every;
			StopBeforeEnd = 66;
		}

		protected override void Spawn(BattleSystem battle, int index)
		{
			Rectangle box = battle.Box;
			// Fanned out from each other, so there's always a wedge between them
			float turn = Main.rand.NextFloat(MathHelper.Pi);
			for (int i = 0; i < Wires; i++)
			{
				Vector2 way = (turn + i * MathHelper.Pi / Wires).ToRotationVector2();
				Vector2 through = i == 0 ? battle.SoulCenter : new Vector2(Main.rand.NextFloat(box.Left + 30, box.Right - 30), Main.rand.NextFloat(box.Top + 30, box.Bottom - 30));
				battle.Spawn(Wire(through - way * 150f, through + way * 150f));
			}
			AttackSfx.Appear();
		}

		private Bullet Wire(Vector2 a, Vector2 b)
		{
			int warn = Warn;
			return new Bullet
			{
				Position = (a + b) / 2f, Harmful = false, Lifetime = Warn + Hold, DestroyOnHit = false, DamageMult = 0.95f,
				HitTest = (_, soul) => DarkShots.LineHits(soul, a, b, 5f),
				OnUpdate = x =>
				{
					if (x.Age != warn)
						return;
					x.Harmful = true;
					AttackSfx.Fire();
				},
				OnDraw = x =>
				{
					if (x.Age < warn)
					{
						float t = x.Age / (float)warn;
						DrDraw.Line(a, b, 3f, new Color(24, 130, 96) * Math.Min(1f, x.Age / 8f));
						// A spark runs along it before the rest
						Vector2 at = Vector2.Lerp(a, b, t);
						DrDraw.Line(at - (b - a) * 0.05f, at, 3f, x.Age / 3 % 2 == 0 ? Color.White : DarkShots.Current);
						return;
					}
					Vector2 across = Vector2.Normalize(new Vector2(-(b - a).Y, (b - a).X)), last = a;
					DrDraw.Line(a, b, 8f, DarkShots.Current * 0.35f);
					for (int i = 1; i <= 20; i++)
					{
						Vector2 next = Vector2.Lerp(a, b, i / 20f) + across * (float)Math.Sin(i * 2.7f + x.Age / 2 * 2.3f) * 4f;
						DrDraw.Line(last, next, 3f, i % 3 == 0 ? Color.White : DarkShots.Current);
						last = next;
					}
				},
			};
		}
	}

	/// <summary>Wind across the box, from one side and then the other, that carries the SOUL and a lot of dust with it.</summary>
	public class Gusts : EnemyAttack
	{
		/// <summary>Pixels a tick it moves the SOUL (which does 2).</summary>
		public float Push = 0.75f;
		private const int Blow = 100, Rest = 24;
		private readonly int every;
		private readonly int first = Main.rand.NextBool() ? 1 : -1;
		private int thrown;

		public Gusts(int every) => this.every = every;

		public override void Update(BattleSystem battle, int tick)
		{
			int t = tick % (Blow + Rest), side = tick / (Blow + Rest) % 2 == 0 ? first : -first;
			Rectangle box = battle.Box;
			// Streaks of air a moment before it pushes, to see which way
			if (t < Blow - 10 && tick % 4 == 0)
			{
				float y = Main.rand.NextFloat(box.Top + 4, box.Bottom - 4);
				battle.Spawn(new Bullet
				{
					Position = new Vector2(side > 0 ? box.Left : box.Right, y), Velocity = new Vector2(side * 6f, 0f), Harmful = false, Lifetime = box.Width / 6,
					OnDraw = b => DrDraw.Line(b.Position - new Vector2(side * 16f, 0f), b.Position, 1f, new Color(150, 240, 255) * 0.5f),
				});
			}
			if (t == 1)
				AttackSfx.Appear();
			if (t < 18 || t >= Blow)
				return;
			battle.PullSoul(new Vector2(side * Push, 0f));
			if (tick % every != 0 || tick > Duration - 50)
				return;
			// Every third one comes in level with the SOUL and nearly straight, so a corner's no place to sit it out
			bool aimed = thrown++ % 3 == 0;
			float height = aimed ? MathHelper.Clamp(battle.SoulCenter.Y, box.Top + 6, box.Bottom - 6) : Main.rand.NextFloat(box.Top + 6, box.Bottom - 6);
			Bullet d = DarkShots.Fluff(new Vector2(side > 0 ? box.Left - 16 : box.Right + 16, height),
				new Vector2(side * Main.rand.NextFloat(2f, 3.2f), 0f), Main.rand.NextFloat(4f, 7f));
			float phase = Main.rand.NextFloat(MathHelper.TwoPi);
			d.OnUpdate += b => b.Velocity.Y = (float)Math.Sin(b.Age / 13f + phase) * (aimed ? 0.15f : 0.7f);
			battle.Spawn(d);
		}
	}

	/// <summary>A fan in the middle of the box: keep up with the gap between its blades. It changes direction once.</summary>
	public class FanBlades : EnemyAttack
	{
		public int Arms = 2;
		/// <summary>How far it turns a tick at full speed.</summary>
		public float Turn = 0.018f;
		private const int Warn = 50;
		private float angle = Main.rand.NextFloat(MathHelper.TwoPi);
		private bool made;

		public override void Update(BattleSystem battle, int tick)
		{
			// Winds up, slows to a stop in the middle, and goes back the other way
			float half = Duration / 2f;
			float speed = MathHelper.Clamp((tick - Warn) / 40f, 0f, 1f) * MathHelper.Clamp((half - tick) / 24f, -1f, 1f);
			angle += Turn * speed;
			if (tick % 60 == 0 && tick > Warn && tick < Duration - 60)
			{
				// And now and then a bit of dust along the edge
				Rectangle b = battle.Box;
				battle.Spawn(DarkShots.Fluff(new Vector2(Main.rand.NextFloat(b.Left + 10, b.Right - 10), b.Top - 14), new Vector2(0f, 1.5f), 5f));
			}
			if (made)
				return;
			made = true;
			Vector2 at = battle.Box.Center.ToVector2();
			AttackSfx.Appear();
			for (int i = 0; i < Arms; i++)
			{
				float own = i * MathHelper.TwoPi / Arms;
				battle.Spawn(new Bullet
				{
					Position = at, Harmful = false, Lifetime = Duration, DestroyOnHit = false, DamageMult = 0.9f,
					HitTest = (_, soul) => DarkShots.LineHits(soul, at, at + (angle + own).ToRotationVector2() * 100f, 8f),
					OnUpdate = b => b.Harmful = b.Age >= Warn,
					OnDraw = b =>
					{
						Vector2 way = (angle + own).ToRotationVector2(), across = new(-way.Y, way.X);
						float show = b.Age >= Warn ? 1f : b.Age / 4 % 2 == 0 ? 0.45f : 0.2f;
						DrDraw.Line(at, at + way * 100f, 12f, new Color(40, 90, 90) * show);
						DrDraw.Line(at + across * 2f, at + way * 100f + across * 2f, 6f, new Color(120, 230, 190) * show);
						DrDraw.Ball(at, 11f, new Color(74, 84, 140));
						DrDraw.Ball(at, 6f, new Color(255, 250, 225));
					},
				});
			}
		}
	}
}
