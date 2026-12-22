using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MercyMode.Battle;
using MercyMode.Battle.Encounters;
using MercyMode.DarkWorld;
using Terraria;
using Phase = MercyMode.Battle.BattleSystem.Phase;

namespace MercyMode.Lab
{
	/// <summary>
	/// The video of Cyber World's enemies (MERCYMODE_DEMO=tour): a fight with each, played properly (the right ACTs, SPARE,
	/// FIGHT, and a SOUL that dodges), one with two at once, and a few things to press Z at. "FAST" and "NORMAL" in the log
	/// are for speeding up the walks between when it's cut. The lab plays it too, in the original rooms (dark-tour).
	/// </summary>
	public static class DarkTour
	{
		private static Player P => Main.LocalPlayer;
		private static BattleSystem B => BattleSystem.Instance;
		private static Action<string> log;

		/// <summary>Battles over, and how many enemies were in them.</summary>
		public static readonly List<int> Fought = new();
		public static int TopUps { get; private set; }

		/// <summary>MERCYMODE_DEMO_ROOM (part of a room's name) stops in that one only.</summary>
		public static IEnumerable Play(Action<string> logTo)
		{
			log = logTo;
			Fought.Clear();
			TopUps = 0;
			P.GetModPlayer<DarkChests>().Opened.Clear();
			DarkFoes.Off = false;
			DarkFountain.EnterDirectly(P);
			while (DarkFall.Active)
				yield return null;
			log("landed");
			foreach (object o in Wait(130))
				yield return o;
			foreach (object o in Tap(Keys.Z))
				yield return o;
			string room = "", only = Environment.GetEnvironmentVariable("MERCYMODE_DEMO_ROOM") ?? "";
			foreach (object walk in DarkRoute.Play(20))
			{
				if (DarkWorldSystem.Map.Name != room && !DarkWorldSystem.Map.Name.Contains(only))
				{
					DarkFoes.Off = true;
					room = DarkWorldSystem.Map.Name;
				}
				else if (DarkWorldSystem.Map.Name != room)
				{
					DarkMap map = DarkWorldSystem.Map;
					DarkWorldSystem.ScriptKeys.Clear();
					log("NORMAL " + (room = map.Name));
					Vector2 back = DarkWorldSystem.Pos;
					foreach (object o in Stop(map, room))
						yield return o;
					if (only != "" || room.EndsWith("prefountain"))
						break;
					// The rest of the room is only walked through
					DarkFoes.Off = true;
					DarkWorldSystem.Pos = back;
					log("FAST");
				}
				yield return walk;
			}
			DarkWorldSystem.ScriptKeys.Clear();
			foreach (object o in Wait(60))
				yield return o;
			DarkFoes.Off = false;
			log("END");
		}

		private static IEnumerable Stop(DarkMap map, string room)
		{
			DarkFoes.Off = false;
			DarkFoes.ComeIn(map);
			foreach (object o in Wait(30))
				yield return o;
			IEnumerable Do(params IEnumerable[] parts) => parts.SelectMany(p => p.Cast<object>());
			IEnumerable steps = room switch
			{
				"room_dw_cyber_savepoint" => Do(Meet(map, FoeKind.Naglet, fightFrom: 99), Use(map, ThingKind.Star)),
				"room_dw_cyber_battle_maze_1" => Do(Meet(map, FoeKind.Cordell, fightFrom: 4), Use(map, ThingKind.Chest)),
				"room_dw_cyber_music_bullet" => Do(Meet(map, FoeKind.Whirrby, fightFrom: 99), Use(map, ThingKind.Look)),
				"room_dw_cyber_tasque_battle" => Do(Meet(map, FoeKind.Cordell, fightFrom: 3, two: true), Use(map, ThingKind.Sign)),
				"room_dw_mansion_prefountain" => Use(map, ThingKind.Shop),
				// The original map
				"field" => Do(Meet(map, FoeKind.Naglet, fightFrom: 99), Meet(map, FoeKind.Cordell, fightFrom: 3, two: true), Use(map, ThingKind.Star)),
				_ => Array.Empty<object>(),
			};
			foreach (object o in steps)
				yield return o;
		}

		// ------------------------------------------------------------------ the rooms

