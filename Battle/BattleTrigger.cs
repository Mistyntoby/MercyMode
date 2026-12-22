using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace MercyMode.Battle
{
	/// <summary>What starts a battle on its own (Mercy Mode config, "Battle trigger").</summary>
	public enum BattleTriggerMode
	{
		/// <summary>Touching or hitting an enemy starts a battle (the original behaviour).</summary>
		Automatic,
		/// <summary>Bosses start on contact or hit as usual; regular enemies only with the Start Battle key.</summary>
		HotkeyForEnemies,
		/// <summary>Nothing starts on its own: only the Start Battle key (boulders still roll in).</summary>
		HotkeyOnly,
	}

	/// <summary>
	/// Starting battles on purpose: the Start Battle key picks the eligible enemy closest to the cursor (within range of the
	/// player, in line of sight) and starts a battle with it; while the key is held the target is marked. Also the quick
	/// toggle for battles with regular enemies, and the rules for which hits start a battle on their own.
	/// </summary>
	public class BattleTrigger : ModSystem
	{
		/// <summary>How far from the player (in pixels, to the nearest edge of its hitbox) the Start Battle key reaches.</summary>
		public const float Range = 30 * 16f;

		public static BattleTriggerMode Mode => ModContent.GetInstance<MercyConfig>()?.BattleTrigger ?? BattleTriggerMode.Automatic;

		/// <summary>Whether touching or hitting this NPC starts a battle by itself, in the current mode.</summary>
		public static bool AutoStarts(NPC npc) => Mode switch
		{
			BattleTriggerMode.Automatic => true,
			BattleTriggerMode.HotkeyForEnemies => EncounterRegistry.IsBossFight(EncounterRegistry.ResolveRoot(npc)),
			_ => false,
		};

		/// <summary>
		/// Whether a hit by this projectile counts as the player attacking (and may start a battle). Summons of every
		/// kind never do (minions, sentries and their shots), and neither does a modded projectile that didn't come from
		/// the weapon in hand: other mods' companions (JoJoStands' stands) are projectiles that aren't flagged as minions,
		/// and they dragged their owner into battles they couldn't use them in.
		/// </summary>
		public static bool IsWeaponHit(Projectile p)
		{
			if (p.minion || p.sentry || p.minionSlots > 0f || ProjectileID.Sets.MinionShot[p.type] || ProjectileID.Sets.SentryShot[p.type])
				return false;
			if (p.ModProjectile != null && !WeaponShot.FromHeldWeapon(p))
				return false;
			return true;
		}

		// ---- the Start Battle key ----

		/// <summary>The enemy the key is aimed at right now (null: none in reach), for the marker.</summary>
		private static NPC marked;
		/// <summary>When the "nothing in reach" popup last showed (so holding the key doesn't spam it).</summary>
		private static uint lastMiss;

		/// <summary>
		/// The eligible enemy closest to <paramref name="aim"/>: within <see cref="Range"/> of the player and in line of
		/// sight. Worms and other multi-part enemies count by whichever part is closest (the battle is with the whole).
		/// </summary>
		public static NPC FindTarget(Player player, Vector2 aim)
		{
			NPC best = null;
			float bestDist = float.MaxValue;
			var checkedRoots = new Dictionary<int, bool>();
			foreach (NPC n in Main.ActiveNPCs)
			{
				if (n.life <= 0 || n.friendly || n.townNPC)
					continue;
				Rectangle box = n.Hitbox;
				if (Vector2.Distance(box.ClosestPointInRect(player.Center), player.Center) > Range)
					continue;
				// Someone else's battle (multiplayer): the join key is for those
				if (Net.BattleNet.IsFrozen(n))
					continue;
				NPC root = EncounterRegistry.ResolveRoot(n);
				if (!checkedRoots.TryGetValue(root.whoAmI, out bool ok))
					checkedRoots[root.whoAmI] = ok = EncounterRegistry.Eligible(root);
				if (!ok)
					continue;
				if (!Collision.CanHitLine(player.position, player.width, player.height, n.position, n.width, n.height))
					continue;
				float d = Vector2.DistanceSquared(box.ClosestPointInRect(aim), aim);
				if (d < bestDist)
				{
					bestDist = d;
					best = n;
				}
			}
			return best;
		}

		/// <summary>The Start Battle key was pressed: a battle with the enemy nearest <paramref name="aim"/>, if any.</summary>
		public static bool StartFromHotkey(Player player, Vector2 aim)
		{
			if (BattleSystem.Active || player.dead)
				return false;
			if (ModContent.GetInstance<MercyConfig>()?.TurnBasedBattles == false)
			{
				Popup(player, "Battles are off");
				return false;
			}
			NPC target = FindTarget(player, aim);
			if (target == null)
			{
				Popup(player, "No enemy nearby");
				return false;
			}
			BattleSystem.TryStart(target, player, "hotkey");
			return true;
		}

		private static void Popup(Player player, string text)
		{
			if (Main.dedServ || Main.GameUpdateCount - lastMiss < 30)
				return;
			lastMiss = Main.GameUpdateCount;
			CombatText.NewText(player.Hitbox, MercyMode.Gray, text);
		}

		/// <summary>
		/// The real keys for a keybind, from both the gameplay and the inventory side. A keybind with no key at all (or
		/// only "None") falls back to <paramref name="fallback"/>: the Start Battle key still answers to V even if the
		/// binding came out blank (it did for the first tester).
		/// </summary>
		public static List<Keys> KeysOf(ModKeybind bind, string fallback)
		{
			var keys = new List<Keys>();
			foreach (string k in MercyMode.AssignedKeys(bind))
				if (System.Enum.TryParse(k, out Keys key) && key != Keys.None && !keys.Contains(key))
					keys.Add(key);
			if (keys.Count == 0 && fallback != null && System.Enum.TryParse(fallback, out Keys def))
				keys.Add(def);
			return keys;
		}

		private static bool Typing => Main.drawingPlayerChat || Main.editSign || Main.editChest || Main.blockInput || !Main.hasFocus;

		/// <summary>Pressed this frame: Terraria's own trigger, or the key itself read off the keyboard.</summary>
		private static bool Pressed(ModKeybind bind, string fallback)
		{
			if (bind == null || Typing)
				return false;
			if (bind.JustPressed)
				return true;
			foreach (Keys key in KeysOf(bind, fallback))
				if (Main.keyState.IsKeyDown(key) && !Main.oldKeyState.IsKeyDown(key))
					return true;
			return false;
		}

		private static bool Held(ModKeybind bind, string fallback)
		{
			if (bind == null || Typing)
				return false;
			if (bind.Current)
				return true;
			foreach (Keys key in KeysOf(bind, fallback))
				if (Main.keyState.IsKeyDown(key))
					return true;
			return false;
		}

		/// <summary>Presses caught by Terraria's trigger hook (<see cref="BattleTriggerPlayer"/>), handled on the next input read.</summary>
		internal static bool startQueued, toggleQueued;
		private static uint lastStart, lastToggle;

		// Read with the battle's own keys (PostUpdateInput), every frame the game reads input
		public override void PostUpdateInput()
		{
			if (Main.dedServ || Main.gameMenu)
				return;
			Player me = Main.LocalPlayer;
			if (me == null || !me.active)
				return;
			bool toggle = toggleQueued || Pressed(MercyMode.ToggleEnemyBattlesKey, null);
			bool start = startQueued || Pressed(MercyMode.StartBattleKey, "V");
			toggleQueued = startQueued = false;
			// (Both paths can see the same press: once per few ticks)
			if (toggle && Main.GameUpdateCount - lastToggle > 10)
			{
				lastToggle = Main.GameUpdateCount;
				ToggleEnemyBattles();
			}
			if (BattleSystem.Active || me.dead || Net.BattleNet.Online && Net.BattleNet.RequestPending)
				return;
			if (start && Main.GameUpdateCount - lastStart > 10)
			{
				lastStart = Main.GameUpdateCount;
				bool started = StartFromHotkey(me, Main.MouseWorld);
				ModContent.GetInstance<MercyMode>().Logger.Info($"Start Battle pressed ({Mode}): {(started ? "started" : "no battle")}");
			}
		}

		public override void PostUpdateEverything()
		{
			marked = null;
			if (Main.dedServ || Main.gameMenu || BattleSystem.Active)
				return;
			Player me = Main.LocalPlayer;
			if (me != null && me.active && !me.dead && Held(MercyMode.StartBattleKey, "V"))
				marked = FindTarget(me, Main.MouseWorld);
		}

		/// <summary>What the Start Battle key sees right now, for /mmbattle hotkey.</summary>
		public static List<string> Diagnose(Player player)
		{
			var lines = new List<string>
			{
				$"* Mode: {Mode}. Battles: {(ModContent.GetInstance<MercyConfig>()?.TurnBasedBattles != false ? "on" : "OFF")}, with regular enemies: {(ModContent.GetInstance<MercyConfig>()?.BattlesWithEnemies != false ? "on" : "OFF")}.",
				$"* Start Battle bound to: [{string.Join(", ", MercyMode.AssignedKeys(MercyMode.StartBattleKey))}] (answers to: {string.Join(", ", KeysOf(MercyMode.StartBattleKey, "V"))}).",
				$"* Toggle key bound to: [{string.Join(", ", MercyMode.AssignedKeys(MercyMode.ToggleEnemyBattlesKey))}].",
			};
			int near = 0, eligible = 0, inSight = 0;
			foreach (NPC n in Main.ActiveNPCs)
			{
				if (n.friendly || n.townNPC || Vector2.Distance(n.Hitbox.ClosestPointInRect(player.Center), player.Center) > Range)
					continue;
				near++;
				if (!EncounterRegistry.Eligible(EncounterRegistry.ResolveRoot(n)))
					continue;
				eligible++;
				if (Collision.CanHitLine(player.position, player.width, player.height, n.position, n.width, n.height))
					inSight++;
			}
			NPC target = FindTarget(player, Main.MouseWorld);
			lines.Add($"* Within 30 tiles: {near} enemies, {eligible} can battle, {inSight} in sight. Target at the cursor: {target?.FullName ?? "none"}.");
			return lines;
		}

		/// <summary>Flips "Battles with regular enemies" and saves the config, so it isn't a trip to the menu each time.</summary>
		public static void ToggleEnemyBattles()
		{
			var config = ModContent.GetInstance<MercyConfig>();
			if (config == null)
				return;
			config.BattlesWithEnemies = !config.BattlesWithEnemies;
			try
			{
				config.SaveChanges();
			}
			catch (System.Exception e)
			{
				ModContent.GetInstance<MercyMode>().Logger.Warn("Couldn't save the config after the toggle: " + e.Message);
			}
			Main.NewText(config.BattlesWithEnemies
				? "* Battles with regular enemies: ON"
				: "* Battles with regular enemies: OFF (bosses still battle)", MercyMode.MercyYellow);
		}

		// ---- the marker ----

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
		{
			int at = layers.FindIndex(l => l.Name == "Vanilla: Entity Health Bars");
			if (at < 0)
				at = 0;
			layers.Insert(at, new LegacyGameInterfaceLayer("MercyMode: Battle Target", () =>
			{
				if (marked != null && marked.active && !BattleSystem.Active)
					DrawMarker(Main.spriteBatch, marked);
				return true;
			}, InterfaceScaleType.Game));
		}

		/// <summary>Yellow corner brackets around the target and a small arrow over it, bobbing.</summary>
		private static void DrawMarker(SpriteBatch sb, NPC n)
		{
			Texture2D px = TextureAssets.MagicPixel.Value;
			Rectangle box = n.Hitbox;
			box.Inflate(6, 6);
			box.Offset((int)-Main.screenPosition.X, (int)-Main.screenPosition.Y);
			float pulse = 0.75f + 0.25f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 8f);
			Color c = MercyMode.MercyYellow * pulse;
			int len = System.Math.Clamp(System.Math.Min(box.Width, box.Height) / 3, 6, 20);
			const int t = 2;
			void Line(int x, int y, int w, int h) => sb.Draw(px, new Rectangle(x, y, w, h), new Rectangle(0, 0, 1, 1), c);
			Line(box.Left, box.Top, len, t);
			Line(box.Left, box.Top, t, len);
			Line(box.Right - len, box.Top, len, t);
			Line(box.Right - t, box.Top, t, len);
			Line(box.Left, box.Bottom - t, len, t);
			Line(box.Left, box.Bottom - len, t, len);
			Line(box.Right - len, box.Bottom - t, len, t);
			Line(box.Right - t, box.Bottom - len, t, len);
			// The arrow: rows narrowing to a point, over the middle
			int cx = box.Center.X;
			int top = box.Top - 18 + (int)(System.Math.Sin(Main.GlobalTimeWrappedHourly * 5f) * 3f);
			for (int row = 0; row < 6; row++)
				Line(cx - (6 - row), top + row * 2, (6 - row) * 2, 2);
		}
	}

	/// <summary>Terraria's own trigger hook for our keys (the usual way mods read them), queued for <see cref="BattleTrigger"/>.</summary>
	public class BattleTriggerPlayer : ModPlayer
	{
		public override void ProcessTriggers(TriggersSet triggersSet)
		{
			if (MercyMode.StartBattleKey?.JustPressed == true)
				BattleTrigger.startQueued = true;
			if (MercyMode.ToggleEnemyBattlesKey?.JustPressed == true)
				BattleTrigger.toggleQueued = true;
		}
	}

	/// <summary>Remembers which projectiles came from the weapon in the owner's hand (directly, or from one that did).</summary>
	public class WeaponShot : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		private bool fromHeldWeapon;

		public static bool FromHeldWeapon(Projectile p) => p.TryGetGlobalProjectile(out WeaponShot w) && w.fromHeldWeapon;

		public override void OnSpawn(Projectile projectile, IEntitySource source)
		{
			fromHeldWeapon = source switch
			{
				// Fired by an item in use (not an accessory's on-hurt effect): only the one in hand counts
				IEntitySource_OnHurt => false,
				IEntitySource_WithStatsFromItem s => s.Player != null && s.Item != null && !s.Item.IsAir
					&& s.Player.HeldItem != null && s.Player.HeldItem.type == s.Item.type,
				// Split off a projectile that was (a bullet that bursts, a yoyo's string)
				EntitySource_Parent { Entity: Projectile parent } => FromHeldWeapon(parent),
				_ => false,
			};
		}
	}
}
