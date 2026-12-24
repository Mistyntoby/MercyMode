using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using MercyMode.Battle.Encounters;
using MercyMode.DarkWorld;
using MercyMode.DarkWorld.Chapters;
using Terraria;
using Terraria.ModLoader.IO;

namespace MercyMode.Lab
{
	/// <summary>
	/// Every chapter, for many made-up rooms: the way to the fountain, everything in reach, every word short enough, and the
	/// same rooms again from what's saved. A new chapter is in here by itself.
	/// </summary>
	public partial class LabSystem
	{
		private const int ChapterSeeds = 40;

		/// <summary>What's wrong, all of it, rather than one a run.</summary>
		private static readonly HashSet<string> wrong = new();

		/// <summary>Tunes already listened to this run.</summary>
		private static readonly HashSet<string> tunes = new();

		private static void Note(bool ok, string what)
		{
			if (!ok)
				wrong.Add(what);
		}

		private IEnumerable DarkChaptersRun()
		{
			yield return Until(() => !BattleSystem.Active, "no battle", 60 * 10);
			ClearEnemies();
			DarkFountain.Reset();
			Check(DarkChapters.All.Count > 0, "no chapters");
			wrong.Clear();
			tunes.Clear();

			// Who lives where, off the Bestiary
			foreach (DarkBiome biome in Enum.GetValues<DarkBiome>())
			{
				List<string> locals = DarkRecipe.Neighbours(biome);
				Log($"    {biome}: {locals.Count} kinds of enemies ({string.Join(", ", locals.Take(5))})");
				Check(locals.Count > 0, $"nobody lives in {biome}");
			}

			// The room maker by itself: it has to come up with something for any numbers
			foreach (RoomMaker.Style shape in Enum.GetValues<RoomMaker.Style>())
			{
				int failed = 0;
				for (int seed = 0; seed < 60; seed++)
				{
					try
					{
						new RoomMaker { Shape = shape, Width = 24 + seed % 5 * 3, Height = 16 + seed % 4 * 2, West = "1", East = "2", North = seed % 3 == 0 ? "3" : "", Holds = "cSZ" }.Make(new DarkRecipe { Seed = seed }, "try");
					}
					catch (InvalidOperationException e)
					{
						failed++;
						Log("    " + e.Message);
					}
				}
				Check(failed == 0, $"{shape}: {failed} of 60 rooms couldn't be made");
			}
			yield return null;

			// An object nobody drew, dressed up
			var px = Enumerable.Repeat(new Color(150, 90, 50), 32 * 32).ToArray();
			foreach (var (name, body) in CostumeBody.All)
				foreach (int side in new[] { 2, 12, 32, 180 })
					foreach (bool creature in new[] { false, true })
					{
						Color[,] thing = Costume.Halve(px.Take(1).SelectMany(c => Enumerable.Repeat(c, side * side)).ToArray(), side, side, Color.White);
						Color[] art = Costume.Dress(thing, thing, body, creature, creature, side, -1, out int w, out int h);
						Check(art.Length == w * h && h % 12 == 0 && w is > 60 and <= 120 && h / 4 > (name == CostumeBody.Crew ? 45 : 60) && h / 4 <= 129 && art.Any(c => c.A > 0), $"{name} with something {side} wide came out {w} x {h}");
					}

			PlaySharedPuzzles();
			yield return null;

			var picked = new Dictionary<string, int>();
			for (int seed = 0; seed < 400; seed++)
			{
				string name = DarkChapters.For(DarkRecipe.Sample(seed))?.Title ?? "none";
				picked[name] = picked.GetValueOrDefault(name) + 1;
			}
			Log("    400 rooms: " + string.Join(", ", picked.Select(k => $"{k.Key} {k.Value}")));
			Check(!picked.ContainsKey("none"), "a room without a chapter");

			var kinds = new Dictionary<string, FoeKind>();
			foreach (DarkChapter c in DarkChapters.All)
				for (int seed = 0; seed < ChapterSeeds; seed++)
				{
					DarkRecipe r = DarkRecipe.Sample(seed);
					r.Map = c.Maps[seed % c.Maps.Length];
					CheckChapter(c, r, $"{c.Name} {seed} {r.Map}", kinds, seed < c.Maps.Length);
					yield return null;
				}

			// One room, sealed and made again and again: never the same map twice running, never quite the same place
			for (int spot = 0; spot < 8; spot++)
			{
				DarkHistory.Clear();
				var at = new Point(200 + spot * 40, 300);
				string before = "", rows = "";
				for (int n = 1; n <= 7; n++)
				{
					DarkRecipe r = DarkRecipe.Sample(spot);
					r.After(null, at);
					DarkChapters.Begin(r, at);
					string map = DarkChapters.Now.Name + " " + r.Map, now = Rows(DarkChapters.Now.Build(r));
					Note(DarkChapters.Now.Maps.Length == 1 || map != before, $"fountain {n} in room {spot} is {map} again");
					Note(now != rows, $"fountain {n} in room {spot} is the very same place ({map})");
					(before, rows) = (map, now);
				}
			}
			DarkHistory.Clear();
			DarkChapters.Forget();

			// Every enemy that could turn up: its words, and its attacks start
			foreach (int id in Enum.GetValues<DarkBiome>().SelectMany(b => new DarkRecipe { Locals = DarkRecipe.Neighbours(b) }.LocalIds).Distinct())
				if (RoomFoes.Of(id) is FoeKind k)
					kinds.TryAdd(k.Key, k);
			// (Some of them are only there to talk)
			foreach (FoeKind k in kinds.Values.Where(k => k.Fight != null))
			{
				Note(k.Name == k.Name.ToUpperInvariant() && k.Name.Length <= 13, $"{k.Key}: the name {k.Name}");
				DarkEnemy e = k.Fight();
				foreach ((string text, int columns, int lines) in e.Words(k.Name))
					Fits(k.Key, text, columns, lines);
				e.Npc = Terraria.ID.ContentSamples.NpcsByNetId[Terraria.ID.NPCID.BlueSlime];
				for (e.Turn = 0; e.Turn < 4; e.Turn++)
					Note(e.NextAttack(BattleSystem.Instance) != null, $"{k.Key}: no attack on turn {e.Turn}");
			}
			Log($"    {kinds.Count} kinds of enemies read");
			foreach (string w0 in wrong.Take(60))
				foreach (string line in w0.Split((char)10))
					Log("    WRONG: " + line);
			Check(wrong.Count == 0, $"{wrong.Count} things wrong with the chapters");

			// In for real: talk to the first one, fight, come back out, and go in again
			DarkChapter first = DarkChapters.All.OrderBy(c => c.Name, StringComparer.Ordinal).First();
			Check(DarkFountain.EnterDirectly(P, DarkThemeKind.None, first, DarkRecipe.Sample(3)) == null, "couldn't enter");
			yield return Until(() => !DarkFall.Active, "landing", 60 * 20);
			Check(DarkWorldSystem.Place.Rooms[DarkWorldSystem.Place.First] is ChapterMap, "that isn't the chapter's room");
			DarkWorldSystem.Exit();
			yield return Until(() => DarkFountain.Phase == FountainPhase.None, "being back", 60 * 5);
			DarkFountain.Reset();
		}

