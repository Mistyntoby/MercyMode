using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using MercyMode.Battle.Encounters;
using Terraria;

namespace MercyMode.DarkWorld.Chapters
{
	// How each of the choir is spared. None of them asks for the same thing.

	/// <summary>Tibias has a volume and no idea of it. He's happy in the middle, and he never stays there.</summary>
	public sealed class VolumeRule : SpareRule
	{
		private const string Now = "* {0} is at volume {n} of 9.\n* (He's best from 4 to 6.)", Brief = "* {0}: volume {n}, best 4 to 6.",
			Hushed = "* You put a finger to your lips. {0} comes down by three.", Cheered = "* You cup a hand to your ear. {0} goes up by three.", Nodded = "* You nod. {0} stays where he is, for once.",
			Good = "\n* That's it. That's a VOICE.", Loud = "\n* The windows are bulging.", Quiet = "\n* Nobody can hear him.";
		private int volume = 8;

		private string With(string text) => text.Replace("{n}", volume.ToString());
		public override string Line => With(Now);
		public override string Short => With(Brief);
		public override string Answer => volume > 6 ? "Hush" : volume < 4 ? "Louder" : "Nod";

		private (float, string) To(int by, string said)
		{
			volume = Math.Clamp(volume + by, 0, 9);
			return volume is >= 4 and <= 6 ? (25f, said + Good) : (2f, said + (volume > 6 ? Loud : Quiet));
		}

		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Hush", "Down\nby 3", () => To(-3, Hushed));
			yield return Act("Nod", "Stay\nthere", () => To(0, Nodded));
			yield return Act("Louder", "Up\nby 3", () => To(3, Cheered));
		}

		// (He drifts off by himself, either way)
		public override void After(int hits) => volume = Math.Clamp(volume + Main.rand.Next(5) switch { 0 => 0, 1 or 2 => -3, _ => 3 }, 1, 9);

