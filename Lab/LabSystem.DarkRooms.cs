using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MercyMode.Battle;
using MercyMode.DarkWorld;
using MercyMode.Deltarune;

namespace MercyMode.Lab
{
	/// <summary>Lab scenarios for the Dark World's rooms: walking through the original map, and reading GameMaker rooms.</summary>
	public partial class LabSystem
	{
		/// <summary>Walks toward a spot, across then up or down, until there, stuck or in another room.</summary>
		private IEnumerable WalkTo(float x, float y)
		{
			DarkMap room = DarkWorldSystem.Map;
			Vector2 last = new(-1f);
			int still = 0;
			for (int i = 0; i < 60 * 20 && DarkWorldSystem.Map == room && still < 40; i++)
			{
				Vector2 d = new Vector2(x, y) - DarkWorldSystem.Pos;
				down.Clear();
				if (Math.Abs(d.X) > 2f)
					down.Add(d.X > 0f ? Keys.Right : Keys.Left);
				else if (Math.Abs(d.Y) > 2f)
					down.Add(d.Y > 0f ? Keys.Down : Keys.Up);
				else
					break;
				still = DarkWorldSystem.Pos == last ? still + 1 : 0;
				last = DarkWorldSystem.Pos;
				yield return null;
			}
			down.Clear();
			yield return Wait(DarkWorldSystem.DoorTicks * 2);
		}

		/// <summary>The original map: its rooms fit together, and it can be walked from the landing to the fountain and out.</summary>
		private IEnumerable DarkWalkThrough()
		{
			DarkFountain.Reset();
			DarkFoes.Off = true;
			DarkPlace place = TextMap.Original();
			List<string> wrong = place.Problems();
			Check(wrong.Count == 0, "the original map: " + string.Join("; ", wrong));
			Check(DarkRoute.Exists(place, out string how), $"there's no way through the original map to its fountain: {how}");
			Log("    " + how);
			DarkWorldSystem.NextPlace = place;
			string why = DarkFountain.EnterDirectly(P);
			Check(why == null, $"couldn't enter ({why})");
			yield return Until(() => !DarkFall.Active, "landing", 60 * 20);
			yield return Wait(15);
			yield return Press(Keys.X);
			yield return Press(Keys.Z);
			Check(DarkWorldSystem.Text == "" && DarkWorldSystem.Map.Name == "landing", $"should be standing in the landing ({DarkWorldSystem.Map.Name}, \"{DarkWorldSystem.Text}\")");

			yield return WalkTo(395f, 130f);
			Check(DarkWorldSystem.Map.Name == "field", $"the landing's east side should lead to the field ({DarkWorldSystem.Map.Name}, {DarkWorldSystem.Pos})");
			Check(DarkWorldSystem.Pos.X < 60f, $"should come into the field at its west side ({DarkWorldSystem.Pos})");
			// Standing in the doorway's arrival spot doesn't bounce them back
			yield return Wait(60);
			Check(DarkWorldSystem.Map.Name == "field", "bounced straight back to the landing");
			// Back and forth once
			yield return WalkTo(5f, 125f);
			Check(DarkWorldSystem.Map.Name == "landing" && DarkWorldSystem.Pos.X > 340f, $"the field's west side should lead back ({DarkWorldSystem.Map.Name}, {DarkWorldSystem.Pos})");
			yield return WalkTo(395f, 130f);
			// Through the gap in the middle, between the pillars, out the east side
			yield return WalkTo(DarkWorldSystem.Pos.X, 117f);
			yield return WalkTo(440f, 117f);
			yield return WalkTo(440f, 150f);
			yield return WalkTo(795f, 150f);
			Check(DarkWorldSystem.Map.Name == "fountain", $"the field's east side should lead to the fountain ({DarkWorldSystem.Map.Name}, {DarkWorldSystem.Pos})");
			yield return WalkTo(200f, 180f);
			yield return WalkTo(200f, 74f);
			down.Add(Keys.Up);
			yield return Wait(4);
			down.Clear();
			yield return Wait(2);
			yield return Press(Keys.Z);
			Check(!DarkWorldSystem.Active, $"Z at the great fountain should leave ({DarkWorldSystem.Pos})");
			yield return Until(() => DarkFountain.Phase == FountainPhase.None, "being back", 60 * 5);

			// The same way found by itself (what the demo video uses), with a ride and a slide of our own in the field
			DarkMap field = place.Rooms["field"];
			field.Slides.Add(new RectangleF(500f, 100f, 20f, 20f));
			field.Rides.Add(new DarkRide(new Vector2(130f, 90f), new Vector2(560f, 60f), new Vector2(60f, 117f), new Vector2(560f, 150f)));
			DarkWorldSystem.NextPlace = place;
			Check(DarkFountain.EnterDirectly(P) == null, "couldn't enter again");
			yield return PlayThrough(3);
			Check(field.Rides[0].Board != field.Rides[0].Lowest, "the way through should have taken the ride");
		}

