using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using Terraria.ID;
using Way = MercyMode.DarkWorld.DarkWalk.Way;

namespace MercyMode.DarkWorld.Chapters
{
	// How the Understudy and the Procession end: the choir conducted, and the candles put out.

	/// <summary>
	/// The baton. Notes fly from the lectern to whoever's turn it is, and they come in when they're pointed at just as theirs
	/// arrives. Whoever isn't there any more has left a chair, and their notes are let go by. The last page has nothing on it:
	/// then nobody's pointed at.
	/// </summary>
	public sealed class Conducting : TileGadget
	{
		/// <summary>How long a note's on its way, and how far off a cue may be.</summary>
		private const int Lead = 62, Grace = 13, Pause = 70;
		/// <summary>This many go wrong in a verse before it's from the top of it again.</summary>
		private const int Most = 3;
		public const int Rest = 200;

		/// <summary>Somebody in the choir: which way they are, where a note reaches them, and their name.</summary>
		public sealed record Voice(Way Way, Vector2 Mouth, Color Color, string Who, string Cast);

		private readonly Point at, chair;
		private readonly Voice[] voices;
		private readonly (int due, int voice)[][] verses;
		private readonly Strip seat;
		private int verse, t, next, wrong, hush;
		private bool on, let;
		private readonly int[] lit;
		private Way? was;

		public string When = "";
		public bool Going => on;

		internal Conducting(string key, Point lectern, Point stand, Voice[] voices, Dice dice, BoneChoir.Hue hue) : base(key)
		{
			(at, chair, this.voices) = (lectern, stand, voices);
			lit = new int[voices.Length];
			seat = new Strip($"BoneChoir/{hue.Name}/EmptySeat", 1);
			// Slow and one at a time, then quicker, then four last notes and the rest
			verses = new[] { Verse(dice, 8, 46), Verse(dice, 12, 34), Verse(dice, 4, 46) };
		}

		private (int, int)[] Verse(Dice dice, int notes, int beat)
		{
			// Everybody comes in at least once, and nobody three times running
			var who = new List<int>();
			while (who.Count < notes)
				who.AddRange(dice.Shuffle(Enumerable.Range(0, voices.Length).ToList()));
			return who.Take(notes).Select((v, i) => (Lead + 20 + i * beat, v)).ToArray();
		}

		private bool Here(int v) => voices[v].Who == null || DarkStory.Is("spared:" + voices[v].Who);
		private bool Resting => verse == verses.Length - 1 && next >= verses[verse].Length;
		private int LastDue => verses[verse][^1].due;

		public override void Enter()
		{
			(on, verse) = (false, 0);
			Array.Clear(lit);
		}

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			if (Solved || on || !DarkStory.Is(When) || !Square(at).Touches(reach))
				return false;
			// (The Z that closed the last words isn't meant for the lectern)
			if (hush > 0)
				return true;
			(on, let) = (true, false);
			Begin();
			return true;
		}

		public override void Update(Vector2 feet, bool walking, Way? held) => hush = Math.Max(0, hush - 1);

		private void Begin() => (t, next, wrong) = (0, 0, 0);

		public override bool Holds(ref Vector2 feet, Way? held)
		{
			if (!on)
				return false;
			// Up to the stand first; and the hand has to be down before it's up
			Vector2 d = Middle(chair) - feet;
			if (d.Length() > 1.5f)
			{
				feet += Vector2.Normalize(d) * Math.Min(1.5f, d.Length());
				return true;
			}
			if (d != Vector2.Zero)
				feet = Middle(chair);
			let |= held == null;
			Way? cue = let && held != was ? held : null;
			was = held;
			if (!let)
				return true;
			t++;
			for (int i = 0; i < lit.Length; i++)
				lit[i] = Math.Max(0, lit[i] - 1);
			if (Resting)
			{
				// (The last note may still be held for a moment)
				if (t > LastDue + Grace && cue != null)
					Bad(true);
				else if (t > LastDue + Rest)
				{
					on = false;
					Solve();
				}
			}
			else if (next < verses[verse].Length)
			{
				(int due, int v) = verses[verse][next];
				if (cue is Way w)
				{
					if (w == voices[v].Way && Here(v) && Math.Abs(t - due) <= Grace)
					{
						lit[v] = 24;
						next++;
						Noise("menu_select", SoundID.Item35 with { Volume = 0.5f, Pitch = -0.5f + v * 0.3f });
					}
					else
						Bad(false);
				}
				else if (t > due + (Here(v) ? Grace : 2))
				{
					next++;
					if (Here(v))
						Bad(false);
				}
			}
			else if (t > LastDue + Pause)
			{
				verse++;
				Begin();
			}
			foreach ((Voice v, int i) in voices.Select((v, i) => (v, i)))
				if (Room.Cast.FirstOrDefault(c => c.Key == v.Cast) is { } who)
					who.Riled = on && lit[i] > 0;
			return true;
		}

		private void Bad(bool all)
		{
			wrong++;
			Noise("error", SoundID.MenuClose);
			if (!all && wrong <= Most)
				return;
			(on, hush) = (false, 15);
			foreach (DarkCast c in Room.Cast)
				c.Riled = false;
			Miss();
		}

