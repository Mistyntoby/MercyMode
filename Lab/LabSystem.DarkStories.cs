using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.DarkWorld;
using MercyMode.DarkWorld.Chapters;

namespace MercyMode.Lab
{
	/// <summary>
	/// Every map of every chapter from the first room to the fountain, with real keys: it does what there is to do in a room
	/// (puzzles, talking to everybody), goes on where it's open, and comes back when something has changed. Fights only end,
	/// one way or the other. MERCYMODE_STORIES="EmptyHouse 6" is one chapter, that many rooms ("EmptyHouse 1 10": only number 10).
	/// </summary>
	public partial class LabSystem
	{
		private IEnumerable DarkStories()
		{
			string[] only = (Environment.GetEnvironmentVariable("MERCYMODE_STORIES") ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
			int seeds = only.Length > 1 ? int.Parse(only[1]) : 6, first = only.Length > 2 ? int.Parse(only[2]) : 0;
			foreach (DarkChapter c in DarkChapters.All.Where(c => only.Length == 0 || c.Name == only[0]))
				for (int seed = first; seed < first + seeds; seed++)
				{
					DarkRecipe r = DarkRecipe.Sample(seed);
					r.Map = c.Maps[seed % c.Maps.Length];
					Walk(c, r, $"{c.Name} {seed} {r.Map}", seed / c.Maps.Length % 2 == 0);
					yield return null;
				}
			Check(wrongs == 0, $"{wrongs} stories don't get to their fountain");
		}

		private int wrongs;

		private void Walk(DarkChapter c, DarkRecipe r, string name, bool spares)
		{
			var fights = new List<string>();
			bool off = DarkFoes.Off;
			DarkFoes.Off = true;
			DarkFoes.LabFight = who =>
			{
				fights.Add(who.Key);
				DarkStory.Set((spares ? "spared:" : "beat:") + who.Key);
			};
			DarkStory.Begin(null, new[] { "map:" + r.Map });
			DarkPlace place = c.Build(r);
			string at = place.First, end = null;
			int ticks = 0, all = 0;
			// How things were when it was done with a room
			var done = new Dictionary<string, string>();
			var way = new List<string> { at };
			string Now() => string.Join(",", DarkStory.Flags.Where(f => !f.StartsWith("missed:")).OrderBy(f => f, StringComparer.Ordinal));
			DarkWorldSystem.LabEnter(place, place.Rooms[at], place.Rooms[at].Start);
			try
			{
				for (int go = 0; go < 120 && end == null; go++)
				{
					var m = (ChapterMap)place.Rooms[at];
					string stuck = null;
					for (int again = 0; again < 8 && stuck == null; again++)
					{
						string before = Now();
						stuck = Visit(m, ref ticks);
						if (Now() == before)
							break;
					}
					all += ticks;
					ticks = 0;
					if (stuck != null)
					{
						end = stuck;
						break;
					}
					done[at] = Now();
					if (m.Things.Any(t => t.Kind == ThingKind.Fountain))
					{
						Log($"    {name}: {all / 60} s, {string.Join(" > ", way)}; {(spares ? "spared" : "beat")} {string.Join(", ", fights)}");
						return;
					}
					// The nearest room where something could be different now
					var from = new Dictionary<string, (string room, DarkExit exit)>();
					var next = new Queue<(string room, Vector2 pos)>();
					next.Enqueue((at, DarkWorldSystem.Pos));
					string to = null;
					while (to == null && next.TryDequeue(out var here))
					{
						var hall = (ChapterMap)place.Rooms[here.room];
						foreach (DarkExit e in hall.Exits)
						{
							if (from.ContainsKey(e.Room) || e.Room == at || !Reaches(hall, here.pos, e))
								continue;
							from[e.Room] = (here.room, e);
							if (done.GetValueOrDefault(e.Room) != Now())
							{
								to = e.Room;
								break;
							}
							next.Enqueue((e.Room, place.Rooms[e.Room].Arrivals[e.Arrival]));
						}
					}
					if (to == null)
					{
						end = "nothing left to do, and no way on";
						break;
					}
					var steps = new Stack<(string room, DarkExit exit)>();
					for (string b = to; b != at; b = from[b].room)
						steps.Push((b, from[b].exit));
					foreach (var (room, exit) in steps)
						DarkWorldSystem.LabEnter(place, place.Rooms[room], place.Rooms[room].Arrivals[exit.Arrival]);
					at = to;
					way.Add(at);
				}
				wrongs++;
				Log($"    WRONG: {name}: {at}: {end ?? "goes round and round"}; {string.Join(" > ", way)}; {Now()}; at {DarkWorldSystem.Pos}");
				if (place.Rooms[at] is ChapterMap last)
					foreach (string line in Picture(last).Split('\n'))
						Log(line);
			}
			finally
			{
				DarkWorldSystem.ScriptKeys.Clear();
				DarkWorldSystem.Leave();
				DarkFoes.LabFight = null;
				DarkFoes.Off = off;
			}
		}

		/// <summary>Whether they can walk from there into that exit, as things are.</summary>
		private static bool Reaches(ChapterMap m, Vector2 from, DarkExit e) =>
			Around(new Vector2(e.Box.X + e.Box.W / 2f, e.Box.Y + e.Box.H / 2f + 5f)).Any(p => !m.Blocked(DarkWorldSystem.Box(p)) && PathTo(m, from, p) != null);

		private static IEnumerable<Vector2> Around(Vector2 p) => new[] { Vector2.Zero, new(0f, -18f), new(0f, 18f), new(-21f, 0f), new(21f, 0f) }.Select(d => p + d);

		/// <summary>Everything there is to do in a room at the moment, once. What went wrong, or null.</summary>
		private static string Visit(ChapterMap m, ref int ticks)
		{
			PlayTicks(3, ref ticks);
			foreach (DarkGadget g in m.Gadgets)
			{
				if (g.Solved || !(g.Needs ?? "").Split('&', StringSplitOptions.RemoveEmptyEntries).All(DarkStory.Is))
					continue;
				foreach (PuzzleStep step in g.Solution())
				{
					if (PlayStep(m, step, ref ticks) is string stuck)
						return $"{g.Key}: {stuck}";
					if (ticks > 60 * 300)
						return $"{g.Key}: takes forever";
				}
				PlayTicks(3, ref ticks);
			}
			foreach (DarkCast who in m.Cast.ToList())
			{
				if (!who.Here || who.Loose)
					continue;
				foreach (var (off, face) in new[] { (new Vector2(0f, 20f), DarkWalk.Way.Up), (new Vector2(-26f, 0f), DarkWalk.Way.Right), (new Vector2(26f, 0f), DarkWalk.Way.Left), (new Vector2(0f, -18f), DarkWalk.Way.Down) })
				{
					Vector2 by = who.Feet + off;
					if (m.Blocked(DarkWorldSystem.Box(by)) || PathTo(m, DarkWorldSystem.Pos, by) == null)
						continue;
					if (PlayStep(m, PuzzleStep.Walk(by), ref ticks) == null && who.Here)
						PlayStep(m, PuzzleStep.Press(face), ref ticks);
					PlayTicks(3, ref ticks);
					break;
				}
			}
			return null;
		}

		/// <summary>The script for the puzzles' pictures, a tick at a time like in the game: it has to get through all of them.</summary>
		private IEnumerable PuzzleShow()
		{
			string only = Environment.GetEnvironmentVariable("MERCYMODE_DEMO_CHAPTER");
			var stuck = new List<string>();
			int pictures = 0;
			foreach (object o in DarkShow.Play(DarkChapters.All.Where(c => string.IsNullOrEmpty(only) || c.Name == only), s =>
			{
				Log("    " + s);
				if (s.StartsWith("STUCK"))
					stuck.Add(s);
			}))
			{
				if (DemoRecorder.Snap != null)
				{
					pictures++;
					DemoRecorder.Snap = null;
					continue;
				}
				yield return o;
			}
			Check(stuck.Count == 0 && DarkShow.Played.Count > 0, $"{stuck.Count} puzzles got stuck, {DarkShow.Played.Count} played");
			Log($"    {DarkShow.Played.Count} puzzles, {pictures} pictures");
		}
	}
}
