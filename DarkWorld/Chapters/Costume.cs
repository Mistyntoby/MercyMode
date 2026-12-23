using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// Something of Terraria's, turned into a Darkner as it's first drawn: its own sprite (from the player's own game, so
	/// modded ones too) in fewer colours, with a dark line round it. An object becomes somebody's head: there's a body in a coat
	/// under it (<see cref="CostumeBody"/>), and eyes in the dark of it. For the many
	/// enemies nobody has drawn by hand.
	/// </summary>
	public sealed class Costume
	{
		private readonly int item, npc;
		private readonly CostumeBody body;
		private readonly int coat;
		private Texture2D sheet;

		private Costume(int item, int npc, CostumeBody body = null, int coat = 0) => (this.item, this.npc, this.body, this.coat) = (item, npc, body, coat);
		public static Costume OfItem(int type, CostumeBody body, int coat) => new(type, 0, body, coat);
		/// <summary>Not a Darkner, only an object out of the room, drawn the same way.</summary>
		public static Costume OfThing(int type) => new(type, 0);
		public static Costume OfNpc(int type) => new(0, type);

		private static readonly Color Ink = new(18, 10, 30);
		private const int Times = 3, MostColours = 6;

		public Texture2D Sheet => sheet ??= Make();

		private Texture2D Make()
		{
			Texture2D from;
			Rectangle frame;
			if (npc != 0)
			{
				Main.instance.LoadNPC(npc);
				from = TextureAssets.Npc[npc].Value;
				frame = new Rectangle(0, 0, from.Width, from.Height / Math.Max(1, Main.npcFrameCount[npc]));
			}
			else
			{
				Main.instance.LoadItem(item);
				from = TextureAssets.Item[item].Value;
				frame = Main.itemAnimations[item]?.GetFrame(from) ?? from.Bounds;
			}
			var px = new Color[frame.Width * frame.Height];
			from.GetData(0, frame, px, 0, px.Length);
			Color[] art = Dress(px, frame.Width, frame.Height, npc != 0, body, coat, out int w, out int h);
			var tex = new Texture2D(Main.graphics.GraphicsDevice, w, h);
			tex.SetData(art);
			return tex;
		}

		/// <summary>
		/// The four frames (calm, calm, riled, riled), three texture pixels to a drawn one. Terraria's art is two to one, and
		/// that's undone first. Pure arithmetic: the lab runs it too.
		/// </summary>
		internal static Color[] Dress(Color[] px, int w, int h, bool dark, CostumeBody body, int coat, out int outW, out int outH)
		{
			// One pixel for each two by two, and only the part with something in it
			int nw = Math.Max(1, w / 2), nh = Math.Max(1, h / 2);
			var art = new Color[nw, nh];
			int left = nw, right = -1, top = nh, bottom = -1;
			for (int y = 0; y < nh; y++)
				for (int x = 0; x < nw; x++)
				{
					Color c = px[y * 2 * w + x * 2];
					if (c.A < 128)
						continue;
					art[x, y] = new Color(c.R, c.G, c.B);
					(left, right, top, bottom) = (Math.Min(left, x), Math.Max(right, x), Math.Min(top, y), Math.Max(bottom, y));
				}
			if (right < 0)
				(left, right, top, bottom) = (0, 0, 0, 0);
			// Small things grow: a head has to be bigger than its eyes
			int grow = Math.Max(right - left, bottom - top) + 1 < (body == null ? 14 : 10) ? 2 : 1;
			int bw = (right - left + 1) * grow, bh = (bottom - top + 1) * grow;
			var thing = new Color[bw, bh];
			for (int y = 0; y < bh; y++)
				for (int x = 0; x < bw; x++)
					thing[x, y] = art[left + x / grow, top + y / grow];
			FewColours(thing, bw, bh, dark);

			const int bodyW = 19;
			int under = body == null ? 0 : Math.Max(body.Calm.Length, body.Riled.Length) - 3;
			int cw = Math.Max(bw, body == null ? 0 : bodyW + 4) + 8, ch = bh + under + 5;
			outW = cw * Times;
			outH = ch * 4 * Times;
			var sheet = new Color[outW * outH];
			for (int f = 0; f < 4; f++)
			{
				bool riled = f >= 2;
				int up = f % 2;
				var c = new Color[cw, ch];
				void Dot(int x, int y, Color col)
				{
					if (x >= 0 && y >= 0 && x < cw && y < ch)
						c[x, y] = col;
				}
				// The head bobs over the body; on its own it hops
				int ox = (cw - bw) / 2 - (riled && body != null ? 2 : 0), oy = ch - 2 - under - bh + (body == null ? -up : up);
				// Leaning at you when it's cross
				int Lean(int y) => riled && body == null ? -(bh - y) * 3 / Math.Max(12, bh) : 0;
				for (int y = 0; y < bh; y++)
					for (int x = 0; x < bw; x++)
						if (thing[x, y].A > 0)
							Dot(ox + x + Lean(y), oy + y, thing[x, y]);
				if (body != null)
				{
					// Eyes in the dark of it
					int mid = ox + bw / 2 - 2, ey = oy + Math.Max(0, bh / 2 - 2);
					for (int x = -4; x <= 4; x++)
						for (int y = 0; y < 5; y++)
							if (y is > 0 and < 4 || Math.Abs(x) < 4)
								Dot(mid + x, ey + y, Ink);
					Color eye = riled ? new Color(255, 74, 94) : new Color(255, 226, 122);
					foreach (int s in new[] { -1, 1 })
						for (int j = 0; j < 3; j++)
							Dot(mid + s * (riled ? 3 - j : 2), ey + 1 + j, eye);
					// And whoever is under it, hands in front
					string[] rows = riled ? body.Riled : body.Calm;
					var (light, middle, deep) = CostumeBody.Coats[coat % CostumeBody.Coats.Length];
					int bx = (cw - bodyW) / 2, by = ch - 2 - rows.Length;
					for (int y = 0; y < rows.Length; y++)
						for (int x = 0; x < bodyW; x++)
							if (rows[y][x] != '.')
								Dot(bx + x, by + y, rows[y][x] switch
								{
									'L' => light, 'M' => middle, 'D' => deep, 'A' => new Color(255, 210, 74), 'W' => Color.White, 'S' => new Color(185, 180, 224),
									'T' => new Color(48, 40, 92), _ => body.Shoes,
								});
				}
				// The line round it
				for (int y = 0; y < ch; y++)
					for (int x = 0; x < cw; x++)
					{
						bool On(int a, int b) => a >= 0 && b >= 0 && a < cw && b < ch && c[a, b].A > 0;
						Color col = c[x, y];
						if (col.A == 0 && (On(x - 1, y) || On(x + 1, y) || On(x, y - 1) || On(x, y + 1)))
							col = Ink;
						for (int i = 0; i < Times * Times; i++)
							sheet[((f * ch + y) * Times + i / Times) * outW + x * Times + i % Times] = col;
					}
			}
			return sheet;
		}

		/// <summary>Its most used colours, the rest going to the nearest of them; a little stronger than in the light.</summary>
		private static void FewColours(Color[,] art, int w, int h, bool dark)
		{
			var count = new Dictionary<Color, int>();
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
					if (art[x, y].A > 0)
						count[art[x, y]] = count.GetValueOrDefault(art[x, y]) + 1;
			static int Far(Color a, Color b) => (a.R - b.R) * (a.R - b.R) + (a.G - b.G) * (a.G - b.G) + (a.B - b.B) * (a.B - b.B);
			var keep = new List<Color>();
			while (keep.Count < MostColours && keep.Count < count.Count)
				// Used a lot, and unlike the ones already kept
				keep.Add(count.OrderByDescending(k => keep.Count == 0 ? k.Value : k.Value * (double)keep.Min(o => Far(o, k.Key))).ThenBy(k => k.Key.PackedValue).First().Key);
			for (int y = 0; y < h; y++)
				for (int x = 0; x < w; x++)
					if (art[x, y].A > 0)
					{
						Color c = keep.OrderBy(k => Far(k, art[x, y])).First();
						float grey = (c.R + c.G + c.B) / 3f;
						int Strong(int v) => (int)MathHelper.Clamp(grey + (v - grey) * 1.35f, 0f, 255f);
						c = new Color(Strong(c.R), Strong(c.G), Strong(c.B));
						// Someone changed by the dark: their shadows have gone violet
						if (dark && grey < 110f)
							c = Color.Lerp(c, new Color(112, 76, 200), 0.5f);
						art[x, y] = c;
					}
		}
	}
}
