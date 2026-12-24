using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using Terraria.ID;
using Way = MercyMode.DarkWorld.DarkWalk.Way;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// The staff side's heating, one dial for the whole building. Off: the puddles ('y') are ice to walk on, and the walls of
	/// ice ('w') stand. On: the walls are gone, and the puddles are water. Any dial turns all of it, in every room, and it stays
	/// how it was left (the flag "heat"; "heats" counts how often it's been put on). Solved on <see cref="To"/>.
	/// </summary>
	public sealed class HeatPuzzle : TileGadget
	{
		public const string Heat = "heat";
		/// <summary>A dial stands on each of these; it's turned from the tile in front of it.</summary>
		public readonly Point[] Dials;
		public readonly Point? To;
		/// <summary>Only counts with the heating on.</summary>
		public bool Warm;
		/// <summary>It's a wet floor and not a pond: they can walk through it.</summary>
		public bool Shallow;
		/// <summary>What's said when it's turned, the first that applies, and by whom.</summary>
		public DarkScene[] Turned = Array.Empty<DarkScene>();
		public DarkCast TurnedBy;

		private static readonly RoomPiece wall = new("Cold/IceWall"), off = new("Cold/DialOff") { Single = true }, on = new("Cold/DialOn") { Single = true };
		private bool was;

		public HeatPuzzle(string key, Point? to, params Point[] dials) : base(key) => (To, Dials) = (to, dials);

		private static bool Hot => DarkStory.Flags.Contains(Heat);

		/// <summary>Whether a tile can be walked on with the heating like this.</summary>
		private bool Open(Point p, bool hot) => Bare(p) && !Dials.Contains(p) && Letter(p) switch { 'y' => !hot || Shallow, 'w' => hot, _ => true };

		/// <summary>What the room was made with there, whatever has become of it.</summary>
		private char Letter(Point p) => p.Y >= 0 && p.Y < Room.Rows.Length && p.X >= 0 && p.X < Room.Rows[p.Y].Length ? Room.Rows[p.Y][p.X] : '#';

		public override void Enter() => Settle();

		private void Settle()
		{
			was = Hot;
			foreach (Point p in Room.All('y'))
				Room.Change(p.X, p.Y, was ? 'u' : 'y');
			foreach (Point p in Room.All('w'))
				Room.Change(p.X, p.Y, was ? '.' : 'w');
		}

		public override bool Blocks(RectangleF r)
		{
			// (Close to the wall: there's room to walk by in front)
			if (Dials.Any(d => new RectangleF(d.X * T + 3f, d.Y * T, T - 6f, 9f).Touches(r)))
				return true;
			return !DarkStory.AllOpen && (!Hot ? Room.All('w') : Shallow ? new() : Room.All('y')).Any(p => Square(p).Touches(r));
		}

		public override void Update(Vector2 feet, bool walking, Way? held)
		{
			if (was != Hot)
				Settle();
			if (Under(feet) == To && !(Warm && !Hot))
				Solve();
		}

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			if (!Dials.Any(d => Square(d).Touches(reach)))
				return Turnless(reach);
			RectangleF box = DarkWorldSystem.Box(feet);
			if (!Shallow && Room.All(Hot ? 'w' : 'y').Any(p => Square(p).Touches(box)))
			{
				DarkWorldSystem.Show(Hot ? "* (You're standing where the wall\ngoes. It might want it back.)" : "* (You're standing on the ice.\nYou think that through.)");
				return true;
			}
			DarkStory.Set(Hot ? "!" + Heat : Heat + "&heats+1");
			Noise("noise", SoundID.Item37);
			Noise(Hot ? "heal" : "wing", Hot ? SoundID.Item20 : SoundID.Item30);
			Settle();
			DarkStory.Play(DarkStory.Pick(Turned), TurnedBy);
			return true;
		}

		/// <summary>A wall of ice only says what it is.</summary>
		private bool Turnless(RectangleF reach)
		{
			if (Hot || !Room.All('w').Any(p => Square(p).Touches(reach)))
				return false;
			DarkWorldSystem.Show("* (Solid. It's been this cold in here\nfor a long time.)");
			return true;
		}

		public override void Draw(int age)
		{
			foreach (Point d in Dials)
			{
				var foot = new Vector2(d.X * T + T / 2f, d.Y * T + 10f);
				bool hot = Hot;
				Map.Actors.Add((foot.Y, () => (hot ? on : off).Draw(foot, false)));
			}
			if (Hot)
				return;
			foreach (Point p in Room.All('w'))
			{
				Vector2 foot = new(p.X * T + T / 2f + (p.Y % 2) * 2 - 1, p.Y * T + T);
				Map.Actors.Add((foot.Y, () => wall.Draw(foot, false)));
			}
		}

		public override IEnumerable<DarkScene> Scenes()
		{
			// (So that whoever checks knows these are flags that happen)
			yield return new DarkScene { Sets = Heat + "&heats+1" };
			foreach (DarkScene s in base.Scenes().Concat(Turned))
				yield return s;
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			if (To == null || Path() is not { } way)
				yield break;
			foreach ((Point at, bool turn) in way)
				yield return turn ? PuzzleStep.Press(DarkWalk.Way.Up) : PuzzleStep.Line(Middle(at));
			yield return PuzzleStep.Wait(3);
		}

		/// <summary>Tile by tile, with a turn of a dial here and there, or null.</summary>
		private List<(Point at, bool turn)> Path()
		{
			var first = (at: Under(DarkWorldSystem.Pos), hot: Hot);
			var came = new Dictionary<(Point at, bool hot), (Point at, bool hot)> { [first] = first };
			var next = new Queue<(Point at, bool hot)>();
			next.Enqueue(first);
			while (next.TryDequeue(out var now))
			{
				if (now.at == To && !(Warm && !now.hot))
				{
					var way = new List<(Point, bool)>();
					for (; now != first; now = came[now])
						way.Add((now.at, now.hot != came[now].hot));
					way.Reverse();
					return way;
				}
				var then = Ways.Select(w => (now.at + Dir(w), now.hot)).Where(t => Open(t.Item1, t.hot)).ToList();
				if (Dials.Contains(now.at - new Point(0, 1)) && Letter(now.at) is not ('y' or 'w'))
					then.Add((now.at, !now.hot));
				foreach (var t in then)
					if (came.TryAdd(t, now))
						next.Enqueue(t);
			}
			return null;
		}
	}

	/// <summary>
	/// Rooms for the heating: two rows of dry places, and between them nothing, floor, a puddle or a wall of ice. Drawn for till
	/// it takes so many turns of a dial, and there's nowhere in it to get stuck.
	/// </summary>
	public sealed class HeatFloor
	{
		public const int Wide = 6, Deep = 3;
		private readonly int columns;
		/// <summary>What's to the right of a place, and what's under it: '#', '.', 'y' or 'w'.</summary>
		public readonly char[,] Right, Down;
		public readonly List<Point> Dials = new();

		private HeatFloor(int columns) => (this.columns, Right, Down) = (columns, new char[columns, 2], new char[columns, 2]);

		/// <param name="hot">They have to get there with the heating on.</param>
		public static HeatFloor Make(string name, Dice dice, int columns, Point from, Point to, bool hot, int dials, int least, int most)
		{
			for (int go = 0; go < 20000; go++)
			{
				var f = new HeatFloor(columns);
				char Some() => dice.Next(10) switch { < 4 => 'y', < 8 => 'w', 8 => '.', _ => '#' };
				for (int x = 0; x < columns; x++)
				{
					for (int y = 0; y < 2; y++)
						f.Right[x, y] = x + 1 < columns ? Some() : '#';
					f.Down[x, 0] = Some();
					f.Down[x, 1] = '#';
				}
				// There's always one where they come in, so nobody's ever shut in here
				f.Dials.Add(from);
				var others = Enumerable.Range(0, columns * 2).Select(i => new Point(i / 2, i % 2)).Where(p => p != from && p != to);
				f.Dials.AddRange(dice.Shuffle(others).Take(dials - 1));
				if (f.Good(from, to, hot, least, most))
					return f;
			}
			throw new InvalidOperationException($"{name}: no way to heat this comes out");
		}

		private IEnumerable<(Point, bool)> From(Point p, bool hot)
		{
			bool Through(char c) => c == '.' || c == (hot ? 'w' : 'y');
			if (Through(Right[p.X, p.Y])) yield return (p + new Point(1, 0), hot);
			if (p.X > 0 && Through(Right[p.X - 1, p.Y])) yield return (p - new Point(1, 0), hot);
			if (p.Y == 0 && Through(Down[p.X, 0])) yield return (p + new Point(0, 1), hot);
			if (p.Y == 1 && Through(Down[p.X, 0])) yield return (p - new Point(0, 1), hot);
			if (Dials.Contains(p)) yield return (p, !hot);
		}

		/// <summary>Everywhere one gets to from there, and in how many turns of a dial.</summary>
		private Dictionary<(Point at, bool hot), int> Reach((Point, bool hot) from)
		{
			var best = new Dictionary<(Point, bool), int> { [from] = 0 };
			var next = new PriorityQueue<(Point at, bool hot), int>();
			next.Enqueue(from, 0);
			while (next.TryDequeue(out var now, out int turns))
				foreach ((Point p, bool h) in From(now.at, now.hot))
				{
					int so = turns + (h != now.hot ? 1 : 0);
					if (!best.TryGetValue((p, h), out int was) || so < was)
					{
						best[(p, h)] = so;
						next.Enqueue((p, h), so);
					}
				}
			return best;
		}

		private bool Good(Point from, Point to, bool hot, int least, int most)
		{
			var all = Reach((from, true));
			int turns = Math.Min(all.GetValueOrDefault((to, true), 99), hot ? 99 : all.GetValueOrDefault((to, false), 99));
			if (turns < least || turns > most || all.Select(a => a.Key.at).Distinct().Count() < columns * 2)
				return false;
			// Wherever they've got to they can go on, and go back
			return all.Keys.All(k => Reach(k) is var r && (r.ContainsKey((to, true)) || !hot && r.ContainsKey((to, false))) && (r.ContainsKey((from, true)) || r.ContainsKey((from, false))));
		}

		/// <summary>The left end of a place, in tiles, from the left end of the first one.</summary>
		public static Point At(Point place) => new(place.X * Wide, place.Y * Deep);

		/// <summary>A place's dial is at the back of it.</summary>
		public static Point Dial(Point place) => At(place);

		/// <summary>Everything there's floor on, as rectangles of a letter.</summary>
		public IEnumerable<(int x, int y, int w, int h, char c)> Tiles()
		{
			for (int x = 0; x < columns; x++)
				for (int y = 0; y < 2; y++)
				{
					Point at = At(new(x, y));
					yield return (at.X, at.Y, 4, 2, '.');
					char r = Right[x, y], d = Down[x, y];
					if (r != '#')
						yield return (at.X + 4, at.Y, 2, 2, r == 'y' ? 'y' : '.');
					if (r == 'w')
						yield return (at.X + 4, at.Y, 1, 2, 'w');
					if (d != '#')
						yield return (at.X + 1, at.Y + 2, 2, 1, d);
				}
		}
	}
}
