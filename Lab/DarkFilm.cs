using System;
using System.Collections;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MercyMode.Battle;
using MercyMode.DarkWorld;
using MercyMode.DarkWorld.Chapters;
using Terraria;

namespace MercyMode.Lab
{
	/// <summary>
	/// Plays The Hoard from its lobby to its fountain by itself, for a film: every swap, every lock, a bit of each fight
	/// (MERCYMODE_DEMO=hoard, MERCYMODE_DEMO_SEED for which room upstairs). A still of every room on the way.
	/// </summary>
	public static class DarkFilm
	{
		private static System.Collections.Generic.HashSet<Keys> Held => DarkWorldSystem.ScriptKeys;

		private static IEnumerable Wait(int t)
		{
			for (int i = 0; i < t; i++)
				yield return null;
		}

		private static IEnumerable Tap(Keys k)
		{
			Held.Add(k);
			yield return null;
			yield return null;
			Held.Remove(k);
			yield return null;
		}

		private static IEnumerable Snap(string name)
		{
			if (!DemoRecorder.Wanted)
				yield break;
			DemoRecorder.Snap = name;
			while (DemoRecorder.Snap != null)
				yield return null;
		}

		/// <summary>Reads whatever's being said at somebody's pace, and answers.</summary>
		private static IEnumerable Read(bool yes)
		{
			for (int quiet = 0; quiet < 6; quiet++)
			{
				while (DarkWorldSystem.Text != "" && !BattleSystem.Active)
				{
					quiet = 0;
					foreach (object o in Wait(40 + (int)(DarkWorldSystem.Text.Length * 1.7f)))
						yield return o;
					if (DarkTalk.Asking && DarkTalk.OnYes != yes)
						foreach (object o in Tap(yes ? Keys.Left : Keys.Right))
							yield return o;
					if (DarkTalk.Asking)
						foreach (object o in Wait(20))
							yield return o;
					foreach (object o in Tap(Keys.Z))
						yield return o;
				}
				// (Somebody's walking somewhere first)
				if (DarkStage.Active)
					quiet = 0;
				yield return null;
			}
		}

		private static IEnumerable WalkTo(Vector2 to)
		{
			var path = LabSystem.PathTo((ChapterMap)DarkWorldSystem.Map, DarkWorldSystem.Pos, to);
			if (path == null)
			{
				// (Half a tile at a time was too coarse to get between things)
				foreach (object o in DarkRoute.WalkTo(to))
					yield return o;
				yield break;
			}
			foreach (Vector2 p in path)
				for (int go = 0; go < 200; go++)
				{
					Vector2 d = p - DarkWorldSystem.Pos;
					if (Math.Abs(d.X) <= 1.6f && Math.Abs(d.Y) <= 1.6f || BattleSystem.Active)
						break;
					Held.Clear();
					Held.Add(Math.Abs(d.X) > 1.6f ? d.X < 0f ? Keys.Left : Keys.Right : d.Y < 0f ? Keys.Up : Keys.Down);
					yield return null;
				}
			Held.Clear();
			yield return null;
		}

		private static Keys Key(DarkWalk.Way w) => w switch { DarkWalk.Way.Left => Keys.Left, DarkWalk.Way.Right => Keys.Right, DarkWalk.Way.Up => Keys.Up, _ => Keys.Down };

		/// <summary>Next to somebody, so they can both be seen, or else in front of them.</summary>
		private static (Vector2, DarkWalk.Way)? Next(DarkThing thing)
		{
			if (thing.Who == null)
				return null;
			var m = (ChapterMap)DarkWorldSystem.Map;
			RectangleF box = thing.Box;
			float x = (float)Math.Round(box.Center.X), y = (float)Math.Round(box.Y + box.H - 3f);
			foreach ((Vector2 at, DarkWalk.Way way) in new[]
			{
				(new Vector2(box.X - 13f, y), DarkWalk.Way.Right), (new Vector2(box.X + box.W + 13f, y), DarkWalk.Way.Left), (new Vector2(x, box.Y + box.H + 16f), DarkWalk.Way.Up),
			})
				if (!m.Blocked(DarkWorldSystem.Box(at)) && LabSystem.PathTo(m, DarkWorldSystem.Pos, at) != null)
					return (at, way);
			return null;
		}

