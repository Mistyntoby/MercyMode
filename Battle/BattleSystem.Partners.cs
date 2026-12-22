using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using MercyMode.Battle.Encounters;
using MercyMode.Deltarune;
using static MercyMode.Battle.BattleConstants;

namespace MercyMode.Battle
{
	/// <summary>
	/// Town NPCs fighting beside the player (singleplayer). They act by themselves right after the player's action, one of
	/// them (or the player) is the enemy's target each turn, and at 0 HP they go DOWN and get back up a few turns later.
	/// The player dying still loses the battle. The world's NPC is never hurt.
	/// </summary>
	public partial class BattleSystem
	{
		// ---- balance ----
		/// <summary>
		/// Each partner makes the enemies this much tougher: FIGHT damage and MERCY gained are divided by
		/// 1 + this * partners, about what one partner adds. A party gives options, not a faster win.
		/// </summary>
		public const float PartnerToughness = 0.25f;
		/// <summary>
		/// Regular enemies also hit harder per partner, since some of their attacks go to someone else now (bosses are
		/// already sized for a full fight).
		/// </summary>
		public const float PartnerEnemyDamage = 0.25f;
		/// <summary>A partner's max HP, as a share of the player's.</summary>
		private const float PartnerHpShare = 0.6f;
		/// <summary>How often the enemies go for the player instead of a partner: with one partner up, and with two.</summary>
		private const float HeroTargetOdds1 = 0.65f, HeroTargetOdds2 = 0.5f;
		/// <summary>The Nurse heals this share of max HP, only below <see cref="NurseHealBelow"/>, every other turn.</summary>
		private const float NurseHealShare = 0.15f, NurseHealBelow = 0.7f;
		/// <summary>The Arms Dealer's shot, as a share of a perfect turn with the player's best weapon.</summary>
		private const float DealerShare = 0.25f;
		/// <summary>The Dryad's MERCY (on top of <see cref="PartnerToughness"/>): for a regular enemy, and for a boss.</summary>
		private const float DryadMercy = 12f, DryadBossMercy = 1.5f;

		private sealed class Partner
		{
			public int Type;
			public string Name;
			public int Life, MaxLife;
			public bool Down => Life <= 0;
			public float Dark;
			/// <summary>Ticks left of the flinch and of the acting pose.</summary>
			public int Hurt, Acting;
			/// <summary>Turns until the Nurse can heal again.</summary>
			public int Rest;
			public Color Color => Type switch
			{
				NPCID.Nurse => new Color(255, 120, 170),
				NPCID.ArmsDealer => new Color(255, 170, 70),
				_ => new Color(120, 230, 110),
			};
		}

		private readonly List<Partner> partners = new();
		/// <summary>The partners have had their action this round.</summary>
		private bool partnersActed;
		/// <summary>Who the enemies are going for this turn (null: the player).</summary>
		private Partner partnerTarget;

		/// <summary>What FIGHT damage and MERCY are divided by: 1 without partners. Being DOWN doesn't lower it.</summary>
		public static float PartyToughness => Active ? 1f + PartnerToughness * Instance.partners.Count : 1f;

		/// <summary>Party boxes across the panel: the multiplayer party's, or the player and their partners.</summary>
		private int PartyBoxCount => partners.Count > 0 ? 1 + partners.Count : Net.BattleNet.PartySize;

		/// <summary>A new battle: whoever is in the party and alive in this world comes along, at full HP.</summary>
		private void SetUpPartners()
		{
			partners.Clear();
			partnerTarget = null;
			// (An opening strike goes straight to the enemy's turn: partners start acting on the first real turn)
			partnersActed = true;
			if (!MercyMode.IsSingleplayer || duelWith >= 0 || encounter is BoulderEncounter
				|| ModContent.GetInstance<MercyConfig>()?.TownNpcParty == false)
				return;
			foreach (int type in Player.GetModPlayer<TownPartyPlayer>().Members)
			{
				if (TownPartyPlayer.InWorld(type) is not NPC npc)
					continue;
				int hp = Math.Max(1, (int)(Player.statLifeMax2 * PartnerHpShare));
				partners.Add(new Partner { Type = type, Name = npc.GivenOrTypeName, Life = hp, MaxLife = hp });
			}
		}