		public override IEnumerable<(string, int, int)> Words(string name) => new[] { Said(With(Now), name, 2), Said(With(Brief), name, 1) }
			.Concat(new[] { Hushed, Cheered, Nodded }.SelectMany(s => new[] { Good, Loud, Quiet }.Select(e => Said(s + e, name, 3))))
			.Concat(Named("Hush", "Down\nby 3")).Concat(Named("Nod", "Stay\nthere")).Concat(Named("Louder", "Up\nby 3"));
	}

	/// <summary>Upright wants to be played, and can't stand to hear anything twice: not what he's just played himself, nor what they did.</summary>
	public sealed class RepertoireRule : SpareRule
	{
		private static readonly string[] pieces = { "Scale", "Chord", "Waltz", "Trill" };
		private static readonly string[] looks = { "Up and\ndown", "All at\nonce", "One two\nthree", "Two keys\nfast" };
		private const string Turn = "* {0} plays you a {p}.\n* (He hates hearing repeats.)", Brief = "* {0} plays a {p}.", Good = "* You play a {p}. {0} shuts his eyes. \"Go on.\"",
			Heard = "* You play a {p}. {0}: I JUST played that. Was I not CLEAR?", Mine = "* You play a {p}, again. {0}: That's all you KNOW, isn't it.";
		private int his = -1, mine = -1;

		private void Pick()
		{
			// (Never what they've just played: he heard that too)
			int n;
			do
				n = Main.rand.Next(pieces.Length);
			while (n == mine || n == his);
			his = n;
		}

		private static string With(string text, int piece) => text.Replace("{p}", pieces[piece].ToLowerInvariant());
		private int His
		{
			get
			{
				if (his < 0)
					Pick();
				return his;
			}
		}

		public override string Line => With(Turn, His);
		public override string Short => With(Brief, His);
		public override string Answer => pieces.Where((_, i) => i != His && i != mine).First();
		public override IEnumerable<ActOption> Acts() => pieces.Select((p, i) => Act(p, looks[i], () =>
		{
			bool twice = i == mine;
			mine = i;
			return i == His ? (0f, With(Heard, i)) : twice ? (0f, With(Mine, i)) : (25f, With(Good, i));
		}));

		public override void After(int hits) => Pick();

		public override IEnumerable<(string, int, int)> Words(string name) => Enumerable.Range(0, 4).SelectMany(i => new[] { Said(With(Turn, i), name, 2), Said(With(Brief, i), name, 1), Said(With(Good, i), name), Said(With(Heard, i), name), Said(With(Mine, i), name) }
			.Concat(Named(pieces[i], looks[i])));
	}

	/// <summary>Mezza wants flowers. They fly through the box with everything else, and the SOUL has to go and catch them.</summary>
	public sealed class BouquetRule : SpareRule
	{
		private const int Roses = 4;
		private const float Each = 7f;
		private const string First = "* {0} wants flowers.\n* (Catch them with your SOUL.)", Some = "* {0} counts {n} flowers.\n* (She'd like more.)", None = "* You caught none. {0} says she never liked flowers.",
			Threw = "* You throw a bunch at the stage. It comes apart in the air.", Clapped = "* You clap. {0} looks past you to see who's got the flowers.";
		private bool thrown;
		private int caught = -1;

		private static string With(string text, int n) => text.Replace("{n}", n.ToString());
		public override string Line => caught < 0 ? First : caught == 0 ? None : With(Some, caught);
		public override string Short => "* {0} wants flowers.";
		public override string Answer => "Flowers";
		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Flowers", "Catch the\npink ones", () =>
			{
				thrown = true;
				return (8f, Threw);
			});
			yield return Act("Clap", "Politely", () => (DarkEnemy.WrongAct, Clapped));
		}

		public override EnemyAttack Shape(EnemyAttack next)
		{
			if (!thrown)
				return next;
			(thrown, caught) = (false, 0);
			return new WithRoses(next, Roses, () =>
			{
				caught++;
				Give(Each);
			});
		}

		public override IEnumerable<(string, int, int)> Words(string name) => new[] { First, With(Some, 4), None }.Select(l => Said(l, name, 2)).Append(Said(Short, name, 1)).Append(Said(Threw, name)).Append(Said(Clapped, name))
			.Concat(Named("Flowers", "Catch the\npink ones")).Concat(Named("Clap", "Politely"));
	}

	/// <summary>An attack with roses drifting down through it. They don't hurt: whoever touches one has it.</summary>
	public sealed class WithRoses : EnemyAttack
	{
		private readonly EnemyAttack inner;
		private readonly int many;
		private readonly Action caught;

		public WithRoses(EnemyAttack inner, int many, Action caught)
		{
			(this.inner, this.many, this.caught) = (inner, many, caught);
			(FullScreen, Grow, Soul, WaitForBullets, Scripted, Duration) = (inner.FullScreen, inner.Grow, inner.Soul, inner.WaitForBullets, inner.Scripted, inner.Duration);
		}

		public override void Update(BattleSystem battle, int tick)
		{
			inner.Update(battle, tick);
			int every = Math.Max(20, (Duration - 110) / many);
			if (tick % every != 5 || tick / every >= many)
				return;
			Rectangle box = battle.Box;
			// Never where the SOUL is already
			float x = Main.rand.NextFloat(box.Left + 16, box.Right - 16);
			if (Math.Abs(x - battle.SoulCenter.X) < 34f)
				x = battle.SoulCenter.X > box.Center.X ? box.Left + 18f : box.Right - 18f;
			float sway = Main.rand.NextFloat(6f);
			battle.Spawn(new Bullet
			{
				Position = new Vector2(x, box.Top + 4f), Velocity = new Vector2(0f, 0.9f), Harmful = false, DestroyOnHit = false, HitSize = new Vector2(14f), Lifetime = 60 * 4,
				OnUpdate = b =>
				{
					b.Position.X = MathHelper.Clamp(x + (float)Math.Sin(b.Age * 0.05f + sway) * 14f, box.Left + 10f, box.Right - 10f);
					if (b.Position.Y > box.Bottom - 10f)
						b.Velocity = Vector2.Zero;
					if (Vector2.Distance(b.Position, battle.SoulCenter) > 17f || b.Age > b.Lifetime)
						return;
					b.Lifetime = 0;
					AttackSfx.Vanilla(Terraria.ID.SoundID.Item4, 0.5f, 0.4f);
					caught();
				},
				OnDraw = b =>
				{
					// (Gone soon: it blinks)
					if (b.Age > b.Lifetime - 50 && b.Age / 5 % 2 == 0)
						return;
					Vector2 p = b.Position;
					DrDraw.Ball(p, 8.5f, new Color(255, 255, 255));
					DrDraw.Ball(p, 7f, new Color(255, 120, 180));
					DrDraw.Ball(p + new Vector2(0f, 0.5f), 3.5f, new Color(190, 60, 120));
					DrDraw.Rect(p.X - 1f, p.Y + 7f, 2f, 7f, new Color(96, 200, 140));
				},
			});
		}
	}

	/// <summary>Paige has a page with nothing on it, and wants an ending. They write it together, a line at a time; she only likes the quiet ones.</summary>
	public sealed class EndingRule : SpareRule
	{
		private static readonly (string ask, string right, string good, (string act, string bad)[] wrong)[] pages =
		{
			("* {0}: How does it end, then? How should they sing it?", "Softly", "* \"Softly\", {0} writes. She likes how it looks on the page.", new[] { ("Louder", "* {0}: They've tried louder. It's page one to forty."), ("Faster", "* {0}: They'd only get back to the start sooner.") }),
			("* {0}: And him? What does he do with his hands?", "Lower them", "* \"He puts them down.\" {0} has to look away for a bit.", new[] { ("Wave them", "* {0}: That's what he does NOW."), ("Point", "* {0}: At whom? We're all doing it already.") }),
			("* {0}: And after that? There's still half a page.", "Nothing", "* She leaves it white. {0} says it's the best line so far.", new[] { ("An encore", "* {0}: No. NO. That's how it got like this."), ("Fireworks", "* {0} crosses it out. Twice.") }),
			("* {0}: That's all of it. Do I dare read it to them?", "Read it", "* {0} reads it out. It takes no time at all. It's lovely.", new[] { ("Hide it", "* {0}: I'm GOOD at that. That's the trouble."), ("Eat it", "* {0} thinks about it for longer than you'd like.") }),
		};
		private readonly List<int>[] order = Enumerable.Range(0, 4).Select(_ => Enumerable.Range(0, 3).OrderBy(_ => Main.rand.Next()).ToList()).ToArray();
		private int at;

		private int At => Math.Min(at, 3);
		public override string Line => pages[At].ask;
		public override string Short => "* {0} is writing an ending.";
		public override string Answer => pages[At].right;
		public override IEnumerable<ActOption> Acts()
		{
			var p = pages[At];
			var all = new[] { (p.right, p.good, true) }.Concat(p.wrong.Select(w => (w.act, w.bad, false))).ToArray();
			foreach ((string act, string said, bool right) in order[At].Select(i => all[i]))
				yield return Act(act, "Write\nthat down", () =>
				{
					if (right)
						at++;
					return (right ? 25f : 0f, said);
				});
		}

		public override IEnumerable<(string, int, int)> Words(string name) => pages.SelectMany(p => new[] { Said(p.ask, name, 2), Said(p.good, name) }.Concat(Named(p.right, "Write\nthat down")).Concat(p.wrong.SelectMany(w => Named(w.act, "Write\nthat down").Append(Said(w.bad, name)))))
			.Append(Said(Short, name, 1));
	}

	/// <summary>
	/// Mori counts four turns to a bar, and on four he goes back to page one: whatever they've got out of him in that bar is
	/// gone, unless it's then that he sees the last page.
	/// </summary>
	public sealed class BarRule : SpareRule
	{
		private const string One = "* {0} counts ONE.\n* (He's hoping you'll listen.)", Two = "* {0} counts TWO.\n* (He's nearly smiling.)", Three = "* {0} counts THREE, and looks at his watch.",
			Four = "* {0} counts FOUR, and is turning back to page one!", Listened = "* You fold your hands and listen. {0} plays to you, and only you.", Held = "* You take his left hand. It's freezing. {0} conducts with one.",
			Missed = "* You listen. {0} goes back to the top, and it's all as it was.", Shown = "* You hold up the last page. {0} stops, halfway to page one.", Early = "* You hold it up. {0} is looking anywhere but there.";
		private static readonly string[] says = { One, Two, Three, Four };
		private int beat;
		private float kept;
		private bool shown;

		public override string Line => says[beat];
		public override string Short => "* {0} counts " + new[] { "ONE", "TWO", "THREE", "FOUR" }[beat] + ".";
		public override string Answer => beat == 3 ? "Last page" : "Listen";
		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Listen", "To the\nend", () => beat == 3 ? (0f, Missed) : (13f, Listened));
			yield return Act("Hold hand", "Take one\nof them", () => beat == 3 ? (0f, Missed) : (13f, Held));
			yield return Act("Last page", "Hold\nit up", () =>
			{
				shown = beat == 3;
				return shown ? (11f, Shown) : (0f, Early);
			});
		}

		public override void After(int hits)
		{
			if (beat == 3)
			{
				if (shown)
					kept = Who.Mercy;
				else if (Who.Mercy > kept)
					Give(kept - Who.Mercy);
			}
			(beat, shown) = ((beat + 1) % 4, false);
		}

		public override IEnumerable<(string, int, int)> Words(string name) => says.Select(l => Said(l, name, 2)).Append(Said("* {0} counts THREE.", name, 1)).Concat(new[] { Listened, Held, Missed, Shown, Early }.Select(l => Said(l, name)))
			.Concat(Named("Listen", "To the\nend")).Concat(Named("Hold hand", "Take one\nof them")).Concat(Named("Last page", "Hold\nit up"));
	}

	/// <summary>Presto can't keep up with somebody who rests. Three rests running and it's asleep on its feet; anything in between and it's wide awake.</summary>
	public sealed class RestRule : SpareRule
	{
		public const int Fast = 18, Slow = 46;
		private static readonly float[] naps = { 14f, 30f, 56f };
		private const string Awake = "* {0} is getting faster.\n* (It hates it when you rest.)", Once = "* {0} missed a tick.\n* (Don't do anything else now.)", Twice = "* {0} is nodding off.\n* (Once more, quietly.)",
			First = "* You sit down. {0} looks at you, and misses a tick.", Again = "* You stay sitting. There are gaps in {0}'s ticks.", Last = "* You close your eyes. So does {0}. Its head comes to a stop.",
			Wound = "* You give its key a turn. {0} says THANK YOU, and is off.", Caught = "* You catch it by the neck. {0} ticks anyway, with all of you.";
		private int running;
		private bool rested;

		/// <summary>The game's frames to a tick: fewer every turn, and more for every rest.</summary>
		public int Beat { get; private set; } = 32;

		public override string Line => running switch { 0 => Awake, 1 => Once, _ => Twice };
		public override string Short => running == 0 ? "* {0} is getting faster." : "* {0} is getting sleepy.";
		public override string Answer => "Rest";
		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Rest", "Do nothing\nat all", () =>
			{
				(rested, Beat) = (true, Math.Min(Slow, Beat + 8));
				int n = Math.Min(running, 2);
				return (naps[n], n switch { 0 => First, 1 => Again, _ => Last });
			});
			yield return Act("Wind up", "Turn\nits key", () =>
			{
				Beat = Math.Max(Fast, Beat - 5);
				return (3f, Wound);
			});
			yield return Act("Grab", "Stop it\nby hand", () => (5f, Caught));
		}

		public override void After(int hits)
		{
			running = rested ? running + 1 : 0;
			if (!rested)
				Beat = Math.Max(Fast, Beat - 4);
			rested = false;
		}

		public override IEnumerable<(string, int, int)> Words(string name) => new[] { Awake, Once, Twice }.Select(l => Said(l, name, 2)).Append(Said("* {0} is getting sleepy.", name, 1)).Append(Said("* {0} is getting faster.", name, 1))
			.Concat(new[] { First, Again, Last, Wound, Caught }.Select(l => Said(l, name))).Concat(Named("Rest", "Do nothing\nat all")).Concat(Named("Wind up", "Turn\nits key")).Concat(Named("Grab", "Stop it\nby hand"));
	}
}