		/// <summary>Walks up to something, looks at it and reads it.</summary>
		private static IEnumerable Talk(Func<DarkThing, bool> which, bool yes = true)
		{
			DarkThing thing = DarkWorldSystem.Map.Things.FirstOrDefault(which);
			if (thing == null || (Next(thing) ?? DarkRoute.Beside(DarkWorldSystem.Map, thing)) is not (Vector2 at, DarkWalk.Way way))
				yield break;
			foreach (object o in WalkTo(at))
				yield return o;
			foreach (object o in Wait(6))
				yield return o;
			DarkWorldSystem.Walk.Facing = way;
			foreach (object o in Tap(Keys.Z))
				yield return o;
			foreach (object o in Read(yes))
				yield return o;
		}

		private static bool Is(DarkThing t, string key) => t.Who?.Key == key || t.Scenes?.Length > 0 && DarkWorldSystem.Map is ChapterMap m && m.Cast.Any(c => c.Key == key && c.Scenes == t.Scenes);

		/// <summary>The menu and one attack, then everybody goes home.</summary>
		private static IEnumerable Fight(string still)
		{
			BattleSystem b = BattleSystem.Instance;
			for (int i = 0; i < 120 && !BattleSystem.Active; i++)
				yield return null;
			bool shown = false;
			int turn = 0;
			for (int i = 0; i < 60 * 30 && BattleSystem.Active && turn < 260; i++)
			{
				Main.LocalPlayer.statLife = Main.LocalPlayer.statLifeMax2;
				if (b.LabPhase == BattleSystem.Phase.Menu && b.LabPhaseTicks > 100)
				{
					if (!shown)
						foreach (object o in Snap(still + "-battle"))
							yield return o;
					shown = true;
					Keys k = b.LabMenuChoice == 4 ? Keys.Z : Keys.Right;
					BattleSystem.ScriptKeys.Add(k);
					yield return null;
					yield return null;
					BattleSystem.ScriptKeys.Remove(k);
				}
				else if (b.LabPhase == BattleSystem.Phase.EnemyTurn && ++turn == 130)
					foreach (object o in Snap(still + "-attack"))
						yield return o;
				yield return null;
			}
			BattleSystem.ScriptKeys.Clear();
			foreach (NPC foe in b.Encounters.SelectMany(e => e.Members()).ToList())
				foe.active = false;
			for (int i = 0; i < 600 && BattleSystem.Active; i++)
				yield return null;
		}

		/// <summary>To the next room, through whatever's in the way there.</summary>
		private static IEnumerable Onward(string still)
		{
			DarkMap from = DarkWorldSystem.Map;
			for (int go = 0; go < 4 && DarkWorldSystem.Map == from && DarkWorldSystem.Active; go++)
			{
				DarkStory.AllOpen = true;
				foreach (object o in DarkRoute.Play(0))
				{
					yield return o;
					if (DarkWorldSystem.Map != from || BattleSystem.Active || DarkWorldSystem.Text != "")
						break;
				}
				DarkStory.AllOpen = false;
				Held.Clear();
				// (Somebody they walked past)
				foreach (object o in Read(true))
					yield return o;
				if (BattleSystem.Active)
				{
					foreach (object o in Fight(still))
						yield return o;
					DarkFoes.Off = true;
				}
			}
			foreach (object o in Wait(DarkWorldSystem.DoorTicks * 2 + 4))
				yield return o;
		}

		/// <summary>Got to the fountain and heard whoever's there.</summary>
		public static bool Arrived { get; private set; }

		public static IEnumerable Play(Action<string> log) => Play(log, int.TryParse(Environment.GetEnvironmentVariable("MERCYMODE_DEMO_SEED"), out int s) ? s : 1, Environment.GetEnvironmentVariable("MERCYMODE_DEMO_MAP") ?? "customer");

