using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace MercyMode.Battle
{
	/// <summary>
	/// Remembers whether a projectile came from a weapon swing or shot (an item use, or a projectile that one spawned).
	/// Only those start battles when they hit: other mods' summons that Terraria doesn't flag as minions (JoJoStands'
	/// stands and their punches), accessory and buff projectiles, and minion shots don't drag the player into a battle.
	/// </summary>
	public class ShotOrigin : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		/// <summary>Spawned while this game was watching (false for one that arrived from the network).</summary>
		private bool known;

		/// <summary>Came from an item use, directly or through a parent projectile that did.</summary>
		private bool fromWeapon;

		public override void OnSpawn(Projectile projectile, IEntitySource source)
		{
			known = true;
			fromWeapon = source switch
			{
				// (EntitySource_ItemUse_WithAmmo is one of these too)
				EntitySource_ItemUse => true,
				EntitySource_Parent { Entity: Projectile parent } => parent.TryGetGlobalProjectile(out ShotOrigin o) && o.fromWeapon,
				// Some mods' weapons pass the player instead of the item use in Shoot (JoJoStands' Viral Bow): a shot from
				// the player in the middle of swinging or firing a weapon counts. Stands are summoned with a key, not a swing.
				EntitySource_Parent { Entity: Player owner } => owner.ItemAnimationActive && owner.HeldItem is { damage: > 0 } held
					&& !held.accessory && projectile.owner == owner.whoAmI,
				_ => false,
			};
		}

		/// <summary>Whether this projectile hitting an enemy should start a battle for its owner.</summary>
		public static bool StartsBattles(Projectile p)
		{
			if (p.npcProj || p.owner < 0 || p.owner >= Main.maxPlayers || p.hostile)
				return false;
			// Summons roam, and dragged their owner into fights far away; their shots too
			if (BattleSystem.IsSummonOf(p, p.owner) || p.minionSlots > 0f || ProjectileID.Sets.MinionShot[p.type] || ProjectileID.Sets.SentryShot[p.type])
				return false;
			if (!p.TryGetGlobalProjectile(out ShotOrigin o) || !o.known)
				// Not seen spawning: vanilla shots keep the old rule, other mods' don't start battles
				return p.ModProjectile == null;
			return o.fromWeapon;
		}
	}
}
