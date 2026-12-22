using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using MercyMode.Battle.Encounters;
using MercyMode.Deltarune;
using static MercyMode.Battle.BattleConstants;

namespace MercyMode.Battle
{
	/// <summary>
	/// Deltarune's extras on top of the battle: enemies talk in speech bubbles as their turn starts, TIRED enemies (blue
	/// names) can be put to sleep with PACIFY.
	/// </summary>
	public partial class BattleSystem
	{
		/// <summary>Deltarune's blue for a TIRED enemy's name.</summary>
		private static readonly Color TiredBlue = new(60, 160, 255);

		/// <summary>The spare star after a spareable enemy's name (spr_sparestar, or a drawn star).</summary>
		/// <returns>How wide it is.</returns>
		private float DrawSpareMark(float x, float y)
		{
			var spr = DeltaruneAssets.Sprite("spr_sparestar");
			if (spr != null && DrDraw.Sprite("spr_sparestar", (int)(time / 8), x + spr.Origin.X, y + spr.Origin.Y, Color.White, 1f))
				return spr.Frame(0).Width;
			Color yellow = new(255, 255, 0);
			DrDraw.Rect(x + 6, y + 1, 4, 14, yellow);
			DrDraw.Rect(x + 1, y + 6, 14, 4, yellow);
			DrDraw.Rect(x + 4, y + 4, 8, 8, yellow);
			return 16f;
		}

		/// <summary>The TIRED mark: spr_tiredmark, or little blue z's.</summary>
		/// <returns>How wide it is.</returns>
		private float DrawTiredMark(float x, float y)
		{
			var spr = DeltaruneAssets.Sprite("spr_tiredmark");
			if (spr != null && DrDraw.Sprite("spr_tiredmark", (int)(time / 10), x + spr.Origin.X, y + spr.Origin.Y, Color.White, 1f))
				return spr.Frame(0).Width;
			// Two little z's, one up and one down, in Deltarune's cyan
			Color zc = new(110, 220, 230);
			DrDraw.Text("z", x, y + 1, zc, DrDraw.SmallFont, 0.7f);
			DrDraw.Text("z", x + 7, y + 6, zc, DrDraw.SmallFont, 0.7f);
			return 16f;
		}

		/// <summary>
		/// A command button pulsing white: Deltarune's own white frame if the sprite has one, otherwise its selected
		/// frame (the one with the name under it) turned white.
		/// </summary>
		private void DrawButtonGlow(string sprite, string label, float x, float y)
		{
			float a = 0.45f + 0.45f * (float)Math.Sin(time / 12f);
			var spr = DeltaruneAssets.Sprite(sprite);
			if (spr == null)
			{
				DrDraw.Outline(x, y, 31, 32, Color.White * a, 2);
				DrDraw.Text(label, x + 15 - DrDraw.Measure(label, DrDraw.SmallFont) * 0.35f, y + 33, Color.White * a, DrDraw.SmallFont, 0.7f);
				return;
			}
			// Only the button's coloured parts light up (outline, icon, name), not its black inside
			Texture2D tex = spr.Frames.Length >= 3 ? spr.Frame(2) : WhiteMask.OfBright(spr.Frame(1));
			DrDraw.Sb.Draw(tex, new Vector2(x, y), null, Color.White * a, 0f, spr.Origin, 1f, SpriteEffects.None, 0f);
		}

		// ---- PACIFY ----

		/// <summary>PACIFY on a TIRED target: it falls asleep and is spared. Returns the lines to show.</summary>
		internal List<string> PacifyTarget()
		{
			BattleEnemy who = targetEnemy;
			string name = encounter.Name;
			who.Out = true;
			NoteRewardSpare(who);
			// The spell: sparkles off the caster with the cast sound, then the target nods off and fades away
			DeltaruneAssets.Play("spellcast", Terraria.ID.SoundID.Item4);
			Sparks.Burst(this, HeroFeetNow + new Vector2(0f, -40f), 12, new Color(160, 200, 255), 2.4f);
			if (duelWith < 0)
				enemyOverride = new PacifyAnimation(enemySnap);
			if (Net.BattleNet.Online)
				Net.BattleNet.SendSpare(encounter.Npc);
			else
				encounter.Spare();
			var lines = new List<string> { $"* You cast PACIFY!\n* {name} fell asleep!" };
			if (LivingEnemies.Count == 0)
			{
				battleOver = true;
				return lines;
			}
			if (OnEnemySpared(who) is string squad)
				lines.Add(squad);
			RetargetIfNeeded();
			return lines;
		}