		/// <summary>The customer's way through, or the night job's.</summary>
		public static IEnumerable Play(Action<string> log, int seed, string way)
		{
			Arrived = false;
			DarkRecipe recipe = DarkRecipe.Sample(seed);
			recipe.Map = way;
			DarkChapter chapter = DarkChapters.All.First(c => c is TheHoard);
			log($"{chapter.Title} {seed}: {string.Join(", ", recipe.Objects.Select(o => o.Item))}; {string.Join(", ", recipe.Loot)}; {recipe.Biome}, size {recipe.Size}");
			DarkFoes.Off = true;
			DarkFountain.Reset();
			string why = DarkFountain.EnterDirectly(Main.LocalPlayer, DarkThemeKind.None, chapter, recipe);
			if (why != null)
				log(why);
			while (DarkFall.Active)
				yield return null;
			foreach (object o in Wait(100))
				yield return o;
			foreach (object o in Read(true))
				yield return o;
			for (int n = 1; n <= 8 && DarkWorldSystem.Active; n++)
			{
				var map = (ChapterMap)DarkWorldSystem.Map;
				string still = $"hoard-{seed}-{n}-{map.Name}";
				log($"{still}, memory {GC.GetTotalMemory(true) >> 20} MB used by the code, {Environment.WorkingSet >> 20} MB in all");
				DarkFoes.Off = map.Foes.Count == 0;
				if (!DarkFoes.Off)
					DarkFoes.ComeIn(map);
				foreach (object o in Wait(50))
					yield return o;
				foreach (object o in Snap(still + "-in"))
					yield return o;
				if (map.Skin is BankSkin { Line: { } line } bank)
				{
					foreach (object o in Talk(t => t.Scenes?.Any(x => x.Sets == line.After(0)) == true))
						yield return o;
					for (int i = 0; i < line.People.Length; i++)
						for (int go = 0; go < 3 && !line.Swapped(i); go++)
						{
							foreach (object o in Talk(t => t.Who == bank.People[i]))
								yield return o;
							if (go == 0)
								foreach (object o in Snap($"{still}-swap{i + 1}"))
									yield return o;
						}
				}
				string[] talks = map.Name switch { "lobby" => new[] { "Silver", "Silver" }, "hall" => new[] { "Snout", "Snout" }, "waiting" => new[] { "Sip", "Sip" }, "last" => new[] { "Turnkey" }, "grand" => new[] { "Brimful" }, "shift" => new[] { "Snout" }, _ => Array.Empty<string>() };
				// (Whoever's waiting for them to walk by)
				foreach (var step in map.Steps.DistinctBy(t => t.scenes).ToList())
				{
					foreach (object o in WalkTo(step.Item1.Center))
					{
						yield return o;
						if (DarkWorldSystem.Text != "")
							break;
					}
					Held.Clear();
					foreach (object o in Read(true))
						yield return o;
					foreach (object o in Snap(still + "-met"))
						yield return o;
				}
				foreach (string who in talks)
				{
					if (map.Name is "lobby" or "hall" && map.GateOpen)
						continue;
					foreach (object o in Talk(t => Is(t, who), yes: who is "Sip" or "Brimful" || map.Name == "shift"))
						yield return o;
				}
				if (talks.Length > 0 && map.Name != "grand")
					foreach (object o in Snap(still + "-after"))
						yield return o;
				if (map.Name == "grand")
				{
					foreach (object o in Fight(still))
						yield return o;
					DarkStory.Set("spared:Brimful");
					foreach (object o in Wait(60))
						yield return o;
					foreach (object o in Snap(still + "-after"))
						yield return o;
				}
				foreach (DarkGadget g in map.Gadgets.Where(g => !g.Solved))
				{
					foreach (PuzzleStep step in g.Solution())
					{
						if (step.To is Vector2 to)
							foreach (object o in WalkTo(to))
								yield return o;
						else
						{
							if (step.Way is DarkWalk.Way press)
								Held.Add(Key(press));
							foreach (object o in Wait(Math.Max(step.Ticks, step.Z ? 12 : 1)))
								yield return o;
							Held.Clear();
							if (step.Z)
								foreach (object o in Tap(Keys.Z))
									yield return o;
						}
						// (Somebody may have something to say about it)
						if (DarkWorldSystem.Text != "")
							foreach (object o in Read(true))
								yield return o;
					}
					foreach (object o in Read(true))
						yield return o;
					foreach (object o in Snap(still + "-solved"))
						yield return o;
				}
				if (map.Name == "office")
					foreach (object o in Talk(t => Is(t, "Turnkey")))
						yield return o;
				if (map.Name == "emptied")
				{
					// (They've got in the coat to have it out)
					foreach (object o in Fight(still))
						yield return o;
					DarkStory.Set("spared:Crew");
					foreach (string who in new[] { "Crew", "Brimful" })
						foreach (object o in Talk(t => Is(t, who)))
							yield return o;
					foreach (object o in Snap(still + "-after"))
						yield return o;
				}
				if (map.Name is "fountain" or "dawn" or "outside")
				{
					foreach (object o in Talk(t => Is(t, map.Name switch { "dawn" => "SilverOut", "outside" => "SipOut", _ => "BrimfulAfter" })))
						yield return o;
					foreach (object o in Snap(still + "-after"))
						yield return o;
					Arrived = true;
					break;
				}
				if (!map.GateOpen)
				{
					log($"stuck in {map.Name}: the way on is still shut");
					break;
				}
				foreach (object o in Onward(still))
					yield return o;
				if (DarkWorldSystem.Map == map)
				{
					log($"stuck in {map.Name} at {DarkWorldSystem.Pos}");
					break;
				}
			}
			DarkFoes.Off = false;
			DarkFountain.Reset();
		}

