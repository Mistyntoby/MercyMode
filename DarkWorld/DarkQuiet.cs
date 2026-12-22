using System;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// The world goes quiet for the Dark Fountain: Terraria's music and ambience fade out from the stab, and once they're
	/// gone no sound from the world plays either (the world keeps running behind the Dark World: zombies, doors, rain).
	/// It all fades back in on the way out.
	///
	/// The volumes are only turned down while Terraria updates its audio and put straight back, so the player's sliders
	/// and saved settings never change, and the track carries on where it was. Works on music boxes and boss tracks too.
	/// </summary>
	public class DarkQuiet : ModSystem
	{
		/// <summary>How long the fade out takes from the stab, and the fade back in, in ticks.</summary>
		public const int OutTicks = 120, InTicks = 120;

		/// <summary>How loud the world is: 1 as usual, 0 silent.</summary>
		public static float Level { get; private set; } = 1f;

		/// <summary>Set while the fountain or the Dark World plays a sound of its own (<see cref="DarkFountain.Sound"/>).</summary>
		internal static bool Ours;

		private static bool Wanted => DarkWorldSystem.Active
			|| DarkFountain.Phase is not (FountainPhase.None or FountainPhase.Hover or FountainPhase.Plunge or FountainPhase.FadeIn or FountainPhase.Drain);

		public override void Load()
		{
			Level = 1f;
			if (Main.dedServ)
				return;
			On_Main.UpdateAudio += TurnedDown;
			On_SoundPlayer.Play += WorldSounds;
		}

		public override void PostUpdateEverything() =>
			Level = Wanted ? Math.Max(0f, Level - 1f / OutTicks) : Math.Min(1f, Level + 1f / InTicks);

		public override void OnWorldUnload() => Level = 1f;

		/// <summary>Whether a sound with a place in the world (or an ambient one) is held back right now. (In a battle the world stands still: the
		/// sounds are the battle's.)</summary>
		public static bool Blocks(SoundType type, bool inWorld) => Level <= 0f && !Ours && !Battle.BattleSystem.Active && (inWorld || type == SoundType.Ambient);

		private static void TurnedDown(On_Main.orig_UpdateAudio orig, Main self)
		{
			if (Level >= 1f)
			{
				orig(self);
				return;
			}
			float music = Main.musicVolume, ambient = Main.ambientVolume;
			// Never quite 0 for the music: Terraria drops the track at 0 and would start it over
			float quietMusic = Main.musicVolume = music <= 0f ? 0f : Math.Max(0.0001f, music * Level);
			float quietAmbient = Main.ambientVolume = ambient * Level;
			try
			{
				orig(self);
			}
			finally
			{
				if (Main.musicVolume == quietMusic)
					Main.musicVolume = music;
				if (Main.ambientVolume == quietAmbient)
					Main.ambientVolume = ambient;
			}
		}

		// (Interface sounds have no position: menus and chat still click)
		private static ReLogic.Utilities.SlotId WorldSounds(On_SoundPlayer.orig_Play orig, SoundPlayer self, ref SoundStyle style,
			Microsoft.Xna.Framework.Vector2? position, SoundUpdateCallback updateCallback)
			=> Blocks(style.Type, position.HasValue) ? ReLogic.Utilities.SlotId.Invalid : orig(self, ref style, position, updateCallback);
	}
}