		public override void Draw(int age)
		{
			if (!DarkStory.Is(When) || Solved)
				return;
			for (int i = 0; i < voices.Length; i++)
				if (!Here(i))
				{
					Vector2 feet = voices[i].Mouth + new Vector2(0f, 34f);
					Map.Actors.Add((feet.Y, () => seat.Draw(feet, 0)));
				}
		}

		private static void Hand(Vector2 p, Way w, Color c)
		{
			Point d = Dir(w);
			// An arrow of the player's own pixels
			for (int i = 0; i < 4; i++)
				DrDraw.Rect((float)Math.Round(p.X + d.X * (6f - i * 1.5f) - Math.Abs(d.Y) * i * 1.5f), (float)Math.Round(p.Y + d.Y * (6f - i * 1.5f) - Math.Abs(d.X) * i * 1.5f), Math.Abs(d.Y) * i * 3f + 1.5f, Math.Abs(d.X) * i * 3f + 1.5f, c);
		}

		private static void Quaver(Vector2 p, Color c)
		{
			(float x, float y) = ((float)Math.Round(p.X), (float)Math.Round(p.Y));
			var line = new Color(18, 12, 34);
			DrDraw.Rect(x - 6f, y - 1.5f, 10.5f, 7.5f, line);
			DrDraw.Rect(x + 0f, y - 12f, 9f, 13.5f, line);
			DrDraw.Rect(x - 4.5f, y, 7.5f, 4.5f, c);
			DrDraw.Rect(x + 1.5f, y - 10.5f, 1.5f, 12f, c);
			DrDraw.Rect(x + 3f, y - 10.5f, 4.5f, 3f, c);
		}

