using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// Something to work out in a room. It keeps no more than one thing: solved or not, as the flag "solved:Key", for gates
	/// and scenes to ask about. Everything else goes back to how it was when the player walks in again, so nothing can be
	/// stuck for good. The usual ones are in Chapters/Puzzles.cs; a chapter writes its own on top of this.
	/// </summary>
	public abstract class DarkGadget
	{
		public DarkMap Map { get; internal set; }
		/// <summary>Names its flag; one of a kind in the whole Dark World.</summary>
		public readonly string Key;
		/// <summary>Plays when it's solved, and when it's done wrong (the first that applies; {misses:Key} style counts are up to the scene).</summary>
		public DarkScene Done;
		/// <summary>Whoever says it, if it ends in a fight.</summary>
		public DarkCast DoneBy;
		public DarkScene[] Wrong = Array.Empty<DarkScene>();

		/// <summary>What has to have happened elsewhere before it can be done, as flags; for whoever plays it by itself (the lab).</summary>
		public string Needs;

		/// <summary>Once it's solved, whoever's in charge has been dealt with, without a fight: the visit counts as spared.</summary>
		public bool Settles;

		protected DarkGadget(string key) => Key = key;

		public string Flag => "solved:" + Key;
		/// <summary>Counts how often it went wrong ("missed:Key>=3" is the time for somebody to give it away).</summary>
		public string Misses => "missed:" + Key;
		public bool Solved => DarkStory.Flags.Contains(Flag);

		protected void Solve(string sound = "great_shine")
		{
			if (Solved)
				return;
			DarkStory.Set(Flag);
			DarkFountain.Sound(sound, Terraria.ID.SoundID.Item29, Terraria.Main.LocalPlayer.Center);
			DarkStory.Play(Done, DoneBy);
		}

		protected void Miss(string sound = "error")
		{
			DarkStory.SetCount(Misses, DarkStory.Count(Misses) + 1);
			DarkFountain.Sound(sound, Terraria.ID.SoundID.MenuClose, Terraria.Main.LocalPlayer.Center);
			DarkStory.Play(DarkStory.Pick(Wrong));
		}

		/// <summary>The player has walked in: back to the start.</summary>
		public virtual void Enter() { }
		/// <summary>One tick, while the player can walk.</summary>
		public virtual void Update(Vector2 feet, bool moving, DarkWalk.Way? held) { }
		/// <summary>True while it moves the player itself; feet is where to.</summary>
		public virtual bool Holds(ref Vector2 feet, DarkWalk.Way? held) => false;
		/// <summary>In the way of somebody's feet.</summary>
		public virtual bool Blocks(RectangleF r) => false;
		/// <summary>Z, with this in reach: true if it did something.</summary>
		public virtual bool Press(RectangleF reach, Vector2 feet) => false;
		/// <summary>On the floor. What stands up goes in <see cref="DarkMap.Actors"/>.</summary>
		public virtual void Draw(int age) { }
		public virtual void DrawOver(Vector2 player, int age) { }

		/// <summary>Everything it can say.</summary>
		public virtual IEnumerable<DarkScene> Scenes()
		{
			if (Done != null)
				yield return Done;
			foreach (DarkScene s in Wrong)
				yield return s;
		}

		/// <summary>
		/// How it's solved from where it starts, a step at a time: the lab plays it with real keys, on every seed. It's read
		/// as it goes, so a step can look at how things are by then.
		/// </summary>
		public abstract IEnumerable<PuzzleStep> Solution();
	}

	/// <summary>Walk to a spot, hold a way for some ticks, press Z facing a way, or wait.</summary>
	public readonly record struct PuzzleStep(Vector2? To, DarkWalk.Way? Way, int Ticks, bool Z)
	{
		public static PuzzleStep Walk(Vector2 to) => new(to, null, 0, false);
		/// <summary>Straight there without looking for a way round.</summary>
		public static PuzzleStep Line(Vector2 to) => new(to, null, 1, false);
		public static PuzzleStep Hold(DarkWalk.Way way, int ticks) => new(null, way, ticks, false);
		public static PuzzleStep Press(DarkWalk.Way way) => new(null, way, 4, true);
		public static PuzzleStep Wait(int ticks) => new(null, null, ticks, false);
	}
}
