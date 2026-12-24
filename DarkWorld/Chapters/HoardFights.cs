using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using MercyMode.Battle.Encounters;
using Terraria.ID;

namespace MercyMode.DarkWorld.Chapters
{
	// How each of the bank's people is spared.

	/// <summary>Mr. Silver at his counter: there are ninety-nine of them in there, and everybody wants a turn. Nobody twice before everybody once.</summary>
	public sealed class TurnsRule : SpareRule
	{
		private static readonly (string name, string description, string line)[] parts =
		{
			("Hat", "Talk to\nthe hat", "* You talk to the hat. Six coppers up there say it's drafty."),
			("Arms", "Shake\nhis hand", "* You shake his hand. It's thirty coppers. They all shake back."),
			("Legs", "Praise\nthe legs", "* You praise the legs. They've never been noticed. They do a bit of tap."),
			("Buttons", "Say hi to\nthe middle", "* You say hello to the middle. It's dark in there. It says hello back."),
		};
		private const string First = "* They ALL want to talk to you.\n* (One at a time. No favourites.)", More = "* The coat's whispering. Somebody\nhasn't had a turn yet.", Last = "* One corner of {0} has gone\nvery quiet.",
			Again = "* They've HAD their turn! The rest of {0} rattles.", Brief = "* {0} wants turns.";
		private readonly HashSet<string> had = new();

		public override string Line => had.Count switch { 0 => First, 3 => Last, _ => More };
		public override string Short => Brief;
		public override string Answer => parts.First(p => !had.Contains(p.name)).name;
		public override IEnumerable<ActOption> Acts() => parts.Select(p => Act(p.name, p.description, () => had.Add(p.name) ? (26f, p.line) : (DarkEnemy.WrongAct, Again)));

		public override EnemyAttack Shape(EnemyAttack next)
		{
			// (If it took a wrong one or two, they can still have another round of it)
			if (had.Count == parts.Length)
				had.Clear();
			return next;
		}

		public override IEnumerable<(string, int, int)> Words(string name) => new[] { First, More, Last }.Select(l => Said(l, name, 2)).Append(Said(Brief, name, 1)).Append(Said(Again, name))
			.Concat(parts.SelectMany(p => Named(p.name, p.description).Append(Said(p.line, name))));
	}

	/// <summary>
	/// Sgt. Snout's coin is in among the bullets. It's the one with a frame round it, and it doesn't hurt: touch it, and
	/// give it back.
	/// </summary>
	public sealed class CoinRule : SpareRule
	{
		private const string Lost = "* {0} dropped her coin!\n* (It's in a frame. It won't hurt.)", Have = "* (You've got {0}'s coin.)\n* (It's warm.)", Brief = "* {0} lost her coin.",
			Back = "* You hold it out. {0} snatches it. Then she says thank you. Then she drops it.", Mine = "* You put it in your pocket. {0} can hear it in there.",
			Look = "* You both look under things. It isn't there, but it's nice to have company.", NoCoin = "* You hold out nothing. {0} looks at it for a long time.";
		private bool have;