		/// <summary>
		/// Only stills of every room of its maps, calm and riled, in plain iron (MERCYMODE_DEMO=hoard-look, MERCYMODE_DEMO_ROOM=lobby,hall for
		/// some of them): short, for looking at the drawing.
		/// </summary>
		public static IEnumerable Look(Action<string> log)
		{
			Player p = Main.LocalPlayer;
			foreach (Item worn in p.armor)
				worn.TurnToAir();
			p.armor[0].SetDefaults(Terraria.ID.ItemID.IronHelmet);
			p.armor[1].SetDefaults(Terraria.ID.ItemID.IronChainmail);
			p.armor[2].SetDefaults(Terraria.ID.ItemID.IronGreaves);
			string[] only = (Environment.GetEnvironmentVariable("MERCYMODE_DEMO_ROOM") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);
			int seed = int.TryParse(Environment.GetEnvironmentVariable("MERCYMODE_DEMO_SEED"), out int s) ? s : 3;
			DarkChapter bank = DarkChapters.All.First(c => c is TheHoard);
			foreach (string which in bank.Maps)
			{
				DarkFountain.Reset();
				DarkRecipe recipe = DarkRecipe.Sample(seed);
				recipe.Map = which;
				string why = DarkFountain.EnterDirectly(p, DarkThemeKind.None, bank, recipe);
				if (why != null)
					log(why);
				while (DarkFall.Active)
					yield return null;
				foreach (object o in Wait(100))
					yield return o;
				foreach (object o in Read(true))
					yield return o;
				DarkFoes.Off = true;
				foreach (ChapterMap map in DarkWorldSystem.Place.Rooms.Values.OfType<ChapterMap>().ToList())
				{
					if (only.Length > 0 && !only.Contains(map.Name))
						continue;
					if (map.Skin is BankSkin { Line: { } line })
						DarkStory.Set(line.After(0));
					// (Its puzzles take away the floor that isn't there yet)
					map.ComeIn();
					// A step of a screen at a time, from wherever there's floor closest to it
					var floor = map.Floor(10f).Where(q => !map.Blocked(DarkWorldSystem.Box(q)) && map.ExitAt(DarkWorldSystem.Box(q)) == null).ToList();
					int across = Math.Max(1, (int)Math.Ceiling((map.PixelW - 60f) / 400f)), down = Math.Max(1, (int)Math.Ceiling((map.PixelH - 60f) / 220f));
					for (int i = 0; i < across * down; i++)
					{
						var to = new Vector2(map.PixelW * (i % across + 0.5f) / across, map.PixelH * (i / across + 0.6f) / down);
						DarkWorldSystem.Show(map, floor.OrderBy(q => Vector2.Distance(q, to)).First());
						foreach (bool riled in new[] { false, true })
						{
							foreach (DarkCast who in map.Cast)
								who.Riled = riled;
							foreach (object o in Wait(60))
								yield return o;
							foreach (object o in Snap($"look-{seed}-{which}-{map.Name}-{i}-{(riled ? "riled" : "calm")}"))
								yield return o;
						}
						foreach (DarkCast who in map.Cast)
							who.Riled = false;
					}
					log($"{map.Name}, {Environment.WorkingSet >> 20} MB in all");
				}
			}
			DarkFoes.Off = false;
			DarkFountain.Reset();
		}
	}
}
