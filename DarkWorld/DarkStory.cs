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

		/// <summary>
		/// What was so before anything happened, out of the recipe: "map:attic" (which of its maps this is), "been" (this
		/// chapter isn't new to them), "last:spared", "last:beaten" (how that went). Not saved: the recipe is.
		/// </summary>
		public static HashSet<string> Given { get; private set; } = new();

		public static void Begin(HashSet<string> flags = null, IEnumerable<string> given = null)
		{
			Flags = flags ?? new();
			Given = new(given ?? Array.Empty<string>());
			DarkStage.Stop();
		}

		/// <summary>A flag, or several with "&amp;"; "!flag" takes one away and "touches+1" or "touches-1" counts.</summary>
		public static void Set(string what)
		{
			foreach (string one in what.Split('&'))
			{
				int sign = one.LastIndexOfAny(new[] { '+', '-' });
				if (one[0] == '!')
					Flags.Remove(one[1..]);
				else if (sign > 0 && int.TryParse(one[sign..], out int by))
					SetCount(one[..sign], Count(one[..sign]) + by);
				else
					Flags.Add(one);
			}
		}

		/// <summary>A number, kept among the flags as "touches#3".</summary>
		public static int Count(string name)
		{
			foreach (string f in Flags)
				if (f.Length > name.Length + 1 && f[name.Length] == '#' && f.StartsWith(name, StringComparison.Ordinal))
					return int.Parse(f[(name.Length + 1)..]);
			return 0;
		}

		public static void SetCount(string name, int to)
		{
			Flags.RemoveWhere(f => f.StartsWith(name + "#", StringComparison.Ordinal));
			if (to != 0)
				Flags.Add($"{name}#{to}");
		}

		/// <summary>
		/// Whether a condition holds: a flag, "!flag" for not, "touches>=5" (or &lt;=, &gt;, &lt;, =) for a number, "a|b" for either,
		/// several with "&amp;" for all. Null always does.
		/// </summary>
		public static bool Is(string when) => string.IsNullOrEmpty(when) || when.Split('&').All(all => all.Split('|').Any(One));

		private static bool One(string one)
		{
			if (one[0] == '!')
				return !One(one[1..]);
			int at = one.IndexOfAny(new[] { '<', '>', '=' });
			if (at < 0)
				return Flags.Contains(one) || Given.Contains(one);
			bool orSame = at + 1 < one.Length && one[at + 1] == '=';
			int n = Count(one[..at]), to = int.Parse(one[(at + (orSame ? 2 : 1))..]);
			return one[at] switch { '<' => orSame ? n <= to : n < to, '>' => orSame ? n >= to : n > to, _ => n == to };
		}

		/// <summary>The names in a condition or in what a scene sets, without signs and numbers.</summary>
		internal static IEnumerable<string> Names(string text) => (text ?? "").Split('&', '|').Where(f => f != "")
			.Select(f => System.Text.RegularExpressions.Regex.Replace(f, @"^!|[<>=]+-?\d+$|[+-]\d+$", ""));

		/// <summary>Numbers in a line: "It says {touches}."</summary>
		public static string Fill(string text) => !text.Contains('{') ? text
			: System.Text.RegularExpressions.Regex.Replace(text, @"\{(\w+)\}", m => Count(m.Groups[1].Value).ToString());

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
			void Talk()
			{
				if (scene.Pages.Length > 0)
					DarkTalk.Pages(scene.Pages, After);
				else
					After();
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
			if (scene.Moves.Length > 0)
				DarkStage.Begin(scene.Moves, Talk);
			else
				Talk();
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
		/// <summary>What happens first, before anything's said (<see cref="Then"/> chains more of it).</summary>
		public DarkMove[] Moves = Array.Empty<DarkMove>();
		public string Ask, Yes = "Yes", No = "No";
		public DarkScene IfYes, IfNo, Then;
		/// <summary>What it leaves behind: a flag, or several and numbers (<see cref="DarkStory.Set"/>).</summary>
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
		/// <summary>Behind a counter, or somewhere else that isn't the floor: it stays where it was put.</summary>
		public bool Loose;
		/// <summary>On their way somewhere (<see cref="DarkStage"/>).</summary>
		public bool Walking;
		/// <summary>Off the floor, by so many map pixels.</summary>
		public float Lift;
		/// <summary>In its other two pictures, the ones it fights in when it's angry.</summary>
		public bool Riled;
		public DarkScene[] Scenes = Array.Empty<DarkScene>();

		public bool Here => DarkStory.Is(When);
		public RectangleF Box => new(Feet.X - 9f, Feet.Y - 10f, 18f, 11f);
	}
}
