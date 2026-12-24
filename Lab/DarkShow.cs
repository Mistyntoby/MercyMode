using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MercyMode.Battle;
using MercyMode.DarkWorld;
using MercyMode.DarkWorld.Chapters;

namespace MercyMode.Lab
{
	/// <summary>
	/// Stills of the chapters' puzzles while somebody's playing them (MERCYMODE_DEMO=puzzles): one of each sort, played by its
	/// own Solution() with real keys. The lab plays the script too (dark-puzzle-show), so that it's known to get through.
	/// </summary>
	public static class DarkShow
	{
		/// <summary>So many pictures of a puzzle at the most, and this many ticks between them.</summary>
		private const int Most = 7, Apart = 100;

		public static readonly List<string> Played = new();

		private static int taken, since;
		private static string name;

		public static IEnumerable Play(IEnumerable<DarkChapter> chapters, Action<string> log)
		{
			Played.Clear();
			int seed = int.TryParse((Environment.GetEnvironmentVariable("MERCYMODE_DEMO_SEED") ?? "1").Split(',', ':')[0], out int s) ? s : 1;
			foreach (DarkChapter c in chapters)
			{
				var seen = new HashSet<Type>();
				foreach (string map in c.Maps)
				{
					DarkFountain.Reset();
					DarkRecipe recipe = DarkRecipe.Sample(seed);
					recipe.Map = map;
					if (DarkFountain.EnterDirectly(Terraria.Main.LocalPlayer, DarkThemeKind.None, c, recipe) is string why)
						log(why);
					while (DarkFall.Active)
						yield return null;
					foreach (ChapterMap m in DarkWorldSystem.Place.Rooms.Values.OfType<ChapterMap>().ToList())
						foreach (DarkGadget g in m.Gadgets.ToList())
						{
							if (!seen.Add(g.GetType()))
								continue;
							(name, taken, since) = ($"{c.Name}-{map}-{m.Name}-{g.GetType().Name}", 0, Apart - 30);
							log(name);
							foreach (string need in (g.Needs ?? "").Split('&', StringSplitOptions.RemoveEmptyEntries).Where(n => !n.StartsWith('!')))
								DarkStory.Set(need);
							DarkFoes.Off = true;
							DarkWorldSystem.Show(m, m.Start != Vector2.Zero ? m.Start : m.Arrivals.Values.First());
							m.ComeIn();
							foreach (object o in Hold(20))
								yield return o;
							string stuck = null;
							int left = 60 * 150;
							foreach (PuzzleStep step in g.Solution())
							{
								foreach (object o in Do(m, step))
								{
									// (Whoever starts a fight ends the show)
									if (--left < 0 || BattleSystem.Active || o is string)
									{
										stuck = o as string ?? (left < 0 ? "takes forever" : null);
										left = -1;
										break;
									}
									yield return o;
								}
								if (left < 0)
									break;
							}
							DarkWorldSystem.ScriptKeys.Clear();
							log(stuck != null ? $"STUCK {name}: {stuck}" : "  done");
							if (stuck == null)
								Played.Add(name);
							// (What's said when it's done)
							taken = Math.Min(taken, Most - 1);
							since = Apart - 40;
							if (!BattleSystem.Active)
								foreach (object o in Hold(50, read: false))
									yield return o;
							foreach (Terraria.NPC foe in Terraria.Main.npc.Where(n => n.active && BattleSystem.Active).ToList())
								foe.active = false;
							for (int i = 0; i < 600 && BattleSystem.Active; i++)
								yield return null;
						}
				}
			}
			DarkWorldSystem.ScriptKeys.Clear();
			DarkFoes.Off = false;
			DarkFountain.Reset();
		}

		private static IEnumerable Do(ChapterMap m, PuzzleStep step)
		{
			if (step.To is Vector2 to)
			{
				List<Vector2> path = step.Ticks == 1 ? new List<Vector2> { to } : LabSystem.PathTo(m, DarkWorldSystem.Pos, to);
				if (path == null)
				{
					yield return $"no way to {TileGadget.Under(to)}";
					yield break;
				}
				foreach (Vector2 p in path)
					for (int go = 0; ; go++)
					{
						Vector2 d = p - DarkWorldSystem.Pos;
						if (Math.Abs(d.X) <= 1.6f && Math.Abs(d.Y) <= 1.6f)
							break;
						if (go > 300)
						{
							yield return $"stuck on the way to {TileGadget.Under(to)}";
							yield break;
						}
						Keys k = Math.Abs(d.X) > 1.6f ? d.X < 0f ? Keys.Left : Keys.Right : d.Y < 0f ? Keys.Up : Keys.Down;
						foreach (object o in Hold(1, true, k))
							yield return o;
					}
			}
			else if (step.Way is DarkWalk.Way way)
			{
				foreach (object o in Hold(step.Ticks, true, LabSystem.Key(way)))
					yield return o;
				if (step.Z)
				{
					foreach (object o in Hold(1, true, Keys.Z))
						yield return o;
					foreach (object o in Hold(1))
						yield return o;
				}
			}
			else
				foreach (object o in Hold(step.Ticks))
					yield return o;
		}

		/// <summary>So many ticks with these keys down. What's being said is read first, without them, and a picture taken now and then.</summary>
		private static IEnumerable Hold(int ticks, bool read = true, params Keys[] keys)
		{
			for (int i = 0, at = 0; i < ticks; at++)
			{
				bool talks = DarkWorldSystem.Text != "";
				DarkWorldSystem.ScriptKeys.Clear();
				// (Pictures don't take time in the game: it's between two ticks)
				if (++since >= Apart && taken < Most)
				{
					DemoRecorder.Snap = $"{name}-{taken++}";
					since = 0;
					while (DemoRecorder.Snap != null)
						yield return null;
				}
				if (talks && read)
					DarkWorldSystem.ScriptKeys.Add(at % 2 == 0 ? Keys.X : Keys.Z);
				else
				{
					if (!DarkStage.Active)
						DarkWorldSystem.ScriptKeys.UnionWith(keys);
					i++;
				}
				yield return null;
			}
			DarkWorldSystem.ScriptKeys.Clear();
		}
	}
}
