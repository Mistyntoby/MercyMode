using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>What somebody in the queue would give their number up for: a later one than their own, one that's the same all through, a round one, one with their lucky digit in it.</summary>
	public enum Wish { Later, Same, Round, Lucky }

	/// <summary>Someone waiting, by the ticket they've got.</summary>
	public sealed record Waiting(Wish Wish, int Lucky, int Ticket)
	{
		public bool Likes(int ticket) => Wish switch
		{
			Wish.Later => ticket > Ticket,
			Wish.Same => ticket > 9 && ticket.ToString().Distinct().Count() == 1,
			Wish.Round => ticket > 9 && ticket % 10 == 0,
			_ => ticket.ToString().Contains(Lucky.ToString()),
		};

		public string InWords => Wish switch
		{
			Wish.Later => "a later one",
			Wish.Same => "one that matches",
			Wish.Round => "a round one",
			_ => $"one with a {Lucky}",
		};
	}

	/// <summary>
	/// The bank's puzzle: the player's ticket is thousands off, so they swap it through the queue until they hold the one being
	/// served. At any time exactly one person wants what they're holding, so it can't be got stuck.
	/// Flags: "key:0" has a ticket, "key:n" has done n swaps, "key:served" it's been handed in.
	/// </summary>
	public sealed class TicketLine
	{
		public readonly string Key;
		public readonly int Start;
		/// <summary>In the order they'll swap.</summary>
		public readonly Waiting[] People;
		public int Serving => People[^1].Ticket;
		public string Done => $"{Key}:served";
		/// <summary>Holding the number that's being served.</summary>
		public string Ready => $"{After(People.Length)}&!{Done}";
		public string After(int swaps) => $"{Key}:{swaps}";

		public TicketLine(Dice dice, string key, int swaps)
		{
			Key = key;
			for (int go = 0; go < 4000; go++)
			{
				int start = dice.Between(9012, 9899);
				var people = new Waiting[swaps];
				for (int i = 0; i < swaps; i++)
					people[i] = new Waiting((Wish)dice.Next(4), dice.Between(2, 8), i == swaps - 1 ? dice.Between(2, 9) : Number(dice));
				if (Works(start, people))
				{
					(Start, People) = (start, people);
					return;
				}
			}
			throw new InvalidOperationException($"no queue for {key}");
		}

		private static int Number(Dice dice) => dice.Next(3) switch
		{
			0 => dice.Between(1, 9) * 11,
			1 => dice.Between(1, 9) * 10,
			_ => dice.Between(12, 98),
		};

		/// <summary>One person at a time wants what's held, the last one has the one being served, and nobody else is like anybody else.</summary>
		private static bool Works(int start, Waiting[] people)
		{
			if (people.Select(p => p.Wish).Distinct().Count() < people.Length || people.Select(p => p.Ticket).Append(start).Distinct().Count() <= people.Length)
				return false;
			int held = start;
			for (int i = 0; i < people.Length; i++)
			{
				if (!people[i].Likes(held) || people.Skip(i + 1).Any(p => p.Likes(held)))
					return false;
				held = people[i].Ticket;
			}
			return true;
		}

		/// <summary>How many swaps so far; -1 without a ticket, or once it's been handed in.</summary>
		public int Swaps
		{
			get
			{
				if (DarkStory.Is(Done))
					return -1;
				for (int n = People.Length; n >= 0; n--)
					if (DarkStory.Is(After(n)))
						return n;
				return -1;
			}
		}

		/// <summary>The number in the player's hand, or 0.</summary>
		public int Held => Swaps switch { < 0 => 0, 0 => Start, int n => People[n - 1].Ticket };
		/// <summary>The number in theirs.</summary>
		public int With(int i) => !DarkStory.Is(After(i + 1)) ? People[i].Ticket : i == 0 ? Start : People[i - 1].Ticket;
		public bool Swapped(int i) => DarkStory.Is(After(i + 1));

		public DarkScene[] Machine(string again) => new[]
		{
			new DarkScene($"* (It prints you a ticket.)\n* ({Start:#,0}. It looks proud.)") { When = "!" + After(0), Sets = After(0) },
			new DarkScene(again),
		};

		/// <summary>What somebody says, broken where it fits: three lines to a page, whatever they're called.</summary>
		public static string[] Pages(string name, string line)
		{
			var pages = new List<string>();
			string page = "", row = "* " + name.ToUpperInvariant() + ":";
			int rows = 1;
			foreach (string word in line.Split(' '))
			{
				// (Two are for the star, and the lines under it start where its words do)
				if (row.Length + 1 + word.Length <= (row[0] == '*' ? 33 : 31))
				{
					row += " " + word;
					continue;
				}
				if (rows == 3)
				{
					pages.Add(page + row);
					(page, row, rows) = ("", "* " + word, 1);
				}
				else
				{
					page += row + "\n";
					(row, rows) = (word, rows + 1);
				}
			}
			pages.Add(page + row);
			return pages.ToArray();
		}

		/// <summary>
		/// What one of them says: before there's a ticket, for the wrong one, the swap, and afterwards. The third wrong one
		/// gets told whom to try. <paramref name="greets"/>: they say hello first, ticket or not.
		/// </summary>
		public DarkScene[] Scenes(int i, string name, string hello, string swapped, string after, bool greets = false)
		{
			int gets = i == 0 ? Start : People[i - 1].Ticket;
			DarkScene Say(string line) => new(Pages(name, line));
			DarkScene When(string when, DarkScene scene, string sets = null)
			{
				(scene.When, scene.Sets) = (when, sets);
				return scene;
			}
			DarkScene swap = Say(swapped);
			swap.Sets = After(i + 1);
			var all = new List<DarkScene>
			{
				When(After(i + 1), Say(after)),
				greets ? When($"!{Key}:met{i}", Say(hello), $"{Key}:met{i}") : When("!" + After(0), Say(hello)),
				new() { When = After(i), Ask = $"* (Swap your {gets:#,0}\nfor their {People[i].Ticket}?)", Yes = "Swap", No = "Keep it", IfYes = swap },
				When($"!{Key}:no", Say($"No thanks. I want {People[i].InWords}."), Key + ":no"),
				When($"!{Key}:nono", new DarkScene("* (They hold their ticket up next to\nyours. They shake their head.)"), Key + ":nono"),
			};
			for (int n = i - 1; n >= 0; n--)
				all.Add(When($"{After(n)}&!{After(n + 1)}", Say($"Psst. Somebody here wants {People[n].InWords}.")));
			all.Add(Say("Is it my turn?"));
			return all.ToArray();
		}
	}

	/// <summary>What the floor's made of. Every part of the bank has its own, and its own colour.</summary>
	public sealed record BankFloor(Color Tile, Color Other, Color Odd, Color Rim, Func<int, int, int> Pattern)
	{
		/// <summary>Its pattern can be seen, just.</summary>
		public bool Shows { get; init; }

		/// <summary>A plain one: everything else about it follows from its colour.</summary>
		public static BankFloor Of(Color c) => new(c, new Color((int)(c.R * 0.95f), (int)(c.G * 0.95f), (int)(c.B * 0.96f)), new Color((int)(c.R * 0.86f), (int)(c.G * 0.86f), (int)(c.B * 0.9f)), new Color((int)(c.R * 0.6f), (int)(c.G * 0.6f), (int)(c.B * 0.68f)), (x, y) => 0);

		private static int Mix(int a, int b) => ((a * 37 + b * 61 + a * b * 7) % 97 + 97) % 97;
		private static float Sin(float x) => (float)Math.Sin(x);
		private static int Floor(float x) => (int)Math.Floor(x);

		/// <summary>0 the plain colour, 1 the other, 2 the odd one out, -1 no floor at all.</summary>
		private static int Squares(int a, int b, int every) => Mix(a, b) % every == 4 ? 2 : ((a + b) % 2 + 2) % 2 == 0 ? 1 : 0;

		public static readonly BankFloor Lobby = new(new(126, 154, 156), new(117, 145, 149), new(108, 135, 141), new(84, 108, 118), (x, y) =>
		{
			float across = (x + 2f * Sin(y * 0.05f)) / 13f;
			return Squares(Floor(across + y / 8f), Floor(across - y / 8f), 19);
		});
		/// <summary>Bricks.</summary>
		public static readonly BankFloor Hall = new(new(190, 158, 164), new(181, 148, 156), new(168, 134, 146), new(128, 92, 114), (x, y) =>
		{
			int a = Floor((x + 3f * Sin(y * 0.07f)) / 19f);
			return Squares(a, Floor((y + (a % 2 + 2) % 2 * 5) / 11f), 23);
		});
		/// <summary>Boards, all the one way, gone grey.</summary>
		public static readonly BankFloor Vaults = new(new(186, 162, 126), new(177, 152, 117), new(160, 134, 102), new(122, 92, 68), (x, y) =>
		{
			float bent = y + 1.5f * Sin(x * 0.021f);
			int row = Floor(bent / 12f), off = Mix(row, 3) * 2;
			if (bent - row * 12f < 1f || (x + off) % 86 == 0)
				return 2;
			return Mix(row, (x + off) / 86) % 3 == 0 ? 1 : 0;
		}) { Shows = true };
		/// <summary>A carpet somebody chose.</summary>
		public static readonly BankFloor Waiting = new(new(176, 168, 124), new(166, 157, 114), new(150, 141, 102), new(108, 100, 72), (x, y) =>
		{
			int b = Floor(y / 10f), a = Floor((x + (b % 2 + 2) % 2 * 13) / 26f);
			float dx = x + (b % 2 + 2) % 2 * 13 - a * 26 - 13f + 2f * Sin(b * 2.1f), dy = y - b * 10 - 5f;
			float d = dx * dx + 3f * dy * dy;
			return d < 12f ? 2 : d < 42f ? 1 : 0;
		});
		/// <summary>Plates.</summary>
		public static readonly BankFloor Last = new(new(140, 164, 188), new(131, 155, 180), new(114, 138, 166), new(80, 102, 134), (x, y) =>
		{
			int a = Floor((x + y * 0.2f) / 43f), b = Floor((y + (a % 2 + 2) % 2 * 11) / 29f);
			float ex = x + y * 0.2f - a * 43f, ey = y + (a % 2 + 2) % 2 * 11 - b * 29f;
			return ex < 1f || ey < 1f ? 2 : Mix(a, b) % 3 == 0 ? 1 : 0;
		});
	}

	/// <summary>
	/// The shape of a room's floor: the top of a coin, on a stack of them. <paramref name="Square"/> is 2 for a round one, and more
	/// the nearer it gets to a box with its corners off. <paramref name="Way"/>: floor that isn't the coin's, the ways in and out.
	/// </summary>
	public sealed record CoinTop(Vector2 Middle, float Across, float Down, float Square = 2f, Func<int, int, bool> Way = null)
	{
		/// <summary>0 in the middle, 1 at the rim: of the nearest one.</summary>
		public float Out(int x, int y) => More.Aggregate(Own(x, y), (least, c) => Math.Min(least, c.Own(x, y)));

		private float Own(int x, int y)
		{
			// (A long one is round at both ends and dead straight in between: a slow curve would show every step)
			bool isLong = Across > 2.4f * Down && Square > 4f;
			float end = isLong ? Down * 1.2f : Across, square = isLong ? 2.6f : Square;
			float across = Math.Max(0f, Math.Abs(x - Middle.X) - Across + end) / end;
			return (float)Math.Pow(Math.Pow(across, square) + Math.Pow(Math.Abs(y - Middle.Y) / Down, square), 1f / square);
		}
		/// <summary>More of them, apart, each on a stack of its own.</summary>
		public CoinTop[] More { get; init; } = Array.Empty<CoinTop>();
		public bool On(int x, int y) => Out(x, y) <= 1f || Way?.Invoke(x, y) == true || More.Any(c => c.On(x, y));

		private static readonly float[] deeper = { 1f, 0.6f, 0.36f, 0.22f, 0.12f };
		private static readonly int[] shifted = { 0, 2, 1, 2, 0 };

		/// <summary>Down the side of a board, for what stands on wood and not on money.</summary>
		public static Color? Plank(Color wood, int x, int down)
		{
			if (down >= 21)
				return null;
			float lit = down < 2 ? 1.1f : down >= 18 ? 0.25f : down is 9 or 10 && x % 97 > 30 ? 0.62f : 0.78f;
			return new Color((int)(wood.R * lit), (int)(wood.G * lit), (int)(wood.B * lit));
		}

		/// <summary>Down its side: five coins with ridges, each a bit off the last, and then it's too dark.</summary>
		public static Color? Side(Color ridge, int x, int down)
		{
			for (int n = 0; n < deeper.Length; n++)
			{
				int thick = n == 0 ? 9 : 7;
				if (down < thick)
				{
					float lit = deeper[n] * (down == thick - 1 ? 0.33f : down == 0 ? 1.12f : (x + shifted[n]) % 3 == 0 ? 0.72f : 1f);
					return new Color((int)(ridge.R * lit), (int)(ridge.G * lit), (int)(ridge.B * lit));
				}
				down -= thick;
			}
			return null;
		}
	}

	/// <summary>
	/// A room of the bank, in the black, its floor worn plain where everybody walks. If there's a queue in it, everyone has
	/// the ticket they hold over their head, and above it a picture of the one they want.
	/// </summary>
	public sealed class BankSkin : FlatSkin
	{
		private static readonly Color Ink = new(26, 20, 40), Paper = new(239, 232, 188), Pale = new(180, 204, 144), Peach = new(224, 176, 136);
		private static readonly RoomPiece chest = new("Hoard/Chest0"), opened = new("Hoard/Chest1"), round = new("Hoard/Foot");

		private readonly BankFloor floor;
		/// <summary>Where people walk, by a point every few map pixels.</summary>
		private readonly List<Vector2> worn = new();
		public TicketLine Line { get; init; }
		/// <summary>In the line's own order.</summary>
		public DarkCast[] People { get; init; } = Array.Empty<DarkCast>();
		/// <summary>Anybody else with a ticket.</summary>
		public (DarkCast who, Func<int> ticket)[] Others { get; init; } = Array.Empty<(DarkCast, Func<int>)>();
		/// <summary>What the player's got in their hand, without a queue; 0 for nothing.</summary>
		public Func<int> Held { get; init; }
		/// <summary>What the board says, without a queue.</summary>
		public Func<string> Says { get; init; }
		/// <summary>The middle of the board with the number, and of the foot of what's across the way out.</summary>
		public Vector2 Board { get; init; }
		/// <summary>The middle of a fountain's flat bottom, for it to stand on something round.</summary>
		public Vector2? Light { get; init; }
		public Vector2 Rope { get; init; }
		/// <summary>What's across it.</summary>
		public RoomPiece Shut { get; init; } = new("Hoard/Barrier");

		public BankSkin(BankFloor floor, params Vector2[][] walks) : base("MercyMode/DarkWorld/Tiles/Hoard", floor.Tile, floor.Odd, floor.Rim)
		{
			this.floor = floor;
			foreach (Vector2[] walk in walks)
				for (int i = 0; i + 1 < walk.Length; i++)
				{
					int steps = Math.Max(14, (int)(Vector2.Distance(walk[i], walk[i + 1]) / 5f));
					for (int k = 0; k < steps; k++)
						worn.Add(Vector2.CatmullRom(walk[Math.Max(0, i - 1)], walk[i], walk[i + 1], walk[Math.Min(walk.Length - 1, i + 2)], k / (float)steps));
				}
		}

		private readonly CoinTop top;

		/// <summary>One on top of a coin, in the player's own pixels.</summary>
		public BankSkin(BankFloor floor, CoinTop top, Color ridge) : this(floor)
		{
			this.top = top;
			(Grain, Breathes, Dream) = (1.5f, true, (floor.Rim, floor.Rim));
			Outline = top.On;
			Edge = (x, down) => CoinTop.Side(ridge, x, down);
		}

		protected override Color Texel(ChapterMap m, int x, int y)
		{
			if (top != null)
			{
				float far = top.Out(x, y);
				// A line round it just inside the rim, and one down each side of a way out
				return far is > 0.885f and < 0.915f && top.Way?.Invoke(x, y) != true || far > 1f && !((x < 2 || top.On(x - 2, y)) && (x + 2 >= m.PixelW || top.On(x + 2, y))) ? floor.Odd
					: floor.Shows && floor.Pattern(x, y) == 2 ? Color.Lerp(floor.Tile, floor.Odd, 0.45f) : floor.Tile;
			}
			float near = worn.Count == 0 ? 999f : worn.Min(w => (w.X - x) * (w.X - x) + 2.25f * (w.Y - y) * (w.Y - y));
			if (Math.Sqrt(near) < 13f + 3f * (float)Math.Sin(x * 0.09f + y * 0.13f))
				return floor.Tile;
			// (In the player's own pixels there's only the plain floor and the odd one out)
			return floor.Pattern(x, y) switch { 0 => floor.Tile, 1 when Grain > 1f => floor.Tile, 1 => floor.Other, 2 => floor.Odd, _ => Color.Transparent };
		}

		public override void Draw(ChapterMap m, Vector2 cam, Vector2 view, int age)
		{
			base.Draw(m, cam, view, age);
			this.age = age;
			if (Rope != Vector2.Zero && !m.GateOpen)
				m.Actors.Add((Rope.Y, () => Shut.Draw(Rope, false)));
			if (Light is Vector2 light)
				m.Actors.Add((light.Y, () => round.Draw(light + new Vector2(0f, 19f), false)));
			foreach (Point p in m.All('S'))
				m.DrawSave(p.X, p.Y);
			foreach (DarkThing t in m.Things)
				if (t.Kind == ThingKind.Chest)
				{
					Vector2 foot = new(t.Box.X + t.Box.W / 2f, t.Box.Y + t.Box.H);
					bool empty = DarkTalk.IsOpen(t.Text);
					m.Actors.Add((foot.Y - 1f, () => (empty ? opened : chest).Draw(foot, false)));
				}
		}

		private int age;

		public override void DrawOver(ChapterMap m, Vector2 player)
		{
			string now = Line == null ? Says?.Invoke() ?? "" : DarkStory.Is(Line.Done) ? "0" : Line.Serving.ToString();
			Number(now, Board.X - Wide(now, 2) * P / 2f, Board.Y - 5f * P, Peach, 2);
			foreach ((DarkCast who, Func<int> ticket) in Others)
				if (who.Here && ticket() is > 0 and int has)
					Ticket(has, Step(who.Feet.X), Top(who) - 2f * P);
			for (int i = 0; i < People.Length; i++)
			{
				float x = Step(People[i].Feet.X), y = Top(People[i]);
				// Over their head, what they've got, and over that what they'd rather have
				Ticket(Line.With(i), x, y - 2f * P);
				if (!Line.Swapped(i))
					Thought(Line.People[i], x, y - 11f * P, age / 24 + i);
			}
			int held = Line?.Held ?? Held?.Invoke() ?? 0;
			if (held > 0)
				Ticket(held, Step(player.X), Step(player.Y + 16.5f)); // (at their feet, where there's nobody's face)
		}

		/// <summary>Map pixels to one of the player's: everything that's drawn over a room is in those.</summary>
		private const float P = 1.5f;
		private static float Step(float v) => (float)Math.Round(v / P) * P;
		private static float Top(DarkCast who) => Step(who.Feet.Y - (DrDraw.Traced != null ? 52f : who.Kind.Sheet.Height / 4f * DarkFoe.Scale) - 1f);

		private static float Wide(string s, int size) => (s.Length * 4 - 1) * size;

		internal static void Number(string s, float x, float y, Color c, int size = 1)
		{
			foreach (char d in s)
			{
				string rows = Rows(d - '0');
				for (int j = 0; j < 5; j++)
					for (int i = 0; i < 3; i++)
						if ((rows[j] - '0' >> 2 - i & 1) == 1)
							DrDraw.Rect(x + i * size * P, y + j * size * P, size * P, size * P, c);
				x += 4 * size * P;
			}
		}

		/// <summary>A digit's five rows, three bits each.</summary>
		internal static string Rows(int d) => d switch
		{
			0 => "75557", 1 => "26227", 2 => "71747", 3 => "71717", 4 => "55711", 5 => "74717", 6 => "74757", 7 => "71122", 8 => "75757", _ => "75717",
		};

		/// <summary>A slip of paper, by the middle of its foot.</summary>
		private static void Ticket(int number, float x, float y)
		{
			string s = number.ToString();
			float w = Wide(s, 1) + 4f, left = x - (float)Math.Floor((w + 2f) / 2f) * P;
			DrDraw.Rect(left, y - 9f * P, (w + 2f) * P, 9f * P, Ink);
			DrDraw.Rect(left + P, y - 8f * P, w * P, 7f * P, Paper);
			Number(s, left + 3f * P, y - 7f * P, Ink);
		}

		/// <summary>The one they'd like: any number that would do, one after another. What has to be right about it is lit up.</summary>
		private static void Thought(Waiting who, float x, float foot, int beat)
		{
			void Dot(float dx, float dy, float w, float h, Color c) => DrDraw.Rect(x + (dx - 8f) * P, foot + (dy - 12f) * P, w * P, h * P, c);
			void Digits(string s, float dx, Color c) => Number(s, x + (dx - 8f) * P, foot - 9f * P, c);
			Dot(1f, 0f, 14f, 11f, Pale);
			Dot(0f, 1f, 16f, 9f, Pale);
			Dot(1f, 1f, 14f, 9f, Ink);
			Dot(7f, 11f, 2f, 1f, Pale);
			string any = (beat % 9 + 1).ToString();
			switch (who.Wish)
			{
				case Wish.Later:
					// Theirs, and up from there
					string theirs = who.Ticket.ToString();
					Digits(theirs, theirs.Length > 1 ? 2f : 4f, Pale);
					Dot(11f, 5f, 3f, 1f, Peach);
					Dot(12f, 4f, 1f, 3f, Peach);
					break;
				case Wish.Same:
					Digits(any + any, 5f, Peach);
					break;
				default:
					Digits(any, 5f, Pale);
					Digits(who.Wish == Wish.Round ? "0" : who.Lucky.ToString(), 9f, Peach);
					break;
			}
		}
	}

	/// <summary>
	/// The lock on the last door: four wheels that only turn up, showing what the bank says it has. It opens at what it has
	/// really got, and after a nine comes nothing.
	/// </summary>
	public sealed class FortuneLock : TileGadget
	{
		private static readonly Color Ink = new(26, 20, 40), Face = new(220, 232, 236), Shade = new(160, 188, 204), Dark = new(94, 114, 140);
		private const int TurnTicks = 9;
		private readonly int[] start, at;
		private readonly int[] turning;
		private readonly float left, apart, top;

		/// <param name="left">The middle of the first wheel, and how far on the next one is.</param>
		/// <param name="top">Where the wheels start, in map pixels; they're 48 high.</param>
		public FortuneLock(string key, Dice dice, float left, float apart, float top) : base(key)
		{
			(this.left, this.apart, this.top) = (left, apart, top);
			// Close to nines, so nobody has to stand there turning all night
			do
				start = Enumerable.Range(0, 4).Select(_ => dice.Between(7, 9)).ToArray();
			while (start.Distinct().Count() < 2);
			at = (int[])start.Clone();
			turning = new int[4];
		}

		/// <summary>What it says at first.</summary>
		public string Boast => string.Concat(start);

		public override void Enter()
		{
			for (int i = 0; i < 4; i++)
				(at[i], turning[i]) = (Solved ? 0 : start[i], 0);
		}

		private float Middle(int i) => left + i * apart;
		private RectangleF Reach(int i) => new(Middle(i) - apart / 2f, top + 56f, apart, 14f);

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			int i = Math.Clamp((int)Math.Round((feet.X - left) / apart), 0, 3);
			if (Solved || !Reach(i).Touches(reach))
				return false;
			at[i] = (at[i] + 1) % 10;
			turning[i] = TurnTicks;
			Noise("noise", Terraria.ID.SoundID.MenuTick);
			if (at.All(n => n == 0))
				Solve();
			return true;
		}

		public override void Update(Vector2 feet, bool moving, DarkWalk.Way? held)
		{
			for (int i = 0; i < 4; i++)
				turning[i] = Math.Max(0, turning[i] - 1);
		}

		public override void Draw(int age)
		{
			for (int i = 0; i < 4; i++)
			{
				float x = Middle(i) - 16.5f, up = Step((float)turning[i] / TurnTicks * 30f);
				DrDraw.Rect(x, top, 33f, 49.5f, Shade);
				DrDraw.Rect(x, top + 7.5f, 33f, 33f, Face);
				// Ridges for a thumb
				for (int k = 0; k < 11; k++)
					DrDraw.Rect(x + k * 3f, top + 43.5f, 1.5f, 4.5f, Dark);
				DrDraw.Rect(x, top + 42f, 33f, 1.5f, Dark);
				DrDraw.Rect(x, top + 6f, 33f, 1.5f, Dark);
				Digit(at[i], x + 9f, top + 12f + up);
				Digit((at[i] + 9) % 10, x + 9f, top + 12f + up - 30f);
			}
		}

		/// <summary>To the nearest of the player's own pixels.</summary>
		private static float Step(float at) => (float)Math.Round(at / 1.5f) * 1.5f;

		/// <summary>One, 13.5 by 22.5, as much of it as is in the window.</summary>
		private void Digit(int d, float x, float y)
		{
			string rows = BankSkin.Rows(d);
			for (int j = 0; j < 5; j++)
			{
				float from = Math.Max(y + j * 4.5f, top + 7.5f), to = Math.Min(y + j * 4.5f + 4.5f, top + 40.5f);
				if (to <= from)
					continue;
				for (int i = 0; i < 3; i++)
					if ((rows[j] - '0' >> 2 - i & 1) == 1)
						DrDraw.Rect(x + i * 4.5f, from, 4.5f, to - from, Ink);
			}
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			for (int i = 0; i < 4; i++)
			{
				if (at[i] == 0)
					continue;
				yield return PuzzleStep.Walk(new Vector2(Middle(i), top + 82.5f));
				while (at[i] != 0)
					yield return PuzzleStep.Press(DarkWalk.Way.Up);
			}
		}
	}
}
