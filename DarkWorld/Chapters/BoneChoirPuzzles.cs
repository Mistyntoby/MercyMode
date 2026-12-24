using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using ReLogic.Content;
using Terraria.ID;
using Terraria.ModLoader;
using Way = MercyMode.DarkWorld.DarkWalk.Way;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>Big doors against the back of a room, shut until a flag. One picture: shut, and beside it open.</summary>
	public sealed class StageDoor : TileGadget
	{
		private readonly RoomPiece art;
		private readonly Vector2 foot;
		private readonly string when;

		public StageDoor(string key, RoomPiece art, Vector2 foot, string when) : base(key) => (this.art, this.foot, this.when) = (art, foot, when);

		private bool Open => DarkStory.AllOpen || DarkStory.Is(when);

		/// <summary>The posts and the curtains, and between them a way through as wide as two tiles.</summary>
		public override bool Blocks(RectangleF r) => new[] { new RectangleF(foot.X - art.Width / 2f, foot.Y - 21f, art.Width / 2f - 20f, 21f), new RectangleF(foot.X + 20f, foot.Y - 21f, art.Width / 2f - 20f, 21f) }.Any(b => b.Touches(r))
			|| !Open && new RectangleF(foot.X - 20f, foot.Y - 21f, 40f, 21f).Touches(r);

		public override void Draw(int age) => art.Draw(foot, Open);

		// (Nothing to work out: the story opens it)
		public override IEnumerable<PuzzleStep> Solution() => Array.Empty<PuzzleStep>();
	}

	/// <summary>A picture with several in a row.</summary>
	public sealed record Strip(string Path, int Of)
	{
		private Asset<Texture2D> sheet;

		public void Draw(Vector2 feet, int n)
		{
			if (DrDraw.Traced != null)
			{
				DrDraw.Trace("strip", Path, feet.X, feet.Y, n, Of);
				return;
			}
			sheet ??= ModContent.Request<Texture2D>("MercyMode/DarkWorld/Tiles/" + Path, AssetRequestMode.ImmediateLoad);
			Texture2D t = sheet.Value;
			int w = t.Width / Of;
			DrDraw.Sb.Draw(t, new Vector2((float)Math.Round(feet.X - w / 4f), (float)Math.Round(feet.Y - t.Height / 2f)), new Rectangle(n * w, 0, w, t.Height), Color.White, 0f, Vector2.Zero, 0.5f, SpriteEffects.None, 0f);
		}
	}

	/// <summary>Ribs across the way, tile after tile, until a flag.</summary>
	public sealed class BoneGate : TileGadget
	{
		private readonly Strip art;
		private readonly Point[] at;
		private readonly string when;
		private int down;

		internal BoneGate(string key, BoneChoir.Hue hue, IEnumerable<Point> at, string when) : base(key) => (art, this.at, this.when) = (new Strip($"BoneChoir/{hue.Name}/Ribs", 2), at.ToArray(), when);

		private bool Open => DarkStory.AllOpen || DarkStory.Is(when);

		public override void Enter() => down = Open ? 99 : 0;
		public override bool Blocks(RectangleF r) => !Open && at.Any(p => Square(p, 1f).Touches(r));

		public override void Draw(int age)
		{
			down = Open ? down + 1 : 0;
			for (int i = 0; i < at.Length; i++)
			{
				// (One after the other, from the back)
				Vector2 feet = Middle(at[i]) + new Vector2(0f, 4f);
				int n = down > i * 5 ? 1 : 0;
				if (n == 1)
					art.Draw(feet, 1);
				else
					Map.Actors.Add((feet.Y, () => art.Draw(feet, 0)));
			}
		}

		public override IEnumerable<PuzzleStep> Solution() => Array.Empty<PuzzleStep>();
	}

	/// <summary>Skulls that sing. Touch one and it stops, or starts, and so do the ones beside it; over an empty seat they can't hear each other.</summary>
	public sealed class QuietRow : FlipPuzzle
	{
		private readonly Strip art, note;
		private int age;

		internal QuietRow(string key, IEnumerable<Point> at, IEnumerable<int> presses, BoneChoir.Hue hue) : base(key, at, true, presses)
		{
			(art, note) = (new Strip($"BoneChoir/{hue.Name}/Singers", 18), new Strip($"BoneChoir/{hue.Name}/Note", 1));
			DrawOne = (i, feet, quiet) =>
			{
				// (What it stands on says nothing: it only has to be another one than its neighbour's)
				art.Draw(feet, (i * 5 + At.Length) % 6 * 3 + (quiet ? 2 : (age / 12 + i) % 2));
				if (!quiet)
					note.Draw(feet + new Vector2(12f + (float)Math.Sin(age * 0.05f + i) * 2f, -34f - (age + i * 17) % 60 / 8f), 0);
			};
		}

		protected override bool Beside(int a, int b) => base.Beside(a, b) && Math.Abs(At[a].X - At[b].X) != 4;

		public override void Draw(int age)
		{
			this.age = age;
			base.Draw(age);
		}
	}

	/// <summary>The organ's pipes, and the board over them that shows which comes first.</summary>
	public sealed class OrganPuzzle : OrderPuzzle
	{
		private readonly int[] shown;
		private readonly Strip small;
		private readonly Vector2 board;

		public OrganPuzzle(string key, IEnumerable<Point> at, IEnumerable<int> order, int[] shown, Strip small, Vector2 board) : base(key, at, order) => (this.shown, this.small, this.board) = (shown, small, board);

		public override void Draw(int age)
		{
			for (int i = 0; i < shown.Length; i++)
				small.Draw(board + new Vector2((i - 1) * 19f, 0f), shown[i]);
			base.Draw(age);
		}
	}

	/// <summary>Four lamps, a beat each. After a while of walking about, somebody says something.</summary>
	public sealed class RestDoor : StillPuzzle
	{
		private const int Beat = 40;
		private readonly Strip lamps;
		private readonly Vector2 at;
		private int about;

		public DarkScene[] Nudge { get; init; } = Array.Empty<DarkScene>();

		public RestDoor(string key, Strip lamps, Vector2 at) : base(key, Beat * 4 + 10) => (this.lamps, this.at) = (lamps, at);

		public override void Enter()
		{
			base.Enter();
			about = 0;
		}

		public override void Update(Vector2 feet, bool walking, DarkWalk.Way? held)
		{
			base.Update(feet, walking, held);
			if (!Solved && Still == 0 && ++about == 60 * 12)
				DarkStory.Play(DarkStory.Pick(Nudge));
		}

		public override void Draw(int age)
		{
			for (int i = 0; i < 4; i++)
				lamps.Draw(at + new Vector2((i - 1.5f) * 23f, i is 0 or 3 ? 6f : 0f), Solved || Still >= Beat * (i + 1) ? 1 : 0);
		}

		public override IEnumerable<DarkScene> Scenes() => base.Scenes().Concat(Nudge);
	}

	/// <summary>Done wrong, it walks them back to where it began.</summary>
	public abstract class WalkBack : TileGadget
	{
		protected readonly Point Home;
		private bool back;

		protected WalkBack(string key, Point home) : base(key) => Home = home;

		public override void Enter() => back = false;
		protected void Back() => back = true;
		/// <summary>They're home again.</summary>
		protected virtual void Again() { }

		public override bool Holds(ref Vector2 feet, Way? held)
		{
			if (!back)
				return false;
			Vector2 d = Middle(Home) - feet;
			if (d.Length() > 3f)
			{
				feet += Vector2.Normalize(d) * 3f;
				return true;
			}
			feet = Middle(Home);
			back = false;
			Again();
			Miss();
			return true;
		}
	}

	/// <summary>
	/// Turning pages: a line runs along the music, and Z has to come when it reaches the end. Two hands run at once, each to an
	/// end of its own. A page with nothing on it is turned right away.
	/// </summary>
	public sealed class PageTurn : TileGadget
	{
		public const int Grace = 14, Blank = 75;
		private readonly Point at;
		private readonly int[][] pages;
		private readonly Strip note;
		private int page = -1, t, hit;
		/// <summary>The Z that closed the last words isn't meant for the lectern.</summary>
		private static int hush;

		/// <summary>When it's this one that's on the lectern.</summary>
		public string When = "";

		/// <param name="pages">For every page, how long each hand plays, in ticks.</param>
		internal PageTurn(string key, Point at, BoneChoir.Hue hue, params int[][] pages) : base(key) => (this.at, this.pages, note) = (at, pages, new Strip($"BoneChoir/{hue.Name}/Note", 1));

		private bool Up => !Solved && DarkStory.Is(When);
		private int[] Ends => pages[page].OrderBy(e => e).ToArray();
		private int Target => pages[page].Length == 0 ? 0 : Ends[hit];

		public override void Enter() => (page, hush) = (-1, 0);
		public override bool Blocks(RectangleF r) => Square(at, 3f).Touches(r);

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			if (!Up || !Square(at).Touches(reach))
				return false;
			if (hush > 0)
				return true;
			if (page < 0)
				(page, t, hit) = (0, 0, 0);
			else if (pages[page].Length > 0 && Math.Abs(t - Target) > Grace)
				(page, _) = (-1, Missed());
			else if (++hit >= pages[page].Length)
			{
				if (++page < pages.Length)
				{
					(t, hit) = (0, 0);
					Noise("menu_select", SoundID.MenuTick);
				}
				else
				{
					(page, hush) = (-1, 15);
					Solve();
				}
			}
			else
				Noise("menu_select", SoundID.MenuTick);
			return true;
		}

		private bool Missed()
		{
			hush = 15;
			Miss();
			return true;
		}

		public override void Update(Vector2 feet, bool walking, Way? held)
		{
			if (Up && hush > 0)
				hush--;
			if (page < 0)
				return;
			t++;
			if (Vector2.Distance(feet, Middle(at)) > 60f)
				page = -1;
			else if (t > (pages[page].Length == 0 ? Blank : Target + Grace))
			{
				page = -1;
				Missed();
			}
		}

		public override void DrawOver(Vector2 player, int age)
		{
			if (page < 0)
				return;
			// The page, held up over the lectern: as long as the longest hand, a beat being 20 ticks
			int hands = Math.Max(1, pages[page].Length);
			const float Wide = 132f;
			float x = (float)Math.Round(Middle(at).X - Wide / 2f), y = at.Y * T - 58f - (hands - 1) * 24f, tall = 8f + hands * 24f;
			DrDraw.Rect(x - 6f, y - 1f, Wide + 12f, tall + 2f, new Color(44, 12, 28));
			DrDraw.Rect(x - 5f, y, Wide + 10f, tall, new Color(240, 236, 224));
			float longest = pages[page].DefaultIfEmpty(1).Max();
			for (int h = 0; h < pages[page].Length; h++)
			{
				int end = pages[page][h];
				float top = y + 7f + h * 24f, wide = Wide * end / longest;
				for (int l = 0; l < 5; l++)
					DrDraw.Rect(x, top + l * 4f, wide, 1f, new Color(168, 158, 170));
				DrDraw.Rect(x + wide - 2f, top, 2f, 17f, new Color(122, 42, 70));
				for (int n = 0; n * 20 + 8 < end - 6; n++)
					note.Draw(new Vector2(x + wide * (n * 20 + 8) / end, top + 12f + (n * 7 + h * 3 + page) % 4 * 2f), 0);
				if (t <= end + Grace)
					DrDraw.Rect(x + Math.Min(wide, wide * t / end), top - 3f, 1f, 23f, new Color(210, 60, 90));
			}
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			// (Back from the lectern first, if they're at it from the last time)
			yield return PuzzleStep.Hold(Way.Down, 8);
			yield return PuzzleStep.Walk(Middle(new Point(at.X, at.Y + 1)));
			yield return PuzzleStep.Wait(16);
			yield return PuzzleStep.Press(Way.Up);
			while (page >= 0 && !Solved)
			{
				if (pages[page].Length == 0 || t >= Target - 5)
					yield return PuzzleStep.Press(Way.Up);
				else
					yield return PuzzleStep.Wait(1);
			}
			yield return PuzzleStep.Wait(3);
		}
	}

	/// <summary>
	/// A tuning fork that has to be ringing still when it gets to the door. Every step takes some of it away; next to
	/// anything that hums it's as loud as new.
	/// </summary>
	public sealed class RingingFork : TileGadget
	{
		/// <summary>How far it carries, in map pixels.</summary>
		public const float Far = 165f;
		private const float Near = 30f;
		private readonly Point fork;
		private readonly Vector2 door;
		private readonly Vector2[] hums;
		private readonly Color light;
		private float left;
		private Vector2 last;

		internal RingingFork(string key, Point fork, IEnumerable<Vector2> hums, Vector2 door, BoneChoir.Hue hue) : base(key) => (this.fork, this.hums, this.door, light) = (fork, hums.ToArray(), door, hue.Light);

		public override void Enter() => left = 0f;
		public override bool Blocks(RectangleF r) => Square(fork, 2f).Touches(r);

		public override bool Press(RectangleF reach, Vector2 feet)
		{
			if (Solved || left > 0f || !Square(fork).Touches(reach))
				return false;
			(left, last) = (Far, feet);
			Noise("great_shine", SoundID.Item35);
			return true;
		}

		public override void Update(Vector2 feet, bool walking, Way? held)
		{
			if (left <= 0f || Solved)
				return;
			left -= Vector2.Distance(feet, last);
			last = feet;
			if (Vector2.Distance(feet, door) < Near)
			{
				left = 0f;
				Solve();
			}
			else if (left <= 0f)
				Miss();
			else if (hums.Any(h => Vector2.Distance(feet, h) < Near))
			{
				if (left < Far * 0.8f)
					Noise("great_shine", SoundID.Item35);
				left = Far;
			}
		}

		private void Ring(Vector2 at, float loud, int age)
		{
			// Two short curves on each side, going out
			for (int i = 0; i < 2; i++)
			{
				float far = 5f + (age / 5 + i * 6) % 12;
				for (int y = -4; y <= 4; y += 2)
					foreach (int side in new[] { -1, 1 })
						DrDraw.Rect((float)Math.Round(at.X + side * (far - y * y / 8f)), (float)Math.Round(at.Y + y), 1f, 2f, light * (loud * (1f - far / 18f)));
			}
		}

		private void Prongs(Vector2 at)
		{
			foreach ((float x, float y, float w, float h) in new[] { (-3f, -10f, 2f, 7f), (1f, -10f, 2f, 7f), (-3f, -4f, 6f, 2f), (-1f, -2f, 2f, 6f) })
				DrDraw.Rect((float)Math.Round(at.X) + x, (float)Math.Round(at.Y) + y, w, h, light);
		}

		public override void Draw(int age)
		{
			foreach (Vector2 h in hums)
				Ring(h + new Vector2(0f, -22f), 0.8f, age);
			if (left <= 0f && !Solved)
				Prongs(Middle(fork) + new Vector2(0f, -8f));
		}

		public override void DrawOver(Vector2 player, int age)
		{
			if (left <= 0f || Solved)
				return;
			Vector2 at = player + new Vector2(0f, -48f);
			Prongs(at);
			Ring(at, left / Far, age);
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			yield return PuzzleStep.Walk(Middle(new Point(fork.X, fork.Y + 1)));
			yield return PuzzleStep.Press(Way.Up);
			foreach (Vector2 h in hums)
				yield return PuzzleStep.Walk(h + new Vector2(0f, 18f));
			yield return PuzzleStep.Walk(door + new Vector2(0f, 6f));
			yield return PuzzleStep.Wait(2);
		}
	}

	/// <summary>
	/// Somebody with a lantern, going one way. In the light all's well and they walk; out of it they stop, and before long
	/// somebody hears that. Bearers come the other way, in a row she's about to leave.
	/// </summary>
	public sealed class LanternWalk : WalkBack
	{
		public const float Light = 44f;
		private const int Patience = 80;
		private readonly Vector2[] way;
		private readonly FoeKind who;
		/// <summary>How far she's got when they set out, and where from.</summary>
		private readonly (float when, Vector2 from)[] bearers;
		private readonly RoomPiece load;
		private readonly float[] walked;
		private float gone;
		private int lost;
		private bool on, stands;

		internal LanternWalk(string key, Point home, IEnumerable<Point> corners, FoeKind who, RoomPiece load, params (float when, Vector2 from)[] bearers) : base(key, home)
		{
			(way, this.who, this.load, this.bearers) = (corners.Select(Middle).ToArray(), who, load, bearers);
			walked = new float[bearers.Length];
		}

		private float Long => Enumerable.Range(1, way.Length - 1).Sum(i => Vector2.Distance(way[i - 1], way[i]));

		private Vector2 Spot(float at)
		{
			for (int i = 1; i < way.Length; i++)
			{
				float d = Vector2.Distance(way[i - 1], way[i]);
				if (at <= d)
					return Vector2.Lerp(way[i - 1], way[i], Math.Max(0f, at) / d);
				at -= d;
			}
			return way[^1];
		}

		public override void Enter()
		{
			base.Enter();
			Again();
		}

		protected override void Again()
		{
			(gone, lost, on) = (0f, 0, false);
			Array.Clear(walked);
		}

		public override void Update(Vector2 feet, bool walking, Way? held)
		{
			if (Solved)
				return;
			bool near = Vector2.Distance(feet, Spot(gone)) < Light;
			on |= near;
			stands = !near;
			if (!on)
				return;
			if (near)
				(gone, lost) = (gone + 1f, 0);
			else if (++lost > Patience)
				Back();
			for (int i = 0; i < bearers.Length; i++)
				if (gone >= bearers[i].when)
				{
					walked[i] += 1.1f;
					Vector2 d = bearers[i].from - new Vector2(walked[i], 0f) - feet;
					if (Math.Abs(d.X) < 17f && Math.Abs(d.Y) < 9f)
						Back();
				}
			if (gone >= Long)
				Solve();
		}

		public override void Draw(int age)
		{
			if (Solved)
				return;
			Vector2 at = Spot(gone);
			// (Fainter while she waits)
			float flicker = (stands ? 0.10f : 0.17f) + (age / 9 % 3) * 0.01f;
			foreach (float r in new[] { Light, Light * 0.7f })
				for (float y = -r * 0.62f; y <= r * 0.62f; y++)
				{
					float half = (float)Math.Round(Math.Sqrt(1f - y * y / (r * r * 0.385f)) * r);
					DrDraw.Rect((float)Math.Round(at.X) - half, (float)Math.Round(at.Y) - 4f + y, half * 2f, 1f, new Color(255, 214, 160) * flicker);
				}
			bool right = Spot(gone + 2f).X >= at.X;
			Map.Actors.Add((at.Y, () => ChapterMap.DrawSheet(who.Sheet, at, stands || !on ? 0 : age / 7 % 2, right)));
			for (int i = 0; i < bearers.Length; i++)
			{
				Vector2 b = bearers[i].from - new Vector2(walked[i], 0f);
				if (walked[i] > 0f && b.X > T * 2.5f)
					Map.Actors.Add((b.Y, () => load.Draw(b + new Vector2(0f, age / 8 % 2), false)));
			}
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			yield return PuzzleStep.Walk(Middle(Home));
			// In her footsteps, a little behind
			for (int i = 0; !Solved && i < 9000; i++)
			{
				Vector2 to = Spot(gone - 22f);
				yield return Vector2.Distance(to, DarkWorldSystem.Pos) > 3f ? PuzzleStep.Line(to) : PuzzleStep.Wait(1);
			}
		}
	}

	/// <summary>Down a stair like she'd do it: without stopping, and without running.</summary>
	public sealed class HerFootsteps : WalkBack
	{
		private readonly int from, to;
		private Vector2 last;
		private int still, fast;

		/// <param name="from">The first row of it, and the last.</param>
		public HerFootsteps(string key, Point home, int from, int to) : base(key, home) => (this.from, this.to) = (from, to);

		public override void Enter()
		{
			base.Enter();
			Again();
		}

		protected override void Again() => still = fast = 0;

		public override void Update(Vector2 feet, bool walking, Way? held)
		{
			float went = Vector2.Distance(feet, last);
			last = feet;
			int row = Under(feet).Y;
			if (Solved || row < from)
				return;
			if (row > to)
			{
				Solve();
				return;
			}
			still = went < 0.4f ? still + 1 : 0;
			fast = went is > 1.3f and < 8f ? fast + 1 : 0;
			if (still > 16 || fast > 8)
				Back();
		}

		public override IEnumerable<PuzzleStep> Solution()
		{
			yield return PuzzleStep.Walk(Middle(Home));
			for (int i = 0; !Solved && i < 2000; i++)
				yield return PuzzleStep.Hold(Way.Down, 1);
		}
	}
}
