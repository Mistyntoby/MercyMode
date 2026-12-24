using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld
{
	/// <summary>One enemy walking around a room. In map pixels, like the player; it moves every tick.</summary>
	public sealed class DarkFoe
	{
		public enum Mood { Wander, Notice, Chase, Lunge, Tired, GoHome }

		/// <summary>Its feet.</summary>
		public const float BoxW = 14f, BoxH = 8f;
		private const float Sight = 85f, Lost = 150f, Leash = 190f;
		public const int NoticeTicks = 26;
		private const int ChaseTicks = 60 * 6;

		public readonly FoeKind Kind;
		public readonly Vector2 Home;
		public Vector2 Pos;
		public Mood Now { get; private set; }
		public int Facing = -1;
		private int age, since;
		private Vector2 goal, speed;

		public DarkFoe(FoeKind kind, Vector2 home)
		{
			Kind = kind;
			Pos = Home = goal = home;
			age = (int)(home.X * 7f + home.Y * 3f) % 200;
		}

		public static RectangleF Box(Vector2 feet) => new(feet.X - BoxW / 2f, feet.Y - BoxH, BoxW, BoxH);

		/// <summary>How high it's off the floor.</summary>
		public float Lift => Kind.Gait switch
		{
			Gait.Hop => Hopping ? 7f * (float)Math.Sin(age % HopTicks / (float)HopMove * Math.PI) : 0f,
			Gait.Float => 7f + 2f * (float)Math.Sin(age / 14f),
			_ => 0f,
		};

		private const int HopTicks = 30, HopMove = 18;
		private bool Hopping => Now != Mood.Notice && age % HopTicks < HopMove && speed.LengthSquared() > 0.01f;

		private void Go(Mood mood)
		{
			Now = mood;
			since = 0;
		}

		/// <summary>One tick. <paramref name="player"/> is null while it should mind its own business.</summary>
		public void Update(DarkMap map, Vector2? player)
		{
			age++;
			since++;
			float far = player is Vector2 at ? Vector2.Distance(at, Pos) : float.MaxValue;
			switch (Now)
			{
				case Mood.Wander:
					if (far < Sight && Sees(map, player.Value))
					{
						Go(Mood.Notice);
						speed = Vector2.Zero;
						Facing = player.Value.X < Pos.X ? -1 : 1;
						DarkFountain.Sound("bell", SoundID.MaxMana, Main.LocalPlayer.Center);
						break;
					}
					if (since > 150)
					{
						// (Its own little pattern, not the world's random numbers)
						float a = age * 2.399f;
						goal = Home + new Vector2((float)Math.Cos(a) * 34f, (float)Math.Sin(a) * 20f);
						since = 0;
					}
					Head(map, goal, 0.45f);
					break;
				case Mood.Notice:
					if (since >= NoticeTicks)
						Go(player == null ? Mood.GoHome : Mood.Chase);
					break;
				case Mood.Chase:
					if (player == null || far > Lost || since > ChaseTicks || Vector2.Distance(Pos, Home) > Leash)
					{
						Go(Mood.GoHome);
						break;
					}
					Head(map, player.Value, Kind.Chase);
					if (Kind.Lunges && far < 62f && since > 30)
					{
						Go(Mood.Lunge);
						speed = Direction(player.Value) * 2.9f;
					}
					break;
				case Mood.Lunge:
					// Draws back first, then goes where the player was
					if (since < 16)
						Move(map, -speed * 0.12f);
					else if (since < 38)
						Move(map, speed);
					else
						Go(Mood.Tired);
					break;
				case Mood.Tired:
					if (since > 45)
						Go(Mood.Chase);
					break;
				case Mood.GoHome:
					Head(map, Home, 0.8f);
					if (Vector2.Distance(Pos, Home) < 6f || since > 60 * 8)
					{
						// (Stuck behind something: this is home now)
						goal = Pos;
						Go(Mood.Wander);
					}
					break;
			}
		}

		private Vector2 Direction(Vector2 to)
		{
			Vector2 d = to - Pos;
			return d.LengthSquared() < 0.01f ? Vector2.Zero : Vector2.Normalize(d);
		}

		private void Head(DarkMap map, Vector2 to, float fast)
		{
			Vector2 want = Vector2.Distance(to, Pos) < 2f ? Vector2.Zero : Direction(to) * fast;
			// A fan can't turn on the spot: it swings wide
			speed = Kind.Gait == Gait.Float ? Vector2.Lerp(speed, want, 0.035f) : want;
			if (Math.Abs(want.X) > 0.1f)
				Facing = want.X < 0f ? -1 : 1;
			if (Kind.Gait == Gait.Hop && age % HopTicks >= HopMove)
				return;
			Vector2 step = speed;
			if (Kind.Gait == Gait.Slither && speed != Vector2.Zero)
				step += new Vector2(-speed.Y, speed.X) * 0.7f * (float)Math.Sin(age / 7f);
			Move(map, step);
		}

		private void Move(DarkMap map, Vector2 by)
		{
			if (CanStand(map, Pos + new Vector2(by.X, 0f)))
				Pos.X += by.X;
			else
				speed.X *= -0.5f;
			if (CanStand(map, Pos + new Vector2(0f, by.Y)))
				Pos.Y += by.Y;
			else
				speed.Y *= -0.5f;
		}

		/// <summary>Not in walls, on slides, or where the player comes in or gets on something: they'd have no chance.</summary>
		public static bool CanStand(DarkMap map, Vector2 feet)
		{
			RectangleF box = Box(feet);
			if (map.Blocked(box) || map.Slides.Any(s => s.Touches(box)))
				return false;
			foreach (Vector2 safe in map.Quiet())
				if (Vector2.DistanceSquared(safe, feet) < 40f * 40f)
					return false;
			return true;
		}

		private bool Sees(DarkMap map, Vector2 player)
		{
			for (float t = 0.1f; t < 1f; t += 0.1f)
			{
				Vector2 p = Vector2.Lerp(Pos, player, t);
				if (map.Blocked(new RectangleF(p.X - 1f, p.Y - 4f, 2f, 2f)))
					return false;
			}
			return true;
		}

		/// <summary>Map pixels to one of its sprite's: half, so its pixels are the size of the room's.</summary>
		public const float Scale = 0.5f;

		private Rectangle Frame(Texture2D t)
		{
			int h = t.Height / 4;
			bool riled = Now is Mood.Notice or Mood.Chase or Mood.Lunge;
			return new Rectangle(0, ((riled ? 2 : 0) + age / (riled ? 12 : 14) % 2) * h, t.Width, h);
		}

		/// <summary>The middle of its sprite.</summary>
		public Vector2 Middle
		{
			get
			{
				float tall = Main.dedServ ? 44f : Kind.Sheet.Height / 4f;
				return Pos - new Vector2(0f, Lift + tall * Scale / 2f);
			}
		}

		public void Draw()
		{
			Texture2D t = Kind.Sheet;
			Rectangle frame = Frame(t);
			float small = 1f - Lift / 30f;
			DrDraw.Rect(Pos.X - 8f * small, Pos.Y - 1.5f, 16f * small, 3f, Color.Black * 0.5f);
			Vector2 at = DarkWorldSystem.OnPixels(Middle);
			DrDraw.Sb.Draw(t, at, frame, Color.White, 0f, frame.Size() / 2f, Scale, Facing > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
			if (Now != Mood.Notice)
				return;
			// It's seen you: a little lightning bolt jumps out of its head
			float up = Pos.Y - Lift - frame.Height * Scale - 4f - 5f * (float)Math.Sin(Math.Min(1f, since / 10f) * Math.PI / 2f);
			Color c = since / 3 % 2 == 0 ? Color.White : new Color(255, 225, 80);
			DrDraw.Line(new Vector2(Pos.X + 2.5f, up - 8f), new Vector2(Pos.X - 1.5f, up - 3f), 2f, c);
			DrDraw.Line(new Vector2(Pos.X - 1.5f, up - 3f), new Vector2(Pos.X + 1.5f, up - 3.5f), 2f, c);
			DrDraw.Line(new Vector2(Pos.X + 1.5f, up - 3.5f), new Vector2(Pos.X - 2f, up + 2f), 2f, c);
		}
	}

	/// <summary>The enemies in a Dark World: who's in which room, and the battles that start when one's touched.</summary>
	public static class DarkFoes
	{
		/// <summary>Set by scripts that walk through the rooms on their own (the lab, the demo).</summary>
		public static bool Off;

		private static readonly Dictionary<string, List<DarkFoe>> rooms = new();
		/// <summary>Who's being fought, and the NPC standing in for each.</summary>
		private static readonly List<(DarkFoe foe, NPC npc)> fight = new();
		/// <summary>Whoever was spared, not beaten (Terraria has both end with no life left).</summary>
		private static readonly HashSet<NPC> spared = new();
		/// <summary>The story character being fought, whose flag says how it went.</summary>
		private static DarkCast star;
		private static int calm;
		/// <summary>After a battle: this long before anything can start another, and before they stop being stunned.</summary>
		public const int CalmTicks = 120;
		private const int StunTicks = 45;
		/// <summary>One close by joins in.</summary>
		private const float JoinRange = 70f;
		private const int MostInBattle = 2;

		public static bool Fighting => fight.Count > 0;

		private static bool Wanted
		{
			get
			{
				var config = ModContent.GetInstance<MercyConfig>();
				return !Off && MercyMode.IsSingleplayer && (config == null || config.TurnBasedBattles && config.BattlesWithEnemies);
			}
		}

		/// <summary>Everyone still in a room.</summary>
		public static IReadOnlyList<DarkFoe> In(DarkMap map) =>
			map != null && Wanted && rooms.TryGetValue(map.Name, out var list) ? list : Array.Empty<DarkFoe>();

		/// <summary>A fresh Dark World: everyone's back.</summary>
		public static void Reset()
		{
			rooms.Clear();
			Dismiss();
			calm = 0;
		}

		/// <summary>The player came into a room. Those beaten or spared this visit stay gone; the rest are back in their places.</summary>
		public static void ComeIn(DarkMap map)
		{
			if (!Wanted)
				return;
			if (rooms.TryGetValue(map.Name, out var there))
			{
				for (int i = 0; i < there.Count; i++)
					there[i] = new DarkFoe(there[i].Kind, there[i].Home);
				return;
			}
			List<Vector2> spots = Spots(map, map.Foes.Count);
			rooms[map.Name] = spots.Select((s, i) => new DarkFoe(map.Foes[i], s)).ToList();
		}

		/// <summary>
		/// Places for so many of them, worked out from the walls: open floor the player can get to, away from where they come
		/// in, and as far from each other as they'll go. The same every time.
		/// </summary>
		public static List<Vector2> Spots(DarkMap map, int count)
		{
			var found = new List<Vector2>();
			if (count <= 0)
				return found;
			List<Vector2> safe = map.Quiet().ToList();
			List<Vector2> open = map.Floor(10f).Where(p =>
			{
				var around = new RectangleF(p.X - 26f, p.Y - 24f, 52f, 36f);
				return !map.Blocked(around) && !map.Slides.Any(s => s.Touches(around));
			}).ToList();
			while (found.Count < count && open.Count > 0)
			{
				float Room(Vector2 p) => safe.Concat(found).Select(q => Vector2.Distance(p, q)).DefaultIfEmpty(999f).Min();
				Vector2 best = open.OrderByDescending(Room).First();
				// Out of sight of the way in, or it isn't fair
				if (Room(best) < 100f)
					break;
				found.Add(best);
			}
			return found;
		}

		/// <summary>One tick with the player walking about. True if a battle just started.</summary>
		public static bool Update(DarkMap map, Vector2 player, bool busy)
		{
			if (calm > 0)
				calm--;
			if (calm > CalmTicks - StunTicks)
				return false;
			var here = In(map);
			foreach (DarkFoe f in here)
				f.Update(map, busy || calm > 0 ? null : player);
			if (busy || calm > 0)
				return false;
			// (Closer than their feet: brushing past isn't a fight)
			RectangleF feet = DarkWorldSystem.Box(player);
			var body = new RectangleF(feet.X + 2f, feet.Y + 1f, feet.W - 4f, feet.H - 2f);
			DarkFoe hit = here.FirstOrDefault(f => DarkFoe.Box(f.Pos).Touches(body));
			return hit != null && Start(hit, here);
		}

		private static bool Start(DarkFoe first, IReadOnlyList<DarkFoe> here)
		{
			var side = here.Where(f => f == first || Vector2.Distance(f.Pos, first.Pos) < JoinRange)
				.OrderBy(f => f == first ? 0 : 1).ThenBy(f => Vector2.Distance(f.Pos, first.Pos)).Take(MostInBattle);
			return Begin(side);
		}

		/// <summary>The battle a scene ends in: with someone from the story, alone.</summary>
		/// <summary>In the lab: what a fight with somebody comes to, without the fight.</summary>
		internal static Action<DarkCast> LabFight;

		public static bool Challenge(DarkCast who)
		{
			if (LabFight != null)
			{
				LabFight(who);
				return true;
			}
			if (!Wanted || Fighting)
				return false;
			star = who;
			return Begin(new[] { new DarkFoe(who.Kind, who.Feet) });
		}

		private static bool Begin(IEnumerable<DarkFoe> side)
		{
			Player p = Main.LocalPlayer;
			foreach (DarkFoe f in side)
			{
				int i = NPC.NewNPC(p.GetSource_FromThis("MercyMode:DarkWorld"), (int)p.Center.X, (int)p.Center.Y, f.Kind.NpcType);
				if (i >= Main.maxNPCs)
					break;
				if (Main.npc[i].ModNPC is Darkner any)
					any.Become(f.Kind);
				((DarkFoeNpc)Main.npc[i].ModNPC).Fit();
				fight.Add((f, Main.npc[i]));
			}
			if (fight.Count > 0 && BattleSystem.StartDark(fight.Select(x => x.npc).ToList()))
				return true;
			Dismiss();
			calm = CalmTicks;
			return false;
		}

		/// <summary>The battle's over: whoever was beaten or spared is gone from the room, anyone else is stunned a moment.</summary>
		public static void AfterBattle(DarkMap map)
		{
			if (rooms.TryGetValue(map.Name, out var list))
				foreach ((DarkFoe foe, NPC npc) in fight)
					if (!npc.active || npc.life <= 0)
						list.Remove(foe);
			if (star != null && fight.Count > 0 && fight[0].npc is NPC last && (!last.active || last.life <= 0))
				DarkStory.Set((spared.Contains(last) ? "spared:" : "beat:") + star.Key);
			Dismiss();
			calm = CalmTicks;
		}

		private static void Dismiss()
		{
			foreach ((_, NPC npc) in fight)
				if (npc.active && npc.ModNPC is DarkFoeNpc)
					npc.active = false;
			fight.Clear();
			spared.Clear();
			star = null;
		}

		internal static void MarkSpared(NPC npc) => spared.Add(npc);

		/// <summary>Where one of the battle's enemies stands in the room, or null if it isn't one of ours.</summary>
		public static Vector2? Standing(NPC npc)
		{
			foreach ((DarkFoe foe, NPC n) in fight)
				if (n == npc)
					return foe.Middle;
			return null;
		}

		/// <summary>Sends everyone but one kind away (the lab).</summary>
		internal static void Only(DarkMap map, FoeKind kind)
		{
			if (rooms.TryGetValue(map.Name, out var list))
				list.RemoveAll(f => f.Kind != kind);
		}

		public static bool InBattle(DarkFoe foe) => fight.Any(x => x.foe == foe);
		public static bool InBattle(DarkCast who) => star == who;
	}
}
