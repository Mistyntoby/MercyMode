using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// A puzzle nobody drew, and the way through it. <see cref="Rows"/>: '.' floor, 'b' something that stays put, 'o' a block to push,
	/// 'x' a mark on the floor, 'O' a block on its mark, '@' where one comes in. <see cref="Solution"/>: the steps, as U, D, L and R.
	/// </summary>
	public sealed record ColdPuzzle(string[] Rows, string Solution);

	/// <summary>
	/// Cold Storage's puzzles, made up from the dice. Nothing in here knows about the map: rows of letters come out, always solvable,
	/// always the same ones for the same dice.
	/// </summary>
	public static class ColdPuzzles
	{
		private const string Letters = "UDLR";
		private static readonly (int X, int Y)[] steps = { (0, -1), (0, 1), (-1, 0), (1, 0) };

		// ---------------------------------------------------------------- the slide

		/// <summary>
		/// A sheet of ice: once you're moving, only a block or the edge stops you. In at the foot, out through the middle of the top. It
		/// takes <paramref name="least"/> to <paramref name="most"/> slides, and wherever you end up you can still get out.
		/// </summary>
		public static ColdPuzzle Rink(Dice dice, int width = 9, int height = 7, int least = 4, int most = 6)
		{
			(int X, int Y) start = (width / 2, height - 1);
			ColdPuzzle best = null;
			for (int go = 0; go < 400; go++)
			{
				var solid = new bool[width, height];
				for (int n = dice.Between(width * height / 10, width * height / 5); n > 0; n--)
				{
					int x = dice.Next(width), y = dice.Next(height);
					// (Not in the doorway, nor where you come in)
					solid[x, y] = (x, y) != start && (x != width / 2 || y != 0);
				}
				string way = Slides(solid, start, out bool stuck);
				if (way == null || stuck || way.Length > most)
					continue;
				if (best == null || way.Length > best.Solution.Length)
				{
					var rows = new string[height];
					for (int y = 0; y < height; y++)
						rows[y] = new string(Enumerable.Range(0, width).Select(x => (x, y) == start ? '@' : solid[x, y] ? 'b' : '.').ToArray());
					best = new ColdPuzzle(rows, way);
				}
				if (best.Solution.Length >= least && go >= 20)
					break;
			}
			return best;
		}

		/// <summary>Where a push off takes you. (-1, -1): out.</summary>
		private static (int X, int Y) Slide(bool[,] solid, (int X, int Y) at, int way)
		{
			(int dx, int dy) = steps[way];
			while (true)
			{
				(int x, int y) = (at.X + dx, at.Y + dy);
				if (y < 0 && x == solid.GetLength(0) / 2)
					return (-1, -1);
				if (x < 0 || y < 0 || x >= solid.GetLength(0) || y >= solid.GetLength(1) || solid[x, y])
					return at;
				at = (x, y);
			}
		}

		/// <summary>The shortest way out, or null. <paramref name="stuck"/>: there's a spot one can get to and never leave.</summary>
		private static string Slides(bool[,] solid, (int X, int Y) start, out bool stuck)
		{
			var way = new Dictionary<(int, int), string> { [start] = "" };
			var from = new Dictionary<(int, int), List<(int, int)>>();
			var line = new Queue<(int X, int Y)>(new[] { start });
			string found = null;
			while (line.Count > 0)
			{
				(int X, int Y) at = line.Dequeue();
				for (int d = 0; d < 4; d++)
				{
					(int, int) to = Slide(solid, at, d);
					if (!from.TryGetValue(to, out List<(int, int)> who))
						from[to] = who = new();
					who.Add(at);
					if (to == (-1, -1))
						found ??= way[at] + Letters[d];
					else if (way.TryAdd(to, way[at] + Letters[d]))
						line.Enqueue(to);
				}
			}
			var free = new HashSet<(int, int)>();
			var back = new Stack<(int, int)>(new[] { (-1, -1) });
			while (back.Count > 0)
				if (from.TryGetValue(back.Pop(), out List<(int, int)> who))
					foreach ((int, int) w in who)
						if (free.Add(w))
							back.Push(w);
			stuck = way.Keys.Any(k => !free.Contains(k));
			return found;
		}

		// ---------------------------------------------------------------- the queue

		/// <summary>
		/// Marks in a line, a step between them, and blocks to push onto all but one: the last one's yours to stand on. Made backwards,
		/// from the finished queue, by pulling the blocks off again; so there's always a way.
		/// </summary>
		public static ColdPuzzle Queue(Dice dice, int marks = 4, int blocks = 2, int height = 7)
		{
			int width = marks * 2 + 1, line = height / 2;
			ColdPuzzle best = null;
			int most = -1;
			for (int go = 0; go < 60; go++)
			{
				List<int> places = dice.Shuffle(Enumerable.Range(0, marks));
				(int X, int Y) At(int i) => (places[i] * 2 + 1, line);
				(int X, int Y)[] home = Enumerable.Range(0, blocks).Select(At).ToArray(), now = home.ToArray();
				// (Marks with neither a block nor you on them have someone standing there already)
				var fixedOnes = Enumerable.Range(blocks + 1, marks - blocks - 1).Select(At).ToHashSet();
				(int X, int Y) you = At(blocks), end = you;
				var path = new StringBuilder();
				bool Free((int X, int Y) p) => p.X >= 0 && p.Y >= 0 && p.X < width && p.Y < height && !fixedOnes.Contains(p) && !now.Contains(p);
				int last = -1;
				for (int pull = 0; pull < blocks * 2; pull++)
				{
					// One block, one way, a tile or more
					var can = new List<(int Block, int Way, string Walk)>();
					for (int b = 0; b < blocks; b++)
						for (int d = 0; d < 4; d++)
						{
							(int X, int Y) stand = (now[b].X - steps[d].X, now[b].Y - steps[d].Y), behind = (stand.X - steps[d].X, stand.Y - steps[d].Y);
							if (Free(stand) && Free(behind) && Walk(you, stand, Free, width, height) is string walk)
								can.Add((b, d, walk));
						}
					if (can.Count == 0)
						break;
					(int block, int way, string there) = dice.Pick(can.Any(c => c.Block != last) ? can.Where(c => c.Block != last).ToList() : can);
					last = block;
					path.Append(there);
					you = (now[block].X - steps[way].X, now[block].Y - steps[way].Y);
					for (int n = dice.Between(1, 3); n > 0; n--)
					{
						(int X, int Y) to = (you.X - steps[way].X, you.Y - steps[way].Y);
						if (!Free(to))
							break;
						now[block] = you;
						you = to;
						// (Undone, a pull is a push the same way)
						path.Append(Letters[way ^ 1]);
					}
				}
				// You come in at the foot, in the middle
				(int X, int Y) door = (width / 2, height - 1);
				if (!Free(door) || Walk(you, door, Free, width, height) is not string first)
					continue;
				path.Append(first);
				int far = Enumerable.Range(0, blocks).Min(b => Math.Abs(now[b].X - home[b].X) + Math.Abs(now[b].Y - home[b].Y));
				int score = now.Any(home.Contains) ? 0 : Math.Min(far, 3) * 100 - path.Length;
				if (score <= most)
					continue;
				most = score;
				var marked = Enumerable.Range(0, marks).Select(i => (i * 2 + 1, line)).ToHashSet();
				var rows = new string[height];
				for (int y = 0; y < height; y++)
					rows[y] = new string(Enumerable.Range(0, width).Select(x => fixedOnes.Contains((x, y)) ? 'b' : now.Contains((x, y)) ? marked.Contains((x, y)) ? 'O' : 'o'
						: marked.Contains((x, y)) ? 'x' : (x, y) == door ? '@' : '.').ToArray());
				// The steps were written down backwards, each already turned round
				string steps2 = new(path.ToString().Reverse().Select(ch => Letters[Letters.IndexOf(ch) ^ 1]).ToArray());
				best = new ColdPuzzle(rows, steps2);
			}
			return best;
		}

		/// <summary>The shortest walk that pushes nothing, or null.</summary>
		private static string Walk((int X, int Y) from, (int X, int Y) to, Func<(int X, int Y), bool> free, int width, int height)
		{
			var way = new Dictionary<(int, int), string> { [from] = "" };
			var line = new Queue<(int X, int Y)>(new[] { from });
			while (line.Count > 0 && !way.ContainsKey(to))
			{
				(int X, int Y) at = line.Dequeue();
				for (int d = 0; d < 4; d++)
				{
					(int X, int Y) next = (at.X + steps[d].X, at.Y + steps[d].Y);
					if (free(next) && way.TryAdd(next, way[at] + Letters[d]))
						line.Enqueue(next);
				}
			}
			return way.GetValueOrDefault(to);
		}

		// ---------------------------------------------------------------- trying them

		/// <summary>Plays a queue's steps, for the lab: whether every mark has somebody on it at the end.</summary>
		public static bool Works(ColdPuzzle p)
		{
			int h = p.Rows.Length, w = p.Rows[0].Length;
			var still = new HashSet<(int, int)>();
			var loose = new HashSet<(int, int)>();
			var marks = new HashSet<(int, int)>();
			(int X, int Y) you = (0, 0);
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
				{
					char ch = p.Rows[y][x];
					if (ch == 'b') still.Add((x, y));
					if (ch is 'o' or 'O') loose.Add((x, y));
					if (ch is 'x' or 'O') marks.Add((x, y));
					if (ch == '@') you = (x, y);
				}
			bool Wall((int X, int Y) q) => q.X < 0 || q.Y < 0 || q.X >= w || q.Y >= h || still.Contains(q);
			foreach (char ch in p.Solution)
			{
				(int dx, int dy) = steps[Letters.IndexOf(ch)];
				(int X, int Y) to = (you.X + dx, you.Y + dy), on = (to.X + dx, to.Y + dy);
				if (Wall(to))
					return false;
				if (loose.Contains(to))
				{
					if (Wall(on) || loose.Contains(on))
						return false;
					loose.Remove(to);
					loose.Add(on);
				}
				you = to;
			}
			return marks.All(m => loose.Contains(m) || m == you);
		}

		/// <summary>The same for a slide: whether its steps lead out.</summary>
		public static bool Leads(ColdPuzzle p)
		{
			int h = p.Rows.Length, w = p.Rows[0].Length;
			var solid = new bool[w, h];
			(int X, int Y) you = (0, 0);
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
				{
					solid[x, y] = p.Rows[y][x] == 'b';
					if (p.Rows[y][x] == '@')
						you = (x, y);
				}
			foreach (char ch in p.Solution)
				you = Slide(solid, you, Letters.IndexOf(ch));
			return you == (-1, -1);
		}
	}
}
