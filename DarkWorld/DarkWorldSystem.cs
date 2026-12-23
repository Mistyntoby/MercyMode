using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MercyMode.Battle;
using MercyMode.DarkWorld.Chapters;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// The Dark World: a top-down area drawn over the whole screen, where the player walks around as their own Terraria
	/// character with Deltarune's movement (<see cref="DarkWalk"/>).
	///
	/// Why an overlay and not a real second world (a subworld): a subworld means a hard dependency on another mod, a
	/// loading screen and a save/load of the world each way, and the player becomes a side-view Terraria player in it
	/// (gravity, tiles, everything Terraria). The overlay is the same trick the battle screen uses: the world keeps
	/// running underneath with the player locked and safe, and this draws its own map, camera and character. It can
	/// load any map (<see cref="DarkMap"/>), costs nothing when unused, and can't corrupt a save.
	/// </summary>
	public class DarkWorldSystem : ModSystem
	{
		public static bool Active { get; private set; }
		public static DarkMap Map { get; private set; }
		/// <summary>The Dark World they're in: its rooms.</summary>
		public static DarkPlace Place { get; private set; }
		/// <summary>Goes here instead the next time (the lab and the demo, which need to know where things are).</summary>
		public static DarkPlace NextPlace;
		/// <summary>The player's feet, in map pixels (Deltarune-sized pixels: a tile is 20).</summary>
		public static Vector2 Pos;
		public static int Facing = 1;
		/// <summary>Speeds, collisions, facing and the walk cycle.</summary>
		public static DarkWalk Walk { get; private set; } = new(1);
		/// <summary>Where the feet are drawn: Deltarune moves 30 times a second, so every other tick is halfway there.</summary>
		private static Vector2 drawPos;
		public static Vector2 Feet => drawPos;
		private static DarkRide ride;
		/// <summary>The walk cycle to draw: halfway on the ticks in between, like the feet.</summary>
		private static float drawCycle;
		public static string Text = "";
		private static int textAge, textShown;
		private static float voice;
		private static string speaker;
		private static int sounded;
		private static int age;

		/// <summary>Whether DrawPlayer is running for the Dark World (lit fully, not by the tile the player stands on).</summary>
		public static bool DrawingPlayer;
		private static float playerScreenY;

		public override void Load()
		{
			if (Main.dedServ)
				return;
			// All of them: skin, clothes and armor are lit through GetColorClamped, some accessories and other mods' layers through the rest
			On_Lighting.GetColor_int_int += (orig, x, y) => DrawingPlayer ? Color.White : orig(x, y);
			On_Lighting.GetColor_int_int_Color += (orig, x, y, color) => DrawingPlayer ? color : orig(x, y, color);
			On_Lighting.GetColor_Point += (orig, tile) => DrawingPlayer ? Color.White : orig(tile);
			On_Lighting.GetColor_Point_Color += (orig, tile, color) => DrawingPlayer ? color : orig(tile, color);
			On_Lighting.GetColorClamped += (orig, x, y, color) => DrawingPlayer ? color : orig(x, y, color);
		}

		public static void Enter(Player p)
		{
			Place = NextPlace ?? DarkChapters.Now?.Build(DarkChapters.Recipe) ?? DarkThemes.PlaceFor(DarkFountain.Theme);
			NextPlace = null;
			DarkFoes.Reset();
			DarkTalk.Reset();
			Map = Place.Rooms[Place.First];
			Pos = Map.Start;
			leaving = null;
			doorAge = 0;
			ComeIn();
			Facing = p.direction;
			Walk = new DarkWalk(Facing);
			drawPos = Pos;
			age = 0;
			Active = true;
			Text = "";
			// The text comes once they've landed
			(Matrix _, Vector2 feet) = View();
			DarkFall.Begin(feet);
		}

		public static void Leave()
		{
			Active = false;
			Text = "";
			ride = null;
			DarkSeal.Stop();
			DarkWayOut.Stop();
			DarkStage.Stop();
			DarkFoes.Reset();
			DarkMusic.Want(null);
			DarkFall.Stop();
		}

		/// <summary>Out: the fountain is sealed, or they went back up through the light (white) and it isn't (or /darkworld exit).</summary>
		public static void Exit(bool isSealed = false, bool white = false)
		{
			if (!Active)
				return;
			DarkHistory.Note(Place, DarkChapters.Recipe);
			Leave();
			DarkFountain.ReturnFromDarkWorld(isSealed, white);
		}

		/// <summary>Straight to a spot in some room, for the seal.</summary>
		internal static void Show(DarkMap map, Vector2 at)
		{
			Map = map;
			Pos = drawPos = at;
			ride = null;
			leaving = null;
			doorAge = 0;
			Text = "";
			DarkMusic.Want(map.Music);
		}

		/// <summary>Somebody else is moving them (<see cref="DarkStage"/>, a <see cref="DarkGadget"/>).</summary>
		internal static void Carry(Vector2 to, bool walking)
		{
			if (Math.Abs(to.X - Pos.X) > 0.1f)
				Facing = Math.Sign(to.X - Pos.X);
			Pos = drawPos = walking ? to : new Vector2((float)Math.Round(to.X * 2f) / 2f, (float)Math.Round(to.Y * 2f) / 2f);
			drawCycle = walking ? age / 40f % 1f : 0f;
			carried = walking;
		}

		private static bool carried;

		/// <summary>Standing in a room, without the fall and without a fountain (the lab).</summary>
		internal static void LabEnter(DarkPlace place, DarkMap map, Vector2 at)
		{
			Leave();
			Place = place;
			Show(map, at);
			map.ComeIn();
			Walk = new DarkWalk(1);
			age = 0;
			Active = true;
		}

		/// <summary>One tick of it by hand, as fast as the lab can.</summary>
		internal static void LabTick()
		{
			try
			{
				UpdateWorld();
			}
			finally
			{
				oldScriptKeys.Clear();
				oldScriptKeys.UnionWith(ScriptKeys);
			}
		}

		/// <summary>The way that's being held, if it's one.</summary>
		private static DarkWalk.Way? HeldWay()
		{
			bool l = Held(Keys.Left), r = Held(Keys.Right), u = Held(Keys.Up), d = Held(Keys.Down);
			if ((l ? 1 : 0) + (r ? 1 : 0) + (u ? 1 : 0) + (d ? 1 : 0) != 1)
				return null;
			return l ? DarkWalk.Way.Left : r ? DarkWalk.Way.Right : u ? DarkWalk.Way.Up : DarkWalk.Way.Down;
		}

		/// <summary>The fountain's colours this tick.</summary>
		internal static FountainLook LookNow() => FountainLook.At(age);

		public static void Show(string text)
		{
			DarkTalk.Forget();
			Text = DrDraw.WrapColumns(DarkStory.Fill(text), DrDraw.WriterColumns);
			// Everybody has a voice of their own; it stays for the rest of what they're saying
			var name = System.Text.RegularExpressions.Regex.Match(Text, @"^\* ([A-Z][A-Z .'-]+):");
			speaker = name.Success ? name.Groups[1].Value : null;
			voice = speaker != null ? DarkTalk.Voice(speaker) : 0f;
			sounded = 0;
			textAge = 0;
			textShown = 0;
		}

		public override void OnWorldUnload()
		{
			Leave();
			DarkFall.ForgetSeen();
		}

		// ================================================================== from room to room

		/// <summary>Ticks for the screen to go black on the way out of a room, and to come back in the next.</summary>
		public const int DoorTicks = 16;
		private static DarkExit leaving;
		private static int doorAge;

		/// <summary>How black the screen is from walking between rooms.</summary>
		private static float DoorDark => leaving != null ? Math.Min(1f, doorAge / (float)DoorTicks) : doorAge / (float)DoorTicks;

		private static void ComeIn()
		{
			ride = null;
			foreach (DarkRide r in Map.Rides)
				r.Wait(Pos);
			DarkMusic.Want(Map.Music);
			Map.ComeIn();
			DarkFoes.ComeIn(Map);
			DarkBits.ComeIn(Map);
		}

		/// <summary>Between rooms: true while the player can't move.</summary>
		private static bool UpdateDoor()
		{
			if (leaving == null)
			{
				// Coming back up doesn't hold them
				doorAge = Math.Max(0, doorAge - 1);
				return false;
			}
			if (++doorAge < DoorTicks)
				return true;
			if (Place.Rooms.TryGetValue(leaving.Room, out DarkMap next) && next.Arrivals.TryGetValue(leaving.Arrival, out Vector2 at))
			{
				Map = next;
				Pos = drawPos = at;
				ComeIn();
			}
			leaving = null;
			doorAge = DoorTicks;
			return true;
		}

		// ================================================================== input

		private static bool InputBlocked => Main.drawingPlayerChat || Main.editSign || Main.editChest || Main.gameMenu || Main.ingameOptionsWindow || !Main.hasFocus;

		/// <summary>Keys held by a script (the video demo, Lab/DemoSystem.cs), on top of the real keyboard.</summary>
		public static readonly HashSet<Keys> ScriptKeys = new();
		private static readonly HashSet<Keys> oldScriptKeys = new();

		private static bool Held(Keys k)
		{
			if (ScriptKeys.Contains(k))
				return true;
			if (InputBlocked)
				return false;
			foreach (Keys b in MercyMode.BoundKeys(k))
				if (Main.keyState.IsKeyDown(b))
					return true;
			if (Main.dedServ)
				return false;
			// The controller, with the battle's buttons (A, B, D-pad, left stick)
			if (Battle.PadInput.Held(k))
				return true;
			// Terraria's own movement keys work too (WASD by default)
			var t = PlayerInput.Triggers.Current;
			return k switch
			{
				Keys.Left => t.Left,
				Keys.Right => t.Right,
				Keys.Up => t.Up,
				Keys.Down => t.Down,
				_ => false,
			};
		}

		private static bool Pressed(Keys k)
		{
			if (ScriptKeys.Contains(k) && !oldScriptKeys.Contains(k))
				return true;
			if (InputBlocked)
				return false;
			foreach (Keys b in MercyMode.BoundKeys(k))
				if (Main.keyState.IsKeyDown(b) && !Main.oldKeyState.IsKeyDown(b))
					return true;
			return Battle.PadInput.Pressed(k);
		}

		// ================================================================== update

		public override void PostUpdateEverything()
		{
			try
			{
				UpdateWorld();
			}
			finally
			{
				oldScriptKeys.Clear();
				oldScriptKeys.UnionWith(ScriptKeys);
			}
		}

		private static void UpdateWorld()
		{
			if (!Active)
				return;
			if (Battle.BattleSystem.Active)
				return;
			if (DarkFoes.Fighting)
			{
				DarkFoes.AfterBattle(Map);
				// The Z that closed the battle isn't one for the room
				return;
			}
			age++;
			DarkBits.Update(Map, Pos);
			if (DarkFall.Active)
			{
				DarkFall.Update(Main.screenWidth / Zoom / 2f);
				if (!DarkFall.Active)
					Show(DarkChapters.Now?.Arrival(DarkChapters.Recipe) ?? DarkThemes.Arrival(DarkFountain.Theme));
				return;
			}
			textAge++;
			if (Text != "")
			{
				// Deltarune's writer: a letter a frame (30 a second) with its voice, X finishes the line, Z closes it once
				// it's all there
				bool done = textShown >= Text.Length;
				if (!done && Held(Keys.X))
					textShown = Text.Length;
				else if (!done && textAge % 2 == 0)
				{
					if (DrDraw.WriterSounds(Text[textShown]) && !DarkVoices.Letter(speaker, sounded++))
						DarkFountain.Sound("text", SoundID.MenuTick, Main.LocalPlayer.Center, voice);
					textShown++;
				}
				else if (done && DarkTalk.Asking)
				{
					DarkTalk.Move(Pressed(Keys.Left), Pressed(Keys.Right));
					if (Pressed(Keys.Z))
						DarkTalk.Choose();
				}
				else if (done && DarkWayOut.Asking && Pressed(Keys.X))
				{
					Text = "";
					DarkWayOut.Asking = false;
				}
				else if (done && Pressed(Keys.Z))
				{
					bool up = DarkWayOut.Asking;
					DarkTalk.Read();
					if (up)
						DarkWayOut.Rise();
				}
				if (age % 2 == 0)
					Walk.Stand();
				return;
			}

			if (DarkStage.Update(Map as Chapters.ChapterMap))
			{
				Walk.Stand();
				return;
			}
			carried = false;
			if (DarkSeal.Update() || DarkWayOut.Update())
				return;
			if (UpdateDoor())
				return;
			DarkWalk.Way? held = HeldWay();
			foreach (DarkGadget g in Map.Gadgets)
			{
				Vector2 to = Pos;
				if (!g.Holds(ref to, held))
					continue;
				if (held is DarkWalk.Way w && to == Pos)
					Walk.Facing = w;
				Carry(to, to != Pos);
				if (age % 2 == 0)
					Walk.Stand();
				if (Text == "" && to == Pos && Pressed(Keys.Z))
					Interact();
				return;
			}
			if (DarkFoes.Update(Map, Pos, busy: ride != null || OnSlide(Pos)))
			{
				Walk.Stand();
				return;
			}
			foreach (DarkRide r in Map.Rides)
				r.Idle(Pos);
			if (ride != null)
			{
				Pos = drawPos = ride.Update();
				if (age % 2 == 0)
					Walk.Stand();
				if (!ride.Riding)
				{
					// Whole and half pixels only, or the walking code would round them into a wall
					Pos = drawPos = new Vector2((float)Math.Round(Pos.X * 2f) / 2f, (float)Math.Round(Pos.Y * 2f) / 2f);
					ride = null;
				}
				return;
			}
			if (age % 2 == 0)
				StepWalk();
			else
			{
				drawPos = Pos;
				drawCycle = Walk.Cycle;
			}
			if (Text != "" || DarkStage.Active)
				return;
			foreach (DarkGadget g in Map.Gadgets)
			{
				g.Update(Pos, Walk.Moving, held);
				if (Text != "" || DarkStage.Active)
					return;
			}
			foreach (var (box, scenes, who) in Map.Steps)
				if (box.Touches(Box(Pos)) && DarkStory.Pick(scenes) is DarkScene s)
				{
					Walk.Stand();
					DarkTalk.Begin(who);
					DarkStory.Play(s, who);
					return;
				}
			// Only by walking into it: standing where an exit is never sends them off
			if (Walk.Moving && Map.ExitAt(Box(Pos)) is DarkExit exit && Place.Rooms.ContainsKey(exit.Room))
			{
				leaving = exit;
				doorAge = 0;
				Walk.Stand();
				return;
			}

			if (Pressed(Keys.Z))
				Interact();
		}

		private static void StepWalk()
		{
			bool left = Held(Keys.Left), right = Held(Keys.Right);
			bool run = Held(Keys.X) || !Main.dedServ && PlayerInput.Triggers.Current.SmartSelect;
			Vector2 old = Pos;
			float oldCycle = Walk.Cycle;
			var at = new Point((int)Math.Round(Pos.X * 2f), (int)Math.Round(Pos.Y * 2f));
			bool up = Held(Keys.Up), down = Held(Keys.Down);
			bool sliding = OnSlide(Pos);
			if (sliding)
				up = down = run = false;
			at = Walk.Step(at, left, right, up, down, run, (x, y) => Map.Blocked(Box(new Vector2(x / 2f, y / 2f))));
			for (int i = 0; sliding && i < SlideSpeed && !Map.Blocked(Box(new Vector2(at.X / 2f, (at.Y + 1) / 2f))); i++)
				at.Y++;
			Pos = at.ToVector2() / 2f;
			drawPos = (old + Pos) / 2f;
			// (Only while it runs on: stopping sets it back)
			float cycle = Walk.Cycle < oldCycle ? Walk.Cycle + 1f : Walk.Cycle;
			drawCycle = Walk.Moving && cycle - oldCycle < 0.1f ? (oldCycle + cycle) / 2f % 1f : Walk.Cycle;
			if (left || right)
				Facing = left ? -1 : 1;
			if (Walk.Footstep != 0)
				DarkFountain.Sound(Walk.Footstep == 1 ? "step1" : "step2", SoundID.Run with { Volume = 0.4f }, Main.LocalPlayer.Center);
		}

		/// <summary>How far a slide carries them each of the game's frames, in room pixels.</summary>
		private const int SlideSpeed = 12;

		public static bool OnSlide(Vector2 feet)
		{
			foreach (RectangleF s in Map.Slides)
				if (s.Touches(Box(feet)))
					return true;
			return false;
		}

		public static RectangleF Box(Vector2 feet) => new(feet.X - DarkWalk.BoxW / 2f, feet.Y - DarkWalk.BoxH, DarkWalk.BoxW, DarkWalk.BoxH);

		/// <summary>Z: the nearest thing in reach, in front of the player.</summary>
		private static void Interact()
		{
			foreach (DarkRide r in Map.Rides)
				if (r.InReach(Pos))
				{
					r.Start(Pos);
					ride = r;
					DarkFountain.Sound("select", SoundID.MenuTick, Main.LocalPlayer.Center);
					return;
				}
			foreach (DarkGadget g in Map.Gadgets)
				if (g.Press(Walk.Reach(Pos), Pos))
					return;
			DarkThing thing = Map.Nearest(Walk.Reach(Pos), Pos);
			if (thing == null && DarkWayOut.Try(Pos))
				return;
			switch (thing?.Kind)
			{
				case ThingKind.Fountain:
					DarkSeal.Begin(Main.LocalPlayer);
					break;
				case not null:
					DarkTalk.Look(Map, thing);
					break;
			}
		}

		// ================================================================== drawing

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
		{
			if (!Active)
				return;
			// Hide the normal HUD and the world (like a battle); keep the pause menu, cursor and chat
			foreach (var l in layers)
			{
				if (l.Name.Contains("Logic") || l.Name.Contains("Ingame Options") || l.Name.Contains("Cursor") || l.Name.Contains("Player Chat")
					|| l.Name == Battle.BattleSystem.LayerName)
					continue;
				l.Active = false;
			}
			// Under a battle, which fades in and out over the room
			int index = layers.FindIndex(l => l.Name == Battle.BattleSystem.LayerName);
			if (index < 0)
				index = layers.FindIndex(l => l.Name.Contains("Ingame Options"));
			if (index < 0)
				index = layers.FindIndex(l => l.Name.Contains("Player Chat"));
			if (index < 0)
				index = layers.Count;
			layers.Insert(index, new LegacyGameInterfaceLayer(LayerName, () =>
			{
				Draw(Main.spriteBatch);
				return true;
			}, InterfaceScaleType.None));
		}

		/// <summary>
		/// Screen pixels to a map pixel. A drawn pixel of the player's is one and a half map pixels: that's always a whole number
		/// of the screen's, or their pixels come out uneven. So there are about 240 map pixels from top to bottom, like Deltarune's 320x240.
		/// </summary>
		public static float Zoom => Math.Max(1f, (float)Math.Round(Main.screenHeight / 160f)) / 1.5f;

		public const string LayerName = "MercyMode: Dark World";

		/// <summary>Where a spot in the room is on the screen right now.</summary>
		public static Vector2 OnScreen(Vector2 at) => Vector2.Transform(OnPixels(at), Camera(out _, out _));

		/// <summary>The camera (map pixels to screen), and where the player's feet are in it, in the fall's coordinates.</summary>
		private static (Matrix m, Vector2 feet) View()
		{
			float z = Zoom;
			Matrix m = Camera(out _, out _);
			Vector2 at = Vector2.Transform(OnPixels(drawPos), m) / z;
			return (m, new Vector2(at.X - Main.screenWidth / z / 2f, at.Y));
		}

		/// <summary>
		/// Where the feet are drawn, on the screen's own pixels. The camera is on them too, and Terraria cuts the character's
		/// position down to them: with the feet in between, the character shook a pixel against the camera as they walked.
		/// </summary>
		public static Vector2 OnPixels(Vector2 at)
		{
			float z = Zoom;
			return new Vector2((float)Math.Round(at.X * z) / z, (float)Math.Round(at.Y * z) / z);
		}

		private static Matrix Camera(out Vector2 cam, out Vector2 view)
		{
			float z = Zoom;
			// Camera: centred on the middle of the player (Kris is 38 tall), kept inside the map
			view = new(Main.screenWidth / z, Main.screenHeight / z);
			cam = OnPixels(drawPos) - new Vector2(0f, 19f) - view / 2f;
			Vector2 size = new(Map.PixelW, Map.PixelH);
			cam.X = size.X <= view.X ? (size.X - view.X) / 2f : MathHelper.Clamp(cam.X, 0f, size.X - view.X);
			cam.Y = size.Y <= view.Y ? (size.Y - view.Y) / 2f : MathHelper.Clamp(cam.Y, 0f, size.Y - view.Y);
			cam = OnPixels(cam);
			return Matrix.CreateTranslation(-cam.X, -cam.Y, 0f) * Matrix.CreateScale(z, z, 1f);
		}

		private static void Draw(SpriteBatch sb)
		{
			float z = Zoom;
			Matrix m = Camera(out Vector2 cam, out Vector2 view);

			SpriteBatch oldSb = DrDraw.Sb;
			Matrix oldT = DrDraw.Transform;
			DrDraw.Sb = sb;
			sb.End();
			try
			{
				// Background: plain black (the Dark World void)
				sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Matrix.Identity);
				DrDraw.Transform = Matrix.Identity;
				DrDraw.Rect(0, 0, Main.screenWidth, Main.screenHeight, Color.Black);
				sb.End();

				sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, m);
				DrDraw.Transform = m;
				Map.Actors.Clear();
				// (While someone seals the fountain, only they are there to see)
				if (!DarkSeal.OnStage)
				{
					Map.Actors.AddRange(DarkBits.Actors(age));
					if (!DarkFall.Active)
						foreach (DarkFoe f in DarkFoes.In(Map))
							if (!DarkFoes.InBattle(f))
								Map.Actors.Add((f.Pos.Y, f.Draw));
				}
				Map.Draw(cam, view, age);
				if (!DarkSeal.OnStage)
					DarkBits.DrawMotes(new RectangleF(cam.X, cam.Y, view.X, view.Y), age);
				DarkWayOut.Draw(sb, m, z, age);
				// (In a battle, the battle draws them)
				if (!DarkFall.Active && !Battle.BattleSystem.Active && !DarkSeal.OnStage && !DarkWayOut.Rising)
					DrawPlayer(sb, m, z);
				Map.DrawOver(cam, view, drawPos, age);
				DarkWayOut.DrawOver(age);
				DarkSeal.Draw(sb, m, z);
				sb.End();

				sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Matrix.Identity);
				DrDraw.Transform = Matrix.Identity;
				if (DoorDark > 0f)
					DrDraw.Rect(0, 0, Main.screenWidth, Main.screenHeight, Color.Black * DoorDark);
				DrawText(sb, z);
				if (DarkFall.Active)
				{
					sb.End();
					Matrix f = Matrix.CreateScale(z, z, 1f) * Matrix.CreateTranslation(Main.screenWidth / 2f, 0f, 0f);
					sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, null, f);
					DrDraw.Transform = f;
					DarkFall.Draw(sb, f, z, view.X / 2f);
				}
			}
			finally
			{
				DrDraw.Sb = oldSb;
				DrDraw.Transform = oldT;
				sb.End();
				sb.Begin(SpriteSortMode.Deferred, null, null, null, null, null, Matrix.Identity);
			}
		}

		/// <summary>
		/// The player's own Terraria character, at map scale: about Kris's height. Terraria only has side views, so
		/// walking up or down keeps the last left/right facing (Deltarune's sprites face 4 ways; this is the compromise).
		/// </summary>
		private static void DrawPlayer(SpriteBatch sb, Matrix m, float z)
		{
			// A soft shadow under the feet
			Vector2 feet = OnPixels(drawPos);
			DrDraw.Rect(feet.X - 7f, feet.Y - 1.5f, 14f, 3f, Color.Black * 0.5f);
			// Terraria's walk cycle is frames 6-19, spread over Kris's
			playerScreenY = Vector2.Transform(feet, m).Y;
			DrawHero(sb, m, z, feet, Facing, Walk.Walking || carried ? 6 + (int)(drawCycle * 14f) % 14 : 0, 0f, 0f, Vector2.One, null);
		}

		/// <summary>
		/// Map pixels to one of Terraria's world pixels on the character. Helmet to boots is about 47 of them, so 36 map pixels:
		/// a touch under Kris's 38, because armor, wings and a shield make Terraria characters up to twice as wide.
		/// </summary>
		public const float HeroScale = 0.75f;

		/// <summary>Whose character <see cref="DrawHero"/> draws, when it isn't the player's own.</summary>
		internal static Player Hero;

		private static readonly RasterizerState scissor = new() { CullMode = CullMode.None, ScissorTestEnable = true };

		/// <summary>
		/// The player's character with their feet at a point of <paramref name="m"/>'s space, in one of Terraria's body frames,
		/// spun around their middle, faded (0 is solid), squashed at the feet, or only between two heights (for the fall).
		/// The batch is begun with <paramref name="m"/> before and after.
		/// </summary>
		public static void DrawHero(SpriteBatch sb, Matrix m, float z, Vector2 feet, int dir, int frame, float spin, float fade, Vector2 squash, (float top, float bottom)? clip)
		{
			if (DrDraw.Traced != null)
			{
				DrDraw.Trace("hero", feet.X, feet.Y);
				return;
			}
			Player p = Hero ?? Main.LocalPlayer;
			Rectangle oldBody = p.bodyFrame, oldLeg = p.legFrame;
			int oldDir = p.direction, oldAnim = p.itemAnimation, oldFade = p.immuneAlpha;
			Player.CompositeArmData oldFront = p.compositeFrontArm, oldBack = p.compositeBackArm;
			float oldGfx = p.gfxOffY;
			Rectangle oldScissor = sb.GraphicsDevice.ScissorRectangle;
			try
			{
				p.direction = dir;
				p.itemAnimation = 0;
				// (Terraria's blinking after a hit, which a battle leaves on)
				p.immuneAlpha = 0;
				p.compositeFrontArm = default;
				p.compositeBackArm = default;
				p.gfxOffY = 0f;
				int frameH = p.bodyFrame.Height > 0 ? p.bodyFrame.Height : 56;
				p.bodyFrame.Y = frame * frameH;
				p.legFrame.Y = frame * frameH;

				float scale = HeroScale * z;
				Vector2 feetScreen = Vector2.Transform(feet, m);
				Matrix shape = squash == Vector2.One ? Matrix.Identity
					: Matrix.CreateTranslation(-feetScreen.X, -feetScreen.Y, 0f) * Matrix.CreateScale(squash.X, squash.Y, 1f) * Matrix.CreateTranslation(feetScreen.X, feetScreen.Y, 0f);
				sb.End();
				if (clip is (float top, float bottom))
				{
					int y0 = Math.Clamp((int)Math.Round(Vector2.Transform(new Vector2(0f, top), m).Y), 0, Main.screenHeight);
					int y1 = Math.Clamp((int)Math.Round(Vector2.Transform(new Vector2(0f, bottom), m).Y), y0, Main.screenHeight);
					sb.GraphicsDevice.ScissorRectangle = new Rectangle(0, y0, Main.screenWidth, y1 - y0);
				}
				sb.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, clip != null ? scissor : RasterizerState.CullNone, null, shape);
				DrawingPlayer = true;
				// The middle of a pixel: far out in the world a float is only good to 1/128, and Terraria cuts it down to whole pixels
				Vector2 onPixel = new((float)Math.Floor(feetScreen.X + 0.5f) + 0.5f, (float)Math.Floor(feetScreen.Y + 0.5f) + 0.5f);
				Vector2 position = Main.screenPosition + onPixel - new Vector2(p.width / 2f, p.height);
				Main.PlayerRenderer.DrawPlayer(Main.Camera, p, position, spin, new Vector2(p.width, p.height) / 2f, fade, scale);
			}
			finally
			{
				DrawingPlayer = false;
				p.bodyFrame = oldBody;
				p.legFrame = oldLeg;
				p.direction = oldDir;
				p.itemAnimation = oldAnim;
				p.immuneAlpha = oldFade;
				p.compositeFrontArm = oldFront;
				p.compositeBackArm = oldBack;
				p.gfxOffY = oldGfx;
				sb.End();
				if (clip != null)
					sb.GraphicsDevice.ScissorRectangle = oldScissor;
				sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, m);
			}
		}

		/// <summary>
		/// Deltarune's Dark World text box (scr_dbox and obj_dialoguer, in its 640x480 screen): along the bottom, or the top
		/// when the player is past 250 of 480 down the screen.
		/// </summary>
		private static void DrawText(SpriteBatch sb, float z)
		{
			if (Text == "")
				return;
			float scale = z / 2f;
			Matrix m = Matrix.CreateScale(scale, scale, 1f) * Matrix.CreateTranslation((float)Math.Round((Main.screenWidth - 640f * scale) / 2f), 0f, 0f);
			sb.End();
			sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, m);
			DrDraw.Transform = m;
			float over = playerScreenY / scale;
			// (Someone who's talking is a lot taller than the player: the box stays off their face)
			if (DarkTalk.With is DarkCast who)
				over += (who.Feet.Y - 36f - Pos.Y) * 2f;
			bool top = over > 250f;
			float y = top ? 2f : 312f;
			// The corner jewels turn a frame every 10 of Deltarune's
			DrDraw.DarkBox(24f, y, 616f, y + 166f, textAge / 20);
			DrDraw.Write(Text, textShown, 58f, y + 28f, Color.White, DrDraw.WriterH, DrDraw.DarkWriterV);
			if (DarkTalk.Asking && textShown >= Text.Length)
				DarkTalk.DrawChoice(y + 28f + 2f * DrDraw.DarkWriterV);
			sb.End();
			sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Matrix.Identity);
			DrDraw.Transform = Matrix.Identity;
		}
	}

	/// <summary>A float rectangle (XNA's Rectangle is whole pixels).</summary>
	public readonly struct RectangleF
	{
		public readonly float X, Y, W, H;
		public RectangleF(float x, float y, float w, float h)
		{
			X = x;
			Y = y;
			W = w;
			H = h;
		}

		public Vector2 Center => new(X + W / 2f, Y + H / 2f);
		public bool Touches(RectangleF o) => X < o.X + o.W && o.X < X + W && Y < o.Y + o.H && o.Y < Y + H;
	}
}
