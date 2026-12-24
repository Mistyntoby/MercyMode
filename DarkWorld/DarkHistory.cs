using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.DarkWorld.Chapters;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MercyMode.DarkWorld
{
	/// <summary>One fountain there has been in this world.</summary>
	public sealed record DarkVisit(Point At, string Chapter, string Map)
	{
		/// <summary>How it went with the chapter's boss: "spared", "beaten", or "" while neither has happened.</summary>
		public string Ending = "";
	}

	/// <summary>
	/// Every fountain that has been made in this world, the oldest first, saved with it. It's why a new fountain in the same
	/// room makes another Dark World, and how people down there can remember the last time.
	/// </summary>
	public class DarkHistory : ModSystem
	{
		private static readonly List<DarkVisit> all = new();
		public static IReadOnlyList<DarkVisit> All => all;

		public static void Clear() => all.Clear();

		/// <summary>The last fountain in this room, wherever in it that was; null if there's never been one.</summary>
		public static DarkVisit LastIn(Room room, Point at)
		{
			Rectangle near = room?.Bounds ?? new Rectangle(at.X - 4, at.Y - 4, 9, 9);
			near.Inflate(2, 2);
			return all.LastOrDefault(v => near.Contains(v.At));
		}

		/// <summary>How the last visit to a chapter ended; null if they've never been.</summary>
		public static string LastEnding(string chapter) => all.LastOrDefault(v => v.Chapter == chapter)?.Ending;

		public static void Add(Point at, string chapter, string map) => all.Add(new DarkVisit(at, chapter, map));

		/// <summary>They've come back up: what's become of whoever was in charge down there.</summary>
		public static void Note(DarkPlace place, DarkRecipe r)
		{
			if (place == null || r == null || r.Fountain < 1 || r.Fountain > all.Count)
				return;
			foreach (DarkCast boss in place.Rooms.Values.OfType<ChapterMap>().SelectMany(m => m.Cast).Where(w => w.Kind.Boss))
				all[r.Fountain - 1].Ending = DarkStory.Is("spared:" + boss.Key) ? "spared" : DarkStory.Is("beat:" + boss.Key) ? "beaten" : all[r.Fountain - 1].Ending;
			if (string.IsNullOrEmpty(all[r.Fountain - 1].Ending) && place.Rooms.Values.SelectMany(m => m.Gadgets).Any(g => g.Settles && g.Solved))
				all[r.Fountain - 1].Ending = "spared";
		}

		public override void ClearWorld() => Clear();

		public override void SaveWorldData(TagCompound tag)
		{
			if (all.Count > 0)
				tag["darkHistory"] = all.Select(v => new TagCompound { ["x"] = v.At.X, ["y"] = v.At.Y, ["chapter"] = v.Chapter, ["map"] = v.Map, ["ending"] = v.Ending }).ToList();
		}

		public override void LoadWorldData(TagCompound tag)
		{
			Clear();
			foreach (TagCompound t in tag.GetList<TagCompound>("darkHistory"))
				all.Add(new DarkVisit(new Point(t.GetInt("x"), t.GetInt("y")), t.GetString("chapter"), t.GetString("map")) { Ending = t.GetString("ending") });
		}
	}
}