		private static IEnumerable Use(DarkMap map, ThingKind kind)
		{
			DarkFoes.Off = true;
			DarkThing t = map.Things.FirstOrDefault(x => x.Kind == kind);
			if (t == null || DarkRoute.Beside(map, t) is not (Vector2 at, DarkWalk.Way way))
			{
				log($"no {kind} to use");
				yield break;
			}
			foreach (object o in GoTo(at, 60 * 6))
				yield return o;
			DarkWorldSystem.Walk.Facing = way;
			log("uses " + kind);
			foreach (object o in Wait(30))
				yield return o;
			// Again after the first time, for whoever has more to say (and the chest, that's empty)
			for (int time = 0; time < (kind is ThingKind.Chest or ThingKind.Look ? 2 : 1); time++)
			{
				foreach (object o in Tap(Keys.Z))
					yield return o;
				for (int page = 0; page < 5 && DarkWorldSystem.Text != ""; page++)
				{
					log("  " + DarkWorldSystem.Text.Replace("\n", " / "));
					// Typed out, and time to read it
					foreach (object o in Wait(DarkWorldSystem.Text.Length * 2 + 75))
						yield return o;
					foreach (object o in Tap(Keys.Z))
						yield return o;
				}
				foreach (object o in Wait(25))
					yield return o;
			}
		}

		/// <summary>On foot if it's not far, and the rest of the way in one go.</summary>
		private static IEnumerable GoTo(Vector2 to, int most)
		{
			foreach (object o in DarkRoute.WalkTo(to))
			{
				if (BattleSystem.Active || --most < 0)
					break;
				yield return o;
			}
			DarkWorldSystem.ScriptKeys.Clear();
			if (!BattleSystem.Active && Vector2.Distance(DarkWorldSystem.Pos, to) > 3f)
				DarkWorldSystem.Pos = to;
		}

		private static IEnumerable Meet(DarkMap map, FoeKind kind, int fightFrom, bool two = false)
		{
			var here = DarkFoes.In(map);
			DarkFoe foe = here.FirstOrDefault(f => f.Kind == kind);
			if (foe == null)
			{
				log($"no {kind} here");
				yield break;
			}
			DarkFoe other = two ? here.FirstOrDefault(f => f != foe) : null;
			// Near enough to see it wander, and then on up to it
			// (with nothing in between, slides least of all: there's no walking back up one)
			bool Clear(Vector2 from)
			{
				int steps = (int)(Vector2.Distance(from, foe.Pos) / 4f) + 1;
				for (int i = 0; i <= steps; i++)
				{
					RectangleF at = DarkWorldSystem.Box(Vector2.Lerp(from, foe.Pos, i / (float)steps));
					if (map.Blocked(at) || map.Slides.Any(s => s.Touches(at)))
						return false;
				}
				return true;
			}
			if (Vector2.Distance(DarkWorldSystem.Pos, foe.Pos) > 200f || !Clear(DarkWorldSystem.Pos))
				DarkWorldSystem.Pos = map.Floor(5f).Where(Clear).OrderBy(p => Math.Abs(Vector2.Distance(p, foe.Pos) - 110f)).FirstOrDefault(DarkWorldSystem.Pos);
			for (int i = 0; i < 60; i++)
			{
				if (other != null)
					other.Pos = foe.Pos + new Vector2(30f, 0f);
				yield return null;
			}
			for (int tries = 0; tries < 40 && !BattleSystem.Active; tries++)
			{
				int n = 0;
				foreach (object o in DarkRoute.WalkTo(foe.Pos))
				{
					if (BattleSystem.Active || ++n > 30)
						break;
					if (other != null)
						other.Pos = foe.Pos + new Vector2(30f, 0f);
					yield return o;
				}
				DarkWorldSystem.ScriptKeys.Clear();
				yield return null;
			}
			if (!BattleSystem.Active)
			{
				log($"never met {kind}");
				yield break;
			}
			foreach (object o in Battle(fightFrom))
				yield return o;
			foreach (object o in Wait(60))
				yield return o;
		}

		// ------------------------------------------------------------------ the battle

		private static List<Encounter> Living() => B.LabEnemies.Where(e => !e.Out && e.E.Alive).Select(e => e.E).ToList();

