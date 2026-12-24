using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>A picture of something, as a room can use it. Sizes are in map pixels.</summary>
	/// <param name="Wide">How wide its foot is.</param>
	/// <param name="Deep">How much floor it takes, from its foot up. 0: it hangs on the wall.</param>
	/// <param name="Family">What in the real room it is like: rooms that have one get this one sooner.</param>
	/// <param name="Kinds">The rooms it belongs in, a letter each (the chapter says which); it's never seen in another.</param>
	/// <param name="Line">What it says, if the map has nothing better.</param>
	public sealed record DeckPiece(string Art, int Wide, int Deep, int Tall, ObjectFamily Family, string Kinds, string Line = "")
	{
		/// <summary>How wide the whole picture is, where that's more than its foot: what's next to it stays clear of that.</summary>
		public int Span { get; init; }
		public int Across => Math.Max(Wide, Span);
	}

	/// <summary>
	/// All the furniture a chapter has, dealt out like cards: whatever has stood in one room of a map isn't there for the next.
	/// One deck to a map. The lab fails if a picture turns up in two rooms (<see cref="DarkChapter.Common"/> may).
	/// </summary>
	public sealed class Deck
	{
		private readonly List<DeckPiece> left;
		private readonly DarkRecipe recipe;
		private readonly Dice dice;
		private readonly string folder;
		private readonly Dictionary<string, string> lines;

		/// <param name="folder">Of the pictures, under DarkWorld/Tiles.</param>
		/// <param name="lines">What this map says about them.</param>
		public Deck(DarkRecipe recipe, string folder, IEnumerable<DeckPiece> pieces, params (string art, string line)[] lines)
		{
			(this.recipe, this.folder, dice) = (recipe, folder, recipe.Dice("deck/" + recipe.Map));
			this.lines = lines.ToDictionary(l => l.art, l => l.line);
			left = dice.Shuffle(pieces).OrderByDescending(p => p.Family != ObjectFamily.Other && recipe.Has(p.Family)).ToList();
		}

		/// <summary>These are spoken for: a room later on needs them, or puts them in itself.</summary>
		public Deck Keep(params string[] art)
		{
			left.RemoveAll(p => art.Contains(p.Art));
			return this;
		}

		/// <summary>
		/// The next piece for a room of these kinds, the first kind first; what the real room has comes before what it hasn't.
		/// Null: there's nothing left that would do.
		/// </summary>
		public DeckPiece Deal(string kinds, Func<DeckPiece, bool> fits = null)
		{
			DeckPiece p = kinds.Select(k => left.FirstOrDefault(q => q.Kinds.Contains(k) && (fits == null || fits(q)))).FirstOrDefault(q => q != null);
			left.Remove(p);
			return p;
		}

		/// <summary>
		/// What the next room is about: the one of these kinds there's most left of, and sooner one that the real room has
		/// something of. (The same dice as the deck, so no two maps go through them in the same order.)
		/// </summary>
		public char Theme(string kinds) => dice.Shuffle(kinds).OrderByDescending(k => Math.Min(3, left.Count(p => p.Kinds.Contains(k))) * 2 + (left.Any(p => p.Kinds.Contains(k) && p.Family != ObjectFamily.Other && recipe.Has(p.Family)) ? 1 : 0)).First();

		public string Line(DeckPiece p) => lines.TryGetValue(p.Art, out string line) ? line : p.Line;

		public RoomPiece Art(DeckPiece p) => new(folder + "/" + p.Art, p.Wide, p.Deep);

		/// <summary>
		/// Along every stretch of back wall there is, with gaps between them. Each needs black over it as high as it is and
		/// two rows of floor to walk past in front. <paramref name="against"/>: right up against the wall, with nothing on the floor.
		/// <paramref name="star"/>: the biggest there is goes first and has some light on it, and the rest keeps close, in twos and threes.
		/// </summary>
		public void Along(ChapterMap m, Dresser things, string kinds, int most, bool against = false, bool star = false)
		{
			bool Floor(int x, int y) => m.At(x, y) is '.' or 'r';
			// (The deep ones only where there's floor enough to walk round them, all the way along)
			bool Deeper(float a, float b, int y) => Enumerable.Range((int)(a / DarkMap.Tile), (int)(b / DarkMap.Tile) - (int)(a / DarkMap.Tile) + 1).All(x => Floor(x, y));
			var runs = new List<(int from, int to, int y)>();
			for (int y = 1; y < m.Height - 1; y++)
				for (int x = 0; x < m.Width; x++)
				{
					int from = x;
					while (Floor(x, y) && m.At(x, y - 1) == '#' && Floor(x, y + 1))
						x++;
					if (x - from >= 2)
						runs.Add((from, x - 1, y));
				}
			int stood = 0, room = runs.Sum(q => q.to - q.from + 1);
			bool drifting = false, starred = false;
			foreach ((int from, int to, int y) in dice.Shuffle(runs).OrderByDescending(q => (q.to - q.from) / 4))
			{
				// (Every stretch of it gets its share)
				int share = Math.Min(most, stood + Math.Max(1, (int)Math.Round((float)most * (to - from + 1) / room)));
				float x = from * DarkMap.Tile + 4f + dice.Next(8), end = (to + 1) * DarkMap.Tile - 4f;
				// (Few in a long room: they're spread out over it)
				float spare = Math.Max(0f, end - x - (share - stood) * 52f) / Math.Max(1, share - stood);
				bool again = true;
				int close = 0;
				if (star)
				{
					// (All the room there is goes in front of a group, and behind it)
					int groups = (share - stood + 2) / 3;
					spare = Math.Max(0f, end - x - (share - stood) * 54f) / (groups + 1);
					x += spare * (0.5f + dice.Float() * 0.8f);
				}
				while (stood < share)
				{
					if (x >= end - 26f)
					{
						// (Once more, into what's left between them)
						if (!again)
							break;
						(again, x, spare) = (false, from * DarkMap.Tile + 4f, 0f);
					}
					bool Fits(DeckPiece q)
					{
						float mid = x + q.Across / 2f, foot = y * DarkMap.Tile + q.Deep - 2f;
						if (q.Deep == 0 || x + q.Across > end || q.Deep > 20 && (against || !Deeper(x, x + q.Across, y + 3)) || !things.Free(mid, foot, q.Across + 6f, q.Tall))
							return false;
						for (int up = 1; up <= (q.Tall - q.Deep + 26) / DarkMap.Tile; up++)
							for (int tx = (int)(x / DarkMap.Tile); tx <= (int)((x + q.Across) / DarkMap.Tile); tx++)
								if (y - up < 0 || m.At(tx, y - up) != '#')
									return false;
						return true;
					}
					// (The star: nothing else of its kind is as big)
					int large = star && !starred ? left.Where(q => q.Kinds.Contains(kinds[0]) && Fits(q)).Select(q => q.Wide * q.Tall).DefaultIfEmpty(0).Max() : 0;
					DeckPiece p = Deal(kinds, q => q.Wide * q.Tall >= large && Fits(q));
					if (p == null)
					{
						x += 12f;
						continue;
					}
					float at = x + p.Across / 2f, bottom = y * DarkMap.Tile + p.Deep + 4f + dice.Next(4);
					string said = Line(p);
					if (against)
					{
						bottom = y * DarkMap.Tile + 13f + dice.Next(3);
						m.Hang(Art(p), at, bottom);
						if (said != "")
							m.Things.Add(new DarkThing(ThingKind.Look, new RectangleF(at - p.Wide / 2f, y * DarkMap.Tile - 10f, p.Wide, 14f), said));
					}
					else
					{
						// (The first of them that could has forgotten to stay down)
						bool drifts = !drifting && Light.Contains(p.Art);
						m.Stand(drifts ? Adrift(m, p, at, bottom) : Art(p), at, bottom, true, said, "");
						drifting |= drifts;
					}
					things.Take(at, bottom, p.Across + 4f, p.Tall);
					stood++;
					if (star && !starred)
						m.Pools.Add((px, py) => Math.Pow((px - at) / (p.Wide * 0.5f + 20f), 2) + Math.Pow((py - bottom - 6f) / 20f, 2) < 1 ? 0.2f : 0f);
					starred = true;
					if (star)
						x += p.Across + (++close % 3 == 0 ? spare : 6 + dice.Next(6));
					else
						x += p.Across + Math.Max(dice.Chance(0.35f) ? 12 + dice.Next(18) : 6 + dice.Next(5), spare * (0.5f + dice.Float() * 0.8f));
				}
			}
		}

		/// <summary>
		/// A row of the same kind of thing, in different versions ("Seat", "Seat1", "Seat2"): never one next to itself, and all of
		/// them before any comes back.
		/// </summary>
		public static string[] Row(Dice dice, string art, int versions, int many) => Row(dice, Enumerable.Range(0, versions).Select(i => i == 0 ? art : art + i).ToArray(), many);

		public static string[] Row(Dice dice, string[] arts, int many)
		{
			var row = new List<string>();
			while (row.Count < many)
			{
				List<string> next = dice.Shuffle(arts);
				if (row.Count > 0 && next.Count > 1 && next[0] == row[^1])
					(next[0], next[^1]) = (next[^1], next[0]);
				row.AddRange(next);
			}
			return row.Take(many).ToArray();
		}

		/// <summary>The same for a letter that's all over a room: each of them as far as can be from the last one like it.</summary>
		public static string[] Scatter(Dice dice, ChapterMap m, char c, string[] arts)
		{
			var put = new List<(string art, int x, int y)>();
			for (int y = 0; y < m.Height; y++)
				for (int x = 0; x < m.Width; x++)
					if (m.At(x, y) == c && m.At(x - 1, y) != c)
						put.Add((dice.Shuffle(arts).OrderByDescending(a => put.Where(p => p.art == a).Select(p => Math.Abs(p.x - x) + 2 * Math.Abs(p.y - y)).DefaultIfEmpty(99).Min()).First(), x, y));
			return put.Count > 0 ? put.Select(p => p.art).ToArray() : arts;
		}

		/// <summary>What may float.</summary>
		public HashSet<string> Light { get; init; } = new();

		/// <summary>Something that hangs over where it should stand, and its shadow.</summary>
		public RoomPiece Adrift(ChapterMap m, DeckPiece p, float x, float bottom)
		{
			m.Pools.Add((px, py) => Math.Pow((px - x) / (p.Wide * 0.48f), 2) + Math.Pow((py - bottom + 2f) / 4f, 2) < 1 ? -0.5f : 0f);
			return Art(p) with { Floats = 1.5f, Lift = 9f };
		}
	}
}
