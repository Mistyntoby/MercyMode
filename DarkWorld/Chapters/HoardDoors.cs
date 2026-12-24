using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using Terraria.ID;
using Way = MercyMode.DarkWorld.DarkWalk.Way;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// Two bars across the front doors and one Mr. Brimful, who keeps himself between them and whoever wants out. Lift one and
	/// he runs over to drop it again, and it costs him something every time. First he's slow to turn round. Then he's quick, but
	/// has to stand and puff after every dash. Then he's got a hand on each, and holds on tighter the closer they come: that
	/// one's done by leaving him alone.
	/// </summary>
	public sealed class BarredDoors : TileGadget
	{
		/// <summary>Where the end of each bar is, and where he stands to guard it.</summary>
		private const float Left = 147f, Right = 273f, Row = 136f, Middle = 210f, His = 150f, Side = 30f, Mat = 192f, Walkway = 130f;
		/// <summary>He's in the way of an end when he's nearer to it than this; and this close they've come for the bars he's holding.</summary>
		private const float Guards = 50f, Close = 52f;
		private const float Slow = 0.22f, Quick = 2.2f;
		private const int Puff = 190, LetGo = 60, Drop = 24;

		private readonly DarkCast who;
		private readonly RoomPiece[] bars = { new("Hoard/BarL") { Single = true }, new("Hoard/BarR") { Single = true } };
		private readonly RoomPiece key = new("Hoard/KeyOut") { Single = true };

		/// <summary>The first time they come near.</summary>
		public DarkScene Hello { get; init; }
		/// <summary>The same, to somebody who's been to the bank before.</summary>
		public DarkScene Again { get; init; }
		/// <summary>What he says once he's dropped it again, for each of the two runs.</summary>
		public DarkScene[] Ran { get; init; }
		/// <summary>Z at a bar he's in front of, for each of the three ways he does it, and once it's gone wrong a few times.</summary>
		public DarkScene[] InTheWay { get; init; }
		public DarkScene[] Hints { get; init; }

		private int round, puffing, dashed, alone, lifted = -1, dropping;
		/// <summary>They've come up to him with his hands full; until then walking away is only not having got there yet.</summary>
		private bool came;
		private float away;
		private readonly FoeKind calm;
		/// <summary>His pictures at the doors: a hand on each bar, and out of breath.</summary>
		private static readonly FoeKind busy = new() { Key = "Brimful", Name = "MR. BRIMFUL", Boss = true, Sprite = "MercyMode/DarkWorld/Foes/Hoard/BrimfulDoors" };

		public BarredDoors(string key, DarkCast who) : base(key) => (this.who, calm) = (who, who.Kind);

		private bool Free(int bar) => round < 2 && Math.Abs(who.Feet.X - (bar == 0 ? Left : Right)) >= Guards;
		private RectangleF Body => new(who.Feet.X - 14f, who.Feet.Y - 10f, 28f, 12f);

		public override void Enter()
		{
			(puffing, dashed, alone, dropping, lifted) = (0, 0, 0, 0, -1);
			(who.Walking, came, away) = (false, false, 0f);
			Look();
			who.Feet = new Vector2(Middle, His);
			// (Somebody left in the middle of what he had to say)
			if (Solved && who.Here)
				DarkStory.Set("spared:" + who.Key);
		}

		/// <summary>Which of his pictures it is by now.</summary>
		private void Look()
		{
			bool holds = round == 2 && !Solved && lifted < 0 && !who.Walking;
			if (holds)
				who.Facing = -1;
			who.Kind = holds || puffing > 0 ? busy : calm;
			who.Riled = !holds && (puffing > 0 || lifted >= 0);
		}

		private void Say(DarkScene s)
		{
			who.Walking = false;
			Look();
			DarkTalk.Begin(who);
			DarkStory.Play(s, who);
		}

		private void Go(float x, float speed)
		{
			float d = x - who.Feet.X;
			who.Walking = Math.Abs(d) > 0.1f;
			if (!who.Walking)
				return;
			who.Facing = Math.Sign(d);
			who.Feet = new Vector2(Math.Abs(d) <= speed ? x : who.Feet.X + Math.Sign(d) * speed, His);
		}

		public override void Update(Vector2 feet, bool moving, Way? held)
		{
			if (Solved || !who.Here)
				return;
			if (!DarkStory.Is("met:" + who.Key))
			{
				if (feet.X > 110f)
					Say(DarkStory.Is("been") ? Again : Hello);
				return;
			}
			if (round == 0)
				Go(Math.Clamp(feet.X, Middle - Side, Middle + Side), Slow);
			else if (round == 1)
			{
				if (puffing > 0)
				{
					puffing--;
					who.Walking = false;
					Look();
					return;
				}
				float was = who.Feet.X;
				Go(feet.X < Middle ? Middle - Side : Middle + Side, Quick);
				dashed += (int)Math.Round(Math.Abs(who.Feet.X - was));
				if (who.Feet.X == was)
				{
					// (Only a proper dash: from the middle to one side he's got the breath for)
					puffing = dashed > Side + 5f ? Puff : 0;
					dashed = 0;
				}
			}
			else
			{
				Go(Middle, Quick);
				Look();
				// He holds on as hard as they're near. It only counts from the doormat, or from off the round floor
				float far = Vector2.Distance(feet, who.Feet);
				came |= far < Close;
				away = Math.Clamp((far - 30f) / 45f, 0f, 1f);
				alone = came && (feet.Y >= Mat || feet.X < Walkway) ? alone + 1 : 0;
				if (alone < LetGo)
					return;
				DarkTalk.Begin(who);
				Solve("noise");
				Look();
			}
		}

		/// <summary>Nobody moves but him while there's a bar up.</summary>
		public override bool Holds(ref Vector2 feet, Way? held)
		{
			if (lifted < 0)
				return false;
			float to = lifted == 0 ? Middle - Side : Middle + Side;
			if (who.Feet.X != to)
			{
				Go(to, Quick);
				return true;
			}
			who.Walking = false;
			if (dropping++ == 0)
				Noise("impact", SoundID.Item10);
			if (dropping < Drop)
				return true;
			(lifted, dropping, puffing, dashed) = (-1, 0, 0, 0);
			round++;
			// (What went wrong in one of them says nothing about the next)
			DarkStory.SetCount(Misses, 0);
			Say(Ran[round - 1]);
			return true;
		}

		public override bool Blocks(RectangleF r) => !Solved && !DarkStory.AllOpen && who.Here && Body.Touches(r) && !Body.Touches(DarkWorldSystem.Box(DarkWorldSystem.Pos));

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			if (Solved || !who.Here || lifted >= 0 || !DarkStory.Is("met:" + who.Key))
				return false;
			int bar = feet.Y > 150f ? -1 : Math.Abs(feet.X - Left) < 22f ? 0 : Math.Abs(feet.X - Right) < 22f ? 1 : -1;
			if (bar < 0 && !new RectangleF(who.Feet.X - 30f, who.Feet.Y - 20f, 60f, 24f).Touches(reach))
				return false;
			if (bar >= 0 && Free(bar))
			{
				lifted = bar;
				puffing = 0;
				Look();
				Noise("noise", SoundID.Item1);
				return true;
			}
			came |= round == 2;
			DarkStory.SetCount(Misses, DarkStory.Count(Misses) + 1);
			Say((DarkStory.Count(Misses) >= 3 ? Hints : InTheWay)[round]);
			return true;
		}

		public override IEnumerable<DarkScene> Scenes() => base.Scenes().Concat(Ran).Concat(InTheWay).Concat(Hints).Append(Hello).Append(Again);

		public override IEnumerable<PuzzleStep> Solution()
		{
			if (Solved)
				yield break;
			for (int bar = 0; round < 2; bar = 1 - bar)
			{
				// (Round the front of him: he moves)
				yield return PuzzleStep.Walk(new Vector2(bar == 0 ? Left : Right, 176f));
				yield return PuzzleStep.Walk(new Vector2(bar == 0 ? Left : Right, Row));
				if (Free(bar))
					yield return PuzzleStep.Press(Way.Up);
				while (lifted >= 0)
					yield return PuzzleStep.Wait(1);
			}
			yield return PuzzleStep.Walk(new Vector2(DarkWorldSystem.Pos.X < Middle ? Left : Right, 176f));
			yield return PuzzleStep.Walk(new Vector2(Middle, 176f));
			yield return PuzzleStep.Walk(new Vector2(Middle, 208f));
			while (!Solved)
				yield return PuzzleStep.Wait(1);
		}

		// ---------------------------------------------------------------- drawing

		public override void Draw(int age)
		{
			if (DarkStory.Is("bars:down") || !who.Here)
				return;
			// Hard while they're up close, less with every step back, and not at all once they've left him to it
			bool holds = round == 2 && !Solved && lifted < 0 && alone == 0;
			bool shakes = holds && away < 1f && age % (int)(5f + away * 24f) < 3;
			for (int i = 0; i < 2; i++)
			{
				// (One's across the top of the doors, the other's lower)
				var foot = new Vector2(Middle + (shakes ? away < 0.4f ? 3f : 1.5f : 0f), (i == 0 ? 84f : 111f) - (lifted == i && dropping == 0 ? 15f : 0f));
				RoomPiece bar = bars[i];
				Room.Actors.Add((127.6f, () => bar.Draw(foot, false)));
			}
			if (round == 2)
				key.Draw(new Vector2(240f, 172.5f), false);
		}

		public override void DrawOver(Vector2 player, int age)
		{
			if (puffing <= 0)
				return;
			// Out of breath: it comes out from under his lid
			for (int i = 0; i < 3; i++)
			{
				int t = (age + i * 14) % 42;
				float size = t < 14 ? 4.5f : t < 28 ? 3f : 1.5f;
				float x = who.Feet.X + who.Facing * (30f + t / 3f), y = who.Feet.Y - 54f - t / 4f - i * 3f;
				DrDraw.Rect((float)Math.Round(x / 1.5f) * 1.5f, (float)Math.Round(y / 1.5f) * 1.5f, size, size, new Color(222, 226, 244));
			}
		}
	}
}