		public override string Line => have ? Have : Lost;
		public override string Short => Brief;
		public override string Answer => have ? "Give back" : "Search";
		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Give back", "If you\nhave it", () =>
			{
				bool had = have;
				have = false;
				return had ? (34f, Back) : (0f, NoCoin);
			});
			yield return Act("Search", "Look for\nit too", () => have ? (0f, Mine) : (9f, Look));
		}

		public override EnemyAttack Shape(EnemyAttack next) => have ? next : new Dropped(next, () => have = true);

		public override IEnumerable<(string, int, int)> Words(string name) => new[] { Lost, Have }.Select(l => Said(l, name, 2)).Append(Said(Brief, name, 1)).Concat(new[] { Back, Mine, Look, NoCoin }.Select(l => Said(l, name)))
			.Concat(Named("Give back", "If you\nhave it")).Concat(Named("Search", "Look for\nit too"));
	}

	/// <summary>An attack with somebody's coin rolling about in it, in a white frame, to be picked up.</summary>
	public sealed class Dropped : EnemyAttack
	{
		private readonly EnemyAttack inner;
		private readonly Action found;

		public Dropped(EnemyAttack inner, Action found)
		{
			(this.inner, this.found) = (inner, found);
			(Duration, FullScreen, Grow, Soul, Scripted, WaitForBullets) = (inner.Duration, inner.FullScreen, inner.Grow, inner.Soul, inner.Scripted, inner.WaitForBullets);
		}

		public override void Update(BattleSystem battle, int tick)
		{
			inner.Update(battle, tick);
			if (tick != 24)
				return;
			Rectangle box = battle.Box;
			// It comes in on the side they aren't on, low enough for a SOUL that jumps
			int way = battle.SoulCenter.X > box.Center.X ? 1 : -1;
			Bullet coin = Shots.Item(ItemID.GoldCoin, new Vector2(way > 0 ? box.Left + 16 : box.Right - 16, box.Bottom - 26), new Vector2(way * 0.9f, 0f), 1.8f, 0f, new Vector2(16f));
			coin.Harmful = false;
			coin.OnUpdate += b =>
			{
				if (b.Position.X < box.Left + 14 && b.Velocity.X < 0f || b.Position.X > box.Right - 14 && b.Velocity.X > 0f)
					b.Velocity.X = -b.Velocity.X;
				if (Vector2.Distance(b.Position, battle.SoulCenter) > 20f)
					return;
				b.Dead = true;
				AttackSfx.Appear();
				found();
			};
			coin.OnDraw = b =>
			{
				b.DrawSprite();
				// Four corners
				float half = 15f + b.Age / 14 % 2 * 2f;
				foreach (int x in new[] { -1, 1 })
					foreach (int y in new[] { -1, 1 })
					{
						DrDraw.Rect(b.Position.X + x * half - (x > 0 ? 7f : 0f), b.Position.Y + y * half - (y > 0 ? 2f : 0f), 7f, 2f, Color.White);
						DrDraw.Rect(b.Position.X + x * half - (x > 0 ? 2f : 0f), b.Position.Y + y * half - (y > 0 ? 7f : 0f), 2f, 7f, Color.White);
					}
			};
			battle.Spawn(coin);
		}
	}

	/// <summary>
	/// Last Sip wants to know that this is the emergency. Real scratches count, the more the better; or they limp, and
	/// then they have to keep that up for a whole turn.
	/// </summary>
	public sealed class HurtRule : SpareRule
	{
		private const string First = "* {0} looks you over, hoping.\n* (You look fine. It's a shame.)", Bad = "* {0} can't take its eyes off\nyour HP. It's so excited.", Limped = "* {0}: You're LIMPING?\nSince when? How BAD is it?",
			Brief = "* {0} hopes you're hurt.", Limp = "* You limp. {0} gasps. (Your SOUL's slow till you've dodged this.)", Fine = "* You show {0} your worst scratch. It's not much of one.",
			Good = "* You show {0} where it hurts. It hurts everywhere. {0} is over the moon.", Still = "* You limp on the other leg. {0} noticed.";
		private bool limping, last;

		private static float Hurt => 1f - Terraria.Main.LocalPlayer.statLife / (float)Math.Max(1, Terraria.Main.LocalPlayer.statLifeMax2);

		public override string Line => last ? Limped : Hurt > 0.5f ? Bad : First;
		public override string Short => Brief;
		public override string Answer => last ? "Show" : "Limp";
		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Show", "Where it\nhurts", () =>
			{
				// (Somebody who limps gets believed)
				float worth = 6f + 40f * Hurt + (last ? 18f : 0f);
				last = false;
				return (worth, worth > 22f ? Good : Fine);
			});
			yield return Act("Limp", "Slow SOUL\nthis turn", () =>
			{
				if (last)
					return (0f, Still);
				limping = true;
				return (0f, Limp);
			});
		}

		public override EnemyAttack Shape(EnemyAttack next)
		{
			next.Limp = limping;
			return next;
		}

		public override void After(int hits)
		{
			last = limping;
			if (limping)
				Give(22f);
			limping = false;
		}

		public override IEnumerable<(string, int, int)> Words(string name) => new[] { First, Bad, Limped }.Select(l => Said(l, name, 2)).Append(Said(Brief, name, 1)).Concat(new[] { Limp, Fine, Good, Still }.Select(l => Said(l, name)))
			.Concat(Named("Show", "Where it\nhurts")).Concat(Named("Limp", "Slow SOUL\nthis turn"));
	}

	/// <summary>
	/// Turnkey has to be turned all the way round: four quarters, the same way every time, whatever he says about it. When
	/// something catches he's held where he is. Anything else costs him a quarter.
	/// </summary>
	public sealed class QuarterRule : SpareRule
	{
		private static readonly string[] begs =
		{
			"* {0} asks which way you turn a\nkey. (He'd rather not know.)", "* {0}: That's far enough!\nTry the OTHER way!", "* {0}: The other way's nicer!\nEverybody says so!", "* {0}: Not the last one!\nGo back! Go BACK!",
		};
		private const string Catch = "* (Click. Something's caught.)\n* (Don't force it.)", Brief = "* {0} is half turned.", Good = "* A quarter turn. {0} squeaks. It's a good squeak.", First = "* You turn {0} a quarter. He opens one eye. He's still here.",
			Wrong = "* You turn him back a quarter. {0} thanks you. (That's not getting anywhere.)", Force = "* You force it. {0} yelps, and springs back a quarter.", Held = "* You hold him there. Click. It lets go by itself.", Idle = "* You hold {0}. He says that's quite enough holding.";
		private int way, quarters;
		private bool caught, was;

		public override string Line => caught ? Catch : begs[Math.Clamp(quarters, 0, 3)];
		public override string Short => Brief;
		public override string Answer => caught ? "Hold" : way < 0 ? "Left" : "Right";

		private (float, string) Turn(int to)
		{
			if (caught)
			{
				Slip();
				return (-20f, Force);
			}
			if (quarters > 0 && to != way)
			{
				Slip();
				return (-20f, Wrong);
			}
			way = to;
			quarters++;
			return (24f, quarters == 1 ? First : Good);
		}

		private void Slip() => (quarters, caught) = (Math.Max(0, quarters - 1), false);

		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Left", "A quarter\nturn", () => Turn(-1));
			yield return Act("Right", "A quarter\nturn", () => Turn(1));
			yield return Act("Hold", "Right where\nhe is", () =>
			{
				if (!caught)
					return (0f, Idle);
				(caught, was) = (false, true);
				return (14f, Held);
			});
		}

		public override void After(int hits)
		{
			// Once, half way round
			if (quarters == 2 && !was)
				caught = true;
		}

		public override IEnumerable<(string, int, int)> Words(string name) => begs.Append(Catch).Select(l => Said(l, name, 2)).Append(Said(Brief, name, 1)).Concat(new[] { Good, First, Wrong, Force, Held, Idle }.Select(l => Said(l, name)))
			.Concat(Named("Left", "A quarter\nturn")).Concat(Named("Hold", "Right where\nhe is"));
	}

	/// <summary>
	/// Mr. Brimful's lid comes up by itself when nobody's looking. When it's open there's nothing in there, and they can drop
	/// a copper in. Teeth aren't a lid: they look away from those too. Whoever stares at him gets nowhere.
	/// </summary>
	public sealed class LidRule : SpareRule
	{
		private enum Lid { Shut, Crack, Teeth, Open }
		private static readonly Lid[][] rounds = { new[] { Lid.Shut, Lid.Open }, new[] { Lid.Shut, Lid.Crack, Lid.Open }, new[] { Lid.Shut, Lid.Teeth, Lid.Open } };
		private static readonly string[] states =
		{
			"* {0}'s lid is shut tight.\n* (He's checking if you're looking.)", "* {0}'s lid is up a crack.\n* (It echoes in there.)", "* {0} is showing you his teeth.\nAll of them.", "* {0} has forgotten his lid.\nIt's wide open. It's all dark.",
		};
		private static readonly string[] drops =
		{
			"* You drop a copper in. It rattles all the way down. {0} holds very still.", "* You drop one in. Clink. There was something in there for it to clink on.", "* You drop one in. {0} doesn't slam. He listens for a long time.",
		};
		private const string Brief = "* {0} minds his lid.", Away = "* You look at the ceiling. It's a nice ceiling. Something creaks.", Snap = "* You look right at it. SNAP. {0} says there's nothing to see. Then he says there's LOTS.",
			Bitten = "* You hold a copper out. SNAP. {0} says he's FULL, thank you.", Shy = "* You look away. When you look back, {0} has shut it, and is whistling.";
		private int round, step;

		private Lid Now => rounds[Math.Min(round, 2)][step];
		public override string Line => states[(int)Now];
		public override string Short => Brief;
		public override string Answer => Now == Lid.Open ? "Drop in" : "Look away";
		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Look away", "Give him\na minute", () =>
			{
				if (Now == Lid.Open)
				{
					step = 0;
					return (0f, Shy);
				}
				step++;
				return (3f, Away);
			});
			yield return Act("Look in", "What's he\ngot?", () =>
			{
				step = 0;
				return (0f, Snap);
			});
			yield return Act("Drop in", "One of your\ncoppers", () =>
			{
				if (Now != Lid.Open)
				{
					step = 0;
					return (0f, Bitten);
				}
				(round, step) = (round + 1, 0);
				return (30f, drops[Math.Min(round - 1, 2)]);
			});
		}

		public override IEnumerable<(string, int, int)> Words(string name) => states.Select(l => Said(l, name, 2)).Append(Said(Brief, name, 1)).Concat(drops.Concat(new[] { Away, Snap, Bitten, Shy }).Select(l => Said(l, name)))
			.Concat(Named("Look away", "Give him\na minute")).Concat(Named("Look in", "What's he\ngot?")).Concat(Named("Drop in", "One of your\ncoppers"));
	}

	/// <summary>
	/// The ninety-nine vote on whether to go out or home, best of three, and somebody has to call it at the right moment. A
	/// speech wins some over, and so does lunch, but not the same thing twice running. When nobody can be moved any more
	/// it's 49 to 49, and one of them's asleep.
	/// </summary>
	public sealed class VoteRule : SpareRule
	{
		private static readonly int[] starts = { 46, 40, 49 };
		private const string Count = "* OUT has {0}. HOME has {1}.\n", Brief = "* {0} are voting.", Nap = "* (71 is asleep.)", Stuck = "* (Nobody's moving. 71's asleep.)", Awake = "* (71 is up. It wants to go OUT.)",
			Speech = "* You make a speech about the sky. Seven of them hadn't heard of it.", Lunch = "* You promise lunch. There's a stir in the left sleeve.", Bored = "* You say it again. Some of them were asleep the first time, too.",
			Set = "* Nobody's listening. They've all made up their minds.", Carried = "* All those in favour... It's OUT! {0} cheer and boo.", Lost = "* All those in favour... It's HOME. Somebody says best of three. AGAIN.",
			Tie = "* It's a tie. They all look at 71.", Wake = "* You knock on 71. It votes OUT. It thinks there's lunch.", Early = "* You knock on 71. It votes for lunch. That's not one of the two.";
		private int won, votes = starts[0];
		private string last;
		private bool woken;

		private bool Final => won >= 2;
		private int Home => 98 - votes + (woken ? 1 : 0);

		public override string Line => string.Format(Count, votes, Home) + (woken ? Awake : Final ? Stuck : Nap);
		public override string Short => Brief;
		public override string Answer => votes > Home ? "Call it" : Final ? "Wake 71" : last == "Speech" ? "Lunch" : "Speech";

		private (float, string) Sway(string what, string line)
		{
			if (Final)
				return (0f, Set);
			bool again = last == what;
			last = what;
			votes = Math.Clamp(votes + (again ? -4 : 7), 20, 78);
			return (again ? 0f : 3f, again ? Bored : line);
		}

		public override IEnumerable<ActOption> Acts()
		{
			yield return Act("Speech", "Say what's\nout there", () => Sway("Speech", Speech));
			yield return Act("Lunch", "Promise\nlunch", () => Sway("Lunch", Lunch));
			yield return Act("Wake 71", "Knock on\nthe coat", () =>
			{
				if (!Final || woken)
					return (0f, Early);
				(woken, votes) = (true, 50);
				return (5f, Wake);
			});
			yield return Act("Call it", "Count the\nhands", () =>
			{
				bool carried = votes > Home, tie = votes == Home;
				if (tie)
					return (0f, Tie);
				if (carried)
					won++;
				(votes, last) = (starts[Math.Min(won, 2)], null);
				return carried ? (won >= 3 ? 100f : 28f, Carried) : (0f, Lost);
			});
		}

		public override IEnumerable<(string, int, int)> Words(string name)
		{
			foreach (string more in new[] { Nap, Stuck, Awake })
				yield return Said(string.Format(Count, 49, 49) + more, name, 2);
			yield return Said(Brief, name, 1);
			foreach (string line in new[] { Speech, Lunch, Bored, Set, Carried, Lost, Tie, Wake, Early })
				yield return Said(line, name);
			foreach (var (act, description) in new[] { ("Speech", "Say what's\nout there"), ("Lunch", "Promise\nlunch"), ("Wake 71", "Knock on\nthe coat"), ("Call it", "Count the\nhands") })
				foreach (var w in Named(act, description))
					yield return w;
		}
	}

	/// <summary>All of Mr. Silver, in one coat, and not one of him agrees. The boss of the night job.</summary>
	public class CrewEnemy : DarkEnemy
	{
		protected override string Arrival => "* THE 99 can't agree!";
		protected override string CheckText => "* Nine years of digging. The only money in this whole bank.";
		protected override string[] Bubbles => Npc is { active: true } && Mercy >= 100f
			? new[] { "Motion carried!", "Who's got the legs?" }
			: new[] { "[shake]ORDER![/shake]", "Point of order!", "OUT! OUT!", "HOME! It's warm!", "Is it lunch?", "Recount!" };
		protected override SpareRule MakeRule() => new VoteRule();

		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			// One side comes across the floor, and then the other
			() => new CrossTheFloor((p, v) => TheHoard.Coin(ItemID.CopperCoin, p, v), Hard ? 34 : 44).Lasting(TurnTicks),
			() => new Combo(TurnTicks,
				new CoinTopple((p, v) => TheHoard.Coin(ItemID.CopperCoin, p, v), Hard ? 84 : 104),
				new Bouncers((p, v) => TheHoard.Coin(ItemID.CopperCoin, p, v), Hard ? 50 : 66)),
			// (Spoons)
			() => new LaneDash((p, v) => DarkShots.Pixel(p, v, new Color(216, 124, 80), 9f), Hard ? 38 : 50) { Speed = Hard ? 7.4f : 6.4f, AllowVertical = true }.Lasting(TurnTicks),
			() => new Converge((p, v) => TheHoard.Coin(ItemID.CopperCoin, p, v), Hard ? 50 : 64) { Count = Hard ? 10 : 8, Speed = 3.2f }.Lasting(TurnTicks));
	}
}
