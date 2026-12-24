using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using MercyMode.Deltarune;
using Terraria;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// How an object from the game looks and what it does, where its own script would say so. An object without one of these
	/// isn't drawn: most of them are triggers, cutscene actors and the like.
	/// </summary>
	public sealed class ObjectLook
	{
		/// <summary>Its picture, or null for the one the object has in the file.</summary>
		public string Sprite;
		/// <summary>How big it's drawn, or null for the size it's placed at.</summary>
		public float? Scale;
		/// <summary>Pictures a second (0: stays on the one it's placed with).</summary>
		public float Fps;
		/// <summary>How far back it is, or null to stand on the floor and sort with the player.</summary>
		public float? Depth;
		public Color Tint = Color.White;
		/// <summary>Which picture, or null for the one it's placed with.</summary>
		public int? Frame;
		/// <summary>Placed stretched sideways, but drawn as that many copies in a row.</summary>
		public bool Repeat;
		/// <summary>One of the little lights: it twinkles, with a green and a teal glow beside it.</summary>
		public bool Twinkle;
		/// <summary>A light joined to the next one of its kind by a wire.</summary>
		public bool Wired;
		/// <summary>Drifts up and down where it hangs.</summary>
		public bool Bob;
		/// <summary>Something to press Z at that has no picture of its own.</summary>
		public bool Unseen;
		public ThingKind? Kind;
		public string Text = "", More = "";
		/// <summary>Hidden until someone's this close, then it pops open (room pixels; 0: always there).</summary>
		public float Near;
	}

	/// <summary>
	/// A teacup: Z near either end carries the player to the other. All in room pixels; the player's (Board, Land) are their
	/// picture's top left corner, like the game's.
	/// </summary>
	public sealed record RidePlan(Point Cup, Point CupFar, Point Board, Point Land);

	/// <summary>
	/// What the mod needs to know about one of Deltarune's rooms that its data doesn't say by itself. Only names and
	/// numbers, in room pixels: the room comes from the player's own install.
	/// </summary>
	public sealed class RoomPlan
	{
		public string Room;
		/// <summary>Where they land on falling in (only the first room needs it): the player's top left corner.</summary>
		public Point? Start;
		/// <summary>Door boxes, and the room and marker each leads to.</summary>
		public List<(Rectangle box, string room, string marker)> Doors = new();
		/// <summary>Where the player's top left corner is after coming in.</summary>
		public Dictionary<string, Point> Markers = new();
		/// <summary>By object name, or "name@x,y" for the one placed there.</summary>
		public Dictionary<string, ObjectLook> Looks = new();
		/// <summary>Slides: they carry the player down, and can't be walked up.</summary>
		public List<Rectangle> Slides = new();
		public List<RidePlan> Rides = new();
		public List<Backdrop> Backdrops = new();
		/// <summary>Drawn by code instead of from a picture; behind any backdrop at the same depth.</summary>
		public List<(float depth, Action<DarkMap, RectangleF, int> draw)> Painted = new();
		/// <summary>Layers left out (ones the game only shows during its bullet sections).</summary>
		public HashSet<string> SkipLayers = new();
		public DarkTrack Music;
		/// <summary>Things to press Z at that aren't objects in the room.</summary>
		public List<(Rectangle box, ThingKind kind, string text, string more)> Extras = new();
		public List<FoeKind> Foes = new();
		public bool Lively;
	}

	/// <summary>A picture far behind the room, repeated sideways, that moves slower than the floor.</summary>
	public sealed class Backdrop
	{
		public string Sprite;
		public float Depth, Scale = 1f, Alpha = 1f, Pulse;
		public bool Glow, TileDown;
		/// <summary>Drawn again in grey, 8 room pixels lower, over itself: only a bright edge is left of the first.</summary>
		public bool Shadow;
		/// <summary>Black from this far down it to the bottom of the room, in room pixels (0: not).</summary>
		public float BlackFrom;
		/// <summary>Room pixels it moves for each one the camera does, and where it starts.</summary>
		public float FollowX, FollowY, Y;
	}

	/// <summary>
	/// One of Deltarune's own Dark World rooms, read from the player's install (<see cref="DataWin.ReadRoom"/>): its tiles,
	/// pictures, backgrounds, walls and props. Rooms are in its Dark World pixels, two to a map pixel.
	/// </summary>
	public sealed class RoomMap : DarkMap
	{
		private const float Half = 0.5f;

		private sealed class Wall
		{
			public RectangleF Box; // map pixels
			// Pixel by pixel (slopes): the sprite's own shape, stretched over the box
			public bool[] Shape;
			public int W, H;
			public bool FlipX, FlipY;

			public bool Hit(RectangleF r)
			{
				if (!Box.Touches(r))
					return false;
				if (Shape == null)
					return true;
				// Every half map pixel (one of the room's) of the overlap
				float x1 = Math.Min(r.X + r.W, Box.X + Box.W), y1 = Math.Min(r.Y + r.H, Box.Y + Box.H);
				for (float y = Math.Max(r.Y, Box.Y) + 0.25f; y < y1; y += Half)
					for (float x = Math.Max(r.X, Box.X) + 0.25f; x < x1; x += Half)
					{
						int sx = Math.Clamp((int)((x - Box.X) / Box.W * W), 0, W - 1), sy = Math.Clamp((int)((y - Box.Y) / Box.H * H), 0, H - 1);
						if (Shape[(FlipY ? H - 1 - sy : sy) * W + (FlipX ? W - 1 - sx : sx)])
							return true;
					}
				return false;
			}
		}

		private sealed class Prop
		{
			public string Sprite;
			public Vector2 At, Scale;
			public float Rotation, Frame;
			/// <summary>Pictures for each of the game's frames (30 a second).</summary>
			public float Speed;
			public Color Color;
			public RectangleF Bounds;
			public bool Bob;
			public float Near, Open;
			public int OpenAt;
			/// <summary>For a chest: which one. Its second picture's the open one.</summary>
			public string Chest;
		}

		/// <summary>Everything drawn, furthest back first.</summary>
		private readonly List<(float depth, Action<RectangleF, int> draw)> items = new();
		private readonly List<Wall> walls = new();
		private readonly Dictionary<int, RawTileset> tilesets = new();
		private readonly Dictionary<string, RawSprite> sprites = new();
		// Made from the above the first time they're drawn
		private readonly Dictionary<int, Texture2D> tilesetTextures = new();
		private readonly Dictionary<string, Texture2D[]> spriteTextures = new();
		private Color back;

		public int WallCount => walls.Count;
		public int TileLayerCount { get; private set; }
		public int PropCount { get; private set; }
		/// <summary>Pictures that were asked for and aren't in this version of the game.</summary>
		public readonly List<string> Missing = new();

		private RoomMap() { }

		/// <summary>The feet, in map pixels, of a player whose picture's top left corner is here in room pixels.</summary>
		public static Vector2 Feet(Point corner) => new Vector2(corner.X + 19f, corner.Y + 76f) * Half;

		public static RoomMap Read(DataWin data, RoomPlan plan, ISet<string> solid)
		{
			RawRoom raw = data.ReadRoom(plan.Room);
			if (raw == null)
				return null;
			var map = new RoomMap { Name = plan.Room, PixelW = raw.Width * Half, PixelH = raw.Height * Half, back = FromBgr(raw.BackColor | 0xff000000), Music = plan.Music };
			var byId = raw.Instances.GroupBy(i => i.Id).ToDictionary(g => g.Key, g => g.First());

			foreach (RawLayer l in raw.Layers)
			{
				bool shown = l.Visible && !plan.SkipLayers.Contains(l.Name);
				switch (l.Kind)
				{
					case RawLayerKind.Tiles when shown && l.Tileset >= 0:
						if (!map.tilesets.ContainsKey(l.Tileset))
							map.tilesets[l.Tileset] = data.ReadTileset(l.Tileset);
						if (map.tilesets[l.Tileset] == null)
							break;
						map.items.Add((l.Depth, (screen, age) => map.DrawTiles(l, screen, age)));
						map.TileLayerCount++;
						map.AddFloor(l);
						break;
					case RawLayerKind.Background when shown:
						string picture = map.Need(data, data.SpriteName(l.Sprite)) ? data.SpriteName(l.Sprite) : null;
						map.items.Add((l.Depth, (screen, age) => map.DrawBackground(l, picture, screen, age)));
						break;
					case RawLayerKind.Assets when shown:
						foreach (RawDecal d in l.Decals)
							map.AddProp(data, l.Depth, data.SpriteName(d.Sprite), l.X + d.X, l.Y + d.Y, d.ScaleX, d.ScaleY, d.Rotation, d.Frame,
								d.SpeedPerGameFrame ? d.Speed : d.Speed / 30f, FromBgr(d.Color));
						break;
					case RawLayerKind.Instances:
						foreach (uint id in l.InstanceIds)
							if (byId.TryGetValue(id, out RawInstance i))
								map.AddObject(data, plan, solid, i);
						break;
				}
			}
			if (map.wired.Count > 1)
				map.items.Add((900001f, (screen, age) => map.DrawWires(age)));
			foreach ((float depth, var paint) in plan.Painted)
				map.items.Add((depth, (screen, age) => paint(map, screen, age)));
			foreach (Backdrop b in plan.Backdrops)
				if (map.Need(data, b.Sprite))
					map.items.Add((b.Depth, (screen, age) => map.DrawBackdrop(b, screen, age)));
			foreach (RidePlan r in plan.Rides)
			{
				var ride = new DarkRide(r.Cup.ToVector2() * Half, r.CupFar.ToVector2() * Half, Feet(r.Board), Feet(r.Land));
				map.Rides.Add(ride);
				map.items.Add((CupDepth, (screen, age) => map.DrawCup(ride, front: false)));
			}
			if (plan.Rides.Count > 0)
				foreach (string s in CupPictures)
					map.Need(data, s);
			foreach (Rectangle r in plan.Slides)
				map.Slides.Add(new RectangleF(r.X * Half, r.Y * Half, r.Width * Half, r.Height * Half));
			foreach ((Rectangle box, string room, string marker) in plan.Doors)
				map.Exits.Add(new DarkExit(new RectangleF(box.X * Half, box.Y * Half, box.Width * Half, box.Height * Half), room, marker));
			foreach ((string key, Point at) in plan.Markers)
				map.Arrivals[key] = Feet(at);
			if (plan.Start is Point start)
				map.Start = Feet(start);
			// (Stable, so things at the same depth keep the file's order)
			var sorted = map.items.OrderByDescending(x => x.depth).ToList();
			map.items.Clear();
			map.items.AddRange(sorted);
			foreach ((Rectangle b, ThingKind kind, string text, string more) in plan.Extras)
				map.Things.Add(new DarkThing(kind, new RectangleF(b.X * Half, b.Y * Half, b.Width * Half, b.Height * Half), text, more));
			map.Lively = plan.Lively;
			map.Foes.AddRange(plan.Foes);
			data.ClearPageCache();
			return map;
		}

		/// <summary>GameMaker colours are blue-green-red.</summary>
		private static Color FromBgr(uint c) => new((byte)c, (byte)(c >> 8), (byte)(c >> 16), (byte)(c >> 24));

		private bool Need(DataWin data, string sprite)
		{
			if (sprite == null)
				return false;
			if (!sprites.TryGetValue(sprite, out RawSprite s))
			{
				sprites[sprite] = s = data.ReadSprite(sprite);
				if (s == null || s.Frames.Count == 0)
					Missing.Add(sprite);
			}
			return s != null && s.Frames.Count > 0;
		}

		private void AddObject(DataWin data, RoomPlan plan, ISet<string> solid, RawInstance i)
		{
			RawObject o = data.Object(i.Object);
			if (o?.Name == null)
				return;
			if (!plan.Looks.TryGetValue($"{o.Name}@{i.X},{i.Y}", out ObjectLook look))
				plan.Looks.TryGetValue(o.Name, out look);
			string own = data.SpriteName(o.Sprite), sprite = look?.Sprite ?? own;
			float grow = look?.Scale ?? 1f, sx = look?.Scale != null ? grow : i.ScaleX, sy = look?.Scale != null ? grow : i.ScaleY;

			RectangleF box = default;
			string maskSprite = data.SpriteName(o.Mask) ?? sprite;
			if (data.ReadMask(maskSprite) is RawMask mask)
			{
				box = MaskBox(mask, i.X, i.Y, sx, sy);
				if (data.IsA(i.Object, solid) && box.W > 0f)
				{
					var wall = new Wall { Box = box, FlipX = sx < 0f, FlipY = sy < 0f };
					if (mask.Precise && data.ReadSprite(maskSprite) is { Frames.Count: > 0 } s)
						CutShape(wall, s.Frames[0], mask);
					walls.Add(wall);
				}
			}
			if (look == null)
				return;
			if (look.Kind is ThingKind kind && box.W > 0f)
				Things.Add(new DarkThing(kind, box, look.Text, look.More));
			if (look.Unseen || !Need(data, sprite))
				return;
			RawSprite p = sprites[sprite];
			float foot = Math.Max(i.Y - p.OriginY * sy, i.Y + (p.Height - p.OriginY) * sy) * Half;
			if (look.Twinkle)
			{
				AddLight(sprite, i.X, i.Y, sx, look.Depth ?? DepthAt(foot));
				if (look.Wired)
					wired.Add(new Vector2(i.X - p.Width * sx / 2f, i.Y));
				return;
			}
			int copies = look.Repeat ? Math.Max(1, (int)Math.Round(i.ScaleX)) : 1;
			for (int n = 0; n < copies; n++)
				AddProp(data, look.Depth ?? DepthAt(foot), sprite, i.X + n * p.Width * sx, i.Y, sx, sy, i.Rotation, look.Frame ?? i.Frame, look.Fps / 30f, look.Tint, look.Bob, look.Near,
					look.Kind == ThingKind.Chest ? DarkTalk.ChestKey(this, box) : null);
		}

		private static RectangleF MaskBox(RawMask m, float x, float y, float sx, float sy)
		{
			float x0 = x + (m.Left - m.OriginX) * sx, x1 = x + (m.Right + 1 - m.OriginX) * sx;
			float y0 = y + (m.Top - m.OriginY) * sy, y1 = y + (m.Bottom + 1 - m.OriginY) * sy;
			return new RectangleF(Math.Min(x0, x1) * Half, Math.Min(y0, y1) * Half, Math.Abs(x1 - x0) * Half, Math.Abs(y1 - y0) * Half);
		}

		private static void CutShape(Wall wall, RawFrame f, RawMask m)
		{
			int w = m.Right + 1 - m.Left, h = m.Bottom + 1 - m.Top;
			if (w <= 0 || h <= 0 || m.Left < 0 || m.Top < 0 || m.Right >= f.Width || m.Bottom >= f.Height)
				return;
			(wall.W, wall.H, wall.Shape) = (w, h, new bool[w * h]);
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
					wall.Shape[y * w + x] = f.Rgba[((m.Top + y) * f.Width + m.Left + x) * 4 + 3] > 0;
		}

		private void AddProp(DataWin data, float depth, string sprite, float x, float y, float sx, float sy, float rotation, float frame, float speed, Color color, bool bob = false, float near = 0f, string chest = null)
		{
			if (!Need(data, sprite))
				return;
			RawSprite s = sprites[sprite];
			// A generous box for skipping what's off the screen (turned ones: any way round)
			float far = Math.Max(s.Width, s.Height) * Math.Max(Math.Abs(sx), Math.Abs(sy)) * (rotation == 0f ? 1f : 1.5f);
			var p = new Prop
			{
				Sprite = sprite,
				At = new Vector2(x, y) * Half,
				Scale = new Vector2(sx, sy) * Half,
				Rotation = -MathHelper.ToRadians(rotation),
				Frame = Math.Max(0f, frame),
				Speed = speed,
				Color = color,
				Bob = bob,
				Near = near * Half,
				Chest = chest,
				Bounds = new RectangleF((x - far) * Half, (y - far) * Half, far * 2f * Half, far * 2f * Half),
			};
			items.Add((depth, (screen, age) => DrawProp(p, screen, age)));
			PropCount++;
		}

		// The lights with a wire between them, in the file's order (room pixels)
		private readonly List<Vector2> wired = new();

		/// <summary>The wires: across at the first light's height, getting brighter, then up or down to the next, fading out.</summary>
		private void DrawWires(int age)
		{
			const int steps = 16;
			Color bright = Color.Lerp(new Color(0, 128, 0), new Color(0, 255, 0), 0.8f + 0.2f * (float)Math.Sin(age / 24f));
			for (int i = 0; i + 1 < wired.Count; i++)
			{
				Vector2 a = wired[i], c = wired[i + 1], b = new(c.X, a.Y);
				for (int k = 0; k < steps; k++)
				{
					float t = (k + 0.5f) / steps;
					DrDraw.Line(Vector2.Lerp(a, b, k / (float)steps) * Half, Vector2.Lerp(a, b, (k + 1f) / steps) * Half, 2f * Half, Color.Lerp(Color.Black, bright, t));
					DrDraw.Line(Vector2.Lerp(b, c, k / (float)steps) * Half, Vector2.Lerp(b, c, (k + 1f) / steps) * Half, 2f * Half, Color.Lerp(new Color(0, 128, 0), Color.Black, t));
				}
			}
		}

		/// <summary>obj_cyber_light: three of the same square, the bigger ones fainter and to the right.</summary>
		private void AddLight(string sprite, float x, float y, float scale, float depth)
		{
			RawSprite s = sprites[sprite];
			var origin = new Vector2(s.OriginX, s.OriginY);
			float wide = s.Width * scale / 2f, start = PropCount * 4f;
			items.Add((depth, (screen, age) =>
			{
				Texture2D t = Textures(sprite)[0];
				float a = 0.8f + 0.2f * (float)Math.Sin((start + age / 2f) / 12f);
				void Put(float dx, float size, Color c) =>
					DrDraw.Sb.Draw(t, new Vector2(x + dx, y) * Half, null, c, 0f, origin, scale * size * Half, SpriteEffects.None, 0f);
				Put(wide, 2f, new Color(0, 128, 128) * (a - 0.4f));
				Put(wide / 2f, 1.5f, new Color(0, 128, 0) * (a - 0.2f));
				Put(0f, 1f, Color.Yellow * a);
			}));
			PropCount++;
		}

		// Where there's any tile at all, a yes or no for each 20 map pixels
		private const float FloorCell = 20f;
		private bool[,] floor;

		private void AddFloor(RawLayer l)
		{
			RawTileset set = tilesets[l.Tileset];
			floor ??= new bool[(int)Math.Ceiling(PixelW / FloorCell), (int)Math.Ceiling(PixelH / FloorCell)];
			for (int x = 0; x < floor.GetLength(0); x++)
				for (int y = 0; y < floor.GetLength(1); y++)
				{
					int tx = (int)Math.Floor(((x + 0.5f) * FloorCell / Half - l.X) / set.TileW), ty = (int)Math.Floor(((y + 0.5f) * FloorCell / Half - l.Y) / set.TileH);
					if (tx >= 0 && ty >= 0 && tx < l.TilesX && ty < l.TilesY && (l.Tiles[ty * l.TilesX + tx] & DataWin.TileIndex) != 0)
						floor[x, y] = true;
				}
		}

		private bool OnFloor(float x, float y) => floor == null || floor[(int)(x / FloorCell), (int)(y / FloorCell)];

		public override bool Blocked(RectangleF r)
		{
			// Outside the room is wall too, and so is the empty dark: the game leaves it open and never lets anyone near it
			if (r.X < 0f || r.Y < 0f || r.X + r.W > PixelW || r.Y + r.H > PixelH)
				return true;
			float right = r.X + r.W - 0.01f, bottom = r.Y + r.H - 0.01f;
			if (!OnFloor(r.X, r.Y) || !OnFloor(right, r.Y) || !OnFloor(r.X, bottom) || !OnFloor(right, bottom))
				return true;
			foreach (Wall w in walls)
				if (w.Hit(r))
					return true;
			return false;
		}

		// ---------------------------------------------------------------- drawing (DrDraw, already in map space)

		/// <summary>The depth Deltarune gives someone standing at a height in the room (map pixels): smaller is nearer.</summary>
		public static float DepthAt(float feet) => 100000f - feet * 2f * 10f;

		public override void Draw(Vector2 cam, Vector2 view, int age)
		{
			DrDraw.Rect(0, 0, PixelW, PixelH, back);
			var screen = new RectangleF(cam.X, cam.Y, view.X, view.Y);
			float player = DepthAt(DarkWorldSystem.Feet.Y);
			DrawBetween(float.MaxValue, player, screen, age);
			// Pictures from the backdrop reach past the room; what's outside it is black
			DrDraw.Rect(cam.X - 1f, cam.Y - 1f, -cam.X + 1f, view.Y + 2f, Color.Black);
			DrDraw.Rect(PixelW, cam.Y - 1f, cam.X + view.X - PixelW + 1f, view.Y + 2f, Color.Black);
			DrDraw.Rect(cam.X - 1f, cam.Y - 1f, view.X + 2f, -cam.Y + 1f, Color.Black);
			DrDraw.Rect(cam.X - 1f, PixelH, view.X + 2f, cam.Y + view.Y - PixelH + 1f, Color.Black);
		}

		/// <summary>Everything from one depth (not itself) to a nearer one, with the actors in between.</summary>
		private void DrawBetween(float far, float near, RectangleF screen, int age)
		{
			var actors = Actors.Select(a => (depth: DepthAt(a.y), a.draw)).Where(a => (a.depth < far || far == float.MaxValue) && a.depth >= near).OrderByDescending(a => a.depth).ToList();
			int next = 0;
			foreach ((float depth, var draw) in items)
			{
				if (depth >= far || depth < near)
					continue;
				while (next < actors.Count && actors[next].depth > depth)
					actors[next++].draw();
				draw(screen, age);
			}
			while (next < actors.Count)
				actors[next++].draw();
		}

		public override void DrawOver(Vector2 cam, Vector2 view, Vector2 player, int age)
		{
			var screen = new RectangleF(cam.X, cam.Y, view.X, view.Y);
			float at = DepthAt(player.Y);
			DrawBetween(at, float.MinValue, screen, age);
			foreach (DarkRide r in Rides)
				if (r.Riding)
					DrawCup(r, front: true);
		}

		private const float CupDepth = 900000f;
		/// <summary>A teacup ride's pictures: the pole it climbs, its foot, the plate and the little cups people sit in.</summary>
		private static readonly string[] CupPictures = { "spr_teacup_screw_end", "spr_teacup_screw", "spr_teacup_base", "spr_teacup_platform", "spr_teacup_center", "spr_teacup_empty" };

		/// <summary>
		/// A teacup, like obj_teacup draws it. The three little cups go round with the plate; while someone's riding, theirs
		/// and any nearer one is drawn over them (<paramref name="front"/>), and the rest under.
		/// </summary>
		private void DrawCup(DarkRide r, bool front)
		{
			Vector2 cup = DarkWorldSystem.OnPixels(r.Cup) / Half;
			if (!front)
			{
				float bottom = r.CupBottom.Y / Half;
				int turns = (int)((bottom - cup.Y) / 30f);
				PutCup("spr_teacup_screw_end", 0, cup.X, bottom + 22f);
				for (int i = 1; i <= turns; i++)
					PutCup("spr_teacup_screw", 0, cup.X, bottom + 24f - 30f * i);
				PutCup("spr_teacup_base", 0, cup.X, bottom + 20f);
				PutCup("spr_teacup_platform", 0, cup.X, cup.Y);
				PutCup("spr_teacup_center", (int)(r.Spin / 22.5f), cup.X, cup.Y);
			}
			double rider = Math.Sin(MathHelper.ToRadians(-90f - r.Spin));
			foreach (int i in Enumerable.Range(0, 3).OrderByDescending(i => Math.Sin(MathHelper.ToRadians(-90f + 120f * i - r.Spin))))
			{
				float a = -90f + 120f * i - r.Spin;
				double up = Math.Sin(MathHelper.ToRadians(a));
				bool over = r.Riding && (i == 0 || up < rider);
				if (over != front)
					continue;
				// (On the same whole screen pixels as whoever sits in it, or it shakes against them)
				Vector2 feet = new(9.5f, 38f), at = (DarkWorldSystem.OnPixels(r.Cup + DarkRide.Seat(a) * Half + feet) - feet) / Half;
				PutCup("spr_teacup_empty", (int)(((a % 360f) + 360f) % 360f / 30f), at.X, at.Y);
			}
		}

		/// <summary>One of its pictures at double size, in room pixels.</summary>
		private void PutCup(string name, int frame, float x, float y)
		{
			Texture2D[] t = Textures(name);
			if (t.Length > 0)
				DrDraw.Sb.Draw(t[frame % t.Length], new Vector2(x, y) * Half, null, Color.White, 0f, new Vector2(sprites[name].OriginX, sprites[name].OriginY), 1f, SpriteEffects.None, 0f);
		}

		private void DrawBackdrop(Backdrop b, RectangleF screen, int age)
		{
			Texture2D[] t = Textures(b.Sprite);
			if (t.Length == 0)
				return;
			float w = t[0].Width * b.Scale * Half, h = t[0].Height * b.Scale * Half;
			float x0 = screen.X * b.FollowX, y0 = screen.Y * b.FollowY + b.Y * Half;
			x0 += (float)Math.Floor((screen.X - x0) / w) * w;
			if (b.TileDown)
				y0 += (float)Math.Floor((screen.Y - y0) / h) * h;
			float alpha = b.Alpha + b.Pulse * (float)Math.Sin(age / 24f);
			void All(float down, Color color)
			{
				for (float y = y0 + down; y < screen.Y + screen.H; y += h)
				{
					for (float x = x0; x < screen.X + screen.W; x += w)
						DrDraw.Sb.Draw(t[0], new Vector2(x, y), null, color, 0f, Vector2.Zero, b.Scale * Half, SpriteEffects.None, 0f);
					if (!b.TileDown)
						break;
				}
			}
			if (b.Glow)
				// (Additive takes the alpha by itself: the colour isn't premultiplied)
				DrDraw.Additive(() => All(0f, new Color(1f, 1f, 1f, alpha)), SamplerState.PointClamp);
			else
				All(0f, Color.White * alpha);
			if (b.Shadow)
				All(8f * Half, new Color(128, 128, 128));
			if (b.BlackFrom > 0f)
				DrDraw.Rect(screen.X, y0 + b.BlackFrom * Half, screen.W, PixelH - y0 - b.BlackFrom * Half, Color.Black);
		}

		private Texture2D[] Textures(string sprite)
		{
			if (!spriteTextures.TryGetValue(sprite, out Texture2D[] t))
				spriteTextures[sprite] = t = sprites.GetValueOrDefault(sprite)?.Frames.Select(DeltaruneAssets.MakeTexture).ToArray() ?? Array.Empty<Texture2D>();
			return t;
		}

		private void DrawProp(Prop p, RectangleF screen, int age)
		{
			Texture2D[] t = Textures(p.Sprite);
			if (t.Length == 0 || !p.Bounds.Touches(screen))
				return;
			if (p.Near > 0f)
			{
				// From a line to its full height, and back when they've gone
				bool close = Vector2.Distance(DarkWorldSystem.Feet, p.At) < p.Near + (p.Open > 0f ? 20f : 0f);
				if (age != p.OpenAt)
					p.Open = MathHelper.Clamp(p.Open + (close ? 0.1f : -0.1f), 0f, 1f);
				p.OpenAt = age;
				if (p.Open <= 0f)
					return;
			}
			RawSprite s = sprites[p.Sprite];
			int frame = (int)(p.Frame + age / 2 * p.Speed) % t.Length;
			if (p.Chest != null)
				frame = DarkTalk.IsOpen(p.Chest) ? t.Length - 1 : 0;
			// A negative scale mirrors; the sprite batch wants that said as an effect, turned about the same origin
			SpriteEffects fx = (p.Scale.X < 0f ? SpriteEffects.FlipHorizontally : 0) | (p.Scale.Y < 0f ? SpriteEffects.FlipVertically : 0);
			var origin = new Vector2(p.Scale.X < 0f ? s.Width - s.OriginX : s.OriginX, p.Scale.Y < 0f ? s.Height - s.OriginY : s.OriginY);
			// (4 room pixels each way, about three seconds a swing)
			Vector2 at = p.Bob ? p.At - new Vector2(0f, 4f * Half * (float)Math.Cos((p.At.X + age / 2f) / 16f)) : p.At;
			DrDraw.Sb.Draw(t[frame], at, null, Premultiplied(p.Color), p.Rotation, origin, new Vector2(Math.Abs(p.Scale.X), Math.Abs(p.Scale.Y) * (p.Near > 0f ? p.Open : 1f)), fx, 0f);
		}

		private static Color Premultiplied(Color c) => Color.FromNonPremultiplied(c.R, c.G, c.B, c.A);

		private void DrawBackground(RawLayer raw, string picture, RectangleF screen, int age)
		{
			Color color = Premultiplied(FromBgr(raw.Color));
			if (picture == null)
			{
				DrDraw.Rect(0, 0, PixelW, PixelH, color);
				return;
			}
			Texture2D t = Textures(picture)[0];
			if (raw.Stretch)
			{
				DrDraw.Sb.Draw(t, Vector2.Zero, null, color, 0f, Vector2.Zero, new Vector2(PixelW / t.Width, PixelH / t.Height), SpriteEffects.None, 0f);
				return;
			}
			float w = t.Width * Half, h = t.Height * Half;
			float x0 = (raw.X + raw.SpeedX * (age / 2)) * Half, y0 = (raw.Y + raw.SpeedY * (age / 2)) * Half;
			// Repeating ones start at the last copy that reaches the screen's edge
			if (raw.TileH)
				x0 += (float)Math.Floor((screen.X - x0) / w) * w;
			if (raw.TileV)
				y0 += (float)Math.Floor((screen.Y - y0) / h) * h;
			for (float y = y0; y < screen.Y + screen.H; y += h)
			{
				for (float x = x0; x < screen.X + screen.W; x += w)
				{
					DrDraw.Sb.Draw(t, new Vector2(x, y), null, color, 0f, Vector2.Zero, Half, SpriteEffects.None, 0f);
					if (!raw.TileH)
						break;
				}
				if (!raw.TileV)
					break;
			}
		}

		private void DrawTiles(RawLayer l, RectangleF screen, int age)
		{
			RawTileset set = tilesets[l.Tileset];
			if (!tilesetTextures.TryGetValue(l.Tileset, out Texture2D texture))
				tilesetTextures[l.Tileset] = texture = DeltaruneAssets.MakeTexture(set.Texture);
			float w = set.TileW * Half, h = set.TileH * Half;
			float ox = (l.X + l.SpeedX * (age / 2)) * Half, oy = (l.Y + l.SpeedY * (age / 2)) * Half;
			int x0 = Math.Max(0, (int)Math.Floor((screen.X - ox) / w)), x1 = Math.Min(l.TilesX - 1, (int)Math.Floor((screen.X + screen.W - ox) / w));
			int y0 = Math.Max(0, (int)Math.Floor((screen.Y - oy) / h)), y1 = Math.Min(l.TilesY - 1, (int)Math.Floor((screen.Y + screen.H - oy) / h));
			int frame = set.Frames > 1 && set.FrameSeconds > 0 ? (int)(age / 60.0 / set.FrameSeconds) % set.Frames : 0;
			for (int y = y0; y <= y1; y++)
				for (int x = x0; x <= x1; x++)
				{
					uint tile = l.Tiles[y * l.TilesX + x];
					Rectangle? from = Source(set, tile, frame);
					if (from is not Rectangle source)
						continue;
					(float turn, SpriteEffects fx) = Turned(tile);
					DrDraw.Sb.Draw(texture, new Vector2(ox + (x + 0.5f) * w, oy + (y + 0.5f) * h), source, Color.White, turn,
						new Vector2(set.TileW, set.TileH) / 2f, Half, fx, 0f);
				}
		}

		/// <summary>Where a tile is in its tileset's picture; null for none (tile 0 is always empty).</summary>
		public static Rectangle? Source(RawTileset set, uint tile, int frame)
		{
			uint index = tile & DataWin.TileIndex;
			if (index == 0 || index >= set.Count)
				return null;
			int id = (int)set.Ids[index * set.Frames + frame];
			return new Rectangle(id % set.Columns * (set.TileW + 2 * set.BorderX) + set.BorderX, id / set.Columns * (set.TileH + 2 * set.BorderY) + set.BorderY, set.TileW, set.TileH);
		}

		/// <summary>A tile is mirrored and flipped first, then turned a quarter clockwise.</summary>
		public static (float turn, SpriteEffects fx) Turned(uint tile) =>
			((tile & DataWin.TileRotate) != 0 ? MathHelper.PiOver2 : 0f,
			((tile & DataWin.TileMirror) != 0 ? SpriteEffects.FlipHorizontally : 0) | ((tile & DataWin.TileFlip) != 0 ? SpriteEffects.FlipVertically : 0));

		/// <summary>Frees its textures (main thread).</summary>
		public override void Dispose()
		{
			foreach (Texture2D t in tilesetTextures.Values)
				t.Dispose();
			foreach (Texture2D t in spriteTextures.Values.SelectMany(x => x))
				t.Dispose();
			tilesetTextures.Clear();
			spriteTextures.Clear();
		}
	}
}
