using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using Way = MercyMode.DarkWorld.DarkWalk.Way;

namespace MercyMode.DarkWorld.Chapters
{
	public sealed partial class ColdStorage
	{
		/// <summary>Something that's only there while a condition holds.</summary>
		private sealed class Prop : DarkGadget
		{
			private readonly RoomPiece art;
			private readonly Vector2 foot;
			private readonly string when;
			public Prop(string key, RoomPiece art, Vector2 foot, string when) : base(key) => (this.art, this.foot, this.when) = (art, foot, when);
			public override bool Blocks(RectangleF r) => DarkStory.Is(when) && new RectangleF(foot.X - 14f, foot.Y - 12f, 28f, 12f).Touches(r);
			public override void Draw(int age)
			{
				if (DarkStory.Is(when))
					Map.Actors.Add((foot.Y, () => art.Draw(foot, false)));
			}
			public override IEnumerable<PuzzleStep> Solution() => Enumerable.Empty<PuzzleStep>();
		}

		/// <summary>
		/// Lumpkin's bucket on a sledge: a push, and he goes until something stops him. What stops him are heaps of snow ('o').
		/// Where nobody could push him on from he doesn't stay: he's back at the top, and he'd do it again.
		/// </summary>
		private sealed class Sledge : PushPuzzle
		{
			/// <summary>What's heard as he comes to a stop, the first that applies.</summary>
			public DarkScene[] Said = Array.Empty<DarkScene>();
			/// <summary>And when he's back at the top.</summary>
			public DarkScene[] Again = Array.Empty<DarkScene>();
			private Point last;
			private int since;
			private bool stuck;

			public Sledge(string key, Point start, Point mark) : base(key, new[] { start }, new[] { mark })
			{
				Slides = true;
				last = start;
				DrawBlock = (_, foot) => Big("Sledge").Draw(foot, false);
				DrawMark = (_, at, on) => Big(on ? "MarkOn" : "MarkOff").Draw(new Vector2(at.X * T + 10f, at.Y * T + 18f), false);
			}

			public override void Enter()
			{
				base.Enter();
				last = Now[0];
				since = 0;
				stuck = false;
			}

			public override void Update(Vector2 feet, bool walking, Way? held)
			{
				base.Update(feet, walking, held);
				if (stuck && !Solved)
				{
					// (Not onto their toes)
					if (Vector2.Distance(feet, Middle(Start[0])) < 1.6f * T)
						return;
					Enter();
					Noise("wing", Terraria.ID.SoundID.Item1);
					DarkStory.Play(DarkStory.Pick(Again));
					return;
				}
				if (Now[0] == last)
					return;
				// (After he's got there, not on the way)
				if (++since < 6 * (Math.Abs(Now[0].X - last.X) + Math.Abs(Now[0].Y - last.Y)))
					return;
				(last, since) = (Now[0], 0);
				if (Solved)
					return;
				stuck = Solve(Under(feet), Now) == null;
				if (!stuck)
					DarkStory.Play(DarkStory.Pick(Said));
			}

			public override void Draw(int age)
			{
				base.Draw(age);
				foreach (Point p in Room.All('o'))
				{
					var foot = new Vector2(p.X * T + 10f, p.Y * T + 19f);
					Map.Actors.Add((foot.Y, () => Big("Heap" + (p.X * 7 + p.Y * 3) % 3).Draw(foot, false)));
				}
			}

			public override IEnumerable<DarkScene> Scenes() => base.Scenes().Concat(Said).Concat(Again);

			/// <summary>Heaps in a room, where he starts and where he has to go, so that it takes so many pushes.</summary>
			public static (string[] rows, Point start, Point mark) Draw(Dice dice, Func<Plan> room, int least, int most)
			{
				(string[], Point, Point)? best = null;
				int bestOff = int.MaxValue;
				for (int go = 0; go < 6000 && bestOff > 0; go++)
				{
					Plan plan = room();
					string[] bare = plan.Rows;
					var floor = Tiles(bare);
					var mark = new Point(17, 6 + dice.Next(2));
					Point start = new(dice.Between(5, 8), dice.Between(5, 8));
					// (Nothing where they come in and nothing where they go out)
					var spots = dice.Shuffle(floor.Where(p => p.Y >= 4 && p.X < 18 && p != start && p != mark && !(p.X is 4 or 5 && p.Y < 6) && !(p.X >= 16 && p.Y is 6 or 7)));
					var heaps = spots.Take(6 + dice.Next(4)).ToHashSet();
					floor.ExceptWith(heaps);
					if (Pushes(floor, start, new Point(4, 4), mark) is not int n)
						continue;
					int off = Math.Max(0, Math.Max(least - n, n - most));
					if (off >= bestOff)
						continue;
					bestOff = off;
					foreach (Point p in heaps)
						plan.Set(p.X, p.Y, 'o');
					best = (plan.Rows, start, mark);
				}
				return best ?? throw new InvalidOperationException("slope: no way down comes out");
			}

			private static HashSet<Point> Tiles(string[] rows) => Enumerable.Range(0, rows.Length).SelectMany(y => Enumerable.Range(0, rows[y].Length).Where(x => rows[y][x] == '.').Select(x => new Point(x, y))).ToHashSet();

			/// <summary>The fewest pushes to the mark; null if there's no way.</summary>
			private static int? Pushes(HashSet<Point> floor, Point sledge, Point player, Point mark)
			{
				HashSet<Point> Reach(Point s, Point from)
				{
					var got = new HashSet<Point> { from };
					var todo = new Queue<Point>(got);
					while (todo.TryDequeue(out Point at))
						foreach (Way w in Ways)
							if (at + Dir(w) is Point p && p != s && floor.Contains(p) && got.Add(p))
								todo.Enqueue(p);
					return got;
				}
				(Point, Point) Name(Point s, Point p) => (s, Reach(s, p).OrderBy(q => q.Y * 999 + q.X).First());
				var first = Name(sledge, player);
				var far = new Dictionary<(Point s, Point p), int> { [first] = 0 };
				var next = new Queue<(Point s, Point p)>();
				next.Enqueue(first);
				while (next.TryDequeue(out var now))
				{
					if (now.s == mark)
						return far[now];
					var reach = Reach(now.s, now.p);
					foreach (Way w in Ways)
					{
						Point d = Dir(w), at = now.s;
						if (!reach.Contains(at - d))
							continue;
						while (floor.Contains(at + d))
							at += d;
						if (at != now.s && Name(at, now.s - d) is var then && far.TryAdd(then, far[now] + 1))
							next.Enqueue(then);
					}
				}
				return null;
			}
		}
	}
}
