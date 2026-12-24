using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using MercyMode.Battle;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// Something of Terraria's, turned into a Darkner as it's first drawn: its own sprite (from the player's own game, so
	/// modded ones too) in fewer colours, in the hands, on the back or on the head of somebody (<see cref="CostumeBody"/>). A
	/// creature brings its own head. For the many enemies nobody has drawn by hand.
	/// </summary>
	public sealed class Costume
	{
		private readonly int item, npc;
		private readonly string body;
		/// <summary>Which of the <see cref="CostumeBody"/>s it's on; null for an object by itself.</summary>
		public string Body => body;
		private readonly bool headOnly;
		private readonly int coat;
		/// <summary>It has no face of its own (a slime): it gets two eyes.</summary>
		public bool Faceless { get; init; }
		/// <summary>All wings and legs, from the side (a hornet): only the front of it.</summary>
		public bool FrontOnly { get; init; }
		private Texture2D sheet;

		private Costume(int item, int npc, string body, bool headOnly = false, int coat = -1) => (this.item, this.npc, this.body, this.headOnly, this.coat) = (item, npc, body, headOnly, coat);
		/// <summary>An object, and which of the <see cref="CostumeBody"/>s has it. <paramref name="coat"/>: one of its Coats, or one that suits it.</summary>
		public static Costume OfItem(int type, string body, int coat = -1) => new(type, 0, body, false, coat);
		/// <summary>Not a Darkner, only an object out of the room, drawn the same way.</summary>
		public static Costume OfThing(int type) => new(type, 0, null);
		/// <summary>A creature. <paramref name="headOnly"/>: it's shaped like a person, and only its head is used; otherwise all of it is one.</summary>
		public static Costume OfNpc(int type, string body = CostumeBody.Strider, bool headOnly = true, int coat = -1) => new(0, type, body, headOnly, coat);

		internal Costume With(bool faceless, bool frontOnly) => new(item, npc, body, headOnly, coat) { Faceless = faceless, FrontOnly = frontOnly };

		internal static readonly Color Ink = new(18, 10, 30);
		private const int Times = 3, MostColours = 5;

		public Texture2D Sheet
		{
			get
			{
				if (DrDraw.Traced == null)
					return sheet ??= Make();
				DrDraw.Trace("sheet", "-");
				return null;
			}
		}

		private Texture2D Make()
		{
			Color[,] first, second;
			if (npc != 0)
			{
				Main.instance.LoadNPC(npc);
				Texture2D from = TextureAssets.Npc[npc].Value;
				int count = Math.Max(1, Main.npcFrameCount[npc]);
				// Slimes are grey and get their colour as they're drawn
				Color tint = ContentSamples.NpcsByNetId.TryGetValue(npc, out NPC sample) && sample.color.A > 0 ? sample.color : Color.White;
				Color[,] Read(int f) => Halve(Pixels(from, new Rectangle(0, f * (from.Height / count), from.Width, from.Height / count)), from.Width, from.Height / count, tint);
				first = Read(0);
				if (FrontOnly)
					first = Front(first);
				// Wings beat; a head is a head
				second = headOnly || FrontOnly || count < 2 ? first : Read(1);
			}
			else
			{
				Main.instance.LoadItem(item);
				Texture2D from = TextureAssets.Item[item].Value;
				Rectangle frame = Main.itemAnimations[item]?.GetFrame(from) ?? from.Bounds;
				first = second = Halve(Pixels(from, frame), frame.Width, frame.Height, Color.White);
			}
			Color[] art = body == null ? Thing(first, out int w, out int h) : Dress(first, second, CostumeBody.All[body], npc != 0, headOnly, item + npc, coat, out w, out h, Faceless);
			var tex = new Texture2D(Main.graphics.GraphicsDevice, w, h);
			tex.SetData(art);
			return tex;
		}

		private static Color[] Pixels(Texture2D from, Rectangle frame)
		{
			var px = new Color[frame.Width * frame.Height];
			from.GetData(0, frame, px, 0, px.Length);
			return px;
		}

		// Everything from here on is pure arithmetic: the lab runs it too

		/// <summary>Terraria's art is two pixels to a drawn one, and that's undone first; then only the part with something in it.</summary>
		internal static Color[,] Halve(Color[] px, int w, int h, Color tint)
		{
			var art = new Color[Math.Max(1, w / 2), Math.Max(1, h / 2)];
			for (int y = 0; y < h / 2; y++)
				for (int x = 0; x < w / 2; x++)
				{
					Color c = px[y * 2 * w + x * 2];
					if (c.A >= 128)
						art[x, y] = new Color(c.R * tint.R / 255, c.G * tint.G / 255, c.B * tint.B / 255);
				}
			return Trim(art, art.GetLength(1));
		}

		private static Color[,] Trim(Color[,] art, int upTo)
		{
			int left = int.MaxValue, right = -1, top = int.MaxValue, bottom = -1;
			for (int y = 0; y < Math.Min(upTo, art.GetLength(1)); y++)
				for (int x = 0; x < art.GetLength(0); x++)
					if (art[x, y].A > 0)
						(left, right, top, bottom) = (Math.Min(left, x), Math.Max(right, x), Math.Min(top, y), Math.Max(bottom, y));
			if (right < 0)
				return new Color[1, 1];
			var cut = new Color[right - left + 1, bottom - top + 1];
			for (int y = top; y <= bottom; y++)
				for (int x = left; x <= right; x++)
					cut[x - left, y - top] = art[x, y];
			return cut;
		}

		/// <summary>The front of something seen from the side: they all face left.</summary>
		private static Color[,] Front(Color[,] art)
		{
			int w = art.GetLength(0), h = art.GetLength(1);
			var cut = new Color[Math.Max(1, w * 6 / 10), h];
			for (int y = 0; y < h; y++)
				for (int x = 0; x < cut.GetLength(0); x++)
					cut[x, y] = art[x, y];
			return Trim(cut, Math.Max(1, h * 65 / 100));
		}

		/// <summary>Two eyes, close together, toward where it's going.</summary>
		private static void Look(Color[,] art, bool riled)
		{
			int w = art.GetLength(0), h = art.GetLength(1), x0 = Math.Max(1, w * 3 / 10 - 1), y0 = Math.Max(1, h * 45 / 100);
			for (int eye = 0; eye < 2; eye++)
				for (int y = 0; y < 3; y++)
					for (int x = 0; x < 2; x++)
					{
						int ax = x0 + eye * 3 + x, ay = y0 + y;
						// (Riled, they lose the corner between them)
						if (ax < w && ay < h && art[ax, ay].A > 0 && !(riled && y == 0 && x == 1 - eye))
							art[ax, ay] = x == 0 && y > 0 ? Ink : riled ? new Color(255, 74, 94) : Color.White;
					}
		}

		/// <summary>The head of something shaped like a person: down to where it's thinnest, somewhere under the top third.</summary>
		private static Color[,] Head(Color[,] art)
		{
			int w = art.GetLength(0), h = art.GetLength(1), neck = h - 1, least = int.MaxValue;
			for (int y = (int)(h * 0.36f); y <= (int)(h * 0.52f) && y < h; y++)
			{
				int wide = Enumerable.Range(0, w).Count(x => art[x, y].A > 0);
				if (wide > 0 && wide < least)
					(least, neck) = (wide, y);
			}
			return Trim(art, neck + 1);
		}

		/// <summary>Twice the size with the corners cut (EPX), so that it isn't twice as coarse.</summary>
		private static Color[,] Grow(Color[,] art)
		{
			int w = art.GetLength(0), h = art.GetLength(1);
			var big = new Color[w * 2, h * 2];
			Color At(int x, int y) => x < 0 || y < 0 || x >= w || y >= h ? default : art[x, y];
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
				{
					Color p = At(x, y), up = At(x, y - 1), right = At(x + 1, y), left = At(x - 1, y), down = At(x, y + 1);
					big[x * 2, y * 2] = left == up && left != down && up != right ? up : p;
					big[x * 2 + 1, y * 2] = up == right && up != left && right != down ? right : p;
					big[x * 2, y * 2 + 1] = down == left && down != right && left != up ? left : p;
					big[x * 2 + 1, y * 2 + 1] = right == down && right != up && down != left ? down : p;
				}
			return big;
		}

		/// <summary>No bigger than there's room for, and not too small to make out.</summary>
		private static Color[,] Fit(Color[,] art, Point most)
		{
			if (Math.Max(art.GetLength(0), art.GetLength(1)) <= 8)
				art = Grow(art);
			int w = art.GetLength(0), h = art.GetLength(1);
			float by = Math.Max(1f, Math.Max(w / (float)most.X, h / (float)most.Y));
			if (by == 1f)
				return art;
			var fit = new Color[Math.Max(1, (int)(w / by)), Math.Max(1, (int)(h / by))];
			for (int y = 0; y < fit.GetLength(1); y++)
				for (int x = 0; x < fit.GetLength(0); x++)
					fit[x, y] = art[Math.Min(w - 1, (int)((x + 0.5f) * by)), Math.Min(h - 1, (int)((y + 0.5f) * by))];
			return Trim(fit, fit.GetLength(1));
		}

		/// <summary>
		/// Four frames (calm, calm, riled, riled) of an object or a creature on a body, three texture pixels to a drawn one.
		/// </summary>
		internal static Color[] Dress(Color[,] first, Color[,] second, CostumeBody body, bool creature, bool headOnly, int type, int coat, out int outW, out int outH, bool faceless = false)
		{
			const int pad = 44;
			int bw = body.Frames[0].Front[0].Length, bh = body.Frames[0].Front.Length, cw = bw + pad * 2, ch = bh + pad;
			var frames = new Color[4][,];
			coat = coat < 0 ? -1 : coat % CostumeBody.Coats.Length;
			for (int f = 0; f < 4; f++)
			{
				bool riled = f >= 2;
				Color[,] art = f % 2 == 0 ? first : second;
				// (A walker on four legs is all head)
				if (headOnly && art.GetLength(1) > art.GetLength(0) * 1.1f)
					art = Head(art);
				art = Fit(FewColours(art, creature, riled), body.Most);
				if (faceless)
					Look(art, riled);
				if (coat < 0)
					coat = CoatFor(art, type);
				int scarf = (coat + 1) % CostumeBody.Scarves.Length;
				CostumeBody.Frame b = body.Frames[f];
				var c = frames[f] = new Color[cw, ch];
				void Wear(string[] rows)
				{
					for (int y = 0; y < bh; y++)
						for (int x = 0; x < bw; x++)
							if (rows[y][x] != '.')
								c[pad + x, pad + y] = CostumeBody.Dye(rows[y][x], coat, scarf, riled);
				}
				Wear(b.Back);
				if (body.OnTop)
					Wear(b.Front);
				int w = art.GetLength(0), h = art.GetLength(1), ox = pad + b.X - w / 2, oy = pad + b.Y - h + (creature ? 2 : 0);
				bool On(int x, int y) => x >= 0 && y >= 0 && x < w && y < h && art[x, y].A > 0;
				for (int y = -1; y <= h; y++)
					for (int x = -1; x <= w; x++)
						if (ox + x >= 0 && oy + y >= 0 && ox + x < cw && oy + y < ch)
						{
							if (On(x, y))
								c[ox + x, oy + y] = art[x, y];
							else if (On(x - 1, y) || On(x + 1, y) || On(x, y - 1) || On(x, y + 1))
								c[ox + x, oy + y] = Ink;
						}
				if (!body.OnTop)
					Wear(b.Front);
			}
			return Sheet4(frames, pad + bw / 2, out outW, out outH);
		}

		/// <summary>An object by itself, with a line round it. It hops a little.</summary>
		internal static Color[] Thing(Color[,] art, out int outW, out int outH)
		{
			art = Fit(FewColours(art, false, false), new Point(22, 26));
			int w = art.GetLength(0), h = art.GetLength(1);
			var frames = new Color[4][,];
			for (int f = 0; f < 4; f++)
			{
				var c = frames[f] = new Color[w + 2, h + 3];
				bool On(int x, int y) => x >= 0 && y >= 0 && x < w && y < h && art[x, y].A > 0;
				for (int y = -1; y <= h; y++)
					for (int x = -1; x <= w; x++)
						if (On(x, y))
							c[x + 1, y + 2 - f % 2] = art[x, y];
						else if (On(x - 1, y) || On(x + 1, y) || On(x, y - 1) || On(x, y + 1))
							c[x + 1, y + 2 - f % 2] = Ink;
			}
			return Sheet4(frames, w / 2 + 1, out outW, out outH);
		}

		/// <summary>Frames under each other, cut to what all four need, with <paramref name="middle"/> staying the middle.</summary>
		private static Color[] Sheet4(Color[][,] frames, int middle, out int outW, out int outH)
		{
			int w = frames[0].GetLength(0), h = frames[0].GetLength(1), reach = 1, top = h, bottom = 0;
			foreach (Color[,] c in frames)
				for (int y = 0; y < h; y++)
					for (int x = 0; x < w; x++)
						if (c[x, y].A > 0)
							(reach, top, bottom) = (Math.Max(reach, Math.Abs(x - middle) + 1), Math.Min(top, y), Math.Max(bottom, y));
			int cw = reach * 2, ch = Math.Max(1, bottom - top + 1);
			outW = cw * Times;
			outH = ch * 4 * Times;
			var sheet = new Color[outW * outH];
			for (int f = 0; f < 4; f++)
				for (int y = 0; y < ch; y++)
					for (int x = 0; x < cw; x++)
					{
						int fx = middle - reach + x;
						if (fx < 0 || fx >= w || frames[f][fx, top + y].A == 0)
							continue;
						for (int i = 0; i < Times * Times; i++)
							sheet[((f * ch + y) * Times + i / Times) * outW + x * Times + i % Times] = frames[f][fx, top + y];
					}
			return sheet;
		}

		private static int Far(Color a, Color b) => (a.R - b.R) * (a.R - b.R) + (a.G - b.G) * (a.G - b.G) + (a.B - b.B) * (a.B - b.B);

		/// <summary>One of the four coats least like what's worn with it, always the same one for the same thing.</summary>
		private static int CoatFor(Color[,] art, int type)
		{
			long r = 0, g = 0, b = 0, n = 0;
			foreach (Color c in art)
				if (c.A > 0)
					(r, g, b, n) = (r + c.R, g + c.G, b + c.B, n + 1);
			var mean = n == 0 ? Color.Gray : new Color((int)(r / n), (int)(g / n), (int)(b / n));
			return Enumerable.Range(0, CostumeBody.Coats.Length).OrderByDescending(k => Far(CostumeBody.Coats[k].middle, mean)).ThenBy(k => k).ElementAt(Math.Abs(type * 7 + type / 3) % 4);
		}

		/// <summary>
		/// Its most used colours, the rest going to the nearest of them; a little stronger than in the light. A creature's
		/// shadows go violet down here, and red when it's cross.
		/// </summary>
		private static Color[,] FewColours(Color[,] art, bool creature, bool riled)
		{
			var count = new Dictionary<Color, int>();
			foreach (Color c in art)
				if (c.A > 0)
					count[c] = count.GetValueOrDefault(c) + 1;
			var keep = new List<Color>();
			while (keep.Count < MostColours && keep.Count < count.Count)
				// Used a lot, and unlike the ones already kept
				keep.Add(count.OrderByDescending(k => keep.Count == 0 ? k.Value : k.Value * (double)keep.Min(o => Far(o, k.Key))).ThenBy(k => k.Key.PackedValue).First().Key);
			var now = new Dictionary<Color, Color>();
			foreach (Color from in count.Keys)
			{
				Color c = keep.OrderBy(k => Far(k, from)).First();
				float grey = (c.R + c.G + c.B) / 3f;
				int Strong(int v) => (int)MathHelper.Clamp((grey + (v - grey) * 1.4f) * (creature && grey >= 90f ? 1.12f : 1f), 0f, 255f);
				c = new Color(Strong(c.R), Strong(c.G), Strong(c.B));
				if (creature && grey < 90f)
					c = Color.Lerp(c, riled ? new Color(150, 40, 110) : new Color(90, 60, 190), grey < 55f ? 0.5f : 0.28f);
				now[from] = c;
			}
			var few = new Color[art.GetLength(0), art.GetLength(1)];
			for (int y = 0; y < art.GetLength(1); y++)
				for (int x = 0; x < art.GetLength(0); x++)
					if (art[x, y].A > 0)
						few[x, y] = now[art[x, y]];
			return few;
		}
	}
}