		private void ClearPartners()
		{
			partners.Clear();
			partnerTarget = null;
		}

		/// <summary>The player's turn begins: DOWN partners get 1/8 of their HP back, standing up once it's above zero.</summary>
		private void PartnersNewTurn()
		{
			partnersActed = false;
			partnerTarget = null;
			foreach (Partner p in partners)
			{
				if (p.Rest > 0)
					p.Rest--;
				if (p.Down)
					HealPartner(p, (int)Math.Ceiling(p.MaxLife / 8f));
			}
		}

		private void HealPartner(Partner p, int amount)
		{
			p.Life = Math.Min(p.MaxLife, p.Life + amount);
			Vector2 feet = PartnerFeet(p);
			Sfx("heal");
			for (int i = 0; i < 10; i++)
			{
				var pos = new Vector2(Main.rand.NextFloat(feet.X - 34, feet.X + 34), Main.rand.NextFloat(feet.Y - 74, feet.Y));
				var vel = new Vector2(2 - Main.rand.NextFloat(2f), -3 - Main.rand.NextFloat(2f));
				AddEffect(new StarParticle(pos, vel, Vector2.Zero, 0.2f, -10f, new Color(0, 255, 0), 5));
			}
			PartnerNumber(p, amount, new Color(0, 255, 0), p.Life >= p.MaxLife ? DamageNumber.MaxFrame : -1);
		}

		private void PartnerNumber(Partner p, int amount, Color color, int message = -1)
		{
			Vector2 feet = PartnerFeet(p);
			AddEffect(new DamageNumber(feet.X - (HeroFeet.X - HeroX), feet.Y - (HeroFeet.Y - HeroY) + HeroHeight - 24, amount, color, message));
		}

		// ---- their action ----

		/// <summary>
		/// After the player's action, before the enemy's turn: everyone standing does their job, told in one text box.
		/// True when there was something to tell (the enemy's turn follows the text).
		/// </summary>
		private bool PartnersAct()
		{
			if (partnersActed || partners.Count == 0)
				return false;
			partnersActed = true;
			bool fought = faceAction == FaceFight;
			var said = new List<string>();
			foreach (Partner p in partners.Where(p => !p.Down))
			{
				if (LivingEnemies.Count == 0)
					break;
				string line = p.Type switch
				{
					NPCID.Nurse => NurseHeal(p),
					NPCID.ArmsDealer => fought ? DealerShoot(p) : null,
					NPCID.Dryad => fought ? null : DryadPacify(p),
					_ => null,
				};
				if (line == null)
					continue;
				p.Acting = 40;
				said.Add(line);
			}
			if (said.Count == 0)
				return false;
			var boxes = new List<string> { string.Join("\n", said) };
			if (LivingEnemies.Count == 0)
			{
				battleOver = true;
				SetHeroPose(HeroPose.Victory);
				boxes.Add("* YOU WON!\n" + (enemies.Count == 1 ? $"* {enemies[0].E.Name} was defeated." : "* Every enemy was defeated."));
				ShowMessages(boxes, StartOutro);
				return true;
			}
			ShowMessages(boxes, StartEnemyTurn);
			return true;
		}

		/// <summary>Heals whoever has the smallest share of their HP left, the player first on a tie.</summary>
		private string NurseHeal(Partner nurse)
		{
			if (nurse.Rest > 0)
				return null;
			float lowest = Player.statLife / (float)Player.statLifeMax2;
			Partner who = null;
			foreach (Partner p in partners)
				if (p.Life / (float)p.MaxLife < lowest)
				{
					lowest = p.Life / (float)p.MaxLife;
					who = p;
				}
			if (lowest >= NurseHealBelow)
				return null;
			nurse.Rest = 2;
			if (who == null)
			{
				int healed = HealPlayer((int)(Player.statLifeMax2 * NurseHealShare));
				QueueHealFx(healed, 1);
				return $"* {nurse.Name} patched up {Player.name}: {healed} HP!";
			}
			int amount = (int)(who.MaxLife * NurseHealShare);
			bool wasDown = who.Down;
			HealPartner(who, amount);
			return who == nurse ? $"* {nurse.Name} patched themself up: {amount} HP!"
				: $"* {nurse.Name} patched up {who.Name}: {amount} HP!" + (wasDown && !who.Down ? " Back up!" : "");
		}