		private static IEnumerable Battle(int fightFrom)
		{
			P.statLife = P.statLifeMax2;
			int turn = 0, since = 0, most = B.LabEnemies.Count, menu = 0;
			Phase was = Phase.None;
			Encounter target = null, hit = null;
			float hitLife = 0f;
			string act = null;
			log($"battle: {string.Join(" and ", B.LabEnemies.Select(e => e.E.Name))}");
			for (int i = 0; i < 60 * 420 && BattleSystem.Active; i++)
			{
				Phase now = B.LabPhase;
				if (now != was)
				{
					(was, since) = (now, 0);
					BattleSystem.ScriptKeys.Clear();
					if (now == Phase.Menu && Living() is { Count: > 0 } living)
					{
						turn++;
						most = Math.Max(most, B.LabEnemies.Count);
						target = living.FirstOrDefault(e => e.Mercy >= 100f) ?? living[(turn - 1) % living.Count];
						// (A weapon that only tickles them would take all day: then it's back to talking)
						if (hit != null && hitLife - hit.Life < hit.LifeMax / 6)
							fightFrom = int.MaxValue;
						menu = target.Mercy >= 100f ? 3 : turn >= fightFrom ? 0 : 1;
						(hit, hitLife) = menu == 0 ? (target, target.Life) : (null, 0);
						act = (target as DarkEnemy)?.Answer;
						if (P.statLife < P.statLifeMax2 / 3)
						{
							P.statLife = P.statLifeMax2;
							TopUps++;
							log("  (HP filled up for the video)");
						}
						log($"  turn {turn}: {(menu == 3 ? "SPARE" : menu == 0 ? "FIGHT" : "ACT " + act)} on {target.Name} ({target.Mercy:0} MERCY, {target.Life} HP)");
					}
				}
				since++;
				if (now == Phase.EnemyTurn)
				{
					Dodge();
					yield return null;
					continue;
				}
				Keys? press = now switch
				{
					// Long enough to read what's up with it
					Phase.Menu => since < 150 || since % 14 != 0 ? null : B.LabMenuChoice == menu ? Keys.Z : Keys.Right,
					Phase.EnemySelect => since % 22 != 21 ? null : B.LabListIndex == Math.Max(0, Living().IndexOf(target)) ? Keys.Z : Keys.Down,
					Phase.ActSelect => since % 22 != 21 ? null : ToAct(act),
					Phase.WeaponSelect => since % 30 == 29 ? Keys.Z : null,
					Phase.FightBar => since > 30 && since % 9 == 0 ? Keys.Z : null,
					Phase.Intro or Phase.Outro or Phase.EnemyIntro or Phase.EnemyOutro or Phase.FightResult => null,
					_ => since % 130 == 129 ? Keys.Z : null,
				};
				if (press is Keys k)
					foreach (object o in Press(k))
						yield return o;
				yield return null;
			}
			BattleSystem.ScriptKeys.Clear();
			Fought.Add(most);
			log($"battle over after {turn} turns: {!BattleSystem.Active}");
		}

		/// <summary>Two columns, left to right and then down.</summary>
		private static Keys ToAct(string name)
		{
			int want = Math.Max(0, B.LabTarget.Acts(B).FindIndex(a => a.Name == name)), at = B.LabListIndex;
			return want == at ? Keys.Z : want % 2 != at % 2 ? (want % 2 > at % 2 ? Keys.Right : Keys.Left) : want > at ? Keys.Down : Keys.Up;
		}

		private static readonly Vector2[] ways =
		{
			Vector2.Zero, new(1f, 0f), new(-1f, 0f), new(0f, 1f), new(0f, -1f), new(1f, 1f), new(1f, -1f), new(-1f, 1f), new(-1f, -1f),
		};

		/// <summary>Holds the arrows for whichever way has the most room over the next half second. Decent, not perfect.</summary>
		private static void Dodge()
		{
			Vector2 soul = B.SoulCenter, middle = B.Box.Center.ToVector2();
			float Danger(Vector2 way)
			{
				float sum = 0f;
				for (int t = 3; t <= 30; t += 3)
				{
					Vector2 at = soul + way * 2f * Math.Min(t, 15);
					at.X = MathHelper.Clamp(at.X, B.Box.Left + 10, B.Box.Right - 10);
					at.Y = MathHelper.Clamp(at.Y, B.Box.Top + 10, B.Box.Bottom - 10);
					foreach (Bullet b in B.Bullets)
					{
						if (!b.Harmful)
							continue;
						Vector2 d = b.Position + b.Velocity * t - at;
						float gap = Math.Max(Math.Abs(d.X) - b.HitSize.X / 2f, Math.Abs(d.Y) - b.HitSize.Y / 2f) - 6f;
						sum += gap < 2f ? 40f / t : 1f / gap;
					}
					sum += Vector2.Distance(at, middle) * 0.0006f;
				}
				return sum;
			}
			Vector2 best = ways.OrderBy(Danger).First();
			BattleSystem.ScriptKeys.Clear();
			if (best.X != 0f)
				BattleSystem.ScriptKeys.Add(best.X > 0f ? Keys.Right : Keys.Left);
			if (best.Y != 0f)
				BattleSystem.ScriptKeys.Add(best.Y > 0f ? Keys.Down : Keys.Up);
		}

		// ------------------------------------------------------------------ keys

		private static IEnumerable Wait(int t)
		{
			for (int i = 0; i < t; i++)
				yield return null;
		}

		private static IEnumerable Tap(Keys k)
		{
			DarkWorldSystem.ScriptKeys.Add(k);
			yield return null;
			yield return null;
			DarkWorldSystem.ScriptKeys.Remove(k);
			yield return null;
		}

		private static IEnumerable Press(Keys k)
		{
			BattleSystem.ScriptKeys.Add(k);
			yield return null;
			BattleSystem.ScriptKeys.Remove(k);
			yield return null;
		}
	}
}
