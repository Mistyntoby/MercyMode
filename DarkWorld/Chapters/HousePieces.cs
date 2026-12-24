using System;
using System.Collections.Generic;
using System.Linq;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>What there is in The Empty House, each once to a map. The pictures: tools/art/house_things.py and house_more.py.</summary>
	public sealed partial class EmptyHouse
	{
		// The rooms: h for anywhere people live, k the kitchen, l a larder, s a shop, w the watch, d where one dresses,
		// D for a hall full of doors, n for small things that stand at the side of something. And on the walls the same.
		// A hall is about one thing, and that's a digit: 1 music, 2 going away, 3 sitting about, 4 being clever, 5 a child's room,
		// 6 sewing, 7 something growing, 8 making something.
		private const string themes = "12345678";
		private static readonly DeckPiece[] pieces =
		{
			// Wide, how much floor, tall; what it's like up there; where it goes
			new("Clock", 33, 12, 72, ObjectFamily.Clock, "h3"), new("Bed", 42, 34, 63, ObjectFamily.Bed, "h5"), new("Table", 50, 12, 48, ObjectFamily.Table, "h4"), new("Chest", 46, 12, 39, ObjectFamily.Storage, "hs5"),
			new("Bookcase", 42, 12, 60, ObjectFamily.Book, "h4"), new("Statue", 32, 12, 72, ObjectFamily.Statue, "hw4"), new("Dresser", 39, 12, 66, ObjectFamily.Picture, "dh6"), new("Stove", 45, 12, 75, ObjectFamily.Other, "k"),
			new("Boxes", 50, 12, 48, ObjectFamily.Storage, "hs5"), new("Door", 40, 10, 66, ObjectFamily.Door, "D"), new("Cupboard", 48, 12, 66, ObjectFamily.Storage, "kh"), new("Barrel", 33, 12, 39, ObjectFamily.Storage, "l"),
			new("Sofa", 66, 12, 42, ObjectFamily.Seat, "h3"), new("Coats", 36, 10, 66, ObjectFamily.Banner, "hd6"), new("Globe", 33, 12, 48, ObjectFamily.Picture, "hn2"), new("Candles", 26, 10, 54, ObjectFamily.Light, "hn"),
			new("Sink", 50, 12, 66, ObjectFamily.Water, "k", "* (Sunday's plates.)\n* (They're a good listener.)"),
			new("Toaster", 48, 12, 63, ObjectFamily.Machine, "k", "* (Toast. It's been up all night.)"),
			new("Icebox", 38, 12, 72, ObjectFamily.Machine, "kl", "* (It's humming.)\n* (It doesn't know the words.)"),
			new("TeaCart", 52, 12, 57, ObjectFamily.Table, "kh3", "* (The teapot's asleep.)\n* (Shh.)"),
			new("Crates", 46, 12, 66, ObjectFamily.Storage, "ls8", "* (Fish, it says.)\n* (Two of them are watching you.)"),
			new("Preserves", 50, 12, 60, ObjectFamily.Storage, "l", "* (Jam. Jam. Jam.)\n* (The one with the spring's not jam.)"),
			new("Sacks", 54, 12, 45, ObjectFamily.Storage, "l", "* (FLOUR. FLOUR. NOT FLOUR.)"),
			new("Cheese", 50, 12, 51, ObjectFamily.Table, "l", "* (A cheese with a front door.)\n* (There's nobody in.)"),
			new("Hams", 52, 12, 66, ObjectFamily.Other, "l", "* (Two hams and a boot.)\n* (The boot's not been cured.)"),
			new("Till", 52, 12, 60, ObjectFamily.Machine, "s", "* (It says NO.)\n* (It's a very firm till.)"),
			new("Scales", 40, 12, 63, ObjectFamily.Machine, "sk", "* (A feather against a pound.)\n* (The feather's winning.)"),
			new("Gumballs", 32, 12, 69, ObjectFamily.Light, "s", "* (One coin each.)\n* (One of them's looking at you.)"),
			new("Mannequin", 34, 12, 69, ObjectFamily.Banner, "sd6", "* (The coat's for sale.)\n* (So's the arm.)"),
			new("Bunk", 58, 12, 72, ObjectFamily.Bed, "w", "* (The top bunk's never been used.)\n* (Neither of them will say why.)"),
			new("Weapons", 48, 12, 72, ObjectFamily.Trap, "w", "* (Two pikes and a mop.)\n* (The mop's seen more action.)"),
			new("Desk", 62, 12, 54, ObjectFamily.Table, "w", "* (The watch's book.)\n* (Nothing. Nothing. Nothing. Spoon.)"),
			new("Dummy", 40, 12, 69, ObjectFamily.Statue, "w", "* (For practice.)\n* (It's had enough practice.)"),
			new("Fireplace", 62, 12, 66, ObjectFamily.Light, "h3", "* (The two dogs aren't speaking.)\n* (They're china. They could.)"),
			new("Gramophone", 48, 12, 72, ObjectFamily.Music, "hs1", "* (It only knows the one waltz.)\n* (It's sick of it, too.)"),
			new("Aquarium", 54, 12, 57, ObjectFamily.Water, "hs7", "* (A small fish with a big house.)\n* (You know how that goes.)"),
			new("Umbrellas", 28, 12, 60, ObjectFamily.Other, "hn2", "* (It's never rained in here.)\n* (They're ready.)"),
			new("Fern", 32, 12, 63, ObjectFamily.Plant, "h7", "* (It leans toward you.)\n* (Go on. Say something.)"),
			new("Suitcases", 50, 12, 60, ObjectFamily.Storage, "hs2", "* (All packed.)\n* (Somebody keeps unpacking them.)"),
			new("Screen", 64, 12, 69, ObjectFamily.Banner, "d", "* (\"Don't look,\" says somebody.)\n* (There's only a sock.)"),
			new("Horse", 50, 12, 57, ObjectFamily.Seat, "hs5", "* (It stopped rocking when you\ncame in.)"),
			new("Armchair", 48, 12, 57, ObjectFamily.Seat, "h3", "* (It's kept its arms to itself.)\n* (So far.)"),
			new("Bathtub", 56, 12, 51, ObjectFamily.Water, "d", "* (Somebody's in there!)\n* (It's a duck. It's still rude.)"),
			new("Birdcage", 32, 12, 75, ObjectFamily.Other, "hs1", "* (The door's open.)\n* (It likes it in there.)"),
			new("Telescope", 40, 12, 66, ObjectFamily.Machine, "hw2", "* (It's pointed at the ceiling.)\n* (Someone up there waves.)"),
			new("Vase", 30, 12, 63, ObjectFamily.Plant, "hn7", "* (It was dropped once.)\n* (It's prouder of the gold bits.)"),
			new("Bust", 32, 12, 69, ObjectFamily.Statue, "hn4", "* (OUR FOUNDER, it says.)\n* (It's a cat.)"),
			new("Loom", 58, 12, 66, ObjectFamily.Station, "hd6", "* (A scarf. It's for somebody\nwith a great deal of neck.)"),
			new("Anvil", 42, 12, 45, ObjectFamily.Station, "hw8", "* (There's a dent in it, the shape\nof a hat.)"),
			new("Furnace", 50, 12, 69, ObjectFamily.Station, "kh8", "* (It's all mouth.)\n* (It says the same about you.)"),
			new("Harp", 40, 12, 72, ObjectFamily.Music, "hs1", "* (It plays by itself.)\n* (Only when it IS by itself.)"),
			new("SmallDoor", 40, 10, 66, ObjectFamily.Door, "D"), new("BoardedDoor", 42, 10, 66, ObjectFamily.Door, "D"), new("HalfDoor", 40, 10, 69, ObjectFamily.Door, "D"),

			new("Picture", 30, 0, 35, ObjectFamily.Picture, "h"), new("Shelf", 54, 0, 36, ObjectFamily.Storage, "hk"), new("Window", 69, 0, 63, ObjectFamily.Other, "h"), new("Lantern", 18, 0, 93, ObjectFamily.Light, "h"),
			new("Landscape", 51, 0, 36, ObjectFamily.Picture, "hs"), new("Fish", 57, 0, 33, ObjectFamily.Water, "lh"), new("Calendar", 33, 0, 42, ObjectFamily.Clock, "kh"), new("Keys", 51, 0, 33, ObjectFamily.Door, "wh"),
			new("Mirror", 39, 0, 45, ObjectFamily.Picture, "dh"), new("Antlers", 57, 0, 45, ObjectFamily.Statue, "h"), new("Cuckoo", 36, 0, 60, ObjectFamily.Clock, "h"), new("Plates", 60, 0, 39, ObjectFamily.Table, "kh"),
			new("Notice", 51, 0, 42, ObjectFamily.Banner, "wh"), new("Sconce", 27, 0, 51, ObjectFamily.Light, "h"),
		};

		private static readonly HashSet<string> floats = new() { "Clock", "Globe", "Candles", "Vase", "Birdcage", "Horse", "Telescope", "Umbrellas", "Suitcases", "TeaCart", "Barrel", "Boxes", "Chest", "Table", "Scales", "Bookcase", "Dresser", "Cupboard", "Crates", "Desk", "Mannequin", "Gumballs" };

		/// <summary>The ones that are wider than their foot.</summary>
		private static readonly Dictionary<string, int> spans = new()
		{
			["Candles"] = 33, ["Sink"] = 57, ["Toaster"] = 54, ["TeaCart"] = 60, ["Preserves"] = 54, ["Sacks"] = 60, ["Hams"] = 57, ["Till"] = 57, ["Scales"] = 54, ["Mannequin"] = 39,
			["Weapons"] = 54, ["Desk"] = 66, ["Dummy"] = 48, ["Fireplace"] = 66, ["Gramophone"] = 54, ["Umbrellas"] = 36, ["Fern"] = 51, ["Screen"] = 69, ["Horse"] = 60, ["Bathtub"] = 66,
			["Birdcage"] = 42, ["Telescope"] = 57, ["Anvil"] = 54, ["Furnace"] = 54, ["Harp"] = 51, ["Statue"] = 36,
		};

		/// <summary>The far away ones, how wide they are.</summary>
		private static readonly int[] far = { 138, 144, 138, 96, 93, 255, 198, 198, 198, 198, 198, 198, 198, 198 };

		private static Deck House(DarkRecipe r, params (string art, string line)[] lines) =>
			new(r, "House", pieces.Select(p => p with { Span = spans.GetValueOrDefault(p.Art) }).Concat(far.Select((wide, i) => new DeckPiece("Far" + i, wide, 0, 264, ObjectFamily.Other, "~"))), lines) { Light = floats };

		/// <summary>Bedposts mark what's watched, and the way out; the little chairs and the mirror are what the puzzles are about.</summary>
		public override string[] Common => new[] { "House/Pillar", "House/Seat", "House/Glass" };
	}
}
