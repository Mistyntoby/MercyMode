using System;
using System.Collections;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MercyMode.DarkWorld;
using Terraria;
using Terraria.ID;

namespace MercyMode.Lab
{
	/// <summary>Lab scenarios for the Dark Fountain: room detection, the whole sequence, and walking in the Dark World.</summary>
	public partial class LabSystem
	{
		// A 20x8 room high above spawn, walls one tile thick, open sky all around it
		private const int RoomW = 20, RoomH = 8;
		private static int RoomLeft => Main.spawnTileX - RoomW / 2;
		private static int RoomTop => Main.spawnTileY - 80;

		private static void SetTile(int x, int y, ushort type)
		{
			// Set directly: a platform in mid-air has nothing to attach to, and PlaceTile would refuse it
			Tile tile = Main.tile[x, y];
			tile.ClearTile();
			tile.HasTile = true;
			tile.TileType = type;
		}

		private static void Clear(int x, int y) => Main.tile[x, y].ClearTile();

		/// <summary>Clears a big patch of sky, then rings the room with stone.</summary>
		private static void BuildRoom()
		{
			int l = RoomLeft, t = RoomTop;
			for (int x = l - 12; x < l + RoomW + 12; x++)
				for (int y = t - 12; y < t + RoomH + 12; y++)
					Clear(x, y);
			for (int x = l - 1; x <= l + RoomW; x++)
			{
				SetTile(x, t - 1, TileID.Stone);
				SetTile(x, t + RoomH, TileID.Stone);
			}
			for (int y = t - 1; y <= t + RoomH; y++)
			{
				SetTile(l - 1, y, TileID.Stone);
				SetTile(l + RoomW, y, TileID.Stone);
			}
		}

		private static void TearDownRoom()
		{
			int l = RoomLeft, t = RoomTop;
			for (int x = l - 12; x < l + RoomW + 12; x++)
				for (int y = t - 12; y < t + RoomH + 12; y++)
					Clear(x, y);
		}

		private static Point InRoom => new(RoomLeft + 3, RoomTop + RoomH - 2);

		/// <summary>/darkworld build: closed, breaks nothing, and unbuild leaves the place as it was.</summary>
		private IEnumerable DarkBuild()
		{
			DarkFountain.Reset();
			TearDownRoom();
			Vector2 oldPos = P.position;
			int l = RoomLeft, t = RoomTop, mid = l + RoomW / 2, floor = t + RoomH;
			try
			{
				P.velocity = Vector2.Zero;
				P.Bottom = new Vector2(mid * 16f + 8f, floor * 16f);
				// Something solid and a piece of furniture where the biggest room's walls would go
				SetTile(mid, floor, TileID.GoldBrick);
				SetTile(mid + 10, floor - 1, TileID.Chairs);
				string why = RoomBuilder.Build(P);
				Room r = RoomScanner.Scan(RoomScanner.StartFor(P));
				Log($"    built: {why ?? "ok"}, enclosed {r.Enclosed}, {r.Count} tiles, {r.Bounds}");
				Check(why == null && r.Enclosed, $"the built room isn't closed ({why} {r.Reason})");
				Check(r.Bounds.Width == 16, $"should have picked the smaller room beside the chair (width {r.Bounds.Width})");
				Check(Main.tile[mid, floor].TileType == TileID.GoldBrick, "the build replaced a block that was already there");
				Check(Main.tile[mid + 10, floor - 1].TileType == TileID.Chairs, "the build broke the chair");
				Check(RoomBuilder.Build(P) != null, "built a second room inside the first");
				int gone = RoomBuilder.Unbuild();
				int left = 0;
				for (int x = l - 12; x < l + RoomW + 12; x++)
					for (int y = t - 12; y < t + RoomH + 12; y++)
						if (Main.tile[x, y].HasTile)
							left++;
				Log($"    unbuilt {gone} tiles, {left} left");
				Check(left == 2, $"unbuild should leave only the brick and the chair ({left} tiles left)");
			}
			finally
			{
				TearDownRoom();
				P.position = oldPos;
			}
			yield return null;
		}

