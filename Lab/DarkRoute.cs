using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MercyMode.DarkWorld;

namespace MercyMode.Lab
{
	/// <summary>
	/// Finds its own way through a Dark World to the fountain and plays it with the arrow keys, for the lab and the demo
	/// video: doors, slides and rides included, with the same collisions as the player.
	/// </summary>
	public static class DarkRoute
	{
		// Map pixels: Deltarune's one-tile passages leave the player just this much room
		private const float Step = 1f;

		private enum Then { Door, Ride, Fountain }

		private sealed record Leg(DarkMap Map, List<Vector2> Path, Then Then, DarkRide Ride);

		/// <summary>Rooms gone through, in order.</summary>
		public static readonly List<string> Went = new();

		/// <summary>The way from the start to the fountain, or null if there isn't one. Rides are taken from the end the cup starts at.</summary>
		private static List<Leg> Plan(DarkPlace place, DarkMap from, Vector2 at)
		{
			var came = new Dictionary<(string, int, int), ((string, int, int) from, Then? by, DarkRide ride)>();
			var spots = new Dictionary<(string, int, int), (DarkMap map, Vector2 at)>();
			var next = new Queue<(string, int, int)>();
			(string, int, int) Key(DarkMap m, Vector2 p) => (m.Name, (int)Math.Floor(p.X / Step), (int)Math.Floor(p.Y / Step));
			void Go(DarkMap m, Vector2 p, (string, int, int) prev, Then? by, DarkRide ride)
			{
				var k = Key(m, p);
				if (came.ContainsKey(k) || m.Blocked(DarkWorldSystem.Box(p)))
					return;
				came[k] = (prev, by, ride);
				spots[k] = (m, p);
				next.Enqueue(k);
			}
			var first = Key(from, at);
			Go(from, at, first, null, null);
			(string, int, int)? end = null;
			while (next.Count > 0 && end == null)
			{
				var k = next.Dequeue();
				(DarkMap m, Vector2 p) = spots[k];
				RectangleF box = DarkWorldSystem.Box(p);
				if (m.ExitAt(box) is DarkExit e)
				{
					Go(place.Rooms[e.Room], place.Rooms[e.Room].Arrivals[e.Arrival], k, Then.Door, null);
					continue;
				}
				// What Z reaches facing up
				if (m.Nearest(new RectangleF(p.X - 8f, p.Y - 33f, 12.5f, 28f), p)?.Kind == ThingKind.Fountain)
				{
					end = k;
					break;
				}
				foreach (DarkRide r in m.Rides)
					// (Well inside its reach: Follow stops up to 2 px short)
					if (r.InReach(p) && Vector2.Distance(p, r.Board) < 28f)
						Go(m, r.Land, k, Then.Ride, r);
				Go(m, p + new Vector2(Step, 0f), k, null, null);
				Go(m, p - new Vector2(Step, 0f), k, null, null);
				Go(m, p + new Vector2(0f, Step), k, null, null);
				if (!m.Slides.Exists(s => s.Touches(box)))
					Go(m, p - new Vector2(0f, Step), k, null, null);
			}
			if (end == null)
			{
				Stuck = string.Join(", ", spots.Values.GroupBy(s => s.map.Name).Select(g =>
					$"{g.Key} x {g.Min(s => s.at.X)} to {g.Max(s => s.at.X)}, y {g.Min(s => s.at.Y)} to {g.Max(s => s.at.Y)}"));
				return null;
			}

			var legs = new List<Leg>();
			var path = new List<Vector2>();
			Then then = Then.Fountain;
			DarkRide on = null;
			for (var k = end.Value; ; k = came[k].from)
			{
				path.Insert(0, spots[k].at);
				var c = came[k];
				if (c.by != null || k == first)
				{
					legs.Insert(0, new Leg(spots[k].map, path, then, on));
					if (k == first)
						return legs;
					(path, then, on) = (new List<Vector2>(), c.by.Value, c.ride);
				}
			}
		}

		/// <summary>How far the last search that found no way got, room by room.</summary>
		private static string Stuck = "";

