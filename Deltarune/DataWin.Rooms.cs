// Rooms, tilesets and objects from a GameMaker data.win. The layout is based on UndertaleModTool
// (https://github.com/UnderminersTeam/UndertaleModTool, GPL-3.0), so this file is GPL-3.0 too.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MercyMode.Deltarune
{
	/// <summary>A tileset: square pieces of one picture, each with a border around it.</summary>
	public sealed class RawTileset
	{
		public string Name;
		public RawFrame Texture;
		public int TileW, TileH, BorderX, BorderY, Columns, Count;
		/// <summary>Animated tiles: <see cref="Frames"/> picture numbers for each tile, one after the other.</summary>
		public int Frames = 1;
		public uint[] Ids = Array.Empty<uint>();
		/// <summary>How long each animation frame lasts, in seconds.</summary>
		public double FrameSeconds;
	}

	/// <summary>An object placed in a room.</summary>
	public sealed class RawInstance
	{
		public int Object;
		public uint Id;
		public int X, Y;
		public float ScaleX = 1f, ScaleY = 1f, Rotation;
		public uint Color = 0xffffffff;
		public int Frame;
	}

	/// <summary>A picture placed straight into a room (no object behind it).</summary>
	public sealed class RawDecal
	{
		public int Sprite, X, Y;
		public float ScaleX = 1f, ScaleY = 1f, Rotation, Frame, Speed;
		/// <summary>Speed is in frames for each game frame, not frames a second.</summary>
		public bool SpeedPerGameFrame;
		public uint Color = 0xffffffff;
	}

	public enum RawLayerKind { Path = 0, Background = 1, Instances = 2, Assets = 3, Tiles = 4, Effect = 6 }

	public sealed class RawLayer
	{
		public string Name;
		public RawLayerKind Kind;
		/// <summary>Bigger is further back.</summary>
		public int Depth;
		public float X, Y, SpeedX, SpeedY;
		public bool Visible;
		// Tiles
		public int Tileset = -1, TilesX, TilesY;
		public uint[] Tiles = Array.Empty<uint>();
		// Instances (ids, see RawRoom.Instances)
		public uint[] InstanceIds = Array.Empty<uint>();
		// Assets
		public List<RawDecal> Decals = new();
		// Background
		public int Sprite = -1;
		public bool TileH, TileV, Stretch;
		public uint Color = 0xffffffff;
	}

	public sealed class RawRoom
	{
		public string Name;
		public int Width, Height;
		public uint BackColor;
		public List<RawInstance> Instances = new();
		/// <summary>Furthest back first.</summary>
		public List<RawLayer> Layers = new();
	}

	public sealed class RawObject
	{
		public string Name;
		public int Index, Sprite, Parent, Mask;
		public bool Visible, Solid;
	}

	/// <summary>A sprite's collision box, in sprite pixels (right and bottom included).</summary>
	public struct RawMask
	{
		public int Left, Right, Top, Bottom, OriginX, OriginY;
		/// <summary>Collides pixel by pixel and not as a box (slopes).</summary>
		public bool Precise;
	}

	public sealed partial class DataWin
	{
		/// <summary>In a tile's number: which tile, and whether it's mirrored, upside down or turned a quarter clockwise.</summary>
		public const uint TileIndex = 0x7ffff, TileMirror = 1u << 28, TileFlip = 1u << 29, TileRotate = 1u << 30;

		private const int MaxTilesAcross = 4096;

		private List<uint> spriteEntries, tilesetEntries;
		private List<RawObject> objects;
		private Dictionary<string, long> rooms;
		private int placedSize;
		private bool? effectFields;

		/// <summary>Room name -> ROOM entry address.</summary>
		public Dictionary<string, long> Rooms
		{
			get
			{
				if (rooms == null)
				{
					rooms = new();
					IndexNames("ROOM", rooms);
				}
				return rooms;
			}
		}

		private bool Bool(long addr) => U32(addr) != 0;

		/// <summary>A counted list of pointers anywhere in the file.</summary>
		private List<uint> PointersAt(long addr)
		{
			var list = new List<uint>();
			uint count = U32(addr);
			if (count > 1_000_000 || addr + 4 + 4L * count > fs.Length)
				throw new InvalidDataException($"A list at {addr:x} can't have {count} entries");
			fs.Position = addr + 4;
			for (int i = 0; i < count; i++)
				list.Add(br.ReadUInt32());
			return list;
		}

		// ---------- sprites by number ----------

		public string SpriteName(int index)
		{
			spriteEntries ??= PointerList("SPRT");
			return index < 0 || index >= spriteEntries.Count || spriteEntries[index] == 0 ? null : Str(U32(spriteEntries[index]));
		}

		public RawMask? ReadMask(string sprite)
		{
			if (sprite == null || !Sprites.TryGetValue(sprite, out long a))
				return null;
			return new RawMask
			{
				Left = I32(a + 12),
				Right = I32(a + 16),
				Bottom = I32(a + 20),
				Top = I32(a + 24),
				Precise = U32(a + 44) == 1,
				OriginX = I32(a + 48),
				OriginY = I32(a + 52),
			};
		}

		// ---------- objects ----------

		public IReadOnlyList<RawObject> Objects => objects ??= ReadObjects();

		private List<RawObject> ReadObjects()
		{
			List<uint> entries = PointerList("OBJT");
			// Newer GameMakers have one more yes/no field after "visible", which moves the rest along. Then what would be the
			// parent is "persistent": only ever 0 or 1
			bool extra = entries.Count > 0 && entries.All(e => e == 0 || U32(e + 24) <= 1);
			int by = extra ? 4 : 0;
			var list = new List<RawObject>();
			foreach (uint e in entries)
				list.Add(e == 0 ? new RawObject { Index = list.Count, Sprite = -1, Parent = -1, Mask = -1 } : new RawObject
				{
					Index = list.Count,
					Name = Str(U32(e)),
					Sprite = I32(e + 4),
					Visible = Bool(e + 8),
					Solid = Bool(e + 12 + by),
					Parent = I32(e + 24 + by),
					Mask = I32(e + 28 + by),
				});
			return list;
		}

		public RawObject Object(int index) => index < 0 || index >= Objects.Count ? null : Objects[index];

		/// <summary>Whether an object is one of these, or descends from one.</summary>
		public bool IsA(int index, ISet<string> names)
		{
			RawObject o = Object(index);
			for (int guard = 0; o != null && guard < 64; guard++)
			{
				if (o.Name != null && names.Contains(o.Name))
					return true;
				o = Object(o.Parent);
			}
			return false;
		}

		// ---------- tilesets ----------

		public RawTileset ReadTileset(int index)
		{
			tilesetEntries ??= PointerList("BGND");
			if (index < 0 || index >= tilesetEntries.Count || tilesetEntries[index] == 0)
				return null;
			uint a = tilesetEntries[index];
			var set = new RawTileset
			{
				Name = Str(U32(a)),
				TileW = I32(a + 24),
				TileH = I32(a + 28),
				BorderX = I32(a + 32),
				BorderY = I32(a + 36),
				Columns = I32(a + 40),
				Frames = I32(a + 44),
				Count = I32(a + 48),
			};
			if (set.TileW is <= 0 or > 1024 || set.TileH is <= 0 or > 1024 || set.Columns <= 0 || set.Frames is <= 0 or > 1024 || set.Count is <= 0 or > (int)TileIndex
				|| a + 64 + 4L * set.Count * set.Frames > fs.Length)
				throw new InvalidDataException($"Tileset {set.Name} doesn't read right");
			// (52 is always 0; 56 is the frame length in millionths of a second)
			fs.Position = a + 56;
			set.FrameSeconds = br.ReadInt64() / 1_000_000.0;
			set.Ids = new uint[set.Count * set.Frames];
			for (int i = 0; i < set.Ids.Length; i++)
				set.Ids[i] = br.ReadUInt32();
			uint texture = U32(a + 16);
			if (texture == 0)
				return null;
			set.Texture = ReadFrame(texture);
			return set;
		}

		// ---------- rooms ----------

		public RawRoom ReadRoom(string name)
		{
			if (!Rooms.TryGetValue(name, out long a))
				return null;
			var room = new RawRoom { Name = name, Width = I32(a + 8), Height = I32(a + 12), BackColor = U32(a + 24) };

			foreach (uint e in PointersAt(U32(a + 48)))
				room.Instances.Add(ReadInstance(e));
			foreach (uint e in LayerEntries(a))
				room.Layers.Add(ReadLayer(e));
			// (Stable: layers at the same depth keep the file's order)
			room.Layers = room.Layers.OrderByDescending(l => l.Depth).ToList();
			return room;
		}

		private List<uint> LayerEntries(long room)
		{
			// Newer GameMakers have one more pointer before "world" (a yes/no)
			int by = U32(room + 56) > 1 ? 4 : 0;
			return PointersAt(U32(room + 88 + by));
		}

		/// <summary>How many bytes one placed object takes: it grew over GameMaker's versions, so measure two in a row.</summary>
		private int PlacedSize()
		{
			if (placedSize != 0)
				return placedSize;
			placedSize = 48;
			foreach (long room in Rooms.Values)
			{
				List<uint> list = PointersAt(U32(room + 48));
				if (list.Count < 2)
					continue;
				int size = (int)(list[1] - list[0]);
				if (size is 36 or 40 or 44 or 48)
				{
					placedSize = size;
					break;
				}
			}
			return placedSize;
		}

		private RawInstance ReadInstance(uint a)
		{
			var i = new RawInstance { X = I32(a), Y = I32(a + 4), Object = I32(a + 8), Id = U32(a + 12), ScaleX = F32(a + 20), ScaleY = F32(a + 24) };
			long rest = a + 28;
			if (PlacedSize() >= 44)
			{
				i.Frame = I32(a + 32);
				rest += 8;
			}
			i.Color = U32(rest);
			i.Rotation = F32(rest + 4);
			return i;
		}

		private const int LayerHead = 36;

		/// <summary>
		/// GameMaker 2022 put an effect's fields between a layer's head and its contents. Every tile layer votes: its size
		/// has to make sense for the room read one way or the other.
		/// </summary>
		private bool HasEffectFields()
		{
			if (effectFields is bool known)
				return known;
			tilesetEntries ??= PointerList("BGND");
			int with = 0, without = 0;
			foreach (long room in Rooms.Values)
			{
				if (with + without >= 40)
					break;
				foreach (uint e in LayerEntries(room))
				{
					if (I32(e + 8) != (int)RawLayerKind.Tiles)
						continue;
					if (TilesFit(e + LayerHead))
						without++;
					if (Bool(e + LayerHead) == (U32(e + LayerHead) == 1) && U32(e + LayerHead + 8) < 64 && TilesFit(AfterEffect(e + LayerHead)))
						with++;
				}
			}
			effectFields = with > without;
			return with > without;
		}

		private bool TilesFit(long a)
		{
			if (a + 12 > fs.Length)
				return false;
			int set = I32(a), w = I32(a + 4), h = I32(a + 8);
			return set >= -1 && set < tilesetEntries.Count && w is > 0 and < MaxTilesAcross && h is > 0 and < MaxTilesAcross && a + 12 + 4L * w * h <= fs.Length;
		}

		private long AfterEffect(long a) => a + 12 + 12L * U32(a + 8);

		private RawLayer ReadLayer(uint a)
		{
			var l = new RawLayer
			{
				Name = Str(U32(a)),
				Kind = (RawLayerKind)I32(a + 8),
				Depth = I32(a + 12),
				X = F32(a + 16),
				Y = F32(a + 20),
				SpeedX = F32(a + 24),
				SpeedY = F32(a + 28),
				Visible = Bool(a + 32),
			};
			long d = HasEffectFields() ? AfterEffect(a + LayerHead) : a + LayerHead;
			switch (l.Kind)
			{
				case RawLayerKind.Tiles:
					if (!TilesFit(d))
						throw new InvalidDataException($"Tile layer {l.Name} doesn't read right");
					l.Tileset = I32(d);
					l.TilesX = I32(d + 4);
					l.TilesY = I32(d + 8);
					l.Tiles = new uint[l.TilesX * l.TilesY];
					Buffer.BlockCopy(Bytes(d + 12, l.Tiles.Length * 4), 0, l.Tiles, 0, l.Tiles.Length * 4);
					break;
				case RawLayerKind.Instances:
					l.InstanceIds = PointersAt(d).ToArray();
					break;
				case RawLayerKind.Background:
					// visible, foreground, sprite, tiled across, tiled down, stretched, colour
					l.Visible &= Bool(d);
					l.Sprite = I32(d + 8);
					l.TileH = Bool(d + 12);
					l.TileV = Bool(d + 16);
					l.Stretch = Bool(d + 20);
					l.Color = U32(d + 24);
					break;
				case RawLayerKind.Assets:
					// (The first pointer is GameMaker 1's loose tiles)
					foreach (uint e in PointersAt(U32(d + 4)))
						l.Decals.Add(new RawDecal
						{
							Sprite = I32(e + 4),
							X = I32(e + 8),
							Y = I32(e + 12),
							ScaleX = F32(e + 16),
							ScaleY = F32(e + 20),
							Color = U32(e + 24),
							Speed = F32(e + 28),
							SpeedPerGameFrame = U32(e + 32) == 1,
							Frame = F32(e + 36),
							Rotation = F32(e + 40),
						});
					break;
			}
			return l;
		}
	}
}
