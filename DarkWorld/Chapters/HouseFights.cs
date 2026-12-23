using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using MercyMode.Battle.Encounters;
using Terraria;

namespace MercyMode.DarkWorld.Chapters
{
	// How each of the Empty House's people is spared. Every one of them asks for something else, out of what they are.

	/// <summary>Settley's a chair: he wants them to sit. Whoever sits has a smaller box to dodge in, and smaller each time.</summary>
	public sealed class SitRule : SpareRule
	{
		private static readonly string[] pats =
		{
			"* {0} pats the seat.\n* (It's a small seat.)", "* {0} says you're nearly sitting properly. Elbows in.", "* {0} says a guest takes up no room at all. Once more.",
		};
		private const string Sat = "* You sit down on {0}. He goes very still. (There isn't much room to dodge.)", Up = "* You offer to stand. {0} says THAT'S how it started.";
		private static readonly float[] seat = { 0.84f, 0.72f, 0.62f };
		private int times;
		private bool sitting;

		public override string Line => pats[Math.Min(times, 2)];
		public override string Short => "* {0} pats the seat.";
		public override string Answer => "Sit";
		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Sit", "Less room\nto dodge", () =>
			{
				sitting = true;
				times++;
				return (34f, Sat);
			});
			yield return Act("Stand", "Stay on\nyour feet", () => (DarkEnemy.WrongAct, Up));
		}

		public override EnemyAttack Shape(EnemyAttack next)
		{
			if (sitting)
				next.Grow = seat[Math.Clamp(times - 1, 0, 2)];
			sitting = false;
			return next;
		}

		public override IEnumerable<(string, int, int)> Words(string name) => pats.Select(p => Said(p, name, 2)).Append(Said(Short, name, 1)).Append(Said(Sat, name)).Append(Said(Up, name))
			.Concat(Named("Sit", "Less room\nto dodge")).Concat(Named("Stand", "Stay on\nyour feet"));
	}

	/// <summary>Unblink holds a staring contest. A stare only counts if nothing hits them before his turn's over: a hit is a blink.</summary>
	public sealed class StareRule : SpareRule
	{
		private const string Start = "* {0} wants a staring match.\n* (A hit counts as a blink.)", Won = "* You didn't blink. {0}'s eye is watering.", Lost = "* You got hit. You blinked!\n* {0} writes it down.",
			Over = "* {0}: Behind you! Look!\n* (It's a trick.)", Stare = "* You stare at {0}. {0} stares at you.\n* (Don't get hit.)", Look = "* You look. It's a coat stand.\n* {0} says that's one to him.";
		private bool staring;
		private string now = Start;

		public override string Line => now;
		public override string Short => "* {0} is staring.";
		public override string Answer => "Stare";
		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Stare", "Then don't\nget hit", () =>
			{
				staring = true;
				return (0f, Stare);
			});
			yield return Act("Look away", "Have a\nlook", () => (0f, Look));
		}

		public override void After(int hits)
		{
			if (staring)
				Give(hits == 0 ? 34f : 9f);
			now = !staring ? Over : hits == 0 ? Won : Lost;
			staring = false;
		}

		public override IEnumerable<(string, int, int)> Words(string name) => new[] { Start, Won, Lost, Over }.Select(l => Said(l, name, 2)).Append(Said(Short, name, 1)).Append(Said(Stare, name)).Append(Said(Look, name))
			.Concat(Named("Stare", "Then don't\nget hit")).Concat(Named("Look away", "Have a\nlook"));
	}

	/// <summary>Lady Clasp shows them her stock, by throwing it. Then she asks what it was, or what it was before that.</summary>
	public sealed class BrowseRule : SpareRule
	{
		private static readonly string[] wares = { "Teeth", "Coins", "Chests" };
		private const string First = "* {0}: Browse, darling! Then tell me what you've SEEN.", Just = "* {0}: Well, darling? What did I just show you?", Before = "* {0}: And what did I show you BEFORE that one, darling?",
			Good = "* You name it. {0} is thrilled. Nobody ever looks at the stock.", Bad = "* {0}: THAT? I never. You weren't even LOOKING.", Early = "* {0}: I haven't shown you a thing yet, darling.";
		private readonly List<int> shown = new();
		private bool before;

		/// <summary>What she throws next: any of them, so there's something to keep in mind.</summary>
		internal int Next()
		{
			int n;
			do
				n = Main.rand.Next(wares.Length);
			while (shown.Count > 0 && shown[^1] == n);
			shown.Add(n);
			return n;
		}

		public override void After(int hits) => before = shown.Count >= 2 && Main.rand.NextBool();

		public override string Line => shown.Count == 0 ? First : before ? Before : Just;
		public override string Short => "* {0} asks what you saw.";
		public override string Answer => shown.Count == 0 ? null : wares[shown[before ? ^2 : ^1]];
		public override IEnumerable<ActOption> Acts() => wares.Select(w => Act(w, "Say it\nwas that", () => shown.Count == 0 ? (0f, Early) : w == Answer ? (34f, Good) : (DarkEnemy.WrongAct, Bad)));

		public override IEnumerable<(string, int, int)> Words(string name) => new[] { First, Just, Before }.Select(l => Said(l, name, 2)).Append(Said(Short, name, 1)).Concat(new[] { Good, Bad, Early }.Select(l => Said(l, name)))
			.Concat(wares.SelectMany(w => Named(w, "Say it\nwas that")));
	}

	/// <summary>In the middle of the auction they're the lot, a piece at a time, and they buy themselves back with TP: near misses and DEFEND.</summary>
	public sealed class BidRule : SpareRule
	{
		private static readonly (string part, int price)[] lots = { ("your shoe", 16), ("your nose", 24), ("your voice", 32), ("the rest", 40) };
		private const string Sold = "* SOLD, to yourself! {0} looks oddly proud.", Haggled = "* You say you're worth less.\n* {0} is hurt on your behalf.", Asks = "* Going for {2} TP: {1}!\n* (DEFEND saves up TP.)";

		private (string part, int price) Lot => lots[Math.Clamp((int)(Who.Mercy / 25f + 0.01f), 0, 3)];
		private static string Ask((string part, int price) lot) => Asks.Replace("{1}", lot.part).Replace("{2}", lot.price.ToString());

		public override string Line => Ask(Lot);
		public override string Short => "* {0} is taking bids.";
		public override string Answer => Main.LocalPlayer.GetModPlayer<MercyPlayer>().TP >= Lot.price ? "Bid" : null;
		public override IEnumerable<ActOption> Acts()
		{
			ActOption bid = Act("Bid", "Buy it\nback", () => (25f, Sold));
			bid.TPCost = Lot.price;
			yield return bid;
			yield return Act("Haggle", "Talk it\ndown", () => (0f, Haggled));
		}

		public override IEnumerable<(string, int, int)> Words(string name) => lots.Select(l => Said(Ask(l), name, 2)).Append(Said(Short, name, 1)).Append(Said(Sold, name)).Append(Said(Haggled, name))
			.Concat(Named("Bid", "Buy it\nback")).Concat(Named("Haggle", "Talk it\ndown"));
	}

	/// <summary>Mr. Knocks has two knock knock jokes and nobody's ever let him finish. A wrong word and he starts that one again.</summary>
	public sealed class JokeRule : SpareRule
	{
		private static readonly (string who, string end)[] jokes =
		{
			("Doris.", "Doris locked. That's why I'm knocking."), ("Justin.", "Justin time for dinner! I hope!"), ("Harry.", "Harry up! It's cold out here!"), ("Ivor.", "Ivor sore hand from all the knocking."),
		};
		private const string Hello = "* {0}: Knock knock.", Again = "* {0}: No, no. From the top. Knock knock.", Second = "* {0}: I've got ANOTHER one! Knock knock.", Last = "* {0}: Me.\n* (It isn't a joke, this one.)";
		private static readonly string[] acts = { "Who's it", "Who, who", "Laugh", "Come in" };
		private static readonly string[] about = { "Ask who's\nthere", "Ask ...\nwho?", "Laugh at\nthe joke", "Just let\nhim in" };
		private static readonly string[] good = { "* You ask who's there. {0} straightens his tie.", "* You ask which one. {0} is shaking. It's nearly the end.", "* You laugh. {0} has waited forty years for that. So has the joke.", "* You say come in. {0} looks at his door. Then he puts it down." };
		private const string Bad = "* {0}: You've got to do it PROPERLY.\n* (He starts that one again.)";
		private readonly int joke = Main.rand.Next(4);
		private int step;
		private bool again;

		public override string Line => step switch
		{
			0 => again ? Again : Hello,
			3 => again ? Again : Second,
			1 => "* {0}: " + jokes[joke].who,
			2 => "* {0}: " + jokes[joke].end,
			4 => Last,
			_ => "* {0}: I live here. I used to. Is that all right?",
		};
		public override string Short => "* {0} is telling a joke.";
		private int Right => step switch { 5 => 3, _ => step % 3 };
		public override string Answer => acts[Right];
		public override IEnumerable<ActOption> Acts() => acts.Select((a, i) => Act(a, about[i], () =>
		{
			if (i != Right)
			{
				step = step / 3 * 3;
				again = true;
				return (0f, Bad);
			}
			// (Telling the same bit again earns nothing new)
			float worth = Math.Max(0f, new[] { 14f, 28f, 48f, 62f, 76f, 100f }[step] - Who.Mercy);
			step = Math.Min(5, step + 1);
			again = false;
			return (worth, good[i]);
		}));

		public override IEnumerable<(string, int, int)> Words(string name)
		{
			foreach (string l in jokes.SelectMany(j => new[] { "* {0}: " + j.who, "* {0}: " + j.end }).Concat(new[] { Hello, Again, Second, Last, "* {0}: I live here. I used to. Is that all right?" }))
				yield return Said(l, name, 2);
			yield return Said(Short, name, 1);
			foreach (string l in good.Append(Bad))
				yield return Said(l, name);
			for (int i = 0; i < acts.Length; i++)
				foreach (var w in Named(acts[i], about[i]))
					yield return w;
		}
	}

	/// <summary>
	/// The king can't stop hopping. They whistle for one of the portraits, and when it looks into the box everything stops:
	/// whoever keeps still isn't seen, and he is.
	/// </summary>
	public sealed class GazeRule : SpareRule
	{
		private const string Start = "* The king can't stop hopping.\n* (A portrait's asleep up there.)", Seen = "* Seen! {0} moved first!\n* The king looks at his feet.", Missed = "* It only saw YOU move.\n* {0} is acting innocent.", Asleep = "* The portrait's asleep again.\n* (It'd come if you whistled.)",
			Whistle = "* You whistle. One eye opens.\n* (When it LOOKS, keep dead still.)", Ham = "* You throw the king a ham. He catches it. He's still hopping.";
		private const int Looks = 3;
		private bool awake;
		private int still;
		private string now = Start;

		public override string Line => now;
		public override string Short => "* {0}'s king is hopping.";
		public override string Answer => "Whistle";
		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Whistle", "Wake the\nportrait", () =>
			{
				awake = true;
				return (0f, Whistle);
			});
			yield return Act("Ham", "Feed the\nking", () => (DarkEnemy.WrongAct, Ham));
		}

		public override EnemyAttack Shape(EnemyAttack next)
		{
			if (!awake)
				return next;
			still = 0;
			return new Gazed(next, Looks, kept =>
			{
				if (!kept)
					return;
				still++;
				Give(9f);
			});
		}

		public override void After(int hits)
		{
			now = !awake ? Asleep : still > 0 ? Seen : Missed;
			awake = false;
		}

		public override IEnumerable<(string, int, int)> Words(string name) => new[] { Start, Seen, Missed, Asleep }.Select(l => Said(l, name, 2)).Append(Said(Short, name, 1)).Append(Said(Whistle, name)).Append(Said(Ham, name))
			.Concat(Named("Whistle", "Wake the\nportrait")).Concat(Named("Ham", "Feed the\nking"));
	}

	/// <summary>Old Tock keeps a timetable: he says what's NEXT, and it's due one turn later, when he's already on to the one after.</summary>
	public sealed class TimetableRule : SpareRule
	{
		private static readonly (string act, string about, string next, string good)[] times =
		{
			("Soup", "Serve the\nsoup", "the soup", "* The soup, on the stroke! {0} checks himself. He's RIGHT."),
			("Wind", "Turn the\nkey", "his winding", "* You turn the key in {0}'s back. Nobody has since you moved in."),
			("Listen", "Hear\nhim out", "a word with you", "* You listen. All of it. Every evening. {0} loses count, and lets it go."),
		};
		private const string First = "* NEXT turn: {1}!\n* (Nothing's due yet.)", Then = "* And next: {1}!\n* (What was due NOW?)", Early = "* {0}: Not YET. I only said what's NEXT.", Wrong = "* {0}: That's not what's due. He tuts, eleven times.";
		private readonly List<int> plan = new();

		/// <summary>What's called out in a turn, for the one after it.</summary>
		private int Called(int turn)
		{
			while (plan.Count <= turn)
			{
				int n = Main.rand.Next(times.Length);
				if (plan.Count == 0 || plan[^1] != n)
					plan.Add(n);
			}
			return plan[turn];
		}

		public override string Line => (Who.Turn == 0 ? First : Then).Replace("{1}", times[Called(Who.Turn)].next);
		public override string Short => "* {0} calls the next thing.";
		public override string Answer => Who.Turn == 0 ? null : times[Called(Who.Turn - 1)].act;
		public override IEnumerable<ActOption> Acts() => times.Select(t => Act(t.act, t.about, () => Who.Turn == 0 ? (0f, Early) : t.act == Answer ? (20f, t.good) : (0f, Wrong)));

		public override IEnumerable<(string, int, int)> Words(string name) => times.SelectMany(t => new[] { Said(First.Replace("{1}", t.next), name, 2), Said(Then.Replace("{1}", t.next), name, 2), Said(t.good, name) }.Concat(Named(t.act, t.about)))
			.Append(Said(Short, name, 1)).Append(Said(Early, name)).Append(Said(Wrong, name));
	}
}
