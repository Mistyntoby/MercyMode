using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using Terraria;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// Small life in the rooms, for looks only: loose bits of light that drift up out of the floor, and skitters, thumbnail-sized
	/// blocks with legs that run off when someone comes close.
	/// </summary>
	public static class DarkBits
	{
		private sealed class Skitter
		{
			public Vector2 Pos, Goal;
			public int Wait, Colour, Fright;
		}

		private static readonly Color[] colours = { new(255, 96, 150), new(120, 240, 230), new(255, 220, 90), new(150, 130, 255) };
		private static readonly List<Skitter> skitters = new();
		private static readonly List<Vector2> open = new();
		private const float Cell = 10f;
		private static readonly HashSet<Point> floor = new();
		/// <summary>All of them on floor that can be walked on (the lab).</summary>
		public static bool OnFloor => skitters.All(s => floor.Contains((s.Pos / Cell).ToPoint()));

		public static int Count => skitters.Count;

		public static void ComeIn(DarkMap map)
		{
			skitters.Clear();
			open.Clear();
			floor.Clear();
			if (Main.dedServ && !Lab.LabSystem.Enabled || !map.Lively)
				return;
			// Only where someone could walk: most of a room without a wall in it is a drop, or the wall itself
			foreach (Vector2 p in map.Floor(Cell).OrderBy(p => p.Y).ThenBy(p => p.X))
			{
				floor.Add((p / Cell).ToPoint());
				if ((int)(p.X / Cell) % 2 == 0 && (int)(p.Y / Cell) % 2 == 0 && !map.Slides.Any(s => s.Touches(new RectangleF(p.X - 6f, p.Y - 6f, 12f, 12f))))
					open.Add(p);
			}
			int many = open.Count < 6 ? 0 : Math.Clamp(open.Count / 9, 3, 12);
			for (int i = 0; i < many; i++)
			{
				Vector2 at = open[(i * 2 + 1) * open.Count / (many * 2)];
				skitters.Add(new Skitter { Pos = at, Goal = at, Wait = i * 23 % 90, Colour = i % colours.Length });
			}
		}

		public static void Update(DarkMap map, Vector2 player)
		{
			foreach (Skitter s in skitters)
			{
				if (Vector2.DistanceSquared(s.Pos, player) < 34f * 34f && s.Fright == 0)
				{
					Vector2 away = s.Pos - player;
					away = away.LengthSquared() < 1f ? Vector2.UnitX : Vector2.Normalize(away);
					s.Goal = s.Pos + away * 50f;
					s.Fright = 40;
					s.Wait = 0;
				}
				float fast = s.Fright > 0 ? 2.4f : 0.6f;
				if (s.Fright > 0)
					s.Fright--;
				if (s.Wait > 0)
				{
					s.Wait--;
					continue;
				}
				Vector2 d = s.Goal - s.Pos;
				Vector2 to = d.Length() <= fast ? s.Goal : s.Pos + Vector2.Normalize(d) * fast;
				bool there = d.Length() <= fast;
				if (!there && floor.Contains((to / Cell).ToPoint()) && !map.Blocked(new RectangleF(to.X - 3f, to.Y - 3f, 6f, 4f)))
				{
					s.Pos = to;
					continue;
				}
				s.Wait = Main.rand.Next(40, 160);
				s.Goal = s.Pos + new Vector2(Main.rand.NextFloat(-30f, 30f), Main.rand.NextFloat(-18f, 18f));
			}
		}

		public static IEnumerable<(float y, Action draw)> Actors(int age) => skitters.Select(s => (s.Pos.Y, (Action)(() => Draw(s, age))));

		private static void Draw(Skitter s, int age)
		{
			bool moving = s.Wait == 0;
			float hop = moving ? age / 4 % 2 : 0f;
			Color c = colours[s.Colour];
			Vector2 p = DarkWorldSystem.OnPixels(s.Pos);
			DrDraw.Rect(p.X - 3f, p.Y - 0.5f, 6f, 1f, Color.Black * 0.5f);
			DrDraw.Rect(p.X - 2.5f + hop, p.Y - 1.5f, 1f, 1.5f, Color.Black);
			DrDraw.Rect(p.X + 1.5f - hop, p.Y - 1.5f, 1f, 1.5f, Color.Black);
			DrDraw.Rect(p.X - 3f, p.Y - 7f - hop, 6f, 6f, Color.Black);
			DrDraw.Rect(p.X - 2.5f, p.Y - 6.5f - hop, 5f, 5f, c);
			// Two eyes; they blink
			if ((age + s.Colour * 37) % 190 > 6)
			{
				DrDraw.Rect(p.X - 1.5f, p.Y - 5f - hop, 1f, s.Fright > 0 ? 2f : 1.5f, Color.Black);
				DrDraw.Rect(p.X + 0.5f, p.Y - 5f - hop, 1f, s.Fright > 0 ? 2f : 1.5f, Color.Black);
			}
		}

		/// <summary>The drifting lights, over the floor and under whoever's walking on it.</summary>
		public static void DrawMotes(RectangleF screen, int age)
		{
			// (Where each one is only depends on the time, so there's nothing to keep track of)
			for (int i = 0; i < open.Count; i += 4)
			{
				Vector2 from = open[i];
				if (!new RectangleF(from.X - 10f, from.Y - 60f, 20f, 70f).Touches(screen))
					continue;
				float life = ((age + i * 61) % 260) / 260f;
				float a = (float)Math.Sin(life * Math.PI) * 0.9f;
				float size = i % 8 == 0 ? 2.5f : 1.5f;
				DrDraw.Rect(from.X + 4f * (float)Math.Sin(life * 7f + i), from.Y - life * 50f, size, size, colours[i / 4 % colours.Length] * a);
			}
		}
	}
}
