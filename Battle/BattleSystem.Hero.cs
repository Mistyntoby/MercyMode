using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using static MercyMode.Battle.BattleConstants;

namespace MercyMode.Battle
{
	/// <summary>
	/// The player's side of the battle screen: the Terraria character standing where Kris stands, its
	/// Deltarune-style poses, the intro glide, and the small animations around it (damage numbers, heal sparkles,
	/// screen shake).
	/// </summary>
	public partial class BattleSystem
	{
		/// <summary>True while the battle draws the player, so their colours ignore world lighting.</summary>
		public static bool DrawingHero;
		/// <summary>
		/// Multiplied into the hero's colours while drawing. White on the battle screen; the world's light at the
		/// player's spot while gliding in or out, so the battle sprite turns into exactly what the world shows.
		/// </summary>
		public static Color HeroLight = Color.White;

		/// <summary>True for the NPC the battle screen draws; the world copy is hidden so it never shows twice.</summary>
		public static bool IsBattleSprite(NPC npc)
		{
			if (!Active)
				return false;
			foreach (BattleEnemy en in Instance.enemies)
			{
				Encounter e = en.E;
				if (e.DrawNpc == npc || e.DrawWithTerraria && (e.Npc == npc || e.DrawParts().Contains(npc)))
					return true;
			}
			return false;
		}

		private enum HeroPose { Idle, AttackReady, Attack, ActReady, Act, ItemReady, Item, Defend, Victory }

		// scr_encountersetup: a lone Kris stands at (80, 140), 2x sprites, mywidth 68 / myheight 74
		private const float HeroX = 80, HeroY = 140, HeroHeight = 74;
		/// <summary>Bottom-centre of the character on the battle screen.</summary>
		private static readonly Vector2 HeroFeet = new(116, 216);
		private const float HeroScale = BattleCharacterScale;
		/// <summary>scr_moveheart: the SOUL leaves from (kris.x + 10, kris.y + 40).</summary>
		private static readonly Vector2 HeroHeart = new(HeroX + 10, HeroY + 40);

		// ---- intro timeline (ticks into the Intro phase) ----
		/// <summary>Hero and enemy glide from the world to their battle spots (and sizes) while the background fades in.</summary>
		private const int GlideTicks = 15 * TicksPerFrame;
		/// <summary>Then the hero swings their weapon (the weapon-draw sound plays)...</summary>
		private const int IntroSwingAt = GlideTicks + 3 * TicksPerFrame;
		private const int SwingFrames = 12; // attackframes 6 at speed 0.5
		/// <summary>The swing follows the weapon's own speed (its use time), within reason.</summary>
		private int WeaponSwingFrames => fightWeapon?.Item is Item w && w.useAnimation > 0
			? Math.Clamp((int)Math.Round(w.useAnimation / (float)TicksPerFrame), 6, 18) : SwingFrames;
		// The shortsword / spear stab, in Deltarune frames: wind-up, out, hold, back; reach and body lean in battle px
		private const float StabWindup = 2f, StabOut = 2f, StabHold = 3f, StabBack = 5f;
		private const float StabReach = 12f, StabLean = 4f;
		private float stabLean, stabStreak;
		/// <summary>...and once the swing is over the bottom UI glides up.</summary>
		private const int IntroPanelAt = IntroSwingAt + SwingFrames * TicksPerFrame;

		// ---- healing (Deltarune frames) ----
		/// <summary>The potion is raised and used this many frames into the ITEM pose; the heal lands then.</summary>
		private const int ItemUseFrame = 8;
		/// <summary>How long the potion takes to rise to its overhead spot.</summary>
		private const float ItemRiseFrames = 4f;
		/// <summary>The ITEM pose returns to idle shortly after the use frame.</summary>
		private const int ItemPoseFrames = ItemUseFrame + 8;
		/// <summary>Heal Prayer (an ACT) heals near the top of the ACT hop.</summary>
		private const int ActHealFrame = 4;

		private HeroPose heroPose = HeroPose.Idle;
		private float heroTimer; // Deltarune frames into the current pose
		private float hurtTimer = -1; // hurttimer, frames
		private Vector2 heroWorldScreen; // the player's feet in the world, in battle-screen coordinates
		private float heroWorldScale;
		private float shake; // obj_shake: 4 px, flips each frame, decays by 1 per frame
		private float pendingHealFx = -1; // frames until the heal lands
		private int pendingHealAmount;
		private readonly List<BattleEffect> effects = new();
		private int usedItemType;
		/// <summary>Frames of gun kick left after a shot (the weapon tips up and the hero rocks back).</summary>
		private float heroRecoil;
		private const float RecoilFrames = 6f;

