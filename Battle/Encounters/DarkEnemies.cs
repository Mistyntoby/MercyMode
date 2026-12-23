using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.DarkWorld;
using Terraria;

namespace MercyMode.Battle.Encounters
{
	/// <summary>
	/// The Dark World's enemies. Harder to spare than Terraria's: each turn something is up with them, the text says what,
	/// and only the ACT that answers it gets anywhere.
	/// </summary>
	public abstract class DarkEnemy : EnemyEncounter
	{
		/// <summary>MERCY for the ACT it needed, and for any other: four good turns, if nothing's missed.</summary>
		public const float RightAct = 27f, WrongAct = 4f;

		/// <summary>Something that's up with it (and in a few words, for when there are two), the ACT for that, and what happens then.</summary>
		protected sealed record Trouble(string Line, string Short, string Act, string Description, string Good, string Bad);

		protected abstract Trouble[] Troubles { get; }
		private readonly List<int> order = new();

		/// <summary>What's up this turn: never the same thing twice in a row.</summary>
		private Trouble Now
		{
			get
			{
				while (order.Count <= Turn)
				{
					int n = Main.rand.Next(Troubles.Length);
					if (order.Count == 0 || order[^1] != n)
						order.Add(n);
				}
				return Troubles[order[Turn]];
			}
		}

		/// <summary>The ACT that works this turn.</summary>
		internal virtual string Answer => Now.Act;

		// (Everything goes through Troubles)
		protected override (string, string, string)[] ActList => Array.Empty<(string, string, string)>();
		protected override string[] Lines => new[] { "* {0} hums." };

		private string State(bool brief = false) => Mercy >= 100f ? $"* {Name} is calm now." : string.Format(brief ? Now.Short : Now.Line, Name);

		protected abstract string Arrival { get; }
		// What's up with it is there to read from the first turn
		public override string EncounterText => Arrival + "\n" + State();
		public override string GroupEncounterText(int others) => FlavorText();

		public override string FlavorText()
		{
			// With two of them, both say what's up: whom to ACT on is picked right after
			var all = BattleSystem.Instance.Encounters.OfType<DarkEnemy>().Where(e => e.Alive).ToList();
			return all.Count > 1 ? string.Join("\n", all.Select(e => e.State(brief: true))) : State();
		}

		public override List<ActOption> Acts(BattleSystem battle)
		{
			var acts = new List<ActOption>
			{
				new() { Name = "Check", Description = "Look\ncloser", Run = b => new List<string> { $"* {Name} - AT {Damage} DF {Npc.defense}\n{CheckText}", State() } },
			};
			foreach (Trouble t in Troubles)
				acts.Add(new ActOption { Name = t.Act, Description = t.Description, Run = b => Try(t) });
			acts.Add(HealPrayerAct());
			acts.Add(PacifyAct());
			return acts;
		}

		/// <summary>Everything it can say, and how many lines of how many letters there's room for (the lab reads it all).</summary>
		internal IEnumerable<(string text, int columns, int lines)> Words(string name)
		{
			const int wide = DrDraw.WriterColumns;
			yield return (CheckText, wide, 2);
			foreach (string bubble in Bubbles)
				yield return (bubble, 13, 3);
			foreach (Trouble t in Troubles)
			{
				yield return (Arrival + "\n" + string.Format(t.Line, name), wide, 3);
				yield return (string.Format(t.Short, name), wide, 1);
				yield return (string.Format(t.Good, name), wide, 3);
				yield return (string.Format(t.Bad, name), wide, 3);
				yield return (t.Act, 10, 1);
				yield return (t.Description, 11, 3);
			}
		}

		private List<string> Try(Trouble t)
		{
			bool right = t == Now;
			float before = Mercy;
			Mercy = before + (right ? RightAct : WrongAct);
			BattleSystem.Instance.ShowMercyGain(Mercy - before);
			var lines = new List<string> { string.Format(right ? t.Good : t.Bad, Name) };
			if (Mercy >= 100f)
				lines.Add(SpareableLine);
			return lines;
		}

		public static Encounter For(NPC npc) => npc.ModNPC switch
		{
			Naglet => new NagletEnemy(),
			Cordell => new CordellEnemy(),
			Whirrby => new WhirrbyEnemy(),
			Darkner d => d.Kind?.Fight(),
			_ => null,
		};

		private FoeKind Kind => (Npc?.ModNPC as Darkner)?.Kind;

		public override bool IsBoss => Kind?.Boss == true;

		public override void Spare()
		{
			DarkFoes.MarkSpared(Npc);
			base.Spare();
		}

		/// <summary>A drawn sheet (or a costume) at its own size, where its pixels are as big as the player's; only a giant is shrunk.</summary>
		public override float DrawScale(Rectangle frame) =>
			Kind == null || Kind.Npc != null ? base.DrawScale(frame) : Math.Min(1f, Math.Min(236f / Math.Max(1, frame.Height), 230f / Math.Max(1, frame.Width)));

		/// <summary>The big ones stand higher, so that their feet aren't behind the player's panel.</summary>
		public override Vector2 DrawCenter
		{
			get
			{
				Vector2 at = base.DrawCenter;
				if (CustomSprite(out _, out Rectangle frame))
					at.Y = Math.Min(at.Y, 290f - frame.Height * DrawScale(frame) / 2f);
				return at;
			}
		}

		public override bool CustomSprite(out Texture2D texture, out Rectangle frame)
		{
			texture = Main.dedServ ? null : Kind?.Sheet;
			frame = default;
			if (texture == null)
				return false;
			int h = texture.Height / 4;
			bool riled = BattleSystem.Instance.LabPhase == BattleSystem.Phase.EnemyTurn;
			frame = new Rectangle(0, ((riled ? 2 : 0) + (int)(Main.GameUpdateCount / (riled ? 6 : 14) % 2)) * h, texture.Width, h);
			return true;
		}
	}