		/// <summary>Shoots the player's target, or the next enemy if that one is gone (never one that's ready to be spared).</summary>
		private string DealerShoot(Partner dealer)
		{
			BattleEnemy at = targetEnemy != null && targetEnemy.Living && targetEnemy.E.Mercy < 100f ? targetEnemy
				: LivingEnemies.FirstOrDefault(e => e.E.Mercy < 100f);
			if (at == null)
				return null;
			int dealt = 0;
			WithEnemy(at, () => dealt = DealerHit(dealer, at));
			RetargetIfNeeded();
			return $"* {dealer.Name} took a shot at {at.E.Name}: {dealt} damage!";
		}

		private int DealerHit(Partner dealer, BattleEnemy at)
		{
			NPC chosen = encounter.ChosenPart, core = encounter.TargetableParts ? encounter.CorePart : null;
			NPC target = encounter.TargetableParts && Encounter.CanHit(chosen) ? chosen : encounter.StrikeTarget();
			Vector2 spot = PartSpot(target);
			float best = Weapons().Max(w => w.ShotDamage * w.HitShare * w.Bolts);
			// (HitScale already counts the party's toughness; his own shot doesn't)
			float raw = best * DealerShare * HitScale(encounter) * PartyToughness * encounter.PartDamageScale(target);
			var strike = new NPC.HitInfo
			{
				Damage = AfterDefense(Math.Max(1, (int)Math.Round(raw)), target),
				HitDirection = 1,
				DamageType = DamageClass.Ranged,
			};
			AddEffect(new ShotProjectile(ProjectileID.Bullet, PartnerFeet(dealer) + new Vector2(24f, -34f), spot, 6f));
			AttackSfx.Vanilla(SoundID.Item11);
			int lifeBefore = LifeOf(target);
			int dealt = target.StrikeNPC(strike);
			if (dealt > 0)
				encounter.HurtByFight();
			AddEffect(new ShotImpact(spot));
			enemyShake = 18;
			EnemyNumber(dealt, Color.Lerp(dealer.Color, Color.White, 0.5f), at: spot + new Vector2(40f, 0f));
			CountPartHit(target, dealt);
			if (encounter.TargetableParts && (!target.active || target.life <= 0 || !encounter.Members().Contains(target)))
				BreakPart(target, core, spot);
			bool refused = RefusedToDie(target, lifeBefore, dealt);
			if ((!encounter.Alive || refused) && enemyOverride == null)
			{
				if (!refused)
					PlayEnemyDeath();
				at.Out = true;
				NoteRewardBeaten(at);
				OnEnemyDefeated(at);
			}
			return dealt;
		}

		private string DryadPacify(Partner dryad)
		{
			BattleEnemy at = targetEnemy != null && targetEnemy.Living && targetEnemy.E.Mercy < 100f ? targetEnemy
				: LivingEnemies.FirstOrDefault(e => e.E.Mercy < 100f);
			if (at == null)
				return null;
			float before = at.E.Mercy;
			at.E.Mercy += at.E.IsBoss ? DryadBossMercy : DryadMercy;
			WithEnemy(at, () => ShowMercyGain(at.E.Mercy - before));
			return $"* {dryad.Name} calmed {at.E.Name} down." + (at.E.Mercy >= 100f ? "\n* It doesn't want to fight anymore." : "");
		}

		// ---- the enemy's turn ----

		/// <summary>The box opens: the enemies go for the player or for one partner still standing.</summary>
		private void PickPartnerTarget()
		{
			partnerTarget = null;
			List<Partner> up = partners.Where(p => !p.Down).ToList();
			if (up.Count == 0)
				return;
			if (Main.rand.NextFloat() >= (up.Count == 1 ? HeroTargetOdds1 : HeroTargetOdds2))
				partnerTarget = up[Main.rand.Next(up.Count)];
		}

