using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;

namespace MercyMode.Battle
{
	/// <summary>The town NPCs in the player's party (saved with the character). Singleplayer battles bring them along.</summary>
	public class TownPartyPlayer : ModPlayer
	{
		public const int MaxMembers = 2;

		/// <summary>NPC types, in the order they joined.</summary>
		public readonly List<int> Members = new();

		/// <summary>Who can join, and what they do (shown on the button and by /party).</summary>
		private static readonly Dictionary<int, string> Jobs = new()
		{
			[NPCID.Nurse] = "heals whoever is hurt, every other turn",
			[NPCID.ArmsDealer] = "shoots when you attack",
			[NPCID.Dryad] = "raises MERCY when you don't attack",
		};

		public static bool CanJoin(int type) => Jobs.ContainsKey(type);
		public static IEnumerable<int> Joinable => Jobs.Keys;
		public static string Job(int type) => Jobs.TryGetValue(type, out string job) ? job : "";

		/// <summary>The living town NPC of this type in the world, or null.</summary>
		public static NPC InWorld(int type)
		{
			foreach (NPC n in Main.ActiveNPCs)
				if (n.type == type && n.life > 0)
					return n;
			return null;
		}

		/// <summary>In or out of the party. Returns the line to tell the player.</summary>
		public string Toggle(NPC npc)
		{
			string name = npc.GivenOrTypeName;
			if (Members.Remove(npc.type))
				return $"* {name} left your party.";
			if (!CanJoin(npc.type))
				return $"* {name} doesn't want to fight.";
			if (Members.Count >= MaxMembers)
				return $"* Your party is full ({MaxMembers}). Ask someone to leave first.";
			Members.Add(npc.type);
			return $"* {name} joined your party! ({Lang.GetNPCNameValue(npc.type)}: {Job(npc.type)})";
		}

		public override void SaveData(TagCompound tag)
		{
			if (Members.Count > 0)
				tag["townParty"] = Members.ToList();
		}

		public override void LoadData(TagCompound tag)
		{
			Members.Clear();
			foreach (int type in tag.GetList<int>("townParty"))
				if (CanJoin(type) && !Members.Contains(type) && Members.Count < MaxMembers)
					Members.Add(type);
		}
	}

	/// <summary>The JOIN PARTY button over the chat window of a town NPC who can join.</summary>
	public class TownPartyButton : ModSystem
	{
		private bool hovered;

		private static NPC TalkingTo()
		{
			Player p = Main.LocalPlayer;
			if (!MercyMode.IsSingleplayer || BattleSystem.Active || p.talkNPC < 0 || Main.npcShop != 0 || Main.playerInventory
				|| ModContent.GetInstance<MercyConfig>()?.TownNpcParty == false)
				return null;
			NPC npc = Main.npc[p.talkNPC];
			return npc.active && TownPartyPlayer.CanJoin(npc.type) ? npc : null;
		}

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
		{
			int index = layers.FindIndex(l => l.Name == "Vanilla: NPC / Sign Dialog");
			if (index < 0)
				return;
			layers.Insert(index + 1, new LegacyGameInterfaceLayer("MercyMode: Party Button", () =>
			{
				Draw();
				return true;
			}, InterfaceScaleType.UI));
		}

		private void Draw()
		{
			if (TalkingTo() is not NPC npc)
			{
				hovered = false;
				return;
			}
			Player p = Main.LocalPlayer;
			var party = p.GetModPlayer<TownPartyPlayer>();
			string text = party.Members.Contains(npc.type) ? "Leave Party"
				: party.Members.Count >= TownPartyPlayer.MaxMembers ? "Party Full" : "Join Party";
			var font = FontAssets.MouseText.Value;
			Vector2 size = font.MeasureString(text);
			// Terraria's chat window starts 100 pixels down, centred: the button sits just above it
			var at = new Vector2(Main.screenWidth / 2f, 82f);
			var area = new Rectangle((int)(at.X - size.X / 2f) - 8, (int)(at.Y - size.Y / 2f) - 2, (int)size.X + 16, (int)size.Y);
			bool over = area.Contains(Main.mouseX, Main.mouseY);
			if (over && !hovered)
				Terraria.Audio.SoundEngine.PlaySound(SoundID.MenuTick);
			hovered = over;
			Utils.DrawBorderString(Main.spriteBatch, text, at, over ? MercyMode.MercyYellow : Color.White, over ? 1.1f : 1f, 0.5f, 0.5f);
			if (!over)
				return;
			p.mouseInterface = true;
			Main.instance.MouseText($"{npc.GivenOrTypeName} {TownPartyPlayer.Job(npc.type)}");
			if (Main.mouseLeft && Main.mouseLeftRelease)
			{
				Main.mouseLeftRelease = false;
				Terraria.Audio.SoundEngine.PlaySound(SoundID.MenuOpen);
				Main.NewText(party.Toggle(npc), MercyMode.MercyYellow);
			}
		}
	}

	/// <summary>/party: who's in the party; /party nurse: in or out (the same as the button).</summary>
	public class PartyCommand : ModCommand
	{
		public override CommandType Type => CommandType.Chat;
		public override string Command => "party";
		public override string Usage => "/party [nurse | dealer | dryad | clear]";
		public override string Description => "Mercy Mode: town NPCs in your battle party";

		public override void Action(CommandCaller caller, string input, string[] args)
		{
			var party = caller.Player.GetModPlayer<TownPartyPlayer>();
			string arg = args.Length > 0 ? args[0].ToLowerInvariant() : "";
			if (!MercyMode.IsSingleplayer)
			{
				caller.Reply("* Town NPCs only join battles in singleplayer.", MercyMode.Gray);
				return;
			}
			if (BattleSystem.Active)
			{
				caller.Reply("* Not in the middle of a battle.", MercyMode.Gray);
				return;
			}
			if (arg == "clear")
				party.Members.Clear();
			else if (arg != "")
			{
				int type = arg switch
				{
					"nurse" => NPCID.Nurse,
					"dealer" or "arms" or "armsdealer" => NPCID.ArmsDealer,
					"dryad" => NPCID.Dryad,
					_ => 0,
				};
				if (type == 0)
				{
					caller.Reply("* " + Usage, MercyMode.Gray);
					return;
				}
				if (TownPartyPlayer.InWorld(type) is NPC npc)
					caller.Reply(party.Toggle(npc), MercyMode.MercyYellow);
				else
					caller.Reply($"* No {Lang.GetNPCNameValue(type)} lives in this world yet.", MercyMode.Gray);
				return;
			}
			if (party.Members.Count == 0)
				caller.Reply("* Your party is empty. Talk to a Nurse, Arms Dealer or Dryad to ask them along.", MercyMode.TextWhite);
			foreach (int type in party.Members)
				caller.Reply($"* {Lang.GetNPCNameValue(type)}: {TownPartyPlayer.Job(type)}"
					+ (TownPartyPlayer.InWorld(type) == null ? " (not in this world right now)" : ""), MercyMode.TextWhite);
		}
	}
}
