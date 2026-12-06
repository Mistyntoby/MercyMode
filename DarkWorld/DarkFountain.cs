using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using MercyMode.Deltarune;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace MercyMode.DarkWorld
{
	public enum FountainPhase
	{
		None,
		/// <summary>Frozen at the top of the jump, knife up, sparks behind.</summary>
		Hover,
		/// <summary>Dropping straight down, knife first.</summary>
		Plunge,
		/// <summary>The knife hits the floor: crack, shake, flash.</summary>
		Stab,
		/// <summary>Darkness bubbles up out of the crack.</summary>
		Bubbles,
		/// <summary>The darkness floods the room, tile by tile.</summary>
		Flood,
		/// <summary>The room is full.</summary>
		Full,
		/// <summary>The screen goes black, then the Dark World opens.</summary>
		FadeOut,
		/// <summary>In the Dark World (<see cref="DarkWorldSystem"/>).</summary>
		Inside,
		/// <summary>Back in the room, the screen comes back from black.</summary>
		FadeIn,
		/// <summary>The darkness drains out of the room.</summary>
		Drain,
	}

	/// <summary>
	/// The Dark Fountain sequence, start to end: the jump-stab, the darkness filling the room, the trip into the Dark World
	/// and back. Single-player only (each step moves and locks the local player). All the art and sound come from the
	/// player's own Deltarune install when it's there (the fountain-making cutscene's sprites), and are drawn by the mod
	/// otherwise.
	/// </summary>
	public class DarkFountain : ModSystem
	{
		public static FountainPhase Phase { get; private set; }
		/// <summary>Ticks spent in the current phase.</summary>
		public static int Age { get; private set; }
		public static Room Room { get; private set; }
		/// <summary>The floor tile the knife went into, and the point on its surface.</summary>
		public static Point StabTile { get; private set; }
		public static Vector2 StabWorld { get; private set; }
		public static Vector2 HoverPos;
		/// <summary>Which way the player faced when they jumped (the knife and sparks follow it).</summary>
		public static int Facing = 1;

		public static bool Active => Phase != FountainPhase.None;
		/// <summary>The player can't move, use items or be hurt while any of this runs.</summary>
		public static bool LocksPlayer => Active;

		// Timings, in ticks (60 a second)
		public const int HoverTicks = 50, PlungeMax = 90, StabTicks = 45, BubbleTicks = 100, FullTicks = 50, FadeOutTicks = 40,
			FadeInTicks = 30, DrainTicks = 70;
		/// <summary>How long one tile takes to go from empty to full once the darkness reaches it.</summary>
		public const float TileFade = 24f;

		private static readonly Dictionary<Point, float> fillAt = new();
		private static float floodTicks = 120f;
		private static readonly List<Bubble> bubbles = new();
		private static readonly Random rand = new();

		/// <summary>The room highlighted by /darkworld room, and for how many more ticks.</summary>
		public static Room ShownRoom;
		public static int ShowRoomTicks;

		private struct Bubble
		{
			public Vector2 Pos, Vel;
			public float R, Seed;
			public int Age, Life, PopAge;
		}

		// ================================================================== starting

		/// <summary>
		/// The knife key. Needs the knife in hand, the player in the air (they jumped) and a closed-in room. Returns why
		/// not, or null when it started.
		/// </summary>
		public static string TryBegin(Player p, bool needKnife = true, bool needJump = true)
		{
			if (!MercyMode.IsSingleplayer)
				return "The Dark Fountain only works in single-player for now.";
			if (Active)
				return "";
			if (BattleSystem.Active)
				return "Not in the middle of a battle.";
			if (p.dead || p.mount.Active || p.pulley || p.grappling[0] >= 0)
				return "Not right now.";
			if (needKnife && p.HeldItem.type != ModContent.ItemType<DarkKnife>())
				return "You need to be holding the knife.";
			if (needJump && (p.velocity.Y == 0f || OnGround(p)))
				return "Jump first, then press it in the air.";
			Room room = RoomScanner.Scan(RoomScanner.StartFor(p));
			if (!room.Enclosed)
			{
				ShowRoom(room);
				return room.Reason;
			}
			Room = room;
			Facing = p.direction;
			HoverPos = p.position;
			SetPhase(FountainPhase.Hover);
			Sound("fountainspark", SoundID.Item93, p.Center);
			return null;
		}

		/// <summary>Skips the jump: the darkness starts right where the player stands (/darkworld fill).</summary>
		public static string BeginFillHere(Player p)
		{
			if (!MercyMode.IsSingleplayer)
				return "The Dark Fountain only works in single-player for now.";
			if (Active || BattleSystem.Active)
				return "Something else is going on.";
			Room room = RoomScanner.Scan(RoomScanner.StartFor(p));
			if (!room.Enclosed)
			{
				ShowRoom(room);
				return room.Reason;
			}
			Room = room;
			Facing = p.direction;
			Land(p);
			return Phase == FountainPhase.None ? "The room didn't stay closed." : null;
		}

		/// <summary>Straight into the Dark World, no room needed (/darkworld enter).</summary>
		public static string EnterDirectly(Player p)
		{
			if (!MercyMode.IsSingleplayer)
				return "The Dark World only works in single-player for now.";
			if (Active || BattleSystem.Active)
				return "Something else is going on.";
			Room = null;
			fillAt.Clear();
			SetPhase(FountainPhase.Inside);
			DarkWorldSystem.Enter(p);
			return null;
		}

		public static void ShowRoom(Room room)
		{
			ShownRoom = room;
			ShowRoomTicks = 60 * 4;
		}

		public static bool OnGround(Player p) =>
			Collision.SolidCollision(p.BottomLeft, p.width, 2, true) || p.velocity.Y == 0f && p.oldVelocity.Y == 0f;

		// ================================================================== running

		private static void SetPhase(FountainPhase next)
		{
			Phase = next;
			Age = 0;
		}

		/// <summary>Called by the player each tick during Hover and Plunge to move them.</summary>
		public static void MovePlayer(Player p)
		{
			p.velocity = Vector2.Zero;
			p.fallStart = (int)(p.position.Y / 16f);
			p.noFallDmg = true;
			if (Phase == FountainPhase.Hover)
			{
				p.position = HoverPos;
			}
			else if (Phase == FountainPhase.Plunge)
			{
				// Knife first, fast; it stops on the floor (platforms too)
				float speed = Math.Min(4f + Age * 1.2f, 18f);
				Vector2 step = Collision.TileCollision(p.position, new Vector2(0f, speed), p.width, p.height, false, false);
				p.position += step;
				if (step.Y < speed - 0.01f || Age >= PlungeMax)
					Land(p);
			}
			else if (Phase is FountainPhase.Stab or FountainPhase.Bubbles or FountainPhase.Flood or FountainPhase.Full or FountainPhase.FadeOut)
			{
				// Stay put; gravity can still settle them onto the floor
				Vector2 step = Collision.TileCollision(p.position, new Vector2(0f, 4f), p.width, p.height, false, false);
				p.position += step;
			}
		}

		/// <summary>The knife hits the floor: shut the doors, check the room once more, and start the darkness.</summary>
		private static void Land(Player p)
		{
			RoomScanner.CloseDoors(Room);
			// Doors that swung shut freed up the tiles they stood on: scan again so those fill too
			Room again = RoomScanner.Scan(RoomScanner.StartFor(p));
			if (!again.Enclosed)
			{
				ShowRoom(again);
				Say(again.Reason);
				Reset();
				return;
			}
			Room = again;
			StabWorld = p.Bottom;
			StabTile = (p.Bottom + new Vector2(0f, 8f)).ToTileCoordinates();
			ComputeFill();
			SetPhase(FountainPhase.Stab);
			Sound("fountainmake", SoundID.Item70, StabWorld);
			if (!Main.dedServ)
				Main.instance.CameraModifiers.Add(new PunchCameraModifier(StabWorld, new Vector2(0f, 1f), 10f, 8f, 24, 1200f, "MercyMode/DarkStab"));
		}

		/// <summary>
		/// When each tile of the room fills: a cheapest-path flood from the crack where going down is cheapest, sideways
		/// cheap and up dear, so the darkness runs along the floor and then rises with a nearly flat top, like a liquid. Works for
		/// any shape: an alcove up high fills last, a pit by the crack first.
		/// </summary>
		private static void ComputeFill()
		{
			fillAt.Clear();
			var source = new Point(StabTile.X, StabTile.Y - 1);
			if (!Room.Set.Contains(source))
			{
				// The nearest room tile to the crack
				float best = float.MaxValue;
				foreach (Point t in Room.Tiles)
				{
					float d = Vector2.DistanceSquared(t.ToVector2(), source.ToVector2());
					if (d < best)
					{
						best = d;
						source = t;
					}
				}
			}

			var queue = new PriorityQueue<Point, float>();
			var cost = new Dictionary<Point, float> { [source] = 0f };
			queue.Enqueue(source, 0f);
			float max = 0f;
			while (queue.TryDequeue(out Point t, out float c))
			{
				if (c > cost[t])
					continue;
				max = Math.Max(max, c);
				for (int d = 0; d < 4; d++)
				{
					int dx = d == 0 ? 1 : d == 1 ? -1 : 0;
					int dy = d == 2 ? 1 : d == 3 ? -1 : 0;
					var n = new Point(t.X + dx, t.Y + dy);
					if (!Room.Set.Contains(n))
						continue;
					float step = dy > 0 ? 0.1f : dy < 0 ? 2f : 0.3f;
					float nc = c + step;
					if (!cost.TryGetValue(n, out float old) || nc < old)
					{
						cost[n] = nc;
						queue.Enqueue(n, nc);
					}
				}
			}
			// Bigger rooms take longer, but never forever: 1.7 s for a closet, up to 5.5 s for a hall
			floodTicks = MathHelper.Clamp(70f + (float)Math.Sqrt(Room.Count) * 7f, 100f, 330f);
			foreach (var (t, c) in cost)
				fillAt[t] = max > 0f ? c / max * floodTicks : 0f;
		}

		/// <summary>How full one tile of the room is, 0 to 1.</summary>
		public static float Fill(Point t)
		{
			if (!fillAt.TryGetValue(t, out float at))
				return 0f;
			switch (Phase)
			{
				case FountainPhase.Bubbles:
					// A puddle grows around the crack while the bubbles come up
					return at <= floodTicks * 0.04f ? MathHelper.Clamp(Age / (float)BubbleTicks, 0f, 1f) * 0.45f : 0f;
				case FountainPhase.Flood:
					return MathHelper.Clamp((Age - at) / TileFade, 0f, 1f);
				case FountainPhase.Full:
				case FountainPhase.FadeOut:
				case FountainPhase.Inside:
				case FountainPhase.FadeIn:
					return 1f;
				case FountainPhase.Drain:
					// The last tile to fill is the first to empty
					float drainAt = (floodTicks - at) / floodTicks * (DrainTicks - 14);
					return 1f - MathHelper.Clamp((Age - drainAt) / 14f, 0f, 1f);
				default:
					return 0f;
			}
		}

		public static bool RoomFull => Phase is FountainPhase.Full or FountainPhase.FadeOut or FountainPhase.Inside or FountainPhase.FadeIn;

		/// <summary>The Dark World is done: back to the room, which drains.</summary>
		public static void ReturnFromDarkWorld()
		{
			if (Phase != FountainPhase.Inside)
				return;
			if (Room == null)
			{
				// Came in by command: nothing to drain
				SetPhase(FountainPhase.FadeIn);
				return;
			}
			SetPhase(FountainPhase.FadeIn);
		}

		public static void Reset()
		{
			Phase = FountainPhase.None;
			Age = 0;
			Room = null;
			fillAt.Clear();
			bubbles.Clear();
			DarkWorldSystem.Leave();
		}

		public override void OnWorldUnload()
		{
			Reset();
			ShownRoom = null;
			ShowRoomTicks = 0;
		}

		/// <summary>Moves the player after Terraria has (so its gravity and collision don't undo the hang or the plunge).</summary>
		public override void PostUpdatePlayers()
		{
			Player p = Main.LocalPlayer;
			if (Active && p != null && p.active && !p.dead)
				MovePlayer(p);
		}

		public override void PostUpdateEverything()
		{
			if (ShowRoomTicks > 0 && --ShowRoomTicks == 0)
				ShownRoom = null;
			if (!Active)
				return;
			Player p = Main.LocalPlayer;
			if (p == null || !p.active || p.dead)
			{
				Reset();
				return;
			}
			Age++;
			switch (Phase)
			{
				case FountainPhase.Hover:
					if (Age >= HoverTicks)
						SetPhase(FountainPhase.Plunge);
					break;
				case FountainPhase.Stab:
					if (Age > 18)
						SpawnCrackBubbles(Age % 6 == 0 ? 1 : 0);
					if (Age >= StabTicks)
						SetPhase(FountainPhase.Bubbles);
					break;
				case FountainPhase.Bubbles:
					SpawnCrackBubbles(Age % 2 == 0 ? 2 : 1);
					if (Age >= BubbleTicks)
						SetPhase(FountainPhase.Flood);
					break;
				case FountainPhase.Flood:
					SpawnCrackBubbles(Age % 3 == 0 ? 1 : 0);
					SpawnSurfaceBubbles(3);
					if (Age >= floodTicks + TileFade)
						SetPhase(FountainPhase.Full);
					break;
				case FountainPhase.Full:
					if (Age >= FullTicks)
						SetPhase(FountainPhase.FadeOut);
					break;
				case FountainPhase.FadeOut:
					if (Age >= FadeOutTicks)
					{
						SetPhase(FountainPhase.Inside);
						bubbles.Clear();
						DarkWorldSystem.Enter(p);
					}
					break;
				case FountainPhase.FadeIn:
					if (Age >= FadeInTicks)
					{
						if (Room == null)
							Reset();
						else
							SetPhase(FountainPhase.Drain);
					}
					break;
				case FountainPhase.Drain:
					if (Age >= DrainTicks)
						Reset();
					break;
			}
			UpdateBubbles();
		}

		// ================================================================== bubbles

		private static float R(float a, float b) => a + (float)rand.NextDouble() * (b - a);

		private static void SpawnCrackBubbles(int count)
		{
			for (int i = 0; i < count && bubbles.Count < 320; i++)
				bubbles.Add(new Bubble
				{
					Pos = StabWorld + new Vector2(R(-12f, 12f), R(-4f, 0f)),
					Vel = new Vector2(R(-0.3f, 0.3f), R(-1.8f, -0.6f)),
					R = R(2f, 6.5f),
					Seed = R(0f, 100f),
					Life = (int)R(50f, 140f),
				});
		}

		/// <summary>Bubbles coming off the top of the darkness as it rises.</summary>
		private static void SpawnSurfaceBubbles(int tries)
		{
			if (Room == null || Room.Count == 0)
				return;
			for (int i = 0; i < tries && bubbles.Count < 320; i++)
			{
				Point t = Room.Tiles[rand.Next(Room.Count)];
				float f = Fill(t);
				if (f < 0.3f || f >= 1f && Fill(new Point(t.X, t.Y - 1)) >= 1f)
					continue;
				float surface = (t.Y + 1) * 16f - 16f * f;
				bubbles.Add(new Bubble
				{
					Pos = new Vector2(t.X * 16f + R(2f, 14f), surface + 2f),
					Vel = new Vector2(R(-0.2f, 0.2f), R(-1.2f, -0.4f)),
					R = R(1.5f, 4.5f),
					Seed = R(0f, 100f),
					Life = (int)R(20f, 60f),
				});
			}
		}

		private static void UpdateBubbles()
		{
			for (int i = bubbles.Count - 1; i >= 0; i--)
			{
				Bubble b = bubbles[i];
				b.Age++;
				if (b.PopAge > 0)
				{
					if (++b.PopAge > 8)
					{
						bubbles.RemoveAt(i);
						continue;
					}
					bubbles[i] = b;
					continue;
				}
				b.Vel.Y = Math.Max(b.Vel.Y - 0.025f, -3f);
				b.Pos += b.Vel + new Vector2((float)Math.Sin(b.Age * 0.15f + b.Seed) * 0.45f, 0f);
				// They pop on the ceiling and walls (never outside the room), or when they've had their time
				Point at = (b.Pos - new Vector2(0f, b.R)).ToTileCoordinates();
				if (b.Age >= b.Life || Room != null && !Room.Set.Contains(at))
					b.PopAge = 1;
				bubbles[i] = b;
			}
		}

		// ================================================================== drawing

		private static FieldInfo beginCalled;

		private static bool BatchBegun(SpriteBatch sb)
		{
			beginCalled ??= typeof(SpriteBatch).GetField("beginCalled", BindingFlags.Instance | BindingFlags.NonPublic);
			return beginCalled != null && (bool)beginCalled.GetValue(sb);
		}

		public override void Load()
		{
			if (Main.dedServ)
				return;
			// The darkness draws in front of tiles, NPCs and projectiles, behind the players (so you see yourself in it)
			On_Main.DrawPlayers_AfterProjectiles += (orig, self) =>
			{
				DrawWorldLayer(behindPlayers: true);
				orig(self);
				DrawWorldLayer(behindPlayers: false);
			};
		}

		private static void DrawWorldLayer(bool behindPlayers)
		{
			if (!Active && ShownRoom == null || Phase == FountainPhase.Inside)
				return;
			SpriteBatch sb = Main.spriteBatch;
			bool wasBegun = BatchBegun(sb);
			if (wasBegun)
				sb.End();
			sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
			Matrix oldTransform = DrDraw.Transform;
			SpriteBatch oldSb = DrDraw.Sb;
			DrDraw.Sb = sb;
			DrDraw.Transform = Main.GameViewMatrix.TransformationMatrix;
			try
			{
				if (behindPlayers)
				{
					DrawShownRoom();
					DrawDarkness();
					DrawBubbles();
					DrawCrack();
					DrawSparks();
				}
				else
				{
					DrawKnife();
				}
			}
			finally
			{
				DrDraw.Sb = oldSb;
				DrDraw.Transform = oldTransform;
				sb.End();
				if (wasBegun)
					sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
			}
		}

		private static Vector2 S(Vector2 world) => world - Main.screenPosition;

		public static readonly Color Darkness = new(6, 2, 14);
		private static readonly Color Surface = new(70, 30, 110);

		private static void DrawShownRoom()
		{
			if (ShownRoom == null || Active)
				return;
			float a = Math.Min(1f, ShowRoomTicks / 30f) * 0.35f;
			Color c = (ShownRoom.Enclosed ? new Color(120, 60, 200) : new Color(220, 50, 50)) * a;
			foreach (Point t in ShownRoom.Tiles)
			{
				Vector2 at = S(new Vector2(t.X * 16f, t.Y * 16f));
				if (at.X < -16 || at.Y < -16 || at.X > Main.screenWidth || at.Y > Main.screenHeight)
					continue;
				DrDraw.Rect(at.X, at.Y, 16f, 16f, c);
			}
		}

		private static void DrawDarkness()
		{
			if (Room == null || fillAt.Count == 0)
				return;
			float time = (float)Main.timeForVisualEffects;
			foreach (Point t in Room.Tiles)
			{
				float f = Fill(t);
				if (f <= 0f)
					continue;
				Vector2 at = S(new Vector2(t.X * 16f, t.Y * 16f));
				if (at.X < -16 || at.Y < -16 || at.X > Main.screenWidth + 16 || at.Y > Main.screenHeight + 16)
					continue;
				if (f >= 1f)
				{
					// A hair bigger so neighbouring tiles leave no seam
					DrDraw.Rect(at.X - 0.5f, at.Y - 0.5f, 17f, 17f, Darkness);
					continue;
				}
				// Rising from the tile's bottom, with a gentle wave on top
				float wave = (float)Math.Sin(t.X * 0.9f + time * 0.08f) * 1.5f;
				float h = MathHelper.Clamp(16f * f + wave, 0f, 16f);
				if (h <= 0f)
					continue;
				DrDraw.Rect(at.X - 0.5f, at.Y + 16f - h, 17f, h + 0.5f, Darkness);
				DrDraw.Rect(at.X, at.Y + 16f - h, 16f, 1.5f, Surface * 0.8f);
			}
		}

		private static void DrawBubbles()
		{
			foreach (Bubble b in bubbles)
			{
				Vector2 at = S(b.Pos);
				if (b.PopAge > 0)
				{
					// A ring that spreads and fades
					float k = b.PopAge / 8f;
					float r = b.R * (1f + k);
					for (int i = 0; i < 8; i++)
					{
						float ang = i / 8f * MathHelper.TwoPi;
						Vector2 o = ang.ToRotationVector2() * r;
						DrDraw.Rect(at.X + o.X - 1f, at.Y + o.Y - 1f, 2f, 2f, Surface * (1f - k));
					}
					continue;
				}
				float grow = Math.Min(1f, b.Age / 8f);
				DrDraw.Ball(at, b.R * grow + 1f, new Color(60, 30, 100));
				DrDraw.Ball(at, b.R * grow * 0.7f, Darkness);
			}
		}

		/// <summary>The crack in the floor where the knife went in.</summary>
		private static void DrawCrack()
		{
			if (Phase is not (FountainPhase.Stab or FountainPhase.Bubbles or FountainPhase.Flood))
				return;
			float a = Phase == FountainPhase.Flood ? 1f - MathHelper.Clamp(Age / 40f, 0f, 1f) : 1f;
			if (a <= 0f)
				return;
			const float scale = 1.3f;
			Vector2 at = S(StabWorld);
			// Deltarune's crack: the bottom of a 40x65 Kris frame, so its feet line up with the floor
			if (DrDraw.Sprite("spr_kris_make_fountain_crack_alone", 0, at.X - 20f * scale, at.Y - 62f * scale, Color.White, scale, 0f, a))
				return;
			// Drawn: jagged lines along the floor from the stab, the same shape every time for this spot
			var r = new Random(StabTile.X * 7919 + StabTile.Y);
			Color c = new Color(10, 4, 20) * a;
			for (int side = -1; side <= 1; side += 2)
			{
				Vector2 p = at + new Vector2(0f, 1f);
				float len = 14f + (float)r.NextDouble() * 12f;
				for (float went = 0f; went < len;)
				{
					float seg = 3f + (float)r.NextDouble() * 4f;
					Vector2 next = p + new Vector2(side * seg, ((float)r.NextDouble() - 0.4f) * 3f);
					DrDraw.Line(p, next, 2f, c);
					if (r.NextDouble() < 0.35)
						DrDraw.Line(next, next + new Vector2(side * 3f, 3f + (float)r.NextDouble() * 3f), 1f, c);
					p = next;
					went += seg;
				}
			}
			DrDraw.Rect(at.X - 2f, at.Y - 1f, 4f, 4f, c);
		}

		/// <summary>The white crackling sparks behind the player while they hang in the air.</summary>
		private static void DrawSparks()
		{
			if (Phase is not (FountainPhase.Hover or FountainPhase.Plunge) || Phase == FountainPhase.Plunge && Age > 8)
				return;
			Player p = Main.LocalPlayer;
			Vector2 c = S(p.Center);
			int frame = Phase == FountainPhase.Hover ? Age / 3 : HoverTicks / 3 + Age / 3;
			const float scale = 1.25f;
			// 116x52, drawn centred behind the player
			if (DrDraw.Sprite("spr_cutscene_32_sparks", frame, c.X - 58f * scale, c.Y - 30f * scale, Color.White, scale))
				return;
			// Drawn: a few jagged white streaks, re-rolled every few ticks so they crackle
			var r = new Random(frame * 131 + 7);
			for (int i = 0; i < 6; i++)
			{
				float ang = -MathHelper.PiOver2 + ((float)r.NextDouble() - 0.5f) * 2.6f;
				Vector2 pt = c + ang.ToRotationVector2() * (10f + (float)r.NextDouble() * 10f);
				int segs = 3 + r.Next(3);
				for (int s = 0; s < segs; s++)
				{
					Vector2 next = pt + (ang + ((float)r.NextDouble() - 0.5f) * 1.8f).ToRotationVector2() * (4f + (float)r.NextDouble() * 5f);
					DrDraw.Line(pt, next, 1.5f, Color.White * (0.6f + 0.4f * (float)r.NextDouble()));
					pt = next;
				}
			}
		}

		/// <summary>The knife in the player's hand, held up while they hang, pointing down as they drop.</summary>
		private static void DrawKnife()
		{
			if (Phase is not (FountainPhase.Hover or FountainPhase.Plunge or FountainPhase.Stab))
				return;
			if (Phase == FountainPhase.Stab && Age > 30)
				return;
			Player p = Main.LocalPlayer;
			Vector2 hand = p.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, ArmRotation);
			Texture2D tex = Terraria.GameContent.TextureAssets.Item[ModContent.ItemType<DarkKnife>()].Value;
			// The sprite's blade points up-right: a quarter and a half turn points it straight down. The handle (bottom
			// left of the sprite) sits in the hand
			Main.spriteBatch.Draw(tex, S(hand), null, Lighting.GetColor(hand.ToTileCoordinates()), MathHelper.Pi * 0.75f,
				new Vector2(5f, 22f), 1f, SpriteEffects.None, 0f);
			// A glint on the blade as they reach the top
			if (Phase == FountainPhase.Hover && Age >= 6 && Age < 26)
			{
				Vector2 tip = S(hand + new Vector2(0f, 14f));
				float k = 1f - Math.Abs(Age - 14f) / 12f;
				if (!DrDraw.Sprite("spr_kris_make_fountain_flash", Age / 4, tip.X, tip.Y, Color.White, 2f * k + 0.5f))
				{
					DrDraw.Line(tip - new Vector2(8f * k, 0f), tip + new Vector2(8f * k, 0f), 1.5f, Color.White);
					DrDraw.Line(tip - new Vector2(0f, 8f * k), tip + new Vector2(0f, 8f * k), 1.5f, Color.White);
				}
			}
		}

		/// <summary>The front arm: straight up while hanging, down by the side once the knife is going in.</summary>
		public static float ArmRotation => Phase == FountainPhase.Hover ? -MathHelper.Pi * 0.92f * Facing : -0.15f * Facing;

		// ================================================================== screen effects (flash, fades)

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
		{
			if (Phase is not (FountainPhase.Stab or FountainPhase.FadeOut or FountainPhase.FadeIn))
				return;
			int index = layers.FindIndex(l => l.Name.Contains("Ingame Options"));
			if (index < 0)
				index = layers.Count;
			layers.Insert(index, new LegacyGameInterfaceLayer("MercyMode: Dark Fountain", () =>
			{
				float a = Phase switch
				{
					FountainPhase.Stab => Age < 10 ? 0.55f * (1f - Age / 10f) : 0f,
					FountainPhase.FadeOut => Age / (float)FadeOutTicks,
					FountainPhase.FadeIn => 1f - Age / (float)FadeInTicks,
					_ => 0f,
				};
				Color c = Phase == FountainPhase.Stab ? Color.White : Color.Black;
				if (a > 0f)
					Main.spriteBatch.Draw(Terraria.GameContent.TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
						new Rectangle(0, 0, 1, 1), c * MathHelper.Clamp(a, 0f, 1f));
				return true;
			}, InterfaceScaleType.None));
		}

		// ================================================================== helpers

		public static void Sound(string role, SoundStyle fallback, Vector2 at)
		{
			if (Main.dedServ)
				return;
			DeltaruneAssets.Play(role, fallback, at);
		}

		/// <summary>The last thing <see cref="Say"/> said (the lab reads it).</summary>
		public static string LastSaid = "";

		public static void Say(string text)
		{
			if (string.IsNullOrEmpty(text))
				return;
			LastSaid = text;
			if (Main.dedServ)
				Console.WriteLine("[DarkFountain] " + text);
			else
				Main.NewText("* " + text, MercyMode.Gray);
		}
	}
}