		/// <summary>
		/// The SOUL was hit. True: a partner was the target and took it (a hit worth the same HP the player would have
		/// lost). False: it's the player's, hitting harder if a regular enemy faces a party.
		/// </summary>
		private bool PartnerTakesHit(Encounter by, ref int damage)
		{
			if (partners.Count == 0)
				return false;
			float defenseTaken = Player.statDefense * (Main.masterMode ? 1f : Main.expertMode ? 0.75f : 0.5f);
			if (by == null || !by.IsBoss)
				damage = (int)Math.Round(defenseTaken + Math.Max(1f, damage - defenseTaken) * (1f + PartnerEnemyDamage * partners.Count));
			if (partnerTarget == null)
				return false;

			Partner p = partnerTarget;
			int taken = Math.Max(1, (int)Math.Round(damage - defenseTaken));
			if (defending)
				taken = Math.Max(1, (int)Math.Ceiling(taken * DefendDamageMult));
			p.Life -= taken;
			p.Hurt = 20;
			inv = InvincibleTicks;
			shake = 4;
			Sfx("hurt");
			PartnerNumber(p, taken, Color.White);
			if (p.Down)
			{
				// Deltarune: down to minus half their HP; the rest of the turn goes to someone else
				p.Life = -p.MaxLife / 2;
				PartnerNumber(p, 0, new Color(255, 40, 40), DamageNumber.DownFrame);
				partnerTarget = null;
			}
			return true;
		}

		private void UpdatePartners()
		{
			foreach (Partner p in partners)
			{
				p.Dark = MathHelper.Clamp(p.Dark + (p.Down ? 0.04f : -0.06f), 0f, 1f);
				if (p.Hurt > 0)
					p.Hurt--;
				if (p.Acting > 0)
					p.Acting--;
			}
		}

		// ---- drawing ----

		private Vector2 PartnerFeet(Partner p) => AllyFeet[Math.Clamp(partners.IndexOf(p), 0, AllyFeet.Length - 1)];

		private bool ShowsTarget => partners.Count > 0 && phase is Phase.EnemyTalk or Phase.EnemyIntro or Phase.EnemyTurn;

		private void DrawPartners()
		{
			float fly = FlyProgress();
			foreach (Partner p in partners)
			{
				// They run in from the left edge as the player glides in, and back out the same way
				Vector2 spot = PartnerFeet(p);
				Vector2 feet = Vector2.Lerp(new Vector2(-80f, spot.Y), spot, fly);
				if (p.Hurt > 0)
					feet.X += p.Hurt % 4 < 2 ? -2f : 2f;
				if (battleOver && heroPose == HeroPose.Victory && !p.Down)
					feet.Y -= Math.Abs((float)Math.Sin(Math.Min(1f, heroTimer / 27f) * Math.PI * 2)) * 8f;

				Main.instance.LoadNPC(p.Type);
				Texture2D tex = TextureAssets.Npc[p.Type].Value;
				int count = Math.Max(1, Main.npcFrameCount[p.Type]);
				int height = tex.Height / count;
				// Standing; walking while they come and go; the last frames of a town NPC's sheet are its attack
				int attackFrames = Math.Clamp(NPCID.Sets.AttackFrameCount[p.Type], 1, count);
				int frame = p.Acting > 0 && !p.Down ? count - attackFrames + Math.Min(attackFrames - 1, (40 - p.Acting) / 8)
					: fly < 0.98f ? Math.Min(count - 1, 2 + time / 4 % 12) : 0;
				var source = new Rectangle(0, frame * height, tex.Width, height);
				Color light = Tint(Color.White, Color.Lerp(Color.White, DownedShade, p.Dark));
				// Town NPC sheets face left; the party faces right (left on the way out)
				bool leaving = phase == Phase.Outro;
				DrDraw.Sb.Draw(tex, feet + new Vector2(0f, 4f * HeroScale), source, light, 0f, new Vector2(tex.Width / 2f, height), HeroScale,
					leaving ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0f);
			}
			// Whose turn it is to be hit: a small heart over them
			if (ShowsTarget)
			{
				Vector2 over = (partnerTarget != null ? PartnerFeet(partnerTarget) : HeroFeet) + new Vector2(0f, -92f + (float)Math.Sin(time / 10f) * 2f);
				DrDraw.HeartShapeAt(over.X - 6f, over.Y, 12, new Color(255, 40, 40));
			}
		}

