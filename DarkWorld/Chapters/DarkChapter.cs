using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// One kind of Dark World with a story of its own. A chapter is one class in its own file: tModLoader finds it by itself,
	/// there's no list to add it to. See docs/dark-chapters.md for how to write one.
	/// </summary>
	public abstract class DarkChapter : ModType
	{
		/// <summary>As it's shown: "The Empty House".</summary>
		public abstract string Title { get; }

		/// <summary>
		/// How much a room asks for this chapter: 0 for not at all, about 10 for a room that has what it's about, 20 for one
		/// that could be nothing else. The best one wins; close ones are drawn for.
		/// </summary>
		public abstract float Score(DarkRecipe r);

		/// <summary>Pictures that may be in more than one room of a map ("House/Pillar", and its versions "Pillar1" and on): two at the most, small and quiet, and what its puzzle is made of.</summary>
		public virtual string[] Common => Array.Empty<string>();

		/// <summary>What's said on landing: two lines.</summary>
		public abstract string Arrival(DarkRecipe r);

		/// <summary>
		/// Its maps: different ways the same place can be, each with its own rooms in its own order. A fountain gets one of
		/// them (<see cref="DarkRecipe.Map"/>), never the one that room had the last time. The names are saved in worlds.
		/// </summary>
		public virtual string[] Maps => new[] { "" };

		/// <summary>The map for a new fountain.</summary>
		public string Choose(DarkRecipe r)
		{
			var left = Maps.Where(m => Maps.Length == 1 || r.LastChapter != FullName || m != r.LastMap).ToList();
			return r.Dice("map").Pick(left);
		}

		/// <summary>
		/// Its rooms. The same recipe has to give the same rooms every time, so luck comes from <see cref="DarkRecipe.Dice"/>
		/// and nothing is looked up in the world: it's all in the recipe.
		/// </summary>
		public abstract DarkPlace Build(DarkRecipe r);

		protected sealed override void Register()
		{
			ModTypeLookup<DarkChapter>.Register(this);
			DarkChapters.Add(this);
		}
	}

	/// <summary>The chapters there are, and the one that's going on.</summary>
	public class DarkChapters : ModSystem
	{
		private static readonly List<DarkChapter> all = new();
		public static IReadOnlyList<DarkChapter> All => all;

		public static DarkChapter Now { get; private set; }
		public static DarkRecipe Recipe { get; private set; }

		internal static void Add(DarkChapter c) => all.Add(c);

		public override void Unload()
		{
			all.Clear();
			Forget();
		}

		/// <summary>Within this much of the best score, a chapter is in the draw.</summary>
		private const float Close = 3f;
		private const float Again = 2f;

		/// <summary>The chapter for a room; null when none of them wants it.</summary>
		public static DarkChapter For(DarkRecipe r)
		{
			// (By name, not in the order they loaded in: that may change)
			// The one this room had the last time stands back a little, for whoever else wants it
			var scored = all.Select(c => (c, score: c.Score(r) - (c.FullName == r.LastChapter ? Again : 0f))).Where(x => x.score > 0f).OrderBy(x => x.c.Name, StringComparer.Ordinal).ToList();
			if (scored.Count == 0)
				return all.FirstOrDefault(c => c.FullName == r.LastChapter);
			float best = scored.Max(x => x.score);
			return r.Dice("chapter").Pick(scored.Where(x => x.score >= best - Close).ToList()).c;
		}

		/// <summary>A new fountain: which chapter it opens, with its story at the beginning.</summary>
		public static void Begin(DarkRecipe r, Microsoft.Xna.Framework.Point at)
		{
			// The computer lab is still Cyber World, for whoever has the real one
			DarkChapter c = r.Theme == DarkThemeKind.Cyber && CyberWorld.Place != null ? null : For(r);
			Go(c, r, new HashSet<string>());
			DarkHistory.Add(at, c?.FullName ?? "", r.Map);
		}

		/// <summary>Straight into one (the test command, the lab), or back into one that was left open.</summary>
		public static void Go(DarkChapter c, DarkRecipe r, HashSet<string> flags)
		{
			Now = r == null ? null : c;
			Recipe = r;
			if (Now != null && !Now.Maps.Contains(r.Map))
				r.Map = Now.Choose(r);
			DarkStory.Begin(flags, Now == null ? null : r.Given(Now));
		}

		/// <summary>By the name it's saved under; null if its mod is gone.</summary>
		public static DarkChapter Named(string name) => all.FirstOrDefault(c => c.FullName == name);

		public static void Forget() => Go(null, null, null);
	}
}
