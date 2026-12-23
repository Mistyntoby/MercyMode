using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using MercyMode.Battle.Encounters;

namespace MercyMode.DarkWorld.Chapters
{
	// How each of Cold Storage's people is spared, out of what they are. Miss Keepsake has three ways, one a map.

	/// <summary>
	/// Tagsby can't let anybody stay without a tag. Theirs comes down between all the others: it has to be caught, and it only
	/// counts for much if the form was filled in first.
	/// </summary>
	public sealed class TagRule : SpareRule
	{
		private const string Start = "* {0}: No tag, no visit!\n* (Yours has a BLUE stamp.)", Next = "* {0}: Lovely. Now one for your HAT.", Third = "* {0}: And one for luck. That's not a RULE, that's just nice.",
			Missed = "* {0}: You DROPPED it.\n* (Catch the BLUE stamp.)", Loose = "* {0}: Caught it! Where's the FORM? It's hardly worth a thing.",
			Filled = "* You fill in the form. Reason for visit: visiting.\n* {0} stamps something blue.", Lost = "* You say you lost it. {0} says that's what they ALL say, and then they melt.";
		private bool form, caught;
		private int worn;
		private string now = Start;

		public override string Line => now;
		public override string Short => "* {0} has a tag for you.";
		public override string Answer => "Fill in";
		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Fill in", "Then catch\nyour tag", () =>
			{
				form = true;
				return (8f, Filled);
			});
			yield return Act("Excuse", "Say you\nlost it", () => (0f, Lost));
		}

		public override EnemyAttack Shape(EnemyAttack next)
		{
			caught = false;
			return new Handed(next, () => caught = true);
		}

		public override void After(int hits)
		{
			if (caught)
				Give(form ? 26f : 10f);
			now = !caught ? Missed : !form ? Loose : ++worn == 1 ? Next : Third;
			form = false;
		}

		public override IEnumerable<(string, int, int)> Words(string name) => new[] { Start, Next, Third, Missed, Loose }.Select(l => Said(l, name, 2)).Append(Said(Short, name, 1)).Append(Said(Filled, name)).Append(Said(Lost, name))
			.Concat(Named("Fill in", "Then catch\nyour tag")).Concat(Named("Excuse", "Say you\nlost it"));
	}

	/// <summary>
	/// Flinka wants a hug, and it was four seconds that did it. So: four turns in a row, whatever she says in the third one.
	/// Whoever does anything else has let go.
	/// </summary>
	public sealed class HugRule : SpareRule
	{
		private static readonly string[] counts =
		{
			"* {0} is holding out both arms, and backing away.", "* {0}: One! That's plenty, that's lots, you can let go now!", "* {0}: Two! Are you dripping? Is that you? Let go, let go!", "* {0}: Three, and it was four, don't let it get to four!",
		};
		private static readonly string[] holds =
		{
			"* You hug her. It's like a loaf of bread. She counts.", "* You hold on. She hasn't breathed out yet.", "* You hold on. Her ears are over your eyes. It's very dark and very warm.", "* Four. You're still there. She counts it again to be sure. Four.",
		};
		private static readonly float[] worth = { 10f, 30f, 60f, 100f };
		private const string Dropped = "* {0}: See, everyone lets go, it's fine, it's what I'd do.", Told = "* You tell her you're not made of snow. She'd heard that one before.";
		private int held;
		private bool now, dropped;

		/// <summary>They're in her arms: it's a tight place to be.</summary>
		public bool Close => now;
		public int Seconds => held;
		public override string Line => dropped ? Dropped : counts[Math.Min(held, 3)];
		public override string Short => "* {0} wants a hug. She doesn't.";
		public override string Answer => "Hold on";
		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Hold on", "Don't let\ngo of her", () =>
			{
				(now, dropped) = (true, false);
				float more = Math.Max(0f, worth[Math.Min(held, 3)] - Who.Mercy);
				string line = holds[Math.Min(held, 3)];
				held = Math.Min(4, held + 1);
				return (more, line);
			});
			yield return Act("Reassure", "Just say\nit's fine", () => (0f, Told));
		}

		public override void After(int hits)
		{
			if (!now)
				(dropped, held) = (held > 0 || dropped, 0);
			now = false;
		}

		public override IEnumerable<(string, int, int)> Words(string name) => counts.Append(Dropped).Select(l => Said(l, name, 2)).Append(Said(Short, name, 1)).Concat(holds.Append(Told).Select(l => Said(l, name)))
			.Concat(Named("Hold on", "Don't let\ngo of her")).Concat(Named("Reassure", "Just say\nit's fine"));
	}

	/// <summary>
	/// Drifton trails off. He isn't done when he does: three dots, and he wants a quiet turn. A full stop, and he wants to know
	/// that somebody was listening.
	/// </summary>
	public sealed class ListenRule : SpareRule
	{
		private static readonly string[] says =
		{
			"* {0}: I had a brother, he...\n* (Not done. DEFEND: listen.)", "* {0}: ...ran. Everywhere. Even in the house.", "* {0}: I used to tell him, slow down, or you'll...", "* {0}: ...melt. It's only a thing you say.", "* {0}: And then one day he...", "* {0}: ...did.",
		};
		private static readonly float[] worth = { 12f, 28f, 44f, 62f, 80f, 100f };
		private const string Nods = "* You nod. {0} holds the umbrella over you as well, for a bit.", Early = "* You nod. He wasn't finished. {0} has to find his place again.",
			Says = "* You finish it for him. It's not what he was going to say. {0} closes his mouth.";
		private int at, life;
		private bool spoke;

		private bool Done => at % 2 == 1;
		public override string Line
		{
			get
			{
				life = Who.Npc?.life ?? 0;
				return says[at];
			}
		}
		public override string Short => Done ? "* {0} has said it." : "* {0} isn't done...";
		public override string Answer => Done ? "Nod" : null;

		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Nod", "When he's\nfinished", () =>
			{
				spoke = true;
				if (!Done)
				{
					at = Math.Max(0, at - 1) / 2 * 2;
					return (0f, Early);
				}
				float more = Math.Max(0f, worth[at] - Who.Mercy);
				at = Math.Min(5, at + 1);
				return (more, Nods);
			});
			yield return Act("Finish it", "Say it\nfor him", () =>
			{
				spoke = true;
				at = at / 2 * 2;
				return (0f, Says);
			});
		}

		public override void After(int hits)
		{
			// (Being hit in the middle of a sentence counts as an interruption)
			if (!spoke && !Done && (Who.Npc == null || Who.Npc.life >= life))
			{
				Give(Math.Max(0f, worth[at] - Who.Mercy));
				at++;
			}
			spoke = false;
		}

		public override IEnumerable<(string, int, int)> Words(string name) => says.Select(l => Said(l, name, 2)).Append(Said("* {0} has said it.", name, 1)).Append(Said("* {0} isn't done...", name, 1))
			.Concat(new[] { Nods, Early, Says }.Select(l => Said(l, name))).Concat(Named("Nod", "When he's\nfinished")).Concat(Named("Finish it", "Say it\nfor him"));
	}

	/// <summary>
	/// Halfdan needs a run-up. Every step back makes his charge faster, and worth more when it comes loose; every hit costs a
	/// step. When it's enough is up to them.
	/// </summary>
	public sealed class RunUpRule : SpareRule
	{
		private static readonly string[] steps =
		{
			"* {0}: CHAAAAA- No good! I need a run at it!", "* {0}: One step! CHAAAAA-\n* (He'll be faster now.)", "* {0}: Two steps! CHAAAAAAAAAA-", "* {0}: Three steps! CHAAAAA-\n* (That's as far as he goes.)",
		};
		private static readonly float[] pays = { 3f, 18f, 44f, 72f };
		private const string Slipped = "* {0}: You're in the WAY! That's a step gone!", Back = "* You both take a step back. {0} paws the ground. There isn't any ground.",
			Loose = "* \"-AAARGE!\" you both shout. Something comes loose that wasn't ice.", Short0 = "* \"-ge,\" you say. {0} doesn't move an inch. He looks at you.";
		/// <summary>How much of a run-up he has.</summary>
		public int Steps { get; private set; }
		private bool slipped;

		public override string Line => slipped ? Slipped : steps[Steps];
		public override string Short => "* {0} has " + Steps + " steps.";
		public override string Answer => Steps < 3 ? "Back up" : "Charge";
		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Back up", "Faster, and\nworth more", () =>
			{
				Steps = Math.Min(3, Steps + 1);
				return (0f, Back);
			});
			yield return Act("Charge", "Use up his\nrun-up", () =>
			{
				(float pay, string line) = (pays[Steps], Steps == 0 ? Short0 : Loose);
				Steps = 0;
				return (pay, line);
			});
		}

		public override void After(int hits)
		{
			slipped = hits > 0 && Steps > 0;
			if (slipped)
				Steps--;
		}

		public override IEnumerable<(string, int, int)> Words(string name) => steps.Append(Slipped).Select(l => Said(l, name, 2)).Append(Said("* {0} has 3 steps.", name, 1)).Concat(new[] { Back, Loose, Short0 }.Select(l => Said(l, name)))
			.Concat(Named("Back up", "Faster, and\nworth more")).Concat(Named("Charge", "Use up his\nrun-up"));
	}

	/// <summary>
	/// The warehouse: Miss Keepsake counts touches, so they do too. Every hit is one more they got over, and what they've done
	/// upstairs counts from the start. A hand held out works as well. It takes longer, and it doesn't hurt.
	/// </summary>
	public sealed class CountRule : SpareRule
	{
		private const string None = "* {0} keeps three feet away. Her hands are behind her back.", Some = "* {0} looks for what's gone. (New touches: {1}.)",
			Counted = "* You count them out loud. Then you count your fingers. {0} counts along.", Nothing = "* There's nothing new to count. {0} nods. That's how she likes it.",
			Hand = "* You hold out your hand. {0} measures the gap. She measures it again, closer.";
		private int fresh = Math.Clamp(DarkStory.Count("touches"), 0, 4);

		private static string Look(int n) => Some.Replace("{1}", n.ToString());
		public override string Line => fresh > 0 ? Look(fresh) : None;
		public override string Short => "* {0} is counting.";
		public override string Answer => fresh > 0 ? "Count" : "Hold out";
		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Count", "Every hit\nis a touch", () =>
			{
				(float pay, string line) = fresh > 0 ? (Math.Min(44f, 11f * fresh), Counted) : (0f, Nothing);
				fresh = 0;
				return (pay, line);
			});
			yield return Act("Hold out", "Offer her\na hand", () => (13f, Hand));
		}

		public override void After(int hits) => fresh = Math.Min(9, fresh + hits);

		public override IEnumerable<(string, int, int)> Words(string name) => new[] { None, Look(9) }.Select(l => Said(l, name, 2)).Append(Said(Short, name, 1)).Concat(new[] { Counted, Nothing, Hand }.Select(l => Said(l, name)))
			.Concat(Named("Count", "Every hit\nis a touch")).Concat(Named("Hold out", "Offer her\na hand"));
	}

	/// <summary>The pond: Lumpkin's awake, and he's in the box as well, running. What she throws melts before it gets to him.</summary>
	public sealed class RaceRule : SpareRule
	{
		private const string Start = "* {0} can't take her eyes off him. He's off already.", Far = "* {0}: He's all by himself in there. Nobody's keeping up.", Near = "* {0}: He laughed. ...He's got a different laugh when it's two.",
			Not = "* LUMPKIN: Three, two, one!\n* (He goes on two.)", Go = "* You say: go! LUMPKIN has gone.\n* (Stay near him. She'd never hit him.)", Walk = "* You tell him to walk. LUMPKIN doesn't know that word. {0} does.";
		private bool racing;
		private float beside;
		private string now = Start;

		public override string Line => now;
		public override string Short => "* {0} watches him run.";
		public override string Answer => "Race him";
		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Race him", "And keep up\nwith him", () =>
			{
				racing = true;
				return (0f, Go);
			});
			yield return Act("Slow down", "Tell him\nto walk", () => (DarkEnemy.WrongAct, Walk));
		}

		public override EnemyAttack Shape(EnemyAttack next) => new Runner(next, share => beside = share) { Fast = racing };

		public override void After(int hits)
		{
			// (Two thirds of the time is as good as all of it)
			if (racing)
				Give(8f + 26f * Math.Min(1f, beside * 1.5f));
			now = !racing ? Not : beside > 0.45f ? Near : Far;
			(racing, beside) = (false, 0f);
		}

		public override IEnumerable<(string, int, int)> Words(string name) => new[] { Start, Far, Near, Not }.Select(l => Said(l, name, 2)).Append(Said(Short, name, 1)).Append(Said(Go, name)).Append(Said(Walk, name))
			.Concat(Named("Race him", "And keep up\nwith him")).Concat(Named("Slow down", "Tell him\nto walk"));
	}

	/// <summary>
	/// The staff side: the dial's in the box. Cold, and her ice is real; warm, and it's the steam. She gives in to neither of
	/// them. It has a middle.
	/// </summary>
	public sealed class DialRule : SpareRule
	{
		private const string Start = "* {0} wants the dial. It's in the box. (Touch it to turn it.)", Hot = "* {0}: Too warm. Something ran down my back, dear. My back did.", Cold = "* {0}: Too cold. Just how I like it. ...Is it how I like it?",
			Middle = "* {0}: That was neither. What do you call that, dear?", Mine = "* {0}: Give me the handle, dear. Or we'll both be sorry.",
			Shared = "* You both hold the handle.\n* (Keep the bar near the middle: half cold, half warm.)", Kept = "* You keep the handle. {0} looks at your hand on it. It's a warm hand.";
		private bool share;
		private float warm;
		private string now = Start;

		public override string Line => now;
		public override string Short => "* {0} wants the dial.";
		public override string Answer => "Share it";
		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Share it", "Aim for\nthe middle", () =>
			{
				share = true;
				return (0f, Shared);
			});
			yield return Act("Keep it", "It's your\nhandle now", () => (0f, Kept));
		}

		public override EnemyAttack Shape(EnemyAttack next) => new Dialled(next, w => warm = w);

		public override void After(int hits)
		{
			bool middle = Math.Abs(warm - 0.5f) <= Dialled.Middle;
			if (share)
				Give(middle ? 34f : 8f);
			now = !share ? Mine : middle ? Middle : warm > 0.5f ? Hot : Cold;
			(share, warm) = (false, 0f);
		}

		public override IEnumerable<(string, int, int)> Words(string name) => new[] { Start, Hot, Cold, Middle, Mine }.Select(l => Said(l, name, 2)).Append(Said(Short, name, 1)).Append(Said(Shared, name)).Append(Said(Kept, name))
			.Concat(Named("Share it", "Aim for\nthe middle")).Concat(Named("Keep it", "It's your\nhandle now"));
	}
}
