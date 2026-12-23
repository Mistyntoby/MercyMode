using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle.Encounters;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using MercyMode.Battle;

namespace MercyMode.DarkWorld
{
	/// <summary>How an enemy gets around a room.</summary>
	public enum Gait { Walk, Hop, Float, Slither }

	/// <summary>
	/// One kind of Dark World enemy, as data: how it moves, what it looks like, and the battle it gives. A chapter makes its
	/// own; it needs no NPC class (<see cref="Darkner"/> stands in for all of them).
	/// </summary>
	public sealed class FoeKind
	{
		/// <summary>Unique, and it never changes: flags in saves use it.</summary>
		public string Key;
		/// <summary>As it's shown, in capitals like Deltarune's; two words at most.</summary>
		public string Name;
		public Gait Gait;
		/// <summary>Map pixels a tick while it's after the player, who walks at 1.5 and runs at 2.5 or so.</summary>
		public float Chase = 1.3f;
		/// <summary>Stops, draws back and throws itself at them.</summary>
		public bool Lunges;
		/// <summary>HP and damage compared to an ordinary enemy at this point in the game.</summary>
		public float Tough = 1f, Strong = 1f;
		public bool Boss;
		/// <summary>
		/// Its sheet: four frames top to bottom, calm, calm, riled, riled, at twice the size, facing left
		/// (tools/art/darkart.py makes them).
		/// </summary>
		public string Sprite;
		/// <summary>Instead of a sheet: something of Terraria's, dressed up as a Darkner when it's first drawn.</summary>
		public Costume Costume;
		/// <summary>A new battle with it.</summary>
		public Func<DarkEnemy> Fight;
		/// <summary>Its own NPC, for the few that have one.</summary>
		public Func<int> Npc;

		public override string ToString() => Key;

		public int NpcType => Npc?.Invoke() ?? ModContent.NPCType<Darkner>();

		private Asset<Texture2D> sheet;

		/// <summary>Its sheet, or null while there's none (main thread, never on a server).</summary>
		public Texture2D Sheet
		{
			get
			{
				if (DrDraw.Traced != null)
				{
					DrDraw.Trace("sheet", Sprite ?? "-");
					return null;
				}
				if (Costume != null)
					return Costume.Sheet;
				if (Npc != null)
				{
					Main.instance.LoadNPC(NpcType);
					return TextureAssets.Npc[NpcType].Value;
				}
				return (sheet ??= ModContent.Request<Texture2D>(Sprite, AssetRequestMode.ImmediateLoad)).Value;
			}
		}

		// ---------------------------------------------------------------- Cyber World's

		public static readonly FoeKind Naglet = new()
		{
			Key = "Naglet", Name = "NAGLET", Gait = Gait.Hop, Chase = 2f, Tough = 0.9f, Strong = 0.95f,
			Npc = ModContent.NPCType<Naglet>, Fight = () => new NagletEnemy(),
		};
		public static readonly FoeKind Cordell = new()
		{
			Key = "Cordell", Name = "CORDELL", Gait = Gait.Slither, Chase = 0.95f, Lunges = true, Tough = 1.25f, Strong = 1.1f,
			Npc = ModContent.NPCType<Cordell>, Fight = () => new CordellEnemy(),
		};
		public static readonly FoeKind Whirrby = new()
		{
			Key = "Whirrby", Name = "WHIRRBY", Gait = Gait.Float, Chase = 1.75f,
			Npc = ModContent.NPCType<Whirrby>, Fight = () => new WhirrbyEnemy(),
		};
		public static readonly IReadOnlyList<FoeKind> Cyber = new[] { Naglet, Cordell, Whirrby };
	}
}