		/// <summary>Whether the fountain can be reached from the first room's start, and what went by on the way.</summary>
		public static bool Exists(DarkPlace place, out string how)
		{
			foreach (DarkMap m in place.Rooms.Values)
				foreach (DarkRide r in m.Rides)
					r.Wait(r.Lowest);
			DarkMap first = place.Rooms[place.First];
			List<Leg> legs = Plan(place, first, first.Start);
			how = legs == null ? "no way; reached " + Stuck : string.Join(", ", legs.ConvertAll(l => $"{l.Map.Name} ({l.Path.Count * Step:0} px, then {l.Then})"));
			return legs != null;
		}

		/// <summary>Walks to a spot in the room they're in (within 2 px), if there's a way: slides only go down.</summary>
		public static IEnumerable WalkTo(Vector2 to)
		{
			DarkMap m = DarkWorldSystem.Map;
			Vector2 start = Snap(DarkWorldSystem.Pos);
			var from = new Dictionary<Vector2, Vector2> { [start] = start };
			var next = new Queue<Vector2>();
			next.Enqueue(start);
			while (next.TryDequeue(out Vector2 p))
			{
				if (Math.Abs(p.X - to.X) <= 1f && Math.Abs(p.Y - to.Y) <= 1f)
				{
					var path = new List<Vector2> { p };
					while (from[p] != p)
						path.Insert(0, p = from[p]);
					bool slid = false;
					foreach (object o in Follow(new Leg(m, path, Then.Ride, null)))
					{
						yield return o;
						bool sliding = DarkWorldSystem.OnSlide(DarkWorldSystem.Pos);
						if (slid && !sliding)
							break;
						slid = sliding;
					}
					DarkWorldSystem.ScriptKeys.Clear();
					// (A slide takes them off the path: from its end, look again)
					if (slid)
						foreach (object o in WalkTo(to))
							yield return o;
					yield break;
				}
				bool slide = DarkWorldSystem.OnSlide(p);
				foreach (Vector2 d in new[] { new Vector2(0f, Step), new Vector2(Step, 0f), new Vector2(-Step, 0f), new Vector2(0f, -Step) })
					if (!(slide && d.Y < 0f) && !from.ContainsKey(p + d) && !m.Blocked(DarkWorldSystem.Box(p + d)) && m.ExitAt(DarkWorldSystem.Box(p + d)) == null)
					{
						from[p + d] = p;
						next.Enqueue(p + d);
					}
			}
		}

		/// <summary>Walks it, from wherever the player is, and stops in front of the fountain.</summary>
		public static IEnumerable Play(int look)
		{
			var keys = DarkWorldSystem.ScriptKeys;
			Went.Clear();
			for (int guard = 0; guard < 40 && DarkWorldSystem.Active; guard++)
			{
				// Planned again for each leg: they're never exactly where the plan says
				List<Leg> legs = Plan(DarkWorldSystem.Place, DarkWorldSystem.Map, Snap(DarkWorldSystem.Pos));
				if (legs == null)
					break;
				Leg leg = legs[0];
				if (Went.Count == 0 || Went[^1] != leg.Map.Name)
				{
					Went.Add(leg.Map.Name);
					for (int i = 0; i < look; i++)
						yield return null;
				}
				foreach (object o in Follow(leg))
					yield return o;
				keys.Clear();
				if (leg.Then == Then.Fountain)
				{
					keys.Add(Keys.Up);
					for (int i = 0; i < 4; i++)
						yield return null;
					keys.Clear();
					yield break;
				}
				if (leg.Then == Then.Ride)
				{
					keys.Add(Keys.Z);
					yield return null;
					yield return null;
					keys.Clear();
				}
				// The ride, or the door
				for (int i = 0; i < 3 || i < 60 * 20 && leg.Ride?.Riding == true; i++)
					yield return null;
				for (int i = 0; i < DarkWorldSystem.DoorTicks * 2; i++)
					yield return null;
			}
			keys.Clear();
		}

		/// <summary>The planner's spots are on its own grid: from the nearest half pixel that isn't in a wall.</summary>
		private static Vector2 Snap(Vector2 p) => new((float)Math.Round(p.X * 2f) / 2f, (float)Math.Round(p.Y * 2f) / 2f);

