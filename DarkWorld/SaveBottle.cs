using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MercyMode.Battle;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// A SAVE point: a star that got caught in a bottle. It leans about when nobody's there, hops at the cork when somebody
	/// is, sinks when they leave, and gets out for two seconds when it's used. The same in a Dark World and in Terraria.
	/// Drawn by tools/art/save_bottle.py, whose frames are in this order.
	/// </summary>
	public sealed class SaveBottle
	{
		public const int Idle = 0, Near = 32, Away = 50, Use = 62, Frames = 92;
		/// <summary>Ticks to a frame: 8 a second when it's calm, 15 when it isn't.</summary>
		private const float Calm = 7.5f, Quick = 4f;
		public const int UseTicks = (int)((Frames - Use) * Quick);

		private bool close;
		private uint since, used, seen;
		private bool outside;

		/// <summary>Which frame to show now, and how strong its light is.</summary>
		public (int frame, float light) At(uint now, bool someone)
		{
			// Not looked at for a second (another room, off the screen): it starts over, with nothing to be sad about
			if (now - seen > 60)
				(close, outside, since) = (false, false, now - 1000);
			seen = now;
			if (someone != close)
				(close, since) = (someone, now);
			if (outside)
			{
				int n = (int)((now - used) / Quick);
				if (n < Frames - Use)
					return (Use + n, n < 2 ? 1.2f : n == 2 ? 1.6f : n < 11 ? 2.1f : n < 24 ? 1.6f : 1.2f);
				outside = false;
				// Back in the bottle, and on from there
				since = Math.Max(since, now);
			}
			if (close)
				return (Near + (int)((now - since) / Quick) % (Away - Near), 1.35f);
			int left = (int)((now - since) / Calm);
			if (left < Use - Away)
				return (Away + left, 1.2f - 0.05f * left);
			float k = now / Calm % Near;
			return (Idle + (int)k, 0.85f + 0.15f * (float)Math.Sin(k / Near * MathHelper.TwoPi));
		}

		public void Touch(uint now)
		{
			(used, outside) = (now, true);
			seen = now;
		}

		// ---------------------------------------------------------------- the ones there are

		private static readonly Dictionary<(bool dark, int x, int y), SaveBottle> all = new();

		private static SaveBottle Of(bool dark, int x, int y) => all.TryGetValue((dark, x, y), out SaveBottle b) ? b : all[(dark, x, y)] = new SaveBottle();

		public static void Forget() => all.Clear();

		/// <summary>The one in a Dark World that's nearest to these feet has just been used.</summary>
		public static void TouchNear(Vector2 feet)
		{
			uint now = Main.GameUpdateCount;
			all.Where(b => b.Key.dark && now - b.Value.seen < 60).OrderBy(b => Vector2.DistanceSquared(new Vector2(b.Key.x, b.Key.y), feet)).Select(b => b.Value).FirstOrDefault()?.Touch(now);
		}

		/// <summary>The one on these tiles (their top left corner) has just been used.</summary>
		public static void TouchTile(int i, int j) => Of(false, i, j).Touch(Main.GameUpdateCount);

		// ---------------------------------------------------------------- drawing

		private const int CellW = 128, CellH = 124, Across = 8;
		/// <summary>The middle of its foot in a frame.</summary>
		private static readonly Vector2 Foot = new(52f, 120f);
		private static Asset<Texture2D> sheet;

		private static void Draw(SpriteBatch sb, Vector2 foot, int frame, float scale, int tall = CellH)
		{
			sheet ??= ModContent.Request<Texture2D>("MercyMode/DarkWorld/SaveBottle", AssetRequestMode.ImmediateLoad);
			sb.Draw(sheet.Value, foot, new Rectangle(frame % Across * CellW, frame / Across * CellH, CellW, tall), Color.White, 0f, Foot, scale, SpriteEffects.None, 0f);
		}

		/// <summary>On two tiles of Terraria's: two pixels to one of the picture's, like everything there.</summary>
		public static void DrawTile(SpriteBatch sb, int i, int j, Vector2 foot)
		{
			bool someone = Main.LocalPlayer.active && !Main.LocalPlayer.dead && Main.LocalPlayer.DistanceSQ(new Vector2(i * 16 + 16, j * 16 + 16)) < 80f * 80f;
			Draw(sb, foot, Of(false, i, j).At(Main.GameUpdateCount, someone).frame, 1f);
		}

		/// <summary>One of the player's pixels, in map pixels.</summary>
		private const float Dot = 1.5f;
		private static readonly Color Cream = new(255, 236, 176), Dark = new(18, 12, 34);

		/// <summary>
		/// In a Dark World: puts its light on the floor, and gives back what draws the bottle itself, for when it's its turn.
		/// <paramref name="floor"/>: is there floor here (map pixels)? The light stops where it does.
		/// <paramref name="glows"/>: for a room with the lights out, where what's drawn over the darkness goes.
		/// </summary>
		public static Action InRoom(Vector2 foot, Vector2 feet, Func<Vector2, bool> floor, List<Action> glows = null)
		{
			// On the same grid as the room's own pictures
			foot = new Vector2((float)Math.Round(foot.X / Dot) * Dot, (float)Math.Round(foot.Y / Dot) * Dot);
			(int frame, float light) = Of(true, (int)foot.X, (int)foot.Y).At(Main.GameUpdateCount, Vector2.DistanceSquared(foot, feet) < 50f * 50f);
			float power = Math.Min(1.25f, 0.55f + light * 0.35f);
			Light(foot, power, floor);
			DrDraw.Rect(foot.X - 9f * Dot, foot.Y, 20f * Dot, Dot * 2f, Dark * 0.45f);
			glows?.Add(() =>
			{
				// Round the player it's light anyway, and there its light would lie on top of them
				float away = MathHelper.Clamp((Vector2.Distance(foot, feet) - 55f) / 25f, 0f, 1f);
				if (away > 0f)
					Light(foot, power * away, floor);
				// They're in front of it: only what's higher than their head
				bool behind = feet.Y >= foot.Y && Math.Abs(feet.X - foot.X) < 45f;
				Still(foot, frame, behind ? feet.Y - 42f : float.MaxValue);
			});
			return () => Still(foot, frame, float.MaxValue);
		}

		/// <param name="until">Nothing of it below here.</param>
		private static void Still(Vector2 foot, int frame, float until)
		{
			int tall = (int)Math.Min(CellH, (until - foot.Y) / (Dot / 2f) + Foot.Y);
			if (tall <= 0)
				return;
			if (DrDraw.Traced != null)
				DrDraw.Trace("bottle", foot.X, foot.Y, frame);
			else
				Draw(DrDraw.Sb, foot, frame, Dot / 2f, tall);
		}

		private static void Light(Vector2 foot, float power, Func<Vector2, bool> floor)
		{
			for (int y = -9; y <= 9; y++)
			{
				int from = 0, last = 0;
				for (int x = -22; x <= 23; x++)
				{
					float d = new Vector2(x / 22f, y / 9.5f).Length();
					int step = d > 1f || x > 22 ? 0 : d > 0.74f ? 1 : d > 0.46f ? 2 : 3;
					if (step > 0 && !floor(foot + new Vector2(x + 0.5f, y + 0.5f) * Dot))
						step = 0;
					if (step == last)
						continue;
					if (last > 0)
						DrDraw.Rect(foot.X + from * Dot, foot.Y + y * Dot, (x - from) * Dot, Dot, Cream * (power * (last == 1 ? 0.2f : last == 2 ? 0.36f : 0.58f)));
					(from, last) = (x, step);
				}
			}
		}
	}

	public class SaveBottles : ModSystem
	{
		public override void ClearWorld() => SaveBottle.Forget();
	}
}