		// ---- speech bubbles ----

		/// <summary>
		/// How a letter moves, like Deltarune's text writer: still, shaking in place (a jitter every couple of frames),
		/// trembling (a bigger shake: scared, freezing, furious) or waving (a sine down the line: ghostly, sleepy, sing-song).
		/// </summary>
		internal enum TextFx : byte { None, Shake, Tremble, Wave }

		/// <summary>
		/// A bubble line with its effects marked inline, [shake]...[/shake], [tremble]...[/tremble] and [wave]...[/wave]:
		/// the plain text, and each letter's effect.
		/// </summary>
		internal static (string plain, TextFx[] fx) ParseBubble(string text)
		{
			var plain = new System.Text.StringBuilder();
			var fx = new List<TextFx>();
			TextFx now = TextFx.None;
			int i = 0;
			while (i < text.Length)
			{
				if (text[i] == '[')
				{
					int end = text.IndexOf(']', i);
					if (end > i)
					{
						string tag = text.Substring(i + 1, end - i - 1).ToLowerInvariant();
						TextFx? set = tag switch
						{
							"shake" => TextFx.Shake,
							"tremble" => TextFx.Tremble,
							"wave" => TextFx.Wave,
							"/shake" or "/tremble" or "/wave" => TextFx.None,
							_ => null,
						};
						if (set is TextFx f)
						{
							now = f;
							i = end + 1;
							continue;
						}
					}
				}
				plain.Append(text[i]);
				fx.Add(now);
				i++;
			}
			return (plain.ToString(), fx.ToArray());
		}

		internal static string BubblePlain(string text) => text == null ? "" : ParseBubble(text).plain;

		/// <summary>
		/// Where a letter sits off its place right now for its effect (in battle pixels). Driven by the real clock and not
		/// snapped to pixels, so it moves smoothly at whatever rate the screen draws.
		/// </summary>
		private static Vector2 LetterOffset(TextFx fx, int index)
		{
			// Seconds, continuous between game ticks
			float s = (float)BackgroundClock.Elapsed.TotalSeconds;
			switch (fx)
			{
				case TextFx.Shake:
				case TextFx.Tremble:
				{
					// Glides between random spots (a new one about 14 times a second): a smooth jitter, not a jump
					float amp = fx == TextFx.Tremble ? 2f : 1.1f;
					float t = s * (fx == TextFx.Tremble ? 18f : 14f) + index * 0.37f;
					return new Vector2(SmoothNoise(index * 2, t), SmoothNoise(index * 2 + 1, t)) * amp;
				}
				case TextFx.Wave:
					return new Vector2(0f, (float)Math.Sin(s * 7.2f + index * 0.55f) * 2f);
				default:
					return Vector2.Zero;
			}
		}

		/// <summary>-1..1, changing smoothly with <paramref name="t"/> (eased between random points at whole numbers).</summary>
		private static float SmoothNoise(int seed, float t)
		{
			int i = (int)Math.Floor(t);
			float f = t - i;
			f = f * f * (3f - 2f * f);
			return MathHelper.Lerp(Hash(seed, i), Hash(seed, i + 1), f);
		}

		private static float Hash(int seed, int i)
		{
			uint h = (uint)(seed * 73856093) ^ (uint)(i * 19349663);
			h ^= h >> 13;
			h *= 0x5bd1e995;
			h ^= h >> 15;
			return (h & 0xffff) / 65535f * 2f - 1f;
		}

