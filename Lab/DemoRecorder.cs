using System;
using System.Diagnostics;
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
		public static readonly bool Wanted = DemoSystem.Enabled && Rate is ("1" or "60" or "stills" or "watch");
		/// <summary>MERCYMODE_DEMO_RECORD=stills: only what the script asks for.</summary>
		private static readonly bool Film = Rate is "1" or "60";
		/// <summary>MERCYMODE_DEMO_RECORD=watch: plays without ever reading the screen back, to see what memory the game itself takes.</summary>
		private static readonly bool Look = Rate != "watch";
		/// <summary>30 pictures a second, or every tick (MERCYMODE_DEMO_RECORD=60) to check how smooth something is.</summary>
		private static readonly int Every = Rate == "60" ? 1 : 2;
		/// <summary>The script's own clock; negative while there's nothing to record.</summary>
		public static int Tick = -1;

		/// <summary>Set to a name for one still of the next finished picture (demo-NAME.png); it's null again when that's written.</summary>
		public static string Snap;

		private const long MostMemory = 5L << 30;
		private static int checkedAt;
		private static int last = -1;
		private static byte[] pixels;
		private static Stream raw;
		/// <summary>MERCYMODE_DEMO_FILM: a file to have ffmpeg make as it goes, instead of demo-frames.raw.</summary>
		private static readonly string Out = Environment.GetEnvironmentVariable("MERCYMODE_DEMO_FILM");
		private static Process ffmpeg;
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
			ffmpeg?.WaitForExit(60000);
			raw = null;
			index = null;
			ffmpeg = null;
		}

		private static void Capture(GameTime _)
		{
			var gd = Main.graphics.GraphicsDevice;
			if (!Look)
				Snap = null;
			if (Snap != null)
			{
				using var still = new Microsoft.Xna.Framework.Graphics.Texture2D(gd, gd.PresentationParameters.BackBufferWidth, gd.PresentationParameters.BackBufferHeight);
				var shot = new Color[still.Width * still.Height];
				gd.GetBackBufferData(shot);
				for (int i = 0; i < shot.Length; i++)
					shot[i].A = 255;
				still.SetData(shot);
				using FileStream png = File.Create(Path.Combine(Main.SavePath, $"demo-{Snap}.png"));
				still.SaveAsPng(png, still.Width, still.Height);
				Snap = null;
			}
			// Reading the screen back leaks with some drivers, a whole picture each time: stop long before the computer notices
			if (++checkedAt % 60 == 0 && Environment.WorkingSet > MostMemory)
			{
				File.WriteAllText(Path.Combine(Main.SavePath, "demo-memory.txt"), $"stopped at {Environment.WorkingSet >> 20} MB");
				Close();
				Environment.Exit(3);
			}
			if (!Film)
				return;
			// (Four minutes at most: it's over 100 MB a second)
			if (Tick < 0 || Tick > 60 * (Out == null ? 240 : 900) || last >= 0 && Tick - last < Every)
				return;
			int w = gd.PresentationParameters.BackBufferWidth, h = gd.PresentationParameters.BackBufferHeight;
			if (raw == null)
			{
				if (string.IsNullOrEmpty(Out))
					raw = File.Create(Path.Combine(Main.SavePath, "demo-frames.raw"));
				else
				{
					ffmpeg = Process.Start(new ProcessStartInfo("ffmpeg", $"-y -loglevel error -f rawvideo -pix_fmt rgba -s {w}x{h} -r {60 / Every} -i - -vf crop=trunc(iw/2)*2:trunc(ih/2)*2 -c:v libx264 -preset veryfast -crf 20 -pix_fmt yuv420p \"{Out}\"")
						{ RedirectStandardInput = true, UseShellExecute = false, CreateNoWindow = true });
					raw = ffmpeg.StandardInput.BaseStream;
				}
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