		/// <summary>
		/// The real Cyber World, on a PC that has Deltarune: it reads, fits together, and can be walked to the fountain.
		/// Without the game there's nothing to check.
		/// </summary>
		private IEnumerable DarkCyber()
		{
			string install = InstallFinder.FindDeltarune();
			if (install == null)
			{
				Log("    SKIPPED: Deltarune isn't on this machine");
				yield break;
			}
			DarkFoes.Off = true;
			CyberWorld.Load(InstallFinder.FindDataFiles(install));
			Log($"    {CyberWorld.Status}");
			Check(CyberWorld.Place != null, $"Cyber World didn't load: {CyberWorld.Status}");
			foreach (DarkMap m in CyberWorld.Place.Rooms.Values)
			{
				if (m is RoomMap r)
					Log($"    {m.Name}: {m.PixelW}x{m.PixelH}, {r.WallCount} walls, {r.TileLayerCount} tile layers, {r.PropCount} props, {m.Things.Count} things, missing [{string.Join(", ", r.Missing)}]");
				Check(m.Music == null || CyberWorld.MusicPath(m.Music.File) != null, $"{m.Name}: no {m.Music?.File}");
			}
			Check(DarkRoute.Exists(CyberWorld.Place, out string how), $"there's no way from the start to the fountain: {how}");
			Log("    " + how);
			foreach (DarkMap m in CyberWorld.Place.Rooms.Values)
			{
				List<Vector2> spots = DarkFoes.Spots(m, m.Foes.Count);
				Log($"    {m.Name}: {spots.Count} of {m.Foes.Count} enemies at {string.Join(", ", spots)}");
				Check(m.Foes.Count == 0 || spots.Count > 0, $"{m.Name}: nowhere to put its enemies");
				Check(spots.TrueForAll(s => DarkFoe.CanStand(m, s)), $"{m.Name}: an enemy starts inside something");
				foreach (DarkThing t in m.Things)
				{
					foreach (string text in new[] { t.Text, t.More })
						Check(DrDraw.WrapColumns(text, DrDraw.WriterColumns).Split('\n').Length <= 3, $"{m.Name}: too long for the box: {text}");
					var beside = DarkRoute.Beside(m, t);
					Log($"      {t.Kind} at {t.Box.X},{t.Box.Y}: {(beside == null ? "OUT OF REACH" : beside.ToString())}");
					Check(beside != null, $"{m.Name}: nobody can get to the {t.Kind} at {t.Box.X},{t.Box.Y}");
				}
			}

			foreach (DarkMap m in CyberWorld.Place.Rooms.Values)
			{
				DarkBits.ComeIn(m);
				Check(DarkBits.OnFloor, $"{m.Name}: a skitter in a wall");
				Log($"    {m.Name}: {DarkBits.Count} skitters");
			}

			// The maze's teacup, there and back
			DarkMap maze = CyberWorld.Place.Rooms["room_dw_cyber_battle_maze_1"];
			DarkRide ride = maze.Rides[0];
			Vector2 board = ride.Board, land = ride.Land;
			DarkWorldSystem.NextPlace = new DarkPlace(maze.Name, CyberWorld.Place.Rooms.Values);
			maze.Start = board;
			Check(DarkFountain.EnterDirectly(P) == null, "couldn't enter");
			yield return Until(() => !DarkFall.Active, "landing", 60 * 20);
			yield return Wait(15);
			yield return Press(Keys.X);
			yield return Press(Keys.Z);
			yield return Press(Keys.Z);
			Check(ride.Riding, "Z beside the teacup should start the ride");
			yield return Until(() => !ride.Riding, "the ride", 60 * 20);
			yield return null;
			Check(Vector2.Distance(DarkWorldSystem.Pos, land) < 1f, $"the teacup should land at {land} ({DarkWorldSystem.Pos})");
			yield return Press(Keys.Z);
			yield return Until(() => !ride.Riding, "the ride back", 60 * 20);
			yield return null;
			Check(Vector2.Distance(DarkWorldSystem.Pos, board) < 1f, $"and back at {board} ({DarkWorldSystem.Pos})");
			DarkWorldSystem.Exit();
			yield return Until(() => DarkFountain.Phase == FountainPhase.None, "being back", 60 * 5);

			// The bullet room's: up with the teacup, down the slide without it, and it comes back for them
			DarkMap bullets = CyberWorld.Place.Rooms["room_dw_cyber_music_bullet"];
			ride = bullets.Rides[0];
			ride.Wait(ride.Lowest);
			board = ride.Board;
			DarkWorldSystem.NextPlace = new DarkPlace(bullets.Name, CyberWorld.Place.Rooms.Values);
			bullets.Start = board;
			Check(DarkFountain.EnterDirectly(P) == null, "couldn't enter the bullet room");
			yield return Until(() => !DarkFall.Active, "landing", 60 * 20);
			yield return Wait(15);
			yield return Press(Keys.X);
			yield return Press(Keys.Z);
			yield return Press(Keys.Z);
			yield return Until(() => !ride.Riding && ride.Board != board, "the ride up", 60 * 20);
			int walk = 0;
			foreach (object o in DarkRoute.WalkTo(board))
			{
				walk++;
				yield return o;
			}
			Log($"    down the slide and back to the teacup in {walk / 60f:0.0}s");
			Check(Vector2.Distance(DarkWorldSystem.Pos, board) < 4f, $"the slide should have led back down to {board} ({DarkWorldSystem.Pos})");
			yield return Until(() => ride.InReach(DarkWorldSystem.Pos), "the teacup to come back", 60 * 10);
			DarkWorldSystem.Exit();
			yield return Until(() => DarkFountain.Phase == FountainPhase.None, "being back", 60 * 5);

			// And the whole way, on the keys
			Check(DarkFountain.EnterDirectly(P) == null, "couldn't enter again");
			yield return PlayThrough(CyberWorld.Place.Rooms.Count);
		}

