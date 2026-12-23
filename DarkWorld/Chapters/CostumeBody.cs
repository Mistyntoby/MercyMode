using Microsoft.Xna.Framework;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// Who an object turns into: it's the head, and one of these is under it, calm and then riled, facing left.
	/// L, M and D are the coat (light to dark), A the collar or scarf, W and S gloves, T trousers, B shoes.
	/// </summary>
	public sealed class CostumeBody
	{
		public readonly string[] Calm, Riled;
		public readonly Color Shoes;

		private CostumeBody(Color shoes, string[] calm, string[] riled) => (Shoes, Calm, Riled) = (shoes, calm, riled);

		/// <summary>Coats, light to dark.</summary>
		internal static readonly (Color light, Color middle, Color dark)[] Coats =
		{
			(new(168, 132, 255), new(122, 75, 224), new(90, 44, 192)),
			(new(122, 176, 255), new(58, 110, 224), new(40, 72, 168)),
			(new(255, 136, 168), new(208, 72, 120), new(152, 40, 88)),
			(new(112, 224, 192), new(47, 159, 136), new(28, 108, 102)),
		};

		/// <summary>Stands there with a scarf and a hand on the hip.</summary>
		public static readonly CostumeBody Coat = new(new Color(240, 232, 255),
			new[]
			{
				"........AAA........",
				"......AAAAAAAA.....",
				".....LMMMMMDDAAA...",
				"....LMMMMMMMDD.AAA.",
				"...LMMMMMMMMMDD..A.",
				"..LMMDMMMMMDMMD....",
				"..MMD.MMMMMDDMMD...",
				".MMD..MMMMMD.DMMD..",
				".WW...LMMMMD..MMD..",
				"WWWS..LMMMMD.WMD...",
				".WS...LMMMMDDWW....",
				"......LMMMMMD......",
				".....LMMDDMMMD.....",
				".....LMM..DMMD.....",
				".....TT....TTD.....",
				".....TT.....TT.....",
				".....TT.....TT.....",
				"....BBB....BBB.....",
				"...BBBB...BBBB.....",
			},
			new[]
			{
				"WW......AAA........",
				"WWW...AAAAAAAA.....",
				".MM..LMMMMMDDAAAAA.",
				".LMMMMMMMMMMDD...AA",
				"..LMMMMMMMMMMDD....",
				"....DDMMMMMDMMMD...",
				"......MMMMMD.DMMD..",
				"......MMMMMD..DMMD.",
				"......LMMMMD...MMWW",
				"......LMMMMD...WWWS",
				"......LMMMMDD...WS.",
				".....LMMMMMMD......",
				"....LMMMDDMMMD.....",
				"...LMMMD..DMMMD....",
				"...TTT......TTD....",
				"..TTT........TT....",
				"..TT.........TTT...",
				".BBB..........BBB..",
				"BBBB.........BBBB..",
			});

		/// <summary>No legs, only a cape in a draught.</summary>
		public static readonly CostumeBody Cape = new(new Color(240, 232, 255),
			new[]
			{
				".......AAA.........",
				".....AAAAAAA.......",
				"....LMMMMMDDD......",
				"...LMMMMMMMDDD.....",
				"...LMMMMMMMMDD.....",
				"..LMMMMMMMMMDDD....",
				"..LMMMMMMMMMMDD....",
				"WWLMMMDMMMMMMDDD...",
				"WWWSMDDMMMMMMMDD...",
				".WSLMMDDMMMMMMDDD..",
				"...LMMMDMMMMMMMDDD.",
				"...LMMMDDMMMMMMMDDD",
				"....LMMMDDMMMMMDDD.",
				"....LMMMMDDMMDDD...",
				".....LMMMMDDDD.....",
				"......LMMDD........",
				".......LMD.........",
			},
			new[]
			{
				"WW.....AAA.....WW..",
				"WWW..AAAAAAA..WWWS.",
				".MMMLMMMMMDDDMMDS..",
				"..LMMMMMMMMMMMDD...",
				"...LMMMMMMMMMDDD...",
				"....LMMMMMMMMDDDD..",
				"....LMMMMMMMMMMDDD.",
				"...LMMMDMMMMMMMMDDD",
				"...LMMDDMMMMMMMMMDD",
				"...LMMMDDMMMMMMDDD.",
				"...LMMMDDMMMMMDDDDD",
				"....LMMMDDMMMMMDDD.",
				".....LMMMDDMMDDD...",
				"......LMMMDDDDD....",
				".......LMMDD..D....",
				".........LMD.......",
				"...................",
			});

		/// <summary>Low and wide, big fists.</summary>
		public static readonly CostumeBody Squat = new(new Color(224, 160, 64),
			new[]
			{
				"...................",
				"......AAAAAAA......",
				"....LMMMMMMMDDD....",
				"...LMMMMMMMMMDDD...",
				"..MMDMMMMMMMMDMMD..",
				".MMD.MMMMMMMMD.MMD.",
				".MMD.LMMMMMMMD..MM.",
				".WWW.LMMMMMMMD.WWW.",
				"WWWWSLMMMMMMMDWWWWS",
				"WWWSTTTMMMMTTTDWWS.",
				"..TTTTTT..TTTTTT...",
				"..TTT........TTT...",
				".BBBB........BBBB..",
				"BBBBB.......BBBBB..",
			},
			new[]
			{
				".WW.............WW.",
				"WWWWS..AAAAAAA.WWWS",
				"WWWS.LMMMMMMMDDWWWS",
				".MMDLMMMMMMMMMDDMM.",
				"..MMMMMMMMMMMMMMD..",
				"....DMMMMMMMMDD....",
				".....LMMMMMMMD.....",
				".....LMMMMMMMD.....",
				"....LMMMMMMMMMD....",
				"...TTTTMMMMTTTTD...",
				"..TTTT......TTTT...",
				".TTT..........TTT..",
				"BBBB..........BBBB.",
				"BBBBB........BBBBB.",
			});
	}
}
