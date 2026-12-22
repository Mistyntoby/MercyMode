using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static MercyMode.Battle.BattleConstants;

namespace MercyMode.Battle
{
	/// <summary>The spell the player's weapon gives them, at the end of the ACT list.</summary>
	public enum Spell { RudeBuster, IceShock, BigShot, TeamAct }

	/// <summary>
	/// TP spells, one per weapon class: melee casts Rude Buster, magic IceShock, ranged BIG SHOT, and summoners get a
	/// Team ACT with their summons. They cost TP instead of ammo or mana.
	/// </summary>
	public partial class BattleSystem
	{
		// ---- balance ----
		// Damage is counted in FIGHT turns: 1 is a perfect turn of the same weapon (crits averaged in, see FightWorth). A
		// spell takes the turn a FIGHT would have, so what it really adds is the part above 1. Two rules keep FIGHT the
		// default (lab scenario "spell-balance"):
		// - DEFEND gives 16 TP, so waiting for a spell must lose to attacking: power < 1 + cost / 16.
		// - Spending all the TP a turn brings in (a FIGHT and some grazing) should shorten a fight by about a quarter at most.
		public const float RudeBusterCost = 50f, IceShockCost = 32f, BigShotCost = 40f, TeamActCost = 40f;
		public const float RudeBusterPower = 1.75f;
		/// <summary>Rude Buster with Z pressed just before it lands.</summary>
		public const float RudeBusterTimedPower = 2f;
		/// <summary>Less than the others, but it goes through defense, costs the least and needs no mana.</summary>
		public const float IceShockPower = 1.4f;
		public const float BigShotPower = 1.6f;
		/// <summary>Share of BIG SHOT's damage the enemies behind the target take.</summary>
		public const float BigShotSplash = 0.5f;

		// ---- timing (ticks) ----
		private const int SpellLaunchTick = 20;
		private const int SpellImpactTick = 50;
		/// <summary>
		/// Rude Buster's Z counts from the bolt's 4th Deltarune frame until it lands, as in the game; before that it's wasted.
		/// </summary>
		private const int SpellPressTick = SpellLaunchTick + 4 * TicksPerFrame;
		/// <summary>After the hit, before the enemy's turn.</summary>
		private const int SpellAfterTicks = 50;

		private Spell castSpell;
		private bool spellPressed, spellTimed;
		/// <summary>When it lands: Rude Buster as soon as its bolt gets there, the others at <see cref="SpellImpactTick"/>.</summary>
		private int spellImpact;

		private static bool IsTool(Item item) => item != null && (item.pick > 0 || item.axe > 0 || item.hammer > 0);

		/// <summary>The weapon the spell comes from: FIGHT's, but not a pickaxe that's only in hand while real weapons aren't.</summary>
		private WeaponOption SpellWeapon()
		{
			WeaponOption current = CurrentWeapon();
			if (fightWeaponSlot >= 0 || current.Item != null && !IsTool(current.Item))
				return current;
			return Weapons().FirstOrDefault(w => w.Item != null && !IsTool(w.Item)) ?? current;
		}

		/// <summary>
		/// Which spell the player has now. It follows the weapon picked in FIGHT (the held one until then). Summon staves
		/// can't FIGHT, so holding one, or having summons and no weapon but tools, counts as a summoner too.
		/// </summary>
		public Spell CurrentSpell()
		{
			Item held = Player.HeldItem;
			if (fightWeaponSlot < 0 && held != null && !held.IsAir && held.CountsAsClass(DamageClass.Summon))
				return Spell.TeamAct;
			WeaponOption w = SpellWeapon();
			if (w.Item == null || IsTool(w.Item))
				return SummonEntries().Count > 0 ? Spell.TeamAct : Spell.RudeBuster;
			DamageClass c = w.Item.DamageType;
			if (c.CountsAsClass(DamageClass.Summon))
				return Spell.TeamAct;
			if (c.CountsAsClass(DamageClass.Magic))
				return Spell.IceShock;
			return c.CountsAsClass(DamageClass.Ranged) || w.Shoots ? Spell.BigShot : Spell.RudeBuster;
		}

