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
	/// A room the way Deltarune draws a small one: a plain floor of one colour, and nothing but black round it. What makes it
	/// a room is the big things in it (<see cref="ChapterMap.Stand"/>, <see cref="ChapterMap.Hang"/>).
	/// The map's tiles only say roughly where the floor is: its edge is one bending line through them, a map pixel to a step.
	/// </summary>
	public class FlatSkin : TileSkin
	{
		private const int T = DarkMap.Tile;
		private readonly Color floor, mark, rim;

		/// <summary>The light on its floor swells and fades, a few steps up and down in six seconds.</summary>
		public bool Breathes { get; init; }
		private const int Breaths = 5;

		private Texture2D[] drawn;
		private ChapterMap of;
		private int version;

		/// <summary>How far a corner is rounded off, and how far the edge wanders, in map pixels.</summary>
		public int Round { get; init; } = 17;
		public float Wander { get; init; } = 2.5f;
		/// <summary>Map pixels to a pixel of the floor: 1.5 is the player's own size.</summary>
		public float Grain { get; init; } = 1f;
		/// <summary>The floor hangs in the dark: it has an underside, in these two tones.</summary>
		public (Color near, Color far)? Dream { get; init; }
		/// <summary>The floor's own outline, by map pixel, when it isn't its tiles with the corners off.</summary>
		public Func<int, int, bool> Outline { get; init; }
		/// <summary>What the underside is at so many of its pixels down, by where it is across, instead of the two tones; null where it ends.</summary>
		public Func<int, int, Color?> Edge { get; init; }

		/// <param name="mark">The odd scratch in the floor.</param>
		/// <param name="rim">Between the floor and the black, where the edge bends.</param>
		public FlatSkin(string path, Color floor, Color mark, Color rim) : base(path) => (this.floor, this.mark, this.rim) = (floor, mark, rim);

		public override void Draw(ChapterMap m, Vector2 cam, Vector2 view, int age)
		{
			if (DrDraw.Traced != null)
			{
				var (px, w, h) = Coarse(m, Paint(m), 1f);
				DrDraw.Trace("floor", Grain, w, h, Convert.ToBase64String(px.Select(Shaded).SelectMany(c => new[] { c.R, c.G, c.B, c.A }).ToArray()));
				if (Props != null)
					Small(m, age);
				return;
			}
			if (drawn == null || of != m || version != m.Version || drawn[0].IsDisposed)
			{
				foreach (Texture2D t in drawn ?? Array.Empty<Texture2D>())
					t.Dispose();
				Color[] fine = Paint(m);
				drawn = new Texture2D[Breathes ? Breaths : 1];
				for (int i = 0; i < drawn.Length; i++)
				{
					var (px, w, h) = Coarse(m, fine, Breathes ? 0.45f + 0.75f * i / (Breaths - 1) : 1f);
					drawn[i] = new Texture2D(Main.graphics.GraphicsDevice, w, h);
					drawn[i].SetData(px);
				}
				(of, version) = (m, m.Version);
			}
			double breath = 0.5 + 0.5 * Math.Sin(age / 60.0 * Math.PI * 2 / 6);
			DrDraw.Sb.Draw(drawn[(int)Math.Round(breath * (drawn.Length - 1))], Vector2.Zero, null, Color.White, 0f, Vector2.Zero, Grain, SpriteEffects.None, 0f);
			Shade();
			if (Props != null)
				Small(m, age);
		}

		/// <summary>Over the floor and the wall, and under everything that's in the room.</summary>
		protected virtual void Shade() { }
		protected virtual Color Shaded(Color c) => c;

		/// <summary>
		/// A folder in DarkWorld/Tiles with pictures for the letters that aren't floor: Gate (as wide as two tiles, for the
		/// 'G's), SmallChest and SmallChestOpen ('c'). Without one a flat room only has a star.
		/// </summary>
		public string Props { get; init; }
		/// <summary>Pictures in there for other solid letters. A row of the same letter is one of them, over the middle of it.</summary>
		public Dictionary<char, string> Letters { get; init; } = new();

		/// <summary>A wall behind the floor. Null: only the black.</summary>
		public Wallpaper Paper { get; init; }

		/// <summary>The small things in a room, by their first tile. (A row has different ones of a kind in it.)</summary>
		private List<(int x, int y, string art)> Little(ChapterMap m)
		{
			var found = new List<(int, int, string)>();
			var so = new Dictionary<char, int>();
			for (int y = 0; Props != null && y < m.Height; y++)
				for (int x = 0; x < m.Width; x++)
				{
					char c = m.At(x, y);
					if (m.At(x - 1, y) == c)
						continue;
					string art = null;
					if (m.Letters != null && m.Letters.TryGetValue(c, out string[] row))
					{
						int i = so.GetValueOrDefault(c);
						(art, so[c]) = (row[i % row.Length], i + 1);
					}
					else
						Letters.TryGetValue(c, out art);
					if (art != null)
						found.Add((x, y, art));
				}
			return found;
		}

		public override IEnumerable<string> SmallThings(ChapterMap m) => Little(m).Select(l => Props + "/" + l.art);

		public override IEnumerable<string> SmallTwins(ChapterMap m)
		{
			var little = Little(m).ToList();
			return from a in little from b in little
				where a.art == b.art && (a.y == b.y && b.x > a.x && b.x - a.x < 6 || b.y > a.y && b.y - a.y < 3 && Math.Abs(b.x - a.x) < 4)
				select $"{a.art} at {a.x},{a.y} and {b.x},{b.y}";
		}

		private readonly Dictionary<string, RoomPiece> props = new();

		private void Prop(ChapterMap m, string name, float x, float bottom)
		{
			if (!props.TryGetValue(name, out RoomPiece p))
				p = props[name] = new RoomPiece(Props + "/" + name, 0, name is "Gate" or "SmallChest" or "SmallChestOpen" ? 0 : 1);
			// (Its tile can be at the edge, and it's wider than that)
			Vector2 at = name == "Gate" ? new Vector2(x, bottom) : m.Footing(new Vector2(x, bottom), SmallWide, SmallMove, back: SmallBack);
			m.Actors.Add((at.Y - 2f, () => p.Draw(at, false, tint: m.Tint, rose: m.Rose)));
		}

		// (Further than this from its tile and it isn't where it's in the way any more)
		private const float SmallWide = 26f, SmallMove = 15f, SmallBack = 10f;

		/// <summary>The small things that can't be got onto the floor, for the tests.</summary>
		public override IEnumerable<string> OffTheEdge(ChapterMap m)
		{
			var little = Little(m);
			for (int y = 0; Props != null && y < m.Height; y++)
				for (int x = 0; x < m.Width; x++)
				{
					char c = m.At(x, y);
					string art = c == 'c' ? "chest" : little.FirstOrDefault(l => l.x == x && l.y == y).art;
					if (art == null || m.At(x + 1, y) == c)
						continue;
					var at = new Vector2(x * T + T / 2f, (y + 1) * T - (c == 'c' ? 2f : 3f));
					if (!m.Holds(m.Footing(at, SmallWide, SmallMove, back: SmallBack), SmallWide, SmallBack))
						yield return $"the {art} at {x},{y}";
				}
		}

		private void Small(ChapterMap m, int age)
		{
			foreach ((int x, int y, string art) in Little(m))
				Prop(m, art, (x + (m.At(x + 1, y) == m.At(x, y) ? 1f : 0.5f)) * T, (y + 1) * T - 3f);
			for (int y = 0; y < m.Height; y++)
				for (int x = 0; x < m.Width; x++)
				{
					float px = x * T, py = (y + 1) * T;
					char c = m.At(x, y);
					int run = 1;
					while (c != '.' && c != '#' && m.At(x + run, y) == c)
						run++;
					switch (c)
					{
						case 'S': m.DrawSave(x, y); break;
						case 'c':
							bool open = m.Things.Any(t => t.Kind == ThingKind.Chest && (int)(t.Box.X / T) == x && (int)(t.Box.Y / T) == y && DarkTalk.IsOpen(t.Text));
							Prop(m, open ? "SmallChestOpen" : "SmallChest", px + T / 2f, py - 2f);
							break;
						case 'G' when !m.GateOpen && m.At(x - 1, y) != 'G' && m.At(x, y + 1) != 'G': Prop(m, "Gate", px + run * T / 2f, py); break;
					}
				}
		}

		/// <summary>The floor in its own pixels, with what light lies on it and what hangs under it.</summary>
		private (Color[] px, int w, int h) Coarse(ChapterMap m, Color[] fine, float light)
		{
			int fw = m.Width * T, fh = m.Height * T, w = (int)Math.Ceiling(fw / Grain), h = (int)Math.Ceiling(fh / Grain);
			var px = new Color[w * h];
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
				{
					int mx = Math.Min(fw - 1, (int)((x + 0.5f) * Grain)), my = Math.Min(fh - 1, (int)((y + 0.5f) * Grain));
					Color c = fine[my * fw + mx];
					if (c == floor || c == mark)
					{
						float[] all = m.Pools.Select(p => p(mx, my)).Append(0f).ToArray();
						float lit = all.Max() * light;
						if (all.Min() < 0f)
							c = Color.Lerp(floor, new Color(43, 38, 74), -all.Min());
						else if (lit > 0f)
							c = Color.Lerp(c, new Color(214, 204, 250), lit);
					}
					px[y * w + x] = c;
				}
			if (Dream is not (Color near, Color far))
				return (px, w, h);
			var over = (Color[])px.Clone();
			for (int x = 0; x < w; x++)
				for (int y = 1; y < h; y++)
					if (px[(y - 1) * w + x].A > 0 && px[y * w + x].A == 0)
					{
						if (Edge != null)
						{
							for (int i = 0; y + i < h && px[(y + i) * w + x].A == 0 && Edge(x, i) is Color c; i++)
								over[(y + i) * w + x] = c;
							continue;
						}
						int deep = (int)Math.Round((5.5 + Math.Sin(x * 0.05 * Grain) * 1.2) * 1.5 / Grain), first = (int)Math.Round(3 * 1.5 / Grain);
						for (int i = 0; i < deep && y + i < h; i++)
							over[(y + i) * w + x] = i < first ? near : far;
					}
			if (Paper is Wallpaper paper)
				paper.Hang(m, px, over, w, h, Grain);
			return (over, w, h);
		}

		public override bool[] Ground(ChapterMap m) => Shape(m).Select(v => v > 0.5f).ToArray();

		/// <summary>How much of a floor there is at each map pixel: from a half on, it's floor.</summary>
		private float[] Shape(ChapterMap m)
		{
			int w = m.Width * T, h = m.Height * T;
			var on = new float[w * h];
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
				{
					// (Slow waves of different lengths, so no two stretches of an edge are the same)
					float dx = Wander * ((float)Math.Sin(y * 0.047f + 1.3f) + 0.6f * (float)Math.Sin(y * 0.113f + x * 0.021f)), dy = Wander * 0.6f * (float)Math.Sin(x * 0.041f + 0.7f);
					int tx = (int)Math.Floor((x + dx) / T), ty = Math.Clamp((int)Math.Floor((y + dy) / T), 0, m.Height - 1);
					on[y * w + x] = (Outline?.Invoke(x, y) ?? Floor(m.At(tx, ty))) ? 1f : 0f;
				}
			return Outline != null ? on : Soften(Soften(on, w, h), w, h);
		}

		/// <summary>The whole floor, a pixel to a map pixel.</summary>
		private Color[] Paint(ChapterMap m)
		{
			int w = m.Width * T, h = m.Height * T;
			float[] on = Shape(m);
			var paint = new Color[w * h];
			bool On(int x, int y) => on[Math.Clamp(y, 0, h - 1) * w + Math.Clamp(x, 0, w - 1)] > 0.5f;
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
				{
					if (On(x, y))
						paint[y * w + x] = Texel(m, x, y);
					// The pixel in the crook of a step
					else if ((On(x - 1, y) || On(x + 1, y)) && (On(x, y - 1) || On(x, y + 1)))
						paint[y * w + x] = rim;
				}
			for (int ty = 0; ty < m.Height; ty++)
				for (int tx = 0; tx < m.Width; tx++)
				{
					// (Scrambled well: anything regular in here shows as a grid)
					uint n = (uint)(tx * 73856093 ^ ty * 19349663 ^ m.Name.Length * 83492791);
					n = (n ^ n >> 13) * 1274126177u;
					n ^= n >> 16;
					int px = tx * T + (int)(n >> 3) % 17, py = ty * T + (int)(n >> 9) % 19;
					if (n % 8 != 3)
						continue;
					for (int i = 0; i < 3 + (int)(n >> 15) % 5; i++)
						if (On(px + i - 3, py) && On(px + i + 3, py) && px + i < w && py < h)
							paint[(py + (i > 4 ? 1 : 0)) * w + px + i] = mark;
				}
			return paint;
		}

		private static bool Floor(char c) => c != '#';

		/// <summary>The floor's own colour at a map pixel; a skin with a pattern changes it.</summary>
		protected virtual Color Texel(ChapterMap m, int x, int y) => floor;

		private float[] Soften(float[] a, int w, int h)
		{
			var across = new float[a.Length];
			var down = new float[a.Length];
			int r = Round / 2;
			for (int y = 0; y < h; y++)
			{
				float sum = 0f;
				for (int i = -r - 1; i < r; i++)
					sum += a[y * w + Math.Clamp(i, 0, w - 1)];
				for (int x = 0; x < w; x++)
				{
					sum += a[y * w + Math.Min(x + r, w - 1)] - a[y * w + Math.Max(x - r - 1, 0)];
					across[y * w + x] = sum / (r * 2 + 1);
				}
			}
			for (int x = 0; x < w; x++)
			{
				float sum = 0f;
				for (int i = -r - 1; i < r; i++)
					sum += across[Math.Clamp(i, 0, h - 1) * w + x];
				for (int y = 0; y < h; y++)
				{
					sum += across[Math.Min(y + r, h - 1) * w + x] - across[Math.Max(y - r - 1, 0) * w + x];
					down[y * w + x] = sum / (r * 2 + 1);
				}
			}
			return down;
		}
	}

	/// <summary>
	/// The wall at the back of a room, in the player's own pixels: as high as somebody and a half, torn off along the top, a
	/// board along its foot, and a pattern that's another one in every room.
	/// </summary>
	public sealed record Wallpaper(Color Wall, Color Pattern, Color Board, Color Shine)
	{
		private const int Patterns = 6;

		internal void Hang(ChapterMap m, Color[] floor, Color[] over, int w, int h, float grain)
		{
			// (By the room's name, so that rooms next to each other don't match)
			var ups = new int[w * h];
			int kind = (m.Paper ?? m.Name.Sum(c => c)) % Patterns, shift = m.Name.Length * 7;
			for (int x = 0; x < w; x++)
			{
				float mx = x * grain + shift * 9f;
				// (Torn: slow waves, and a notch here and there)
				int tall = (int)Math.Round((93f + 5f * Math.Sin(mx * 0.031f) + 5f * Math.Sin(mx * 0.083f + 1f) - ((int)(mx / 11f) * 7 % 5 == 0 ? 4f : 0f)) / grain), foot = -1;
				for (int y = h - 1; y >= 0; y--)
				{
					if (floor[y * w + x].A > 0)
						foot = y;
					int up = foot - y;
					if (foot < 0 || up <= 0 || up > tall || over[y * w + x].A > 0)
						continue;
					ups[y * w + x] = up;
					// (A way out at the back of a room goes through the wall: a dark arch)
					float side = Doorway(m, x * grain, y * grain, foot * grain);
					if (side < 1f && up > 1)
					{
						over[y * w + x] = side < 0.8f ? new Color(18, 12, 34) : Shine;
						continue;
					}
					over[y * w + x] = up == tall ? Shine : up is 1 or 6 ? Board : up == 5 ? Shine : up < 5 ? Board : Print(kind, x + shift, up) ? Pattern : Wall;
				}
			}
			Openings(floor, over, ups, w, h, grain);
		}

		/// <summary>Where a path goes up through the wall there's an opening: it has sides, and it's darker the further in.</summary>
		private void Openings(Color[] floor, Color[] over, int[] ups, int w, int h, float grain)
		{
			int widest = (int)(66f / grain), side = (int)Math.Round(4.5f / grain);
			for (int y = 0; y < h; y++)
				for (int x = 1; x < w; x++)
				{
					if (ups[y * w + x] > 0 || ups[y * w + x - 1] == 0)
						continue;
					int to = x;
					while (to < w && ups[y * w + to] == 0)
						to++;
					// (Between two real pieces of wall, not where an edge bends; and with floor in it)
					int left = x - 7 < 0 ? 0 : ups[y * w + x - 7], right = to + 6 >= w ? 0 : ups[y * w + to + 6];
					if (left > 4 && right > 4 && to - x <= widest && floor[y * w + (x + to) / 2].A > 0)
					{
						float dark = Math.Min(1f, Math.Max(left, right) * grain / 46f);
						for (int i = x; i < to; i++)
							over[y * w + i] = i - x < side || to - 1 - i < side ? Color.Lerp(Wall, new Color(18, 12, 34), 0.6f) : Color.Lerp(over[y * w + i], new Color(18, 12, 34), 0.25f + 0.55f * dark);
						over[y * w + x - 1] = over[y * w + to] = Shine;
					}
					x = to;
				}
		}

		/// <summary>How far this is from the middle of a doorway, 1 being its edge; more than that if there's none.</summary>
		private static float Doorway(ChapterMap m, float x, float y, float foot)
		{
			const int T = DarkMap.Tile;
			int ty = (int)((foot + 5f) / T), from = (int)(x / T), to = from;
			if (ty < 1 || !char.IsDigit(m.At(from, ty)))
				return 2f;
			while (char.IsDigit(m.At(from - 1, ty)))
				from--;
			while (char.IsDigit(m.At(to + 1, ty)))
				to++;
			// (One tile of it: that way out is at the side)
			if (to == from)
				return 2f;
			float half = (to - from + 1) * T / 2f - 1f, up = foot - y, across = Math.Abs(x - (from + to + 1) * T / 2f) / half;
			return up < 38f ? across : (float)Math.Sqrt(across * across + Math.Pow((up - 38f) / 24f, 2));
		}

		private static bool Print(int kind, int x, int up)
		{
			int row = up / 12, a = (x + row % 2 * 8) % 16 - 8, b = up % 12 - 6;
			return kind switch
			{
				// Stripes, one thick and one thin
				0 => x % 14 < 5 || x % 14 == 9,
				// Diamonds
				1 => Math.Abs(a) + Math.Abs(b) is 3 or 0,
				// Panels
				2 => x % 26 is 3 or 22 && up is > 10 and < 44 || x % 26 is >= 3 and <= 22 && up is 10 or 44,
				// Moons
				3 => a * a + b * b <= 9 && (a - 2) * (a - 2) + (b - 1) * (b - 1) > 6,
				// Tiles, like a kitchen's
				4 => x % 11 == 0 || up % 11 == 0,
				// A spring of something, over and over
				_ => a == 0 && b is > -4 and < 4 || Math.Abs(a) == b && b is > 0 and < 4,
			};
		}
	}

	/// <summary>
	/// A room with the lights out: its floor and wall are dim, but for one pool of light round the player. What stands in it isn't
	/// touched by that, so nothing's cut in two by its edge: the map's tint is what makes the furniture dimmer.
	/// </summary>
	public sealed class DarkSkin : FlatSkin
	{
		private const int R = 78;
		private const float Dim = 0.26f;
		private static Texture2D hole;

		public DarkSkin(string path, Color floor, Color mark, Color rim) : base(path, floor, mark, rim) { }

		protected override void Shade()
		{
			if (hole == null || hole.IsDisposed)
			{
				// A circle that isn't quite one
				hole = new Texture2D(Main.graphics.GraphicsDevice, R * 2, R * 2);
				var px = new Color[R * 2 * R * 2];
				for (int y = 0; y < R * 2; y++)
					for (int x = 0; x < R * 2; x++)
					{
						float dx = x - R + 0.5f, dy = (y - R + 0.5f) * 1.18f, a = (float)Math.Atan2(dy, dx), d = (float)Math.Sqrt(dx * dx + dy * dy) + 2.2f * (float)Math.Sin(a * 5f + 1f) + 1.4f * (float)Math.Sin(a * 11f);
						px[y * R * 2 + x] = d < 70f ? Color.Transparent : Color.Black * Dim;
					}
				hole.SetData(px);
			}
			var at = new Vector2((float)Math.Round(DarkWorldSystem.Feet.X), (float)Math.Round(DarkWorldSystem.Feet.Y - 18f));
			DrDraw.Sb.Draw(hole, at - new Vector2(R), Color.White);
			Color dark = Color.Black * Dim;
			const float Far = 900f;
			DrDraw.Rect(at.X - Far, at.Y - Far, Far * 2f, Far - R, dark);
			DrDraw.Rect(at.X - Far, at.Y + R, Far * 2f, Far - R, dark);
			DrDraw.Rect(at.X - Far, at.Y - R, Far - R, R * 2, dark);
			DrDraw.Rect(at.X + R, at.Y - R, Far - R, R * 2, dark);
		}

		/// <summary>The same for the pictures without the game, where there's nobody for the light to be round.</summary>
		protected override Color Shaded(Color c) => new((int)(c.R * (1f - Dim)), (int)(c.G * (1f - Dim)), (int)(c.B * (1f - Dim)), (int)c.A);
	}

	/// <summary>
	/// A big thing in a room: a picture in DarkWorld/Tiles, a pixel of it a map pixel. One that can stand in a room has a
	/// second picture beside the first, of only its lines.
	/// </summary>
	/// <param name="Width">How wide it stands, in map pixels.</param>
	/// <param name="Deep">How much floor it takes, from its foot up. 0: it's flat.</param>
	public sealed record RoomPiece(string Path, int Width = 0, int Deep = 0)
	{
		private Asset<Texture2D> sheet;
		private Texture2D other;
		/// <summary>There's no second picture beside it.</summary>
		public bool Single { get; init; }
		/// <summary>It doesn't stand on anything: how far up and down it drifts, in map pixels, a step at a time.</summary>
		public float Floats { get; init; }
		/// <summary>How far off the floor it hangs, in map pixels. It's still in the way down there.</summary>
		public float Lift { get; init; }
		/// <summary>How far up from its foot there has to be floor behind it. What floats is seen higher up than it is; a door is in the wall.</summary>
		public float Foot => Path.EndsWith("Door") ? 4f : 11f + Lift;
		/// <summary>It's meant to stand off the floor.</summary>
		public bool Loose { get; init; }
		/// <summary>It's far away: how much of their way across the room it comes along.</summary>
		public float Far { get; init; }
		/// <summary>It leans this far to each side and back, in map pixels, taking its time.</summary>
		public float Sways { get; init; }

		/// <summary>The same picture with its red and its blue changed round: a violet one is rose.</summary>
		private Texture2D Other(Texture2D from)
		{
			if (other != null && !other.IsDisposed)
				return other;
			var px = new Color[from.Width * from.Height];
			from.GetData(px);
			for (int i = 0; i < px.Length; i++)
				px[i] = new Color(px[i].B, px[i].G, (byte)(px[i].R * 0.92f), px[i].A);
			other = new Texture2D(Main.graphics.GraphicsDevice, from.Width, from.Height);
			other.SetData(px);
			return other;
		}

		/// <param name="until">Nothing of it below here.</param>
		public void Draw(Vector2 feet, bool lines, float until = float.MaxValue, Color? tint = null, bool rose = false)
		{
			const float step = 1.5f;
			feet.Y -= Lift;
			if (DrDraw.Traced != null)
			{
				DrDraw.Trace("piece", Path, feet.X, feet.Y, lines, until, rose, Deep > 0 && !Single, (tint ?? Color.White).PackedValue);
				return;
			}
			sheet ??= ModContent.Request<Texture2D>("MercyMode/DarkWorld/Tiles/" + Path, AssetRequestMode.ImmediateLoad);
			Texture2D t = rose ? Other(sheet.Value) : sheet.Value;
			if (Floats > 0f)
				feet.Y += (float)Math.Round(Math.Sin(Main.GameUpdateCount / 60.0 * Math.PI * 2 / 5) * Floats / step) * step;
			if (Sways > 0f)
				feet.X += (float)Math.Round(Math.Sin(Main.GameUpdateCount / 60.0 * Math.PI * 2 / 9 + feet.X) * Sways / step) * step;
			if (Far > 0f)
				feet.X += (float)Math.Round((DarkWorldSystem.Feet.X - feet.X) * Far / step) * step;
			int w = Deep > 0 && !Single ? t.Width / 2 : t.Width;
			DrDraw.Sb.Draw(t, new Vector2((float)Math.Round((feet.X - w / 4f) / step) * step, (float)Math.Round((feet.Y - t.Height / 2f) / step) * step), new Rectangle(lines ? w : 0, 0, w, (int)Math.Min(t.Height, (until - feet.Y) * 2f + t.Height)), tint ?? Color.White, 0f, Vector2.Zero, 0.5f, SpriteEffects.None, 0f);
		}
	}
}
