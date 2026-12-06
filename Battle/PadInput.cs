using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.GameInput;
using Terraria.ModLoader;

namespace MercyMode.Battle
{
	/// <summary>
	/// Controller input for the battle screen. The battle locks the player's controls, and with them Terraria's own
	/// gamepad triggers, so the pad is read straight from FNA once a tick, the same way the keyboard is read from
	/// Main.keyState.
	///
	/// Each battle key takes the pad buttons bound to it on the Gamepad side of Settings > Controls, if any; with none
	/// bound it uses the Deltarune-style defaults: A confirm, B back (held: slow SOUL), D-pad and left stick to move,
	/// X shows or hides the effects list. Join Battle and the other outside-the-battle keys only take a pad button the
	/// player bound themselves, since outside a battle every default button already does something in Terraria.
	/// </summary>
	public class PadInput : ModSystem
	{
		private static GamePadState now, old;
		private static bool any;

		// The left stick as one of four directions, for menus: only the stronger axis counts, so a slightly diagonal
		// push moves the cursor one way. Turns on past 0.6 and off below 0.35, so a stick resting near the edge
		// doesn't flicker and step the menu twice.
		private static Keys stickDir, stickDirOld;
		private const float StickOn = 0.6f, StickOff = 0.35f;
		// For held movement (the SOUL), each axis on its own: diagonals work, like holding two arrows
		private const float StickHeld = 0.5f;

		private static readonly Dictionary<Keys, Buttons[]> Defaults = new()
		{
			[Keys.Z] = new[] { Buttons.A },
			[Keys.X] = new[] { Buttons.B },
			[Keys.Up] = new[] { Buttons.DPadUp },
			[Keys.Down] = new[] { Buttons.DPadDown },
			[Keys.Left] = new[] { Buttons.DPadLeft },
			[Keys.Right] = new[] { Buttons.DPadRight },
		};
		private static readonly Buttons[] BuffsDefault = { Buttons.X };

		/// <summary>Whether the player is on a controller right now (Terraria switches on the last input it saw).</summary>
		public static bool UsingPad => !Main.dedServ && PlayerInput.UsingGamepad;

		public override void PostUpdateInput()
		{
			if (Main.dedServ)
				return;
			old = now;
			stickDirOld = stickDir;
			any = false;
			now = default;
			try
			{
				// Any connected pad counts (Terraria itself takes whichever one is plugged in)
				for (PlayerIndex i = PlayerIndex.One; i <= PlayerIndex.Four; i++)
				{
					GamePadState s = GamePad.GetState(i);
					if (!s.IsConnected)
						continue;
					now = s;
					any = true;
					break;
				}
			}
			catch (Exception)
			{
				// No gamepad subsystem: the keyboard still works
			}
			Vector2 st = any ? now.ThumbSticks.Left : Vector2.Zero;
			float ax = Math.Abs(st.X), ay = Math.Abs(st.Y);
			float m = Math.Max(ax, ay);
			if (m < StickOff)
				stickDir = Keys.None;
			else if (m > StickOn || stickDir != Keys.None)
				// XNA's stick Y is up-positive
				stickDir = ax > ay ? (st.X > 0 ? Keys.Right : Keys.Left) : (st.Y > 0 ? Keys.Up : Keys.Down);
		}

		public override void Unload()
		{
			now = old = default;
			any = false;
			stickDir = stickDirOld = Keys.None;
		}

		/// <summary>The pad buttons for one of the battle's Deltarune keys: bound in Controls, else the defaults.</summary>
		private static IEnumerable<Buttons> ButtonsFor(Keys deltaruneKey)
		{
			if (MercyMode.BattleKeys != null && MercyMode.BattleKeys.TryGetValue(deltaruneKey, out ModKeybind bind))
			{
				List<Buttons> bound = BoundButtons(bind);
				if (bound.Count > 0)
					return bound;
			}
			return Defaults.TryGetValue(deltaruneKey, out Buttons[] d) ? d : Array.Empty<Buttons>();
		}

