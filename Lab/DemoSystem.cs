using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MercyMode.Battle;
using Phase = MercyMode.Battle.BattleSystem.Phase;
using MercyMode.DarkWorld;
using MercyMode.DarkWorld.Chapters;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MercyMode.Lab
{
	/// <summary>
	/// Plays a scripted demo in the windowed lab for screen recordings, when the game is started with MERCYMODE_DEMO set
	/// (MERCYMODE_DEMO=darkworld, fall for the way in, seal for a room that stays dark and its fountain being sealed, cyber for a walk through Cyber World, foes for its enemies and everything Z works on, chapters for stills of every chapter (demo-*.png in the save folder), costumes for a picture of every enemy the game dresses up by itself, talk for the battle's text boxes, spells, fight, savepoint, or all). Never runs otherwise. It builds a room next to the player and plays the Dark Fountain
	/// start to end, then walks around the Dark World and back out. Each step is written to demo-log.txt in the save
	/// folder with the time, so a recording can be cut into clips.
	/// </summary>
	public class DemoSystem : ModSystem
	{
		private static readonly string Wanted = Environment.GetEnvironmentVariable("MERCYMODE_DEMO");
		/// <summary>MERCYMODE_DEMO_DARK=1: midnight, and no light in the demo's room.</summary>
		private static readonly bool Dark = Environment.GetEnvironmentVariable("MERCYMODE_DEMO_DARK") == "1";
		public static bool Enabled => !Main.dedServ && !string.IsNullOrWhiteSpace(Wanted);

		private IEnumerator script;
		private int ticks, clock;
		private bool finished;
		private static string logPath;
		private static DateTime started;

		private static Player P => Main.LocalPlayer;

		public override void OnWorldLoad()
		{
			if (!Enabled)
				return;
			script = null;
			ticks = 0;
		}

		public override void PostUpdateEverything()
		{
			if (!Enabled || Main.gameMenu || P == null || !P.active)
				return;
			ticks++;
			// Nothing gets in the way of the camera: no enemies (a touch would start a battle), always noon (or midnight)
			foreach (NPC n in Main.npc)
				if (n.active && !n.townNPC && !n.friendly && n != guest && !squad.Contains(n) && n.ModNPC is not DarkFoeNpc)
					n.active = false;
			Main.dayTime = !Dark;
			Main.time = Dark ? 16200 : 27000;
			Main.raining = false;
			Main.cloudAlpha = 0f;
			if (script == null)
			{
				if (Battle.BattleSystem.Active)
					return;
				// Waits for the recorder: it creates demo-go in the save folder once ffmpeg is running
				if (ticks < 180 || !File.Exists(Path.Combine(Main.SavePath, "demo-go")))
					return;
				logPath = Path.Combine(Main.SavePath, "demo-log.txt");
				started = DateTime.Now;
				File.WriteAllText(logPath, "");
				script = Wanted.Trim().ToLowerInvariant() switch
				{
					"talk" => InTurn(TalkDemo(NPCID.Tim), TalkDemo(NPCID.GoblinPeon)),
					"spells" => SpellsDemo(),
					"fight" => FightDemo(),
					"savepoint" => SavePointDemo(),
					"all" => InTurn(TalkDemo(NPCID.Tim), TalkDemo(NPCID.GoblinPeon), DarkWorldDemo()),
					"fall" => FallDemo(),
					"seal" => SealDemo(),
					"cyber" => CyberDemo(),
					"foes" => FoesDemo(),
					"chapters" => ChaptersDemo(),
					"rooms" => RoomsDemo(),
					"attacks" => AttacksDemo(),
					"look" when Shown.Count == 1 => LookDemo(),
					"puzzles" => DarkShow.Play(Shown, Log).GetEnumerator(),
					"play" when Shown.Count == 1 => InTurn(DarkShow.Play(Shown, Log).GetEnumerator(), LookDemo()),
					"costumes" => CostumesDemo(),
					"hoard" => DarkFilm.Play(Log).GetEnumerator(),
					"hoard-look" => DarkFilm.Look(Log).GetEnumerator(),
					"tour" => DarkTour.Play(Log).GetEnumerator(),
					_ => DarkWorldDemo(),
				};
			}
			if (DemoRecorder.Wanted && !finished)
				DemoRecorder.Tick = clock++;
			// (The battle has already updated this tick, so it has seen these)
			BattleSystem.OldScriptKeys.Clear();
			BattleSystem.OldScriptKeys.UnionWith(BattleSystem.ScriptKeys);
			if (!script.MoveNext())
			{
				Log("DONE");
				finished = true;
				DemoRecorder.Close();
				script = Empty();
			}
		}

		private static IEnumerator Empty()
		{
			while (true)
				yield return null;
		}

		private static void Log(string what)
		{
			// (Whoever waits for it to finish may be reading it just now)
			using var file = new FileStream(logPath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
			using var to = new StreamWriter(file);
			to.WriteLine($"{(DateTime.Now - started).TotalSeconds:0.0} {what}");
		}

		private static IEnumerable Wait(int t)
		{
			for (int i = 0; i < t; i++)
				yield return null;
		}


		private static IEnumerator InTurn(params IEnumerator[] parts)
		{
			foreach (IEnumerator part in parts)
				while (part.MoveNext())
					yield return null;
		}

		// ------------------------------------------------------------------ the text box demo

		/// <summary>Who the talk demo fights (every other enemy is cleared away).</summary>
		private static NPC guest;

		private static IEnumerable Press(Keys k)
		{
			BattleSystem.ScriptKeys.Add(k);
			yield return null;
			yield return null;
			BattleSystem.ScriptKeys.Remove(k);
			yield return null;
		}

		/// <summary>One enemy's battle text and what it says on its turn: Tim's portrait lines and question, or a speech bubble. Nothing is skipped, so the typing shows.</summary>
		private IEnumerator TalkDemo(int type)
		{
			Log("talk " + NPCID.Search.GetName(type));
			guest = Main.npc[NPC.NewNPC(P.GetSource_FromThis(), (int)P.Center.X + 200, (int)P.Center.Y - 40, type)];
			BattleSystem.QueueStart(guest, 20);
			for (int i = 0; i < 300 && !BattleSystem.Active; i++)
				yield return null;
			BattleSystem b = BattleSystem.Instance;
			Phase was = Phase.None;
			int since = 0, turns = 0;
			for (int i = 0; i < 60 * 40 && BattleSystem.Active; i++)
			{
				if (b.LabPhase != was)
				{
					was = b.LabPhase;
					since = 0;
					Log("  " + was);
					if (was == Phase.EnemyTurn && ++turns >= 1)
						break;
				}
				since++;
				if (was == Phase.Menu && since > 130)
				{
					// Tim's second conversation has the question
					b.LabTarget.Turn = 1;
					foreach (object o in Press(b.LabMenuChoice == 4 ? Keys.Z : Keys.Right))
						yield return o;
				}
				else if (was is Phase.Talk or Phase.Choice or Phase.Message && since % 150 == 149)
					foreach (object o in Press(Keys.Z))
						yield return o;
				yield return null;
			}
			BattleSystem.ScriptKeys.Clear();
			guest.active = false;
			guest = null;
			for (int i = 0; i < 600 && BattleSystem.Active; i++)
				yield return null;
			foreach (object o in Wait(60))
				yield return o;
		}

		// ------------------------------------------------------------------ the TP spells demo

		private static readonly List<NPC> squad = new();

		/// <summary>Rude Buster and IceShock on the Eye of Cthulhu, BIG SHOT on three zombies.</summary>
		private IEnumerator SpellsDemo() => OneTurnEach(true, new (int[], int[])[]
			{
				(new int[] { ItemID.CopperBroadsword }, new int[] { NPCID.EyeofCthulhu }),
				(new int[] { ItemID.WaterBolt }, new int[] { NPCID.EyeofCthulhu }),
				(new int[] { ItemID.Minishark, ItemID.MusketBall }, new int[] { NPCID.Zombie, NPCID.Zombie, NPCID.Zombie }),
			});

		/// <summary>FIGHT with a sword, a bow, a gun, grenades and a beam.</summary>
		private IEnumerator FightDemo() => OneTurnEach(false, new (int[], int[])[]
			{
				(new int[] { ItemID.CopperBroadsword }, new int[] { NPCID.EyeofCthulhu }),
				(new int[] { ItemID.WoodenBow, ItemID.WoodenArrow }, new int[] { NPCID.EyeofCthulhu }),
				(new int[] { ItemID.Minishark, ItemID.MusketBall }, new int[] { NPCID.EyeofCthulhu }),
				(new int[] { ItemID.Grenade }, new int[] { NPCID.EyeofCthulhu }),
				(new int[] { ItemID.LastPrism }, new int[] { NPCID.EyeofCthulhu }),
			});

		/// <summary>A battle for each weapon: its spell, or a FIGHT.</summary>
		private IEnumerator OneTurnEach(bool spell, (int[], int[])[] rounds)
		{
			foreach (var (items, types) in rounds)
			{
				for (int i = 0; i < 50; i++)
					P.inventory[i] = new Item(i < items.Length ? items[i] : 0);
				for (int i = 0; i < items.Length; i++)
					P.inventory[i].stack = P.inventory[i].maxStack;
				P.statMana = P.statManaMax2;
				P.selectedItem = 0;
				squad.Clear();
				for (int i = 0; i < types.Length; i++)
				{
					NPC n = Main.npc[NPC.NewNPC(P.GetSource_FromThis(), (int)P.Center.X + 160 + i * 70, (int)P.Center.Y - 40 - i % 2 * 50, types[i])];
					n.life = n.lifeMax = 50000;
					squad.Add(n);
				}
				BattleSystem.QueueStart(squad[0], 20);
				for (int i = 0; i < 300 && !BattleSystem.Active; i++)
					yield return null;
				BattleSystem b = BattleSystem.Instance;
				Phase was = Phase.None;
				for (int i = 0; i < 60 * 30 && BattleSystem.Active; i++)
				{
					if (b.LabPhase != was)
					{
						if (was == Phase.Spell || was == Phase.FightResult || was == Phase.FightBar && b.LabPhase != Phase.FightResult)
							break;
						was = b.LabPhase;
						Log($"  {(spell ? b.CurrentSpell() : P.HeldItem.Name)} {was} tick {DemoRecorder.Tick}");
					}
					P.GetModPlayer<MercyPlayer>().TP = 100f;
					// A beam is held, not pressed
					if (was == Phase.FightBar && P.HeldItem.type == ItemID.LastPrism)
					{
						P.statMana = P.statManaMax2;
						BattleSystem.ScriptKeys.Add(Keys.Z);
						yield return null;
						continue;
					}
					Keys? key = was switch
					{
						Phase.Menu => b.LabMenuChoice == (spell ? 1 : 0) ? Keys.Z : Keys.Right,
						Phase.WeaponSelect or Phase.EnemySelect or Phase.FightBar => Keys.Z,
						Phase.ActSelect => b.LabListIndex == b.LabActs.Count - 1 ? Keys.Z : b.LabListIndex + 2 < b.LabActs.Count ? Keys.Down : b.LabListIndex % 2 == 0 ? Keys.Right : Keys.Left,
						_ => null,
					};
					if (key is Keys k && b.LabPhaseTicks > 20)
						foreach (object o in Press(k))
							yield return o;
					yield return null;
				}
				BattleSystem.ScriptKeys.Clear();
				foreach (NPC n in squad)
					n.active = false;
				squad.Clear();
				for (int i = 0; i < 600 && BattleSystem.Active; i++)
					yield return null;
				foreach (object o in Wait(200))
					yield return o;
			}
		}

		// ------------------------------------------------------------------ the SAVE point demo

		/// <summary>Hurt, touches a star on open ground: heal, spawn, text. Then again with a boss around.</summary>
		private IEnumerator SavePointDemo()
		{
			// A flat stretch of grass in the air, so whatever the lab world looks like doesn't matter
			Point feet = P.Bottom.ToTileCoordinates();
			int l = feet.X - 45, floor = feet.Y - 20;
			for (int x = l; x < l + 90; x++)
			{
				for (int y = floor - 25; y < floor + 12; y++)
					Main.tile[x, y].ClearEverything();
				for (int y = floor; y < floor + 12; y++)
					Set(x, y, y == floor ? TileID.Grass : TileID.Dirt);
			}
			WorldGen.RangeFrame(l - 1, floor - 2, l + 91, floor + 13);
			WorldGen.PlaceObject(feet.X + 4, floor - 1, ModContent.TileType<SavePoints.SavePointTile>(), true);
			P.Bottom = new Vector2(feet.X * 16f, floor * 16f);
			P.velocity = Vector2.Zero;
			P.fallStart = floor;
			P.direction = 1;
			P.statLife = P.statLifeMax2 / 4;
			foreach (object o in Wait(150))
				yield return o;
			Log("touch");
			TileLoader.RightClick(feet.X + 4, floor - 1);
			while (SavePoints.SavePointBox.Open)
				yield return null;
			Log("boss");
			P.statLife = P.statLifeMax2 / 4;
			guest = Main.npc[NPC.NewNPC(P.GetSource_FromThis(), (int)P.Center.X + 1500, (int)P.Center.Y - 600, NPCID.EyeofCthulhu)];
			TileLoader.RightClick(feet.X + 4, floor - 1);
			for (int i = 0; i < 150; i++)
			{
				guest.Center = P.Center + new Vector2(1500f, -600f);
				yield return null;
			}
			guest.active = false;
			guest = null;
		}

		// ------------------------------------------------------------------ the Dark World demo

		private const int W = 26, H = 10;

		private IEnumerator DarkWorldDemo()
		{
			Player p = P;
			foreach (NPC n in Main.npc)
				if (n.active && !n.townNPC)
					n.active = false;
			Point feet = p.Bottom.ToTileCoordinates();
			// Gravestones nearby make a graveyard (grey fog over everything): clear them for the camera
			for (int x = feet.X - 120; x < feet.X + 120; x++)
				for (int y = feet.Y - 60; y < feet.Y + 40; y++)
					if (WorldGen.InWorld(x, y) && Main.tile[x, y].HasTile && Main.tile[x, y].TileType == TileID.Tombstones)
						WorldGen.KillTile(x, y, noItem: true);
			// The room: up in the sky above the player, so nothing else is around it
			int left = feet.X - W / 2, top = feet.Y - 40;

			// (the fog takes a few seconds to clear)
			GiveKnife(p);
			foreach (object o in Wait(240))
				yield return o;

			// 1. Outside: the key refuses
			Log("refuse-outside");
			p.velocity.Y = -8f;
			for (int i = 0; i < 12; i++)
				yield return null;
			string why = DarkFountain.TryBegin(p);
			DarkFountain.Say(why);
			foreach (object o in Wait(200))
				yield return o;

			// 2. Build the room and step inside
			BuildRoom(left, top);
			p.position = new Vector2((left + 6) * 16f, (top + H) * 16f - p.height);
			p.velocity = Vector2.Zero;
			p.fallStart = (int)(p.position.Y / 16f);
			p.direction = 1;
			foreach (object o in Wait(90))
				yield return o;
			Log("room-check");
			Room room = RoomScanner.Scan(RoomScanner.StartFor(p));
			DarkFountain.ShowRoom(room);
			Main.NewText($"* Closed room: {room.Count} tiles" + (room.OpenDoors.Count > 0 ? ", the open door will shut" : ""), MercyMode.MercyYellow);
			foreach (object o in Wait(240))
				yield return o;

			// 3. Jump, and press the key at the top
			Log("jump-stab");
			p.direction = 1;
			p.velocity.Y = -9f;
			int guard = 0;
			while (p.velocity.Y < -0.5f && guard++ < 60)
				yield return null;
			DarkWorldSystem.NextPlace = new DarkPlace("test", new[] { TextMap.Test() });
			why = DarkFountain.TryBegin(p);
			if (why != null)
			{
				Log("FAILED to start: " + why);
				DarkFountain.Say(why);
				yield break;
			}
			Log("hover (sound: fountainspark)");
			while (DarkFountain.Phase is FountainPhase.Hover or FountainPhase.Plunge)
				yield return null;
			Log("stab (sound: fountainmake)");
			while (DarkFountain.Phase == FountainPhase.Stab)
				yield return null;
			Log("beam");
			while (DarkFountain.Phase == FountainPhase.Beam)
				yield return null;
			Log("bubbles (sound: fountainnoise)");
			while (DarkFountain.Phase == FountainPhase.Bubbles)
				yield return null;
			Log("flood");
			while (DarkFountain.Phase is FountainPhase.Flood or FountainPhase.Full or FountainPhase.FadeOut)
				yield return null;

			// 4. The Dark World: read the text, walk, talk to the star, leave through the fountain
			Log("fall");
			while (DarkFall.Active)
				yield return null;
			Log("dark-world");
			var keys = DarkWorldSystem.ScriptKeys;
			foreach (object o in Wait(110))
				yield return o;
			foreach (object o in Tap(Keys.Z))
				yield return o;
			foreach (object o in Hold(30, Keys.Right))
				yield return o;
			foreach (object o in Hold(30, Keys.Left))
				yield return o;
			foreach (object o in Hold(25, Keys.Down, Keys.Left))
				yield return o;
			foreach (object o in Hold(25, Keys.Up, Keys.Right))
				yield return o;
			Log("walk-to-star");
			// Below the star (from about 210, 198)
			foreach (object o in Steer(new Vector2(190f, 114f), run: false))
				yield return o;
			foreach (object o in Tap(Keys.Z))
				yield return o;
			Log("star-text");
			foreach (object o in Wait(170))
				yield return o;
			foreach (object o in Tap(Keys.Z))
				yield return o;
			Log("run");
			foreach (object o in Steer(new Vector2(340f, 158f), run: true))
				yield return o;
			foreach (object o in Steer(new Vector2(210f, 70f), run: true))
				yield return o;
			foreach (object o in Steer(new Vector2(210f, 54f), run: false))
				yield return o;
			foreach (object o in Wait(30))
				yield return o;
			Log("fountain-exit");
			foreach (object o in Tap(Keys.Z))
				yield return o;
			keys.Clear();
			while (DarkFountain.Active)
				yield return null;
			Log("back");
			foreach (object o in Wait(120))
				yield return o;
			// The quick fall, the second time
			Log("fall-quick");
			DarkFountain.EnterDirectly(p);
			while (DarkFall.Active)
				yield return null;
			foreach (object o in Wait(60))
				yield return o;
		}

		/// <summary>Only the way in, the long one and the quick one.</summary>
		private static IEnumerator FallDemo()
		{
			for (int i = 0; i < 2; i++)
			{
				Log("fall");
				DarkFountain.EnterDirectly(P);
				while (DarkFall.Active)
					yield return null;
				foreach (object o in Wait(20))
					yield return o;
				DarkFountain.Reset();
			}
			Log("back");
			foreach (object o in Wait(10))
				yield return o;
		}

		/// <summary>
		/// A dark room from outside with its door opening, in through it, back out without sealing, in again, and the seal as
		/// if someone else did it.
		/// </summary>
		private static IEnumerator SealDemo()
		{
			Player p = P;
			Point feet = p.Bottom.ToTileCoordinates();
			// Gravestones nearby make a graveyard (grey fog over everything): clear them for the camera
			for (int gx = feet.X - 120; gx < feet.X + 120; gx++)
				for (int gy = feet.Y - 60; gy < feet.Y + 40; gy++)
					if (WorldGen.InWorld(gx, gy) && Main.tile[gx, gy].HasTile && Main.tile[gx, gy].TileType == TileID.Tombstones)
						WorldGen.KillTile(gx, gy, noItem: true);
			foreach (object o in Wait(240))
				yield return o;
			int left = feet.X - W / 2, high = feet.Y - 40;
			BuildRoom(left, high);
			Vector2 home = new((left + 6) * 16f, (high + H) * 16f);
			p.Bottom = home;
			p.velocity = Vector2.Zero;
			// A grassy bump in the floor, like a real cave's
			foreach (Point g in new[] { new Point(9, 1), new Point(10, 1), new Point(11, 1), new Point(10, 2) })
			{
				WorldGen.PlaceTile(left + g.X, high + H - g.Y, TileID.Dirt, mute: true, forced: true);
				Main.tile[left + g.X, high + H - g.Y].TileType = TileID.Grass;
			}
			WorldGen.RangeFrame(left + 7, high + H - 4, left + 14, high + H + 1);
			Room room = RoomScanner.Scan(RoomScanner.StartFor(p));
			if (!room.Enclosed)
			{
				Log("FAILED: " + room.Reason);
				yield break;
			}
			// A door in the right wall, and a clear path to it
			int x = room.Bounds.Right, floor = room.Bounds.Bottom;
			for (int y = floor - 3; y < floor; y++)
				WorldGen.KillTile(x, y, noItem: true);
			WorldGen.PlaceTile(x, floor - 1, TileID.ClosedDoor, mute: true, forced: true);
			for (int i = 1; i < 14; i++)
			{
				if (!Main.tile[x + i, floor].HasTile)
					WorldGen.PlaceTile(x + i, floor, TileID.Stone, mute: true, forced: true);
				for (int y = floor - 5; y < floor; y++)
					if (Main.tile[x + i, y].HasTile)
						WorldGen.KillTile(x + i, y, noItem: true);
			}
			// Half blocks and slopes in the floor, walls and roof
			int l = room.Bounds.Left, top = room.Bounds.Top;
			foreach (int hx in new[] { x - 3, x - 4 })
			{
				Tile half = Main.tile[hx, floor];
				half.IsHalfBlock = true;
			}
			Tile a = Main.tile[x - 7, floor], b = Main.tile[x - 6, top - 1], c = Main.tile[x, floor - 5], d = Main.tile[l, floor];
			a.Slope = d.Slope = SlopeType.SlopeDownLeft;
			b.Slope = SlopeType.SlopeUpRight;
			c.IsHalfBlock = true;
			foreach (object o in Wait(20))
				yield return o;
			// The darkness fills it, half blocks and all
			Log("fills " + DarkFountain.BeginFillHere(p));
			while (DarkFountain.Active && !DarkWorldSystem.Active)
				yield return null;
			DarkWorldSystem.Exit();
			while (DarkFountain.Active)
				yield return null;
			p.Bottom = new Vector2((x + 9) * 16f, floor * 16f);
			p.velocity = Vector2.Zero;
			p.direction = -1;
			foreach (object o in Wait(60))
				yield return o;
			Log("door opens: " + WorldGen.OpenDoor(x, floor - 2, 1));
			foreach (object o in Wait(330))
				yield return o;
			Log("walks in");
			for (int i = 0; i < 240 && !DarkFountain.Active; i++)
			{
				p.position.X -= 2f;
				yield return null;
			}
			while (DarkFountain.Active && !DarkWorldSystem.Active)
				yield return null;
			while (DarkFall.Active)
				yield return null;
			Log("landed");
			foreach (object o in Wait(100))
				yield return o;
			foreach (object o in Tap(Keys.Z))
				yield return o;
			foreach (object o in Wait(40))
				yield return o;
			Log("the light");
			foreach (object o in Tap(Keys.Z))
				yield return o;
			foreach (object o in Wait(200))
				yield return o;
			foreach (object o in Tap(Keys.Z))
				yield return o;
			while (DarkFountain.Active)
				yield return null;
			Log("back in the dark room");
			foreach (object o in Wait(100))
				yield return o;
			DarkFountain.GoBackIn(p, DarkRooms.All[0]);
			while (!DarkWorldSystem.Active || DarkFall.Active)
				yield return null;
			foreach (object o in Wait(100))
				yield return o;
			foreach (object o in Tap(Keys.Z))
				yield return o;
			Log("seal");
			DarkSeal.Begin(p, elsewhere: true);
			while (DarkWorldSystem.Active)
				yield return null;
			Log("sealed, cut off: " + DarkSeal.CutOff);
			while (DarkFountain.Active)
				yield return null;
			Log("back");
			foreach (object o in Wait(60))
				yield return o;
		}

		/// <summary>Cyber World from the landing to the Dark Fountain and out.</summary>
		private static IEnumerator CyberDemo()
		{
			Log("cyber: " + CyberWorld.Status);
			DarkFoes.Off = true;
			DarkFountain.EnterDirectly(P);
			while (DarkFall.Active)
				yield return null;
			Log("landed in " + DarkWorldSystem.Map.Name);
			foreach (object o in Wait(110))
				yield return o;
			foreach (object o in Tap(Keys.Z))
				yield return o;
			string room = "";
			foreach (object o in DarkRoute.Play(40))
			{
				if (DarkWorldSystem.Map.Name != room)
					Log(room = DarkWorldSystem.Map.Name);
				yield return o;
			}
			Log("at the fountain");
			foreach (object o in Wait(240))
				yield return o;
			foreach (object o in Tap(Keys.Z))
				yield return o;
			while (DarkFountain.Active)
				yield return null;
			Log("back");
			foreach (object o in Wait(60))
				yield return o;
		}

		/// <summary>A still, once it's been drawn.</summary>
		private static IEnumerable Snap(string name)
		{
			DemoRecorder.Snap = name;
			while (DemoRecorder.Snap != null)
				yield return null;
			Log("  " + name);
		}

		/// <summary>Everything a <see cref="DarkWorld.Costume"/> makes, calm and riled, on demo-costumes-*.png.</summary>
		private System.Collections.IEnumerator CostumesDemo()
		{
			var recipes = Enumerable.Range(0, 60).Select(DarkWorld.Chapters.DarkRecipe.Sample).ToList();
			var objects = recipes.SelectMany(r => r.Objects).GroupBy(o => o.Item).Select(g => DarkWorld.Chapters.RoomFoes.Of(g.First()));
			var locals = recipes.SelectMany(r => r.LocalIds).Distinct().Select(DarkWorld.Chapters.RoomFoes.Of);
			foreach (var (what, kinds) in new[] { ("objects", objects), ("creatures", locals) })
			{
				var all = kinds.Where(k => k?.Costume != null).GroupBy(k => k.Key).Select(g => g.First()).ToList();
				const int cw = 200, ch = 150, across = 8;
				int w = across * cw, h = (all.Count + across - 1) / across * ch;
				var page = Enumerable.Repeat(new Color(60, 50, 90), w * h).ToArray();
				for (int i = 0; i < all.Count; i++)
				{
					var sheet = all[i].Sheet;
					var px = new Color[sheet.Width * sheet.Height];
					sheet.GetData(px);
					int fh = sheet.Height / 4;
					Log($"{all[i].Key} {all[i].Name} {sheet.Width}x{fh}");
					// (A third of the size: a drawn pixel is one here)
					for (int side = 0; side < 2; side++)
						for (int y = 1; y < fh; y += 3)
							for (int x = 1; x < sheet.Width; x += 3)
							{
								int px1 = i % across * cw + 50 + side * 100 + (x - sheet.Width / 2) / 3, py = i / across * ch + ch - 6 + (y - fh) / 3;
								if (px[(side * 2 * fh + y) * sheet.Width + x] is { A: > 0 } c && px1 >= 0 && px1 < w && py >= 0 && py < h)
									page[py * w + px1] = c;
							}
				}
				using var tex = new Microsoft.Xna.Framework.Graphics.Texture2D(Main.graphics.GraphicsDevice, w, h);
				tex.SetData(page);
				using var png = System.IO.File.Create(System.IO.Path.Combine(Main.SavePath, $"demo-costumes-{what}.png"));
				tex.SaveAsPng(png, w, h);
				yield return null;
			}
		}

		/// <summary>MERCYMODE_DEMO_CHAPTER=BoneChoir: stills of that chapter only.</summary>
		private static List<DarkChapter> Shown
		{
			get
			{
				string only = Environment.GetEnvironmentVariable("MERCYMODE_DEMO_CHAPTER");
				return DarkChapters.All.Where(c => string.IsNullOrEmpty(only) || c.Name == only).ToList();
			}
		}

		/// <summary>A fight that has just been started: its menu, then this many of its attacks, and out again.</summary>
		private static IEnumerable FirstAttacks(string key, int attacks)
		{
			BattleSystem b = BattleSystem.Instance;
			bool menu = false;
			int seen = 0, shot = -1;
			for (int i = 0, since = 0; i < 60 * 30 * attacks && BattleSystem.Active; i++, since = b.LabPhaseTicks)
			{
				// (Both: the battle puts its own count back)
				P.statLife = P.statLifeMax2;
				b.SetBattleLife(P.statLifeMax2);
				if (b.LabPhase == Phase.Menu && since > 100)
				{
					if (!menu)
						foreach (object o in Snap(key + "-2-battle"))
							yield return o;
					menu = true;
					shot = -1;
					foreach (object o in Press(b.LabMenuChoice == 4 ? Keys.Z : Keys.Right))
						yield return o;
				}
				else if (b.LabPhase == Phase.EnemyTurn && since > 100 && shot != seen)
				{
					shot = ++seen;
					foreach (object o in Snap(key + (seen == 1 ? "-3-attack" : $"-3-attack{seen}")))
						yield return o;
					if (seen >= attacks)
						break;
				}
				yield return null;
			}
			BattleSystem.ScriptKeys.Clear();
			foreach (NPC foe in b.Encounters.SelectMany(e => e.Members()).ToList())
				foe.active = false;
			for (int i = 0; i < 600 && BattleSystem.Active; i++)
				yield return null;
			foreach (object o in Wait(5))
				yield return o;
		}

		/// <summary>Everyone a chapter can be fought by, whichever map they're in: the menu and three attacks each.</summary>
		private static IEnumerator AttacksDemo()
		{
			foreach (DarkChapter c in Shown)
			{
				var met = new HashSet<string>();
				DarkFountain.Reset();
				string why = DarkFountain.EnterDirectly(P, DarkThemeKind.None, c, DarkRecipe.Sample(1));
				if (why != null)
					Log(why);
				while (DarkFall.Active)
					yield return null;
				foreach (object o in Tap(Keys.Z))
					yield return o;
				foreach (string map in c.Maps)
				{
					DarkRecipe recipe = DarkRecipe.Sample(1);
					recipe.Map = map;
					foreach (DarkCast who in c.Build(recipe).Rooms.Values.OfType<ChapterMap>().SelectMany(m => m.Cast).Where(w => w.Kind.Fight != null).ToList())
					{
						if (!met.Add(who.Kind.Key))
							continue;
						DarkFoes.Challenge(new DarkCast { Key = who.Kind.Key, Kind = who.Kind, Feet = DarkWorldSystem.Pos });
						foreach (object o in FirstAttacks($"{c.Name}-{who.Kind.Name.Replace(' ', '_')}", 3))
							yield return o;
					}
				}
			}
			DarkFountain.Reset();
		}

		/// <summary>The rooms, then the fights.</summary>
		private static IEnumerator LookDemo()
		{
			for (IEnumerator rooms = RoomsDemo(); rooms.MoveNext();)
				yield return rooms.Current;
			for (IEnumerator fights = AttacksDemo(); fights.MoveNext();)
				yield return fights.Current;
		}

		/// <summary>Only the rooms of every chapter, for a few made-up rooms (MERCYMODE_DEMO_SEED=1,5,9; 1:mirror for one of its maps, 1:mirror:after with everybody spared): the whole of each, screen by screen.</summary>
		private static IEnumerator RoomsDemo()
		{
			foreach (string wish in (Environment.GetEnvironmentVariable("MERCYMODE_DEMO_SEED") ?? "1").Split(','))
				foreach (DarkChapter c in Shown)
				{
					string s = wish.Split(':')[0];
					DarkFountain.Reset();
					DarkRecipe recipe = DarkRecipe.Sample(int.Parse(s));
					if (wish.Contains(':'))
						recipe.Map = wish.Split(':')[1];
					string why = DarkFountain.EnterDirectly(P, DarkThemeKind.None, c, recipe);
					if (why != null)
						Log(why);
					while (DarkFall.Active)
						yield return null;
					foreach (object o in Wait(5))
						yield return o;
					foreach (object o in Tap(Keys.Z))
						yield return o;
					foreach (object o in Tap(Keys.Z))
						yield return o;
					// (1:mirror:after: with everybody spared already)
					if (wish.EndsWith(":after"))
						foreach (DarkCast who in DarkWorldSystem.Place.Rooms.Values.OfType<ChapterMap>().SelectMany(m => m.Cast).ToList())
							DarkStory.Set("spared:" + who.Kind.Key);
					int n = 0;
					foreach (DarkMap map in DarkWorldSystem.Place.Rooms.Values)
					{
						n++;
						DarkFoes.ComeIn(map);
						DarkFoes.Off = true;
						// A step of a screen at a time, from wherever there's floor closest to it
						List<Vector2> floor = map.Floor(10f).Where(p => !map.Blocked(DarkWorldSystem.Box(p)) && map.ExitAt(DarkWorldSystem.Box(p)) == null).ToList();
						int across = Math.Max(1, (int)Math.Ceiling((map.PixelW - 40f) / 400f)), down = Math.Max(1, (int)Math.Ceiling((map.PixelH - 40f) / 220f));
						for (int j = 0; j < down; j++)
							for (int i = 0; i < across; i++)
							{
								var to = new Vector2(map.PixelW * (i + 0.5f) / across, map.PixelH * (j + 0.5f) / down);
								DarkWorldSystem.Show(map, floor.OrderBy(p => Vector2.Distance(p, to)).First());
								foreach (object o in Wait(12))
									yield return o;
								foreach (object o in Snap($"{s}-{c.Name}-{n}-{map.Name}-{j}{i}"))
									yield return o;
							}
						// In front of the SAVE point, using it
						foreach (DarkThing thing in map.Things.Where(t => t.Kind == ThingKind.Star).ToList())
						{
							var star = new Vector2(thing.Box.X + thing.Box.W / 2f, thing.Box.Y + thing.Box.H + 12f);
							DarkWorldSystem.Show(map, floor.OrderBy(p => Vector2.Distance(p, star)).First());
							foreach (object o in Wait(12))
								yield return o;
							foreach (object o in Snap($"{s}-{c.Name}-{n}-{map.Name}-save"))
								yield return o;
						}
					}
				}
			DarkFoes.Off = false;
			DarkFountain.Reset();
		}

		/// <summary>
		/// Stills to look a chapter over with: every room from its way in and its middle, everyone in it, their first words and
		/// a battle with each (the menu, then the first attack).
		/// </summary>
		private static IEnumerator ChaptersDemo()
		{
			foreach (DarkChapter c in Shown)
			{
				DarkFountain.Reset();
				DarkRecipe recipe = DarkRecipe.Sample(int.TryParse(Environment.GetEnvironmentVariable("MERCYMODE_DEMO_SEED"), out int seed) ? seed : 1);
				Log($"{c.Title}: {string.Join(", ", recipe.Objects.Select(o => o.Item))} in {recipe.Biome}, size {recipe.Size}");
				string why = DarkFountain.EnterDirectly(P, DarkThemeKind.None, c, recipe);
				if (why != null)
					Log(why);
				while (DarkFall.Active)
					yield return null;
				foreach (object o in Wait(120))
					yield return o;
				foreach (object o in Snap($"{c.Name}-0-arrival"))
					yield return o;
				foreach (object o in Tap(Keys.Z))
					yield return o;
				var met = new HashSet<string>();
				int n = 0;
				foreach (DarkMap map in DarkWorldSystem.Place.Rooms.Values)
				{
					string name = $"{c.Name}-{++n}-{map.Name}";
					DarkFoes.Off = false;
					DarkWorldSystem.Show(map, map.Arrivals.Count > 0 ? map.Arrivals.Values.First() : map.Start);
					DarkFoes.ComeIn(map);
					DarkBits.ComeIn(map);
					foreach (object o in Wait(20))
						yield return o;
					foreach (object o in Snap(name + "-in"))
						yield return o;
					Vector2 middle = map.Floor(10f).Where(p => !map.Blocked(DarkWorldSystem.Box(p))).OrderBy(p => Vector2.Distance(p, new Vector2(map.PixelW, map.PixelH) / 2f)).First();
					DarkWorldSystem.Show(map, middle);
					foreach (object o in Wait(10))
						yield return o;
					foreach (object o in Snap(name + "-middle"))
						yield return o;

					var side = (map as ChapterMap)?.Cast.Where(w => w.Here).ToList() ?? new();
					side.AddRange(map.Foes.Select(k => new DarkCast { Key = k.Key, Kind = k, Feet = middle }));
					foreach (DarkCast who in side)
					{
						if (!met.Add(who.Kind.Key))
							continue;
						string key = $"{c.Name}-{who.Kind.Name.Replace(' ', '_')}";
						DarkThing thing = map.Things.FirstOrDefault(t => t.Who == who);
						if (thing != null && DarkRoute.Beside(map, thing) is (Vector2 at, DarkWalk.Way way))
						{
							DarkWorldSystem.Show(map, at);
							DarkWorldSystem.Walk.Facing = way;
							DarkTalk.Look(map, thing);
							foreach (object o in Wait(150))
								yield return o;
							foreach (object o in Snap(key + "-1-talk"))
								yield return o;
							DarkWorldSystem.Show(map, at);
						}
						DarkFoes.Challenge(who);
						foreach (object o in FirstAttacks(key, 1))
							yield return o;
					}
				}
			}
			DarkFountain.Reset();
		}

		/// <summary>Every room of Cyber World: Z at each thing in it, then a battle with each kind of enemy (three turns of ACT, Check).</summary>
		private static IEnumerator FoesDemo()
		{
			Log("cyber: " + CyberWorld.Status);
			P.GetModPlayer<DarkChests>().Opened.Clear();
			DarkFountain.EnterDirectly(P);
			while (DarkFall.Active)
				yield return null;
			foreach (object o in Wait(110))
				yield return o;
			foreach (object o in Tap(Keys.Z))
				yield return o;
			var met = new HashSet<FoeKind>();
			string room = "";
			foreach (object walk in DarkRoute.Play(40))
			{
				if (DarkWorldSystem.Map.Name != room)
				{
					DarkMap map = DarkWorldSystem.Map;
					Log(room = map.Name);
					DarkWorldSystem.ScriptKeys.Clear();
					Vector2 back = DarkWorldSystem.Pos;
					DarkFoes.Off = true;
					foreach (DarkThing t in map.Things.Where(t => t.Kind != ThingKind.Fountain))
					{
						if (DarkRoute.Beside(map, t) is not (Vector2 at, DarkWalk.Way way))
						{
							Log($"  {t.Kind}: OUT OF REACH");
							continue;
						}
						DarkWorldSystem.Pos = at;
						foreach (object o in Wait(45))
							yield return o;
						for (int time = 0; time < (t.More != "" && t.Kind == ThingKind.Look ? 2 : 1); time++)
						{
							DarkWorldSystem.Walk.Facing = way;
							foreach (object o in Tap(Keys.Z))
								yield return o;
							for (int page = 0; page < 4 && DarkWorldSystem.Text != ""; page++)
							{
								Log($"  {t.Kind}: {DarkWorldSystem.Text.Replace("\n", " / ")}{(DarkTalk.Asking ? " [asks]" : "")}");
								foreach (object o in Tap(Keys.X))
									yield return o;
								foreach (object o in Wait(80))
									yield return o;
								foreach (object o in Tap(Keys.Z))
									yield return o;
							}
						}
					}
					DarkFoes.Off = false;
					DarkFoes.ComeIn(map);
					foreach (FoeKind kind in map.Foes.Distinct().Where(met.Add).ToList())
					{
						DarkFoe foe = DarkFoes.In(map).FirstOrDefault(f => f.Kind == kind);
						if (foe == null)
							continue;
						// In sight first, to see it wander, notice and come
						DarkWorldSystem.Pos = foe.Pos + new Vector2(0f, 12f);
						for (int d = 70; d > 0; d -= 5)
							if (new[] { new Vector2(d, 0f), new Vector2(-d, 0f), new Vector2(0f, d), new Vector2(0f, -d) }
								.Select(v => foe.Pos + v).FirstOrDefault(v => !map.Blocked(DarkWorldSystem.Box(v))) is Vector2 v && v != default)
							{
								DarkWorldSystem.Pos = v;
								break;
							}
						for (int i = 0; i < 60 * 8 && !BattleSystem.Active; i++)
							yield return null;
						Log($"  {kind}: battle {BattleSystem.Active}");
						if (!BattleSystem.Active)
							continue;
						BattleSystem b = BattleSystem.Instance;
						int turns = 0, since = 0;
						Phase was = Phase.None;
						for (int i = 0; i < 60 * 90 && BattleSystem.Active && turns < 4; i++)
						{
							P.statLife = P.statLifeMax2;
							if (b.LabPhase != was)
							{
								was = b.LabPhase;
								since = 0;
								Log("    " + was);
								if (was == Phase.Menu)
									turns++;
							}
							if (turns < 4 && was != Phase.EnemyTurn && ++since % 50 == 49)
								foreach (object o in Press(was == Phase.Menu && b.LabMenuChoice != 1 ? Keys.Right : Keys.Z))
									yield return o;
							yield return null;
						}
						foreach (NPC n in Main.npc.Where(n => n.active && n.ModNPC is DarkFoeNpc).ToList())
							n.StrikeInstantKill();
						for (int i = 0; i < 60 * 10 && BattleSystem.Active; i++)
							foreach (object o in Press(Keys.Z))
								yield return o;
						Log($"  {kind}: over {!BattleSystem.Active}");
						foreach (object o in Wait(60))
							yield return o;
					}
					DarkFoes.Off = true;
					DarkWorldSystem.Pos = back;
				}
				yield return walk;
			}
			DarkFoes.Off = false;
			foreach (object o in Tap(Keys.Z))
				yield return o;
			while (DarkFountain.Active)
				yield return null;
			Log("back");
		}

		private static IEnumerable Tap(Keys k)
		{
			DarkWorldSystem.ScriptKeys.Add(k);
			yield return null;
			yield return null;
			DarkWorldSystem.ScriptKeys.Remove(k);
			yield return null;
		}

		private static IEnumerable Hold(int t, params Keys[] k)
		{
			DarkWorldSystem.ScriptKeys.UnionWith(k);
			for (int i = 0; i < t; i++)
				yield return null;
			DarkWorldSystem.ScriptKeys.Clear();
		}

		/// <summary>Holds arrows toward a spot (axis by axis like a player would) until there, or stuck.</summary>
		private static IEnumerable Steer(Vector2 to, bool run)
		{
			var keys = DarkWorldSystem.ScriptKeys;
			for (int i = 0; i < 600 && DarkWorldSystem.Active; i++)
			{
				Vector2 d = to - DarkWorldSystem.Pos;
				// (A step is up to 4.5 px when running)
				float near = run ? 5f : 2f;
				keys.Clear();
				if (run)
					keys.Add(Keys.X);
				if (d.X > near)
					keys.Add(Keys.Right);
				else if (d.X < -near)
					keys.Add(Keys.Left);
				if (d.Y > near)
					keys.Add(Keys.Down);
				else if (d.Y < -near)
					keys.Add(Keys.Up);
				if (keys.Count <= (run ? 1 : 0))
					break;
				yield return null;
			}
			keys.Clear();
			DarkWorldSystem.Pos = to;
			yield return null;
		}

		private static void GiveKnife(Player p)
		{
			p.inventory[0].SetDefaults(ModContent.ItemType<DarkKnife>());
			p.selectedItem = 0;
		}

		private static void Set(int x, int y, ushort type)
		{
			Tile t = Main.tile[x, y];
			t.ClearTile();
			t.HasTile = true;
			t.TileType = type;
		}

		/// <summary>A brick room with wooden walls, torches, a platform shelf and an open door on the left.</summary>
		private static void BuildRoom(int l, int t)
		{
			for (int x = l - 10; x < l + W + 10; x++)
				for (int y = t - 8; y < t + H + 8; y++)
				{
					Tile tile = Main.tile[x, y];
					tile.ClearEverything();
				}
			for (int x = l - 1; x <= l + W; x++)
			{
				Set(x, t - 1, TileID.GrayBrick);
				Set(x, t + H, TileID.GrayBrick);
				Set(x, t + H + 1, TileID.GrayBrick);
			}
			for (int y = t - 1; y <= t + H + 1; y++)
			{
				Set(l - 1, y, TileID.GrayBrick);
				Set(l + W, y, TileID.GrayBrick);
			}
			for (int x = l; x < l + W; x++)
				for (int y = t; y < t + H; y++)
				{
					Tile tile = Main.tile[x, y];
					tile.WallType = WallID.Wood;
				}
			// Shelf
			for (int x = l + 15; x < l + 21; x++)
				Set(x, t + 5, TileID.Platforms);
			// Door in the left wall, opened inward
			for (int i = 0; i < 3; i++)
			{
				Set(l - 1, t + H - 3 + i, TileID.ClosedDoor);
				Tile door = Main.tile[l - 1, t + H - 3 + i];
				door.TileFrameX = 0;
				door.TileFrameY = (short)(18 * i);
			}
			WorldGen.RangeFrame(l - 2, t - 2, l + W + 2, t + H + 3);
			for (int x = l - 2; x <= l + W + 2; x++)
				for (int y = t - 2; y <= t + H + 3; y++)
					WorldGen.SquareWallFrame(x, y);
			WorldGen.OpenDoor(l - 1, t + H - 2, 1);
			if (Dark)
				return;
			WorldGen.PlaceTile(l + 3, t + 2, TileID.Torches, mute: true);
			WorldGen.PlaceTile(l + W - 4, t + 2, TileID.Torches, mute: true);
			WorldGen.PlaceTile(l + 12, t + 1, TileID.Torches, mute: true);
		}
	}
}
