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
	/// What the mod needs to know about one of Deltarune's rooms that its data doesn't say by itself. Only names and
	/// numbers: the room comes from the player's own install.
	/// </summary>
	public sealed class RoomPlan
	{
		public string Room;
		/// <summary>Where they land on falling in, in room pixels (only the first room needs it).</summary>
		public Point? Start;
		/// <summary>Object -> the room it leads to and the marker object to arrive at there.</summary>
		public Dictionary<string, (string room, string marker)> Doors = new();
		/// <summary>Object -> what Z does at it.</summary>
		public Dictionary<string, (ThingKind kind, string text)> Things = new();
	}

	/// <summary>Which of a game's objects are walls, and which to leave out.</summary>
	public sealed class RoomRules
	{
		/// <summary>Walls: these and everything that descends from them.</summary>
		public HashSet<string> Solid = new();
		/// <summary>Never drawn: triggers, cutscene actors, party members.</summary>
		public HashSet<string> Hidden = new();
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
			public float Rotation, Frame, Speed;
			public Color Color;
			/// <summary>Where it touches the ground: the player is behind it from above this.</summary>
			public float Foot;
			public RectangleF Bounds;
		}

		private sealed class Layer
		{
			public RawLayer Raw;
			public Color Color;
			/// <summary>A background's picture (null: plain colour).</summary>
			public string Picture;
			public readonly List<Prop> Props = new();
			/// <summary>Props sort with the player by where they stand; pictures laid in the room keep their layer's depth.</summary>
			public bool Standing;
		}

		private readonly List<Wall> walls = new();
		private readonly List<Layer> layers = new();
		private readonly Dictionary<int, RawTileset> tilesets = new();
		private readonly Dictionary<string, RawSprite> sprites = new();
		// Made from the above the first time they're drawn
		private readonly Dictionary<int, Texture2D> tilesetTextures = new();
		private readonly Dictionary<string, Texture2D[]> spriteTextures = new();
		private Color back;

		public int WallCount => walls.Count;
		public int TileLayerCount => layers.Count(l => l.Raw.Kind == RawLayerKind.Tiles);
		public int PropCount => layers.Sum(l => l.Props.Count);

		private RoomMap() { }

		public static RoomMap Read(DataWin data, RoomPlan plan, RoomRules rules)
		{
			RawRoom raw = data.ReadRoom(plan.Room);
			if (raw == null)
				return null;
			var map = new RoomMap { Name = plan.Room, PixelW = raw.Width * Half, PixelH = raw.Height * Half, back = FromBgr(raw.BackColor | 0xff000000) };
			var byId = raw.Instances.GroupBy(i => i.Id).ToDictionary(g => g.Key, g => g.First());

			foreach (RawLayer l in raw.Layers)
			{
				var layer = new Layer { Raw = l, Color = FromBgr(l.Color), Standing = l.Kind == RawLayerKind.Instances };
				switch (l.Kind)
				{
					case RawLayerKind.Tiles when l.Visible && l.Tileset >= 0:
						if (!map.tilesets.ContainsKey(l.Tileset))
							map.tilesets[l.Tileset] = data.ReadTileset(l.Tileset);
						if (map.tilesets[l.Tileset] != null)
							map.layers.Add(layer);
						break;
					case RawLayerKind.Background when l.Visible:
						if (map.Need(data, data.SpriteName(l.Sprite)) is { Frames.Count: > 0 })
							layer.Picture = data.SpriteName(l.Sprite);
						map.layers.Add(layer);
						break;
					case RawLayerKind.Assets when l.Visible:
						foreach (RawDecal d in l.Decals)
							map.AddProp(data, layer, data.SpriteName(d.Sprite), l.X + d.X, l.Y + d.Y, d.ScaleX, d.ScaleY, d.Rotation, d.Frame,
								d.SpeedPerGameFrame ? d.Speed : d.Speed / 30f, d.Color);
						map.layers.Add(layer);
						break;
					case RawLayerKind.Instances:
						foreach (uint id in l.InstanceIds)
							if (byId.TryGetValue(id, out RawInstance i))
								map.AddObject(data, plan, rules, layer, i);
						map.layers.Add(layer);
						break;
				}
			}
			data.ClearPageCache();
			if (plan.Start is Point at)
				map.Start = at.ToVector2() * Half;
			return map;
		}

		/// <summary>GameMaker colours are blue-green-red.</summary>
		private static Color FromBgr(uint c) => new((byte)c, (byte)(c >> 8), (byte)(c >> 16), (byte)(c >> 24));

		private RawSprite Need(DataWin data, string sprite)
		{
			if (sprite == null)
				return null;
			if (!sprites.TryGetValue(sprite, out RawSprite s))
				sprites[sprite] = s = data.ReadSprite(sprite);
			return s;
		}

		private void AddObject(DataWin data, RoomPlan plan, RoomRules rules, Layer layer, RawInstance i)
		{
			RawObject o = data.Object(i.Object);
			if (o == null)
				return;
			string sprite = data.SpriteName(o.Sprite), maskSprite = data.SpriteName(o.Mask) ?? sprite;
			RectangleF box = default;
			RawMask? mask = data.ReadMask(maskSprite);
			if (mask is RawMask m)
				box = MaskBox(m, i);

			if (rules.Solid.Count > 0 && data.IsA(i.Object, rules.Solid) && box.W > 0f)
			{
				var wall = new Wall { Box = box, FlipX = i.ScaleX < 0f, FlipY = i.ScaleY < 0f };
				if (mask.Value.Precise && data.ReadSprite(maskSprite) is { Frames.Count: > 0 } s)
					CutShape(wall, s.Frames[0], mask.Value);
				walls.Add(wall);
			}
			// Markers have no size that matters: the player arrives standing on them
			Arrivals.TryAdd(o.Name ?? "", new Vector2(i.X, i.Y) * Half);
			if (o.Name != null && plan.Doors.TryGetValue(o.Name, out var door))
				Exits.Add(new DarkExit(box, door.room, door.marker));
			if (o.Name != null && plan.Things.TryGetValue(o.Name, out var thing))
				Things.Add(new DarkThing(thing.kind, box, thing.text));
			if (o.Visible && sprite != null && !data.IsA(i.Object, rules.Hidden) && !data.IsA(i.Object, rules.Solid))
				AddProp(data, layer, sprite, i.X, i.Y, i.ScaleX, i.ScaleY, i.Rotation, i.Frame, 0f, i.Color);
		}

		private static RectangleF MaskBox(RawMask m, RawInstance i)
		{
			float x0 = i.X + (m.Left - m.OriginX) * i.ScaleX, x1 = i.X + (m.Right + 1 - m.OriginX) * i.ScaleX;
			float y0 = i.Y + (m.Top - m.OriginY) * i.ScaleY, y1 = i.Y + (m.Bottom + 1 - m.OriginY) * i.ScaleY;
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

		private void AddProp(DataWin data, Layer layer, string sprite, float x, float y, float sx, float sy, float rotation, float frame, float speed, uint color)
		{
			RawSprite s = Need(data, sprite);
			if (s == null || s.Frames.Count == 0)
				return;
			// A generous box for skipping what's off the screen (turned ones: any way round)
			float far = Math.Max(s.Width, s.Height) * Math.Max(Math.Abs(sx), Math.Abs(sy)) * (rotation == 0f ? 1f : 1.5f);
			layer.Props.Add(new Prop
			{
				Sprite = sprite,
				At = new Vector2(x, y) * Half,
				Scale = new Vector2(sx, sy) * Half,
				Rotation = -MathHelper.ToRadians(rotation),
				Frame = frame,
				Speed = speed,
				Color = FromBgr(color),
				Foot = Math.Max(y - s.OriginY * sy, y + (s.Height - s.OriginY) * sy) * Half,
				Bounds = new RectangleF((x - far) * Half, (y - far) * Half, far * 2f * Half, far * 2f * Half),
			});
		}

		public override bool Blocked(RectangleF r)
		{
			// Outside the room is wall too
			if (r.X < 0f || r.Y < 0f || r.X + r.W > PixelW || r.Y + r.H > PixelH)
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
			DrawLayers(cam, view, age, DarkWorldSystem.Pos, over: false);
		}

		public override void DrawOver(Vector2 cam, Vector2 view, Vector2 player, int age) => DrawLayers(cam, view, age, player, over: true);

		private void DrawLayers(Vector2 cam, Vector2 view, int age, Vector2 player, bool over)
		{
			float depth = DepthAt(player.Y);
			var screen = new RectangleF(cam.X, cam.Y, view.X, view.Y);
			foreach (Layer l in layers)
			{
				if (l.Standing)
				{
					foreach (Prop p in l.Props.OrderBy(p => p.Foot))
						if (p.Foot > player.Y == over)
							DrawProp(p, screen, age);
					continue;
				}
				if (l.Raw.Depth < depth != over)
					continue;
				switch (l.Raw.Kind)
				{
					case RawLayerKind.Tiles:
						DrawTiles(l.Raw, screen, age);
						break;
					case RawLayerKind.Background:
						DrawBackground(l, screen, age);
						break;
					case RawLayerKind.Assets:
						foreach (Prop p in l.Props)
							DrawProp(p, screen, age);
						break;
				}
			}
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
			RawSprite s = sprites[p.Sprite];
			int frame = (int)(p.Frame + age / 2 * p.Speed) % t.Length;
			// A negative scale mirrors; the sprite batch wants that said as an effect, turned about the same origin
			SpriteEffects fx = (p.Scale.X < 0f ? SpriteEffects.FlipHorizontally : 0) | (p.Scale.Y < 0f ? SpriteEffects.FlipVertically : 0);
			var origin = new Vector2(p.Scale.X < 0f ? s.Width - s.OriginX : s.OriginX, p.Scale.Y < 0f ? s.Height - s.OriginY : s.OriginY);
			DrDraw.Sb.Draw(t[frame], p.At, null, Premultiplied(p.Color), p.Rotation, origin, new Vector2(Math.Abs(p.Scale.X), Math.Abs(p.Scale.Y)), fx, 0f);
		}

		private static Color Premultiplied(Color c) => Color.FromNonPremultiplied(c.R, c.G, c.B, c.A);

		private void DrawBackground(Layer l, RectangleF screen, int age)
		{
			RawLayer raw = l.Raw;
			Color color = Premultiplied(l.Color);
			if (l.Picture == null)
			{
				DrDraw.Rect(0, 0, PixelW, PixelH, color);
				return;
			}
			Texture2D t = Textures(l.Picture)[0];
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
		public void Dispose()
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
