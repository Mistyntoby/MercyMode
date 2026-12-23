using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using MercyMode.Deltarune;
using Terraria;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld
{
	/// <summary>How somebody sounds while their words type out.</summary>
	public sealed record DarkVoice
	{
		/// <summary>One of the recordings in this folder (a soundfont's instrument), without the .wav.</summary>
		public string File { get; init; }
		/// <summary>Or a piece of one of Terraria's own sounds.</summary>
		public Blip Cut { get; init; }
		/// <summary>A blip every this many letters. Three is a slow talker.</summary>
		public int Every { get; init; } = 2;
		/// <summary>Every other blip is this much higher (1 is an octave).</summary>
		public float Swing { get; init; }
		public float Volume { get; init; } = 1f;

		internal string Key => File ?? $"{Cut}";
	}

	/// <summary>
	/// Who has a voice of their own, by the name they're called in the text ("* TIBIAS: ..."), in rooms and in battles. Everybody
	/// else keeps the usual text sound. To give somebody a voice, add a line here; tools/sound/voices.py makes the sounds.
	/// </summary>
	public class DarkVoices : ModSystem
	{
		private static readonly Dictionary<string, DarkVoice> cast = new()
		{
			// The Empty House
			["SETTLEY"] = new() { File = "Bassoon" },
			["UNBLINK"] = new() { File = "Ocarina" },
			["LADY CLASP"] = new() { File = "Harpsichord" },
			["MR. KNOCKS"] = new() { Cut = new Blip("Tink_0", 0, 55, 0.55f, 4500f, 0.93f) },
			["SURGE"] = new() { Cut = new Blip("NPC_Hit_1", 0, 80, 0.5f, 3000f, 1.01f), Every = 3 },
			["OLD TOCK"] = new() { File = "Woodblock", Swing = 0.35f },
			// The Hoard
			["MR. SILVER"] = new() { Cut = new Blip("Coin_1", 0, 70, 0.5f, 5000f, 3.18f) },
			["SGT. SNOUT"] = new() { File = "Sax" },
			["LAST SIP"] = new() { File = "Bottle" },
			["TURNKEY"] = new() { File = "Kalimba" },
			["MR. BRIMFUL"] = new() { File = "Trombone", Every = 3 },
			// Cold Storage
			["TAGSBY"] = new() { Cut = new Blip("Zombie_11", 20, 70, 1.5f, 6000f, 0.66f) },
			["FLINKA"] = new() { File = "Recorder" },
			["DRIFTON"] = new() { File = "MutedTrumpet", Every = 3 },
			["HALFDAN"] = new() { File = "Horn", Volume = 1.3f },
			["MISS KEEPSAKE"] = new() { File = "MusicBox" },
			["LUMPKIN"] = new() { Cut = new Blip("Drip_1", 0, 70, 0.7f, 5000f, 1.01f) },
			// Bone Choir
			["TIBIAS"] = new() { Cut = new Blip("NPC_Hit_2", 0, 60, 0.75f, 5000f, 0.93f), Volume = 1.3f },
			["UPRIGHT"] = new() { File = "Piano" },
			["MEZZA MORTA"] = new() { File = "Oohs" },
			["PAIGE"] = new() { File = "Pizzicato" },
			["MAESTRO MORI"] = new() { File = "Choir", Every = 3 },
			["BARMAN"] = new() { File = "Bass" },
		};

		/// <summary>Next to the usual text sound, which plays a good deal quieter than it was recorded.</summary>
		private const float Loud = 0.5f;

		/// <summary>The sounds by <see cref="DarkVoice.Key"/>; null for one that couldn't be made.</summary>
		private static readonly Dictionary<string, SoundEffect> made = new();

		internal static IReadOnlyDictionary<string, DarkVoice> Cast => cast;

		public static bool Has(string name) => name != null && cast.ContainsKey(name);

		/// <summary>
		/// The sound of one letter. <paramref name="nth"/> counts the letters of this line that sound, from 0. False if this isn't
		/// somebody with a voice, or the player set another sound for text (or none): play the usual one.
		/// </summary>
		public static bool Letter(string name, int nth)
		{
			if (Main.dedServ || !Has(name))
				return false;
			MercyConfig config = ModContent.GetInstance<MercyConfig>();
			if (config.MenuSoundRedirect != MercySoundRedirect.Deltarune)
				return false;
			DarkVoice voice = cast[name];
			if (!made.TryGetValue(voice.Key, out SoundEffect sound))
				made[voice.Key] = sound = Make(name, voice);
			if (sound == null)
				return false;
			if (nth % voice.Every != 0)
				return true;
			float volume = MathHelper.Clamp(Main.soundVolume * config.BattleSoundVolume * voice.Volume * Loud, 0f, 1f);
			if (volume > 0f)
				sound.Play(volume, nth / voice.Every % 2 == 1 ? voice.Swing : 0f, 0f);
			return true;
		}

		private static SoundEffect Make(string name, DarkVoice voice)
		{
			try
			{
				if (voice.File != null)
					return AudioDecoder.ToSoundEffect(ModContent.GetFileBytes(PathOf(voice)));
				byte[] file = File.ReadAllBytes(Path.Combine(Main.instance.Content.RootDirectory, "Sounds", voice.Cut.Sound + ".xnb"));
				return new SoundEffect(voice.Cut.Cut(file), Blip.Rate, AudioChannels.Mono);
			}
			catch (Exception e)
			{
				ModContent.GetInstance<MercyMode>().Logger.Warn($"No voice for {name}: {e.Message}");
				return null;
			}
		}

		internal static string PathOf(DarkVoice voice) => $"MercyMode/DarkWorld/Voices/{voice.File}.wav";

		public override void Unload()
		{
			SoundEffect[] old = new List<SoundEffect>(made.Values).ToArray();
			made.Clear();
			Main.QueueMainThreadAction(() =>
			{
				foreach (SoundEffect sound in old)
					sound?.Dispose();
			});
		}
	}
}