		private IEnumerable DarkRoom()
		{
			DarkFountain.Reset();
			BuildRoom();
			int l = RoomLeft, t = RoomTop;
			try
			{
				Room r = RoomScanner.Scan(InRoom);
				Log($"    plain room: enclosed={r.Enclosed} tiles={r.Count} {r.Reason}");
				Check(r.Enclosed && r.Count == RoomW * RoomH, $"a closed 20x8 room should be 160 tiles, got enclosed={r.Enclosed} {r.Count} ({r.Reason})");

				// A shelf of platforms in the middle doesn't split it
				for (int x = l + 5; x < l + 10; x++)
					SetTile(x, t + 4, TileID.Platforms);
				r = RoomScanner.Scan(InRoom);
				Check(r.Enclosed && r.Count == RoomW * RoomH && !r.PlatformsAsWalls, $"a platform shelf split the room ({r.Count} tiles, platforms as walls {r.PlatformsAsWalls})");

				// A hole in the wall: open to the sky
				Clear(l + RoomW, t + 3);
				r = RoomScanner.Scan(InRoom);
				Log($"    hole in the wall: enclosed={r.Enclosed} tiles={r.Count} \"{r.Reason}\"");
				Check(!r.Enclosed, "a room with a hole in its wall counted as closed");
				SetTile(l + RoomW, t + 3, TileID.Stone);

				// A gap in the floor plugged with platforms: closed, with platforms as walls
				Clear(l + 12, t + RoomH);
				Clear(l + 13, t + RoomH);
				r = RoomScanner.Scan(InRoom);
				Check(!r.Enclosed, "a gap in the floor counted as closed");
				SetTile(l + 12, t + RoomH, TileID.Platforms);
				SetTile(l + 13, t + RoomH, TileID.Platforms);
				r = RoomScanner.Scan(InRoom);
				Log($"    platform floor: enclosed={r.Enclosed} tiles={r.Count} platformsAsWalls={r.PlatformsAsWalls}");
				Check(r.Enclosed && r.PlatformsAsWalls, $"a platform-plugged floor should close the room with platforms as walls ({r.Reason})");
				Check(r.Count == RoomW * RoomH - 5, $"with platforms as walls the shelf tiles drop out: expected {RoomW * RoomH - 5}, got {r.Count}");
				SetTile(l + 12, t + RoomH, TileID.Stone);
				SetTile(l + 13, t + RoomH, TileID.Stone);
				for (int x = l + 5; x < l + 10; x++)
					Clear(x, t + 4);

				// A door in the left wall: closed counts as wall; open too, and it gets shut
				for (int y = t + RoomH - 3; y < t + RoomH; y++)
					Clear(l - 1, y);
				// Set by hand (a door is three tiles, framed top to bottom): PlaceTile's door placement is fussy
				for (int i = 0; i < 3; i++)
				{
					SetTile(l - 1, t + RoomH - 3 + i, TileID.ClosedDoor);
					Tile door = Main.tile[l - 1, t + RoomH - 3 + i];
					door.TileFrameX = 0;
					door.TileFrameY = (short)(18 * i);
				}
				Check(Main.tile[l - 1, t + RoomH - 2].HasTile && Main.tile[l - 1, t + RoomH - 2].TileType == TileID.ClosedDoor, "couldn't place the test door");
				r = RoomScanner.Scan(InRoom);
				Check(r.Enclosed && r.Count == RoomW * RoomH, $"a closed door should close the room ({r.Count}, {r.Reason})");
				Check(WorldGen.OpenDoor(l - 1, t + RoomH - 2, 1), "couldn't open the test door");
				r = RoomScanner.Scan(InRoom);
				Log($"    open door: enclosed={r.Enclosed} tiles={r.Count} openDoorTiles={r.OpenDoors.Count}");
				Check(r.Enclosed && r.OpenDoors.Count > 0, $"an open door should count as a wall and be listed ({r.Reason}, doors {r.OpenDoors.Count})");
				RoomScanner.CloseDoors(r);
				Check(Main.tile[l - 1, t + RoomH - 2].TileType == TileID.ClosedDoor, "the open door didn't shut");
				r = RoomScanner.Scan(InRoom);
				Check(r.Enclosed && r.Count == RoomW * RoomH, $"after the door shut the room should be whole again ({r.Count})");

				// Too big: the same room against a 100-tile cap
				Room big = RoomScanner.Scan(InRoom, maxTiles: 100);
				Check(!big.Enclosed && big.Reason.Contains("too big"), $"a room over the cap should be too big ({big.Reason})");
			}
			finally
			{
				TearDownRoom();
			}
			yield return null;
		}

