using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MercyMode.Battle;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MercyMode.DarkWorld
{
	/// <summary>What the things in the rooms do when Z is pressed at them. The words and the goods are the mod's own.</summary>
	public static class DarkTalk
	{
		private static string yes, no;
		private static Action onYes, onNo, next;
		/// <summary>The text on screen ends in a choice.</summary>
		public static bool Asking => yes != null;
		public static bool OnYes { get; private set; }
		/// <summary>Who's talking, if it's someone from the story.</summary>
		internal static DarkCast With { get; private set; }

		internal static void Begin(DarkCast who) => With = who;

		private static readonly Dictionary<string, float> voices = new();

		/// <summary>How high somebody talks. Not settled anywhere: it comes out of their name, never right on the narrator's.</summary>
		public static float Voice(string name)
		{
			if (voices.TryGetValue(name, out float v))
				return v;
			uint h = 2166136261;
			foreach (char c in name)
				h = (h ^ c) * 16777619;
			int step = (int)(h >> 7) % 8;
			return (step - 4 + (step >= 4 ? 1 : 0)) * 0.08f;
		}

		/// <summary>A deep one, or a squeaky one: -1 is an octave down, 1 an octave up.</summary>
		public static void SetVoice(string name, float pitch) => voices[name] = pitch;

		/// <summary>How often each thing's been looked at this visit.</summary>
		private static readonly Dictionary<DarkThing, int> looked = new();

		public static void Reset()
		{
			looked.Clear();
			With = null;
			Forget();
		}

		public static void Forget()
		{
			yes = no = null;
			onYes = onNo = next = null;
			OnYes = true;
		}

		/// <summary>Text, and what comes once it's been read.</summary>
		private static void Say(string text, Action then)
		{
			DarkWorldSystem.Show(text);
			next = then;
		}

		/// <summary>One page after another, and what comes after the last.</summary>
		internal static void Pages(string[] pages, Action then, int at = 0) =>
			Say(pages[at], at + 1 < pages.Length ? () => Pages(pages, then, at + 1) : then);

		/// <summary>Z on text without a choice.</summary>
		public static void Read()
		{
			Action then = next;
			Forget();
			DarkWorldSystem.Text = "";
			then?.Invoke();
		}

		/// <summary>The box holds three lines, and the answers are the third: the question can be two at most.</summary>
		internal static void Ask(string text, string first, Action then, string second, Action otherwise = null)
		{
			DarkWorldSystem.Show(text);
			(yes, onYes, no, onNo, OnYes) = (first, then, second, otherwise, true);
		}

		public static void Move(bool left, bool right)
		{
			if (left == right || left == OnYes)
				return;
			OnYes = left;
			DarkFountain.Sound("select", SoundID.MenuTick, Main.LocalPlayer.Center);
		}

		/// <summary>Z on the choice.</summary>
		public static void Choose()
		{
			Action then = OnYes ? onYes : onNo;
			Forget();
			DarkWorldSystem.Text = "";
			then?.Invoke();
		}

		/// <summary>The two answers, under the text (the text box's 640 x 480 space).</summary>
		public static void DrawChoice(float y)
		{
			void One(string s, float x, bool on)
			{
				// (Like the battle's choices: the plain font, without the typed text's blue shadow, and Deltarune's own heart)
				DrDraw.Text(s, x, y, on ? new Color(255, 255, 0) : Color.White);
				if (on)
					BattleSystem.DrawHeartCursor(x - 25f, y + 10f);
			}
			One(yes, 130f, OnYes);
			One(no, 370f, !OnYes);
		}

		public static string ChestKey(DarkMap map, RectangleF box) => $"{map.Name}@{(int)box.X},{(int)box.Y}";
		public static bool IsOpen(string chest) => Main.LocalPlayer.GetModPlayer<DarkChests>().Opened.Contains(chest);

		public static void Look(DarkMap map, DarkThing thing)
		{
			looked.TryGetValue(thing, out int before);
			looked[thing] = before + 1;
			With = thing.Who;
			switch (thing.Kind)
			{
				case ThingKind.Star:
					Star(thing);
					break;
				case ThingKind.Chest:
					Chest(thing.Text != "" ? thing.Text : ChestKey(map, thing.Box));
					break;
				case ThingKind.Shop:
					Shop();
					break;
				case ThingKind.Sign:
					Say(thing.Text, () => Ask("* (There's small print.)", "Read it", () => DarkWorldSystem.Show(thing.More), "Leave it"));
					break;
				case ThingKind.Talk:
					DarkStory.Play(DarkStory.Pick(thing.Scenes), thing.Who);
					break;
				default:
					DarkWorldSystem.Show(before > 0 && thing.More != "" ? thing.More : thing.Text);
					break;
			}
		}

		private static void Star(DarkThing thing)
		{
			SaveBottle.TouchNear(DarkWorldSystem.Pos);
			Player p = Main.LocalPlayer;
			DarkFountain.Sound("heal", SoundID.Item4, p.Center);
			p.statLife = p.statLifeMax2;
			p.statMana = p.statManaMax2;
			Say(thing.Text + "\n* HP and mana restored.", () => Ask("* (Save your character?)", "Save", () =>
			{
				if (!Main.dedServ)
					Player.SavePlayer(Main.ActivePlayerFileData);
				DarkFountain.Sound("item", SoundID.MenuOpen, p.Center);
				DarkWorldSystem.Show("* (Your character was saved.)");
			}, "Not now"));
		}

		private static void Chest(string key)
		{
			Player p = Main.LocalPlayer;
			var opened = p.GetModPlayer<DarkChests>().Opened;
			if (opened.Contains(key))
			{
				DarkWorldSystem.Show("* (The chest is empty.)\n* (You already took everything.)");
				return;
			}
			opened.Add(key);
			(int potion, int coins) = Main.hardMode ? (ItemID.GreaterHealingPotion, 5) : (ItemID.HealingPotion, 1);
			Give(ItemID.BandofRegeneration, 1);
			Give(potion, 5);
			Give(ItemID.GoldCoin, coins);
			DarkFountain.Sound("item", SoundID.Grab, p.Center);
			Say($"* (You opened the chest.)\n* (You got a {Lang.GetItemNameValue(ItemID.BandofRegeneration)}.)",
				() => DarkWorldSystem.Show($"* (There were 5 {Lang.GetItemNameValue(potion)}s and {coins} gold under it.)"));
		}

		/// <summary>What the vending machine has, and its price in copper.</summary>
		public static (int item, int price) Goods => Main.hardMode ? (ItemID.GreaterHealingPotion, Item.buyPrice(silver: 60)) : (ItemID.HealingPotion, Item.buyPrice(silver: 12));

		private static void Shop()
		{
			(int item, int price) = Goods;
			string name = Lang.GetItemNameValue(item);
			Say("* (A vending machine. It hums.)", () => Ask($"* ({name}, {price / 100} silver.)", "Buy", () =>
			{
				Player p = Main.LocalPlayer;
				if (!p.BuyItem(price))
				{
					DarkWorldSystem.Show("* (It spits your coins back out.)\n* (You can't afford it.)");
					return;
				}
				Give(item, 1);
				DarkFountain.Sound("item", SoundID.Grab, p.Center);
				DarkWorldSystem.Show($"* (Clunk.)\n* (You got a {name}.)");
			}, "Don't"));
		}

		// (Whatever doesn't fit lands at the character's feet in Terraria)
		private static void Give(int item, int count) =>
			Main.LocalPlayer.QuickSpawnItem(Main.LocalPlayer.GetSource_FromThis("MercyMode:DarkWorld"), item, count);
	}

	/// <summary>The Dark World chests a character has emptied: once each, for good.</summary>
	public class DarkChests : ModPlayer
	{
		public readonly HashSet<string> Opened = new();

		public override void SaveData(TagCompound tag)
		{
			if (Opened.Count > 0)
				tag["darkChests"] = new List<string>(Opened);
		}

		public override void LoadData(TagCompound tag)
		{
			Opened.Clear();
			Opened.UnionWith(tag.GetList<string>("darkChests"));
		}
	}
}
