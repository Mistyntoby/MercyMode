using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace MercyMode.DarkWorld
{
	public enum ThingKind { Look, Star, Fountain }

	/// <summary>Something to press Z at.</summary>
	public sealed record DarkThing(ThingKind Kind, RectangleF Box, string Text = "");

	/// <summary>A way into another room: touching the box leads to the room's arrival spot of the same key.</summary>
	public sealed record DarkExit(RectangleF Box, string Room, string Arrival);

	/// <summary>
	/// One room of a Dark World. Everything is in map pixels: the screen shows 240 of them top to bottom, a tile is 20.
	/// </summary>
	public abstract class DarkMap
	{
		public const int Tile = 20;

		public string Name = "";
		/// <summary>Size in map pixels.</summary>
		public float PixelW, PixelH;
		/// <summary>Where the feet land on falling in.</summary>
		public Vector2 Start;
		public readonly List<DarkThing> Things = new();
		public readonly List<DarkExit> Exits = new();
		/// <summary>Where the feet are after coming in through an exit, by its key.</summary>
		public readonly Dictionary<string, Vector2> Arrivals = new();

		public abstract bool Blocked(RectangleF r);
		public abstract void Draw(Vector2 cam, Vector2 view, int age);
		/// <summary>What's in front of the player.</summary>
		public abstract void DrawOver(Vector2 cam, Vector2 view, Vector2 player, int age);

		/// <summary>The thing inside a rectangle that's closest to a point, or null.</summary>
		public DarkThing Nearest(RectangleF r, Vector2 to) =>
			Things.Where(t => t.Box.Touches(r)).OrderBy(t => Vector2.DistanceSquared(t.Box.Center, to)).FirstOrDefault();

		public DarkExit ExitAt(RectangleF feet) => Exits.FirstOrDefault(e => e.Box.Touches(feet));
	}

	/// <summary>The rooms of one Dark World.</summary>
	public sealed class DarkPlace
	{
		public readonly Dictionary<string, DarkMap> Rooms = new();
		public readonly string First;

		public DarkPlace(string first, IEnumerable<DarkMap> rooms)
		{
			First = first;
			foreach (DarkMap m in rooms)
				Rooms[m.Name] = m;
		}

		/// <summary>What's wrong with how the rooms fit together: exits to nowhere, spots inside walls. Empty when it's fine.</summary>
		public List<string> Problems()
		{
			var wrong = new List<string>();
			if (!Rooms.TryGetValue(First, out DarkMap first))
				return new List<string> { $"the first room, {First}, isn't there" };
			if (first.Blocked(DarkWorldSystem.Box(first.Start)))
				wrong.Add($"{First}: the start is inside a wall");
			foreach (DarkMap m in Rooms.Values)
			{
				foreach (DarkExit e in m.Exits)
					if (!Rooms.TryGetValue(e.Room, out DarkMap to))
						wrong.Add($"{m.Name}: an exit goes to {e.Room}, which isn't there");
					else if (!to.Arrivals.TryGetValue(e.Arrival, out Vector2 at))
						wrong.Add($"{m.Name}: an exit goes to {e.Room} at {e.Arrival}, which isn't there");
					else if (to.Blocked(DarkWorldSystem.Box(at)))
						wrong.Add($"{e.Room}: arriving at {e.Arrival} is inside a wall");
					else if (to.ExitAt(DarkWorldSystem.Box(at)) != null)
						wrong.Add($"{e.Room}: arriving at {e.Arrival} touches an exit");
			}
			return wrong;
		}
	}
}
