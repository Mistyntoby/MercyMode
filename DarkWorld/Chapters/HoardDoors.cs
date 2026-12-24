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
		private const float Left = 147f, Right = 273f, Row = 136f, Middle = 210f, His = 150f, Side = 30f;
		/// <summary>He's in the way of an end when he's nearer to it than this; and nobody's near him from this far.</summary>
		private const float Guards = 50f, Alone = 52f;
		private const float Slow = 0.22f, Quick = 2.2f;
		private const int Puff = 190, LetGo = 150, Drop = 24;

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

		public BarredDoors(string key, DarkCast who) : base(key) => this.who = who;

		private bool Free(int bar) => round < 2 && Math.Abs(who.Feet.X - (bar == 0 ? Left : Right)) >= Guards;
		private RectangleF Body => new(who.Feet.X - 14f, who.Feet.Y - 10f, 28f, 12f);

		public override void Enter()
		{
			(puffing, dashed, alone, dropping, lifted) = (0, 0, 0, 0, -1);
			(who.Walking, who.Riled) = (false, round == 2);
			who.Feet = new Vector2(Middle, His);
			// (Somebody left in the middle of what he had to say)
			if (Solved && who.Here)
				DarkStory.Set("spared:" + who.Key);
		}

		private void Say(DarkScene s)
		{
			who.Walking = false;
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
				alone = Vector2.Distance(feet, who.Feet) >= Alone ? alone + 1 : 0;
				who.Riled = alone < LetGo * 2 / 3;
				if (alone < LetGo)
					return;
				who.Walking = false;
				DarkTalk.Begin(who);
				Solve("noise");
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
			who.Riled = ++round == 2;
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
				who.Riled = true;
				Noise("noise", SoundID.Item1);
				return true;
			}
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
			yield return PuzzleStep.Walk(new Vector2(Middle, 208f));
			while (!Solved)
				yield return PuzzleStep.Wait(1);
		}

		// ---------------------------------------------------------------- drawing

		public override void Draw(int age)
		{
			if (DarkStory.Is("bars:down") || !who.Here)
				return;
			bool shakes = round == 2 && who.Riled && age / 3 % 2 == 0;
			for (int i = 0; i < 2; i++)
			{
				// (One's across the top of the doors, the other's lower)
				var foot = new Vector2(Middle + (shakes ? 1.5f : 0f), (i == 0 ? 84f : 111f) - (lifted == i && dropping == 0 ? 15f : 0f));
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