		/// <summary>What's in the room picks the Dark World: a room furnished for each theme, and the near misses.</summary>
		private IEnumerable DarkTheme()
		{
			DarkFountain.Reset();
			Vector2 oldPos = P.position;
			int l = RoomLeft, t = RoomTop, floor = t + RoomH - 1;

			// Furniture goes down the way the game places it, so the frames and styles read back are real ones
			void Put(int x, int y, int type, int style = 0)
			{
				WorldGen.PlaceObject(x, y, type, mute: true, style: style);
				if (!Main.tile[x, y].HasTile || Main.tile[x, y].TileType != type)
					WorldGen.PlaceTile(x, y, type, mute: true, forced: true, style: style);
				Check(Main.tile[x, y].HasTile && Main.tile[x, y].TileType == type, $"couldn't place {TileID.Search.GetName(type)} {style} at {x - l},{y - t}");
			}
			void Item(int x, int y, int item)
			{
				Item i = ContentSamples.ItemsByType[item];
				Put(x, y, i.createTile, i.placeStyle);
			}
			void Flower(int x, int style)
			{
				SetTile(x, floor, TileID.Plants);
				Main.tile[x, floor].TileFrameX = (short)(style * 18);
			}
			// Wires and background walls too, which BuildRoom leaves alone
			void Wipe()
			{
				for (int x = l - 1; x <= l + RoomW; x++)
					for (int y = t - 1; y <= t + RoomH; y++)
						Main.tile[x, y].ClearEverything();
			}
			void Is(string what, DarkThemeKind want)
			{
				Room room = RoomScanner.Scan(InRoom);
				Check(room.Enclosed, $"{what}: the room isn't closed ({room.Reason})");
				DarkThemes.Reading r = DarkThemes.Read(room);
				string all = string.Join("; ", System.Linq.Enumerable.Select(Enum.GetValues<DarkThemeKind>(), k => r.Why(k) == "" ? "" : $"{k} {r.Points(k)} ({r.Why(k)}) "));
				Log($"    {what}: {r.Kind} {all}");
				Check(r.Kind == want, $"{what} should be {want}, got {r.Kind}");
				Wipe();
				BuildRoom();
			}

			try
			{
				BuildRoom();
				Is("empty room", DarkThemeKind.None);

				Item(l + 5, floor, ItemID.LogicGate_AND);
				Item(l + 6, floor, ItemID.LogicSensor_Sun);
				Item(l + 7, floor, ItemID.Timer1Second);
				Is("logic gate, sensor, timer", DarkThemeKind.Cyber);

				Item(l + 5, floor, ItemID.MartianSofa);
				Item(l + 9, floor, ItemID.MartianHolobookcase);
				Item(l + 13, floor, ItemID.MartianTable);
				Is("Martian furniture", DarkThemeKind.Cyber);

				for (int x = l; x < l + RoomW; x++)
					for (int y = t; y < t + 4; y++)
					{
						Tile wired = Main.tile[x, y];
						wired.RedWire = true;
					}
				Item(l + 5, floor, ItemID.Lever);
				Is("one lever, 80 wires", DarkThemeKind.None);

				Item(l + 5, floor, ItemID.Sofa);
				Item(l + 10, floor, ItemID.Fireplace);
				Is("sofa and fireplace", DarkThemeKind.TV);
				Item(l + 5, floor, ItemID.Sofa);
				Item(l + 10, floor, ItemID.EbonwoodSofa);
				Is("two sofas", DarkThemeKind.None);
				Item(l + 5, floor, ItemID.Bench);
				Item(l + 10, floor, ItemID.Fireplace);
				Is("bench and fireplace", DarkThemeKind.None);
				Item(l + 5, floor, ItemID.Fireplace);
				Item(l + 10, floor, ItemID.MusicBoxOverworldDay);
				Is("fireplace and music box, no sofa", DarkThemeKind.None);

				for (int i = 0; i < 6; i++)
					Flower(l + 5 + i, 10 + i);
				Is("six flowers", DarkThemeKind.Flower);
				for (int i = 0; i < 6; i++)
					Flower(l + 5 + i, i);
				Flower(l + 12, 8);
				Is("grass and a mushroom", DarkThemeKind.None);
				for (int i = 0; i < 6; i++)
				{
					SetTile(l + 5 + i, floor + 1, TileID.PlanterBox);
					SetTile(l + 5 + i, floor, TileID.BloomingHerbs);
				}
				Is("planter boxes of herbs", DarkThemeKind.Flower);
				for (int i = 0; i < 3; i++)
				{
					SetTile(l + 4 + i * 3, floor + 1, TileID.Grass);
					SetTile(l + 5 + i * 3, floor + 1, TileID.Grass);
					Item(l + 4 + i * 3, floor, ItemID.Sunflower);
				}
				Is("three sunflowers", DarkThemeKind.Flower);

				Item(l + 8, floor, ItemID.WoodenTable);
				Item(l + 6, floor, ItemID.WoodenChair);
				Is("table and one chair", DarkThemeKind.None);
				Item(l + 8, floor, ItemID.WoodenTable);
				Item(l + 6, floor, ItemID.WoodenChair);
				Item(l + 10, floor, ItemID.WoodenChair);
				Is("table and two chairs", DarkThemeKind.Card);
				for (int x = l; x < l + RoomW; x++)
					for (int y = t; y < t + RoomH; y++)
					{
						Tile back = Main.tile[x, y];
						back.WallType = WallID.Wood;
					}
				Item(l + 8, t + 4, ItemID.GoblinsPlayingPoker);
				Is("goblins playing poker", DarkThemeKind.Card);

				// Both: more of one wins, and an even split goes to the living room over the table
				Item(l + 3, floor, ItemID.Sofa);
				Item(l + 7, floor, ItemID.Fireplace);
				Item(l + 12, floor, ItemID.WoodenTable);
				Item(l + 10, floor, ItemID.WoodenChair);
				Item(l + 14, floor, ItemID.WoodenChair);
				Is("living room with a dining table", DarkThemeKind.TV);

				// The fountain keeps the room's answer for the whole trip
				Item(l + 12, floor, ItemID.LogicGate_AND);
				Item(l + 13, floor, ItemID.LogicSensor_Sun);
				Item(l + 14, floor, ItemID.Timer1Second);
				P.velocity = Vector2.Zero;
				P.Bottom = new Vector2((l + 5) * 16f, (t + RoomH) * 16f);
				string why = DarkFountain.BeginFillHere(P);
				Check(why == null, $"the fill didn't start ({why})");
				Check(DarkFountain.Theme == DarkThemeKind.Cyber, $"the fountain read the room as {DarkFountain.Theme}");
				yield return Until(() => DarkWorldSystem.Active, "the Dark World opening", 60 * 30);
				Check(DarkFountain.Theme == DarkThemeKind.Cyber && DarkWorldSystem.Map != null, "the theme got lost on the way in");
				yield return Until(() => DarkWorldSystem.Text != "", "landing", 60 * 20);
				Check(DarkWorldSystem.Text.Contains("machine"), $"wrong arrival text for Cyber World ({DarkWorldSystem.Text})");
				DarkFountain.Reset();
				Check(DarkFountain.Theme == DarkThemeKind.None, "the theme outlived the fountain");
			}
			finally
			{
				DarkFountain.Reset();
				TearDownRoom();
				Wipe();
				P.position = oldPos;
			}
			yield return null;
		}

