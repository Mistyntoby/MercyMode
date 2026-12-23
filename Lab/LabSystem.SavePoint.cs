using System;
using System.Collections;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using MercyMode.SavePoints;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MercyMode.Lab
{
	/// <summary>Lab scenario for SAVE points: placing, healing, the boss and event locks, spawning there, and the text.</summary>
	public partial class LabSystem
	{
		private IEnumerable SavePointRun()
		{
			// A ledge in the open sky, nowhere near a room
			TearDownRoom();
			Vector2 oldPos = P.position;
			int oldInvasion = Main.invasionType, oldSize = Main.invasionSize;
			double oldX = Main.invasionX;
			int type = ModContent.TileType<SavePointTile>();
			int x = RoomLeft + 8, floor = RoomTop + RoomH;
			for (int i = x - 6; i <= x + 6; i++)
				SetTile(i, floor, TileID.Stone);
			NPC boss = null;
			try
			{
				P.velocity = Vector2.Zero;
				P.Bottom = new Vector2(x * 16f + 40f, floor * 16f);
				Check(WorldGen.PlaceObject(x, floor - 1, type, true), "couldn't place the star");
				Point corner = Enumerable.Range(x - 1, 3).Select(i => new Point(i, floor - 2)).First(c => Main.tile[c.X, c.Y].HasTile && Main.tile[c.X, c.Y].TileType == type);
				for (int i = 0; i < 2; i++)
					for (int j = 0; j < 2; j++)
						Check(SavePointTile.SpawnAt(corner.X + i, corner.Y + j) == new Point(corner.X, floor), $"tile {i},{j} of the star gives the wrong spawn");
				var spawn = new Point(corner.X, floor);

				void Touch() => TileLoader.RightClick(corner.X + 1, corner.Y + 1);

				// Heals, sets the spawn, talks
				P.statLife = 50;
				Touch();
				Log($"    healed to {P.statLife}/{P.statLifeMax2}, spawn {P.SpawnX},{P.SpawnY}, \"{SavePointBox.Text.Replace("\n", " / ")}\"");
				Check(P.statLife == P.statLifeMax2, $"should have healed fully ({P.statLife})");
				Check(P.SpawnX == spawn.X && P.SpawnY == spawn.Y, $"spawn should be {spawn}, is {P.SpawnX},{P.SpawnY}");
				Check(SavePointBox.Open, "no text box");
				// Typing, a click finishes the page, the next turns it
				string first = SavePointBox.Text;
				yield return Wait(10);
				P.statLife = 60;
				Touch();
				Check(SavePointBox.Text == first && P.statLife < 100, "a click on an open box should only finish the page");
				Touch();
				Check(SavePointBox.Open && SavePointBox.Text != first, "the next click should turn the page");
				// Left alone, it closes by itself
				yield return Until(() => !SavePointBox.Open, "the text closing by itself", 60 * 20, skipText: false);

				// The second time there's nothing new to say about the spawn
				Touch();
				Check(P.statLife == P.statLifeMax2, "the second touch should heal too");
				Touch();
				Touch();
				Touch();
				Touch();
				Check(!SavePointBox.Open, "the second time should be two pages (no spawn message)");

				// Walking off and getting hurt both close it
				Touch();
				P.position.X += 16f * 14;
				yield return Wait(2);
				Check(!SavePointBox.Open, "walking off should close the text");
				P.position.X -= 16f * 14;
				Touch();
				P.immune = false;
				P.immuneTime = 0;
				P.Hurt(Terraria.DataStructures.PlayerDeathReason.ByCustomReason("lab"), 20, 0);
				Check(!SavePointBox.Open, "getting hurt should close the text");

				// No free healing in a boss fight: far away, so no battle starts
				foreach (int id in new[] { NPCID.EyeofCthulhu, NPCID.EaterofWorldsBody })
				{
					P.statLife = 50;
					boss = Main.npc[NPC.NewNPC(P.GetSource_FromThis(), (int)P.Center.X + 3000, (int)P.Center.Y, id)];
					Touch();
					Log($"    {boss.TypeName}: life {P.statLife}, \"{SavePointBox.Text.Replace("\n", " / ")}\"");
					Check(P.statLife == 50, $"healed with {boss.TypeName} alive");
					Check(SavePointBox.Text.Contains("boss"), "should say why it won't heal");
					SavePointBox.Close();
					boss.active = false;
					boss = null;
				}

				// Events, only where they are
				P.ZoneOverworldHeight = true;
				Main.invasionType = InvasionID.GoblinArmy;
				Main.invasionSize = 50;
				Main.invasionX = P.Center.X / 16f;
				Check(SavePointTile.HealLock(P) == "EventLock", "healed in the middle of a goblin army");
				Main.invasionX = P.Center.X / 16f + 400;
				Check(SavePointTile.HealLock(P) == null, "an invasion still on its way shouldn't lock the star");
				Main.invasionType = 0;
				Main.invasionSize = 0;
				Main.pumpkinMoon = true;
				Check(SavePointTile.HealLock(P) == "EventLock", "healed in a Pumpkin Moon");
				P.ZoneOverworldHeight = P.ZoneSkyHeight = false;
				Check(SavePointTile.HealLock(P) == null, "a Pumpkin Moon shouldn't matter underground");
				Main.pumpkinMoon = false;

				// Respawning there for real, out in the open
				P.position = new Vector2(Main.spawnTileX * 16f, (Main.spawnTileY - 3) * 16f);
				P.Spawn(PlayerSpawnContext.RecallFromItem);
				Log($"    respawned at {P.Bottom / 16f}, star {spawn}");
				Check(Math.Abs(P.Center.X - (spawn.X * 16f + 8f)) <= 16f && Math.Abs(P.Bottom.Y - floor * 16f) <= 16f, $"should respawn at the star ({P.Bottom})");
				// Walled in: not a spawn, and it says so
				SetTile(corner.X, corner.Y - 1, TileID.Stone);
				Check(!Player.CheckSpawn(spawn.X, spawn.Y), "a star with no headroom shouldn't be a spawn");
				Clear(corner.X, corner.Y - 1);
				Check(Player.CheckSpawn(spawn.X, spawn.Y), "with the block gone it should be a spawn again");
				// Broken: the whole star goes, drops itself, and the world's spawn takes over
				foreach (Item it in Main.item)
					it.active = false;
				WorldGen.KillTile(corner.X + 1, corner.Y + 1);
				Check(!Main.tile[corner.X, corner.Y].HasTile, "breaking one tile should take the whole star");
				int dropped = Main.item.Count(it => it.active && it.type == ModContent.ItemType<SavePoint>());
				Check(dropped == 1, $"should drop one star ({dropped})");
				P.Spawn(PlayerSpawnContext.RecallFromItem);
				Check(P.SpawnX == -1 && Math.Abs(P.Center.X - Main.spawnTileX * 16f) < 200f, $"with the star gone, back to the world's spawn ({P.SpawnX}, {P.Center})");

				// Every line exists and fits the box: 33 letters across, 3 lines at most (a 4th runs into the frame)
				foreach (string key in SavePointText.Places.Concat(new[] { "BossLock", "EventLock", "SpawnSet", "Blocked" }))
				{
					string text = SavePointText.Line(key);
					Check(!text.Contains("Mods.MercyMode") && text.StartsWith("* "), $"no text for {key} ({text})");
					foreach (string page in SavePointBox.Pages(text))
					{
						string[] lines = page.Split('\n');
						Check(page.StartsWith("* ") && lines.Length <= 3 && lines.All(l => l.Length <= DrDraw.WriterColumns), $"{key} doesn't fit: {page}");
					}
					if (SavePointText.Places.Contains(key))
						Check(SavePointBox.Pages(text).Length == 2, $"{key} should be two pages");
				}
				// The bottle: hops when somebody's there, gets out once when it's used, sinks when they go, then calms down
				var bottle = new DarkWorld.SaveBottle();
				string Clip(uint now, bool someone)
				{
					int f = bottle.At(now, someone).frame;
					Check(f is >= 0 and < DarkWorld.SaveBottle.Frames, $"no frame {f}");
					return f < DarkWorld.SaveBottle.Near ? "idle" : f < DarkWorld.SaveBottle.Away ? "near" : f < DarkWorld.SaveBottle.Use ? "away" : "use";
				}
				var clips = new System.Collections.Generic.List<string>();
				for (uint t = 5000; t < 5900; t++)
				{
					if (t == 5200)
						bottle.Touch(t);
					string clip = Clip(t, t is >= 5100 and < 5500);
					if (clips.LastOrDefault() != clip)
						clips.Add(clip);
				}
				Check(clips.SequenceEqual(new[] { "idle", "near", "use", "near", "away", "idle" }), $"the bottle went {string.Join(", ", clips)}");
				bottle.Touch(6000);
				Clip(6001, true);
				Check(Clip(7000, false) == "idle", "a bottle that comes back on the screen should be calm");

				// A few places, most particular first
				P.ZoneOverworldHeight = true;
				P.ZoneSnow = true;
				Check(SavePointText.Place(P) == "Snow", $"snow says {SavePointText.Place(P)}");
				P.ZoneCorrupt = true;
				Check(SavePointText.Place(P) == "Corruption", $"corrupt snow says {SavePointText.Place(P)}");
				P.ZoneCorrupt = P.ZoneSnow = false;
			}
			finally
			{
				SavePointBox.Close();
				if (boss != null)
					boss.active = false;
				Main.pumpkinMoon = false;
				(Main.invasionType, Main.invasionSize, Main.invasionX) = (oldInvasion, oldSize, oldX);
				P.RemoveSpawn();
				TearDownRoom();
				P.position = oldPos;
			}
			yield return null;
		}
	}
}
