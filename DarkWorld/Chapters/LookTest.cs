using System;
using Microsoft.Xna.Framework;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>
	/// One small room three ways, for picking how the Dark Worlds are drawn (tools/art/look_test.py): A in map pixels, B in the
	/// player's, C is B with something far behind it, light that breathes and a clock that won't stay down. Goes away once that's decided.
	/// </summary>
	public static class LookTest
	{
		/// <summary>(Where their pixels lie on the room's own)</summary>
		public static readonly Vector2 Spot = new(210.643f, 199.714f);

		public static ChapterMap Room(string which, bool riled)
		{
			bool dream = which == "C";
			string art = which == "A" ? "A" : "B";
			var skin = new FlatSkin("MercyMode/DarkWorld/Tiles/House", new Color(122, 114, 171), new Color(100, 92, 150), new Color(76, 68, 121))
			{
				Grain = which == "A" ? 1f : 1.5f, Wander = 3f, Breathes = dream, Dream = dream ? (new Color(76, 68, 121), new Color(43, 38, 74)) : null
			};
			var p = new FloorPlan(21, 12).Fill(5, 7, 15, 10).Fill(9, 11, 10, 11, '1').Put(12, 7, 'A').Put(14, 9, 'C').Put(10, 9, 'P');
			var m = new ChapterMap("look" + which, skin, p.Rows) { LightSize = 0.42f, LightTint = new Color(206, 186, 255) };
			m.Way('1', "look" + which);
			RoomPiece Big(string name, int w = 0, int deep = 0, float floats = 0f, float far = 0f) => new($"Look/{art}/{name}", w, deep) { Single = true, Floats = floats, Far = far };
			if (dream)
				m.Behind(Big("Far", far: 0.12f), 210f, 262.5f);
			m.Stand(Big("Bookcase", 39, 12), 121.5f, 154.5f, true, "", "");
			m.Stand(Big("Clock", 30, 12, dream ? 1.5f : 0f), 162f, dream ? 144f : 153f, true, "", "");
			m.Stand(Big("Bed", 39, 34), 204f, 172.5f, true, "", "");
			m.Stand(Big("Bench", 54, 12), 132f, 208.5f, true, "", "");
			m.Hang(Big("Rug"), 210f, 214.5f);
			m.Hang(Big("Window"), 202.5f, 91.5f);
			m.Hang(Big("Shelf"), 262.5f, 87f);
			m.Hang(Big("Picture"), 124.5f, 78f);
			m.Hang(Big("Lantern"), 313.5f, 99f);
			int n = 0;
			foreach ((float x, float y) in new[] { (378f, 160.5f), (358.5f, 186f), (28.5f, 171f), (64.5f, 202.5f), (385.5f, 220.5f) })
				m.Behind(Big((n % 3 == 1 ? "Spark" : "Star") + n++ % 3), x, y);
			// The moon through the window, on the floor beside the bed, and what the lantern does
			m.Pools.Add((x, y) =>
			{
				float down = y - 160f, across = x - 243f + down * 0.55f + (float)Math.Sin(y * 0.4f) * 0.8f;
				return down is < 0f or > 34f || Math.Abs(across) is > 21f or < 1.6f || Math.Abs(down - 16f) < 1.2f ? 0f : 0.34f;
			});
			m.Pools.Add((x, y) =>
			{
				float d = (float)Math.Sqrt(Math.Pow((x - 310f) / 40f, 2) + Math.Pow((y - 172f) / 16f, 2)) + 0.03f * (float)Math.Sin(x * 0.37f + y * 0.2f);
				return d < 0.62f ? 0.26f : d < 1f ? 0.13f : 0f;
			});
			// (Where the clock would stand)
			if (dream)
				m.Pools.Add((x, y) => Math.Pow((x - 162f) / 15f, 2) + Math.Pow((y - 152f) / 4f, 2) < 1 ? -0.5f : 0f);
			DarkCast Who(string name, string sheet) => new() { Key = name, Riled = riled, Kind = new() { Key = name, Name = name, Sprite = $"MercyMode/DarkWorld/Tiles/Look/{art}/{sheet}" }, Scenes = Array.Empty<DarkScene>() };
			m.Put('A', Who("Settley", "Chair"));
			m.Put('C', Who("Clasp", "Mimic"));
			return m;
		}
	}
}