		/// <summary>Afterimages left behind while gliding (obj_afterimage).</summary>
		private struct TrailPoint
		{
			public Vector2 HeroFeet;
			public float HeroScale;
			public float Age; // frames
		}
		private readonly List<TrailPoint> trail = new();
		private const int TrailLife = 8; // frames

		private void SetHeroPose(HeroPose pose)
		{
			heroPose = pose;
			heroTimer = 0;
		}

		/// <summary>
		/// Every tick: the hero, the effects and the afterimages, stepped by <see cref="FrameStep"/> (half a Deltarune
		/// frame) so they keep Deltarune's timing but move at Terraria's 60 fps.
		/// </summary>
		private void UpdateHeroFrame()
		{
			const float dt = FrameStep;
			heroTimer += dt;
			if (hurtTimer >= 0)
			{
				hurtTimer += dt;
				if (hurtTimer > 15)
					hurtTimer = -1;
			}
			if (shake > 0)
				shake = Math.Max(0f, shake - dt);
			if (heroRecoil > 0)
				heroRecoil = Math.Max(0f, heroRecoil - dt);
			enemyAttackEnergy = Math.Max(0f, enemyAttackEnergy - 0.055f * dt);
			enemyAttackDirection = Vector2.Lerp(enemyAttackDirection, Vector2.Zero, EasePerTick(0.12f));

			// ACT returns to idle after actreturnframes (10 at 0.5 per frame = 20 frames)
			if (heroPose == HeroPose.Act && heroTimer >= 20)
				SetHeroPose(HeroPose.Idle);
			if (heroPose == HeroPose.Item && heroTimer >= ItemPoseFrames)
				SetHeroPose(HeroPose.Idle);
			// After the swing: back to holding the weapon ready while the bar runs (more bolts may come), weapon down after
			if (heroPose == HeroPose.Attack && heroTimer >= WeaponSwingFrames + 6)
				SetHeroPose(phase == Phase.FightBar ? HeroPose.AttackReady : HeroPose.Idle);
			// The bar's done: the weapon goes down
			if (heroPose == HeroPose.AttackReady && phase == Phase.FightResult)
				SetHeroPose(HeroPose.Idle);

			// Afterimages: drop one every frame while gliding, let the old ones fade out
			for (int i = trail.Count - 1; i >= 0; i--)
			{
				var t = trail[i];
				t.Age += dt;
				if (t.Age > TrailLife)
					trail.RemoveAt(i);
				else
					trail[i] = t;
			}
			// A new afterimage every Deltarune frame; they fade every tick
			if (Gliding && time % TicksPerFrame == 0)
			{
				trail.Add(new TrailPoint
				{
					HeroFeet = HeroFeetNow,
					HeroScale = HeroScaleNow,
				});
			}
			// Every enemy leaves its own afterimages, and plays its own spare / death animation
			foreach (BattleEnemy en in enemies)
			{
				for (int i = en.Trail.Count - 1; i >= 0; i--)
				{
					EnemyTrail et = en.Trail[i];
					et.Age += dt;
					if (et.Age > TrailLife)
						en.Trail.RemoveAt(i);
					else
						en.Trail[i] = et;
				}
				if (Gliding && time % TicksPerFrame == 0 && en.Living)
					WithEnemy(en, () => en.Trail.Add(new EnemyTrail { Pos = EnemyPosNow, Scale = EnemyScaleNow(out _, out _) }));
				if (en.Override != null)
				{
					en.Override.Step(dt);
					if (en.Override.Done)
						en.Override = null;
				}
			}

			// By index: an effect can add others while it steps (a hit animation falling back to sparks)
			for (int i = 0; i < effects.Count; i++)
				effects[i].Step(dt);
			effects.RemoveAll(e => e.Done);
			for (int i = boxAfterimages.Count - 1; i >= 0; i--)
			{
				BoxAfterimage image = boxAfterimages[i];
				image.Age += dt;
				if (image.Age > 18)
					boxAfterimages.RemoveAt(i);
				else
					boxAfterimages[i] = image;
			}
			if (pendingHealFx > 0)
			{
				pendingHealFx -= dt;
				if (pendingHealFx <= 0)
				{
					pendingHealFx = -1;
					PlayHealFx(pendingHealAmount);
				}
			}
		}