		/// <summary>The current enemy's ACTs, with the player's spell last (not in duels: they have their own balance).</summary>
		private List<ActOption> ActList()
		{
			List<ActOption> acts = encounter.Acts(this);
			if (duelWith < 0)
				acts.Add(SpellAct(CurrentSpell()));
			return acts;
		}

		private ActOption SpellAct(Spell spell) => spell switch
		{
			Spell.RudeBuster => DamageSpell(spell, "Rude Buster", RudeBusterCost, RudeBusterPower, "Press Z!", new Color(230, 130, 255)),
			Spell.IceShock => DamageSpell(spell, "IceShock", IceShockCost, IceShockPower, "No DEF", new Color(150, 220, 255)),
			Spell.BigShot => DamageSpell(spell, "BIG SHOT", BigShotCost, BigShotPower, "Hits all", new Color(255, 240, 100)),
			_ => new ActOption
			{
				Name = "Team ACT",
				Description = SummonEntries().Count > 0 ? "MERCY\nfor all" : "Needs a\nsummon",
				Color = new Color(190, 160, 255),
				TPCost = TeamActCost,
				Locked = SummonEntries().Count == 0,
				Run = _ => TeamAct(),
			},
		};

		private ActOption DamageSpell(Spell spell, string name, float cost, float power, string note, Color color) => new()
		{
			Name = name,
			Description = $"{SpellHitDamage(SpellWeapon(), power, encounter.StrikeTarget(), spell == Spell.IceShock)} DMG\n{note}",
			Color = color,
			TPCost = cost,
			Cast = () => StartSpell(spell, name),
		};

		// ---- damage ----

		/// <summary>
		/// A good FIGHT turn with this weapon, in perfect hits: its bolts, or what the guns' and beams' own FIGHTs add up
		/// to (they hit more often than their bolts), with crits averaged in.
		/// </summary>
		private static float FightWorth(WeaponOption w)
		{
			float hits = IsBeamWeapon(w.Item) ? BeamHits(w) * 125f / 150f
				: w.Item?.useAmmo == AmmoID.Bullet ? GunShots(w) * BoltPoints(2) / 150f
				: w.Bolts;
			return hits * (1f + Math.Clamp(w.Crit, 0, 100) / 100f);
		}

		/// <summary>What a spell worth <paramref name="power"/> FIGHT turns does to a part of the current enemy.</summary>
		private int SpellHitDamage(WeaponOption w, float power, NPC target, bool ignoreDefense)
		{
			float part = target == null ? 1f : encounter.PartDamageScale(target);
			int raw = Math.Max(1, (int)Math.Round(w.ShotDamage * w.HitShare * FightWorth(w) * power * HitScale(encounter) * part));
			return ignoreDefense || target == null ? raw : AfterDefense(raw, target);
		}

		private void SpellHit(BattleEnemy en, float power, bool ignoreDefense, bool strong)
		{
			if (!en.Living)
				return;
			WithEnemy(en, () =>
			{
				NPC target = encounter.StrikeTarget();
				StrikeEnemy(en, target, SpellHitDamage(fightWeapon, power, target, ignoreDefense),
					fightWeapon.Item?.DamageType ?? DamageClass.Melee, strong ? HeroCritColor : HeroDamageColor);
			});
		}

		// ---- casting ----

		private void StartSpell(Spell spell, string name)
		{
			castSpell = spell;
			spellAttack = true;
			spellPressed = spellTimed = false;
			spellImpact = SpellImpactTick;
			fightWeapon = SpellWeapon();
			hitStack.Clear();
			SetHeroPose(spell == Spell.IceShock ? HeroPose.Act : HeroPose.AttackReady);
			Sfx("spellcast");
			SetText($"* {Player.name} cast {name.ToUpperInvariant()}!");
			SetPhase(Phase.Spell);
		}