		/// <summary>
		/// Each enemy's speech bubble while its turn opens (Deltarune's): white, to its left, typing out, with a tail
		/// pointing at it. Sleepy z's float off TIRED enemies.
		/// </summary>
		private void DrawBubbles()
		{
			foreach (BattleEnemy en in enemies)
			{
				if (!en.Living)
					continue;
				Vector2 at = en.E.ScreenCenter;
				// Only while they talk, before the box opens
				if (string.IsNullOrEmpty(en.Bubble) || phase != Phase.EnemyTalk)
					continue;
				int age = time - en.BubbleAt;
				if (age < 0)
					continue;
				float alpha = 1f;
				int chars = Math.Min(BubblePlain(en.Bubble).Length, age / 2 + 1);

				// Deltarune's bubbles (obj_battleblcon): their own font, 9 to a letter and 20 to a line, black on white
				const float hspace = 9f, vspace = 20f;
				bool even = Main.dedServ || DeltaruneAssets.Font(DrDraw.BubbleFont) != null;
				string font = even ? DrDraw.BubbleFont : DrDraw.SmallFont;
				float Wide(string l) => even ? l.Length * hspace : DrDraw.Measure(l, font);
				float half = 24f;
				WithEnemy(en, () =>
				{
					float sc = EnemyScaleNow(out _, out Rectangle frame);
					if (frame.Width > 0)
					{
						// Turned sideways (the Eye of Cthulhu looks left), it's as wide as its frame is tall
						bool sideways = Math.Abs(Math.Sin(en.E.DrawRotation(time))) > 0.5;
						float across = sideways ? frame.Height : frame.Width;
						half = MathHelper.Clamp(across * sc / 2f, 16f, 110f);
					}
				});
				// (The box isn't open yet while they talk, so a bubble can reach across the middle of the screen)
				float room = at.X - half - 12f - 15f - 14f;
				// Narrow enough that a long line wraps instead of reaching across to the party
				float maxW = MathHelper.Clamp(room, 90f, 180f);
				(string plain, TextFx[] fx) = ParseBubble(en.Bubble);
				var lines = new List<string>();
				string line = "";
				foreach (string word in plain.Split(' '))
				{
					string tryLine = line.Length == 0 ? word : line + " " + word;
					if (Wide(tryLine) > maxW && line.Length > 0)
					{
						lines.Add(line);
						line = word;
					}
					else
						line = tryLine;
				}
				lines.Add(line);
				// obj_battleblcon_Draw: a balloon this big around the words, made of two overlapping boxes (so its corners are
				// notched by 5), its tail's tip by the enemy. On whole pixels, so everything stays sharp
				float w = (float)Math.Round(lines.Max(l => Wide(l))) + 10f, h = lines.Count * vspace + 5f;
				float tx = (float)Math.Round(at.X - half - 12f);
				float wx = tx - 15f - w;
				if (wx < 14f)
				{
					tx += 14f - wx;
					wx = 14f;
				}
				float wy = (float)Math.Round(Math.Clamp(at.Y + 5f - h / 2f, 14f, ScreenHeight - PanelHeight - h - 4f));
				float ty = (float)Math.Round(Math.Clamp(at.Y, wy + 4f, wy + h - 4f));
				float tailTall = h < 40f ? 0.5f : 1f;
				if (DeltaruneAssets.Sprite("spr_battleblcon_parts") == null || !DrDraw.Sprite("spr_battleblcon_parts", 4, tx, ty, Color.White * alpha, new Vector2(1f, tailTall)))
					for (int i = 0; i < 20; i++)
					{
						float tall = 10f * tailTall * (1f - i / 20f);
						DrDraw.Rect(tx - 16f + i, ty - tall, 1, tall * 2f, Color.White * alpha);
					}
				DrDraw.Rect(wx - 10f, wy - 5f, w + 11f, h + 1f, Color.White * alpha);
				DrDraw.Rect(wx - 5f, wy - 10f, w + 1f, h + 11f, Color.White * alpha);
				// The text, typed out so far, letter by letter with each letter's effect (shaking, waving...)
				int index = 0;
				float ly = wy;
				foreach (string l in lines)
				{
					for (int k = 0; k < l.Length && index + k < chars; k++)
					{
						Vector2 off = LetterOffset(index + k < fx.Length ? fx[index + k] : TextFx.None, index + k);
						DrDraw.Text(l[k].ToString(), wx + Wide(l.Substring(0, k)) + off.X, ly + off.Y, Color.Black * alpha, font);
					}
					index += l.Length + 1;
					if (index > chars)
						break;
					ly += vspace;
				}
			}
		}
	}
}