		/// <summary>From the landing, all the way to the fountain and out.</summary>
		private IEnumerable PlayThrough(int roomCount)
		{
			yield return Until(() => !DarkFall.Active, "landing", 60 * 20);
			yield return Wait(15);
			yield return Press(Keys.X);
			yield return Press(Keys.Z);
			int ticks = 0;
			foreach (object o in DarkRoute.Play(0))
			{
				ticks++;
				yield return o;
			}
			Log($"    walked {string.Join(", ", DarkRoute.Went)} in {ticks / 60f:0}s");
			Check(DarkRoute.Went.Count == roomCount, $"stopped in {DarkWorldSystem.Map.Name} at {DarkWorldSystem.Pos}");
			yield return Wait(2);
			yield return Press(Keys.Z);
			Check(!DarkWorldSystem.Active, $"Z at the fountain should leave ({DarkWorldSystem.Map.Name}, {DarkWorldSystem.Pos})");
			yield return Until(() => DarkFountain.Phase == FountainPhase.None, "being back", 60 * 5);
		}

		// ---------------------------------------------------------------- a made-up data.win

		/// <summary>
		/// Writes a tiny GameMaker data file from scratch, so reading rooms can be tested without Deltarune. It only proves
		/// the reader agrees with this layout; that real files have it is checked on a PC with the game.
		/// </summary>
		private sealed class FakeData
		{
			private readonly MemoryStream ms = new();
			private readonly BinaryWriter w;
			private readonly Dictionary<string, uint> strings = new();
			private readonly List<(long at, string s)> wanted = new();
			public readonly bool Newer;

