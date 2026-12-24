using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using MercyMode.Deltarune;
using Terraria;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// A track, with the volume and pitch it's played at (1 is as recorded): a file in Deltarune's own mus folder by its bare
	/// name, or one of this mod's by its path ("MercyMode/DarkWorld/Tunes/BoneChoir.ogg"). It loops from end to end.
	/// </summary>
	public sealed record DarkTrack(string File, float Volume = 1f, float Pitch = 1f)
	{
		/// <summary>It comes with the mod.</summary>
		public bool Ours => File.Contains('/');
		public bool Exists => Ours ? ModContent.FileExists(File) : CyberWorld.MusicPath(File) != null;
	}

	/// <summary>
	/// The Dark World's music, from the player's own Deltarune or the chapter's own: a room's track loops until a room asks for another. A track is
	/// decoded when it's first wanted (off the main thread, it starts late rather than stalling) and dropped with the next.
	/// </summary>
	public class DarkMusic : ModSystem
	{
		private const int FadeTicks = 30;

		private static DarkTrack wanted, playing;
		private static Task<(byte[] pcm, int rate, int channels)> decoding;
		private static DarkTrack decodingTrack;
		private static SoundEffect effect;
		private static SoundEffectInstance instance;
		private static float level;

		/// <summary>What should be playing; null for nothing.</summary>
		public static DarkTrack Wanted => wanted;

		public static void Want(DarkTrack track) => wanted = track;

		public override void PostUpdateEverything()
		{
			if (Main.dedServ)
				return;
			// A battle has its own music; the room's waits where it was
			if (Battle.BattleSystem.Active && playing != null)
			{
				level = Math.Max(0f, level - 1f / FadeTicks);
				if (level <= 0f && instance?.State == SoundState.Playing)
					instance.Pause();
			}
			else if (instance?.State == SoundState.Paused)
				instance.Resume();
			else if (playing != null && playing != wanted)
			{
				level -= 1f / FadeTicks;
				if (level <= 0f)
					Stop();
			}
			// Not over the fall: it has its own sounds
			else if (playing == null && wanted != null && !DarkFall.Active && !Battle.BattleSystem.Active)
				Start();
			else if (playing != null)
				level = Math.Min(1f, level + 1f / FadeTicks);
			if (instance != null)
				instance.Volume = MathHelper.Clamp(DeltaruneAssets.BattleMusicVolume * playing.Volume * level, 0f, 1f) * (Main.hasFocus ? 1f : 0f);
		}

		private static void Start()
		{
			if (decodingTrack != wanted)
			{
				decodingTrack = wanted;
				decoding = null;
				if (wanted.Exists)
				{
					// (The mod's own files are read here: tModLoader's reader isn't for other threads)
					byte[] ours = wanted.Ours ? ModContent.GetFileBytes(wanted.File) : null;
					string path = wanted.Ours ? null : CyberWorld.MusicPath(wanted.File);
					decoding = Task.Run(() => AudioDecoder.DecodeOgg(ours ?? File.ReadAllBytes(path)));
				}
			}
			if (decoding == null || !decoding.IsCompleted)
				return;
			if (decoding.IsCompletedSuccessfully)
			{
				var (pcm, rate, channels) = decoding.Result;
				effect = new SoundEffect(pcm, rate, channels == 1 ? AudioChannels.Mono : AudioChannels.Stereo);
				instance = effect.CreateInstance();
				instance.IsLooped = true;
				// XNA counts pitch in octaves
				instance.Pitch = MathHelper.Clamp((float)Math.Log2(wanted.Pitch), -1f, 1f);
				instance.Volume = 0f;
				instance.Play();
				playing = wanted;
				level = 0f;
				decodingTrack = null;
			}
			else
				ModContent.GetInstance<MercyMode>().Logger.Warn($"Couldn't decode {wanted.File}: {decoding.Exception?.GetBaseException().Message}");
			// (After a failure decodingTrack still says so: it isn't tried again and again)
			decoding = null;
		}

		private static void Stop()
		{
			instance?.Stop();
			instance?.Dispose();
			effect?.Dispose();
			instance = null;
			effect = null;
			playing = null;
			decodingTrack = null;
		}

		public override void OnWorldUnload()
		{
			wanted = null;
			decoding = null;
			Stop();
		}

		public override void Unload()
		{
			wanted = null;
			if (!Main.dedServ)
				Main.QueueMainThreadAction(Stop);
		}
	}
}
