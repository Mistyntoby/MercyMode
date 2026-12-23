using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>Where a room's floor is, a tile at a time, before it's a <see cref="ChapterMap"/>.</summary>
	public sealed class FloorPlan
	{
		private readonly char[,] at;
		private readonly int width, height;

		public FloorPlan(int width, int height)
		{
			(this.width, this.height, at) = (width, height, new char[width, height]);
			Fill(0, 0, width - 1, height - 1, '#');
		}

		/// <summary>From one corner to the other, both included.</summary>
		public FloorPlan Fill(int x0, int y0, int x1, int y1, char c = '.')
		{
			for (int y = Math.Max(0, y0); y <= Math.Min(height - 1, y1); y++)
				for (int x = Math.Max(0, x0); x <= Math.Min(width - 1, x1); x++)
					at[x, y] = c;
			return this;
		}

		public FloorPlan Put(int x, int y, char c) => Fill(x, y, x, y, c);

		public string[] Rows => Enumerable.Range(0, height).Select(y => string.Concat(Enumerable.Range(0, width).Select(x => at[x, y]))).ToArray();
	}

	/// <summary>What the rooms of The Empty House are made of, whichever of its maps it is.</summary>
	public sealed partial class EmptyHouse
	{
		/// <summary>The colours of a map: its floor, and what light its furniture stands in.</summary>
		private sealed record Look(FlatSkin Skin, Color Tint, bool Rose, Color Light)
		{
			public ChapterMap Room(string name, params string[] rows) => new(name, Skin, rows) { Tint = Tint, Rose = Rose };
		}

		private const string Tiles = "MercyMode/DarkWorld/Tiles/House";
		private static readonly Dictionary<char, string> small = new() { ['B'] = "Barrel", ['b'] = "Seat", ['t'] = "Candles", ['p'] = "Pot" };
		private static readonly Look violet = new(new FlatSkin(Tiles, new Color(140, 132, 190), new Color(112, 103, 163), new Color(92, 84, 140)) { Grain = 1.5f, Wander = 3f, Breathes = true, Dream = (new Color(76, 68, 121), new Color(43, 38, 74)), Props = "House", Letters = small }, Color.White, false, new Color(206, 186, 255));
		private static readonly Look night = new(new DarkSkin(Tiles, new Color(118, 134, 194), new Color(94, 107, 167), new Color(74, 86, 142)) { Grain = 1.5f, Wander = 3f, Breathes = true, Dream = (new Color(50, 60, 104), new Color(28, 34, 66)), Props = "House", Letters = small }, new Color(160, 196, 255), false, new Color(176, 200, 255));
		private static readonly Look rose = new(new FlatSkin(Tiles, new Color(186, 128, 152), new Color(158, 102, 130), new Color(128, 80, 108)) { Grain = 1.5f, Wander = 3f, Breathes = true, Dream = (new Color(112, 68, 94), new Color(66, 40, 62)), Props = "House", Letters = small }, Color.White, true, new Color(255, 206, 224));

		private static RoomPiece Big(string name, int width = 0, int deep = 0) => new("House/" + name, width, deep);

		private static readonly (string art, int wide, int deep, int tall)[] stock =
		{
			("Clock", 33, 12, 72), ("Bed", 42, 34, 63), ("Table", 50, 12, 48), ("Chest", 46, 12, 39), ("Bookcase", 42, 12, 60), ("Statue", 32, 12, 72), ("Dresser", 39, 12, 66),
			("Stove", 45, 12, 75), ("Boxes", 50, 12, 48), ("Door", 40, 10, 66), ("Cupboard", 48, 12, 66), ("Barrel", 33, 12, 39), ("Sofa", 66, 12, 42), ("Coats", 36, 10, 66),
			("Globe", 33, 12, 48), ("Candles", 26, 10, 54),
		};

		/// <summary>What's said about the furniture on the way: each line once, and no picture twice in a room.</summary>
		private sealed class Stock
		{
			private readonly Dictionary<string, Queue<string>> lines;
			private readonly Dice dice;
			private readonly Dictionary<string, int> used = new();

			public Stock(Dice dice, params (string art, string line)[] lines) =>
				(this.dice, this.lines) = (dice, lines.GroupBy(l => l.art).ToDictionary(g => g.Key, g => new Queue<string>(g.Select(l => l.line))));

			/// <summary>
			/// Along every stretch of back wall there is, with gaps between them. Each needs black over it as high as it is and
			/// two rows of floor to walk past in front. <paramref name="against"/>: right up against the wall, with nothing on the floor.
			/// </summary>
			public void Along(ChapterMap m, Dresser things, int most, bool against = false, params string[] not)
			{
				var here = new HashSet<string>(not);
				bool Floor(int x, int y) => m.At(x, y) is '.' or 'r';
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
				int stood = 0;
				bool drifting = false;
				foreach ((int from, int to, int y) in dice.Shuffle(runs).OrderByDescending(q => (q.to - q.from) / 4))
				{
					float x = from * DarkMap.Tile + 4f + dice.Next(8), end = (to + 1) * DarkMap.Tile - 4f;
					while (x < end - 26f && stood < most)
					{
						// (What's been seen least comes first; a piece that doesn't fit makes way for one that does)
						var fits = dice.Shuffle(stock).OrderBy(p => used.GetValueOrDefault(p.art)).Where(p =>
						{
							float mid = x + p.wide / 2f, foot = y * DarkMap.Tile + p.deep - 2f;
							if (here.Contains(p.art) || x + p.wide > end || p.deep > 20 && !(Floor(from, y + 3)) || !things.Free(mid, foot, p.wide + 2f, p.tall))
								return false;
							for (int up = 1; up <= (p.tall - p.deep + 26) / DarkMap.Tile; up++)
								for (int tx = (int)(x / DarkMap.Tile); tx <= (int)((x + p.wide) / DarkMap.Tile); tx++)
									if (y - up < 0 || m.At(tx, y - up) != '#')
										return false;
							return true;
						}).ToList();
						if (fits.Count == 0)
						{
							x += 12f;
							continue;
						}
						(string art, int wide, int deep, int tall) = fits[0];
						float at = x + wide / 2f, bottom = y * DarkMap.Tile + deep - 2f + dice.Next(5);
						string said = lines.TryGetValue(art, out var q) && q.TryDequeue(out string line) ? line : "";
						if (against)
						{
							bottom = y * DarkMap.Tile + 7f + dice.Next(3);
							m.Hang(Big(art, wide, deep), at, bottom);
							if (said != "")
								m.Things.Add(new DarkThing(ThingKind.Look, new RectangleF(at - wide / 2f, y * DarkMap.Tile - 10f, wide, 14f), said));
						}
						else
						{
							// (The first of them that could has forgotten to stay down)
							bool drifts = !drifting && art is not ("Bed" or "Stove" or "Coats" or "Sofa" or "Door");
							m.Stand(drifts ? Adrift(m, art, wide, deep, at, bottom) : Big(art, wide, deep), at, bottom, true, said, "");
							drifting |= drifts;
						}
						things.Take(at, bottom, wide + 4f, tall);
						here.Add(art);
						used[art] = used.GetValueOrDefault(art) + 1;
						stood++;
						x += wide + (dice.Chance(0.35f) ? 12 + dice.Next(18) : 2 + dice.Next(5));
					}
				}
			}
		}

		/// <summary>Something that hangs over where it should stand, and its shadow.</summary>
		private static RoomPiece Adrift(ChapterMap m, string art, int wide, int deep, float x, float bottom)
		{
			m.Pools.Add((px, py) => Math.Pow((px - x) / (wide * 0.48f), 2) + Math.Pow((py - bottom + 2f) / 4f, 2) < 1 ? -0.5f : 0f);
			return Big(art, wide, deep) with { Floats = 1.5f, Lift = 9f };
		}

		/// <summary>What light comes off something on the wall, on the floor under it.</summary>
		private static void Shine(ChapterMap m, string art, float x, float floor)
		{
			if (art == "Window")
				// The moon, in two panes, and it's gone past them a bit
				m.Pools.Add((px, py) =>
				{
					float down = py - floor - 24f, across = px - x - 30f + down * 0.55f + (float)Math.Sin(py * 0.4f) * 0.8f;
					return down is < 0f or > 32f || Math.Abs(across) is > 20f or < 1.6f || Math.Abs(down - 15f) < 1.2f ? 0f : 0.34f;
				});
			else if (art == "Lantern")
				m.Pools.Add((px, py) =>
				{
					float d = (float)Math.Sqrt(Math.Pow((px - x) / 40f, 2) + Math.Pow((py - floor - 26f) / 16f, 2)) + 0.03f * (float)Math.Sin(px * 0.37f + py * 0.2f);
					return d < 0.62f ? 0.26f : d < 1f ? 0.13f : 0f;
				});
		}

		/// <summary>The house as somebody very small would see it, far off in the dark: one to every screen of room, and the sky keeps clear of it.</summary>
		private static void FarOff(ChapterMap m, Dresser things)
		{
			int many = Math.Max(1, (int)Math.Round(m.PixelW / 520f));
			for (int i = 0; i < many; i++)
			{
				float x = m.PixelW * (i + 0.5f) / many, top = Enumerable.Range(0, m.Height).First(y => Enumerable.Range((int)(x / DarkMap.Tile) - 4, 9).Any(tx => m.At(tx, y) != '#')) * DarkMap.Tile;
				float bottom = Math.Max(top + 130f, 236f);
				m.Behind(Big("Far") with { Far = 0.12f }, x, bottom);
				things.Take(x - 133f, bottom, 124f, 264f);
				things.Take(x + 135f, bottom, 144f, 250f);
			}
		}

		/// <summary>The last things to go in: what's on the wall where there's room left, what's behind it all, and the sky.</summary>
		private static void Finish(ChapterMap m, Dresser things, Dice dice, int hangs = 2, int stars = 9)
		{
			var tops = new List<(int x, int y)>();
			for (int y = 4; y < m.Height; y++)
				for (int x = 1; x < m.Width - 1; x++)
					if (m.At(x, y) == '.' && m.At(x - 1, y) == '.' && m.At(x + 1, y) == '.' && m.At(x, y - 1) == '#')
						tops.Add((x, y));
			var art = new Queue<(string art, float wide, float tall)>(dice.Shuffle(new[] { ("Picture", 30f, 35f), ("Shelf", 52f, 36f), ("Window", 69f, 63f), ("Lantern", 18f, 93f) }));
			foreach ((int x, int y) in dice.Shuffle(tops))
			{
				if (hangs == 0 || art.Count == 0)
					break;
				(string name, float wide, float tall) = art.Peek();
				float at = x * DarkMap.Tile + 10f, bottom = y * DarkMap.Tile - 26f - dice.Next(14);
				bool black = bottom - tall > 4f;
				for (int tx = (int)((at - wide / 2f) / DarkMap.Tile); tx <= (int)((at + wide / 2f) / DarkMap.Tile); tx++)
					for (int ty = Math.Max(0, (int)((bottom - tall) / DarkMap.Tile)); ty < y; ty++)
						black &= m.At(tx, ty) == '#';
				if (!black || !things.Free(at, bottom, wide + 10f, tall + 4f))
					continue;
				m.Hang(Big(name), at, bottom);
				Shine(m, name, at, y * DarkMap.Tile);
				things.Take(at, bottom, wide + 10f, tall);
				art.Dequeue();
				hangs--;
			}
			FarOff(m, things);
			things.Strew(d => Big("Star" + d.Next(3)), Math.Min(stars, 6), 17f, 14f);
		}

		/// <summary>Leaves the way free to a way out, and to whoever's standing about.</summary>
		private static Dresser Clear(ChapterMap m, Dice dice, string marks = "")
		{
			var d = new Dresser(m, dice);
			for (int y = 0; y < m.Height; y++)
				for (int x = 0; x < m.Width; x++)
					if (char.IsDigit(m.At(x, y)) || m.At(x, y) == 'G')
						d.Take(x * DarkMap.Tile + 10f, (y + 1) * DarkMap.Tile + 14f, x == 0 || x == m.Width - 1 ? 124f : 36f, 48f);
			foreach (char c in marks)
				d.Take(m.Mark(c).X, m.Mark(c).Y, 40f, 54f);
			return d;
		}

		/// <summary>The last room: a path up to the fountain, and whoever has come to say goodbye.</summary>
		private static ChapterMap Last(DarkRecipe r, Look look, string back, char way, params (char mark, DarkCast who)[] who)
		{
			Dice dice = r.Dice("house/last");
			int out0 = dice.Between(1, 3), out1 = dice.Between(1, 3);
			var p = new FloorPlan(24, 18).Fill(7 - out0, 8, 16 + out1, 11).Fill(8, 7, 15, 12).Fill(10, 12, 13, 13).Fill(11, 13, 12, 17).Fill(11, 17, 12, 17, way);
			p.Fill(9, 8, 14, 8, 'f').Fill(10, 8, 13, 8, 'F').Put(7, 10, 'A').Put(16, 10, 'D').Put(9, 12, 'E');
			ChapterMap m = look.Room("fountain", p.Rows);
			m.Way(way, back);
			foreach ((char mark, DarkCast w) in who)
				m.Put(mark, w);
			Dresser things = Clear(m, dice, "ADE");
			things.Take(240f, 200f, 130f, 200f);
			foreach (int side in new[] { -1, 1 })
			{
				float x = 240f + side * (78f + dice.Next(5));
				m.Stand(Big("Pillar", 26, 10), x, 172f + dice.Next(5), true, "", "");
				things.Take(x, 176f, 30f, 75f);
				if (dice.Chance(0.7f))
				{
					m.Stand(Big("Candles", 26, 10), x + side * 28f, 186f + dice.Next(8), true, "", "");
					things.Take(x + side * 28f, 190f, 30f, 54f);
				}
			}
			Finish(m, things, dice, 0, 14);
			return m;
		}

		// ---------------------------------------------------------------- guests

		private sealed record Thing(string Name, int Item);

		/// <summary>Four of the player's own things, by a name short enough to shout; the house's if there aren't as many.</summary>
		private static List<Thing> Guests(DarkRecipe r)
		{
			var found = new List<Thing>();
			void Add(int item, string name)
			{
				name = name.ToUpperInvariant();
				if (item > 0 && name.Length is > 1 and <= 9 && name.All(char.IsLetter) && found.Count < 4 && found.All(t => t.Name != name))
					found.Add(new(name, item));
			}
			foreach (RoomObject o in r.Dice("house/guests").Shuffle(r.Objects.Where(o => o.Id > 0)))
				Add(o.Id, Lang.GetItemNameValue(o.Id).Split(' ')[^1]);
			foreach ((int item, string name) in new[] { (ItemID.Candle, "Candle"), (ItemID.Bowl, "Bowl"), (ItemID.ClayPot, "Pot"), (ItemID.Keg, "Keg"), (ItemID.Mug, "Mug") }.Select(x => ((int)x.Item1, x.Item2)))
				Add(item, name);
			return found;
		}

		private static Guest Seated(Thing t) => new(t.Name, Costume.OfThing(t.Item));
	}
}
