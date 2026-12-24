using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// A chapter's room, a letter to a tile:
	/// '#' wall (its bottom two rows over a floor are its face), '.' floor, 'r' carpet, 'P' where they land,
	/// 'o' pillar, 'B' crate, 'b' and 'p' furniture, 't' light, 'c' chest, 'i' sign, 'S' star,
	/// 'F' and 'f' the fountain's foot, 'G' a gate, '1' to '9' ways out (on the room's edge; they come in at the same number).
	/// Any other capital is a mark: floor, for <see cref="Put"/> to stand someone or something on.
	/// </summary>
	public sealed class ChapterMap : DarkMap
	{
		public readonly string[] Rows;
		public readonly int Width, Height;
		public readonly TileSkin Skin;
		/// <summary>The light its furniture is in: the same pieces make a dark house, or a pink one.</summary>
		public Color Tint = Color.White;
		/// <summary>Its furniture has red where it had blue, and blue where it had red.</summary>
		public bool Rose;
		/// <summary>Light that lies on the floor: how much of it at a map pixel, 0 to 1, or less than nothing for a shadow.</summary>
		public readonly List<Func<int, int, float>> Pools = new();
		public readonly List<DarkCast> Cast = new();
		/// <summary>What the letters for small things are here, if it isn't what the skin says: one after the other, from the top left.</summary>
		public Dictionary<char, string[]> Letters;
		/// <summary>Which pattern its wallpaper has; null: any.</summary>
		public int? Paper;
		private readonly List<(Costume what, Vector2 feet, RectangleF box)> props = new();
		private readonly List<(float x, float bottom, float width)> fountains = new();
		private readonly List<(RoomPiece art, Vector2 feet)> behind = new();
		private readonly List<(RoomPiece art, Vector2 feet, bool lines, RectangleF box)> pieces = new();
		private readonly List<(RoomPiece art, Vector2 feet)> under = new();
		private readonly List<(RoomPiece art, Vector2 feet, float floor)> sketches = new();
		private string gate;
		private char[,] live;

		public ChapterMap(string name, TileSkin skin, params string[] rows)
		{
			Name = name;
			Skin = skin;
			Rows = rows;
			Height = rows.Length;
			Width = rows.Max(r => r.Length);
			PixelW = Width * Tile;
			PixelH = Height * Tile;
			Restore();
			foreach (Point p in All('P'))
				Start = Foot(p);
			for (int y = 0; y < Height; y++)
				for (int x = 0; x < Width; x++)
				{
					int from = x;
					for (; At(x, y) is 'F' or 'f'; x++)
						Things.Add(new DarkThing(ThingKind.Fountain, Square(new Point(x, y))));
					if (x > from)
						fountains.Add(((from + x) * Tile / 2f, (y + 1) * Tile, Math.Max(16f, (x - from) * Tile - 8f)));
				}
		}

		// ---------------------------------------------------------------- what's in it

		public char At(int x, int y) => y < 0 || y >= Height || x < 0 || x >= Rows[y].Length ? '#' : live[x, y];

		private void Restore()
		{
			Version++;
			live = new char[Width, Height];
			for (int y = 0; y < Height; y++)
				for (int x = 0; x < Width; x++)
					live[x, y] = x < Rows[y].Length ? Rows[y][x] : '#';
		}

		/// <summary>Makes a tile something else until the room is walked into again: ice that breaks, a wall that opens.</summary>
		public void Change(int x, int y, char to)
		{
			live[x, y] = to;
			Version++;
		}

		/// <summary>Counts up with every tile that changed.</summary>
		public int Version { get; private set; }

		public override void ComeIn()
		{
			Restore();
			base.ComeIn();
		}

		/// <summary>The middle of the floor of a tile, for feet to stand on.</summary>
		public static Vector2 Middle(Point p) => new(p.X * Tile + Tile / 2f, p.Y * Tile + Tile / 2f + DarkWalk.BoxH / 2f);
		private static RectangleF Square(Point p) => new(p.X * Tile, p.Y * Tile, Tile, Tile);
		private static Vector2 Foot(Point p) => new(p.X * Tile + Tile / 2f, p.Y * Tile + Tile - 2f);

		/// <summary>Every tile with this letter.</summary>
		public List<Point> All(char c)
		{
			var found = new List<Point>();
			for (int y = 0; y < Height; y++)
				for (int x = 0; x < Rows[y].Length; x++)
					if (Rows[y][x] == c)
						found.Add(new Point(x, y));
			return found;
		}

		/// <summary>The feet of whoever stands on a mark.</summary>
		public Vector2 Mark(char c)
		{
			var at = All(c);
			if (at.Count == 0)
				throw new ArgumentException($"{Name} has no '{c}'");
			return Foot(at[0]);
		}

		/// <summary>The way out with this number goes to a room, and lands at the same number in it.</summary>
		public ChapterMap Way(char number, string room)
		{
			var at = All(number);
			if (at.Count == 0)
				throw new ArgumentException($"{Name} has no way {number}");
			Vector2 middle = Vector2.Zero;
			foreach (Point p in at)
			{
				Exits.Add(new DarkExit(Square(p), room, number.ToString()));
				middle += new Vector2(p.X + 0.5f, p.Y + 0.5f) * Tile / at.Count;
			}
			// Into the room is where there's floor
			Point mid = at[at.Count / 2];
			Vector2 inward = -Vector2.UnitY;
			foreach (Point d in new[] { new Point(1, 0), new Point(-1, 0), new Point(0, 1) })
				if (At(mid.X + d.X, mid.Y + d.Y) is '.' or 'r')
					inward = d.ToVector2();
			Arrivals[number.ToString()] = middle + inward * Tile * 1.5f + new Vector2(0f, DarkWalk.BoxH / 2f);
			return this;
		}

		/// <summary>The 'G' tiles let them through once this holds; until then Z says why not.</summary>
		public ChapterMap Gate(string when, string locked)
		{
			gate = when;
			foreach (Point p in All('G'))
				Things.Add(new DarkThing(ThingKind.Look, Square(p), locked) { Gone = when });
			return this;
		}

		/// <summary>Everything with a letter says something when it's looked at.</summary>
		public ChapterMap Say(char c, string text, string more = "")
		{
			foreach (Point p in All(c))
				Things.Add(new DarkThing(c == 'S' ? ThingKind.Star : c == 'i' && more != "" ? ThingKind.Sign : ThingKind.Look, Square(p), text, more));
			return this;
		}

		/// <summary>The 'c' tiles are chests. The key says which ones a character has emptied, for good.</summary>
		public ChapterMap Chests(string key)
		{
			int n = 0;
			foreach (Point p in All('c'))
				Things.Add(new DarkThing(ThingKind.Chest, Square(p), $"{key}/{++n}"));
			return this;
		}

		/// <summary>Someone from the story, on a mark.</summary>
		public ChapterMap Put(char mark, DarkCast who)
		{
			who.Feet = who.Loose ? Mark(mark) : Footing(Mark(mark), 26f, 10f);
			Cast.Add(who);
			// (A little bigger than them: they're solid, and Z has to reach)
			Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(who.Box.X - 1f, who.Box.Y - 6f, who.Box.W + 2f, who.Box.H + 7f)) { Scenes = who.Scenes, Who = who, When = who.When });
			return this;
		}

		/// <summary>A scene that starts when they step on any of these marks.</summary>
		public ChapterMap Step(char mark, DarkCast who, params DarkScene[] scenes)
		{
			foreach (Point p in All(mark))
				Steps.Add((Square(p), scenes, who));
			return this;
		}

		/// <summary>Something to work out.</summary>
		public ChapterMap With(DarkGadget g)
		{
			Add(g);
			return this;
		}

		/// <summary>Something out of the real room, standing on a mark, big. Nothing if the recipe hasn't got one.</summary>
		public ChapterMap Put(char mark, RoomObject what, params DarkScene[] scenes)
		{
			if (what == null || what.Id == 0)
				return this;
			Vector2 feet = Footing(Mark(mark), 26f, 10f);
			var box = new RectangleF(feet.X - 13f, feet.Y - 12f, 26f, 13f);
			props.Add((Costume.OfThing(what.Id), feet, box));
			if (scenes.Length > 0)
				Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(box.X, box.Y - 6f, box.W, box.H + 7f)) { Scenes = scenes });
			return this;
		}

		/// <summary>Something flat, under everyone or up behind the room: a rug, a window. By the middle of its foot, in map pixels.</summary>
		public ChapterMap Hang(RoomPiece art, float x, float bottom, string text = "")
		{
			behind.Add((art, new Vector2(x, bottom)));
			if (text != "")
				Things.Add(new DarkThing(ThingKind.Look, new RectangleF(x - 12f, bottom - 30f, 24f, 14f), text));
			return this;
		}

		private readonly List<(string path, Vector2 at, float wide)> onWall = new();

		/// <summary>The same for what hangs on the wall: the tests make sure there's wall behind all of it.</summary>
		public ChapterMap HangUp(RoomPiece art, float x, float bottom, float wide)
		{
			onWall.Add((art.Path, new Vector2(x, bottom), wide));
			return Hang(art with { Width = 0 }, x, bottom);
		}

		/// <summary>What there is behind the room, out in the black: the floor lies over it.</summary>
		public ChapterMap Behind(RoomPiece art, float x, float bottom)
		{
			under.Add((art, new Vector2(x, bottom)));
			return this;
		}

		/// <summary>A big thing that isn't there: only its lines, on the black, down to where the floor starts.</summary>
		public ChapterMap Sketch(RoomPiece art, float x, float bottom, float floor, string text)
		{
			sketches.Add((art, new Vector2(x, bottom), floor));
			Things.Add(new DarkThing(ThingKind.Look, new RectangleF(x - art.Width / 2f, floor - 4f, art.Width, 14f), text));
			return this;
		}

		/// <summary>
		/// A big piece of furniture, by the middle of its foot, in map pixels. <paramref name="owned"/>: the real room has one;
		/// otherwise there's only the lines of where it would go.
		/// </summary>
		public ChapterMap Stand(RoomPiece art, float x, float bottom, bool owned, string text, string without)
		{
			if (!art.Loose)
			{
				Vector2 to = Footing(new Vector2(x, bottom), art.Width, 36f, at => !pieces.Any(p => p.box.Touches(new RectangleF(at.X - art.Width / 2f, at.Y - art.Deep, art.Width, art.Deep))), art.Foot);
				(x, bottom) = (to.X, to.Y);
			}
			var box = new RectangleF(x - art.Width / 2f, bottom - art.Deep, art.Width, art.Deep);
			pieces.Add((art, new Vector2(x, bottom), !owned, box));
			if ((owned ? text : without) != "")
				Things.Add(new DarkThing(ThingKind.Look, new RectangleF(box.X, box.Y - 2f, box.W, box.H + 4f), owned ? text : without));
			return this;
		}

		// ---------------------------------------------------------------- the floor's edge

		private bool[] ground;
		private readonly Dictionary<(Vector2 feet, float wide, float back, int version), Vector2> footings = new();
		private int groundVersion = -1;

		/// <summary>There's floor to be seen at a map pixel: its edge isn't where the tiles end.</summary>
		private bool Ground(int x, int y)
		{
			if (groundVersion != Version)
				(ground, groundVersion) = (Skin.Ground(this), Version);
			return x >= 0 && y >= 0 && x < PixelW && y < PixelH && ground[y * (int)PixelW + x];
		}

		/// <summary>The SAVE point of an 'S': its light now, itself when it's its turn.</summary>
		internal void DrawSave(int x, int y)
		{
			Vector2 foot = Footing(new Vector2((x + 0.5f) * Tile, (y + 1) * Tile - 4f), 26f, 15f, back: 8f);
			Actors.Add((foot.Y, SaveBottle.InRoom(foot, DarkWorldSystem.Feet, at => Ground((int)at.X, (int)at.Y))));
		}

		/// <summary>All of a foot this wide is on the floor, with three of the player's pixels to spare in front and beside it.</summary>
		/// <param name="back">How far up its foot goes: all that's drawn of it down there, not only the front.</param>
		public bool Holds(Vector2 feet, float wide, float back = 4f)
		{
			int x0 = (int)(feet.X - wide / 2f) - 5, x1 = (int)(feet.X + wide / 2f) + 5, y0 = (int)(feet.Y - back), y1 = (int)feet.Y + 5;
			for (int x = x0; ; x = Math.Min(x + 4, x1))
			{
				if (!Ground(x, y0) || !Ground(x, y1))
					return false;
				if (x == x1)
					return true;
			}
		}

		/// <summary>Something this wide that's hung here has the wall behind it from side to side: not far below there's floor.</summary>
		public bool OnWall(float x, float bottom, float wide) =>
			new[] { x - wide / 2f - 4f, x, x + wide / 2f + 4f }.All(at => Enumerable.Range(0, 20).Any(i => Ground((int)at, (int)bottom + i * 4)));

		/// <summary>The nearest place where something stands with all of its foot on the floor; where it was if that's further than <paramref name="most"/>.</summary>
		public Vector2 Footing(Vector2 feet, float wide, float most, Func<Vector2, bool> free = null, float back = 4f)
		{
			if (wide <= 0f)
				return feet;
			if (footings.TryGetValue((feet, wide, back, Version), out Vector2 best))
				return best;
			best = feet;
			float near = Holds(feet, wide, back) ? 0f : most * most + 1f;
			for (float dy = -most; dy <= most; dy += 2f)
				for (float dx = -most; dx <= most; dx += 2f)
				{
					// (Along the wall rather than away from it)
					float far = dx * dx + dy * dy * 1.5f;
					if (far < near && Holds(feet + new Vector2(dx, dy), wide, back) && (free == null || free(feet + new Vector2(dx, dy))))
						(best, near) = (feet + new Vector2(dx, dy), far);
				}
			return footings[(feet, wide, back, Version)] = best;
		}

		/// <summary>Every picture of a thing in the room, once for each, for the tests (not the stars).</summary>
		internal IEnumerable<string> Pictures() =>
			pieces.Select(p => p.art.Path).Concat(behind.Select(p => p.art.Path)).Concat(under.Select(p => p.art.Path)).Concat(sketches.Select(p => p.art.Path)).Concat(Skin.SmallThings(this)).Where(p => !p.Contains("/Star"));

		/// <summary>What stands next to one just like it, for the tests.</summary>
		internal IEnumerable<string> Twins() =>
			pieces.Where(p => !p.lines).OrderBy(p => p.feet.X).GroupBy(p => (int)Math.Round(p.feet.Y / 24f)).SelectMany(g => g.Zip(g.Skip(1))).Where(q => q.First.art.Path == q.Second.art.Path && q.Second.feet.X - q.First.feet.X < 160f)
				.Select(q => $"{q.First.art.Path} at {q.First.feet.X:0} and {q.Second.feet.X:0},{q.First.feet.Y:0}").Concat(Skin.SmallTwins(this));

		/// <summary>What stands partly off the floor, for the tests.</summary>
		internal IEnumerable<string> OffTheEdge() =>
			pieces.Where(p => !p.art.Loose && !Holds(p.feet, p.art.Width, p.art.Foot)).Select(p => $"{p.art.Path} at {p.feet.X:0},{p.feet.Y:0}")
				.Concat(Cast.Where(c => !c.Loose && !Holds(c.Feet, 26f)).Select(c => $"{c.Kind.Name} at {c.Feet.X:0},{c.Feet.Y:0}"))
				.Concat(onWall.Where(p => !OnWall(p.at.X, p.at.Y, p.wide)).Select(p => $"{p.path} on the wall at {p.at.X:0},{p.at.Y:0}"))
				.Concat(Skin.OffTheEdge(this));

		// ---------------------------------------------------------------- walls

		public bool GateOpen => gate == null || DarkStory.AllOpen || DarkStory.Is(gate);

		private bool Solid(char c) => c is '#' or 'o' or 'B' or 'b' or 'p' or 't' or 'c' or 'i' or 'S' or 'F' or 'f' || c == 'G' && !GateOpen;

		public override bool Blocked(RectangleF r) => Fixed(r) || Gadgets.Any(g => g.Blocks(r));

		/// <summary>In the way of somebody's feet, and not out of a puzzle.</summary>
		public bool Fixed(RectangleF r)
		{
			int x0 = (int)Math.Floor(r.X / Tile), x1 = (int)Math.Floor((r.X + r.W - 0.001f) / Tile);
			int y0 = (int)Math.Floor(r.Y / Tile), y1 = (int)Math.Floor((r.Y + r.H - 0.001f) / Tile);
			for (int y = y0; y <= y1; y++)
				for (int x = x0; x <= x1; x++)
					if (Solid(At(x, y)))
						return true;
			foreach (var p in props)
				if (p.box.Touches(r))
					return true;
			foreach (var p in pieces)
				if (p.box.Touches(r))
					return true;
			foreach (DarkCast c in Cast)
				if (c.Here && c.Box.Touches(r))
					return true;
			return false;
		}

		// ---------------------------------------------------------------- drawing

		public override void Draw(Vector2 cam, Vector2 view, int age)
		{
			foreach ((RoomPiece art, Vector2 feet) in under)
				art.Draw(feet, false, tint: Tint, rose: Rose && art.Far == 0f);
			Skin.Draw(this, cam, view, age);
			foreach ((RoomPiece art, Vector2 feet) in behind)
				art.Draw(feet, false, tint: Tint, rose: Rose);
			foreach ((RoomPiece art, Vector2 feet, float floor) in sketches)
				art.Draw(feet, true, floor, Tint, Rose);
			foreach (DarkGadget g in Gadgets)
				g.Draw(age);
			foreach (var p in pieces)
				Actors.Add((p.feet.Y, () => p.art.Draw(p.feet, p.lines, tint: Tint, rose: Rose)));
			foreach ((float x, float bottom, float w) in fountains)
				TextMap.DrawFountain(x, bottom, w, age);
			foreach (DarkCast c in Cast)
				if (c.Here && !DarkFoes.InBattle(c))
					Actors.Add((c.Feet.Y, () => DrawSheet(c.Kind.Sheet, c.Feet - new Vector2(0f, c.Lift), (c.Riled ? 2 : 0) + age / (c.Walking ? 7 : 18) % 2, c.Facing > 0)));
			foreach (var p in props)
				Actors.Add((p.feet.Y, () => DrawSheet(p.what.Sheet, p.feet, 0, false)));
			DrawActors(float.MinValue, DarkWorldSystem.Feet.Y);
		}

		internal static void DrawSheet(Texture2D t, Vector2 feet, int frame, bool flip)
		{
			if (DrDraw.Traced != null)
			{
				DrDraw.Trace("who", feet.X, feet.Y, frame, flip);
				return;
			}
			var from = new Rectangle(0, frame * (t.Height / 4), t.Width, t.Height / 4);
			DrDraw.Sb.Draw(t, DarkWorldSystem.OnPixels(feet), from, Color.White, 0f, new Vector2(from.Width / 2f, from.Height), DarkFoe.Scale, flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
		}

		private void DrawActors(float from, float to)
		{
			foreach ((float y, Action draw) in Actors.OrderBy(a => a.y))
				if (y > from && y <= to)
					draw();
		}

		public override void DrawOver(Vector2 cam, Vector2 view, Vector2 player, int age)
		{
			DrawActors(player.Y, float.MaxValue);
			Skin.DrawOver(this, player);
			foreach (DarkGadget g in Gadgets)
				g.DrawOver(player, age);
		}
	}

	/// <summary>
	/// A chapter's tiles: one picture, laid out the way tools/art/house_tiles.py says. What isn't in the picture can't be
	/// different from chapter to chapter, so rooms can be drawn before their art is done, with another chapter's.
	/// </summary>
	public class TileSkin
	{
		private const int Cell = DarkMap.Tile, Texel = 2;
		private readonly string path;
		private Asset<Texture2D> sheet;

		public TileSkin(string path) => this.path = path;

		/// <summary>Where there's floor to be seen, a map pixel at a time.</summary>
		public virtual bool[] Ground(ChapterMap m)
		{
			int w = (int)m.PixelW;
			var on = new bool[w * (int)m.PixelH];
			for (int i = 0; i < on.Length; i++)
				on[i] = m.At(i % w / Cell, i / w / Cell) != '#';
			return on;
		}

		/// <summary>What it draws itself that stands partly off the floor.</summary>
		public virtual IEnumerable<string> OffTheEdge(ChapterMap m) => Enumerable.Empty<string>();

		/// <summary>The pictures of the small things it draws for the letters in a room.</summary>
		public virtual IEnumerable<string> SmallThings(ChapterMap m) => Enumerable.Empty<string>();

		/// <summary>Those of them that are next to one just like them.</summary>
		public virtual IEnumerable<string> SmallTwins(ChapterMap m) => Enumerable.Empty<string>();

		private void Put(int cx, int cy, float x, float y, int px = 0, int py = 0, int w = Cell, int h = Cell)
		{
			sheet ??= ModContent.Request<Texture2D>(path, AssetRequestMode.ImmediateLoad);
			DrDraw.Sb.Draw(sheet.Value, new Vector2(x + px, y + py), new Rectangle((cx * Cell + px) * Texel, (cy * Cell + py) * Texel, w * Texel, h * Texel),
				Color.White, 0f, Vector2.Zero, 1f / Texel, SpriteEffects.None, 0f);
		}

		public virtual void Draw(ChapterMap m, Vector2 cam, Vector2 view, int age)
		{
			int x0 = (int)(cam.X / Cell) - 1, x1 = (int)((cam.X + view.X) / Cell) + 1, y0 = (int)(cam.Y / Cell) - 1, y1 = (int)((cam.Y + view.Y) / Cell) + 2;
			for (int y = y0; y <= y1; y++)
				for (int x = x0; x <= x1; x++)
				{
					if (m.At(x, y) == '#')
						Wall(m, x, y);
					else
						Floor(m, x, y);
				}
			// On top of the floor of the row above, which a pillar reaches into
			for (int y = y0; y <= y1; y++)
				for (int x = x0; x <= x1; x++)
				{
					float px = x * Cell, py = y * Cell;
					switch (m.At(x, y))
					{
						case 'B': Put(0, 4, px, py); break;
						case 'b': Put(4, 4, px, py); break;
						case 'p': Put(3, 4, px, py); break;
						case 'i': Put(7, 4, px, py); break;
						case 't': Put(age / 10 % 4, 5, px, py); break;
						case 'c': Put(m.Things.Any(t => t.Kind == ThingKind.Chest && (int)(t.Box.X / Cell) == x && (int)(t.Box.Y / Cell) == y && DarkTalk.IsOpen(t.Text)) ? 6 : 5, 4, px, py); break;
						case 'S': m.DrawSave(x, y); break;
						case 'G' when !m.GateOpen: Put(m.At(x - 1, y) == 'G' && (x - Run(m, x, y)) % 2 == 1 ? 7 : 6, 5, px, py); break;
						case 'o': Pillar(px, py); break;
					}
				}
		}

		/// <summary>The first tile of a gate, so its doors come in pairs.</summary>
		private static int Run(ChapterMap m, int x, int y)
		{
			while (m.At(x - 1, y) == 'G')
				x--;
			return x;
		}

		private void Pillar(float px, float py)
		{
			Put(2, 4, px, py - Cell);
			Put(1, 4, px, py);
		}

		private void Floor(ChapterMap m, int x, int y)
		{
			float px = x * Cell, py = y * Cell;
			int n = x * 7 + y * 13 + x * y * 3;
			if (Rug(m, x, y))
			{
				int i = !Rug(m, x - 1, y) ? 5 : !Rug(m, x + 1, y) ? 7 : 6, j = !Rug(m, x, y - 1) ? 1 : !Rug(m, x, y + 1) ? 3 : 2;
				Put(i, j, px, py);
			}
			else if (m.At(x, y - 1) == '#')
				Put(6 + n % 2, 0, px, py);
			else
				Put(n % 11 == 5 ? 3 + n % 3 : n % 3, 0, px, py);
		}

		/// <summary>Carpet, and whoever's standing on it (at a corner it still has two neighbours).</summary>
		private static bool Rug(ChapterMap m, int x, int y) => m.At(x, y) == 'r'
			|| m.At(x, y) is not ('#' or '.') && new[] { m.At(x - 1, y), m.At(x + 1, y), m.At(x, y - 1), m.At(x, y + 1) }.Count(c => c == 'r') > 1;

		private void Wall(ChapterMap m, int x, int y)
		{
			bool Solid(int a, int b) => m.At(a, b) == '#';
			bool Face(int a, int b) => Solid(a, b) && (!Solid(a, b + 1) || !Solid(a, b + 2));
			bool Room(int a, int b) => !Solid(a, b) || Face(a, b);
			float px = x * Cell, py = y * Cell;
			int n = x * 7 + y * 13 + x * y * 3;
			if (!Solid(x, y + 1))
			{
				Put(Mod(x, 7) == 3 ? 4 : 0, 2, px, py);
				return;
			}
			if (!Solid(x, y + 2))
			{
				Put(Mod(x, 7) == 3 ? 4 : Mod(n, 5) == 2 ? 3 : 0, 1, px, py);
				return;
			}
			Put(4, 3, px, py);
			// A line where the room ends, and its corners
			if (Face(x, y + 1))
				Put(0, 3, px, py, 0, 18, 20, 2);
			if (!Solid(x, y - 1))
				Put(3, 3, px, py, 0, 0, 20, 2);
			if (Room(x - 1, y))
				Put(1, 3, px, py, 0, 0, 2, 20);
			if (Room(x + 1, y))
				Put(2, 3, px, py, 18, 0, 2, 20);
			foreach ((int dx, int dy) in new[] { (-1, -1), (1, -1), (-1, 1), (1, 1) })
				if (Room(x + dx, y + dy) && !Room(x + dx, y) && !Room(x, y + dy))
					Put(dx < 0 ? 1 : 2, 3, px, py, dx < 0 ? 0 : 18, dy < 0 ? 0 : 18, 2, 2);
		}

		private static int Mod(int a, int b) => (a % b + b) % b;

		public virtual void DrawOver(ChapterMap m, Vector2 player)
		{
			int tx = (int)(player.X / Cell), ty = (int)(player.Y / Cell);
			for (int y = ty; y <= ty + 2; y++)
				for (int x = tx - 1; x <= tx + 1; x++)
					if (m.At(x, y) == 'o' && player.Y < y * Cell + 2)
						Pillar(x * Cell, y * Cell);
		}
	}
}
