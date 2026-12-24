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

		/// <summary>How big the thing can be, in drawn pixels.</summary>
		public Point Most { get; private init; }

		/// <summary>It's heavy: he wears it, with his head out of the top.</summary>
		public const string Porter = "Porter";
		/// <summary>It's wide: three of them have it on their heads.</summary>
		public const string Crew = "Crew";
		/// <summary>It's long: he stands it on its end and leans on it.</summary>
		public const string Bearer = "Bearer";
		/// <summary>It floats, and so does he.</summary>
		public const string Warden = "Warden";
		/// <summary>It's a house: somebody small lives under it.</summary>
		public const string Lodger = "Lodger";
		/// <summary>It's a hat.</summary>
		public const string Dandy = "Dandy";
		/// <summary>For a creature, no head of its own: a coat on two legs, and a cape without any.</summary>
		public const string Strider = "Strider", Drifter = "Drifter";
		/// <summary>And a big round coat for one that hops, a robe with sleeves too long for one with something to hide.</summary>
		public const string Bouncer = "Bouncer", Sleeves = "Sleeves";
		/// <summary>What the first chapters call them.</summary>
		public const string Coat = Dandy, Squat = Porter, Cape = Warden;

		private static Point Room(string body) => body switch
		{
			Porter => new(18, 15), Crew => new(21, 13), Bearer => new(12, 20), Warden => new(12, 16), Lodger => new(15, 16), Dandy => new(15, 14), _ => new(19, 16),
		};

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
					found[head[0]] = body = new CostumeBody { OnTop = head[0] is Dandy or Strider or Drifter or Bouncer or Sleeves, Most = Room(head[0]) };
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
			(new(242, 169, 34), new(164, 98, 63)), (new(255, 74, 94), new(176, 30, 60)), (new(255, 158, 196), new(192, 88, 140)),
		};

		/// <summary>What a letter is in this coat; the scarf goes by the coat too, so that they never match.</summary>
		internal static Color Dye(char letter, int coat, int scarf, bool riled) => letter switch
		{
			'L' => Coats[coat].light, 'M' => Coats[coat].middle, 'D' => Coats[coat].dark,
			'A' => Scarves[scarf].light, 'a' => Scarves[scarf].dark,
			'B' => new Color(240, 232, 255), 'b' or 'S' => new Color(185, 180, 224), 'W' or 'T' => Color.White,
			// (Where a head would be: the darkest of the coat, and always on its way to violet, never brown and never black)
			'H' => coat == 4 ? new Color(52, 30, 100) : Color.Lerp(Coats[coat].dark, new Color(38, 24, 92), 0.7f),
			'E' => riled ? new Color(255, 74, 94) : new Color(255, 226, 122),
			_ => Costume.Ink,
		};
	}
}
