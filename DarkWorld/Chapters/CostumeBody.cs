using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// The somebodies that a <see cref="Costume"/> puts an object or a creature's head on: four frames each (calm, calm, riled,
	/// riled), facing left. Drawn by tools/art/costume_bodies.py, which writes DarkWorld/Foes/Bodies.txt, a letter a pixel.
	/// </summary>
	public sealed class CostumeBody
	{
		public sealed class Frame
		{
			/// <summary>What's behind the object, and what's in front of it.</summary>
			public string[] Back, Front;
			/// <summary>Where the object's foot goes, at its middle.</summary>
			public int X, Y;
		}

		public readonly Frame[] Frames = new Frame[4];
		/// <summary>The object goes over the body and not between its hands.</summary>
		public bool OnTop { get; private init; }

		/// <summary>Has the object on the back; over the head when riled.</summary>
		public const string Porter = "Porter";
		/// <summary>Wears it for a hat.</summary>
		public const string Dandy = "Dandy";
		/// <summary>In a hooded cape, holding on to it.</summary>
		public const string Warden = "Warden";
		/// <summary>For a creature, no head of its own: a coat on long legs, and a cape without any.</summary>
		public const string Strider = "Strider", Drifter = "Drifter";
		/// <summary>What the first chapters call them.</summary>
		public const string Coat = Dandy, Squat = Porter, Cape = Warden;

		private static Dictionary<string, CostumeBody> all;
		internal static IReadOnlyDictionary<string, CostumeBody> All => all ??= Read(Encoding.ASCII.GetString(ModContent.GetFileBytes("MercyMode/DarkWorld/Foes/Bodies.txt")));

		private static Dictionary<string, CostumeBody> Read(string text)
		{
			var found = new Dictionary<string, CostumeBody>();
			string[] lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
			for (int i = 0; i < lines.Length;)
			{
				string[] head = lines[i++].Split(' ');
				var back = new List<string>();
				var front = new List<string>();
				for (; i < lines.Length && lines[i].Split(' ') is { Length: 2 } both; i++)
				{
					back.Add(both[0]);
					front.Add(both[1]);
				}
				if (!found.TryGetValue(head[0], out CostumeBody body))
					found[head[0]] = body = new CostumeBody { OnTop = head[0] is Dandy or Strider or Drifter };
				body.Frames[int.Parse(head[1])] = new Frame { Back = back.ToArray(), Front = front.ToArray(), X = int.Parse(head[2]), Y = int.Parse(head[3]) };
			}
			return found;
		}

		/// <summary>Coats, light to dark.</summary>
		internal static readonly (Color light, Color middle, Color dark)[] Coats =
		{
			(new(169, 120, 255), new(109, 53, 220), new(60, 26, 140)),
			(new(122, 176, 255), new(58, 110, 224), new(36, 72, 168)),
			(new(255, 136, 168), new(208, 72, 120), new(152, 40, 88)),
			(new(112, 224, 192), new(47, 159, 136), new(28, 108, 102)),
			(new(255, 180, 106), new(216, 112, 44), new(140, 60, 28)),
			(new(152, 164, 216), new(82, 92, 156), new(44, 50, 100)),
		};
		internal static readonly (Color light, Color dark)[] Scarves =
		{
			(new(242, 169, 34), new(164, 98, 63)), (new(255, 74, 94), new(176, 30, 60)), (Color.White, new(185, 180, 224)),
		};

		/// <summary>What a letter is in this coat; the scarf goes by the coat too, so that they never match.</summary>
		internal static Color Dye(char letter, int coat, int scarf, bool riled) => letter switch
		{
			'L' => Coats[coat].light, 'M' => Coats[coat].middle, 'D' => Coats[coat].dark,
			'A' => Scarves[scarf].light, 'a' => Scarves[scarf].dark,
			'B' => new Color(240, 232, 255), 'b' or 'S' => new Color(185, 180, 224), 'W' or 'T' => Color.White,
			'E' => riled ? new Color(255, 74, 94) : new Color(255, 226, 122),
			_ => Costume.Ink,
		};
	}
}
