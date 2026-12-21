using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MercyMode.Battle;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// The Dark World: a top-down area drawn over the whole screen, where the player walks around as their own Terraria
	/// character with Deltarune's movement (8 directions, no inertia, diagonals at full speed on both axes, hold to run).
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
		/// <summary>The player's feet, in map pixels (Deltarune-sized pixels: a tile is 20).</summary>
		public static Vector2 Pos;
		public static int Facing = 1;
		/// <summary>Ticks spent moving (the walk cycle), and holding run.</summary>
		private static int walkTicks, runTicks;
		private static bool moving;
		public static string Text = "";
		private static int textAge, textShown;
		private static int age;

		/// <summary>Collision box at the feet, like Deltarune's (the head can overlap walls above you).</summary>
		public const float BoxW = 14f, BoxH = 8f;
		/// <summary>Map pixels per tick. Walk 2 = Deltarune's 4 px a frame at 30 fps; running builds up to 4.</summary>
		public const float WalkSpeed = 2f, RunSpeed = 3f, RunSpeedMax = 4f;

		/// <summary>Whether DrawPlayer is running for the Dark World (lit fully, not by the tile the player stands on).</summary>
		public static bool DrawingPlayer;
		private static float playerScreenY;

		public override void Load()
		{
			if (Main.dedServ)
				return;
			On_Lighting.GetColor_int_int += (orig, x, y) => DrawingPlayer ? Color.White : orig(x, y);
		}

		public static void Enter(Player p)
		{
			Map = DarkMap.Test();
			Pos = Map.Start;
			Facing = p.direction;
			walkTicks = runTicks = 0;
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
			DarkFall.Stop();
		}

		/// <summary>Out through the fountain (or /darkworld exit).</summary>
		public static void Exit()
		{
			if (!Active)
				return;
			Leave();
			DarkFountain.ReturnFromDarkWorld();
		}

		public static void Show(string text)
		{
			Text = DrDraw.WrapColumns(text, DrDraw.WriterColumns);
			textAge = 0;
			textShown = 0;
		}

		public override void OnWorldUnload()
		{
			Leave();
			DarkFall.ForgetSeen();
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
			age++;
			if (DarkFall.Active)
			{
				DarkFall.Update(Main.screenWidth / Zoom / 2f);
				if (!DarkFall.Active)
					Show("* (You fell into a strange, dark place.)");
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
					if (DrDraw.WriterSounds(Text[textShown]))
						DarkFountain.Sound("text", SoundID.MenuTick, Main.LocalPlayer.Center);
					textShown++;
				}
				else if (done && Pressed(Keys.Z))
					Text = "";
				moving = false;
				return;
			}

			int dx = (Held(Keys.Right) ? 1 : 0) - (Held(Keys.Left) ? 1 : 0);
			int dy = (Held(Keys.Down) ? 1 : 0) - (Held(Keys.Up) ? 1 : 0);
			bool run = Held(Keys.X) || !Main.dedServ && PlayerInput.Triggers.Current.SmartSelect;
			runTicks = run && (dx != 0 || dy != 0) ? runTicks + 1 : 0;
			float speed = !run ? WalkSpeed : runTicks > 60 ? RunSpeedMax : runTicks > 20 ? (RunSpeed + RunSpeedMax) / 2f : RunSpeed;
			if (dx != 0)
				Facing = dx;
			moving = dx != 0 || dy != 0;
			walkTicks = moving ? walkTicks + 1 : 0;
			// Axis by axis, so you slide along walls
			Move(dx * speed, 0f);
			Move(0f, dy * speed);

			if (Pressed(Keys.Z))
				Interact();
		}

		/// <summary>Moves a pixel at a time, stopping at the first solid tile.</summary>
		private static void Move(float mx, float my)
		{
			float total = Math.Max(Math.Abs(mx), Math.Abs(my));
			if (total <= 0f)
				return;
			Vector2 step = new Vector2(mx, my) / total;
			float done = 0f;
			while (done < total)
			{
				float part = Math.Min(1f, total - done);
				Vector2 next = Pos + step * part;
				if (Map.Blocked(Box(next)))
					return;
				Pos = next;
				done += part;
			}
		}

		public static RectangleF Box(Vector2 feet) => new(feet.X - BoxW / 2f, feet.Y - BoxH, BoxW, BoxH);

		/// <summary>Z: whatever is just in front of (or under) the player.</summary>
		private static void Interact()
		{
			// Check the feet and a little ahead in the direction they face
			foreach (Vector2 probe in new[] { Pos, Pos + new Vector2(Facing * 14f, 0f), Pos + new Vector2(0f, -16f), Pos + new Vector2(0f, 10f) })
			{
				char c = Map.At(probe);
				switch (c)
				{
					case 'F':
						DarkFountain.Sound("fountainmake", SoundID.Item8, Main.LocalPlayer.Center);
						Exit();
						return;
					case 'S':
						DarkFountain.Sound("heal", SoundID.Item4, Main.LocalPlayer.Center);
						Show("* (The darkness hums quietly.)\n* (You feel like this is only a test.)");
						return;
					case 'B':
						Show("* (A crate. It's locked tight.)");
						return;
				}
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
				if (l.Name.Contains("Logic") || l.Name.Contains("Ingame Options") || l.Name.Contains("Cursor") || l.Name.Contains("Player Chat"))
					continue;
				l.Active = false;
			}
			int index = layers.FindIndex(l => l.Name.Contains("Ingame Options"));
			if (index < 0)
				index = layers.FindIndex(l => l.Name.Contains("Player Chat"));
			if (index < 0)
				index = layers.Count;
			layers.Insert(index, new LegacyGameInterfaceLayer("MercyMode: Dark World", () =>
			{
				Draw(Main.spriteBatch);
				return true;
			}, InterfaceScaleType.None));
		}

		/// <summary>Screen pixels per map pixel: the screen shows 240 map pixels top to bottom, like Deltarune's 320x240.</summary>
		private static float Zoom => Math.Max(1, Main.screenHeight) / 240f;

		/// <summary>The camera (map pixels to screen), and where the player's feet are in it, in the fall's coordinates.</summary>
		private static (Matrix m, Vector2 feet) View()
		{
			float z = Zoom;
			Matrix m = Camera(out _, out _);
			Vector2 at = Vector2.Transform(Pos, m) / z;
			return (m, new Vector2(at.X - Main.screenWidth / z / 2f, at.Y));
		}

		private static Matrix Camera(out Vector2 cam, out Vector2 view)
		{
			float z = Zoom;
			// Camera: centred on the player, kept inside the map
			view = new(Main.screenWidth / z, Main.screenHeight / z);
			cam = Pos - new Vector2(0f, 16f) - view / 2f;
			Vector2 size = new(Map.Width * DarkMap.Tile, Map.Height * DarkMap.Tile);
			cam.X = size.X <= view.X ? (size.X - view.X) / 2f : MathHelper.Clamp(cam.X, 0f, size.X - view.X);
			cam.Y = size.Y <= view.Y ? (size.Y - view.Y) / 2f : MathHelper.Clamp(cam.Y, 0f, size.Y - view.Y);
			cam = new Vector2((float)Math.Round(cam.X), (float)Math.Round(cam.Y));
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
				Map.Draw(cam, view, age);
				if (!DarkFall.Active)
					DrawPlayer(sb, m, z);
				Map.DrawOver(cam, view, Pos, age);
				sb.End();

				sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Matrix.Identity);
				DrDraw.Transform = Matrix.Identity;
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
			DrDraw.Rect(Pos.X - 7f, Pos.Y - 1.5f, 14f, 3f, Color.Black * 0.5f);
			// Terraria's walk cycle is frames 6-19
			playerScreenY = Vector2.Transform(Pos, m).Y;
			DrawHero(sb, m, z, Pos, Facing, moving ? 6 + walkTicks / 4 % 14 : 0, 0f, 0f, Vector2.One, null);
		}

		private static readonly RasterizerState scissor = new() { CullMode = CullMode.None, ScissorTestEnable = true };

		/// <summary>
		/// The player's character with their feet at a point of <paramref name="m"/>'s space, in one of Terraria's body frames,
		/// spun around their middle, faded (0 is solid), squashed at the feet, or only between two heights (for the fall).
		/// The batch is begun with <paramref name="m"/> before and after.
		/// </summary>
		public static void DrawHero(SpriteBatch sb, Matrix m, float z, Vector2 feet, int dir, int frame, float spin, float fade, Vector2 squash, (float top, float bottom)? clip)
		{
			Player p = Main.LocalPlayer;
			Rectangle oldBody = p.bodyFrame, oldLeg = p.legFrame;
			int oldDir = p.direction, oldAnim = p.itemAnimation;
			Player.CompositeArmData oldFront = p.compositeFrontArm, oldBack = p.compositeBackArm;
			float oldGfx = p.gfxOffY;
			Rectangle oldScissor = sb.GraphicsDevice.ScissorRectangle;
			try
			{
				p.direction = dir;
				p.itemAnimation = 0;
				p.compositeFrontArm = default;
				p.compositeBackArm = default;
				p.gfxOffY = 0f;
				int frameH = p.bodyFrame.Height > 0 ? p.bodyFrame.Height : 56;
				p.bodyFrame.Y = frame * frameH;
				p.legFrame.Y = frame * frameH;

				// The character is ~42 world px tall; Kris is ~38 map px
				float scale = 0.9f * z;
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
				Vector2 position = Main.screenPosition + feetScreen - new Vector2(p.width / 2f, p.height);
				Main.PlayerRenderer.DrawPlayer(Main.Camera, p, position, spin, new Vector2(p.width, p.height) / 2f, fade, scale);
			}
			finally
			{
				DrawingPlayer = false;
				p.bodyFrame = oldBody;
				p.legFrame = oldLeg;
				p.direction = oldDir;
				p.itemAnimation = oldAnim;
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
			bool top = playerScreenY / scale > 250f;
			float y = top ? 2f : 312f;
			// The corner jewels turn a frame every 10 of Deltarune's
			DrDraw.DarkBox(24f, y, 616f, y + 166f, textAge / 20);
			DrDraw.Write(Text, textShown, 58f, y + 28f, Color.White, DrDraw.WriterH, DrDraw.DarkWriterV);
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
	}
}

namespace MercyMode.DarkWorld
{
	/// <summary>Terraria's music goes quiet in the Dark World (the overworld's track would be odd there).</summary>
	public class DarkWorldQuiet : Terraria.ModLoader.ModSceneEffect
	{
		public override int Music => 0;
		public override Terraria.ModLoader.SceneEffectPriority Priority => Terraria.ModLoader.SceneEffectPriority.BossHigh;
		public override bool IsSceneEffectActive(Terraria.Player player) => DarkWorldSystem.Active;
	}
}
