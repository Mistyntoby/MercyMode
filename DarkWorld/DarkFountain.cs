using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using MercyMode.DarkWorld.Chapters;
using MercyMode.Deltarune;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace MercyMode.DarkWorld
{
	public enum FountainPhase
	{
		None,
		/// <summary>Frozen at the top of the jump, knife up, twinkles sweeping past.</summary>
		Hover,
		/// <summary>Dropping straight down, knife first.</summary>
		Plunge,
		/// <summary>The knife hits the floor: the crack, and a white line shooting out along the floor.</summary>
		Stab,
		/// <summary>The beam: white, the world black and white, then the beam turns black and snaps shut.</summary>
		Beam,
		/// <summary>Darkness billows up out of the crack to the ceiling.</summary>
		Bubbles,
		/// <summary>The darkness spreads along the ceiling and comes down until the room is full.</summary>
		Flood,
		/// <summary>The room is full.</summary>
		Full,
		/// <summary>The screen goes black, then the Dark World opens.</summary>
		FadeOut,
		/// <summary>In the Dark World (<see cref="DarkWorldSystem"/>).</summary>
		Inside,
		/// <summary>Back in the room, the screen comes back from black.</summary>
		FadeIn,
		/// <summary>Back in a room that stays dark: it clears around them just enough to find the door.</summary>
		Drain,
	}

	/// <summary>
	/// The Dark Fountain sequence, start to end: the jump-stab, the darkness filling the room, the trip into the Dark World
	/// and back. Single-player only (each step moves and locks the local player). All the art and sound come from the
	/// player's own Deltarune install when it's there (the fountain-making cutscene's sprites), and are drawn by the mod
	/// otherwise.
	///
	/// The opening follows chapter 2's ending (obj_kris_fountain and obj_fountainball), its numbers re-implemented: its 30
	/// frames a second are two ticks each here, and its pixels are <see cref="K"/> world pixels.
	/// </summary>
	public partial class DarkFountain : ModSystem
	{
		public static FountainPhase Phase { get; private set; }
		/// <summary>Ticks spent in the current phase.</summary>
		public static int Age { get; private set; }
		public static Room Room { get; private set; }
		/// <summary>Which Dark World the room makes, read as the knife lands.</summary>
		public static DarkThemeKind Theme { get; private set; }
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
		public const int ShineTicks = 18, HoverTicks = 60, PlungeMax = 90, StabTicks = 14, BeamTicks = 380, BubbleMin = 90, BubbleMax = 300, FullTicks = 50, FadeOutTicks = 16,
			FadeInTicks = 25, DrainTicks = 70;
		/// <summary>How long one tile takes to go from empty to full once the darkness reaches it.</summary>
		public const float TileFade = 24f;

		private static readonly Dictionary<Point, float> fillAt = new();
		private static float floodTicks = 120f;
		private static readonly Random rand = new();

		/// <summary>The room highlighted by /darkworld room, and for how many more ticks.</summary>
		public static Room ShownRoom;
		public static int ShowRoomTicks;

		// ================================================================== starting

		/// <summary>
		/// The knife's right click. Needs the knife in hand, the player in the air (they jumped) and a closed-in room. Returns why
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
			// There's a fountain in here already: back down to it
			if (DarkRooms.At(p.Center.ToTileCoordinates()) is DarkRoom dark)
			{
				GoBackIn(p, dark);
				return null;
			}
			if (needJump && (p.velocity.Y == 0f || OnGround(p)))
				return "Jump first, then right click in the air.";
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

		/// <summary>Into a room that's still dark (<see cref="DarkRooms"/>): the doors shut, and down they go.</summary>
		public static void GoBackIn(Player p, DarkRoom dark)
		{
			if (Active || !MercyMode.IsSingleplayer)
				return;
			p.mount.Dismount(p);
			p.RemoveAllGrapplingHooks();
			Room = dark.Room;
			Theme = dark.Theme;
			DarkChapters.Go(DarkChapters.Named(dark.Chapter), dark.Recipe, dark.Flags);
			Facing = p.direction;
			StabWorld = dark.Stab;
			StabTile = (dark.Stab + new Vector2(0f, 8f)).ToTileCoordinates();
			Room now = RoomScanner.Scan(RoomScanner.StartFor(p));
			if (now.Enclosed)
				RoomScanner.CloseDoors(now);
			ComputeFill();
			ClearEffects();
			SetPhase(FountainPhase.Full);
		}

		/// <summary>Straight into the Dark World, no room needed (/darkworld enter).</summary>
		public static string EnterDirectly(Player p, DarkThemeKind theme = DarkThemeKind.None, DarkChapter chapter = null, DarkRecipe recipe = null)
		{
			if (!MercyMode.IsSingleplayer)
				return "The Dark World only works in single-player for now.";
			if (Active || BattleSystem.Active)
				return "Something else is going on.";
			Room = null;
			Theme = theme;
			DarkChapters.Go(chapter, recipe, new HashSet<string>());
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
			else if (hopping)
			{
				Hop(p);
			}
			else if (Phase is FountainPhase.Stab or FountainPhase.Beam or FountainPhase.Bubbles or FountainPhase.Flood or FountainPhase.Full or FountainPhase.FadeOut)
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
			DarkChapters.Begin(DarkRecipe.Read(Room, p, p.Bottom.ToTileCoordinates()), p.Bottom.ToTileCoordinates());
			Theme = DarkChapters.Recipe.Theme;
			StabWorld = p.Bottom;
			StabTile = (p.Bottom + new Vector2(0f, 8f)).ToTileCoordinates();
			ComputeFill();
			ClearEffects();
			SetPhase(FountainPhase.Stab);
			Sound("fountainmake", SoundID.Item70, StabWorld);
		}

		/// <summary>
		/// When each tile of the room fills: a cheapest-path flood from the ceiling over the crack (where the column of
		/// darkness ends up) where going up is cheapest, sideways cheap and down dear. So, like Deltarune's, it gathers along
		/// the ceiling and then comes down with a nearly flat front. Works for any shape.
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
			while (Room.Set.Contains(new Point(source.X, source.Y - 1)))
				source.Y--;
			ceilingY = source.Y * 16f;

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
					float step = dy < 0 ? 0.1f : dy > 0 ? 2f : 0.3f;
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
			FindRuns();
		}

		/// <summary>How full one tile of the room is, 0 to 1.</summary>
		public static float Fill(Point t)
		{
			if (!fillAt.TryGetValue(t, out float at))
				return 0f;
			switch (Phase)
			{
				case FountainPhase.Flood:
					return MathHelper.Clamp((Age - at) / TileFade, 0f, 1f);
				case FountainPhase.Full:
				case FountainPhase.FadeOut:
				case FountainPhase.Inside:
				case FountainPhase.FadeIn:
					return 1f;
				case FountainPhase.Drain:
					return 1f;
				default:
					return 0f;
			}
		}

		/// <summary>How dark the full room is: a little less once they've come back up without sealing it.</summary>
		internal static float RoomDark => Phase == FountainPhase.Drain ? MathHelper.Lerp(1f, DarkRooms.LetOutDark, Ramp(Age, 0f, 40f)) : 1f;

		public static bool RoomFull => Phase is FountainPhase.Full or FountainPhase.FadeOut or FountainPhase.Inside or FountainPhase.FadeIn;

		/// <summary>The fountain was sealed, so the room is an ordinary one again. Otherwise it stays dark and they come out into it.</summary>
		public static bool Sealed { get; private set; }
		/// <summary>The room fades in out of white, not black.</summary>
		private static bool fromWhite;

		/// <summary>The Dark World is done: back to the room (if they came in through one).</summary>
		public static void ReturnFromDarkWorld(bool isSealed, bool white = false)
		{
			if (Phase != FountainPhase.Inside)
				return;
			Sealed = isSealed;
			fromWhite = white;
			if (Room != null && isSealed)
			{
				// Nothing left of it by the time they see the room, like the game's own way out of the scene
				DarkRooms.Remove(Room);
				Room = null;
				OutsideDark = 0f;
			}
			SetPhase(FountainPhase.FadeIn);
		}

		public static void Reset()
		{
			Phase = FountainPhase.None;
			Age = 0;
			Room = null;
			Theme = DarkThemeKind.None;
			DarkChapters.Forget();
			fillAt.Clear();
			ClearEffects();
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
					if (Age >= StabTicks)
						SetPhase(FountainPhase.Beam);
					break;
				case FountainPhase.Beam:
					if (Age >= BeamTicks)
					{
						SetPhase(FountainPhase.Bubbles);
						StartNoise();
					}
					break;
				case FountainPhase.Bubbles:
					if (Age >= BubbleMin && columnUp || Age >= BubbleMax)
						SetPhase(FountainPhase.Flood);
					break;
				case FountainPhase.Flood:
					if (Age >= floodTicks + TileFade)
					{
						SetPhase(FountainPhase.Full);
						DarkRooms.Keep(Room, StabWorld, Theme, DarkChapters.Now, DarkChapters.Recipe, DarkStory.Flags);
					}
					break;
				case FountainPhase.Full:
					if (Age >= FullTicks)
						SetPhase(FountainPhase.FadeOut);
					break;
				case FountainPhase.FadeOut:
					if (Age >= FadeOutTicks)
					{
						SetPhase(FountainPhase.Inside);
						ClearEffects();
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
					{
						Room room = Room;
						Reset();
						DarkRooms.LetOut(room);
					}
					break;
			}
			UpdateEffects(p);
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
			Main.OnPreDraw += PaintDarkness;
			// The darkness draws in front of tiles, NPCs and projectiles, and rises behind the player. Once it floods the
			// room it's drawn over them too (DrawOverWorld)
			On_Main.DrawPlayers_AfterProjectiles += (orig, self) =>
			{
				DrawWorldLayer(behindPlayers: true);
				orig(self);
				DrawWorldLayer(behindPlayers: false);
			};
			// Behind the tiles on the room's edge, in front of the background walls
			On_Main.DoDraw_WallsAndBlacks += (orig, self) =>
			{
				orig(self);
				if (Phase == FountainPhase.Inside || !(Active && Room != null) && !DarkRooms.Any)
					return;
				if (!BatchBegun(Main.spriteBatch))
				{
					InWorld(DarkRooms.DrawRims);
					return;
				}
				SpriteBatch oldSb = DrDraw.Sb;
				DrDraw.Sb = Main.spriteBatch;
				DarkRooms.DrawRims();
				DrDraw.Sb = oldSb;
			};
			// Over everything in the world, the player, falling leaves and dust included (dust is the last of them drawn)
			On_Main.DrawDust += (orig, self) =>
			{
				orig(self);
				bool own = Active && Room != null;
				if (Phase == FountainPhase.Inside || !own && !DarkRooms.Any)
					return;
				SpriteBatch sb = Main.spriteBatch;
				bool wasBegun = BatchBegun(sb);
				if (wasBegun)
					sb.End();
				if (DarkRooms.Any)
					InWorld(DarkRooms.DrawOverWorld);
				if (own)
					DrawOverWorld();
				if (wasBegun)
					sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
			};
		}

		public override void Unload()
		{
			if (!Main.dedServ)
				Main.OnPreDraw -= PaintDarkness;
			ClearEffects();
			DropCanvas();
			DropOutside();
		}

		private static void DrawWorldLayer(bool behindPlayers)
		{
			if (!Active && ShownRoom == null && !(behindPlayers && DarkRooms.Any) || Phase == FountainPhase.Inside)
				return;
			SpriteBatch sb = Main.spriteBatch;
			bool wasBegun = BatchBegun(sb);
			if (wasBegun)
				sb.End();
			if (behindPlayers && FlashAlpha > 0f)
				TakeSnapshot();
			sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
			Matrix oldTransform = DrDraw.Transform;
			SpriteBatch oldSb = DrDraw.Sb;
			DrDraw.Sb = sb;
			DrDraw.Transform = Main.GameViewMatrix.TransformationMatrix;
			try
			{
				if (behindPlayers)
				{
					DarkRooms.DrawBehindPlayers();
					DrawShownRoom();
					DrawFlash(sb);
					DrawDarkness(RoomDark);
					DrawCrack();
					DrawBeam(float.MaxValue);
					DrawTwinkles();
				}
				else
				{
					DrawKnife();
					if (BeamCoversPlayer)
						DrawBeam(float.MaxValue);
					DrawStreaks();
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

		/// <summary>Draws something in world coordinates (less the screen's), in a batch of its own.</summary>
		private static void InWorld(Action draw)
		{
			SpriteBatch sb = Main.spriteBatch, oldSb = DrDraw.Sb;
			Matrix oldTransform = DrDraw.Transform, zoom = Main.GameViewMatrix.TransformationMatrix;
			DrDraw.Sb = sb;
			DrDraw.Transform = zoom;
			sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, null, zoom);
			try
			{
				draw();
			}
			finally
			{
				DrDraw.Sb = oldSb;
				DrDraw.Transform = oldTransform;
				sb.End();
			}
		}

		private static Vector2 S(Vector2 world) => world - Main.screenPosition;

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

		/// <summary>The front arm: straight up while hanging, down by the side once the knife is going in.</summary>
		public static float ArmRotation => Phase == FountainPhase.Hover ? -MathHelper.Pi * 0.92f * Facing : -0.15f * Facing;

		// ================================================================== screen effects (fades)

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
		{
			// The opening is a cutscene: nothing on screen but the world (like the game), menus aside. The chat only while
			// the player is typing in it
			if (Active && Phase is not (FountainPhase.Inside or FountainPhase.Drain))
				foreach (var l in layers)
					if (l.Name.Contains("Resource Bars") || l.Name.Contains("Map / Minimap") || l.Name.Contains("Hotbar") || l.Name.Contains("Info Accessories")
						|| l.Name.Contains("Inventory") || l.Name.Contains("Entity Health Bars")
						|| l.Name.Contains("Player Chat") && !Main.drawingPlayerChat)
						l.Active = false;
			if (Phase is not (FountainPhase.FadeOut or FountainPhase.FadeIn))
				return;
			int index = layers.FindIndex(l => l.Name.Contains("Ingame Options"));
			if (index < 0)
				index = layers.Count;
			layers.Insert(index, new LegacyGameInterfaceLayer("MercyMode: Dark Fountain", () =>
			{
				float a = Phase switch
				{
					FountainPhase.FadeOut => Age / (float)FadeOutTicks,
					FountainPhase.FadeIn => 1f - Age / (float)FadeInTicks,
					_ => 0f,
				};
				if (a > 0f)
					Main.spriteBatch.Draw(Terraria.GameContent.TextureAssets.MagicPixel.Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
						new Rectangle(0, 0, 1, 1), (Phase == FountainPhase.FadeIn && fromWhite ? Color.White : Color.Black) * MathHelper.Clamp(a, 0f, 1f));
				return true;
			}, InterfaceScaleType.None));
		}

		// ================================================================== helpers

		public static void Sound(string role, SoundStyle fallback, Vector2 at, float pitch = 0f)
		{
			if (Main.dedServ)
				return;
			DarkQuiet.Ours = true;
			try
			{
				DeltaruneAssets.Play(role, fallback, at, pitch);
			}
			finally
			{
				DarkQuiet.Ours = false;
			}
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
