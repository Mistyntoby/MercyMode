using System;
using System.Collections;
using System.Text;
using Terraria.ModLoader;
using MercyMode.DarkWorld;

namespace MercyMode.Lab
{
	public partial class LabSystem
	{
		/// <summary>Everybody with a voice has a recording that's in the mod, or a piece of a Terraria sound that makes sense.</summary>
		private IEnumerable DarkVoicesRun()
		{
			foreach (var (name, voice) in DarkVoices.Cast)
			{
				Check(name == name.ToUpperInvariant(), $"{name}: names are in capitals in the text");
				Check(voice.Every > 0, $"{name} never says a thing");
				Check((voice.File == null) != (voice.Cut == null), $"{name} needs a recording or a cut, one of them");
				if (voice.File != null)
				{
					Check(ModContent.FileExists(DarkVoices.PathOf(voice)), $"{name}: no {voice.File}.wav in the mod");
					byte[] wav = ModContent.GetFileBytes(DarkVoices.PathOf(voice));
					Check(Encoding.ASCII.GetString(wav, 0, 4) == "RIFF", $"{voice.File}.wav isn't one");
					Check(BitConverter.ToInt16(wav, 22) == 1 && BitConverter.ToInt32(wav, 24) == Blip.Rate, $"{voice.File}.wav should be mono, {Blip.Rate} Hz");
					Check(wav.Length < Blip.Rate * 2 / 8, $"{voice.File}.wav is too long to say every other letter");
				}
				else
					Check(voice.Cut.Length is >= 30 and <= 120 && voice.Cut.Gain != 1f, $"{name}: the cut is too short, too long or was never levelled");
			}
			Check(!DarkVoices.Has(null) && !DarkVoices.Has("SOMEBODY"), "strangers keep the usual text sound");
			yield return null;
		}
	}
}