	public class NagletEnemy : DarkEnemy
	{
		private static readonly Color Pink = new(255, 96, 150), Mint = new(120, 240, 230);

		protected override string Arrival => "* NAGLET popped up!";
		protected override string CheckText => "* Wants five minutes of your time. Since 2003.";
		protected override string[] Bubbles => new[] { "Are you sure?", "Are you SURE you're sure?", "Rate me!", "[shake]Before you go![/shake]", "One more thing!" };

		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} unrolls a form with 212 questions.", "* {0} has a long form.", "Scroll", "Read to\nthe end",
				"* You read all of it. Out loud. {0} has never felt so seen.", "* You scroll past {0}. It takes that personally."),
			new("* {0} is stuck at 99%. It's sweating.", "* {0} is stuck at 99%.", "Wait", "Give it\na moment",
				"* You wait. And wait. 100%! {0} does a small lap of honour.", "* You wait. {0} wasn't loading anything. Awkward."),
			new("* {0}'s corner button is twitching.", "* {0}'s X is twitching.", "Close", "Press the\nlittle X",
				"* You press the X, very gently. {0} sighs with relief.", "* You go for the X. It moves. {0} is offended."),
		};

		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new PopUps(Hard ? 46 : 58) { Windows = Hard ? 3 : 2 }.Lasting(TurnTicks),
			() => new CursorHunt(Hard ? 62 : 78) { Pixels = Hard ? 10 : 8 }.Lasting(TurnTicks),
			// Progress bars crossing, each with a piece missing
			() => new Walls((p, v) => DarkShots.Pixel(p, v, Main.rand.NextBool() ? Pink : Mint, 9f), Hard ? 56 : 74)
				{ FirstGapAway = true, Spacing = 13f, GapSize = 44f, Speed = Hard ? 2f : 1.6f }.Lasting(TurnTicks));
	}

	public class CordellEnemy : DarkEnemy
	{
		protected override string Arrival => "* CORDELL uncoiled!";
		protected override string CheckText => "* Rated for indoor use only. Nobody told it.";
		protected override string[] Bubbles => new[] { "Hissss-zzt!", "[shake]Zzzap.[/shake]", "Got an outlet?", "Don't trip.", "I bite at 230 volts." };

		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} has tied itself in a knot.", "* {0} is in a knot.", "Untangle", "Work the\nknot loose",
				"* Over, under, through. {0} stretches out all the way. Bliss.", "* There's no knot. Now there is. {0} glares at you."),
			new("* Sparks keep jumping off {0}'s prongs.", "* {0} is sparking.", "Ground", "Lead it off\nsafely",
				"* You lower a sword. {0} touches it. The tingling stops.", "* You put a sword in the floor. Nothing happens."),
			new("* {0} is limp. It's running on nothing.", "* {0} has gone limp.", "Plug in", "Find it\nan outlet",
				"* You find a wall socket. {0} perks right up.", "* {0} was full already. Now it's TOO charged."),
		};

		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new LiveWires(Hard ? 44 : 56) { Wires = Hard ? 3 : 2 }.Lasting(TurnTicks),
			() => new LaneDash(DarkShots.Plug, Hard ? 48 : 62) { Speed = Hard ? 8f : 6.8f, AllowVertical = true, LaneWidth = 24f }.Lasting(TurnTicks),
			// Blue SOUL: jump the current running along the floor
			() => new Walkers((p, v) => DarkShots.Spark(p, v, 15f), Hard ? 30 : 42) { Speed = Hard ? 2f : 1.6f, HopSpeed = 2f }.WithSoul(SoulMode.Blue).Lasting(TurnTicks));
	}

	public class WhirrbyEnemy : DarkEnemy
	{
		protected override string Arrival => "* WHIRRBY blew in!";
		protected override string CheckText => "* Used to cool something important. It's warm now.";
		protected override string[] Bubbles => new[] { "[wave]Whirrrrr![/wave]", "Hold on to your hat!", "I'm a BIG fan.", "[wave]Wheeee![/wave]", "Is it hot in here?" };

		protected override Trouble[] Troubles => new Trouble[]
		{
			new("* {0} coughs up a ball of dust.", "* {0} coughs dust.", "Dust off", "Clean its\nblades",
				"* You wipe down every blade. {0} spins without a sound.", "* {0} is spotless. You got fingerprints on it."),
			new("* {0} is glowing red and smells of toast.", "* {0} glows red hot.", "Fan", "Fan the\nfan",
				"* You fan {0} by hand. It has never been so happy.", "* You fan {0}. It's already freezing. It sneezes."),
			new("* {0} rattles. One of its screws is loose.", "* {0} is rattling.", "Tighten", "Turn the\nscrew",
				"* A quarter turn is all it takes. The rattling stops. {0} purrs.", "* You tighten a screw that was fine. {0} creaks."),
		};

		public override EnemyAttack NextAttack(BattleSystem battle) => Cycle(
			() => new Gusts(Hard ? 9 : 12) { Push = Hard ? 0.95f : 0.75f }.Lasting(TurnTicks),
			() => new FanBlades { Arms = Hard ? 3 : 2, Turn = Hard ? 0.021f : 0.018f }.Lasting(TurnTicks),
			// Dust bunnies
			() => new Bouncers((p, v) => DarkShots.Fluff(p, v, Main.rand.NextFloat(6f, 9f)), Hard ? 24 : 32).Lasting(TurnTicks));
	}
}
