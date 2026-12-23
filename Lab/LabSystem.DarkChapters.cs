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
						Check(art.Length == w * h && h % 12 == 0 && w is > 60 and < 460 && h / 4 is > 60 and < 330 && art.Any(c => c.A > 0), $"{name} with something {side} wide came out {w} x {h}");
					}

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
					CheckChapter(c, DarkRecipe.Sample(seed), $"{c.Name} {seed}", kinds, seed == 0);
					yield return null;
				}

			// Every enemy that could turn up: its words, and its attacks start
			foreach (int id in Enum.GetValues<DarkBiome>().SelectMany(b => new DarkRecipe { Locals = DarkRecipe.Neighbours(b) }.LocalIds).Distinct())
				if (RoomFoes.Of(id) is FoeKind k)
					kinds.TryAdd(k.Key, k);
			foreach (FoeKind k in kinds.Values)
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
				Log("    WRONG: " + w0);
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
		/// Everyone the chapters have by name, one of each sort of furniture and one of each kind of Terraria's own: four turns
		/// of a real battle each. Every attack has to make bullets, and standing still mustn't beat them.
		/// </summary>
		private IEnumerable DarkChapterFights()
		{
			wrong.Clear();
			var kinds = new List<FoeKind>();
			foreach (DarkChapter c in DarkChapters.All)
				kinds.AddRange(c.Build(DarkRecipe.Sample(1)).Rooms.Values.OfType<ChapterMap>().SelectMany(m => m.Cast).Select(who => who.Kind));
			foreach (ObjectFamily family in Enum.GetValues<ObjectFamily>())
				kinds.Add(RoomFoes.Of(new RoomObject("WoodenChair", family, 1)));
			kinds.AddRange(Enum.GetValues<DarkBiome>().SelectMany(b => new DarkRecipe { Locals = DarkRecipe.Neighbours(b) }.LocalIds).Distinct()
				.GroupBy(id => EnemyFamilies.For(Terraria.ID.ContentSamples.NpcsByNetId[id]).GetType()).Select(g => RoomFoes.Of(g.First())));
			yield return IntoField();
			DarkFoes.Only(DarkWorldSystem.Map, null);
			foreach (FoeKind kind in kinds.DistinctBy(k => k.Name))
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

		private static void Fits(string where, string text, int columns, int lines)
		{
			string plain = Regex.Replace(text, @"\[/?\w+\]", "");
			string[] wrapped = DrDraw.WrapColumns(plain, columns).Split('\n');
			Note(wrapped.Length <= lines && wrapped.All(l => l.Length <= columns), $"{where}: more than {lines} lines of {columns}: {plain.Replace("\n", " / ")}");
		}

		private void CheckChapter(DarkChapter c, DarkRecipe r, string name, Dictionary<string, FoeKind> kinds, bool tell)
		{
			// Through a save and back, it has to be the same place
			var file = new System.IO.MemoryStream();
			TagIO.ToStream(r.Save(), file);
			file.Position = 0;
			DarkRecipe again = DarkRecipe.Load(TagIO.FromStream(file));
			string Rows(DarkPlace p) => string.Join("\n\n", p.Rooms.Values.Select(m => m.Name + "\n" + (m is ChapterMap t ? string.Join("\n", t.Rows) : "") + string.Join(",", m.Foes)
				+ string.Join("|", m.Things.Select(t => t.Text + (t.Scenes == null ? "" : string.Join("/", t.Scenes.SelectMany(s => s.All()).SelectMany(s => s.Pages)))))));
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
			var flags = new HashSet<string>();
			foreach (DarkMap m in place.Rooms.Values)
			{
				if (m is ChapterMap t)
					foreach (DarkCast who in t.Cast)
					{
						kinds.TryAdd(who.Kind.Key, who.Kind);
						if (who.Scenes.SelectMany(s => s.All()).Any(s => s.Fights))
							flags.UnionWith(new[] { "beat:" + who.Key, "spared:" + who.Key });
					}
				flags.UnionWith(m.Things.Where(t => t.Scenes != null).SelectMany(t => t.Scenes).SelectMany(s => s.All()).Where(s => s.Sets != null).Select(s => s.Sets));
			}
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
					foreach (string when in new[] { t.When, t.Gone }.Concat((t.Scenes ?? Array.Empty<DarkScene>()).Select(s => s.When)))
						foreach (string flag in (when ?? "").Split('&', '|', '!').Where(f => f != ""))
							Note(flags.Contains(flag), $"{name}, {m.Name}: nothing ever sets {flag}");
					if (t.Kind != ThingKind.Chest)
						foreach (string text in new[] { t.Text, t.More })
							Fits($"{name}, {m.Name}", text, DrDraw.WriterColumns, 3);
					foreach (DarkScene s in (t.Scenes ?? Array.Empty<DarkScene>()).SelectMany(s => s.All()))
					{
						foreach (string page in s.Pages)
							Fits($"{name}, {m.Name}", page, DrDraw.WriterColumns, 3);
						if (s.Ask != null)
						{
							Fits($"{name}, {m.Name}", s.Ask, DrDraw.WriterColumns, 2);
							Fits($"{name}, {m.Name}", s.Yes, 11, 1);
							Fits($"{name}, {m.Name}", s.No, 11, 1);
						}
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
			DarkStory.Begin();
		}
	}
}