			public FakeData(bool newer)
			{
				Newer = newer;
				w = new BinaryWriter(ms);
				w.Write(Encoding.ASCII.GetBytes("FORM"));
				w.Write(0);
			}

			public uint Here => (uint)ms.Position;
			public void I(params int[] v) { foreach (int x in v) w.Write(x); }
			public void F(params float[] v) { foreach (float x in v) w.Write(x); }
			public void L(long v) => w.Write(v);
			public void H(params int[] v) { foreach (int x in v) w.Write((ushort)x); }
			public void S(string s) { wanted.Add((ms.Position, s)); w.Write(0); }
			public void Raw(byte[] b) => w.Write(b);

			public void Patch(long at, uint v)
			{
				long back = ms.Position;
				ms.Position = at;
				w.Write(v);
				ms.Position = back;
			}

			/// <summary>A counted pointer list whose entries follow it.</summary>
			public void List(params Action[] entries)
			{
				I(entries.Length);
				long at = ms.Position;
				foreach (Action _ in entries)
					I(0);
				for (int i = 0; i < entries.Length; i++)
				{
					Patch(at + 4 * i, Here);
					entries[i]();
				}
			}

			/// <summary>A pointer to something written later: returns what to call when it's here.</summary>
			public Action Pointer()
			{
				long at = ms.Position;
				I(0);
				return () => Patch(at, Here);
			}

			public void Chunk(string name, Action contents)
			{
				w.Write(Encoding.ASCII.GetBytes(name));
				long at = ms.Position;
				I(0);
				contents();
				Patch(at, (uint)(ms.Position - at - 4));
			}

			public void Save(string path)
			{
				Chunk("STRG", () =>
				{
					foreach ((long at, string s) in wanted)
					{
						if (!strings.TryGetValue(s, out uint p))
						{
							I(s.Length);
							strings[s] = p = Here;
							Raw(Encoding.ASCII.GetBytes(s + "\0"));
						}
						Patch(at, p);
					}
				});
				Patch(4, (uint)(ms.Length - 8));
				File.WriteAllBytes(path, ms.ToArray());
			}
		}