		/// <summary>The pose shown right now: menus show the "ready" pose for the chosen command.</summary>
		private HeroPose CurrentPose()
		{
			if (heroPose != HeroPose.Idle)
				return heroPose;
			if (phase == Phase.EnemySelect || phase == Phase.ActSelect)
				return pendingChoice switch { Choice.Fight => HeroPose.AttackReady, _ => HeroPose.ActReady };
			if (phase == Phase.ItemSelect)
				return HeroPose.ItemReady;
			if (phase == Phase.FightBar || phase == Phase.WeaponSelect)
				return HeroPose.AttackReady;
			return HeroPose.Idle;
		}

		// ---- coordinates and the glide ----

		private float drScale = 1f, drOx, drOy;

		private void ComputeScreenTransform()
		{
			float raw = Math.Min(Main.screenWidth / (float)ScreenWidth, Main.screenHeight / (float)ScreenHeight);
			drScale = raw >= 2f ? (float)Math.Floor(raw) : raw;
			drOx = (Main.screenWidth - ScreenWidth * drScale) / 2f;
			drOy = (Main.screenHeight - ScreenHeight * drScale) / 2f;
		}

		/// <summary>A point in the world to battle-screen coordinates (through the game zoom).</summary>
		private Vector2 WorldToBattle(Vector2 world)
		{
			ComputeScreenTransform();
			Vector2 screen = Vector2.Transform(world - Main.screenPosition, Main.GameViewMatrix?.ZoomMatrix ?? Matrix.Identity);
			return new Vector2((screen.X - drOx) / drScale, (screen.Y - drOy) / drScale);
		}

		/// <summary>How big one world pixel is on the battle screen: the size things start the glide at.</summary>
		private float WorldPixelScale()
		{
			ComputeScreenTransform();
			return (Main.GameViewMatrix?.Zoom.X ?? 1f) / drScale;
		}

		private bool Gliding => phase == Phase.Intro && introAge <= GlideTicks || phase == Phase.Outro && phaseTicks <= GlideTicks;

		/// <summary>0 at the world position, 1 at the battle position. Eases out going in, eases in coming back.</summary>
		private float FlyProgress()
		{
			float t;
			if (phase == Phase.Intro)
			{
				// From the battle's first tick, even while an enemy is still making its entrance (the hero stayed tiny
				// in its world spot until then)
				t = MathHelper.Clamp(introAge / (float)GlideTicks, 0f, 1f);
				return 1f - (float)Math.Pow(1f - t, 3); // ease-out cubic
			}
			if (phase == Phase.Outro)
			{
				t = MathHelper.Clamp(phaseTicks / (float)GlideTicks, 0f, 1f);
				return 1f - t * t * t; // ease-in cubic on the way back
			}
			return 1f;
		}

		private Vector2 HeroFeetNow => Vector2.Lerp(heroWorldScreen, HeroFeet, FlyProgress()) + cutHero;
		private float HeroScaleNow => MathHelper.Lerp(heroWorldScale, HeroScale, FlyProgress());
		private Vector2 EnemyPosNow => encounter == null ? Vector2.Zero : Vector2.Lerp(enemyWorldScreen, encounter.ScreenCenter, FlyProgress()) + cutEnemy;

		/// <summary>The enemy's sprite frame and its size right now (world size at the start of the glide).</summary>
		private float EnemyScaleNow(out Texture2D tex, out Rectangle frame)
		{
			tex = null;
			frame = default;
			NPC npc = encounter?.DrawNpc;
			// No textures on a dedicated server (the headless lab)
			if (npc == null || !npc.active || Main.dedServ)
				return 1f;
			Main.instance.LoadNPC(npc.type);
			tex = TextureAssets.Npc[npc.type].Value;
			frame = npc.frame.Width > 0 && npc.frame.Height > 0 ? npc.frame : new Rectangle(0, 0, tex.Width, tex.Height / Math.Max(1, Main.npcFrameCount[npc.type]));
			float battleScale = encounter.DrawScale(frame);
			// In a group, each enemy also fits its own slot
			if (encounter.SlotArea is Vector2 area)
				battleScale = Math.Min(battleScale, Math.Min(area.X / Math.Max(1, frame.Width), area.Y / Math.Max(1, frame.Height)));
			return MathHelper.Lerp(enemyWorldScale, battleScale, FlyProgress());
		}

