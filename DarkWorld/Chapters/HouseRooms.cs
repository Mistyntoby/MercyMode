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
		/// <summary>Some rooms' colours: their floor and wall, and what light the furniture stands in.</summary>
		private sealed record Set(FlatSkin Skin, Color Tint, bool Rose);

		/// <summary>The colours of a map: one set for its halls, one for where there's food or water, one for the rooms that matter.</summary>
		private sealed record Look(Color Light, params Set[] Sets)
		{
			public bool Rose => Sets[0].Rose;

			public ChapterMap Room(string name, params string[] rows)
			{
				Set s = Sets[name switch
				{
					"breakfast" or "larder" or "king" or "glass2" or "watch2" => 1,
					"dining" or "counter" or "guard" or "watch3" or "vanity" or "auction" or "glass3" => 2,
					_ => 0,
				}];
				return new(name, s.Skin, rows) { Tint = s.Tint, Rose = s.Rose };
			}
		}

		/// <summary>How many different bedposts there are, and chairs.</summary>
		private const int Posts = 4, Chairs = 7;
		private const string Tiles = "MercyMode/DarkWorld/Tiles/House";
		private static readonly Dictionary<char, string> small = new() { ['B'] = "Barrel", ['b'] = "Seat", ['t'] = "Candles", ['p'] = "Pot" };

		/// <summary>A set from the colour of its floor and of its wall: everything else is a step or two from those.</summary>
		private static Set Dyed(Color floor, Color wall, Color tint, bool rose = false, bool dark = false)
		{
			Color Step(Color c, float times) => new((int)(c.R * times), (int)(c.G * times), (int)(c.B * times));
			var paper = new Wallpaper(wall, Step(wall, 1.2f), Step(wall, 1.5f), Step(wall, 1.95f));
			(Color, Color)? under = (Step(floor, 0.54f), Step(floor, 0.31f));
			Color edge = Step(floor, 0.8f), mark = Step(floor, 0.66f);
			return new(dark
				? new DarkSkin(Tiles, floor, edge, mark) { Grain = 1.5f, Wander = 3f, Breathes = true, Dream = under, Paper = paper, Props = "House", Letters = small }
				: new FlatSkin(Tiles, floor, edge, mark) { Grain = 1.5f, Wander = 3f, Breathes = true, Dream = under, Paper = paper, Props = "House", Letters = small }, tint, rose);
		}

		private static readonly Look violet = new(new Color(206, 186, 255),
			Dyed(new Color(140, 132, 190), new Color(60, 51, 104), Color.White),
			Dyed(new Color(118, 158, 184), new Color(40, 66, 96), new Color(196, 238, 255)),
			Dyed(new Color(180, 130, 164), new Color(90, 50, 86), Color.White, rose: true));
		private static readonly Look night = new(new Color(176, 200, 255),
			Dyed(new Color(118, 134, 194), new Color(41, 52, 98), new Color(160, 196, 255), dark: true),
			Dyed(new Color(106, 154, 176), new Color(34, 64, 86), new Color(156, 222, 236), dark: true),
			Dyed(new Color(142, 126, 192), new Color(60, 46, 100), new Color(206, 184, 255), dark: true));
		private static readonly Look rose = new(new Color(255, 206, 224),
			Dyed(new Color(186, 128, 152), new Color(92, 54, 82), Color.White, rose: true),
			Dyed(new Color(150, 132, 188), new Color(64, 50, 104), Color.White),
			Dyed(new Color(196, 140, 136), new Color(104, 54, 68), new Color(255, 226, 206), rose: true));

		private static RoomPiece Big(string name, int width = 0, int deep = 0) => new("House/" + name, width, deep);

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
			else if (art is "Lantern" or "Sconce")
				m.Pools.Add((px, py) =>
				{
					float d = (float)Math.Sqrt(Math.Pow((px - x) / 40f, 2) + Math.Pow((py - floor - 26f) / 16f, 2)) + 0.03f * (float)Math.Sin(px * 0.37f + py * 0.2f);
					return d < 0.62f ? 0.26f : d < 1f ? 0.13f : 0f;
				});
		}

		/// <summary>A big worn rug, a shade darker than the floor: a border, and a diamond in the middle.</summary>
		private static void Carpet(ChapterMap m, float x, float y, float half, float deep) => m.Pools.Add((px, py) =>
		{
			float ax = Math.Abs(px - x), ay = Math.Abs(py - y), edge = Math.Min(half - ax, deep - ay);
			if (edge < 0f || half - ax + deep - ay < 7f)
				return 0f;
			float shape = ax / half + ay / deep;
			return edge < 3f || edge is > 6f and < 8f || shape is > 0.44f and < 0.52f ? -0.34f : shape < 0.22f ? -0.3f : -0.17f;
		});

		/// <summary>The house as somebody very small would see it, far off in the dark: one to every screen of room, and the sky keeps clear of it.</summary>
		private static void FarOff(ChapterMap m, Dresser things, Dice dice, Deck deck)
		{
			int many = Math.Max(1, (int)Math.Round(m.PixelW / 640f)), side = dice.Chance(0.5f) ? 1 : -1;
			for (int i = 0; i < many; i++, side = -side)
			{
				DeckPiece p = deck.Deal("~");
				if (p == null)
					return;
				// (Off to a side, where there's more black than floor)
				float x = m.PixelW * (i + 0.5f) / many + side * dice.Between(80, 130), top = Enumerable.Range(0, m.Height).First(y => Enumerable.Range((int)(x / DarkMap.Tile) - 4, 9).Any(tx => m.At(tx, y) != '#')) * DarkMap.Tile;
				float bottom = Math.Max(top + 130f, 236f);
				m.Behind(deck.Art(p) with { Width = 0, Far = 0.12f }, x, bottom);
				things.Take(x, bottom, p.Wide, p.Tall);
			}
		}

		/// <summary>The last things to go in: what's on the wall where there's room left, what's behind it all, and the sky.</summary>
		private static void Finish(ChapterMap m, Dresser things, Dice dice, Deck deck, string kinds, int hangs = 2, int stars = 9)
		{
			var tops = new List<(int x, int y)>();
			for (int y = 4; y < m.Height; y++)
				for (int x = 1; x < m.Width - 1; x++)
					if (m.At(x, y) == '.' && m.At(x - 1, y) == '.' && m.At(x + 1, y) == '.' && m.At(x, y - 1) == '#')
						tops.Add((x, y));
			foreach ((int x, int y) in dice.Shuffle(tops))
			{
				if (hangs == 0)
					break;
				float at = x * DarkMap.Tile + 10f, bottom = y * DarkMap.Tile - 20f - dice.Next(9);
				DeckPiece p = deck.Deal(kinds, q =>
				{
					bool black = q.Deep == 0 && bottom - q.Tall > 4f && (q.Tall < 66 || q.Art == "Lantern") && things.Free(at, bottom, q.Wide + 10f, q.Tall + 4f) && m.OnWall(at, bottom, q.Wide);
					for (int tx = (int)((at - q.Wide / 2f) / DarkMap.Tile); black && tx <= (int)((at + q.Wide / 2f) / DarkMap.Tile); tx++)
						for (int ty = Math.Max(0, (int)((bottom - q.Tall) / DarkMap.Tile)); ty < y; ty++)
							black &= m.At(tx, ty) == '#';
					return black;
				});
				if (p == null)
					continue;
				m.HangUp(deck.Art(p), at, bottom, p.Wide);
				Shine(m, p.Art, at, y * DarkMap.Tile);
				things.Take(at, bottom, p.Wide + 10f, p.Tall);
				hangs--;
			}
			FarOff(m, things, dice, deck);
			things.Strew(d => Big("Star" + d.Next(3)), Math.Min(stars, 6), 17f, 14f);
		}

		/// <summary>Something small at the side of something: a different thing every time.</summary>
		private static void Aside(ChapterMap m, Dresser things, Deck deck, float x, float bottom)
		{
			if (deck.Deal("nh", q => q.Deep is > 0 and < 20 && q.Wide <= 36) is not DeckPiece p)
				return;
			m.Stand(deck.Art(p), x, bottom, true, deck.Line(p), "");
			things.Take(x, bottom, p.Across + 4f, p.Tall);
		}

		/// <summary>Leaves the way free to a way out, and to whoever's standing about.</summary>
		private static Dresser Clear(ChapterMap m, Dice dice, string marks = "")
		{
			var d = new Dresser(m, dice);
			for (int y = 0; y < m.Height; y++)
				for (int x = 0; x < m.Width; x++)
					if (char.IsDigit(m.At(x, y)) || m.At(x, y) == 'G')
						d.Take(x * DarkMap.Tile + 10f, (y + 1) * DarkMap.Tile + 14f, x == 0 || x == m.Width - 1 ? 124f : 36f, 48f);
					else if (m.At(x, y) is 'b' or 'B' or 't' or 'p' && m.At(x - 1, y) != m.At(x, y))
						d.Take(x * DarkMap.Tile + 10f, (y + 1) * DarkMap.Tile, 40f, 60f);
			foreach (char c in marks)
				d.Take(m.Mark(c).X, m.Mark(c).Y, 40f, 54f);
			return d;
		}

		/// <summary>The last room: a path up to the fountain, and whoever has come to say goodbye.</summary>
		private static ChapterMap Last(DarkRecipe r, Look look, Deck deck, string back, char way, params (char mark, DarkCast who)[] who)
		{
			Dice dice = r.Dice("house/last");
			int out0 = dice.Between(1, 3), out1 = dice.Between(1, 3);
			var p = new FloorPlan(24, 16).Fill(7 - out0, 8, 16 + out1, 10).Fill(8, 7, 15, 11).Fill(11, 11, 12, 15).Fill(11, 15, 12, 15, way);
			p.Fill(9, 8, 14, 8, 'f').Fill(10, 8, 13, 8, 'F').Put(7, 10, 'A').Put(16, 10, 'D').Put(9, 11, 'E');
			ChapterMap m = look.Room("fountain", p.Rows);
			m.Way(way, back);
			foreach ((char mark, DarkCast w) in who)
				m.Put(mark, w);
			Dresser things = Clear(m, dice, "ADE");
			things.Take(240f, 200f, 130f, 200f);
			string[] posts = Deck.Row(dice, "Pillar", Posts, 2);
			foreach (int side in new[] { -1, 1 })
			{
				float x = 240f + side * (78f + dice.Next(5));
				m.Stand(Big(posts[(side + 1) / 2], 26, 10), x, 172f + dice.Next(5), true, "", "");
				things.Take(x, 176f, 30f, 75f);
				Aside(m, things, deck, x + side * 28f, 186f + dice.Next(8));
			}
			Finish(m, things, dice, deck, "h", 0, 14);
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
