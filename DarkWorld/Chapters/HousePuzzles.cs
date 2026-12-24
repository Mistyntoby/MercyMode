using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using Terraria;
using Terraria.ID;
using Way = MercyMode.DarkWorld.DarkWalk.Way;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>Somebody to be seated: one of the player's own things.</summary>
	public sealed record Guest(string Name, Costume Look);

	/// <summary>
	/// A row of chairs and guests who each want something. Z on one and they come along behind; Z on a chair and they sit
	/// down. When everybody's sitting and somebody isn't happy, that one gets up again and says why.
	/// Or the other way round (<see cref="You"/>): they're all sitting already, and one of the empty chairs is the player's.
	/// </summary>
	public sealed class SeatPuzzle : TileGadget
	{
		/// <summary>What one of them wants: said when they're picked up, said when it isn't so, and whether it is (whose seat is where).</summary>
		public sealed record Wish(string Asks, string Grumbles, Func<int[], bool> Fine);

		public readonly Point[] Seats, Home;
		public readonly Guest[] Guests;
		public readonly Wish[] Wishes;
		/// <summary>The player's the one to be seated, number <see cref="Guests"/>.Length in what the wishes look at.</summary>
		public readonly bool You;
		/// <summary>The chair, by the middle of its foot.</summary>
		public Action<int, Vector2> DrawSeat;

		private readonly int[] start;
		private int[] seat;
		private int with = -1;
		private readonly Vector2[] at;
		private readonly bool[] left;
		private readonly Queue<Vector2> trail = new();

		private SeatPuzzle(string key, Point[] seats, Point[] home, Guest[] guests, Wish[] wishes, int[] sitting) : base(key)
		{
			(Seats, Home, Guests, Wishes) = (seats, home, guests, wishes);
			You = sitting != null;
			start = sitting ?? Enumerable.Repeat(-1, guests.Length).ToArray();
			seat = (int[])start.Clone();
			at = new Vector2[guests.Length];
			left = new bool[guests.Length];
		}

		/// <summary>What there is round a table, to say which chair is meant.</summary>
		/// <param name="Lamp">The chair under it.</param>
		/// <param name="Marks">Other chairs with something by them: "the stove".</param>
		public sealed record Table(bool Round, int Lamp, params (int seat, string by)[] Marks)
		{
			public bool Beside(int a, int b, int all) => Math.Abs(a - b) == 1 || Round && Math.Abs(a - b) == all - 1;
			public bool Across(int a, int b, int all) => Round && Math.Abs(a - b) * 2 == all;
		}

		/// <summary>
		/// Wishes that can be had in exactly one way. <paramref name="sitting"/>: who sits where already, and it's the player
		/// they're talking about.
		/// </summary>
		public static SeatPuzzle Make(string key, Dice dice, Point[] seats, Point[] home, Guest[] guests, Table table, int[] sitting = null)
		{
			int n = guests.Length, all = seats.Length;
			bool you = sitting != null;
			for (int go = 0; go < 4000; go++)
			{
				int[] end = you ? sitting.Append(dice.Pick(Enumerable.Range(0, all).Except(sitting).ToList())).ToArray() : dice.Shuffle(Enumerable.Range(0, all)).Take(n).ToArray();
				var wishes = new Wish[n];
				var used = new HashSet<string>();
				for (int i = 0; i < n; i++)
				{
					var can = Kinds(you ? n : i, i, guests, all, table, you).Where(x => x.wish.Fine(end)).ToList();
					var fresh = can.Where(x => !used.Contains(x.sort)).ToList();
					var pick = dice.Pick(fresh.Count > 0 ? fresh : can);
					used.Add(pick.sort);
					wishes[i] = pick.wish;
				}
				var p = new SeatPuzzle(key, seats, home, guests, wishes, sitting);
				if (p.Ways().Count() == 1)
					return p;
			}
			throw new InvalidOperationException($"{key}: no wishes with one answer for {string.Join(", ", guests.Select(g => g.Name))}");
		}

		/// <summary>Everything somebody could say about the seat of number <paramref name="who"/>, by what sort of thing it is.</summary>
		private static IEnumerable<(string sort, Wish wish)> Kinds(int who, int says, Guest[] g, int all, Table t, bool you)
		{
			string me = $"* {g[says].Name}: ";
			(string, Wish) W(string sort, string asks, string grumbles, Func<int[], bool> fine) => (sort, new(me + asks, me + grumbles, fine));
			if (you)
			{
				yield return W("lamp", "The Owner likes to see what's on the fork. Under the lamp.", "You'll never find your fork over there.", s => s[who] == t.Lamp);
				yield return W("lamp", "Not under the lamp. The Owner says it's like a dentist.", "Say aah.", s => s[who] != t.Lamp);
				foreach ((int seat, string by) in t.Marks)
				{
					yield return W("mark", $"By {by}. The Owner was always cold.", $"That isn't by {by}. You'll catch something.", s => s[who] == seat);
					yield return W("mark", $"Never by {by}. The Owner said so to the wall.", $"By {by}? After what you said?", s => s[who] != seat);
				}
				for (int o = 0; o < g.Length; o++)
				{
					int x = o;
					bool self = x == says;
					string him = g[x].Name;
					yield return W("near", self ? "The Owner sits by me. I save the chair. Every night." : $"The Owner sits by the {him}. I'm not jealous.", self ? "That isn't the one I saved." : $"Poor {him}. Look at it.", s => t.Beside(s[who], s[x], all));
					yield return W("far", self ? "The Owner doesn't sit by me. I hum." : $"Not beside the {him}. The Owner tried it once.", self ? "Oh. Hello. Hmmmmmm." : $"Beside the {him}? Again?", s => !t.Beside(s[who], s[x], all));
				}
				yield break;
			}
			yield return W("lamp", "Under the lamp. I want to be seen tonight.", "Nobody can see me here. I dressed UP.", s => s[who] == t.Lamp);
			yield return W("lamp", "Anywhere but the lamp. I've got a stain.", "Everyone's looking at the stain.", s => s[who] != t.Lamp);
			foreach ((int seat, string by) in t.Marks)
				yield return W("mark", $"By {by}, or I'm going home. I live here, so that's a threat.", $"Does this look like it's by {by}?", s => s[who] == seat);
			if (!t.Round)
				yield return W("end", "Not on the end. I hear everything in the middle.", "What did they say? I can't hear from here!", s => s[who] > 0 && s[who] < all - 1);
			for (int o = 0; o < g.Length; o++)
			{
				if (o == who)
					continue;
				int x = o;
				string him = g[x].Name;
				yield return W("near", $"Put me by the {him}. We don't talk. It's perfect.", $"This isn't by the {him}. People are TALKING to me.", s => t.Beside(s[who], s[x], all));
				yield return W("far", $"Not by the {him}. It knows why.", $"No. I can hear the {him} thinking.", s => !t.Beside(s[who], s[x], all));
				if (t.Round)
					yield return W("across", $"Across from the {him}. I want to see its face when I win.", $"I can't stare at the {him} from here.", s => t.Across(s[who], s[x], all));
				else
				{
					yield return W("hand", $"Right next to the {him}, on its left. It hits people with its right.", $"Wrong side of the {him}. OW.", s => s[who] == s[x] - 1);
					yield return W("hand", $"Just right of the {him}. That's where the bread is.", $"There's no bread on this side of the {him}.", s => s[who] == s[x] + 1);
				}
			}
			if (!t.Round && g.Length > 2)
				for (int a = 0; a < g.Length; a++)
					for (int b = a + 1; b < g.Length; b++)
						if (a != who && b != who)
						{
							int x = a, y = b;
							yield return W("between", $"Between the {g[x].Name} and the {g[y].Name}. Somebody has to.", $"I'm keeping them apart, and you've put me HERE?", s => Math.Abs(s[x] - s[y]) == 2 && s[who] * 2 == s[x] + s[y]);
						}
		}

		/// <summary>Who sits where once it's done.</summary>
		public int[] Answer => Ways().First();

		/// <summary>Another one that has to be done first, at the same table: it has the guests.</summary>
		public SeatPuzzle After;
		private bool more;
		/// <summary>Whether guest n has come yet.</summary>
		public Func<int, bool> Come;
		/// <summary>Once they've been happy here they get up, and next time the chairs are empty.</summary>
		public bool Leaves;
		private bool left0;
		private bool Has(int i) => !left0 && (Come?.Invoke(i) ?? true);

		/// <summary>Every way of sitting that suits all of them, with whoever can't be moved where they are.</summary>
		internal IEnumerable<int[]> Ways()
		{
			int n = Guests.Length;
			if (You)
			{
				for (int s = 0; s < Seats.Length; s++)
					if (!start.Contains(s))
					{
						int[] way = start.Append(s).ToArray();
						if (Wishes.All(w => w.Fine(way)))
							yield return way;
					}
				yield break;
			}
			var pick = new int[n];
			IEnumerable<int[]> Rest(int i)
			{
				if (i == n)
				{
					if (Wishes.All(w => w.Fine(pick)))
						yield return (int[])pick.Clone();
					yield break;
				}
				for (int s = 0; s < Seats.Length; s++)
				{
					if (pick.Take(i).Contains(s))
						continue;
					pick[i] = s;
					foreach (int[] way in Rest(i + 1))
						yield return way;
				}
			}
			foreach (int[] way in Rest(0))
				yield return way;
		}

		public override void Enter()
		{
			with = -1;
			left0 = Leaves && Solved;
			trail.Clear();
			if (After != null)
				After.more = true;
			if (Solved && !You)
				seat = Answer;
			else
				seat = (int[])start.Clone();
			for (int i = 0; i < at.Length; i++)
				at[i] = Middle(seat[i] >= 0 ? Seats[seat[i]] : Home[i]);
		}

		private DarkScene Said(string text) => new(text);

		public override bool Blocks(RectangleF r)
		{
			if (After != null)
				return false;
			for (int i = 0; !DarkStory.AllOpen && i < Guests.Length; i++)
				if (Has(i) && i != with && seat[i] < 0 && Square(Home[i], 3f).Touches(r) && Vector2.Distance(at[i], Middle(Home[i])) < 2f)
					return true;
			return Seats.Any(p => Square(p, 3f).Touches(r));
		}

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			int s = FlipPuzzle.Closest(Seats, reach, feet);
			if (After != null && !After.Solved || Solved && more)
				return false;
			if (Solved)
			{
				int there = s < 0 ? -1 : Array.IndexOf(seat, s);
				if (there < 0 || left0 || there >= Guests.Length)
					return false;
				DarkStory.Play(Said($"* {Guests[there].Name}: Perfect. Now nobody move."));
				return true;
			}
			if (You)
			{
				if (s < 0)
					return false;
				int there = Array.IndexOf(seat, s);
				if (there >= 0)
				{
					DarkStory.Play(Said(Wishes[there].Asks));
					return true;
				}
				int[] way = seat.Append(s).ToArray();
				int cross = Array.FindIndex(Wishes, w => !w.Fine(way));
				if (cross < 0)
					Solve();
				else
					Unhappy(cross);
				return true;
			}
			if (s >= 0)
			{
				int there = Array.IndexOf(seat, s);
				if (there >= 0)
				{
					// Up again: whoever was coming along goes back
					Send(with);
					seat[there] = -1;
					Take(there, feet);
					return true;
				}
				if (with < 0)
				{
					DarkStory.Play(Said("* (An empty chair. It's hopeful.)"));
					return true;
				}
				seat[with] = s;
				at[with] = Middle(Seats[s]);
				left[with] = false;
				with = -1;
				Noise("noise", SoundID.Dig);
				if (seat.All(x => x >= 0))
				{
					int cross = Array.FindIndex(Wishes, w => !w.Fine(seat));
					if (cross < 0)
						Solve();
					else
					{
						seat[cross] = -1;
						Unhappy(cross);
					}
				}
				return true;
			}
			int near = -1;
			for (int i = 0; i < Guests.Length; i++)
				if (Has(i) && i != with && seat[i] < 0 && Square(Home[i]).Touches(reach))
					near = i;
			if (near < 0)
				return false;
			Send(with);
			Take(near, feet);
			return true;
		}

		private void Unhappy(int who)
		{
			DarkStory.SetCount(Misses, DarkStory.Count(Misses) + 1);
			Noise("error", SoundID.MenuClose);
			DarkStory.Play(Said(Wishes[who].Grumbles));
		}

		private void Take(int who, Vector2 feet)
		{
			with = who;
			trail.Clear();
			Noise("select", SoundID.MenuTick);
			DarkStory.Play(Said(Wishes[who].Asks));
		}

		private void Send(int who) => with = with == who ? -1 : with;

		public override void Update(Vector2 feet, bool walking, Way? held)
		{
			// They walk where the player walked, a little later; the others go back to where they wait
			if (with >= 0)
			{
				if (trail.Count == 0 || walking)
					trail.Enqueue(feet);
				if (trail.Count > 22)
					Step(with, trail.Dequeue(), 3f);
			}
			for (int i = 0; i < at.Length; i++)
				if (i != with && seat[i] < 0)
					Step(i, Middle(Home[i]), 2.5f);
		}

		private void Step(int i, Vector2 to, float most)
		{
			Vector2 d = to - at[i];
			if (Math.Abs(d.X) > 0.3f)
				left[i] = d.X < 0f;
			at[i] = d.Length() <= most ? to : at[i] + Vector2.Normalize(d) * most;
		}

		public override void Draw(int age)
		{
			if (After != null)
				return;
			for (int s = 0; s < Seats.Length; s++)
			{
				int n = s;
				Map.Actors.Add((Middle(Seats[s]).Y, () => DrawSeat?.Invoke(n, Middle(Seats[n]) + new Vector2(0f, 1f))));
			}
			for (int i = 0; i < Guests.Length; i++)
			{
				if (!Has(i))
					continue;
				int n = i;
				bool sits = seat[i] >= 0;
				Vector2 f = at[i] + (sits ? new Vector2(0f, -5f) : Vector2.Zero);
				Map.Actors.Add((at[i].Y + (sits ? 0.5f : 0f), () => ChapterMap.DrawSheet(Guests[n].Look.Sheet, f, n == with ? age / 8 % 2 : (age / 20 + n) % 2, !left[n])));
			}
		}

		public override IEnumerable<DarkScene> Scenes() => base.Scenes().Concat(Wishes.SelectMany(w => new[] { Said(w.Asks), Said(w.Grumbles) }))
			.Concat(Guests.Select(g => Said($"* {g.Name}: Perfect. Now nobody move."))).Append(Said("* (An empty chair. It's hopeful.)"));

		public override IEnumerable<PuzzleStep> Solution()
		{
			int[] end = Ways().FirstOrDefault();
			if (end == null)
				yield break;
			for (int i = You ? Guests.Length : 0; i < end.Length; i++)
			{
				if (!You)
					foreach (PuzzleStep s in FlipPuzzle.GoPress(this, Home[i]))
						yield return s;
				// (From behind the chair, where nobody else's is in the way, if there's room)
				Point chair = Seats[end[i]], behind = chair - Dir(Way.Down);
				if (!Map.Blocked(DarkWorldSystem.Box(Middle(behind))))
				{
					yield return PuzzleStep.Walk(Middle(behind));
					yield return PuzzleStep.Press(Way.Down);
				}
				else
					foreach (PuzzleStep s in FlipPuzzle.GoPress(this, chair))
						yield return s;
			}
		}
	}

	/// <summary>
	/// A stretch of hall that's watched. Portraits open and shut their eyes, each in its own time, and while one's open nothing
	/// in its stretch may move. Whoever does is walked back to the last place that isn't watched.
	/// </summary>
	public class WatchPuzzle : TileGadget
	{
		/// <summary>
		/// One portrait: from which tile to which it watches (columns, both included), and its time: shut for so many ticks,
		/// open for so many, over and over. No times: it never blinks, but for a cushion.
		/// </summary>
		public sealed record Watcher(int From, int To, params (int shut, int open)[] Times)
		{
			public int Late;
			/// <summary>Nobody's behind it any more once this doesn't hold.</summary>
			public string When;
		}

		public readonly Watcher[] Eyes;
		/// <summary>Past here it's done.</summary>
		public readonly int End;
		/// <summary>Things to beat the dust out of: it can't keep its eyes open for a while.</summary>
		public readonly Point[] Cushions;
		public int Sneeze = 150;
		/// <summary>A row of the hall with nothing in it, for whoever plays it by itself.</summary>
		public int Row;
		/// <summary>Draws portrait n: 0 shut, 1 on its way, 2 open; and where the player is from it.</summary>
		public Action<int, int, Vector2> DrawEye;
		/// <summary>Cushion n, and how long ago it was hit.</summary>
		public Action<int, Vector2, int> DrawCushion;

		/// <summary>Ticks of warning, and of forgiveness.</summary>
		protected const int Warn = 26, Grace = 5;
		protected int clock;
		private int dust, moved;
		private readonly int[] hit;
		protected Vector2 safe;
		private Vector2 last;
		private bool back;
		private int seen = -1;
		/// <summary>On their way back to where it isn't watched.</summary>
		protected bool Back => back;

		public WatchPuzzle(string key, int end, Point[] cushions, params Watcher[] eyes) : base(key)
		{
			(End, Cushions, Eyes) = (end, cushions ?? Array.Empty<Point>(), eyes);
			hit = new int[Cushions.Length];
		}

		public override void Enter()
		{
			(clock, dust, moved, back, seen) = (0, 0, 0, false, -1);
			Array.Fill(hit, 9999);
			safe = last = DarkWorldSystem.Pos;
		}

		/// <summary>How long it stays shut from now (0: it's open), and how long it's been open.</summary>
		protected virtual (int shut, int open) State(Watcher e, int at)
		{
			if (!DarkStory.Is(e.When))
				return (9999, 0);
			if (e.Times.Length == 0)
				return (Math.Max(0, dust - (at - clock)), dust > 0 ? 0 : 999);
			// They get tired of somebody who keeps getting caught
			int kind = Math.Min(60, 12 * DarkStory.Count(Misses));
			int bar = e.Times.Sum(t => t.shut + t.open + kind), now = (at + e.Late) % bar;
			for (int go = 0; ; go++)
			{
				(int shut, int open) = e.Times[go % e.Times.Length];
				shut += kind;
				if (now < shut)
					return (shut - now, 0);
				now -= shut;
				if (now < open)
					return (0, now + 1);
				now -= open;
			}
		}

		protected bool In(Watcher e, Vector2 feet) => feet.X >= e.From * T && feet.X < (e.To + 1) * T;

		public override bool Holds(ref Vector2 feet, Way? held)
		{
			clock++;
			dust = Math.Max(0, dust - 1);
			for (int i = 0; i < hit.Length; i++)
				hit[i]++;
			if (!back)
				return false;
			Vector2 d = safe - feet;
			if (d.Length() < 4f)
			{
				feet = safe;
				back = false;
				moved = 0;
				last = feet;
				seen = -1;
				Miss();
			}
			else
				feet += Vector2.Normalize(d) * 4f;
			return true;
		}

		public override void Update(Vector2 feet, bool walking, Way? held)
		{
			bool still = Vector2.Distance(feet, last) < 0.1f;
			last = feet;
			if (Solved || DarkStory.AllOpen)
				return;
			if (feet.X >= End * T)
			{
				Solve();
				return;
			}
			int by = Array.FindIndex(Eyes, e => In(e, feet));
			if (by < 0)
			{
				safe = feet;
				moved = 0;
				return;
			}
			// (A foot in the air when it opens doesn't count)
			bool open = Array.Exists(Eyes, e => In(e, feet) && State(e, clock).open > Grace);
			moved = !open ? 0 : still ? moved : moved + 1;
			if (moved > 3)
			{
				back = true;
				seen = by;
				Noise("alert", SoundID.Item16);
			}
		}

		public override bool Blocks(RectangleF r) => Cushions.Any(p => Square(p, 3f).Touches(r));

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			int i = FlipPuzzle.Closest(Cushions, reach, feet);
			if (i < 0)
				return false;
			hit[i] = 0;
			dust = Sneeze;
			Noise("wing", SoundID.Item16);
			return true;
		}

		public override void Draw(int age)
		{
			for (int i = 0; i < Cushions.Length; i++)
			{
				int n = i;
				Map.Actors.Add((Middle(Cushions[i]).Y, () => DrawCushion?.Invoke(n, Middle(Cushions[n]), hit[n])));
			}
		}

		/// <summary>(Over everything: the house can be dark, they're not)</summary>
		public override void DrawOver(Vector2 player, int age)
		{
			for (int i = 0; i < Eyes.Length; i++)
			{
				(int shut, int open) = State(Eyes[i], clock);
				DrawEye?.Invoke(i, Solved ? 0 : i == seen || shut == 0 ? 2 : shut < Warn ? 1 : 0, player);
			}
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			if (Eyes.Length == 0)
				yield break;
			int next = 0;
			yield return PuzzleStep.Walk(Cushions.Length > 0 ? Middle(Cushions[0] + new Point(0, 1)) : Middle(new Point(Eyes[0].From - 2, Row)));
			while (!Solved)
			{
				Vector2 feet = DarkWorldSystem.Pos;
				var here = Eyes.Where(e => In(e, feet) || In(e, feet + new Vector2(12f, 0f))).ToList();
				bool go = here.All(e => State(e, clock).shut > 10);
				if (next < Cushions.Length && Middle(Cushions[next]).X - feet.X < 6f)
				{
					// (It hangs over the hall: up to it, and hit it)
					yield return PuzzleStep.Press(Way.Up);
					next++;
					continue;
				}
				if (!go)
					yield return PuzzleStep.Wait(1);
				else
					yield return PuzzleStep.Hold(Way.Right, 2);
			}
		}
	}

	/// <summary>
	/// Watched the other way round: somebody's after the player, and he can't keep still. A portrait opens its eye a while
	/// after they've come into its stretch. If they stand still then and he's in there with them, it's him that's caught.
	/// That portrait has seen enough; it takes every one of them. If he gets to them first, they start again.
	/// </summary>
	public sealed class HuntPuzzle : WatchPuzzle
	{
		/// <summary>Who's hunting, and what starts it (a flag).</summary>
		public readonly DarkCast Hunter;
		public string Starts;
		/// <summary>Said when he's been caught by one, two of them (the last is <see cref="DarkGadget.Done"/>), and when he got there first.</summary>
		public DarkScene[] Caught = Array.Empty<DarkScene>(), Grabbed = Array.Empty<DarkScene>();
		/// <summary>A portrait shuts for so long after they come in, and looks for so long.</summary>
		public int Shut = 84, Open = 46;
		/// <summary>Where he can go: his feet, in map pixels.</summary>
		public RectangleF Floor;

		private const int Air = 22, Ground = 12, Reach = 25;
		private readonly int[] clocks;
		private readonly Vector2 seat;
		/// <summary>
		/// Where he takes his run from (he's at his own mark till it starts): the end of the floor that's furthest from the
		/// portraits that are left, so there's always one to get to before he does.
		/// </summary>
		private Vector2 Lair
		{
			get
			{
				var left = Eyes.Where(e => DarkStory.Is(e.When)).ToList();
				float middle = Floor.X + Floor.W / 2f;
				bool right = left.Count == Eyes.Length || left.Count > 0 && left.Average(e => (e.From + e.To + 1) * T / 2f) <= middle;
				return new Vector2(right ? Floor.X + Floor.W : Floor.X, Floor.Y + 20f);
			}
		}
		private Vector2 start, hop;
		private int beat, dazed, taken;
		private bool grabbed;

		public HuntPuzzle(string key, DarkCast hunter, params Watcher[] eyes) : base(key, 9999, null, eyes)
		{
			(Hunter, seat, clocks) = (hunter, hunter.Feet, new int[eyes.Length]);
		}

		private string Had(int n) => $"{Key}{n}";
		private int Left => Eyes.Count(e => DarkStory.Is(e.When));
		private bool On => !Solved && Hunter.Here && DarkStory.Is(Starts);

		public override void Enter()
		{
			base.Enter();
			start = DarkWorldSystem.Pos;
			if (!Solved)
				for (int n = 0; n < Eyes.Length; n++)
					DarkStory.Set("!" + Had(n));
			Begin();
		}

		private void Begin()
		{
			(beat, dazed, grabbed, hop) = (0, 90, false, Vector2.Zero);
			(Hunter.Feet, Hunter.Lift, Hunter.Riled) = (DarkStory.Is(Starts) && !Solved ? Lair : seat, 0f, false);
			Array.Clear(clocks);
		}

		protected override (int shut, int open) State(Watcher e, int at)
		{
			int n = Array.IndexOf(Eyes, e), now = clocks[n] + at - clock;
			return !DarkStory.Is(e.When) || !On ? (9999, 0) : now < Shut ? (Shut - now, 0) : (0, now - Shut + 1);
		}

		public override bool Holds(ref Vector2 feet, Way? held)
		{
			if (grabbed)
			{
				Vector2 d = start - feet;
				if (d.Length() > 5f)
				{
					feet += Vector2.Normalize(d) * 5f;
					return true;
				}
				feet = start;
				Begin();
				safe = start;
				DarkStory.SetCount(Misses, DarkStory.Count(Misses) + 1);
				DarkStory.Play(DarkStory.Pick(Grabbed));
				return true;
			}
			return base.Holds(ref feet, held);
		}

		public override void Update(Vector2 feet, bool walking, Way? held)
		{
			if (!On || DarkStory.AllOpen)
				return;
			for (int n = 0; n < Eyes.Length; n++)
				clocks[n] = !DarkStory.Is(Eyes[n].When) || !In(Eyes[n], feet) && clocks[n] < Shut ? 0 : clocks[n] >= Shut + Open ? 0 : clocks[n] + 1;
			base.Update(feet, walking, held);
			if (Back)
				return;
			Hunt(feet);
		}

		private void Hunt(Vector2 feet)
		{
			Hunter.Riled = true;
			if (dazed > 0)
			{
				dazed--;
				Hunter.Lift = 0f;
				return;
			}
			// (He doesn't fit through a door: he goes back to his dinner, and there's room to come in again)
			bool door = feet.Y > Floor.Y + Floor.H + T;
			Vector2 to = (door ? Lair : feet) - Hunter.Feet;
			if (door && to.Length() < 4f)
				return;
			if (!door && Math.Abs(to.X) < Reach && Math.Abs(to.Y) < 15f)
			{
				grabbed = true;
				Noise("hurt", SoundID.NPCHit1);
				return;
			}
			int at = beat++ % (Air + Ground);
			if (at == 0)
			{
				// (Hungrier every time, and he lets somebody off who keeps getting eaten)
				float fast = 1.35f + 0.14f * (Eyes.Length - Left) - 0.12f * Math.Min(4, DarkStory.Count(Misses));
				hop = Vector2.Normalize(to) * Math.Min(fast, to.Length() / Air);
				Hunter.Facing = to.X < 0f ? -1 : 1;
			}
			if (at < Air)
			{
				Vector2 f = Hunter.Feet + hop;
				Hunter.Feet = new Vector2(MathHelper.Clamp(f.X, Floor.X, Floor.X + Floor.W), MathHelper.Clamp(f.Y, Floor.Y, Floor.Y + Floor.H));
			}
			Hunter.Lift = at < Air ? 13f * (float)Math.Sin(Math.PI * at / Air) : 0f;
			if (at == Air)
				Noise("noise", SoundID.Item167 with { Volume = 0.3f });
			int by = Array.FindIndex(Eyes, e => In(e, Hunter.Feet) && State(e, clock).open > Grace);
			if (by < 0)
				return;
			DarkStory.Set(Had(by));
			(dazed, Hunter.Lift) = (120, 0f);
			Noise("alert", SoundID.Item16);
			if (Left == 0)
				Solve();
			else
				DarkStory.Play(Caught.ElementAtOrDefault(Eyes.Length - Left - 1));
		}

		public override IEnumerable<DarkScene> Scenes() => base.Scenes().Concat(Caught).Concat(Grabbed);

		/// <summary>(There's no list of steps for this: into a stretch, and out again on the far side if he'd be there too soon.)</summary>
		public override IEnumerable<PuzzleStep> Solution()
		{
			if (!DarkStory.Is(Starts))
				yield return PuzzleStep.Walk(Middle(new Point(Eyes[1].From + 5, Row)));
			for (int go = 0; go < 20000 && !Solved; go++)
			{
				Vector2 feet = DarkWorldSystem.Pos, him = Hunter.Feet;
				Watcher here = Eyes.FirstOrDefault(e => In(e, feet) && DarkStory.Is(e.When));
				float far = Vector2.Distance(feet, him);
				if (here != null && (State(here, clock).shut < 6 || far > 74f))
				{
					yield return PuzzleStep.Wait(1);
					continue;
				}
				if (feet.Y > Floor.Y + Floor.H + T * 0.7f)
				{
					yield return far > 120f ? PuzzleStep.Hold(Way.Up, 3) : PuzzleStep.Wait(3);
					continue;
				}
				// Round him: a circle's always longer than the way he comes
				float most = float.MinValue;
				Way go0 = Way.Left;
				foreach (Way w in Ways)
				{
					Vector2 by = Dir(w).ToVector2() * 10f, at = feet + by;
					if (Map.Blocked(DarkWorldSystem.Box(at)) || Map.ExitAt(DarkWorldSystem.Box(at)) != null)
						continue;
					// (To the far end of the one that's furthest from him: then he comes all the way through it)
					Watcher aim = Eyes.Where(e => DarkStory.Is(e.When)).OrderByDescending(e => Math.Abs((e.From + e.To + 1) * T / 2f - him.X)).First();
					float want = Math.Abs((him.X > feet.X ? aim.From * T + 24f : (aim.To + 1) * T - 24f) - at.X);
					float middle = Math.Abs(at.X - (Floor.X + Floor.W / 2f));
					float worth = far > 90f ? -want : Vector2.Distance(at, him) * 3f - middle * 0.35f - want * 0.2f;
					if (worth > most)
						(most, go0) = (worth, w);
				}
				yield return PuzzleStep.Hold(go0, 3);
			}
		}
	}

	/// <summary>
	/// A room with a glass down the middle. The player walks on one side and their reflection on the other, the same steps
	/// the other way round, but it bumps into its own furniture. Solved with both on their marks at once.
	/// </summary>
	public sealed class GlassPuzzle : TileGadget
	{
		/// <summary>The glass, in map pixels.</summary>
		public readonly float Middle0;
		public readonly Point Mark, Its, From;
		/// <summary>It has stopped copying: up is down for it, too.</summary>
		public readonly bool Against;
		public Action<Point, bool, bool> DrawMark;
		/// <summary>Once it's done, it walks off by itself, to here and out.</summary>
		public Point? Leaves;

		public Vector2 Other { get; private set; }
		private Vector2 last;
		/// <summary>The way it couldn't go just now.</summary>
		private Vector2 stopped;
		private bool facing, walking;
		private float cycle;

		public GlassPuzzle(string key, float middle, Point from, Point mark, Point its, bool against) : base(key) => (Middle0, From, Mark, Its, Against) = (middle, from, mark, its, against);

		/// <summary>Where it is when they're somewhere, before anything's got in its way.</summary>
		private Point Across(Point p) => new((int)(Middle0 * 2f / T) - 1 - p.X, Against ? From.Y * 2 - p.Y : p.Y);

		public override void Enter()
		{
			last = DarkWorldSystem.Pos;
			if (Solved && Leaves is Point gone)
			{
				Other = Middle(gone);
				return;
			}
			Vector2 mid = Middle(From);
			Vector2 off = last - mid;
			Other = new Vector2(Middle0 * 2f - last.X, Against ? mid.Y - off.Y : last.Y);
			if (Hit(Other))
				Other = Middle(Across(From));
			facing = false;
			hopeful = null;
			if (!Solved)
				Recover(last);
		}

		private bool Hit(Vector2 f) => Room.Fixed(new RectangleF(f.X - 6f, f.Y - 11f, 12f, 9f));

		/// <summary>How far it is off the line it would be on if nothing had ever been in its way, one tile or another. Along x or y.</summary>
		private Vector2 Astray(Vector2 along)
		{
			Vector2 off = last - Middle(Under(last));
			Vector2 it = Other - Middle(Under(Other)) - new Vector2(-off.X, Against ? -off.Y : off.Y);
			static float Near(float v) => v - T * (float)Math.Round(v / T);
			return new Vector2(Near(it.X), Near(it.Y)) * along;
		}

		/// <summary>Back into line, a little with every step: or after a few walls it stands between two tiles, and nobody can tell which it's on.</summary>
		private void Straighten(Vector2 along)
		{
			Vector2 by = -Astray(along);
			if (by.Length() > 0.5f)
				by *= 0.5f / by.Length();
			if (by != Vector2.Zero && !Hit(Other + by))
				Other += by;
		}

		/// <summary>One step, and round a corner it only just catches on.</summary>
		private void Slip(Vector2 by, Vector2 aside)
		{
			// (Where it can't go on it stops in the middle of its tile: that way it's always plain which one it's on)
			Vector2 way = Vector2.Normalize(by);
			Point ahead = Under(Other) + new Point(Math.Sign(by.X), Math.Sign(by.Y));
			if (Vector2.Dot(Other - Middle(Under(Other)), way) >= 0f && (!Bare(ahead) || ahead.X * T < Middle0))
			{
				stopped = way;
				return;
			}
			if (!Hit(Other + by))
			{
				Other += by;
				return;
			}
			for (int k = 1; k <= 5; k++)
				foreach (int side in new[] { -1, 1 })
					if (!Hit(Other + by + aside * side * k) && !Hit(Other + aside * side) && Vector2.Dot(aside * side, Astray(aside)) <= 5f)
					{
						Other += aside * side;
						return;
					}
		}

		public override void Update(Vector2 feet, bool moving, Way? held)
		{
			Vector2 d = feet - last;
			last = feet;
			if (Solved && Leaves is Point door)
			{
				Vector2 go = Middle(door) - Other;
				walking = go.Length() > 2f;
				if (!walking)
					return;
				// (Down or up its own side first, then out)
				Vector2 step = Math.Abs(go.Y) > 1.5f ? new Vector2(0f, Math.Sign(go.Y) * 1.5f) : new Vector2(Math.Sign(go.X) * 1.5f, 0f);
				facing = go.X > 0f;
				Other += step;
				cycle = (cycle + 0.028f) % 1f;
				return;
			}
			walking = d != Vector2.Zero;
			if (!walking)
				return;
			cycle = (cycle + 0.028f) % 1f;
			d = new Vector2(-d.X, Against ? -d.Y : d.Y);
			stopped = Vector2.Zero;
			// (A pixel at a time)
			for (float left = Math.Abs(d.X); left > 0f; left -= 1f)
				Slip(new Vector2(Math.Sign(d.X) * Math.Min(1f, left), 0f), Vector2.UnitY);
			for (float left = Math.Abs(d.Y); left > 0f; left -= 1f)
				Slip(new Vector2(0f, Math.Sign(d.Y) * Math.Min(1f, left)), Vector2.UnitX);
			for (float left = Math.Abs(d.X) + Math.Abs(d.Y); left > 0f; left -= 1f)
			{
				if (stopped.X == 0f)
					Straighten(Vector2.UnitX);
				if (stopped.Y == 0f)
					Straighten(Vector2.UnitY);
			}
			if (d.X != 0f)
				facing = d.X > 0f;
			if (!Solved && Under(feet) == Mark && Under(Other) == Its)
				Solve();
			else if (!Solved)
				Recover(feet);
		}

		public override void Draw(int age)
		{
			DrawMark?.Invoke(Mark, false, Solved || Under(DarkWorldSystem.Pos) == Mark);
			DrawMark?.Invoke(Its, true, Solved || Under(Other) == Its);
			if (!(Solved && Leaves is Point out0 && Vector2.Distance(Other, Middle(out0)) <= 2f))
				Map.Actors.Add((Other.Y, () =>
			{
				Vector2 f = DarkWorldSystem.OnPixels(Other);
				DarkWorldSystem.DrawHero(DrDraw.Sb, DrDraw.Transform, DarkWorldSystem.Zoom, f, facing ? 1 : -1, walking ? 6 + (int)(cycle * 14f) % 14 : 0, 0f, 0.45f, Vector2.One, null);
			}));
			walking = false;
		}

		/// <summary>The fewest steps, a tile each, from where both are to both marks; null if there's no way.</summary>
		public List<Way> Solve(Point you, Point it)
		{
			var bare = new bool[Room.Width, Room.Height];
			for (int y = 0; y < Room.Height; y++)
				for (int x = 0; x < Room.Width; x++)
					bare[x, y] = Bare(new(x, y));
			bool Open(Point p) => p.X >= 0 && p.Y >= 0 && p.X < Room.Width && p.Y < Room.Height && bare[p.X, p.Y];
			var came = new Dictionary<(Point, Point), ((Point, Point), Way)?> { [(you, it)] = null };
			var next = new Queue<(Point, Point)>();
			next.Enqueue((you, it));
			while (next.TryDequeue(out var now))
			{
				if (now == (Mark, Its))
				{
					var way = new List<Way>();
					for (var p = now; came[p] is ((Point, Point) before, Way w); p = before)
						way.Add(w);
					way.Reverse();
					return way;
				}
				foreach (Way w in Ways)
				{
					Point d = Dir(w), a = now.Item1 + d, b = now.Item2 + new Point(-d.X, Against ? -d.Y : d.Y);
					// (Pushing at a wall doesn't move either of them)
					if (!Open(a) || (a.X + 1) * T > Middle0)
						continue;
					if (!Open(b) || b.X * T < Middle0)
						b = now.Item2;
					if (came.TryAdd((a, b), (now, w)))
						next.Enqueue((a, b));
				}
			}
			return null;
		}

		/// <summary>Every place the two can be in that it can still be done from.</summary>
		private HashSet<(Point, Point)> hopeful;

		private HashSet<(Point, Point)> Hopeful()
		{
			var mine = new List<Point>();
			var its = new HashSet<Point>();
			for (int y = 0; y < Room.Height; y++)
				for (int x = 0; x < Room.Width; x++)
					if (Bare(new(x, y)) && (x * T >= Middle0 || (x + 1) * T <= Middle0))
					{
						if (x * T >= Middle0)
							its.Add(new(x, y));
						else
							mine.Add(new(x, y));
					}
			var room = mine.ToHashSet();
			var before = new Dictionary<(Point, Point), List<(Point, Point)>>();
			foreach (Point a in mine)
				foreach (Point b in its)
					foreach (Way w in Ways)
					{
						Point d = Dir(w), c = b + new Point(-d.X, Against ? -d.Y : d.Y);
						if (!room.Contains(a + d))
							continue;
						var to = (a + d, its.Contains(c) ? c : b);
						if (!before.TryGetValue(to, out var from))
							before[to] = from = new();
						from.Add((a, b));
					}
			var fine = new HashSet<(Point, Point)> { (Mark, Its) };
			var next = new Queue<(Point, Point)>(fine);
			while (next.TryDequeue(out var now))
				if (before.TryGetValue(now, out var from))
					foreach (var p in from)
						if (fine.Add(p))
							next.Enqueue(p);
			return fine;
		}

		/// <summary>
		/// Nobody could tell when it can't be done any more. So when it can't, it gives up on where it is and stands where it
		/// belongs again, or as close to that as it can be done from.
		/// </summary>
		private void Recover(Vector2 feet)
		{
			hopeful ??= Hopeful();
			Point you = Under(feet), it = Under(Other);
			if (hopeful.Contains((you, it)))
				return;
			Point home = Across(you);
			var there = hopeful.Where(p => p.Item1 == you).Select(p => p.Item2).ToList();
			if (there.Count == 0)
				return;
			Other = Middle(there.OrderBy(p => Math.Abs(p.X - home.X) + Math.Abs(p.Y - home.Y)).ThenBy(p => p.X).ThenBy(p => p.Y).First());
			Noise("mirrorbreak_faint", SoundID.Item27 with { Volume = 0.3f });
		}

		/// <summary>Picks marks so that it takes between so many steps, and the two of them have to get out of step.</summary>
		public static GlassPuzzle Make(string key, ChapterMap m, Dice dice, float middle, Point from, int least, int most, bool against)
		{
			var mine = new List<Point>();
			var its = new List<Point>();
			for (int y = 0; y < m.Height; y++)
				for (int x = 0; x < m.Width; x++)
					if (m.At(x, y) == '.' && m.At(x, y - 1) != '#' && m.At(x, y + 1) != '#' && m.At(x - 1, y) != '#' && m.At(x + 1, y) != '#')
						((x + 0.5f) * T < middle ? mine : its).Add(new(x, y));
			for (int go = 0; go < 300; go++)
			{
				var p = new GlassPuzzle(key, middle, from, dice.Pick(mine), dice.Pick(its), against) { Map = m };
				if (p.Across(p.Mark) != p.Its && p.Mark != from && p.Solve(from, p.Across(from)) is { } way && way.Count >= least && way.Count <= most)
					return p;
			}
			return null;
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			yield return PuzzleStep.Walk(Middle(From));
			for (int go = 0; go < 200 && !Solved; go++)
			{
				var way = Solve(Under(DarkWorldSystem.Pos), Under(Other));
				if (way == null)
					yield break;
				if (way.Count == 0)
				{
					yield return PuzzleStep.Line(Middle(Mark) + new Vector2(0f, go % 2 * 3f));
					continue;
				}
				yield return PuzzleStep.Line(Middle(Under(DarkWorldSystem.Pos) + Dir(way[0])));
			}
		}
	}

	/// <summary>Somebody on the far side of the fountain who does what they do. It isn't a puzzle.</summary>
	public sealed class EchoGadget : TileGadget
	{
		private readonly float middle;
		private readonly string when;
		private Vector2 last;
		private float cycle;
		private int waved;

		public EchoGadget(string key, float middle, string when) : base(key) => (this.middle, this.when) = (middle, when);

		public override void Enter() => waved = 0;

		public override void Draw(int age)
		{
			if (!DarkStory.Is(when))
				return;
			Vector2 at = DarkWorldSystem.Feet;
			bool walks = at != last;
			last = at;
			waved = walks ? 0 : waved + 1;
			cycle = walks ? (cycle + 0.028f) % 1f : cycle;
			var f = DarkWorldSystem.OnPixels(new Vector2(middle * 2f - at.X, at.Y));
			// (When they've stood there a while, it waves first)
			int frame = walks ? 6 + (int)(cycle * 14f) % 14 : waved is > 90 and < 170 ? 1 + waved / 10 % 2 : 0;
			Map.Actors.Add((f.Y, () => DarkWorldSystem.DrawHero(DrDraw.Sb, DrDraw.Transform, DarkWorldSystem.Zoom, f, f.X < at.X ? 1 : -1, frame, 0f, 0.45f, Vector2.One, null)));
		}

		public override IEnumerable<PuzzleStep> Solution() => Array.Empty<PuzzleStep>();
	}

	/// <summary>
	/// Dinner, served from your own chair, once everybody has sat down. The dish in front of you goes left or right along the
	/// table, or to the back of the pile, and whoever takes it takes it. Three courses: the first goes to whose name is on it;
	/// in the second everyone grabs the first thing that comes past; in the third there are no names, somebody has two, and
	/// one plate too few. The last one's yours: eat it, or give it to the one who's standing.
	/// </summary>
	public sealed class ServePuzzle : TileGadget
	{
		public static readonly string[] Dishes = { "Soup", "Peas", "Pie", "Jelly", "Ham", "Cake" };

		/// <summary>Who's at the table and which seat is theirs; then the player's.</summary>
		private readonly SeatPuzzle table, chair;
		private readonly Guest[] guests;
		private readonly int[] seats;
		private readonly int yours;
		/// <summary>Every course's dishes, the top one first: what it is, and whose (nobody's: -1).</summary>
		private readonly List<(int art, int who)>[] courses;
		/// <summary>This one has two of the last course.</summary>
		public readonly int Hungry;
		/// <summary>Where a dish stands on the table, and draws one there.</summary>
		public float Cloth;
		public Action<int, Vector2> DrawDish;
		/// <summary>What's on the table till it's served: candles, a cake.</summary>
		public Action DrawBefore;
		/// <summary>Said before each course.</summary>
		public DarkScene[] Before = Array.Empty<DarkScene>();
		/// <summary>Said when one goes to the wrong one, or off the end.</summary>
		public Func<string, string>[] Oops = Array.Empty<Func<string, string>>();
		public DarkScene[] Crash = Array.Empty<DarkScene>();
		/// <summary>Said when only the player's is left, when nobody else wants it, and when it's been eaten (which sets "ate:Key").</summary>
		public DarkScene Last, Back, Eaten;

		private int course;
		private bool on, fresh;
		private readonly List<(int art, int who)> pile = new();
		private readonly int[] had;
		private readonly int[] ate;
		private (int art, int who)? going;
		private float x;
		private int way, passed;
		private Way? was;

		public ServePuzzle(string key, SeatPuzzle table, SeatPuzzle chair, Dice dice) : base(key)
		{
			(this.table, this.chair, guests, seats, yours) = (table, chair, table.Guests, table.Answer, chair.Answer[^1]);
			int n = guests.Length;
			(had, ate) = (new int[n], Enumerable.Repeat(-1, n).ToArray());
			Hungry = dice.Next(n);
			List<(int, int)> Deal(IEnumerable<int> who)
			{
				List<int> art = dice.Shuffle(Enumerable.Range(0, Dishes.Length));
				return who.Select((w, i) => (art[i], w)).ToList();
			}
			List<int> second;
			do
				second = dice.Shuffle(Enumerable.Range(0, n));
			while (InOrder(second));
			courses = new[] { Deal(dice.Shuffle(Enumerable.Range(0, n))), Deal(second), Deal(Enumerable.Repeat(-1, n + 2)) };
		}

		private bool Between(int near, int far) => Math.Sign(seats[near] - yours) == Math.Sign(seats[far] - yours) && Math.Abs(seats[near] - yours) < Math.Abs(seats[far] - yours);
		/// <summary>Nobody has to wait: whoever's nearer comes first anyway.</summary>
		private bool InOrder(List<int> who) => Enumerable.Range(0, who.Count).All(i => !who.Skip(i + 1).Any(later => Between(later, who[i])));
		private int Wants(int who) => course == 2 && who == Hungry ? 2 : 1;
		private bool Mine => course == 2 && pile.Count == 1;
		private float At(int seat) => Middle(table.Seats[seat]).X;

		public override void Enter()
		{
			(course, on, fresh, going, was) = (0, false, !chair.Solved, null, null);
			Deal();
		}

		private void Deal()
		{
			pile.Clear();
			pile.AddRange(courses[course]);
			Array.Clear(had);
			Array.Fill(ate, -1);
		}

		private void Sit()
		{
			(on, fresh, was) = (true, false, null);
			DarkWorldSystem.Walk.Facing = Way.Down;
			DarkStory.Play(Before[course]);
		}

		public override void Update(Vector2 feet, bool walking, Way? held)
		{
			// (Whoever has just found the right chair is in it)
			if (fresh && chair.Solved && !Solved)
				Sit();
		}

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			if (!chair.Solved || Solved || DarkStory.Is("ate:" + Key))
				return false;
			if (on)
			{
				if (going == null)
					on = false;
				return true;
			}
			if (FlipPuzzle.Closest(table.Seats, reach, feet) != yours)
				return false;
			Sit();
			return true;
		}

		public override bool Holds(ref Vector2 feet, Way? held)
		{
			Vector2 sits = Middle(table.Seats[yours]) + new Vector2(0f, 7f);
			if (!on)
			{
				if (feet != sits)
					return false;
				// Up again, on whichever side there's room
				foreach (Way w in new[] { Way.Up, Way.Left, Way.Right })
				{
					Vector2 by = Middle(table.Seats[yours] + Dir(w));
					if (Map.Blocked(DarkWorldSystem.Box(by)))
						continue;
					feet = by;
					break;
				}
				return true;
			}
			feet = sits;
			if (DarkWorldSystem.Text != "" || DarkStage.Active)
				return true;
			if (going != null)
				Slide();
			else if (held is Way w && was == null)
				Send(w);
			was = held;
			DarkWorldSystem.Walk.Facing = Way.Down;
			return true;
		}

		private void Send(Way w)
		{
			if (w == Way.Down && !Mine)
			{
				pile.Add(pile[0]);
				pile.RemoveAt(0);
				Noise("noise", SoundID.MenuTick);
			}
			else if (w == Way.Down)
			{
				on = false;
				DarkStory.Play(Eaten, DoneBy);
			}
			else if (w == Way.Up && Mine)
			{
				pile.Clear();
				on = false;
				Solve();
			}
			else if (w is Way.Left or Way.Right)
			{
				going = pile[0];
				pile.RemoveAt(0);
				(x, way, passed) = (At(yours), w == Way.Left ? -1 : 1, yours);
				Noise("wing", SoundID.Item7);
			}
		}

		private void Slide()
		{
			var dish = going.Value;
			x += way * 4f;
			int next = passed + way;
			if (next < 0 || next >= table.Seats.Length)
			{
				if (Math.Abs(x - At(passed)) < 34f)
					return;
				going = null;
				if (pile.Count == 0 && course == 2)
				{
					// (All the way round, and back in front of you)
					pile.Add(dish);
					DarkStory.Play(Back);
				}
				else
					Fail(DarkStory.Pick(Crash), "break1");
				return;
			}
			if ((x - At(next)) * way < 0f)
				return;
			passed = next;
			int who = Array.IndexOf(seats, next);
			if (who < 0 || had[who] >= Wants(who) || course == 0 && dish.who != who)
				return;
			going = null;
			(had[who], ate[who]) = (had[who] + 1, dish.art);
			if (dish.who >= 0 && dish.who != who)
			{
				int n = DarkStory.Count(Misses);
				Fail(new DarkScene($"* {guests[who].Name}: " + Oops[Math.Min(n, Oops.Length - 1)](guests[dish.who].Name)), "error");
				return;
			}
			Noise("item", SoundID.Item2);
			if (Mine && Enumerable.Range(0, guests.Length).All(i => had[i] >= Wants(i)))
				DarkStory.Play(Last);
			else if (pile.Count == 0)
			{
				course++;
				Deal();
				DarkStory.Play(Before[course]);
			}
		}

		private void Fail(DarkScene said, string sound)
		{
			DarkStory.SetCount(Misses, DarkStory.Count(Misses) + 1);
			Noise(sound, SoundID.Shatter);
			DarkStory.Play(said);
			Deal();
		}

		public override void Draw(int age)
		{
			float front = Cloth + 40f;
			if (!on)
			{
				if (!Solved)
					Map.Actors.Add((front, DrawBefore));
				return;
			}
			void Dish(int art, float at, float up = 0f) => Map.Actors.Add((front, () => DrawDish?.Invoke(art, new Vector2(at, Cloth - up))));
			for (int i = 0; i < guests.Length; i++)
				if (ate[i] >= 0)
					Dish(ate[i], At(seats[i]));
			if (going is var (art, _))
				Dish(art, x);
			if (going == null && pile.Count > 0)
				Dish(pile[0].art, At(yours), 3f + age / 20 % 2 * 1.5f);
		}

		public override void DrawOver(Vector2 player, int age)
		{
			if (!on || going != null || pile.Count == 0)
				return;
			float middle = (At(0) + At(table.Seats.Length - 1)) / 2f, y = Cloth + 52f;
			// The whole pile in a row, the one that's in front of you first
			if (pile.Count > 1)
			{
				float left = middle - (pile.Count - 1) * 15f;
				DrDraw.Rect(left - 18f, y + 30f, pile.Count * 30f + 6f, 30f, new Color(18, 12, 34) * 0.8f);
				DrDraw.Rect(left - 14f, y + 56f, 28f, 1.5f, Color.White);
				for (int i = 0; i < pile.Count; i++)
					DrawDish?.Invoke(pile[i].art, new Vector2(left + i * 30f, y + 54f));
			}
			if (DrDraw.Traced != null)
				return;
			string dish = Dishes[pile[0].art].ToUpperInvariant();
			string what = Mine ? $"{dish}. YOURS." : pile[0].who >= 0 ? $"{dish} FOR THE {guests[pile[0].who].Name}" : $"{dish}, {pile.Count - 1} MORE";
			string keys = Mine ? "UP: GIVE IT TO TOCK   DOWN: EAT" : course == 0 ? "LEFT, RIGHT: PASS IT ALONG" : "LEFT, RIGHT: PASS   DOWN: LATER";
			void Line(string text, float at, Color c)
			{
				float w = DrDraw.Measure(text, DrDraw.SmallFont) * 0.75f;
				DrDraw.Rect(middle - w / 2f - 4f, at - 1f, w + 8f, 14f, new Color(18, 12, 34) * 0.8f);
				DrDraw.Text(text, middle - w / 2f, at, c, DrDraw.SmallFont, 0.75f);
			}
			Line(what, y, Color.White);
			Line(keys, y + 15f, new Color(196, 184, 232));
		}

		public override IEnumerable<DarkScene> Scenes() => base.Scenes().Concat(Before).Concat(Crash).Concat(new[] { Last, Back, Eaten })
			.Concat(guests.SelectMany(g => Oops.SelectMany(o => guests.Select(h => new DarkScene($"* {g.Name}: " + o(h.Name))))));

		/// <summary>What to do with the top one now.</summary>
		private Way Next()
		{
			if (Mine)
				return Way.Up;
			Way To(int who) => seats[who] < yours ? Way.Left : Way.Right;
			if (course == 2)
				return To(Enumerable.Range(0, guests.Length).First(i => had[i] < Wants(i)));
			int who = pile[0].who;
			return course == 1 && Enumerable.Range(0, guests.Length).Any(i => had[i] == 0 && Between(i, who)) ? Way.Down : To(who);
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			// (There's some talking first, and he has to walk over)
			for (int wait = 0; fresh && !on && wait < 300; wait++)
				yield return PuzzleStep.Wait(3);
			if (!on && !Solved)
				foreach (PuzzleStep s in FlipPuzzle.GoPress(this, table.Seats[yours]))
					yield return s;
			for (int go = 0; go < 200 && !Solved; go++)
			{
				yield return PuzzleStep.Hold(Next(), 2);
				do
					yield return PuzzleStep.Wait(2);
				while (going != null);
			}
		}
	}

	/// <summary>
	/// An auction with two bidders on one side: the player and their reflection. Numbers lie on the floor on both sides of the
	/// middle; Z holds up the two they're standing on, and the sum has to beat what's been said. Every card goes up once,
	/// so a big one too early is one too few later. The reflection stands across from the player, or one card behind them.
	/// </summary>
	public sealed class BidPuzzle : TileGadget
	{
		public const int Rounds = 3;
		/// <summary>In map pixels.</summary>
		public readonly float Middle0;
		/// <summary>It's on the one across from where they were before.</summary>
		public readonly bool Late;
		/// <summary>The first half on the left, then in the same order what's across from them.</summary>
		public readonly Point[] Cards;
		public readonly int[] Numbers, Bids;
		/// <summary>What starts it (a flag), and where the reflection waits till then.</summary>
		public string Starts;
		public Point Waits;
		/// <summary>Number n on the floor, 0 for one that's been turned over; whether somebody's on it.</summary>
		public Action<int, Vector2, bool> DrawCard;
		/// <summary>Said after the first and second one: what they made, and what's been said to that.</summary>
		public Func<int, int, DarkScene[]> Raise;
		/// <summary>Said when it's too little (the sum and the bid), when a card has been up before, when there's no way to win it any more.</summary>
		public Func<int, int, DarkScene> Low;
		public DarkScene Twice;
		public DarkScene[] Lost = Array.Empty<DarkScene>();

		private int round, me, it;
		private bool[] up;
		private Vector2 other;
		private bool facing, walking;
		private float cycle;

		private BidPuzzle(string key, float middle, bool late, Point[] cards, int[] numbers, int[] bids) : base(key)
		{
			(Middle0, Late, Cards, Numbers, Bids, up) = (middle, late, cards, numbers, bids, new bool[cards.Length]);
		}

		private bool On => !Solved && DarkStory.Is(Starts);
		private int Across(int card) => card < 0 ? -1 : (card + Cards.Length / 2) % Cards.Length;
		private int Worth(bool[] turned, int card) => card < 0 || turned[card] ? 0 : Numbers[card];
		/// <summary>What the two of them hold up from here.</summary>
		private int Sum => Worth(up, me) + Worth(up, it);

		/// <summary>
		/// Numbers, and bids that can be won, but not if any of them were one higher: nothing big can be wasted. A reflection
		/// that's behind can be on any card but the one across, so there it's kinder.
		/// </summary>
		public static BidPuzzle Make(string key, Dice dice, float middle, bool late, Point[] left)
		{
			Point[] cards = left.Concat(left.Select(p => new Point((int)(middle * 2f / T) - 1 - p.X, p.Y))).ToArray();
			for (int go = 0; go < 4000; go++)
			{
				int[] numbers = cards.Select(_ => dice.Between(1, 9)).ToArray();
				if (numbers.Distinct().Count() < numbers.Length - 2)
					continue;
				var p = new BidPuzzle(key, middle, late, cards, numbers, new int[Rounds]);
				foreach (int i in dice.Shuffle(Enumerable.Range(0, Rounds)))
				{
					while (p.Wins(0, 0))
						p.Bids[i]++;
					p.Bids[i]--;
				}
				for (int i = 0; late && i < Rounds; i++)
					p.Bids[i]--;
				if (p.Bids[0] >= 3 && p.Bids[1] >= p.Bids[0] + 2 && p.Bids[2] >= p.Bids[1] + 2)
					return p;
			}
			throw new InvalidOperationException($"{key}: no auction that can only just be won");
		}

		/// <summary>Whether it can still be won from this round, with these turned over.</summary>
		private bool Wins(int now, int turned)
		{
			if (now == Rounds)
				return true;
			for (int a = 0; a < Cards.Length; a++)
				for (int b = 0; b < Cards.Length; b++)
					if (a != b && Late != (b == Across(a)) && (turned >> a & 1) == 0 && (turned >> b & 1) == 0 && Numbers[a] + Numbers[b] > Bids[now] && Wins(now + 1, turned | 1 << a | 1 << b))
						return true;
			return false;
		}

		private void Clear() => (round, me, it, up) = (0, -1, -1, new bool[Cards.Length]);

		/// <summary>The quickest way to win from here: which card to stand on next, or -1 for holding them up. Null if there's none.</summary>
		private List<int> Plan()
		{
			var start = (me, it, Mask(up), round);
			var came = new Dictionary<(int, int, int, int), ((int, int, int, int) from, int step)?> { [start] = null };
			var next = new Queue<(int me, int it, int up, int round)>();
			next.Enqueue(start);
			while (next.TryDequeue(out var now))
			{
				if (now.round == Rounds)
				{
					var way = new List<int>();
					for (var p = now; came[p] is var (from, step); p = from)
						way.Add(step);
					way.Reverse();
					return way;
				}
				void Go((int, int, int, int) to, int step)
				{
					if (came.TryAdd(to, (now, step)))
						next.Enqueue(to);
				}
				int V(int card) => card < 0 || (now.up >> card & 1) != 0 ? 0 : Numbers[card];
				if (V(now.me) > 0 && V(now.me) + V(now.it) > Bids[now.round])
					Go((now.me, now.it, now.up | 1 << now.me | (now.it < 0 ? 0 : 1 << now.it), now.round + 1), -1);
				for (int c = 0; c < Cards.Length; c++)
					if (c != now.me)
						Go((c, Across(Late ? now.me : c), now.up, now.round), c);
			}
			return null;
		}

		private static int Mask(bool[] set) => Enumerable.Range(0, set.Length).Sum(i => set[i] ? 1 << i : 0);

		public override void Enter()
		{
			Clear();
			other = Middle(Waits);
		}

		public override void Update(Vector2 feet, bool moving, Way? held)
		{
			if (!On)
				return;
			int now = Array.IndexOf(Cards, Under(feet));
			if (now >= 0 && now != me)
			{
				(me, it) = (now, Across(Late ? me : now));
				Noise("noise", SoundID.MenuTick);
			}
			else if (now < 0 && !Late)
				(me, it) = (-1, -1);
			// Across from them, step by step, or on its way to where they've been
			Vector2 to = !Late ? new Vector2(Middle0 * 2f - feet.X, feet.Y) : it >= 0 ? Middle(Cards[it]) : Middle(Waits), d = to - other;
			walking = d.Length() > 0.6f;
			if (!walking)
				return;
			if (Math.Abs(d.X) > 0.5f)
				facing = d.X > 0f;
			other = d.Length() <= 3f ? to : other + Vector2.Normalize(d) * 3f;
			cycle = (cycle + 0.028f) % 1f;
		}

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			if (!On || me < 0 || Under(feet) != Cards[me])
				return false;
			if (up[me])
			{
				DarkStory.Play(Twice);
				return true;
			}
			int sum = Sum, bid = Bids[round];
			if (sum <= bid)
			{
				DarkStory.SetCount(Misses, DarkStory.Count(Misses) + 1);
				Noise("error", SoundID.MenuClose);
				DarkStory.Play(Low(sum, bid));
				return true;
			}
			up[me] = true;
			if (it >= 0)
				up[it] = true;
			round++;
			Noise("item", SoundID.Coins);
			if (round == Rounds)
				Solve();
			else if (!Wins(round, Mask(up)))
			{
				DarkStory.SetCount(Misses, DarkStory.Count(Misses) + 1);
				DarkStory.Play(DarkStory.Pick(Lost));
				Clear();
			}
			else
				DarkStory.Play(DarkStory.Pick(Raise(sum, Bids[round])));
			return true;
		}

		public override void Draw(int age)
		{
			bool lit = On;
			int under = Array.IndexOf(Cards, Under(DarkWorldSystem.Pos));
			for (int i = 0; i < Cards.Length; i++)
				DrawCard?.Invoke(Solved || up[i] ? 0 : Numbers[i], Middle(Cards[i]), lit && (i == under || i == it));
			Map.Actors.Add((other.Y, () =>
			{
				if (DrDraw.Traced != null)
					return;
				DarkWorldSystem.DrawHero(DrDraw.Sb, DrDraw.Transform, DarkWorldSystem.Zoom, DarkWorldSystem.OnPixels(other), facing ? 1 : -1, walking ? 6 + (int)(cycle * 14f) % 14 : 0, 0f, 0.45f, Vector2.One, null);
			}));
		}

		public override void DrawOver(Vector2 player, int age)
		{
			if (!On || DrDraw.Traced != null)
				return;
			string text = me < 0 ? $"BEAT {Bids[round]}" : it < 0 ? $"BEAT {Bids[round]}:  {Worth(up, me)}" : $"BEAT {Bids[round]}:  {Worth(up, me)} + {Worth(up, it)} = {Sum}";
			float w = DrDraw.Measure(text, DrDraw.SmallFont), x = Middle0 - w / 2f, y = Cards.Min(c => c.Y) * T - 62f;
			DrDraw.Rect(x - 6f, y - 2f, w + 12f, 20f, new Color(18, 12, 34) * 0.8f);
			DrDraw.Text(text, x, y, Sum > Bids[round] ? new Color(255, 236, 150) : Color.White, DrDraw.SmallFont);
		}

		public override IEnumerable<DarkScene> Scenes() => base.Scenes().Concat(Lost).Append(Twice).Append(Low(17, 16)).Concat(Raise(17, 18));

		public override IEnumerable<PuzzleStep> Solution()
		{
			if (!On)
				yield break;
			for (int go = 0; go < 60 && !Solved && Plan() is { Count: > 0 } plan; go++)
				if (plan[0] < 0 && Under(DarkWorldSystem.Pos) == Cards[me])
					yield return PuzzleStep.Press(DarkWorldSystem.Walk.Facing);
				else
					yield return PuzzleStep.Walk(Middle(Cards[plan[0] < 0 ? me : plan[0]]));
		}
	}

	/// <summary>
	/// A hall of doors. Z reads what's on one, Z again knocks. Somebody may be hiding behind one of them: each has a sign, and
	/// only one of the signs is true. With nobody hiding there's nothing to find, but it's still a door.
	/// </summary>
	public sealed class DoorPuzzle : TileGadget
	{
		/// <summary>A door by its foot, what it's called ("small door"), and what's on it.</summary>
		public sealed record Door(Vector2 Foot, string Name)
		{
			public string Sign;
			internal Func<int, bool> True;
		}

		public readonly Door[] Doors;
		/// <summary>Who's behind which; -1 for nobody.</summary>
		public readonly int Behind;
		/// <summary>What happens when they knock on a wrong one: the first that fits. None: whatever the door says anyway.</summary>
		public DarkScene[] Knocked = Array.Empty<DarkScene>();
		private int read;

		public DoorPuzzle(string key, Door[] doors, Dice dice, bool hides) : base(key)
		{
			(Doors, Behind) = (doors, hides ? dice.Next(doors.Length) : -1);
			while (hides)
			{
				for (int i = 0; i < doors.Length; i++)
				{
					int me = i, other = dice.Pick(Enumerable.Range(0, doors.Length).Where(j => j != me).ToList());
					(doors[i].Sign, doors[i].True) = dice.Next(4) switch
					{
						0 => ("NOBODY IN HERE.", at => at != me),
						1 => ("IT'S ME YOU WANT.", at => at == me),
						2 => ($"TRY THE {doors[other].Name.ToUpperInvariant()}.", at => at == other),
						_ => ($"NOT THE {doors[other].Name.ToUpperInvariant()}.", (Func<int, bool>)(at => at != other)),
					};
				}
				var can = Enumerable.Range(0, doors.Length).Where(at => doors.Count(d => d.True(at)) == 1).ToList();
				if (can.Count == 1 && can[0] == Behind && doors.Select(d => d.Sign).Distinct().Count() == doors.Length)
					break;
			}
		}

		public override void Enter() => read = -1;

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			int i = Array.FindIndex(Doors, d => new RectangleF(d.Foot.X - 18f, d.Foot.Y - 22f, 36f, 24f).Touches(reach));
			if (i < 0 || Solved)
				return false;
			if (Behind >= 0 && read != i)
			{
				read = i;
				DarkStory.Play(new DarkScene(Said(i)));
				return true;
			}
			read = -1;
			Noise("knock", SoundID.Dig);
			if (i == Behind)
			{
				Solve();
				return true;
			}
			if (DarkStory.Pick(Knocked) is not { } scene)
				return false;
			DarkStory.Play(scene, DoneBy);
			return true;
		}

		private string Said(int i) => $"* \"{Doors[i].Sign}\"\n* (Look again to knock.)";

		public override IEnumerable<DarkScene> Scenes() => base.Scenes().Concat(Knocked).Concat(Doors.Where(d => d.Sign != null).Select((_, i) => new DarkScene(Said(i))));

		public override IEnumerable<PuzzleStep> Solution()
		{
			if (Behind < 0 || Solved)
				yield break;
			yield return PuzzleStep.Walk(Middle(Under(Doors[Behind].Foot + new Vector2(0f, 20f))));
			yield return PuzzleStep.Press(Way.Up);
			yield return PuzzleStep.Wait(3);
			yield return PuzzleStep.Press(Way.Up);
		}
	}
}