		private static IEnumerable Follow(Leg leg)
		{
			var keys = DarkWorldSystem.ScriptKeys;
			int at = 0, still = 0;
			Vector2 before = Vector2.Zero;
			for (int i = 0; i < 60 * 90 && at < leg.Path.Count && DarkWorldSystem.Map == leg.Map && DarkWorldSystem.Active; i++)
			{
				Vector2 pos = DarkWorldSystem.Pos;
				// The furthest spot of the next few that's been reached
				for (int ahead = Math.Min(leg.Path.Count - 1, at + 8); ahead >= at; ahead--)
					if (Math.Abs(leg.Path[ahead].X - pos.X) <= 2f && Math.Abs(leg.Path[ahead].Y - pos.Y) <= 2f)
					{
						at = ahead + 1;
						break;
					}
				if (at >= leg.Path.Count)
					break;
				Vector2 d = leg.Path[at] - pos;
				// (Caught on a corner by less than a pixel or so: then exactly)
				still = pos == before ? still + 1 : 0;
				before = pos;
				float near = still > 10 ? 0.4f : 1f;
				keys.Clear();
				if (d.X > near)
					keys.Add(Keys.Right);
				else if (d.X < -near)
					keys.Add(Keys.Left);
				if (d.Y > near)
					keys.Add(Keys.Down);
				else if (d.Y < -near)
					keys.Add(Keys.Up);
				yield return null;
			}
			// A door is a box to walk into: a little further the same way
			if (leg.Then == Then.Door)
			{
				Vector2 end = leg.Path[^1], way = leg.Path.Count > 1 ? end - leg.Path[^2] : Vector2.Zero;
				for (int i = 0; i < 40 && DarkWorldSystem.Map == leg.Map && DarkWorldSystem.Active; i++)
				{
					// (Straight at it: a pixel to one side and they're pushing against its frame)
					Vector2 off = end - DarkWorldSystem.Pos;
					if (i > 8 && way != Vector2.Zero)
					{
						keys.Clear();
						keys.Add(way.X > 0f ? Keys.Right : way.X < 0f ? Keys.Left : way.Y > 0f ? Keys.Down : Keys.Up);
						float side = way.X != 0f ? off.Y : off.X;
						if (Math.Abs(side) > 0.4f)
							keys.Add(way.X != 0f ? side > 0f ? Keys.Down : Keys.Up : side > 0f ? Keys.Right : Keys.Left);
					}
					yield return null;
				}
			}
			keys.Clear();
		}

		/// <summary>Somewhere that can be walked to where Z gets this thing, and which way to face. Null: it can't be used.</summary>
		public static (Vector2 at, DarkWalk.Way way)? Beside(DarkMap map, DarkThing thing)
		{
			const float step = 5f;
			var seen = new HashSet<Point>();
			var next = new Queue<Point>();
			Vector2 Spot(Point c) => new(c.X * step, c.Y * step);
			void Add(Point c)
			{
				if (!seen.Contains(c) && !map.Blocked(DarkWorldSystem.Box(Spot(c))))
				{
					seen.Add(c);
					next.Enqueue(c);
				}
			}
			foreach (Vector2 q in map.Quiet())
				for (int x = -3; x <= 3; x++)
					for (int y = -3; y <= 3; y++)
						Add(new Point((int)(q.X / step) + x, (int)(q.Y / step) + y));
			var walk = new DarkWalk(1);
			(Vector2, DarkWalk.Way)? best = null;
			float near = float.MaxValue;
			while (next.TryDequeue(out Point c))
			{
				Vector2 at = Spot(c);
				foreach (DarkWalk.Way way in System.Enum.GetValues<DarkWalk.Way>())
				{
					walk.Facing = way;
					float far = Vector2.Distance(at, thing.Box.Center) - (way == DarkWalk.Way.Up ? 30f : 0f);
					if (far < near && map.Nearest(walk.Reach(at), at) == thing && !map.Rides.Any(r => r.InReach(at)))
						(best, near) = ((at, way), far);
				}
				Add(c + new Point(1, 0));
				Add(c + new Point(-1, 0));
				Add(c + new Point(0, 1));
				Add(c + new Point(0, -1));
			}
			return best;
		}
	}
}
