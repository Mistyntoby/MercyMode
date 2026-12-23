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

		/// <summary>
		/// What one of them says: before there's a ticket, for the wrong one, the swap, and afterwards. The third wrong one
		/// gets told whom to try.
		/// </summary>
		public DarkScene[] Scenes(int i, string name, string hello, string swapped, string after)
		{
			string me = "* " + name.ToUpperInvariant();
			int gets = i == 0 ? Start : People[i - 1].Ticket;
			var all = new List<DarkScene>
			{
				new($"{me}: {after}") { When = After(i + 1) },
				new($"{me}: {hello}") { When = "!" + After(0) },
				new()
				{
					When = After(i),
					Ask = $"* (Swap your {gets:#,0}\nfor their {People[i].Ticket}?)", Yes = "Swap", No = "Keep it",
					IfYes = new DarkScene($"{me}: {swapped}") { Sets = After(i + 1) },
				},
				new($"{me}: No thanks.\nI want {People[i].InWords}.") { When = $"!{Key}:no", Sets = Key + ":no" },
				new("* (They hold their ticket up next to\nyours. They shake their head.)") { When = $"!{Key}:nono", Sets = Key + ":nono" },
			};
			for (int n = i - 1; n >= 0; n--)
				all.Add(new($"{me}: Psst. Somebody here\nwants {People[n].InWords}.") { When = $"{After(n)}&!{After(n + 1)}" });
			all.Add(new($"{me}: Is it my turn?"));
			return all.ToArray();
		}
	}

	/// <summary>A room of the bank: a flat floor in black, and over everyone's head the ticket they've got and a picture of the one they want.</summary>
	public sealed class BankSkin : TileSkin
	{
		private static readonly Color Ink = new(26, 20, 40), Paper = new(220, 236, 192), Edge = new(156, 203, 152), Peach = new(224, 176, 136);
		private static readonly RoomPiece barrier = new("Hoard/Barrier");

		private readonly FlatSkin floor;
		private readonly TicketLine line;
		private readonly (Vector2 feet, float tall)[] people;
		private readonly Vector2 board, rope;

		public BankSkin(TicketLine line, Vector2 board, Vector2 rope, params (Vector2 feet, float tall)[] people) : base("MercyMode/DarkWorld/Tiles/Hoard")
		{
			floor = new FlatSkin("MercyMode/DarkWorld/Tiles/Hoard", new Color(95, 154, 120), new Color(67, 117, 98));
			(this.line, this.board, this.rope, this.people) = (line, board, rope, people);
		}

		public override void Draw(ChapterMap m, Vector2 cam, Vector2 view, int age)
		{
			floor.Draw(m, cam, view, age);
			if (!m.GateOpen)
				m.Actors.Add((rope.Y, () => barrier.Draw(rope, false)));
		}

		public override void DrawOver(ChapterMap m, Vector2 player)
		{
			// The board, lit up
			string now = DarkStory.Is(line.Done) ? "0" : line.Serving.ToString();
			Number(now, board.X - Wide(now, 2) / 2f, board.Y - 5f, Peach, 2);
			for (int i = 0; i < people.Length; i++)
			{
				float x = (float)Math.Round(people[i].feet.X), y = (float)Math.Round(people[i].feet.Y - people[i].tall);
				Ticket(line.With(i), x, y);
				if (!line.Swapped(i))
					Thought(line.People[i], x, y - 13f);
			}
			if (line.Held > 0)
				Ticket(line.Held, (float)Math.Round(player.X), (float)Math.Round(player.Y) - 44f);
		}

		private static float Wide(string s, int size) => (s.Length * 4 - 1) * size;

		private static void Number(string s, float x, float y, Color c, int size = 1)
		{
			foreach (char d in s)
			{
				string rows = Rows(d - '0');
				for (int j = 0; j < 5; j++)
					for (int i = 0; i < 3; i++)
						if ((rows[j] - '0' >> 2 - i & 1) == 1)
							DrDraw.Rect(x + i * size, y + j * size, size, size, c);
				x += 4 * size;
			}
		}

		/// <summary>A digit's five rows, three bits each.</summary>
		private static string Rows(int d) => d switch
		{
			0 => "75557", 1 => "26227", 2 => "71747", 3 => "71717", 4 => "55711", 5 => "74717", 6 => "74757", 7 => "71122", 8 => "75757", _ => "75717",
		};

		/// <summary>A slip of paper with a bite out of its foot, by the middle of the foot.</summary>
		private static void Ticket(int number, float x, float y)
		{
			string s = number.ToString();
			float w = Wide(s, 1) + 6f, left = x - (float)Math.Floor(w / 2f);
			DrDraw.Rect(left - 1f, y - 11f, w + 2f, 11f, Ink);
			DrDraw.Rect(left, y - 10f, w, 9f, Paper);
			for (float i = left + 1f; i < left + w - 1f; i += 3f)
				DrDraw.Rect(i, y - 2f, 1f, 1f, Ink);
			Number(s, left + 3f, y - 9f, Ink);
		}

		/// <summary>The one they'd like: a ticket with only what matters filled in.</summary>
		private static void Thought(Waiting who, float x, float foot)
		{
			DrDraw.Rect(x - 1f, foot - 2f, 2f, 2f, Edge);
			float y = foot - 18f, left = x - 12f;
			DrDraw.Rect(left + 1f, y, 22f, 15f, Ink);
			DrDraw.Rect(left, y + 1f, 24f, 13f, Ink);
			DrDraw.Rect(left + 2f, y + 1f, 20f, 1f, Edge);
			DrDraw.Rect(left + 2f, y + 13f, 20f, 1f, Edge);
			DrDraw.Rect(left + 1f, y + 2f, 1f, 11f, Edge);
			DrDraw.Rect(left + 22f, y + 2f, 1f, 11f, Edge);
			switch (who.Wish)
			{
				case Wish.Later:
					// Theirs, and up from there
					Number(who.Ticket.ToString(), left + 4f, y + 5f, Edge);
					for (int i = 0; i < 4; i++)
						DrDraw.Rect(left + 17f - i, y + 4f + i, 1f + 2 * i, 1f, Peach);
					DrDraw.Rect(left + 16f, y + 8f, 3f, 3f, Peach);
					break;
				case Wish.Same:
					// Two that match
					foreach (float at in new[] { 5f, 13f })
					{
						DrDraw.Rect(left + at + 1f, y + 4f, 4f, 7f, Peach);
						DrDraw.Rect(left + at, y + 5f, 6f, 5f, Peach);
					}
					break;
				default:
					Blank(left + 5f, y + 4f);
					Number(who.Wish == Wish.Round ? "0" : who.Lucky.ToString(), left + 14f, y + 5f, Peach);
					break;
			}
		}

		/// <summary>Any digit at all.</summary>
		private static void Blank(float x, float y)
		{
			for (int i = 0; i < 5; i += 2)
			{
				DrDraw.Rect(x + i, y, 1f, 1f, Edge);
				DrDraw.Rect(x + i, y + 6f, 1f, 1f, Edge);
			}
			for (int j = 0; j < 7; j += 2)
			{
				DrDraw.Rect(x, y + j, 1f, 1f, Edge);
				DrDraw.Rect(x + 5f, y + j, 1f, 1f, Edge);
			}
		}
	}
}