		/// <summary>
		/// One fresh mouse click with whatever's in hand: Terraria's own right-click check, then whether the item may be
		/// used (all of Player.ItemCheck needs textures the lab doesn't have).
		/// </summary>
		private static void Click(bool right)
		{
			bool wasRelease = Main.mouseRightRelease;
			P.altFunctionUse = 0;
			P.controlUseItem = !right;
			P.controlUseTile = right;
			P.releaseUseItem = true;
			Main.mouseRightRelease = true;
			P.ItemCheck_ManageRightClickFeatures();
			if (right)
			{
				Check(P.altFunctionUse == 1, $"Terraria didn't take the right click as the knife's other use ({P.altFunctionUse})");
				P.altFunctionUse = 2;
			}
			Terraria.ModLoader.CombinedHooks.CanUseItem(P, P.HeldItem);
			P.controlUseItem = P.controlUseTile = false;
			P.altFunctionUse = 0;
			Main.mouseRightRelease = wasRelease;
		}

		private IEnumerable DarkFountainRun()
		{
			DarkFountain.Reset();
			BuildRoom();
			int l = RoomLeft, t = RoomTop;
			Vector2 oldPos = P.position;
			// In the air in the room's left half
			P.position = new Vector2((l + 5) * 16f, (t + 1) * 16f);
			P.velocity = Vector2.Zero;
			// Opened with a right click
			Item held = P.inventory[P.selectedItem];
			P.inventory[P.selectedItem] = new Item(Terraria.ModLoader.ModContent.ItemType<DarkKnife>());
			// Standing on the floor (or a plain left click) never opens a fountain
			Click(right: true);
			Check(DarkFountain.Phase == FountainPhase.None, "right click started the fountain without a jump");
			P.velocity = new Vector2(0f, -3f);
			Click(right: false);
			Check(DarkFountain.Phase == FountainPhase.None, "an ordinary stab in the air started the fountain");
			DarkFountain.LastSaid = "";
			Click(right: true);
			P.inventory[P.selectedItem] = held;
			P.velocity = Vector2.Zero;
			Check(DarkFountain.Phase != FountainPhase.None, $"right click with the knife in the air didn't start the fountain (said \"{DarkFountain.LastSaid}\")");
			Check(DarkFountain.Phase == FountainPhase.Hover, "should hang in the air first");
			float hoverY = P.position.Y;
			yield return Wait(20);
			Check(Math.Abs(P.position.Y - hoverY) < 1f, $"the player drifted while hanging ({P.position.Y - hoverY:0.0})");
			DarkFountain.LastSaid = "";
			var seen = new System.Collections.Generic.List<string>();
			for (int i = 0; i < 60 * 5 && DarkFountain.Phase is FountainPhase.Hover or FountainPhase.Plunge; i++)
			{
				if (i % 10 == 0)
					seen.Add($"{DarkFountain.Phase}@{P.Bottom.Y:0}");
				yield return null;
			}
			Log("    " + string.Join(" ", seen));
			Check(DarkFountain.Phase == FountainPhase.Stab, $"the knife should hit the floor (phase {DarkFountain.Phase}, feet {P.Bottom.Y}, said \"{DarkFountain.LastSaid}\")");
			float floor = (t + RoomH) * 16f;
			Log($"    landed at feet y {P.Bottom.Y}, floor {floor}, stab tile {DarkFountain.StabTile}");
			Check(Math.Abs(P.Bottom.Y - floor) <= 1f, $"the stab should be on the floor (feet {P.Bottom.Y}, floor {floor})");
			Check(DarkQuiet.Level > 0.9f, $"the music should only start fading at the stab (level {DarkQuiet.Level:0.00})");
			Check(DarkFountain.StabTile.Y == t + RoomH, $"the stab tile should be the floor row ({DarkFountain.StabTile})");

			yield return Until(() => DarkFountain.Phase == FountainPhase.Flood, "the flood starting", 60 * 15);
			Check(DarkQuiet.Level <= 0f, $"the music should have faded out by the flood (level {DarkQuiet.Level:0.00})");
			Check(DarkQuiet.Blocks(Terraria.Audio.SoundType.Sound, inWorld: true), "world sounds should be held back once it's quiet");
			Check(DarkFountain.OutsideDark >= 1f, $"the world outside should be dark by the flood ({DarkFountain.OutsideDark:0.00})");
			Check(DarkFountain.OverPlayer <= 0f, "the player should still be in front of the darkness as the flood starts");
			// Halfway: the ceiling over the crack is dark, the far bottom corner isn't yet
			Point overhead = new(DarkFountain.StabTile.X, t);
			Point farFloor = new(l + RoomW - 1, t + RoomH - 1);
			yield return Wait(60);
			Log($"    1s into the flood: ceiling {DarkFountain.Fill(overhead):0.00}, far floor corner {DarkFountain.Fill(farFloor):0.00}");
			Check(DarkFountain.Fill(overhead) >= 1f && DarkFountain.Fill(farFloor) <= 0f, "the darkness should gather along the ceiling and come down");
			yield return Until(() => DarkFountain.Phase == FountainPhase.Full, "the room filling", 60 * 10);
			int notFull = 0;
			foreach (Point tile in DarkFountain.Room.Tiles)
				if (DarkFountain.Fill(tile) < 1f)
					notFull++;
			Check(notFull == 0, $"{notFull} tiles weren't dark when the room was full");
			Check(DarkFountain.Room.Count == RoomW * RoomH, $"the fill should cover the room exactly ({DarkFountain.Room.Count})");

			Check(DarkFountain.OverPlayer >= 1f, "the full room's darkness should cover the player");
			yield return Until(() => DarkFountain.Phase == FountainPhase.FadeOut, "the walls going dark", 60 * 5);
			Check(DarkFountain.AllDark >= 1f, "nothing should show by the time the Dark World opens");
			DarkWorldSystem.NextPlace = new DarkPlace("test", new[] { TextMap.Test() });
			yield return Until(() => DarkWorldSystem.Active, "the Dark World opening", 60 * 5);
			// The fall, then the arrival text, then walk
			Check(DarkFall.Active && DarkFall.Cover >= 1f, "should be falling, with the Dark World still hidden");
			Check(DarkWorldSystem.Text == "", "no text until they've landed");
			int fell = 0;
			while (DarkFall.Active && fell++ < 60 * 20)
				yield return null;
			Log($"    fell for {fell / 60f:0.0}s");
			Check(!DarkFall.Active && fell > 60 * 8, $"the fall should play out in full the first time ({DarkFall.State})");
			yield return Wait(15);
			yield return Press(Keys.Z);
			Check(DarkWorldSystem.Text != "", "Z shouldn't close the text box while it's still typing");
			yield return Press(Keys.X);
			yield return Press(Keys.Z);
			Check(DarkWorldSystem.Text == "", "Z should close the text box once X has finished the line");
			// The world runs on behind the Dark World: an enemy on top of the player mustn't open a battle over it
			NPC zombie = Main.npc[NPC.NewNPC(P.GetSource_FromThis(), (int)P.Center.X, (int)P.Center.Y, NPCID.Zombie)];
			zombie.Center = P.Center;
			Check(!Battle.BattleSystem.CanStart(zombie, P, ignoreGrace: true), "a battle could start inside the Dark World");
			Battle.BattleSystem.TryStart(zombie, P, "hotkey");
			yield return Wait(30);
			Check(!Battle.BattleSystem.Active && DarkWorldSystem.Active, "a battle opened on top of the Dark World");
			zombie.active = false;
			// Keys set in a step apply from the next tick's update: set them, let a tick pass, then measure exactly N ticks
			down.Add(Keys.Right);
			yield return null;
			Vector2 start = DarkWorldSystem.Pos;
			yield return Wait(30);
			down.Clear();
			float walked = DarkWorldSystem.Pos.X - start.X;
			Log($"    walked right {walked:0} px in 30 ticks");
			Check(walked == 30f, $"walking should be 1 px a tick (moved {walked:0.0} in 30)");
			// Diagonals move at full speed on both axes, like Deltarune
			yield return Wait(2);
			down.Add(Keys.Left);
			down.Add(Keys.Up);
			yield return null;
			start = DarkWorldSystem.Pos;
			yield return Wait(10);
			down.Clear();
			float mx = start.X - DarkWorldSystem.Pos.X, my = start.Y - DarkWorldSystem.Pos.Y;
			Check(Math.Abs(mx - my) < 0.5f && mx == 10f, $"diagonal should be 1 px a tick each way (moved {mx:0.0}, {my:0.0})");
			// Left and right together: left wins
			DarkWorldSystem.Pos = new Vector2(300f, 158f);
			down.Add(Keys.Left);
			down.Add(Keys.Right);
			yield return Wait(10);
			down.Clear();
			yield return Wait(2);
			Check(DarkWorldSystem.Pos.X < 300f && DarkWorldSystem.Walk.Facing == DarkWalk.Way.Left, $"left should beat right (x {DarkWorldSystem.Pos.X})");
			// Running: 3 px a frame for 11 frames, 4 for 50, then 4.5 (one frame either way, for when the keys were seen)
			DarkWorldSystem.Pos = new Vector2(90f, 158f);
			down.Add(Keys.Right);
			down.Add(Keys.X);
			yield return Wait(141);
			float ran = DarkWorldSystem.Pos.X - 90f;
			Log($"    ran {ran:0.0} px in 141 ticks, {DarkWorldSystem.Walk.RunFrames} frames");
			Check(ran >= 268f && ran <= 279f, $"a run should cover about 273 px in 70 frames ({ran:0.0})");
			yield return Wait(60);
			Check(DarkWorldSystem.Walk.RunFrames == 0 && !DarkWorldSystem.Walk.Moving, "running into a wall should end the run");
			down.Clear();
			yield return Wait(2);
			// A pillar's corner, 1.5 px in the way: slip round it. In the middle of it: stop.
			DarkWorldSystem.Pos = new Vector2(150.5f, 121.5f);
			down.Add(Keys.Right);
			yield return Wait(40);
			down.Clear();
			Check(DarkWorldSystem.Pos.X > 180f && DarkWorldSystem.Pos.Y <= 120f, $"should have slipped round the pillar's corner ({DarkWorldSystem.Pos})");
			yield return Wait(2);
			DarkWorldSystem.Pos = new Vector2(140f, 135f);
			down.Add(Keys.Right);
			yield return Wait(40);
			down.Clear();
			Check(DarkWorldSystem.Pos == new Vector2(150.5f, 135f), $"should have stopped flat against the pillar ({DarkWorldSystem.Pos})");
			yield return Wait(2);
			// Along a wall with a diagonal held: slides
			DarkWorldSystem.Pos = new Vector2(100f, 118f);
			down.Add(Keys.Left);
			down.Add(Keys.Down);
			yield return Wait(60);
			down.Clear();
			Check(DarkWorldSystem.Pos.X == 89.5f && DarkWorldSystem.Pos.Y > 165f, $"should have slid down the west wall ({DarkWorldSystem.Pos})");
			yield return Wait(2);
			// Everywhere at random: never inside anything
			var random = new Random(7);
			Keys[] arrows = { Keys.Left, Keys.Right, Keys.Up, Keys.Down, Keys.X };
			for (int i = 0; i < 150; i++)
			{
				down.Clear();
				foreach (Keys k in arrows)
					if (random.Next(5) < 2)
						down.Add(k);
				yield return Wait(random.Next(4, 30));
				Check(!DarkWorldSystem.Map.Blocked(DarkWorldSystem.Box(DarkWorldSystem.Pos)), $"the player ended up inside a wall ({DarkWorldSystem.Pos})");
			}
			down.Clear();
			yield return Wait(2);

			// Out through the fountain: stand under it, Z
			DarkWorldSystem.Pos = new Vector2(10 * DarkMap.Tile + 10f, 2 * DarkMap.Tile + 14f);
			Check(((TextMap)DarkWorldSystem.Map).At(DarkWorldSystem.Pos + new Vector2(0f, -16f)) == 'F', "the test map's fountain moved");
			// (Z only reaches the way they face)
			down.Add(Keys.Up);
			yield return Wait(4);
			down.Clear();
			yield return Wait(2);
			yield return Press(Keys.Z);
			Check(!DarkWorldSystem.Active, "Z at the fountain should leave the Dark World");
			Check(DarkQuiet.Level < 0.1f, "it should still have been quiet inside the Dark World");
			yield return Until(() => DarkFountain.Phase == FountainPhase.Drain && DarkFountain.Age >= DarkFountain.DrainTicks - 1, "the darkness draining away", 60 * 5);
			Check(DarkFountain.OutsideDark <= 0.05f, $"the outside should be back before it's over ({DarkFountain.OutsideDark:0.00})");
			yield return Until(() => DarkFountain.Phase == FountainPhase.None, "the darkness being gone", 60 * 5);
			Check(Math.Abs(P.Bottom.Y - floor) <= 1f, "the player should be back where they stabbed");
			yield return Wait(DarkQuiet.InTicks);
			Check(DarkQuiet.Level >= 1f, $"the music should be back ({DarkQuiet.Level:0.00})");
			TearDownRoom();
			P.position = oldPos;
		}
	}
}