		public override void DrawOver(Vector2 player, int age)
		{
			if (!on)
				return;
			var grey = new Color(120, 112, 140);
			Vector2 from = Middle(at) + new Vector2(0f, -24f);
			for (int i = 0; i < voices.Length; i++)
			{
				Voice v = voices[i];
				bool here = Here(i);
				Color c = here ? v.Color : grey;
				// Where it gets to: four corners, which close when it's sung
				float r = 13f - Math.Min(6, lit[i]) * 0.75f;
				foreach ((int sx, int sy) in new[] { (-1, -1), (1, -1), (-1, 1), (1, 1) })
				{
					Vector2 q = v.Mouth + new Vector2(sx * r, sy * r);
					DrDraw.Rect(q.X - (sx > 0 ? 4.5f : 0f), q.Y, 4.5f, 1.5f, c);
					DrDraw.Rect(q.X, q.Y - (sy > 0 ? 4.5f : 0f), 1.5f, 4.5f, c);
				}
				if (here)
					Hand(v.Mouth + new Vector2(0f, -22f), v.Way, c);
			}
			if (!Resting)
				for (int n = next; n < verses[verse].Length; n++)
				{
					(int due, int v) = verses[verse][n];
					float along = 1f - (due - t) / (float)Lead;
					if (along is < 0f or > 1.25f)
						continue;
					Vector2 to = voices[v].Mouth, p = Vector2.Lerp(from, to, Math.Min(1f, along));
					p.Y -= (float)Math.Sin(Math.Min(1f, along) * Math.PI) * 16f;
					Quaver(p, Here(v) ? voices[v].Color : grey);
				}
			// The page over the lectern: how many verses there are, and on the last one four beats of nothing
			float x = Middle(at).X - 33f, y = at.Y * T - 58f;
			DrDraw.Rect(x - 1.5f, y - 1.5f, 69f, 27f, new Color(44, 12, 28));
			DrDraw.Rect(x, y, 66f, 24f, new Color(240, 236, 224));
			if (Resting)
				for (int i = 0; i < 4; i++)
				{
					bool past = t - LastDue > (i + 1) * Rest / 5;
					DrDraw.Rect(x + 9f + i * 13.5f, y + 9f, 7.5f, 6f, past ? new Color(210, 60, 90) : new Color(196, 188, 190));
				}
			else
			{
				for (int l = 0; l < 4; l++)
					DrDraw.Rect(x + 4.5f, y + 4.5f + l * 4.5f, 57f, 1.5f, new Color(190, 180, 188));
				int all = verses[verse].Length;
				for (int n = 0; n < all; n++)
					DrDraw.Rect(x + 6f + n * 54f / all, y + 6f + verses[verse][n].voice * 3f, 3f, 3f, n < next ? new Color(210, 60, 90) : new Color(60, 44, 74));
			}
			for (int i = 0; i < Most; i++)
				DrDraw.Rect(x + 45f + i * 7.5f, y + 28.5f, 4.5f, 4.5f, i < wrong ? new Color(90, 40, 60) : new Color(255, 214, 120));
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			// (If a Z too many has started it already, that one's lost)
			while (on && !Solved)
				yield return PuzzleStep.Wait(1);
			yield return PuzzleStep.Wait(16);
			// (Back from the lectern first)
			yield return PuzzleStep.Hold(Way.Down, 8);
			yield return PuzzleStep.Walk(Middle(chair));
			yield return PuzzleStep.Press(Way.Up);
			yield return PuzzleStep.Wait(6);
			while (on && !Solved)
			{
				if (!Resting && next < verses[verse].Length && verses[verse][next] is var (due, v) && Here(v) && t >= due - 2)
				{
					yield return PuzzleStep.Hold(voices[v].Way, 3);
					yield return PuzzleStep.Wait(3);
				}
				else
					yield return PuzzleStep.Wait(1);
			}
		}
	}

	/// <summary>
	/// Candles that keep time: every other one flares on the tick, the rest on the tock. One that's low can be put out, one
	/// that's up lights another again. With every one that's gone it ticks slower.
	/// </summary>
	public sealed class CandleTime : TileGadget
	{
		private readonly Point[] at;
		private readonly bool[] dead;
		private readonly Strip art;
		private readonly int quick, slow;
		private int t, beat, puff = -1, puffAge;

		/// <summary>Draws the metronome, if it can be seen from here: which way the arm is (0 to 2).</summary>
		public Action<int> DrawArm;

		/// <param name="quick">Ticks to a beat with all of them burning, and with one left.</param>
		internal CandleTime(string key, IEnumerable<Point> at, int quick, int slow, BoneChoir.Hue hue) : base(key)
		{
			(this.at, this.quick, this.slow) = (at.ToArray(), quick, slow);
			dead = new bool[this.at.Length];
			art = new Strip($"BoneChoir/{hue.Name}/Vigil", 9);
		}

		private int Out => dead.Count(d => d);
		private int Long => quick + (slow - quick) * Out / Math.Max(1, at.Length - 1);
		/// <summary>Up on its own beat; it's down again a little before the beat's over, and that's no longer dangerous.</summary>
		private bool Up(int i) => (beat + i) % 2 == 0 && t < Long * 4 / 5;

		public override void Enter()
		{
			Array.Clear(dead);
			(t, beat, puff) = (0, 0, -1);
		}

		public override bool Blocks(RectangleF r) => at.Any(p => Square(p, 4f).Touches(r));

		public override void Update(Vector2 feet, bool walking, Way? held)
		{
			if (Solved || ++t < Long)
				return;
			(t, beat) = (0, beat + 1);
			Noise("menu_move", SoundID.MenuTick with { Volume = 0.6f, Pitch = beat % 2 == 0 ? 0.2f : -0.1f });
		}

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			int i = Solved ? -1 : Array.FindIndex(at, p => Square(p).Touches(reach));
			if (i < 0 || dead[i])
				return false;
			(puff, puffAge) = (i, 0);
			if (Up(i))
			{
				// It catches the last one that went out
				int back = Array.FindLastIndex(dead, d => d);
				if (back >= 0)
					dead[back] = false;
				Miss();
				return true;
			}
			dead[i] = true;
			Noise("menu_select", SoundID.Item13 with { Volume = 0.4f });
			if (dead.All(d => d))
				Solve();
			return true;
		}

		public override void Draw(int age)
		{
			for (int i = 0; i < at.Length; i++)
			{
				int n = i;
				bool gone = Solved || dead[i], up = !gone && Up(i);
				Vector2 feet = Middle(at[i]) + new Vector2(0f, 3f);
				// What they stand in, on the floor: the light says it too
				if (!gone)
					for (float y = -7.5f; y <= 7.5f; y += 1.5f)
					{
						float wide = (float)Math.Round(Math.Sqrt(1f - y * y / 60f) * (up ? 20f : 12f) / 1.5f) * 1.5f;
						DrDraw.Rect(feet.X - wide, feet.Y - 3f + y, wide * 2f, 1.5f, new Color(255, 214, 150) * (up ? 0.34f : 0.14f));
					}
				Map.Actors.Add((feet.Y, () => art.Draw(feet, n % 3 * 3 + (gone ? 0 : up ? 2 : 1))));
			}
			DrawArm?.Invoke(Solved ? 1 : t < 4 ? 1 : beat % 2 * 2);
			if (puff >= 0 && ++puffAge < 24)
			{
				Vector2 p = Middle(at[puff]) + new Vector2(0f, -30f - puffAge / 2f);
				for (int i = 0; i < 3; i++)
					DrDraw.Rect((float)Math.Round(p.X + (float)Math.Sin(puffAge * 0.3f + i) * 3f), p.Y - i * 4.5f, 3f, 3f, new Color(214, 208, 226) * (1f - puffAge / 24f));
			}
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			for (int i = 0; i < at.Length && !Solved; i++)
			{
				yield return PuzzleStep.Walk(Middle(new Point(at[i].X, at[i].Y + 1)));
				for (int wait = 0; !dead[i] && !Solved && wait < 900; wait++)
					yield return Up(i) || t < 3 || t > Long - 8 ? PuzzleStep.Wait(1) : PuzzleStep.Press(Way.Up);
			}
			yield return PuzzleStep.Wait(3);
		}
	}
}