		private void DrawPartnerBoxes(float top)
		{
			for (int i = 0; i < partners.Count; i++)
			{
				Partner p = partners[i];
				var r = new Rectangle(PartyBoxX(i + 1), (int)top, 212, 34);
				DrDraw.Rect(r.X, r.Y, r.Width, 34f, Color.Black);
				bool lit = p.Acting > 0 || ShowsTarget && partnerTarget == p;
				DrDraw.Outline(r.X, r.Y - 2, r.Width, 36, p.Color * (lit ? 1f : 0.55f), 2);

				int head = NPC.TypeToDefaultHeadIndex(p.Type);
				if (head > 0 && head < TextureAssets.NpcHead.Length)
				{
					Texture2D tex = TextureAssets.NpcHead[head].Value;
					DrDraw.Sb.Draw(tex, new Vector2(r.X + 24, r.Y + 16), null, p.Down ? DownedShade : Color.White, 0f, tex.Size() / 2f, 1f,
						SpriteEffects.FlipHorizontally, 0f);
				}

				const float nameScale = 0.68f, nameRoom = 60f;
				string name = p.Name.ToUpperInvariant();
				float scale = MathHelper.Clamp(nameRoom / Math.Max(1f, DrDraw.Measure(name, DrDraw.BigFont)), 0.4f, nameScale);
				while (name.Length > 1 && DrDraw.Measure(name, DrDraw.BigFont) * scale > nameRoom)
					name = name.Substring(0, name.Length - 1);
				DrDraw.Text(name, r.X + 46, r.Y + 7, p.Down ? Color.Gray : Color.White, DrDraw.BigFont, scale);

				const int barX = 130, barWidth = 28, barY = 10, barHeight = 12;
				float ratio = MathHelper.Clamp(p.Life / (float)p.MaxLife, 0f, 1f);
				DrDraw.Text("HP", r.X + 108, r.Y + barY - 3, Color.White, DrDraw.SmallFont);
				DrDraw.Rect(r.X + barX, r.Y + barY, barWidth, barHeight, new Color(128, 0, 0));
				DrDraw.Rect(r.X + barX, r.Y + barY, (float)Math.Ceiling(ratio * barWidth), barHeight, p.Color);
				string hp = $"{p.Life}/{p.MaxLife}";
				float numberScale = Math.Min(1f, (208 - (barX + barWidth + 3)) / Math.Max(1f, DrDraw.Measure(hp, DrDraw.SmallFont)));
				DrDraw.Text(hp, r.X + barX + barWidth + 3, r.Y + barY + barHeight / 2f - DrDraw.LineHeight(DrDraw.SmallFont) * numberScale / 2f,
					p.Down ? new Color(255, 40, 40) : ratio <= 0.25f ? new Color(255, 255, 0) : Color.White, DrDraw.SmallFont, numberScale);
			}
		}

		// ---- for the lab ----

		internal List<(int Type, int Life, int MaxLife)> LabPartners => partners.Select(p => (p.Type, p.Life, p.MaxLife)).ToList();
		internal void LabSetPartnerLife(int index, int life) => partners[index].Life = life;
		/// <summary>Aims this enemy turn at a partner (-1: the player).</summary>
		internal void LabAimAt(int index) => partnerTarget = index < 0 ? null : partners[index];
		internal int LabPartnerTarget => partnerTarget == null ? -1 : partners.IndexOf(partnerTarget);
		/// <summary>Hits the SOUL with one ordinary bullet of the target enemy.</summary>
		internal void LabHitSoul()
		{
			var b = new Bullet { Owner = encounter };
			HitSoul(b);
		}
	}
}