		/// <summary>
		/// Not a test: writes down everything that every room of a chapter would draw, for tools/art/room_preview.py to make
		/// pictures of. MERCYMODE_PICTURES: the chapter's class, and how many seeds (EmptyHouse 3), and which is the first (EmptyHouse 1 38).
		/// </summary>
		private IEnumerable DarkPictures()
		{
			string[] want = (Environment.GetEnvironmentVariable("MERCYMODE_PICTURES") ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
			if (want.Length == 0)
				yield break;
			var all = DrDraw.Traced = new List<string>();
			try
			{
				foreach (DarkChapter c in DarkChapters.All.Where(c => c.GetType().Name == want[0]))
					foreach (string map in c.Maps)
						for (int seed = int.Parse(want.ElementAtOrDefault(2) ?? "0"), last = seed + int.Parse(want.ElementAtOrDefault(1) ?? "1"); seed < last; seed++)
						{
							DarkRecipe r = DarkRecipe.Sample(seed);
							r.Map = map;
							DarkStory.Begin();
							foreach (ChapterMap m in c.Build(r).Rooms.Values.OfType<ChapterMap>())
							{
								DrDraw.Trace("room", $"{map}-{seed}-{m.Name}", m.PixelW, m.PixelH, m.Start.X, m.Start.Y);
								m.ComeIn();
								m.Actors.Clear();
								m.Draw(Vector2.Zero, new Vector2(m.PixelW, m.PixelH), 0);
								m.DrawOver(Vector2.Zero, new Vector2(m.PixelW, m.PixelH), DarkWorldSystem.Feet, 0);
								foreach (Vector2 at in DarkFoes.Spots(m, m.Foes.Count))
									DrDraw.Trace("foe", at.X, at.Y);
							}
						}
			}
			finally
			{
				DrDraw.Traced = null;
			}
			System.IO.File.WriteAllLines(System.IO.Path.Combine(Environment.GetEnvironmentVariable("MERCYMODE_LAB_OUT"), "pictures.txt"), all);
			Check(all.Count > 0, $"no chapter called {want[0]}");
		}

		/// <summary>
		/// Everyone the chapters have by name, one of each sort of furniture and one of each kind of Terraria's own: four turns
		/// of a real battle each. Every attack has to make bullets, and standing still mustn't beat them.
		/// </summary>
		private IEnumerable DarkChapterFights()
		{
			wrong.Clear();
			var kinds = new List<FoeKind>();
			foreach (DarkChapter c in DarkChapters.All)
				foreach (string map in c.Maps)
				{
					DarkRecipe r = DarkRecipe.Sample(1);
					r.Map = map;
					kinds.AddRange(c.Build(r).Rooms.Values.OfType<ChapterMap>().SelectMany(m => m.Cast).Select(who => who.Kind).Where(k => k.Fight != null));
				}
			foreach (ObjectFamily family in Enum.GetValues<ObjectFamily>())
				kinds.Add(RoomFoes.Of(new RoomObject("WoodenChair", family, 1)));
			kinds.AddRange(Enum.GetValues<DarkBiome>().SelectMany(b => new DarkRecipe { Locals = DarkRecipe.Neighbours(b) }.LocalIds).Distinct()
				.GroupBy(id => EnemyFamilies.For(Terraria.ID.ContentSamples.NpcsByNetId[id]).GetType()).Select(g => RoomFoes.Of(g.First())));
			yield return IntoField();
			DarkFoes.Only(DarkWorldSystem.Map, null);
			foreach (FoeKind kind in kinds.DistinctBy(k => k.Key))
			{
				Heal();
				Check(DarkFoes.Challenge(new DarkCast { Key = "Lab", Kind = kind, Feet = DarkWorldSystem.Pos }), $"no battle with {kind}");
				int total = 0;
				for (int turn = 0; turn < 4 && BattleSystem.Active; turn++)
				{
					Heal();
					yield return Menu();
					yield return Choose(4);
					yield return Until(() => B.LabPhase == BattleSystem.Phase.EnemyTurn, "the enemy's turn");
					string attack = B.LabAttack?.GetType().Name;
					int bullets = 0, hits = 0, life = P.statLife;
					while (B.LabPhase == BattleSystem.Phase.EnemyTurn)
					{
						bullets = Math.Max(bullets, B.Bullets.Count);
						hits += P.statLife < life ? 1 : 0;
						Heal();
						life = P.statLife;
						yield return null;
					}
					Log($"    {kind} {attack}: up to {bullets} bullets, {hits} hits on a SOUL that doesn't move");
					Note(bullets > 0 || hits > 0, $"{kind}: {attack} made no bullets");
					total += hits;
				}
				// (One attack can miss by luck, not all four)
				Note(total > 1, $"{kind}: standing still beats {kind.Name}");
				foreach (NPC n in B.Encounters.SelectMany(e => e.Members()).ToList())
					n.active = false;
				yield return WaitForEnd();
				yield return Wait(3);
			}
			DarkFountain.Reset();
			DarkFoes.Off = true;
			foreach (string w0 in wrong)
				Log("    WRONG: " + w0);
			Check(wrong.Count == 0, $"{wrong.Count} attacks to look at");
		}

		/// <summary>
		/// Everyone the chapters have by name, spared their own way (<see cref="SpareRule"/>): with what works each turn, and
		/// DEFEND when nothing does yet. Then the king again by somebody who can't keep still, who gets nowhere.
		/// </summary>
		private IEnumerable DarkChapterSpares()
		{
			wrong.Clear();
			var kinds = new List<FoeKind>();
			foreach (DarkChapter c in DarkChapters.All)
				foreach (string map in c.Maps)
				{
					DarkRecipe r = DarkRecipe.Sample(1);
					r.Map = map;
					kinds.AddRange(c.Build(r).Rooms.Values.OfType<ChapterMap>().SelectMany(m => m.Cast).Select(who => who.Kind).Where(k => k.Fight != null));
				}
			var named = kinds.DistinctBy(k => k.Key).ToList();
			var rules = new Dictionary<string, List<string>>();
			yield return IntoField();
			DarkFoes.Only(DarkWorldSystem.Map, null);
			foreach ((FoeKind kind, bool restless) in named.Select(k => (k, false)).Concat(named.Where(k => ((DarkEnemy)k.Fight()).Rule is DarkWorld.Chapters.GazeRule).Select(k => (k, true))))
			{
				Heal();
				P.GetModPlayer<MercyPlayer>().TP = 0f;
				Check(DarkFoes.Challenge(new DarkCast { Key = "Lab", Kind = kind, Feet = DarkWorldSystem.Pos }), $"no battle with {kind}");
				var e = (DarkEnemy)B.Encounters.First();
				int turns = 0;
				for (; turns < (restless ? 2 : 20); turns++)
				{
					yield return Menu();
					Check(BattleSystem.Active && e.Alive, $"{kind}: the battle was over before it was spared");
					if (e.Mercy >= 100f)
						break;
					string line = B.LabRawText, did = e.Answer;
					if (did != null)
					{
						ActOption act = e.Acts(B).First(a => a.Name == did);
						P.GetModPlayer<MercyPlayer>().TP -= act.TPCost;
						Note(P.GetModPlayer<MercyPlayer>().TP >= 0f, $"{kind}: {did} can't be paid for");
						act.Run(B);
					}
					yield return Choose(4);
					yield return Until(() => B.LabPhase is BattleSystem.Phase.EnemyTurn, "the enemy's turn");
					Rectangle box = B.Box;
					while (B.LabPhase == BattleSystem.Phase.EnemyTurn)
					{
						if (restless)
							down.Add(Microsoft.Xna.Framework.Input.Keys.Left);
						else
							B.Bullets.Clear();
						box = B.Box;
						Heal();
						yield return null;
					}
					down.Clear();
					if (!restless)
						Log($"    {kind.Name}: \"{line.Replace((char)10, '/')}\" {did ?? "DEFEND"}, box {box.Width}: {e.Mercy} MERCY");
				}
				if (restless)
					Note(e.Mercy == 0f, $"{kind}: {e.Mercy} MERCY for somebody who kept moving");
				else
				{
					Note(e.Mercy >= 100f, $"{kind}: only {e.Mercy} MERCY after {turns} turns");
					Note(turns >= 3, $"{kind}: spared in {turns} turns");
					string rule = e.Rule.GetType().Name;
					rules.TryAdd(rule, new());
					rules[rule].Add(kind.Name);
				}
				foreach (NPC n in B.Encounters.SelectMany(x => x.Members()).ToList())
					n.active = false;
				yield return WaitForEnd();
				yield return Wait(3);
			}
			foreach (var (rule, who) in rules)
				Log($"    {rule}: {string.Join(", ", who)}");
			DarkFountain.Reset();
			DarkFoes.Off = true;
			foreach (string w0 in wrong)
				Log("    WRONG: " + w0);
			Check(wrong.Count == 0, $"{wrong.Count} people who can't be spared their way");
		}

		private static void Fits(string where, string text, int columns, int lines)
		{
			string plain = Regex.Replace(Regex.Replace(text ?? "", @"\[/?\w+\]", ""), @"\{\w+\}", "99");
			string[] wrapped = DrDraw.WrapColumns(plain, columns).Split('\n');
			Note(wrapped.Length <= lines && wrapped.All(l => l.Length <= columns), $"{where}: more than {lines} lines of {columns}: {plain.Replace("\n", " / ")}");
		}

		private static string Rows(DarkPlace p) => string.Join("\n\n", p.Rooms.Values.Select(m => m.Name + "\n" + (m is ChapterMap t ? string.Join("\n", t.Rows) : "") + string.Join(",", m.Foes)
			+ string.Join("|", m.Things.Select(t => t.Text + (t.Scenes == null ? "" : string.Join("/", t.Scenes.SelectMany(s => s.All()).SelectMany(s => s.Pages)))))));

		private void CheckChapter(DarkChapter c, DarkRecipe r, string name, Dictionary<string, FoeKind> kinds, bool tell)
		{
			// Through a save and back, it has to be the same place
			var file = new System.IO.MemoryStream();
			TagIO.ToStream(r.Save(), file);
			file.Position = 0;
			DarkRecipe again = DarkRecipe.Load(TagIO.FromStream(file));
			DarkStory.Begin();
			DarkPlace place = c.Build(r);
			Note(Rows(place) == Rows(c.Build(again)), $"{name}: different after saving");
			Fits(name, c.Arrival(r), DrDraw.WriterColumns, 3);

			string problems = string.Join("; ", place.Problems());
			Note(problems == "", $"{name}: {problems}");
			DarkStory.AllOpen = true;
			bool there = DarkRoute.Exists(place, out string how);
			if (!there)
				foreach (DarkMap m in place.Rooms.Values)
					if (m is ChapterMap t)
						foreach (string row in t.Rows)
							Log($"    {m.Name} {row}");
			Note(there, $"{name}: no way to the fountain: {how}");
			if (tell)
			{
				Log($"    {name}: {how}");
				foreach (DarkMap m in place.Rooms.Values)
					if (m is ChapterMap t)
					{
						Log($"    {m.Name}, enemies: {string.Join(", ", m.Foes)}");
						foreach (string row in t.Rows)
							Log("      " + row);
					}
			}

			// What each gate waits for is something that can happen
			var flags = new HashSet<string> { "been", "last:spared", "last:beaten" };
			flags.UnionWith(c.Maps.Select(m => "map:" + m));
			foreach (DarkMap m in place.Rooms.Values)
			{
				if (m is ChapterMap t)
					foreach (DarkCast who in t.Cast)
					{
						kinds.TryAdd(who.Kind.Key, who.Kind);
						if (who.Scenes.SelectMany(s => s.All()).Any(s => s.Fights))
							flags.UnionWith(new[] { "beat:" + who.Key, "spared:" + who.Key });
					}
				// (By walking into them, or in the middle of a puzzle)
				foreach (var (who, said) in m.Steps.Select(s => (s.who, s.scenes)).Concat(m.Gadgets.Select(g => (g.DoneBy, g.Scenes().ToArray()))))
					if (who != null && said.Where(s => s != null).SelectMany(s => s.All()).Any(s => s.Fights))
						flags.UnionWith(new[] { "beat:" + who.Key, "spared:" + who.Key });
				flags.UnionWith(m.Gadgets.SelectMany(g => new[] { g.Flag, g.Misses }));
				flags.UnionWith(Scenes(m).SelectMany(s => DarkStory.Names(s.Sets)));
			}
			Note(place.Rooms.Values.SelectMany(m => m.Gadgets).GroupBy(g => g.Key).All(g => g.Count() == 1), $"{name}: two puzzles with one name");
			foreach (DarkMap m in place.Rooms.Values)
			{
				Note(m.Music == null || m.Music.Ours && m.Music.Exists, $"{c.Name}, {m.Name}: no {m.Music?.File} in the mod");
				if (m.Music?.Exists == true && tunes.Add(m.Music.File))
					try
					{
						var (pcm, rate, channels) = Deltarune.AudioDecoder.DecodeOgg(Terraria.ModLoader.ModContent.GetFileBytes(m.Music.File));
						Log($"    {m.Music.File}: {pcm.Length / 2f / channels / rate:0.0} s");
						Note(pcm.Length > 0, $"{m.Music.File} is empty");
					}
					catch (Exception e)
					{
						Note(false, $"{m.Music.File} can't be played: {e.Message}");
					}
				foreach (FoeKind k in m.Foes)
					kinds.TryAdd(k.Key, k);
				List<Vector2> spots = DarkFoes.Spots(m, m.Foes.Count);
				Note(m.Foes.Count == 0 || spots.Count > 0, $"{name}, {m.Name}: nowhere to put its enemies");
				foreach (DarkThing t in m.Things)
				{
					foreach (string flag in new[] { t.When, t.Gone }.SelectMany(DarkStory.Names))
						Note(flags.Contains(flag), $"{name}, {m.Name}: nothing ever sets {flag}");
					if (t.Kind != ThingKind.Chest)
						foreach (string text in new[] { t.Text, t.More })
							Fits($"{name}, {m.Name}", text, DrDraw.WriterColumns, 3);
				}
				foreach (DarkScene s in Scenes(m))
				{
					foreach (string flag in DarkStory.Names(s.When))
						Note(flags.Contains(flag), $"{name}, {m.Name}: nothing ever sets {flag}");
					foreach (string page in s.Pages)
						Fits($"{name}, {m.Name}", page, DrDraw.WriterColumns, 3);
					if (s.Ask != null)
					{
						Fits($"{name}, {m.Name}", s.Ask, DrDraw.WriterColumns, 2);
						Fits($"{name}, {m.Name}", s.Yes, 11, 1);
						Fits($"{name}, {m.Name}", s.No, 11, 1);
					}
					foreach (DarkMove move in s.Moves)
					{
						Note(move.To == '\0' || m is ChapterMap t && t.All(move.To).Count > 0, $"{name}, {m.Name}: nobody can walk to '{move.To}', it isn't there");
						Note(move.Who is "you" or "" || m is ChapterMap u && u.Cast.Any(w => w.Key == move.Who), $"{name}, {m.Name}: {move.Who} isn't here to be moved");
					}
				}
			}
			// (Slow: a few seeds are enough for this one)
			if (r.Seed % 4 == 0)
				foreach (DarkMap m in place.Rooms.Values)
					foreach (DarkThing t in m.Things)
						if (t.Kind != ThingKind.Fountain)
						{
							// (There when it's there)
							DarkStory.Begin(DarkStory.Is(t.When) ? null : new HashSet<string>(t.When.Split('&', '|').Where(w => w[0] != '!')));
							Note(DarkRoute.Beside(m, t) != null, $"{name}, {m.Name}: nobody can get to the {t.Kind} at {t.Box.X},{t.Box.Y}: {t.Text}");
							DarkStory.Begin();
						}
			DarkStory.AllOpen = false;
			foreach (SeatPuzzle p in place.Rooms.Values.SelectMany(m => m.Gadgets).OfType<SeatPuzzle>())
				Note(p.Ways().Count() == 1, $"{name}: {p.Key} can be done in {p.Ways().Count()} ways");
			// Nothing's seen in two rooms of a map (nick: "you keep reusing the same sprites")
			var seen = place.Rooms.Values.OfType<ChapterMap>().SelectMany(m => m.Pictures().Distinct().Select(p => (m.Name, p))).GroupBy(x => x.p).ToList();
			foreach (var twice in seen.Where(g => g.Count() > 1 && !c.Common.Contains(g.Key.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9'))))
				Note(false, $"{name}: {twice.Key} is in {string.Join(", ", twice.Select(x => x.Name))}");
			Note(c.Common.Length <= 3, $"{name}: {c.Common.Length} pictures may be in every room, two's the most, and one for the puzzle");
			foreach (ChapterMap m in place.Rooms.Values.OfType<ChapterMap>())
			{
				if (tell)
					Log($"      {m.Name}: {string.Join(", ", m.Pictures().Select(p => p[(p.IndexOf('/') + 1)..]).GroupBy(p => p).Select(g => g.Count() > 1 ? g.Key + " x" + g.Count() : g.Key))}");
				foreach (string twins in m.Twins())
					Note(false, $"{name}, {m.Name}: the same thing twice, side by side: {twins}");
				foreach (string off in m.OffTheEdge())
					Note(false, $"{name}, {m.Name}: off the edge of the floor: {off}");
				PlayPuzzles(place, m, name);
			}
			DarkStory.Begin();
		}

		private static IEnumerable<DarkScene> Scenes(DarkMap m) =>
			m.Things.Where(t => t.Scenes != null).SelectMany(t => t.Scenes).Concat(m.Steps.SelectMany(s => s.scenes)).Concat(m.Gadgets.SelectMany(g => g.Scenes())).SelectMany(s => s.All());

		/// <summary>The film of The Hoard without a camera: the whole of it on the keys, for a few rooms upstairs (MERCYMODE_DEMO_SEED for one).</summary>
		private IEnumerable DarkFilmRun()
		{
			foreach (int seed in int.TryParse(Environment.GetEnvironmentVariable("MERCYMODE_DEMO_SEED"), out int one) ? new[] { one } : new[] { 3, 11 })
			foreach (string way in Environment.GetEnvironmentVariable("MERCYMODE_DEMO_MAP") is string only ? new[] { only } : new[] { "customer", "deposit", "night" })
			{
				foreach (object o in DarkFilm.Play(l => Log("    " + l), seed, way))
					yield return o;
				Check(DarkFilm.Arrived, $"{way} {seed} didn't get to the fountain");
				DarkFountain.Reset();
				yield return Wait(30);
			}
		}

		// ---------------------------------------------------------------- playing the puzzles

		/// <summary>
		/// Every puzzle in a room played with real keys, from the first way in, one after another as they come. A gate that
		/// waits for one opens for the next.
		/// </summary>
		private void PlayPuzzles(DarkPlace place, ChapterMap m, string name)
		{
			if (m.Gadgets.Count == 0)
				return;
			bool off = DarkFoes.Off;
			DarkFoes.Off = true;
			DarkStory.Begin(null, new[] { "map:" + (DarkChapters.Recipe?.Map ?? "") });
			foreach (string need in m.Gadgets.Where(g => g.Needs != null).SelectMany(g => g.Needs.Split('&')))
				DarkStory.Set(need);
			Vector2 start = m.Start != Vector2.Zero ? m.Start : m.Arrivals.OrderBy(a => a.Key, StringComparer.Ordinal).First().Value;
			DarkWorldSystem.LabEnter(place, m, start);
			try
			{
				foreach (DarkGadget g in m.Gadgets)
				{
					int ticks = 0;
					foreach (PuzzleStep step in g.Solution())
					{
						string stuck = PlayStep(m, step, ref ticks);
						if (stuck != null || ticks > 60 * 300)
						{
							Note(false, $"{name}, {m.Name}: {g.Key}: {stuck ?? "takes forever"}\n" + Picture(m));
							return;
						}
					}
					PlayTicks(3, ref ticks);
					if (g is HuntPuzzle)
						Log($"    {name}: hunted down in {ticks / 60} s, eaten {DarkStory.Count(g.Misses)} times or seen");
					Note(g.Solved || !g.Solution().Any(), $"{name}, {m.Name}: {g.Key} isn't solved after its own solution\n" + Picture(m));
				}
			}
			finally
			{
				DarkWorldSystem.ScriptKeys.Clear();
				DarkWorldSystem.Leave();
				DarkFoes.Off = off;
			}
		}

		private static string Picture(ChapterMap m)
		{
			Point you = TileGadget.Under(DarkWorldSystem.Pos);
			var at = m.Gadgets.OfType<PushPuzzle>().SelectMany(p => p.Now).ToHashSet();
			foreach (GlassPuzzle g in m.Gadgets.OfType<GlassPuzzle>())
				return $"you {DarkWorldSystem.Pos} on {you} to {g.Mark}, it {g.Other} on {TileGadget.Under(g.Other)} to {g.Its}\n" + string.Join("\n", m.Rows);
			return string.Join("\n", Enumerable.Range(0, m.Height).Select(y => "      " + string.Concat(Enumerable.Range(0, m.Width).Select(x => you == new Point(x, y) ? '@' : at.Contains(new(x, y)) ? 'X' : m.At(x, y)))));
		}

		internal static Microsoft.Xna.Framework.Input.Keys Key(DarkWalk.Way w) => w switch
		{
			DarkWalk.Way.Left => Microsoft.Xna.Framework.Input.Keys.Left,
			DarkWalk.Way.Right => Microsoft.Xna.Framework.Input.Keys.Right,
			DarkWalk.Way.Up => Microsoft.Xna.Framework.Input.Keys.Up,
			_ => Microsoft.Xna.Framework.Input.Keys.Down,
		};

		/// <summary>So many ticks with the same keys; whatever's being said is read (X, Z) without them.</summary>
		private static void PlayTicks(int n, ref int ticks, params Microsoft.Xna.Framework.Input.Keys[] keys)
		{
			for (int i = 0; i < n; ticks++)
			{
				DarkWorldSystem.ScriptKeys.Clear();
				if (DarkWorldSystem.Text != "")
					DarkWorldSystem.ScriptKeys.Add(ticks % 2 == 0 ? Microsoft.Xna.Framework.Input.Keys.X : Microsoft.Xna.Framework.Input.Keys.Z);
				else
				{
					if (!DarkStage.Active)
						DarkWorldSystem.ScriptKeys.UnionWith(keys);
					i++;
				}
				DarkWorldSystem.LabTick();
				if (ticks > 60 * 300)
					return;
			}
		}

		/// <summary>One step of a solution. What went wrong, or null.</summary>
		private static string PlayStep(ChapterMap m, PuzzleStep step, ref int ticks)
		{
			if (step.To is Vector2 to)
			{
				var path = step.Ticks == 1 ? new List<Vector2> { to } : PathTo(m, DarkWorldSystem.Pos, to);
				if (path == null)
					return $"no way to walk to {TileGadget.Under(to)}";
				foreach (Vector2 p in path)
					for (int go = 0; ; go++)
					{
						Vector2 d = p - DarkWorldSystem.Pos;
						if (Math.Abs(d.X) <= 1.6f && Math.Abs(d.Y) <= 1.6f)
							break;
						if (go > 300)
							return $"got stuck on the way to {TileGadget.Under(to)}";
						// (One way at a time: that's how they'd push something, too)
						DarkWalk.Way w = Math.Abs(d.X) > 1.6f ? d.X < 0f ? DarkWalk.Way.Left : DarkWalk.Way.Right : d.Y < 0f ? DarkWalk.Way.Up : DarkWalk.Way.Down;
						PlayTicks(1, ref ticks, Key(w));
					}
				return null;
			}
			if (step.Way is DarkWalk.Way way)
			{
				PlayTicks(step.Ticks, ref ticks, Key(way));
				if (step.Z)
				{
					PlayTicks(1, ref ticks, Microsoft.Xna.Framework.Input.Keys.Z);
					PlayTicks(1, ref ticks);
				}
				return null;
			}
			PlayTicks(step.Ticks, ref ticks);
			return null;
		}

		/// <summary>Corners of a way there, over squares half a tile wide; null if there's none.</summary>
		internal static List<Vector2> PathTo(ChapterMap m, Vector2 from, Vector2 to)
		{
			const float Half = DarkMap.Tile / 2f;
			Vector2 At(Point c) => to + new Vector2(c.X, c.Y) * Half;
			var first = new Point((int)Math.Round((from.X - to.X) / Half), (int)Math.Round((from.Y - to.Y) / Half));
			var came = new Dictionary<Point, Point> { [first] = first };
			var next = new Queue<Point>();
			next.Enqueue(first);
			while (next.TryDequeue(out Point c))
			{
				if (c == Point.Zero)
				{
					var path = new List<Vector2>();
					for (Point p = c; p != came[p]; p = came[p])
						path.Add(At(p));
					path.Add(At(first));
					path.Reverse();
					return path;
				}
				foreach (Point d in new[] { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) })
				{
					Point n = c + d;
					// (Free there and in between)
					if (!came.ContainsKey(n) && !m.Blocked(DarkWorldSystem.Box(At(n))) && !m.Blocked(DarkWorldSystem.Box((At(n) + At(c)) / 2f)) && m.ExitAt(DarkWorldSystem.Box(At(n))) == null)
					{
						came[n] = c;
						next.Enqueue(n);
					}
				}
			}
			return null;
		}

		/// <summary>One room for each shared kind of puzzle, made up and played.</summary>
		private void PlaySharedPuzzles()
		{
			string[] hall = { "################", "################", "################", "#..............#", "#..............#", "#..............#", "#..............#", "#P.............#", "#..............#", "#..............#", "################" };
			for (int seed = 0; seed < 12; seed++)
			{
				var dice = new Dice(seed, "puzzles");
				Play("push", m => PushPuzzle.Make("push", m, dice, Start(m), Inner(m), 2, 2, 3, 9, _ => { }));
				Play("queue", m => PushPuzzle.Make("queue", m, dice, Start(m), Inner(m), 1, 2, 2, 6, p => p.PlayerCounts = true));
				Play("coffin", m =>
				{
					foreach (Point p in dice.Shuffle(Inner(m)).Take(9))
						m.Change(p.X, p.Y, 'p');
					return PushPuzzle.Make("coffin", m, dice, Start(m), Inner(m).Where(p => m.At(p.X, p.Y) == '.').ToList(), 1, 1, 3, 7, p => p.Slides = true);
				}, keep: true);
				Play("rink", m =>
				{
					var ice = Inner(m).Where(p => p.X is > 3 and < 13).ToList();
					foreach (Point p in dice.Shuffle(ice).Take(9))
						m.Change(p.X, p.Y, 'p');
					var s = new SlickFloor("rink", ice.Where(p => m.At(p.X, p.Y) == '.')) { Map = m };
					s.To = Inner(m).Where(p => p.X == 13 && s.Solve(Start(m), p) is { Count: > 3 }).Cast<Point?>().FirstOrDefault();
					return s.To == null ? null : s;
				}, keep: true);
				Play("flip", _ => new FlipPuzzle("flip", Enumerable.Range(0, 5).Select(i => new Point(3 + i * 2, 5)), false, dice.Shuffle(Enumerable.Range(0, 5)).Take(1 + seed % 4)));
				Play("order", _ => new OrderPuzzle("order", Enumerable.Range(0, 4).Select(i => new Point(4 + i * 2, 5)), Enumerable.Range(0, 5).Select(_ => dice.Next(4))) { Rest = seed % 2 * 90 });
				Play("lights", _ =>
				{
					var beat = new Dictionary<Point, int>();
					for (int x = 4; x < 12; x++)
						for (int y = 3; y < 10; y++)
							beat[new(x, y)] = -1;
					int row = 7;
					for (int x = 4, b = 0; x < 12; x++)
					{
						beat[new(x, row)] = b++ % 4;
						if (x % 3 == 0)
							beat[new(x, row += dice.Chance(0.5f) ? 1 : -1)] = b++ % 4;
					}
					return new LightPath("lights", beat, new(2, 7), new(13, 5));
				});
				Play("still", _ => new StillPuzzle("still", 160));

				void Play(string kind, Func<ChapterMap, DarkGadget> make, bool keep = false)
				{
					ChapterMap m = null;
					DarkGadget g = null;
					for (int go = 0; go < 60 && g == null; go++)
						g = make(m = new ChapterMap(kind, new FlatSkin("", Color.White, Color.White, Color.White), hall));
					if (g == null)
					{
						Note(false, $"{kind} {seed}: couldn't make one");
						return;
					}
					if (keep)
						m = new ChapterMap(kind, m.Skin, Enumerable.Range(0, m.Height).Select(y => string.Concat(Enumerable.Range(0, m.Width).Select(x => m.At(x, y)))).ToArray());
					m.With(g);
					PlayPuzzles(new DarkPlace(kind, new List<DarkMap> { m }), m, $"shared {seed}");
				}
			}
			static Point Start(ChapterMap m) => TileGadget.Under(m.Start);
			static List<Point> Inner(ChapterMap m) => m.All('.').Where(p => p.X is > 2 and < 14 && p.Y is > 3 and < 9).ToList();
		}
	}
}