		private void UpdateSpell()
		{
			Vector2 at = encounter.ScreenCenter;
			switch (castSpell)
			{
				case Spell.RudeBuster:
					if (phaseTicks == SpellLaunchTick)
					{
						SetHeroPose(HeroPose.Attack);
						Sfx("rudebuster");
						// From the body, not the weapon's tip: the bolt is as big as the hero
						// (The fixed spot, not HeroFeetNow: when it lands mustn't depend on the window)
						var bolt = new RudeBusterEffect(HeroFeet + new Vector2(30f, -34f), at);
						spellImpact = phaseTicks + bolt.FlightFrames * TicksPerFrame;
						AddEffect(bolt);
					}
					// One try: a press before the window wastes it, so mashing doesn't work
					if (phaseTicks > SpellLaunchTick && phaseTicks < spellImpact && !spellPressed && Confirm)
					{
						spellPressed = true;
						spellTimed = phaseTicks >= SpellPressTick;
					}
					break;
				case Spell.BigShot:
					if (phaseTicks == 1)
						Sfx("chargeshot");
					if (phaseTicks < SpellLaunchTick && phaseTicks % 3 == 0)
						Sparks.Burst(this, Muzzle(), 2, new Color(255, 240, 100), 1.6f);
					if (phaseTicks == SpellLaunchTick)
					{
						SetHeroPose(HeroPose.Attack);
						heroRecoil = RecoilFrames;
						Sfx("chargefire");
						AddEffect(new MuzzleFlash(Muzzle()));
						AddEffect(new SpellBolt("spr_yheart_bigshot", Muzzle(), at, FlightFrames, new Color(255, 230, 60), 20f));
					}
					break;
				case Spell.IceShock:
					// Three snowflakes appear around the target, one after another, and burst together
					for (int i = 0; i < 3; i++)
						if (phaseTicks == SpellLaunchTick + i * 8)
						{
							Sfx("iceshock");
							Vector2 off = (MathHelper.TwoPi * i / 3f - MathHelper.PiOver2).ToRotationVector2() * 26f;
							AddEffect(new Snowflake(at + off, (SpellImpactTick - phaseTicks) / (float)TicksPerFrame));
						}
					break;
			}

			if (phaseTicks == spellImpact)
				LandSpell(at);
			if (phaseTicks >= spellImpact + SpellAfterTicks)
				AfterAttack();
		}

		private const float FlightFrames = (SpellImpactTick - SpellLaunchTick) / (float)TicksPerFrame;

		private void LandSpell(Vector2 at)
		{
			BattleEnemy target = targetEnemy;
			switch (castSpell)
			{
				case Spell.RudeBuster:
					Sfx("rudebusterhit");
					if (spellTimed)
						Sfx("rudebustertimed");
					// A boss drawn in pieces has no single picture to flash
					if (!encounter.DrawsSelf && !encounter.DrawWithTerraria)
						AddEffect(new EnemyFlash(() => target.Override == null ? target.Snap : null));
					SpellHit(target, spellTimed ? RudeBusterTimedPower : RudeBusterPower, false, spellTimed);
					break;
				case Spell.IceShock:
					AddEffect(new Shockwave(at, new Color(150, 220, 255), 50f));
					Sparks.Burst(this, at, 18, new Color(200, 240, 255), 3f, 0.05f);
					SpellHit(target, IceShockPower, true, false);
					break;
				case Spell.BigShot:
					ShakeScreen(4f);
					AddEffect(new Shockwave(at, new Color(255, 230, 60), 60f));
					Sparks.Burst(this, at, 18, new Color(255, 230, 60), 4f);
					// The splash goes first: it's for whoever was standing when the shot landed
					foreach (BattleEnemy other in LivingEnemies.Where(e => e != target))
						SpellHit(other, BigShotPower * BigShotSplash, false, false);
					SpellHit(target, BigShotPower, false, false);
					break;
			}
			RetargetIfNeeded();
		}

