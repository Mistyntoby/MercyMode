using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;

namespace MercyMode.Battle.Encounters
{
	/// <summary>
	/// What it takes to spare somebody in the Dark World. Whoever has a name brings a rule of their own, out of what they
	/// are (<see cref="DarkEnemy.MakeRule"/>); everybody else has <see cref="TroubleRule"/>. One instance per battle.
	/// It has to be readable from the first turn, and take more attention than hitting.
	/// </summary>
	public abstract class SpareRule
	{
		protected const int Wide = DrDraw.WriterColumns;

		public DarkEnemy Who { get; internal set; }
		protected string Name => Who.Name;

		/// <summary>What the text box says at the start of the player's turn. {0} is its name.</summary>
		public abstract string Line { get; }
		/// <summary>The same on one line, for when there are two enemies.</summary>
		public virtual string Short => Line;
		/// <summary>Its ACTs, without Check and the spells.</summary>
		public abstract IEnumerable<ActOption> Acts();
		/// <summary>The ACT that gets on this turn, or null when DEFEND does as well as any (the lab plays by this).</summary>
		public abstract string Answer { get; }
		/// <summary>The attack that comes next, if what they did changes it.</summary>
		public virtual EnemyAttack Shape(EnemyAttack next) => next;
		/// <summary>Its turn is over, with so many hits on the SOUL.</summary>
		public virtual void After(int hits) { }
		/// <summary>Everything it can say, and how many lines of how many letters there's room for.</summary>
		public abstract IEnumerable<(string text, int columns, int lines)> Words(string name);

		/// <summary>Some MERCY, with the number popping up.</summary>
		protected void Give(float mercy)
		{
			float before = Who.Mercy;
			Who.Mercy = before + mercy;
			BattleSystem.Instance.ShowMercyGain(Who.Mercy - before);
		}

		/// <summary>An ACT: what it's worth now, and what's said.</summary>
		protected ActOption Act(string name, string description, Func<(float mercy, string line)> run) => new()
		{
			Name = name,
			Description = description,
			Run = _ =>
			{
				(float mercy, string line) = run();
				if (mercy != 0f)
					Give(mercy);
				var lines = new List<string> { string.Format(line, Name) };
				if (Who.Mercy >= 100f)
					lines.Add(Who.Leaving);
				return lines;
			},
		};

		/// <summary>For <see cref="Words"/>: an ACT's name and description.</summary>
		protected static IEnumerable<(string, int, int)> Named(string act, string description)
		{
			yield return (act, 10, 1);
			yield return (description, 11, 3);
		}

		/// <summary>For <see cref="Words"/>: something said under the line it arrives with, or by itself.</summary>
		protected static (string, int, int) Said(string text, string name, int lines = 3) => (string.Format(text, name), Wide, lines);
	}

	/// <summary>
	/// The usual one: each turn something is up with it, the text says what, and only the ACT that answers it gets anywhere.
	/// </summary>
	public sealed class TroubleRule : SpareRule
	{
		private readonly DarkEnemy.Trouble[] troubles;
		private readonly List<int> order = new();

		public TroubleRule(DarkEnemy.Trouble[] troubles) => this.troubles = troubles;

		/// <summary>What's up this turn: never the same thing twice in a row.</summary>
		private DarkEnemy.Trouble Now
		{
			get
			{
				while (order.Count <= Who.Turn)
				{
					int n = Main.rand.Next(troubles.Length);
					if (order.Count == 0 || order[^1] != n)
						order.Add(n);
				}
				return troubles[order[Who.Turn]];
			}
		}

		public override string Line => Now.Line;
		public override string Short => Now.Short;
		public override string Answer => Now.Act;
		public override IEnumerable<ActOption> Acts() => troubles.Select(t => Act(t.Act, t.Description, () => t == Now ? (DarkEnemy.RightAct, t.Good) : (DarkEnemy.WrongAct, t.Bad)));

		public override IEnumerable<(string, int, int)> Words(string name)
		{
			foreach (DarkEnemy.Trouble t in troubles)
			{
				yield return Said(t.Line, name, 2);
				yield return Said(t.Short, name, 1);
				yield return Said(t.Good, name);
				yield return Said(t.Bad, name);
				foreach (var w in Named(t.Act, t.Description))
					yield return w;
			}
		}
	}

	/// <summary>An attack that's stopped dead now and then, while something looks: nothing in the box may move, the SOUL included.</summary>
	public sealed class Gazed : EnemyAttack
	{
		public const int Every = 78, First = 40, Warn = 28, Look = 40, Grace = 10;
		private readonly EnemyAttack inner;
		private readonly int looks;
		private readonly Action<bool> after;
		private int held;
		private bool moved;

		/// <param name="after">Called at the end of each look: whether the SOUL kept still.</param>
		public Gazed(EnemyAttack inner, int looks, Action<bool> after)
		{
			(this.inner, this.looks, this.after) = (inner, looks, after);
			(FullScreen, Grow, Soul, WaitForBullets) = (inner.FullScreen, inner.Grow, inner.Soul, inner.WaitForBullets);
			// (Grazing mustn't end it before it has looked)
			Scripted = true;
			Duration = Math.Max(inner.Duration, First + looks * Every) + looks * Look;
		}

		public override void Update(BattleSystem battle, int tick)
		{
			int at = tick - First, one = Every + Look, n = at < 0 ? looks : at / one, t = at < 0 ? 0 : at % one;
			bool looking = n < looks && t >= Warn && t < Warn + Look;
			if (n < looks && t < Warn + Look)
			{
				float open = Math.Min(1f, t / (float)Warn);
				Rectangle box = battle.Box;
				battle.DrawOverBullets(() => Eye(box, looking ? 1f : open * 0.45f, looking));
			}
			if (n < looks && t == Warn)
			{
				moved = false;
				AttackSfx.Appear();
			}
			if (!looking)
			{
				inner.Update(battle, tick - held);
				return;
			}
			held++;
			battle.HoldBullets();
			// (A foot in the air when it opens doesn't count)
			moved |= t - Warn > Grace && battle.Steering;
			if (t == Warn + Look - 1)
				after(!moved);
		}

		/// <summary>Up on the box's edge, and what it sees goes pale.</summary>
		private static void Eye(Rectangle box, float open, bool looking)
		{
			if (looking)
				DrDraw.Rect(box.Left, box.Top, box.Width, box.Height, new Color(190, 220, 255) * 0.16f);
			float x = box.Center.X, y = box.Top - 2f;
			for (int i = -13; i <= 13; i++)
			{
				float half = 1f + (float)Math.Round(8f * open * Math.Sqrt(Math.Max(0f, 1f - i * i / 170f)));
				DrDraw.Rect(x + i, y - half - 1f, 1f, half * 2f + 2f, new Color(60, 46, 100));
				if (open > 0.2f)
					DrDraw.Rect(x + i, y - half + 1f, 1f, half * 2f - 2f, new Color(240, 236, 255));
			}
			if (open > 0.2f)
				DrDraw.Rect(x - 3f, y - 7f * open, 6f, 14f * open, looking ? new Color(230, 60, 90) : new Color(90, 80, 160));
		}
	}
}
