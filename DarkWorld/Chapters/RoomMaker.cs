using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// Rooms nobody drew. Ask for one with its ways out and what's to be in it; it comes back as rows for a
	/// <see cref="ChapterMap"/>. Everything in it can be reached from every way in, or it's thrown away and drawn again.
	/// </summary>
	public sealed class RoomMaker
	{
		public enum Style
		{
			/// <summary>Built: a hall with bays, the same on both sides.</summary>
			Hall,
			/// <summary>Grown: a cave.</summary>
			Cave,
			/// <summary>A winding walk, one turn after another.</summary>
			Walk,
		}

		public Style Shape = Style.Hall;
		/// <summary>In tiles, walls and all.</summary>
		public int Width = 28, Height = 18;
		/// <summary>The numbers of the ways out: these on the left edge, on the right edge, up and down.</summary>
		public string West = "", East = "", North = "", South = "";
		/// <summary>Letters to put somewhere in it, one each, apart from each other: marks, 'c', 'S', 'i'.</summary>
		public string Holds = "";
		/// <summary>Letters to fill it up with, and how many (pairs, in a hall).</summary>
		public string Clutter = "oBbp";
		public int Lots = 4;
		public bool Carpet;

		private char[,] map;
		private Dice dice;

		public string[] Make(DarkRecipe r, string name)
		{
			for (int go = 0; go < 60; go++)
			{
				dice = r.Dice($"{name}#{go}");
				map = new char[Width, Height];
				for (int y = 0; y < Height; y++)
					for (int x = 0; x < Width; x++)
						map[x, y] = '#';
				if (Shape == Style.Hall)
					Hall();
				else if (Shape == Style.Cave)
					Cave();
				else
					Walk();
				if (Ways() && Place())
					return Enumerable.Range(0, Height).Select(y => new string(Enumerable.Range(0, Width).Select(x => map[x, y]).ToArray())).ToArray();
			}
			throw new InvalidOperationException($"{name}: nothing fits in {Width} x {Height}");
		}

		// ---------------------------------------------------------------- shapes

		private void Dig(int x, int y, int w, int h)
		{
			// (A wall's face takes two tiles over the floor, and the edge stays shut)
			for (int b = Math.Max(3, y); b < Math.Min(Height - 1, y + h); b++)
				for (int a = Math.Max(1, x); a < Math.Min(Width - 1, x + w); a++)
					map[a, b] = '.';
		}

		private void Hall()
		{
			int mid = Height / 2 + 1, tall = dice.Between(5, 7), side = dice.Between(1, 3);
			Dig(side, mid - tall / 2, Width - side * 2, tall);
			int bays = dice.Between(1, 3);
			for (int i = 0; i < bays; i++)
			{
				int w = dice.Between(4, 7), x = dice.Between(2, Math.Max(2, Width / 2 - w)), deep = dice.Between(3, 6);
				bool up = i % 2 == 0;
				int y = up ? mid - tall / 2 - deep : mid + tall / 2;
				foreach (int a in new[] { x, Width - x - w })
					Dig(a, y, w, deep + 1);
			}
			if (dice.Chance(0.6f))
			{
				// Something bigger in the middle
				int w = dice.Between(8, 12);
				Dig((Width - w) / 2, 3, w, Height - 4);
			}
			if (Carpet)
				for (int y = mid - 1; y <= mid + 1; y++)
					for (int x = side + 3; x < Width - side - 3; x++)
						map[x, y] = 'r';
		}

		private void Cave()
		{
			for (int y = 3; y < Height - 1; y++)
				for (int x = 1; x < Width - 1; x++)
					map[x, y] = dice.Chance(0.57f) ? '.' : '#';
			for (int i = 0; i < 5; i++)
			{
				var next = (char[,])map.Clone();
				for (int y = 3; y < Height - 1; y++)
					for (int x = 1; x < Width - 1; x++)
					{
						int walls = 0;
						for (int b = -1; b <= 1; b++)
							for (int a = -1; a <= 1; a++)
								walls += map[x + a, y + b] == '#' ? 1 : 0;
						next[x, y] = walls >= 5 ? '#' : '.';
					}
				map = next;
			}
			Dig(Width / 2 - 4, Height / 2 - 1, 8, 5);
			Widen();
		}

		private void Walk()
		{
			int x = 2, y = dice.Between(4, Height - 5);
			while (x < Width - 5)
			{
				int along = dice.Between(5, 8);
				Dig(x, y - 1, along, 3);
				x += along - 3;
				int to = dice.Between(4, Height - 4);
				Dig(x, Math.Min(y, to) - 1, 3, Math.Abs(to - y) + 3);
				// A clearing where it turns, now and then
				if (dice.Chance(0.5f))
					Dig(x - 2, to - 2, 7, 5);
				y = to;
			}
			Widen();
		}

		/// <summary>No walls one tile thick from above (they'd be all face), and nothing one tile wide to squeeze through.</summary>
		private void Widen()
		{
			for (int i = 0; i < 3; i++)
				for (int y = 4; y < Height - 2; y++)
					for (int x = 1; x < Width - 1; x++)
						if (map[x, y] == '#' && map[x, y - 1] != '#' && (map[x, y + 1] != '#' || map[x, Math.Min(Height - 1, y + 2)] != '#'))
							map[x, y] = '.';
						else if (map[x, y] == '.' && map[x - 1, y] == '#' && map[x + 1, y] == '#' && x < Width - 2)
							map[x + 1, y] = '.';
		}

		// ---------------------------------------------------------------- ways out

		private bool Ways()
		{
			bool ok = true;
			for (int i = 0; i < West.Length; i++)
				ok &= Side(West[i], 0, 1, i, West.Length);
			for (int i = 0; i < East.Length; i++)
				ok &= Side(East[i], Width - 1, -1, i, East.Length);
			for (int i = 0; i < North.Length; i++)
				ok &= End(North[i], 0, 1, i, North.Length);
			for (int i = 0; i < South.Length; i++)
				ok &= End(South[i], Height - 1, -1, i, South.Length);
			return ok;
		}

		/// <summary>Three tiles in a side wall, and a way dug from there to the floor.</summary>
		private bool Side(char way, int x, int step, int i, int of)
		{
			int y = (Height * (i * 2 + 1) / (of * 2)) + (Shape == Style.Hall ? 1 : dice.Between(-2, 2));
			y = Math.Clamp(y, 5, Height - 4);
			int a = x + step, deep = 0;
			while (deep < 4 || Rows(a, y))
			{
				if (a <= 0 || a >= Width - 1)
					return false;
				Dig(a, y - 1, 1, 3);
				a += step;
				deep++;
			}
			for (int b = -1; b <= 1; b++)
				map[x, y + b] = way;
			return true;
		}

		private bool Rows(int x, int y) => x > 0 && x < Width - 1 && (map[x, y - 1] == '#' || map[x, y] == '#' || map[x, y + 1] == '#');

		private bool End(char way, int y, int step, int i, int of)
		{
			int x = Math.Clamp(Width * (i * 2 + 1) / (of * 2) + (Shape == Style.Hall ? 0 : dice.Between(-3, 3)), 3, Width - 4);
			int b = y + step, deep = 0;
			while (deep < 4 || map[x - 1, b] == '#' || map[x, b] == '#' || map[x + 1, b] == '#')
			{
				if (b <= 0 || b >= Height - 1)
					return false;
				for (int a = -1; a <= 1; a++)
					map[x + a, b] = map[x + a, b] == '#' ? '.' : map[x + a, b];
				b += step;
				deep++;
			}
			for (int a = -1; a <= 1; a++)
				map[x + a, y] = way;
			return true;
		}

		// ---------------------------------------------------------------- what's in it

		private static bool IsWay(char c) => c is >= '1' and <= '9';
		private bool Open(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height && (map[x, y] is '.' or 'r' || IsWay(map[x, y]));

		/// <summary>Floor that can be walked to from the first way in: a tile counts with the ones right and below it, so nothing's a squeeze.</summary>
		private HashSet<Point> Reached(bool marks = false)
		{
			// (Whoever or whatever stands on a mark is wider than a tile)
			bool Mark(int x, int y) => x >= 0 && x < Width && map[x, y] is >= 'A' and <= 'Z';
			bool Beside(int x, int y) => marks && (Mark(x - 1, y) || Mark(x + 1, y));
			var seen = new HashSet<Point>();
			var next = new Queue<Point>();
			for (int y = 0; y < Height && next.Count == 0; y++)
				for (int x = 0; x < Width && next.Count == 0; x++)
					if (IsWay(map[x, y]))
						next.Enqueue(new Point(x, y));
			seen.UnionWith(next);
			while (next.TryDequeue(out Point p))
				foreach (Point d in new[] { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) })
				{
					Point n = p + d;
					if (Open(n.X, n.Y) && !Beside(n.X, n.Y) && seen.Add(n))
						next.Enqueue(n);
				}
			return seen;
		}

		private bool Place()
		{
			HashSet<Point> floor = Reached();
			// Pockets nobody can get to are wall
			int open = 0;
			for (int y = 0; y < Height; y++)
				for (int x = 0; x < Width; x++)
				{
					if (!Open(x, y))
						continue;
					if (floor.Contains(new Point(x, y)))
						open++;
					else if (IsWay(map[x, y]))
						return false;
					else
						map[x, y] = '#';
				}
			if (open < Width * Height / 5)
				return false;

			var taken = new List<Point>();
			bool Free(Point p, int apart)
			{
				for (int b = -1; b <= 1; b++)
					for (int a = -1; a <= 1; a++)
						if (!(map[p.X + a, p.Y + b] is '.' or 'r'))
							return false;
				return taken.All(t => Math.Max(Math.Abs(t.X - p.X), Math.Abs(t.Y - p.Y)) >= apart);
			}
			var ways = new List<Point>();
			foreach (Point p in floor)
				if (IsWay(map[p.X, p.Y]))
					ways.Add(p);
			bool Clear(Point p, int from) => ways.All(w => Math.Abs(w.X - p.X) + Math.Abs(w.Y - p.Y) >= from);

			List<Point> spots = dice.Shuffle(floor.Where(p => p.X > 1 && p.Y > 3 && p.X < Width - 2 && p.Y < Height - 2).OrderBy(p => p.Y).ThenBy(p => p.X));
			foreach (char c in Holds)
			{
				// The first is the furthest from the ways in: it's what the room is for
				Point? at = null;
				foreach (Point p in spots)
					if (Free(p, 4) && Clear(p, 5) && (at is not Point best || c == Holds[0] && Far(p) > Far(best)))
						at = p;
				if (at is not Point here)
					return false;
				map[here.X, here.Y] = c;
				taken.Add(here);
			}
			int Far(Point p) => ways.Min(w => Math.Abs(w.X - p.X) + Math.Abs(w.Y - p.Y));

			int left = Lots;
			foreach (Point p in spots)
			{
				if (left <= 0 || Clutter == "")
					break;
				var twin = new Point(Width - 1 - p.X, p.Y);
				bool pair = Shape == Style.Hall && twin.X - p.X > 2;
				if (map[p.X, p.Y] != '.' || !Free(p, 3) || !Clear(p, 4) || pair && (!floor.Contains(twin) || map[twin.X, twin.Y] != '.' || !Free(twin, 3) || !Clear(twin, 4)))
					continue;
				char c = Clutter[dice.Next(Clutter.Length)];
				map[p.X, p.Y] = c;
				taken.Add(p);
				if (pair)
				{
					map[twin.X, twin.Y] = c;
					taken.Add(twin);
				}
				left--;
			}
			// With all that in it, everything still has to be in reach
			HashSet<Point> now = Reached(true);
			return ways.All(now.Contains) && taken.All(t => now.Contains(new Point(t.X, t.Y + 1)) || now.Contains(new Point(t.X, t.Y - 1)));
		}
	}
}
