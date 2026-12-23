using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// Keeps things in a room off each other. Whatever has been put somewhere takes its place; what's hung or strewn about
	/// afterwards finds one that's free. In map pixels.
	/// </summary>
	public sealed class Dresser
	{
		private readonly ChapterMap map;
		private readonly Dice dice;
		private readonly List<RectangleF> taken = new();

		/// <summary>Where the last thing went that was hung.</summary>
		public float Last { get; private set; }

		public Dresser(ChapterMap map, Dice dice) => (this.map, this.dice) = (map, dice);

		/// <summary>Nothing goes here any more, by the middle of its foot.</summary>
		public void Take(float x, float bottom, float wide, float tall) => taken.Add(new RectangleF(x - wide / 2f, bottom - tall, wide, tall));

		public bool Free(float x, float bottom, float wide, float tall) => !taken.Any(t => t.Touches(new RectangleF(x - wide / 2f, bottom - tall, wide, tall)));

		/// <summary>Hangs something as near to a spot as there's room, between two sides. False: nowhere.</summary>
		public bool Hang(RoomPiece art, float wide, float tall, float near, float bottom, float left, float right, string text = "", float textAt = 0f)
		{
			foreach (int off in Enumerable.Range(0, 80).SelectMany(i => new[] { i * 3, -i * 3 }))
			{
				float x = near + off;
				if (x - wide / 2f < left || x + wide / 2f > right || !Free(x, bottom, wide + 4f, tall) || !map.OnWall(x, bottom, wide))
					continue;
				map.HangUp(art, x, bottom, wide);
				Last = x;
				Take(x, bottom, wide + 4f, tall);
				if (text != "")
					map.Things.Add(new DarkThing(ThingKind.Look, new RectangleF(x - 12f, textAt - 6f, 24f, 10f), text));
				return true;
			}
			return false;
		}

		/// <summary>Strews small things about in the black: never near the floor, or each other, or anything there is.</summary>
		public void Strew(Func<Dice, RoomPiece> art, int count, float wide, float apart, float bottom = 0f)
		{
			if (bottom <= 0f)
				bottom = map.PixelH;
			for (int go = 0; go < count * 12 && count > 0; go++)
			{
				float x = 10f + dice.Float() * (map.PixelW - 20f), y = 18f + dice.Float() * (bottom - 26f);
				bool floor = false;
				for (int dx = -1; dx <= 1; dx++)
					for (int dy = -1; dy <= 1; dy++)
						floor |= map.At((int)((x + dx * 16f) / DarkMap.Tile), (int)((y - wide / 2f + dy * 16f) / DarkMap.Tile)) != '#';
				if (floor || !Free(x, y, wide, wide))
					continue;
				map.Behind(art(dice), x, y);
				Take(x, y + apart, wide + apart * 2f, wide + apart * 2f);
				count--;
			}
		}
	}
}