		/// <summary>
		/// One 160 x 120 room (80 x 60 on the map): a tile layer with a turned tile, a wall down the left, a slope, a door,
		/// a chest and a picture. <paramref name="newer"/>: GameMaker 2022's extra fields.
		/// </summary>
		private static void WriteFakeRoom(string path, bool newer)
		{
			var d = new FakeData(newer);
			var frames = new List<Action>();
			// A sheet of 4 columns of 4 x 4 tiles with a border of 2: 32 x 8, on a 64 x 64 page
			void Tpag(int x, int y, int w, int h) => d.H(x, y, w, h, 0, 0, w, h, w, h, 0);
			void Sprite(string name, int w, int h, bool precise)
			{
				d.S(name);
				d.I(w, h, 0, w - 1, h - 1, 0, 0, 0, 0, 0, precise ? 1 : 0, 0, 0);
				d.I(1);
				frames.Add(d.Pointer());
			}
			void Object(string name, int sprite, bool visible, int parent)
			{
				d.S(name);
				d.I(sprite, visible ? 1 : 0);
				if (newer)
					d.I(1);
				d.I(0, 0, 0, parent, -1);
			}
			d.Chunk("SPRT", () => d.List(
				() => Sprite("spr_block", 20, 20, false),
				() => Sprite("spr_slope", 20, 20, true),
				() => Sprite("spr_chest", 20, 20, false)));
			Action sheet = null;
			d.Chunk("BGND", () => d.List(() =>
			{
				d.S("bg_test");
				d.I(0, 0, 0);
				sheet = d.Pointer();
				d.I(2, 4, 4, 2, 2, 4, 2, 4, 0);
				d.L(100_000);
				// Two frames each; tile 3 swaps with tile 2
				d.I(0, 0, 1, 1, 2, 2, 3, 2);
			}));
			d.Chunk("OBJT", () => d.List(
				() => Object("obj_solid", 0, false, -100),
				() => Object("obj_slope", 1, false, 0),
				() => Object("obj_door", 0, false, -100),
				() => Object("obj_marker", 0, false, -100),
				() => Object("obj_chest", 2, true, -100)));
			d.Chunk("ROOM", () => d.List(() =>
			{
				d.S("room_test");
				d.S("");
				d.I(160, 120, 30, 0, 0x102030, 1, -1, 0);
				Action backs = d.Pointer(), views = d.Pointer(), objects = d.Pointer(), tiles = d.Pointer();
				d.I(1, 0, 0, 160, 120);
				d.F(0f, 10f, 0.1f);
				Action layers = d.Pointer(), sequences = d.Pointer();
				backs(); views(); tiles(); sequences();
				d.I(0);
				void Placed(int id, int obj, int x, int y, float sx, float sy)
				{
					d.I(x, y, obj, id, -1);
					d.F(sx, sy, 1f);
					d.I(0, -1);
					d.F(0f);
					d.I(-1);
				}
				objects();
				d.List(
					() => Placed(100, 0, 0, 0, 1f, 6f),
					() => Placed(101, 1, 80, 40, 2f, 2f),
					() => Placed(102, 2, 150, 0, 0.5f, 6f),
					() => Placed(103, 3, 50, 80, 1f, 1f),
					() => Placed(104, 4, 60, 100, 1f, 1f));
				void Head(string name, int kind, int depth)
				{
					d.S(name);
					d.I(1, kind, depth);
					d.F(0f, 0f, 0f, 0f);
					d.I(1);
					if (newer)
						d.I(0, 0, 0);
				}
				layers();
				d.List(
					() =>
					{
						Head("Objects", 2, 100);
						d.I(5, 100, 101, 102, 103, 104);
					},
					() =>
					{
						Head("Floor", 4, 1000);
						d.I(0, 40, 30);
						for (int i = 0; i < 40 * 30; i++)
							d.I(i == 41 ? unchecked((int)(3 | DataWin.TileRotate | DataWin.TileMirror)) : 1);
					},
					() =>
					{
						Head("Pictures", 3, 500);
						Action old = d.Pointer(), pictures = d.Pointer();
						d.I(0, 0, 0, 0);
						old();
						d.I(0);
						pictures();
						d.List(() =>
						{
							d.S("graphic_1");
							d.I(2, 30, 40);
							d.F(2f, 2f);
							d.I(-1);
							d.F(1f);
							d.I(1);
							d.F(0f, 0f);
						});
					});
			}));
			d.Chunk("TPAG", () =>
			{
				sheet();
				Tpag(0, 0, 32, 8);
				frames[0]();
				Tpag(0, 8, 20, 20);
				frames[1]();
				Tpag(20, 8, 20, 20);
				frames[2]();
				Tpag(40, 8, 20, 20);
			});
			d.Chunk("TXTR", () => d.List(() =>
			{
				d.I(0, 0);
				Action image = d.Pointer();
				image();
				d.Raw(Encoding.ASCII.GetBytes("fioq"));
				d.H(64, 64);
				d.I(64 * 64 * 5);
				for (int y = 0; y < 64; y++)
					for (int x = 0; x < 64; x++)
					{
						// The slope: solid under its diagonal, from the bottom left to the top right
						bool clear = x is >= 20 and < 40 && y is >= 8 and < 28 && x - 20 + (y - 8) < 19;
						d.Raw(new byte[] { 0xff, (byte)(x * 4), (byte)(y * 4), 0, clear ? (byte)0 : (byte)255 });
					}
			}));
			d.Save(path);
		}

