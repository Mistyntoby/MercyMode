using System;
using System.IO;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace MercyMode.Lab
{
	/// <summary>
	/// Records the scripted demo from inside the game, so the window can sit behind whatever else is on screen and never
	/// needs the focus. Every other tick (30 a second) the finished picture is added to demo-frames.raw in the save folder,
	/// plain RGBA, with the tick of each one in demo-frames.txt (first line: width and height). Only with MERCYMODE_DEMO and
	/// MERCYMODE_DEMO_RECORD=1 both set. To a video: ffmpeg -f rawvideo -pix_fmt rgba -s WxH -r 30 -i demo-frames.raw out.mp4
	/// </summary>
	public class DemoRecorder : ModSystem
	{
		private static readonly string Rate = Environment.GetEnvironmentVariable("MERCYMODE_DEMO_RECORD");
		public static readonly bool Wanted = DemoSystem.Enabled && Rate is ("1" or "60");
		/// <summary>30 pictures a second, or every tick (MERCYMODE_DEMO_RECORD=60) to check how smooth something is.</summary>
		private static readonly int Every = Rate == "60" ? 1 : 2;
		/// <summary>The script's own clock; negative while there's nothing to record.</summary>
		public static int Tick = -1;

		private static int last = -1;
		private static byte[] pixels;
		private static FileStream raw;
		private static StreamWriter index;
		private static MethodInfo setActive;

		public override void Load()
		{
			if (!Wanted)
				return;
			setActive = typeof(Game).GetProperty("IsActive")?.GetSetMethod(true);
			// A single-player game stops while another window has the focus: this one plays on
			On_Main.DoUpdate += PlayOn;
			Main.OnPostDraw += Capture;
		}

		public override void Unload()
		{
			if (!Wanted)
				return;
			Main.OnPostDraw -= Capture;
			Close();
		}

		private static void PlayOn(On_Main.orig_DoUpdate orig, Main self, ref GameTime gameTime)
		{
			setActive?.Invoke(self, new object[] { true });
			Main.hasFocus = true;
			orig(self, ref gameTime);
		}

		public static void Close()
		{
			Tick = -1;
			raw?.Dispose();
			index?.Dispose();
			raw = null;
			index = null;
		}

		private static void Capture(GameTime _)
		{
			// (Four minutes at most: it's over 100 MB a second)
			if (Tick < 0 || Tick > 60 * 240 || last >= 0 && Tick - last < Every)
				return;
			var gd = Main.graphics.GraphicsDevice;
			int w = gd.PresentationParameters.BackBufferWidth, h = gd.PresentationParameters.BackBufferHeight;
			if (raw == null)
			{
				raw = File.Create(Path.Combine(Main.SavePath, "demo-frames.raw"));
				index = new StreamWriter(Path.Combine(Main.SavePath, "demo-frames.txt"));
				index.WriteLine($"{w} {h}");
				pixels = new byte[w * h * 4];
			}
			// (resized in the middle: the frames would no longer line up)
			if (pixels.Length != w * h * 4)
				return;
			last = Tick;
			gd.GetBackBufferData(pixels);
			raw.Write(pixels, 0, pixels.Length);
			index.WriteLine(Tick);
		}
	}
}