		/// <summary>Called when the battle starts: remembers where and how big things were in the world.</summary>
		private void CaptureWorldPositions()
		{
			heroWorldScreen = WorldToBattle(Player.Bottom);
			heroWorldScale = WorldPixelScale();
			foreach (BattleEnemy en in enemies)
			{
				NPC n = en.E.Npc;
				en.WorldScreen = WorldToBattle(n.Center);
				en.WorldScale = WorldPixelScale() * n.scale;
				en.WorldRotation = n.rotation;
				en.Trail.Clear();
			}
			trail.Clear();
			CaptureDarkPositions();
		}

		// ---- drawing the hero ----

		private void DrawHero(SpriteBatch sb, Matrix m)
		{
			Player p = Player;
			if (p.dead)
				return;

			HeroLight = WorldLightTint(p.Center);
			// Downed (multiplayer): fades dark
			HeroLight = Tint(HeroLight, Color.Lerp(Color.White, DownedShade, downedDark));

			// Fading afterimages first (Terraria's own "shadow" draw makes them see-through)
			foreach (var t in trail)
				DrawPlayerPose(sb, m, p, t.HeroFeet, t.HeroScale, HeroPose.Idle, 0f, shadow: 0.35f + 0.6f * t.Age / TrailLife);

			HeroPose pose = CurrentPose();
			float bob = 0f, hurtShift = 0f;
			if (pose == HeroPose.Idle)
				bob = (float)Math.Round(Math.Sin(time / 20f) * 1f);
			else if (pose == HeroPose.Act)
				bob = -(float)Math.Sin(Math.Min(1f, heroTimer / 14f) * Math.PI) * 10f;
			else if (pose == HeroPose.Victory)
				bob = -(float)Math.Abs(Math.Sin(Math.Min(1f, heroTimer / 27f) * Math.PI * 2)) * 8f;
			// Hurt: drawn at x - 20 + hurtindex * 10 (hurtindex = hurttimer / 2, max 2) for 15 frames
			if (hurtTimer >= 0)
				hurtShift = -20 + Math.Min(2f, hurtTimer / 2f) * 10; // GameMaker's hurttimer / 2 isn't rounded: it slides

			// Stays solid on the way back: the world lighting (HeroLight) takes over instead of fading out,
			// and it lands exactly on the real character, which is hidden until the battle ends
			// A shot rocks the hero back a little
			float kick = heroRecoil / RecoilFrames;
			DrawPlayerPose(sb, m, p, HeroFeetNow + new Vector2(hurtShift - kick * 4f, bob), HeroScaleNow, pose, heroTimer, 0f);
			HeroLight = Color.White;
		}

		/// <summary>
		/// Battle-screen colours are full bright; the world's are lit. Blends toward the light at a world spot as the
		/// glide approaches the world (start of the intro, end of the outro).
		/// </summary>
		private Color WorldLightTint(Vector2 worldPosition)
		{
			float blend = 1f - FlyProgress();
			if (blend <= 0f || DarkWorld.DarkWorldSystem.Active)
				return Color.White;
			Color light = Lighting.GetColor(worldPosition.ToTileCoordinates());
			return Color.Lerp(Color.White, light, blend);
		}

		/// <summary>Multiplies a colour's RGB by a tint, keeping its alpha.</summary>
		public static Color Tint(Color c, Color tint) =>
			new(c.R * tint.R / 255, c.G * tint.G / 255, c.B * tint.B / 255, c.A);

		/// <summary>How far through a weapon swing a pose is (0 = start, 1 = end), or -1 for no weapon.</summary>
		private float SwingProgress(HeroPose pose, float timer) => pose switch
		{
			HeroPose.AttackReady => 0.5f,
			HeroPose.Attack => Math.Min(1f, timer / WeaponSwingFrames),
			_ => -1f,
		};