		private IEnumerable DarkReader()
		{
			string path = Path.Combine(Path.GetTempPath(), $"mercymode-lab-{Environment.ProcessId}.win");
			var solid = new HashSet<string> { "obj_solid" };
			// (The player's corner: their feet are 19 across and 76 down from it)
			var plan = new RoomPlan { Room = "room_test", Start = new Point(41, 4) };
			plan.Doors.Add((new Rectangle(150, 0, 10, 120), "room_test", "A"));
			plan.Markers["A"] = new Point(31, 4);
			plan.Looks["obj_chest"] = new ObjectLook { Kind = ThingKind.Look, Text = "* (A chest.)" };
			try
			{
				foreach (bool newer in new[] { false, true })
				{
					WriteFakeRoom(path, newer);
					using var data = new DataWin(path);
					RawRoom room = data.ReadRoom("room_test");
					string which = newer ? "2022 layout" : "older layout";
					Log($"    {which}: {room.Width}x{room.Height}, layers {string.Join(", ", room.Layers.ConvertAll(l => $"{l.Name} {l.Kind} {l.Depth}"))}, {room.Instances.Count} objects");
					Check(room.Width == 160 && room.Height == 120 && room.Instances.Count == 5, $"{which}: the room read wrong");
					Check(room.Layers.Count == 3 && room.Layers[0].Name == "Floor" && room.Layers[2].Name == "Objects", $"{which}: layers should be furthest back first");
					Check(room.Layers[0].TilesX == 40 && (room.Layers[0].Tiles[41] & DataWin.TileIndex) == 3, $"{which}: tiles read wrong");
					Check(data.Object(1).Name == "obj_slope" && data.IsA(1, solid) && !data.IsA(2, solid), $"{which}: what descends from what read wrong");

					RawTileset set = data.ReadTileset(0);
					uint turned = room.Layers[0].Tiles[41];
					Check(set.TileW == 4 && set.Columns == 4 && Math.Abs(set.FrameSeconds - 0.1) < 0.001, $"{which}: the tileset read wrong");
					Check(RoomMap.Source(set, 0, 0) == null, "tile 0 is always empty");
					Check(RoomMap.Source(set, turned, 0) == new Rectangle(26, 2, 4, 4) && RoomMap.Source(set, turned, 1) == new Rectangle(18, 2, 4, 4), $"{which}: tile 3 is in the wrong place ({RoomMap.Source(set, turned, 0)})");
					Check(RoomMap.Turned(turned) == (MathHelper.PiOver2, SpriteEffects.FlipHorizontally), "a mirrored, turned tile");

					DarkPlace place = CyberWorld.Read(data, new[] { plan }, solid, out string problem);
					Check(place != null, $"{which}: {problem}");
					var map = (RoomMap)place.Rooms["room_test"];
					Log($"    {map.WallCount} walls, {map.TileLayerCount} tile layers, {map.PropCount} props, {map.Exits.Count} exits");
					Check(map.PixelW == 80f && map.WallCount == 2 && map.TileLayerCount == 1 && map.PropCount == 2, $"{which}: the map has the wrong pieces");
					Check(map.Blocked(new RectangleF(5f, 30f, 4f, 4f)) && !map.Blocked(new RectangleF(10f, 30f, 4f, 4f)), "the left wall is 10 wide");
					// The slope is over 40..60, 20..40: open above its diagonal, solid under
					Check(!map.Blocked(new RectangleF(41f, 21f, 4f, 4f)) && map.Blocked(new RectangleF(54f, 34f, 4f, 4f)), "a slope should only be solid under its diagonal");
					Check(map.Blocked(new RectangleF(-1f, 30f, 4f, 4f)), "outside the room should be solid");
					Check(map.ExitAt(new RectangleF(76f, 30f, 4f, 4f))?.Arrival == "A" && map.Arrivals["A"] == new Vector2(25f, 40f), "the door or its marker is wrong");
					Check(map.Nearest(new RectangleF(30f, 45f, 10f, 10f), new Vector2(35f, 50f))?.Text == "* (A chest.)", "the chest isn't where it should be");

					plan.Room = "room_gone";
					Check(CyberWorld.Read(data, new[] { plan }, solid, out problem) == null && problem.Contains("room_gone"), "a missing room should mean no Cyber World at all");
					plan.Room = "room_test";
				}
			}
			finally
			{
				File.Delete(path);
			}
			yield return null;
		}
	}
}