		/// <summary>
		/// Team ACT: the summons join in, and every enemy's MERCY goes up. With none out, the first one in the inventory
		/// is called for it.
		/// </summary>
		private List<string> TeamAct()
		{
			if (Minions().Count == 0 && SummonEntries().FirstOrDefault(e => e.Call != null)?.Call is Item call)
				chosenSummon = CallSummon(call);
			List<string> team = Minions().Select(m => FamilyName(Family(m.type))).ToList();
			foreach (Vector2 spot in summonSpots.Values)
				Sparks.Burst(this, spot, 6, new Color(190, 160, 255), 2f);
			string who = team.Count == 0 ? "a summon" : string.Join(" and ", team);
			var lines = new List<string> { $"* {Player.name} and {who} put on a show together!" };
			foreach (BattleEnemy en in LivingEnemies)
				WithEnemy(en, () =>
				{
					encounter.GainTeamMercy();
					if (encounter.Mercy >= 100f)
						lines.Add($"* {encounter.Name} doesn't want to fight anymore.");
				});
			return lines;
		}
	}

	/// <summary>A shot flying to the enemy: its Deltarune sprite if installed, over a glow with a fading tail.</summary>
	public sealed class SpellBolt : BattleEffect
	{
		private readonly string sprite;
		private readonly Vector2 from, to;
		private readonly float frames, radius, scale;
		private readonly Color color;
		private float t;

		public SpellBolt(string sprite, Vector2 from, Vector2 to, float frames, Color color, float radius, float scale = 1f)
		{
			this.sprite = sprite;
			this.from = from;
			this.to = to;
			this.frames = frames;
			this.color = color;
			this.radius = radius;
			this.scale = scale;
		}

		public override void Step(float dt)
		{
			t += dt;
			if (t >= frames)
				Done = true;
		}

		/// <summary>Slow off the mark, fast into the enemy.</summary>
		private Vector2 At(float time)
		{
			float k = MathHelper.Clamp(time / frames, 0f, 1f);
			return Vector2.Lerp(from, to, k * k);
		}

		public override void Draw()
		{
			Vector2 pos = At(t);
			DrDraw.Additive(() =>
			{
				for (int k = 5; k >= 1; k--)
					DrDraw.Glow(At(t - k * 0.7f), radius * (1.6f - k * 0.2f), color * (0.5f - k * 0.07f));
				DrDraw.Glow(pos, radius * 2f, color);
				DrDraw.Glow(pos, radius, Color.White);
			});
			float angle = (float)Math.Atan2(to.Y - from.Y, to.X - from.X);
			DrDraw.Sprite(sprite, (int)(t / 2f), pos.X, pos.Y, Color.White, scale, angle);
		}
	}

	/// <summary>IceShock's snowflake: grows in, turning, until the spell bursts.</summary>
	public sealed class Snowflake : BattleEffect
	{
		private readonly Vector2 pos;
		private readonly float frames;
		private float t;

		public Snowflake(Vector2 pos, float frames)
		{
			this.pos = pos;
			this.frames = frames;
		}

		public override void Step(float dt)
		{
			t += dt;
			if (t >= frames)
				Done = true;
		}

		public override void Draw()
		{
			float size = 16f * Math.Min(1f, t / 4f);
			var ice = new Color(170, 225, 255);
			DrDraw.Additive(() => DrDraw.Glow(pos, size * 1.8f, ice * 0.6f));
			if (DrDraw.Sprite("spr_icespell_snowflake", 0, pos.X, pos.Y, Color.White, size / 16f, t * 0.12f))
				return;
			for (int i = 0; i < 6; i++)
			{
				Vector2 arm = (i * MathHelper.Pi / 3f + t * 0.12f).ToRotationVector2();
				Vector2 side = arm.RotatedBy(MathHelper.PiOver2);
				DrDraw.Line(pos, pos + arm * size, 2f, Color.White);
				// The little barbs near each tip
				Vector2 fork = pos + arm * size * 0.6f;
				DrDraw.Line(fork, fork + (arm + side) * size * 0.25f, 2f, ice);
				DrDraw.Line(fork, fork + (arm - side) * size * 0.25f, 2f, ice);
			}
		}
	}
}