		/// <summary>
		/// Draws the player in a pose. Weapons are posed with Terraria's own use-style code so they sit exactly in
		/// the hand; items that Terraria doesn't draw while used (shortswords, spears...) and potions are drawn at
		/// the hand position of a posed arm.
		/// </summary>
		private void DrawPlayerPose(SpriteBatch sb, Matrix m, Player p, Vector2 feet, float scale, HeroPose pose, float timer, float shadow, bool ally = false, int facing = 1, int walkFrame = -1)
		{
			// Save everything we touch
			Rectangle oldBody = p.bodyFrame, oldLeg = p.legFrame;
			int oldDir = p.direction;
			int oldSlot = p.selectedItem;
			Item oldHeld = p.inventory[oldSlot];
			// Terraria draws the held item from lastVisualizedSelectedItem (the last item swung), not the selected slot
			Item oldVisual = p.lastVisualizedSelectedItem;
			int oldAnim = p.itemAnimation, oldAnimMax = p.itemAnimationMax, oldTime = p.itemTime;
			float oldRot = p.itemRotation;
			Vector2 oldLoc = p.itemLocation;
			Player.CompositeArmData oldFront = p.compositeFrontArm, oldBack = p.compositeBackArm;

			p.direction = facing;
			p.itemAnimation = 0;
			stabLean = 0f;
			stabStreak = 0f;
			p.compositeFrontArm = default;
			p.compositeBackArm = default;
			int bodyFrame = 0, legFrame = 0;

			Item weapon = ally ? AllyWeapon(p) : WeaponForDisplay();
			float swing = SwingProgress(pose, timer);
			Item manualItem = null; // drawn by us at the hand
			float manualRotation = 0f;
			Vector2 manualHand = Vector2.Zero;
			Vector2 manualOrigin = Vector2.Zero;
			float manualThrust = 0f;
			bool manualHeldOut = false;

			if (swing >= 0f && weapon != null && shadow < 0.95f)
			{
				p.inventory[oldSlot] = weapon;
				p.lastVisualizedSelectedItem = weapon;
				p.itemAnimationMax = 30;
				p.itemAnimation = Math.Max(1, (int)Math.Round(30 * (1f - swing)));
				p.itemTime = p.itemAnimation;
				// Guns and bows point straight ahead, tipping up with the recoil of a shot
				p.itemRotation = -0.35f * (heroRecoil / RecoilFrames);
				if (IsBeamWeapon(weapon))
				{
					// Beam weapons (the Last Prism): held out in front at arm's length, no swing or stab
					float armRot = -MathHelper.PiOver2;
					p.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armRot * facing);
					manualItem = weapon;
					manualHand = p.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, armRot * facing);
					manualHeldOut = true;
					p.itemAnimation = 0;
				}
				else if (!weapon.noUseGraphic)
				{
					Main.instance.LoadItem(weapon.type);
					p.ItemCheck_ApplyUseStyle(p.mount.PlayerOffsetHitbox, weapon, Item.GetDrawHitbox(weapon.type, p));
					bodyFrame = VanillaUseBodyFrame(p, weapon);
					// Terraria's mid-swing spot sits the hilt a little above and behind the hand, which a still pose at
					// battle size shows: down into the fist
					if (weapon.useStyle == ItemUseStyleID.Swing && p.itemAnimation >= p.itemAnimationMax * 0.333f
						&& p.itemAnimation < p.itemAnimationMax * 0.666f)
						p.itemLocation += new Vector2(3f * facing, 7f);
				}
				else
				{
					// Shortswords and spears: a real stab, the arm carrying the blade. It pulls back and up a little
					// (wind-up), shoots out with the body leaning in, holds a moment, then eases back to the ready pose.
					float armRot = pose == HeroPose.Defend ? -MathHelper.Pi * 0.85f : -MathHelper.PiOver2;
					var stretch = Player.CompositeArmStretchAmount.Full;
					if (pose == HeroPose.Attack)
					{
						float t = timer; // Deltarune frames since the hit
						if (t < StabWindup)
						{
							stretch = Player.CompositeArmStretchAmount.Quarter;
							armRot -= 0.18f * (t / StabWindup);
							manualThrust = -4f * (t / StabWindup);
						}
						else if (t < StabWindup + StabOut)
						{
							float k = (t - StabWindup) / StabOut;
							stretch = k < 0.5f ? Player.CompositeArmStretchAmount.ThreeQuarters : Player.CompositeArmStretchAmount.Full;
							manualThrust = MathHelper.Lerp(-4f, StabReach, 1f - (1f - k) * (1f - k));
							stabLean = StabLean * k;
						}
						else if (t < StabWindup + StabOut + StabHold)
						{
							manualThrust = StabReach;
							stabLean = StabLean;
						}
						else
						{
							float k = Math.Min(1f, (t - StabWindup - StabOut - StabHold) / StabBack);
							manualThrust = StabReach * (1f - k);
							stabLean = StabLean * (1f - k);
							stretch = k < 0.5f ? Player.CompositeArmStretchAmount.Full : Player.CompositeArmStretchAmount.ThreeQuarters;
						}
						// The streak of the thrust, drawn at the tip while it's going out
						stabStreak = t >= StabWindup && t < StabWindup + StabOut + StabHold ? 1f - Math.Max(0f, t - StabWindup - StabOut) / StabHold : 0f;
					}
					// Terraria's arm angles aren't mirrored for a left-facing player: its own code passes them times the direction
					p.SetCompositeArmFront(true, stretch, armRot * facing);
					manualItem = weapon;
					manualHand = p.GetFrontHandPosition(stretch, armRot * facing);
					manualRotation = armRot + MathHelper.PiOver2; // along the arm
					p.itemAnimation = 0;
				}
			}
			else
			{
				p.inventory[oldSlot] = new Item(); // nothing in hand
				p.lastVisualizedSelectedItem = p.inventory[oldSlot];
				switch (pose)
				{
					case HeroPose.ActReady:
						bodyFrame = 2;
						break;
					case HeroPose.Defend:
						// DEFEND: empty hand raised up in front, nothing held
						p.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, -MathHelper.Pi * 0.68f * facing);
						break;
					case HeroPose.Act:
						bodyFrame = legFrame = Math.Min(1f, timer / 14f) < 1f ? 5 : 0;
						break;
					case HeroPose.ItemReady:
					case HeroPose.Item:
						// Ours, or the item an ally picked (sent with their action)
						int heldType = ally ? AllyItem(p) : usedItemType;
						// Choosing from the ITEM list: the highlighted one
						if (!ally && phase == Phase.ItemSelect && HealingItems() is var list && listIndex < list.Count)
							heldType = list[listIndex].type;
						if (heldType > 0 && (pose == HeroPose.ItemReady || timer <= ItemUseFrame) && shadow < 0.95f)
						{
							// Arm raised, holding the item up; it's used up at ItemUseFrame
							float armRot = MathHelper.Pi;
							p.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armRot * facing);
							manualItem = ContentSamples.ItemsByType[heldType];
							manualHand = p.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, armRot * facing);
							// Raise the potion briskly, then hold it overhead until the use pose ends.
							float rise = 22f * (1f - (float)Math.Pow(1f - Math.Min(timer, ItemRiseFrames) / ItemRiseFrames, 2f));
							manualThrust = pose == HeroPose.Item ? rise : 0f;
						}
						else
						{
							bodyFrame = 1;
						}
						break;
					case HeroPose.Victory:
						bodyFrame = legFrame = Math.Min(1f, timer / 27f) < 0.7f ? 5 : 0;
						break;
				}
			}
			if ((!ally && hurtTimer >= 0 || ally && duelDrawingHurt) && shadow == 0f && pose != HeroPose.Defend)
				bodyFrame = legFrame = 5;
			// Walking (an ally leaving the battle): Terraria's walk cycle, body and legs together
			if (walkFrame >= 0)
				bodyFrame = legFrame = walkFrame;

			p.bodyFrame.Y = bodyFrame * p.bodyFrame.Height;
			p.legFrame.Y = legFrame * p.legFrame.Height;

			// Where the player's hitbox bottom-centre lands on the battle screen; world offsets scale around it
			// The stab leans the whole body in a little
			feet.X += stabLean * facing * scale / BattleCharacterScale;
			Vector2 anchorWorld = p.position + new Vector2(p.width / 2f, p.height);
			Vector2 ToBattle(Vector2 world) => feet + (world - anchorWorld) * scale;

			sb.End();
			sb.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, m);
			DrawingHero = true;
			try
			{
				// DrawPlayer draws at (position - screenPosition) and scales around the hitbox's bottom-centre
				Vector2 position = Main.screenPosition + feet - new Vector2(p.width / 2f, p.height);
				Main.PlayerRenderer.DrawPlayer(Main.Camera, p, position, 0f, Vector2.Zero, shadow, scale);
			}
			finally
			{
				DrawingHero = false;
				sb.End();
				sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, m);

				if (manualItem != null && !manualItem.IsAir)
				{
					Main.instance.LoadItem(manualItem.type);
					Texture2D tex = TextureAssets.Item[manualItem.type].Value;
					Rectangle src = Main.itemAnimations[manualItem.type] != null ? Main.itemAnimations[manualItem.type].GetFrame(tex) : tex.Bounds;
					Vector2 hand = ToBattle(manualHand);
					if (manualHeldOut)
					{
						// Held in front of the hand, the right way round for the side they face, glowing a little
						bool left = facing < 0;
						float pulse = 0.85f + 0.15f * (float)Math.Sin(time / 6f);
						if (manualItem.type == ItemID.LastPrism)
						{
							// The prism as Terraria shows it in use (its holdout, spinning faster as the beam charges),
							// its point aimed at the enemy: the sprite points up, so a quarter turn toward them
							Main.instance.LoadProjectile(ProjectileID.LastPrism);
							Texture2D ptex = TextureAssets.Projectile[ProjectileID.LastPrism].Value;
							int frames = Math.Max(1, Main.projFrames[ProjectileID.LastPrism]);
							float charge = ally ? duelOppBeamCharge : beamCharge;
							int speed = (int)MathHelper.Lerp(7f, 2f, charge);
							Rectangle psrc = new(0, ptex.Height / frames * (int)(time / speed % frames), ptex.Width, ptex.Height / frames);
							Vector2 pat = hand + new Vector2(facing * psrc.Height * scale * 0.3f, 0f);
							Color glow = Color.Lerp(Color.White, WeaponBeam.Rainbow(0f), 0.35f * charge);
							DrDraw.Sb.Draw(ptex, pat, psrc, glow * (1f - shadow) * pulse, MathHelper.PiOver2 * facing, psrc.Size() / 2f, scale * 0.8f, SpriteEffects.None, 0f);
						}
						else
						{
							Vector2 at = hand + new Vector2(facing * src.Width * scale * 0.35f, 0f);
							DrDraw.Sb.Draw(tex, at, src, Color.White * (1f - shadow) * pulse, 0f, src.Size() / 2f, scale * 0.8f,
								left ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
						}
					}
					else if (pose == HeroPose.Item || pose == HeroPose.ItemReady)
					{
						// Potion held up by its bottom, rising as it's used
						DrDraw.Sb.Draw(tex, hand - new Vector2(0, manualThrust), src, Color.White * (1f - shadow), 0f, new Vector2(src.Width / 2f, src.Height), scale * 0.75f, SpriteEffects.None, 0f);
					}
					else
					{
						// Blade sprites point up-right (-45 degrees); turn them to follow the arm, handle in the hand.
						// Facing left the arm is mirrored, so the blade is too: flipped, handle at its bottom-right
						Vector2 along = manualRotation.ToRotationVector2();
						bool left = facing < 0;
						if (left)
							along.X = -along.X;
						Vector2 grip = hand + along * manualThrust * scale / BattleCharacterScale;
						DrDraw.Sb.Draw(tex, grip, src, Color.White * (1f - shadow),
							left ? -manualRotation - MathHelper.PiOver4 : manualRotation + MathHelper.PiOver4,
							left ? new Vector2(src.Width, src.Height) : new Vector2(0, src.Height), scale * 0.85f,
							left ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
						if (stabStreak > 0f && shadow < 0.5f)
						{
							// A thin white streak off the point of the blade
							float blade = (float)Math.Sqrt(src.Width * src.Width + src.Height * src.Height) * scale * 0.85f;
							Vector2 tip = grip + along * blade;
							DrDraw.Line(tip, tip + along * 22f * stabStreak, 3f * stabStreak, Color.White * (0.8f * stabStreak));
							DrDraw.Line(tip - along * 6f, tip + along * 10f * stabStreak, 1.5f, new Color(255, 255, 200) * stabStreak);
						}
					}
				}

				p.bodyFrame = oldBody;
				p.legFrame = oldLeg;
				p.direction = oldDir;
				p.inventory[oldSlot] = oldHeld;
				p.lastVisualizedSelectedItem = oldVisual;
				p.itemAnimation = oldAnim;
				p.itemAnimationMax = oldAnimMax;
				p.itemTime = oldTime;
				p.itemRotation = oldRot;
				p.itemLocation = oldLoc;
				p.compositeFrontArm = oldFront;
				p.compositeBackArm = oldBack;
			}
		}

		/// <summary>Player.PlayerFrame's body frame while an item is in use, by use style.</summary>
		private static int VanillaUseBodyFrame(Player p, Item item)
		{
			float a = p.itemAnimation, max = p.itemAnimationMax;
			switch (item.useStyle)
			{
				case ItemUseStyleID.Swing:
				case ItemUseStyleID.Rapier:
					return a < max * 0.333f ? 3 : a < max * 0.666f ? 2 : 1;
				case ItemUseStyleID.Shoot:
				{
					float r = p.itemRotation * p.direction;
					return r < -0.75f ? 2 : r > 0.6f ? 4 : 3;
				}
				case ItemUseStyleID.HoldUp:
				case ItemUseStyleID.EatFood:
					return 2;
				case ItemUseStyleID.DrinkLiquid:
					return a > max * 0.5f ? 3 : 2;
				default:
					return 3;
			}
		}

		private void DrawEffects()
		{
			// Sparks and shockwaves are drawn with the bullets, over the box; with no box up (FIGHT, spells) they go here
			foreach (var e in effects)
				if (!e.WithBullets || !BoxUp)
					e.Draw();
		}

		private void DrawBulletEffects()
		{
			foreach (var e in effects)
				if (e.WithBullets)
					e.Draw();
		}

		/// <summary>obj_shake flips side every Deltarune frame; between frames it swings through the middle.</summary>
		private Matrix ShakeMatrix
		{
			get
			{
				if (shake <= 0)
					return Matrix.Identity;
				float offset = shake * (float)Math.Cos(time * MathHelper.Pi / TicksPerFrame);
				return Matrix.CreateTranslation(offset, offset, 0);
			}
		}

		// ---- effects ----

		public void AddEffect(BattleEffect e) => effects.Add(e);

		/// <summary>Shakes the battle screen (obj_shake), for slams and explosions in attack patterns.</summary>
		public void ShakeScreen(float amount) => shake = Math.Max(shake, amount);

		public void ShowMercyGain(float amount)
		{
			if (amount <= 0f || encounter == null)
				return;

			AddEffect(new MercyGainPopup(encounter.ScreenCenter + new Vector2(0f, -55f), amount));
			Sfx("mercyadd");
		}

		/// <summary>scr_dmgwriter_selfchar: (x, y + myheight - 24) on the hero.</summary>
		private void HeroNumber(int amount, Color color, int message = -1, int delay = 2)
		{
			Vector2 feet = HeroFeetNow;
			float x = feet.X - (HeroFeet.X - HeroX);
			float y = feet.Y - (HeroFeet.Y - HeroY) + HeroHeight - 24;
			AddEffect(new DamageNumber(x, y, amount, color, message, delay));
		}

		/// <summary>The enemy's damage number: from its sprite, 8 frames after the hit.</summary>
		private void EnemyNumber(int amount, Color color, int message = -1, float yOffset = 0f, Vector2? at = null)
		{
			Vector2 c = at ?? encounter.ScreenCenter;
			AddEffect(new DamageNumber(c.X - 30, c.Y - 20 + yOffset, amount, color, message, delay: 8));
		}

		/// <summary>obj_healanim: green stars rise off the hero, then the healed amount (or MAX) in green.</summary>
		private void PlayHealFx(int healed)
		{
			// Sound, sparkles and number all land on the same frame
			Sfx("heal");
			Vector2 feet = HeroFeetNow;
			var area = new Rectangle((int)(feet.X - 34), (int)(feet.Y - 74), 68, 74);
			for (int i = 0; i < 10; i++)
			{
				var pos = new Vector2(Main.rand.NextFloat(area.Left, area.Right), Main.rand.NextFloat(area.Top, area.Bottom));
				var vel = new Vector2(2 - Main.rand.NextFloat(2f), -3 - Main.rand.NextFloat(2f));
				AddEffect(new StarParticle(pos, vel, Vector2.Zero, 0.2f, -10f, new Color(0, 255, 0), 5));
			}
			if (healed > 0 && Player.statLife < Player.statLifeMax2)
				HeroNumber(healed, new Color(0, 255, 0), delay: 1);
			else
				HeroNumber(0, new Color(0, 255, 0), DamageNumber.MaxFrame, delay: 1);
		}

		/// <summary>Plays the heal sparkles after the item/act animation reaches its use frame.</summary>
		private void QueueHealFx(int healed, int frames)
		{
			pendingHealAmount = healed;
			pendingHealFx = Math.Max(1, frames);
		}

		/// <summary>Starts the battle-screen enemy's farewell from the last frame it was drawn.</summary>
		private void PlayEnemySpared()
		{
			// A duel's opponent is a player, drawn live: no sprite snapshot to animate
			if (duelWith >= 0)
				return;
			enemyOverride = new SpareAnimation(enemySnap);
		}

		private void PlayEnemyDeath()
		{
			if (duelWith >= 0)
				return;
			enemyOverride = new DeathAnimation(enemySnap);
		}
	}
}