		/// <summary>
		/// The pad buttons bound to a keybind on the Gamepad side of Controls (gameplay and UI both). Terraria stores
		/// them by their Buttons names ("A", "DPadUp", "LeftTrigger"...); anything it can't read is skipped.
		/// </summary>
		public static List<Buttons> BoundButtons(ModKeybind bind)
		{
			var list = new List<Buttons>();
			if (bind == null || Main.dedServ)
				return list;
			foreach (InputMode mode in new[] { InputMode.XBoxGamepad, InputMode.XBoxGamepadUI })
			{
				try
				{
					foreach (string k in bind.GetAssignedKeys(mode))
						if (Enum.TryParse(k, out Buttons b) && !list.Contains(b))
							list.Add(b);
				}
				catch (KeyNotFoundException)
				{
					// Not in the profile yet
				}
			}
			return list;
		}

		private static bool Down(GamePadState s, Buttons b) => s.IsButtonDown(b);

		/// <summary>A battle key's pad buttons went down this tick (or the left stick was pushed that way).</summary>
		public static bool Pressed(Keys deltaruneKey)
		{
			if (!any)
				return false;
			foreach (Buttons b in ButtonsFor(deltaruneKey))
				if (Down(now, b) && !Down(old, b))
					return true;
			return IsDirection(deltaruneKey) && stickDir == deltaruneKey && stickDirOld != deltaruneKey;
		}

		/// <summary>A battle key's pad buttons are down (or the left stick is held that way).</summary>
		public static bool Held(Keys deltaruneKey)
		{
			if (!any)
				return false;
			foreach (Buttons b in ButtonsFor(deltaruneKey))
				if (Down(now, b))
					return true;
			Vector2 st = now.ThumbSticks.Left;
			return deltaruneKey switch
			{
				Keys.Right => st.X > StickHeld,
				Keys.Left => st.X < -StickHeld,
				Keys.Up => st.Y > StickHeld,
				Keys.Down => st.Y < -StickHeld,
				_ => false,
			};
		}

		/// <summary>One of a keybind's own pad buttons went down this tick. <paramref name="fallback"/> if none bound.</summary>
		public static bool BindPressed(ModKeybind bind, Buttons[] fallback = null)
		{
			if (!any)
				return false;
			List<Buttons> buttons = BoundButtons(bind);
			IEnumerable<Buttons> use = buttons.Count > 0 ? buttons : fallback ?? Array.Empty<Buttons>();
			foreach (Buttons b in use)
				if (Down(now, b) && !Down(old, b))
					return true;
			return false;
		}

		/// <summary>The show/hide effects key on the pad (X unless bound).</summary>
		public static bool BuffsPressed() => BindPressed(MercyMode.BuffsKey, BuffsDefault);

		/// <summary>What to call a battle key on screen: its pad button while the player is on a controller.</summary>
		public static string Glyph(Keys deltaruneKey, string keyboard)
		{
			if (!UsingPad)
				return keyboard;
			foreach (Buttons b in ButtonsFor(deltaruneKey))
				return ButtonName(b);
			return keyboard;
		}

		public static string BuffsGlyph(string keyboard)
		{
			if (!UsingPad)
				return keyboard;
			List<Buttons> bound = BoundButtons(MercyMode.BuffsKey);
			return ButtonName(bound.Count > 0 ? bound[0] : BuffsDefault[0]);
		}

		private static string ButtonName(Buttons b) => b switch
		{
			Buttons.LeftShoulder => "LB",
			Buttons.RightShoulder => "RB",
			Buttons.LeftTrigger => "LT",
			Buttons.RightTrigger => "RT",
			Buttons.Back => "BACK",
			Buttons.Start => "START",
			_ => b.ToString().ToUpperInvariant(),
		};

		private static bool IsDirection(Keys k) => k is Keys.Up or Keys.Down or Keys.Left or Keys.Right;
	}
}
