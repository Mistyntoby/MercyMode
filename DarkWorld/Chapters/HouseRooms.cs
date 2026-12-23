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
		private static readonly Look violet = new(new FlatSkin(Tiles, new Color(127, 119, 173), new Color(101, 92, 149), new Color(84, 76, 128)) { Props = "House", Letters = small }, Color.White, false, new Color(206, 186, 255));
		private static readonly Look night = new(new DarkSkin(Tiles, new Color(92, 106, 158), new Color(73, 84, 134), new Color(56, 66, 112)) { Props = "House", Letters = small }, new Color(160, 196, 255), false, new Color(176, 200, 255));
		private static readonly Look rose = new(new FlatSkin(Tiles, new Color(186, 128, 152), new Color(158, 102, 130), new Color(128, 80, 108)) { Props = "House", Letters = small }, Color.White, true, new Color(255, 206, 224));

		private static RoomPiece Big(string name, int width = 0, int deep = 0) => new("House/" + name, width, deep);

		private static readonly (string art, int wide, int deep, int tall)[] stock =
		{
			("Clock", 42, 14, 110), ("Bed", 52, 44, 86), ("Table", 62, 14, 62), ("Chest", 58, 14, 58), ("Bookcase", 52, 14, 84), ("Statue", 38, 14, 100), ("Dresser", 50, 14, 88),
			("Stove", 54, 14, 122), ("Boxes", 54, 14, 80), ("Door", 50, 12, 92), ("Cupboard", 60, 14, 94), ("Barrel", 40, 14, 50), ("Sofa", 84, 14, 50), ("Coats", 38, 12, 88),
			("Globe", 40, 14, 58), ("Candles", 36, 12, 66),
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
				foreach ((int from, int to, int y) in dice.Shuffle(runs).OrderByDescending(q => (q.to - q.from) / 4))
				{
					float x = from * DarkMap.Tile + 4f + dice.Next(8), end = (to + 1) * DarkMap.Tile - 4f;
					while (x < end - 36f && stood < most)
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
							bottom = y * DarkMap.Tile - 1f - dice.Next(3);
							m.Hang(Big(art, wide, deep), at, bottom);
							if (said != "")
								m.Things.Add(new DarkThing(ThingKind.Look, new RectangleF(at - wide / 2f, y * DarkMap.Tile - 10f, wide, 14f), said));
						}
						else
							m.Stand(Big(art, wide, deep), at, bottom, true, said, "");
						things.Take(at, bottom, wide + 4f, tall);
						here.Add(art);
						used[art] = used.GetValueOrDefault(art) + 1;
						stood++;
						x += wide + (dice.Chance(0.35f) ? 14 + dice.Next(26) : 2 + dice.Next(5));
					}
				}
			}
		}

		/// <summary>The last things to go in: what's on the wall where there's room left, bricks behind, and the sky.</summary>
		private static void Finish(ChapterMap m, Dresser things, Dice dice, int hangs = 2, int stars = 9)
		{
			var tops = new List<(int x, int y)>();
			for (int y = 4; y < m.Height; y++)
				for (int x = 1; x < m.Width - 1; x++)
					if (m.At(x, y) == '.' && m.At(x - 1, y) == '.' && m.At(x + 1, y) == '.' && m.At(x, y - 1) == '#')
						tops.Add((x, y));
			var art = new Queue<(string art, float wide, float tall)>(dice.Shuffle(new[] { ("Picture", 40f, 46f), ("Shelf", 64f, 48f), ("Window", 78f, 72f), ("Lantern", 22f, 96f) }));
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
				things.Take(at, bottom, wide + 10f, tall);
				art.Dequeue();
				hangs--;
			}
			for (int i = 0; i < 40; i++)
			{
				float x = dice.Between(40, (int)m.PixelW - 40), y = dice.Between(100, (int)m.PixelH - 4);
				string side = m.At((int)(x / DarkMap.Tile) - 2, (int)(y / DarkMap.Tile) - 2) == '#' ? "BoardsLeft" : "BoardsRight";
				bool near = false, clear = things.Free(x, y, 70f, 100f);
				for (int dx = -2; dx <= 2; dx++)
					near |= m.At((int)(x / DarkMap.Tile) + dx, (int)(y / DarkMap.Tile) - 2) == '.';
				if (!near || !clear)
					continue;
				m.Behind(Big(side), x, y);
				things.Take(x, y, 90f, 120f);
				if (i > 24)
					break;
			}
			things.Strew(d => Big((d.Chance(0.45f) ? "Star" : "Spark") + d.Next(3)), stars, 17f, 9f);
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
				d.Take(m.Mark(c).X, m.Mark(c).Y, 46f, 58f);
			return d;
		}

		/// <summary>The last room: a path up to the fountain, and whoever has come to say goodbye.</summary>
		private static ChapterMap Last(DarkRecipe r, Look look, string back, char way, params (char mark, DarkCast who)[] who)
		{
			Dice dice = r.Dice("house/last");
			int out0 = dice.Between(1, 3), out1 = dice.Between(1, 3);
			var p = new FloorPlan(24, 21).Fill(7 - out0, 8, 16 + out1, 13).Fill(8, 7, 15, 14).Fill(10, 14, 13, 16).Fill(11, 15, 12, 20).Fill(11, 20, 12, 20, way);
			p.Fill(9, 8, 14, 8, 'f').Fill(10, 8, 13, 8, 'F').Put(7, 11, 'A').Put(16, 11, 'D').Put(8, 13, 'E');
			ChapterMap m = look.Room("fountain", p.Rows);
			m.Way(way, back);
			foreach ((char mark, DarkCast w) in who)
				m.Put(mark, w);
			Dresser things = Clear(m, dice, "ADE");
			things.Take(240f, 200f, 130f, 200f);
			foreach (int side in new[] { -1, 1 })
			{
				float x = 240f + side * (84f + dice.Next(5));
				m.Stand(Big("Pillar", 28, 12), x, 172f + dice.Next(5), true, "", "");
				things.Take(x, 176f, 34f, 92f);
				if (dice.Chance(0.7f))
				{
					m.Stand(Big("Candles", 36, 12), x + side * 34f, 186f + dice.Next(8), true, "", "");
					things.Take(x + side * 34f, 190f, 40f, 66f);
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
