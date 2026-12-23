using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using Terraria;
using Terraria.ID;
using Way = MercyMode.DarkWorld.DarkWalk.Way;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// The player is warm, and that's a nuisance. By letter of the map: 'n' makes them cold, 'h' warm again, 'y' is thin ice that
	/// only holds somebody cold, 'w' a wall of ice that only gives way to somebody warm. Solved on <see cref="To"/>
	/// (warm, if <see cref="Warm"/>). While they're cold there's the flag "cold", for scenes to ask about.
	/// </summary>
	public sealed class WarmthPuzzle : TileGadget
	{
		public const string Cold = "cold";
		public readonly Point To;
		public bool Warm;
		/// <summary>What's said the first time each happens.</summary>
		public DarkScene Chilled, Warmed;

		private static readonly RoomPiece wall = new("Cold/IceWall"), crack = new("Cold/Crack");
		private static readonly RoomPiece[] flakes = { new("Cold/Flake2"), new("Cold/Flake1") };
		private Vector2 safe;
		private bool back;
		private int cracking, lean, puffs;
		private Point broken;

		public WarmthPuzzle(string key, Point to) : base(key) => To = to;

		private static bool IsCold => DarkStory.Flags.Contains(Cold);
		private char At(Point p) => Room.At(p.X, p.Y);

		public override void Enter()
		{
			DarkStory.Flags.Remove(Cold);
			back = false;
			cracking = lean = 0;
			safe = Vector2.Zero;
			if (Solved)
				foreach (Point p in Room.All('w'))
					Room.Change(p.X, p.Y, '.');
		}

		public override bool Blocks(RectangleF r)
		{
			if (DarkStory.AllOpen)
				return false;
			foreach (Point p in Room.All('w'))
				if (At(p) == 'w' && Square(p).Touches(r))
					return true;
			return false;
		}

		/// <summary>Through the ice: they climb out where they stepped on it.</summary>
		public override bool Holds(ref Vector2 feet, Way? held)
		{
			if (!back)
				return false;
			if (cracking > 0)
			{
				cracking--;
				return true;
			}
			Vector2 d = safe - feet;
			if (d.Length() < 3f)
			{
				feet = safe;
				back = false;
				Miss();
			}
			else
				feet += Vector2.Normalize(d) * 3f;
			return true;
		}

		public override void Update(Vector2 feet, bool walking, Way? held)
		{
			puffs++;
			Point at = Under(feet);
			char on = At(at);
			if (on == 'n' && !IsCold)
				Change(Chilled, true);
			else if (on == 'h' && IsCold)
				Change(Warmed, false);
			else if (on == 'y' && !IsCold && !Solved)
			{
				(broken, back, cracking) = (at, true, 14);
				if (safe == Vector2.Zero)
					safe = feet;
				Noise("glassbreak", SoundID.Item27);
			}
			else if (on != 'y')
				safe = Middle(at);
			if (at == To && !(Warm && IsCold))
				Solve();
			// Leaning on the ice is enough, for somebody at 98.6
			if (held is Way w && At(at + Dir(w)) == 'w' && !IsCold)
			{
				if (++lean == 24)
					Melt(at + Dir(w));
			}
			else
				lean = 0;
		}

		private void Change(DarkScene says, bool cold)
		{
			DarkStory.Set(cold ? Cold : "!" + Cold);
			Noise(cold ? "wing" : "heal", cold ? SoundID.Item30 : SoundID.Item20);
			string said = $"said:{Key}{cold}";
			if (says != null && !DarkStory.Flags.Contains(said))
			{
				DarkStory.Set(said);
				DarkStory.Play(says);
			}
		}

		/// <summary>All of it that hangs together.</summary>
		private void Melt(Point p)
		{
			if (At(p) != 'w')
				return;
			Room.Change(p.X, p.Y, '.');
			Noise("noise", SoundID.Item27);
			foreach (Way w in Ways)
				Melt(p + Dir(w));
		}

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			foreach (Point p in Room.All('w'))
				if (At(p) == 'w' && Square(p).Touches(reach))
				{
					if (IsCold)
						DarkWorldSystem.Show("* (It's as cold as you are.\nNeither of you is impressed.)");
					else
						Melt(p);
					return true;
				}
			return false;
		}

		public override void Draw(int age)
		{
			foreach (Point p in Room.All('w'))
				if (At(p) == 'w')
				{
					Vector2 foot = new(p.X * T + T / 2f + (p.Y % 2) * 2 - 1, p.Y * T + T);
					Map.Actors.Add((foot.Y, () => wall.Draw(foot, false)));
				}
			if (back)
				crack.Draw(new Vector2(broken.X * T + T / 2f, broken.Y * T + T), false);
		}

		public override void DrawOver(Vector2 player, int age)
		{
			if (!IsCold)
				return;
			// Frost comes off them, and hangs about
			for (int i = 0; i < 4; i++)
			{
				float t = (puffs + i * 23) % 92 / 92f;
				flakes[i % 2].Draw(new Vector2((float)Math.Round(player.X + (i * 11 - 17) + 3f * (float)Math.Sin(t * 6f + i)), (float)Math.Round(player.Y - 38f + t * 34f)), false);
			}
		}

		public override IEnumerable<DarkScene> Scenes()
		{
			// (So that whoever checks knows the flag is one that happens)
			yield return new DarkScene { Sets = Cold };
			foreach (DarkScene s in base.Scenes().Concat(new[] { Chilled, Warmed }))
				if (s != null)
					yield return s;
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			while (!Solved)
			{
				var way = Path();
				if (way == null)
					yield break;
				foreach (Point p in way)
				{
					if (At(p) == 'w')
					{
						Point d = p - Under(DarkWorldSystem.Pos);
						yield return PuzzleStep.Press(d.X < 0 ? DarkWalk.Way.Left : d.X > 0 ? DarkWalk.Way.Right : d.Y < 0 ? DarkWalk.Way.Up : DarkWalk.Way.Down);
					}
					yield return PuzzleStep.Line(Middle(p));
				}
				yield return PuzzleStep.Wait(3);
				if (!Solved)
					yield break;
			}
		}

		/// <summary>Tile by tile from where they are, or null.</summary>
		private List<Point> Path()
		{
			var first = (at: Under(DarkWorldSystem.Pos), cold: IsCold);
			var came = new Dictionary<(Point at, bool cold), (Point at, bool cold)> { [first] = first };
			var next = new Queue<(Point at, bool cold)>();
			next.Enqueue(first);
			while (next.TryDequeue(out var now))
			{
				if (now.at == To && !(Warm && now.cold))
				{
					var way = new List<Point>();
					for (; now != first; now = came[now])
						way.Add(now.at);
					way.Reverse();
					return way;
				}
				foreach (Way w in Ways)
				{
					Point p = now.at + Dir(w);
					if (!Bare(p))
						continue;
					char c = At(p);
					if (c == 'y' && !now.cold && !Solved || c == 'w' && now.cold)
						continue;
					var then = (p, c == 'n' || c != 'h' && now.cold);
					if (came.TryAdd(then, now))
						next.Enqueue(then);
				}
			}
			return null;
		}
	}

	/// <summary>
	/// The queue: blocks to push, and the player, until everybody's standing on a mark. The marks are given; where the blocks
	/// start is up to the dice. (Its own way of finding the way: with four in the queue the shared one looks at far too much.)
	/// </summary>
	public sealed class ColdQueue : PushPuzzle
	{
		private static readonly RoomPiece[] art = Enumerable.Range(0, 4).Select(i => new RoomPiece($"Cold/Block{i}")).ToArray();
		private static readonly RoomPiece off = new("Cold/MarkOff"), on = new("Cold/MarkOn");

		private ColdQueue(string key, IEnumerable<Point> blocks, IEnumerable<Point> marks) : base(key, blocks, marks) => PlayerCounts = true;

		/// <param name="fixedBlocks">Blocks that start in a certain place; the others are drawn for.</param>
		public static ColdQueue Make(string key, ChapterMap m, Dice dice, Point player, IReadOnlyList<Point> marks, IReadOnlyList<Point> fixedBlocks, IReadOnlyList<Point> spots, int blocks, int least, int most)
		{
			ColdQueue best = null;
			int bestOff = int.MaxValue;
			for (int go = 0; go < 80 && bestOff > 0; go++)
			{
				var free = dice.Shuffle(spots.Where(s => !fixedBlocks.Contains(s) && !marks.Contains(s)));
				var p = new ColdQueue(key, fixedBlocks.Concat(free.Take(blocks - fixedBlocks.Count)), marks) { Map = m };
				int Away(int pushes) => Math.Max(0, Math.Max(least - pushes, pushes - most));
				// (It can't be fewer than the steps there are to go)
				int few = p.Left(p.Start);
				if (few > most && few - most >= bestOff || few <= most && p.Way(player, p.Start) is not { Count: > 0 })
					continue;
				int away = Away(p.Way(player, p.Start)?.Count ?? 999);
				if (away < bestOff)
					(best, bestOff) = (p, away);
			}
			if (best == null)
				throw new InvalidOperationException($"{m.Name}: no queue comes out");
			int first = dice.Next(4);
			best.DrawMark = (_, at, taken) => (taken ? on : off).Draw(new Vector2(at.X * T + 10f, at.Y * T + 18f), false);
			best.DrawBlock = (n, foot) => art[(first + n) % 4].Draw(foot + new Vector2(0f, 1f), false);
			return best;
		}

		/// <summary>One of the people instead of a block, if they're about.</summary>
		public static void Draw(FoeKind who, Vector2 foot, int age)
		{
			Texture2D t = who.Sheet;
			var from = new Rectangle(0, age / 18 % 2 * (t.Height / 4), t.Width, t.Height / 4);
			DrDraw.Sb.Draw(t, foot, from, Color.White, 0f, new Vector2(from.Width / 2f, from.Height), DarkFoe.Scale, SpriteEffects.None, 0f);
		}

		/// <summary>Steps to go at the very least: each block to a mark of its own, and one mark left over.</summary>
		private int Left(Point[] blocks)
		{
			int Best(int i, int taken)
			{
				if (i == blocks.Length)
					return 0;
				int least = 999;
				for (int j = 0; j < Marks.Length; j++)
					if ((taken >> j & 1) == 0)
						least = Math.Min(least, Math.Abs(blocks[i].X - Marks[j].X) + Math.Abs(blocks[i].Y - Marks[j].Y) + Best(i + 1, taken | 1 << j));
				return least;
			}
			return Best(0, 0);
		}

		/// <summary>The pushes that solve it (as few as there are), or null.</summary>
		private List<(int block, Way way)> Way(Point player, Point[] blocks)
		{
			int w = Room.Width, h = Room.Height;
			var bare = new bool[w * h];
			for (int i = 0; i < bare.Length; i++)
				bare[i] = Bare(new Point(i % w, i / w));
			int[] step = { -1, 1, -w, w };
			int At(Point p) => p.Y * w + p.X;
			var reached = new int[w * h];
			int round = 0;
			var todo = new int[w * h];
			// Everywhere they can walk, and its first tile for a name
			int Walk(int[] b, int from)
			{
				round++;
				int n = 0, name = from;
				todo[n++] = from;
				reached[from] = round;
				while (n > 0)
				{
					int at = todo[--n];
					name = Math.Min(name, at);
					foreach (int d in step)
						if (at + d >= 0 && at + d < bare.Length && bare[at + d] && reached[at + d] != round && Array.IndexOf(b, at + d) < 0)
						{
							reached[at + d] = round;
							todo[n++] = at + d;
						}
				}
				return name;
			}
			long Name(int[] b, int walk)
			{
				long k = walk;
				foreach (int x in b.OrderBy(x => x))
					k = k * 1024 + x;
				return k;
			}
			var marks = Marks.Select(At).ToArray();
			var first = blocks.Select(At).ToArray();
			long root = Name(first, Walk(first, At(player)));
			var from = new Dictionary<long, (long before, int block, Way way)> { [root] = (-1, 0, default) };
			var next = new PriorityQueue<(int[] b, int player, long name, int pushes), int>();
			next.Enqueue((first, At(player), root, 0), 0);
			while (next.TryDequeue(out var now, out _) && from.Count < 30000)
			{
				Walk(now.b, now.player);
				if (now.b.All(x => marks.Contains(x)) && marks.Any(x => !now.b.Contains(x) && reached[x] == round))
				{
					var way = new List<(int, Way)>();
					for (long k = now.name; from[k].before != -1; k = from[k].before)
						way.Add((from[k].block, from[k].way));
					way.Reverse();
					return way;
				}
				var pushes = new List<(int i, int d)>();
				for (int i = 0; i < now.b.Length; i++)
					for (int d = 0; d < 4; d++)
						if (reached[now.b[i] - step[d]] == round && bare[now.b[i] + step[d]] && !now.b.Contains(now.b[i] + step[d]))
							pushes.Add((i, d));
				foreach ((int i, int d) in pushes)
				{
					var moved = (int[])now.b.Clone();
					moved[i] += step[d];
					long name = Name(moved, Walk(moved, now.b[i]));
					if (from.TryAdd(name, (now.name, i, Ways[d])))
						next.Enqueue((moved, now.b[i], name, now.pushes + 1), now.pushes + 1 + Left(moved.Select(x => new Point(x % w, x / w)).ToArray()));
				}
			}
			return null;
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			foreach ((int b, Way w) in Way(Under(DarkWorldSystem.Pos), Now) ?? new())
			{
				yield return PuzzleStep.Walk(Middle(Now[b] - Dir(w)));
				yield return PuzzleStep.Hold(w, 17);
				yield return PuzzleStep.Wait(16);
			}
			if (!Solved)
				yield return PuzzleStep.Walk(Middle(Marks.First(m => !Now.Contains(m))));
			yield return PuzzleStep.Wait(4);
		}
	}
}
