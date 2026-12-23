using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// What has happened so far in the Dark World they're in, as flags. They're saved with the room, so going back in
	/// doesn't start the story over. After a battle with someone from the story: "beat:Key" or "spared:Key".
	/// </summary>
	public static class DarkStory
	{
		public static HashSet<string> Flags { get; private set; } = new();
		/// <summary>Every gate counts as open (checking a map).</summary>
		internal static bool AllOpen;

		public static void Begin(HashSet<string> flags = null) => Flags = flags ?? new();
		public static void Set(string flag) => Flags.Add(flag);

		/// <summary>
		/// Whether a condition holds: a flag, "!flag" for not, "a|b" for either, several with "&amp;" for all. Null always does.
		/// </summary>
		public static bool Is(string when) => string.IsNullOrEmpty(when)
			|| when.Split('&').All(all => all.Split('|').Any(one => one[0] == '!' ? !Flags.Contains(one[1..]) : Flags.Contains(one)));

		/// <summary>The first of a list that applies now.</summary>
		public static DarkScene Pick(IEnumerable<DarkScene> scenes) => scenes?.FirstOrDefault(s => Is(s.When));

		public static void Play(DarkScene scene, DarkCast who = null)
		{
			if (scene == null)
				return;
			if (scene.Sets != null)
				Set(scene.Sets);
			if (scene.Heals)
			{
				Player p = Main.LocalPlayer;
				DarkFountain.Sound("heal", SoundID.Item4, p.Center);
				p.statLife = p.statLifeMax2;
				p.statMana = p.statManaMax2;
			}
			void After()
			{
				if (scene.Ask != null)
					DarkTalk.Ask(scene.Ask, scene.Yes, () => Play(scene.IfYes, who), scene.No, () => Play(scene.IfNo, who));
				else if (scene.Then != null)
					Play(scene.Then, who);
				else if (scene.Fights && who != null)
					DarkFoes.Challenge(who);
			}
			if (scene.Pages.Length > 0)
				DarkTalk.Pages(scene.Pages, After);
			else
				After();
		}
	}

	/// <summary>
	/// Something said, as data (so the lab can read every word of it): pages, then a question, another scene or a fight.
	/// A page is at most 3 lines of 33 letters; the question 2 lines, its answers about 10 letters.
	/// </summary>
	public sealed class DarkScene
	{
		/// <summary>When this is the one that plays (<see cref="DarkStory.Is"/>); the first that fits does.</summary>
		public string When;
		public string[] Pages = Array.Empty<string>();
		public string Ask, Yes = "Yes", No = "No";
		public DarkScene IfYes, IfNo, Then;
		/// <summary>A flag it leaves behind.</summary>
		public string Sets;
		public bool Heals;
		/// <summary>Ends in a battle with whoever says it.</summary>
		public bool Fights;

		public DarkScene() { }
		public DarkScene(params string[] pages) => Pages = pages;

		/// <summary>It and everything it can lead to.</summary>
		public IEnumerable<DarkScene> All()
		{
			yield return this;
			foreach (DarkScene next in new[] { IfYes, IfNo, Then })
				if (next != null)
					foreach (DarkScene s in next.All())
						yield return s;
		}
	}

	/// <summary>Someone in the story, standing in a room to be talked to (and maybe fought).</summary>
	public sealed class DarkCast
	{
		/// <summary>Names its flags.</summary>
		public string Key;
		public FoeKind Kind;
		public Vector2 Feet;
		/// <summary>When it's there; after a battle "!beat:Key" is the usual one.</summary>
		public string When;
		public int Facing = -1;
		public DarkScene[] Scenes = Array.Empty<DarkScene>();

		public bool Here => DarkStory.Is(When);
		public RectangleF Box => new(Feet.X - 9f, Feet.Y - 10f, 18f, 11f);
	}
}
