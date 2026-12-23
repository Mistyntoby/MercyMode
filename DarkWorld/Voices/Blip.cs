using System;
using System.IO;
using System.Text;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// A short piece cut out of one of Terraria's own sounds, so a character can talk with it: the sound itself is read from the
	/// player's Terraria and never ships with the mod. The numbers come out of tools/sound/voices.py, which does the same steps.
	/// </summary>
	/// <param name="Sound">The file in Terraria's Content/Sounds.</param>
	/// <param name="Start">Where to cut in, in milliseconds.</param>
	/// <param name="Length">How long it gets, in milliseconds.</param>
	/// <param name="Speed">Slower is lower: 0.5 is an octave down.</param>
	/// <param name="Low">Takes the hiss off above this (Hz).</param>
	/// <param name="Gain">Brings it to the same loudness as the others.</param>
	public sealed record Blip(string Sound, int Start, int Length, float Speed, float Low, float Gain)
	{
		public const int Rate = 44100;
		private const float AttackMs = 2f, ReleaseMs = 12f;

		public byte[] Cut(byte[] xnb) => ToPcm(Shape(ReadXnb(xnb)));

		private float[] Shape(float[] from)
		{
			int skip = Start * Rate / 1000;
			int n = Math.Min(Length * Rate / 1000, (int)Math.Ceiling((from.Length - 1 - skip) / Speed));
			if (n < 2)
				throw new InvalidDataException($"{Sound} is too short");
			var to = new float[n];
			for (int i = 0; i < n; i++)
			{
				float at = skip + i * Speed;
				int k = Math.Min((int)at, from.Length - 2);
				to[i] = MathF.FusedMultiplyAdd(at - k, from[k + 1] - from[k], from[k]);
			}
			float keep = 1f - MathF.Exp(-2f * MathF.PI * Low / Rate), mean = 0f;
			for (int pass = 0; pass < 2; pass++)
			{
				float y = 0f;
				for (int i = 0; i < n; i++)
					to[i] = y += keep * (to[i] - y);
			}
			foreach (float v in to)
				mean += v / n;
			for (int i = 0; i < n; i++)
			{
				float ms = i * 1000f / Rate, left = (n - 1 - i) * 1000f / Rate;
				to[i] = (to[i] - mean) * Math.Min(1f, ms / AttackMs) * Math.Min(1f, left / ReleaseMs) * Gain;
			}
			return to;
		}

		private static byte[] ToPcm(float[] a)
		{
			var pcm = new byte[a.Length * 2];
			for (int i = 0; i < a.Length; i++)
				BitConverter.TryWriteBytes(pcm.AsSpan(i * 2), (short)(Math.Clamp(a[i], -1f, 1f) * short.MaxValue));
			return pcm;
		}

		/// <summary>An uncompressed XNA sound (all of Terraria's are), as one channel at <see cref="Rate"/>.</summary>
		private static float[] ReadXnb(byte[] file)
		{
			if (file.Length < 10 || Encoding.ASCII.GetString(file, 0, 3) != "XNB" || (file[5] & 0xC0) != 0)
				throw new InvalidDataException("not an uncompressed XNB");
			using var r = new BinaryReader(new MemoryStream(file, 10, file.Length - 10));
			for (int readers = r.Read7BitEncodedInt(); readers > 0; readers--)
			{
				r.ReadString();
				r.ReadInt32();
			}
			r.Read7BitEncodedInt(); // shared resources
			r.Read7BitEncodedInt(); // which reader
			int format = r.ReadInt32();
			int tag = r.ReadInt16(), channels = r.ReadInt16(), rate = r.ReadInt32();
			r.ReadInt32();
			r.ReadInt16();
			int bits = r.ReadInt16();
			r.ReadBytes(format - 16);
			if (tag != 1 || bits is not (8 or 16) || channels < 1)
				throw new InvalidDataException($"unexpected sound format {tag}, {bits} bits");
			byte[] data = r.ReadBytes(r.ReadInt32());
			int size = bits / 8 * channels, n = data.Length / size;
			var mono = new float[n];
			for (int i = 0; i < n; i++)
				for (int c = 0; c < channels; c++)
					mono[i] += (bits == 16 ? BitConverter.ToInt16(data, i * size + c * 2) / 32768f : (data[i * size + c] - 128) / 128f) / channels;
			if (rate == Rate)
				return mono;
			var even = new float[(int)((long)(n - 1) * Rate / rate)];
			for (int i = 0; i < even.Length; i++)
			{
				float at = i * (float)rate / Rate;
				int k = Math.Min((int)at, n - 2);
				even[i] = mono[k] + (at - k) * (mono[k + 1] - mono[k]);
			}
			return even;
		}
	}
}
