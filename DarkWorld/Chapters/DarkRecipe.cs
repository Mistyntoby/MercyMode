using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>What sort of thing an object is, for what becomes of it in the dark.</summary>
	public enum ObjectFamily { Other, Seat, Table, Light, Clock, Storage, Bed, Door, Plant, Station, Book, Music, Picture, Statue, Machine, Water, Banner, Trap }

	public enum DarkBiome { Forest, Snow, Desert, Jungle, Ocean, Corruption, Crimson, Hallow, Mushroom, Dungeon, Temple, Underworld, Sky, Underground, Cavern }

	/// <summary>An object standing in the room: the item it is, by the name Terraria saves it under ("Chair", "SomeMod/OddChair").</summary>
	public sealed record RoomObject(string Item, ObjectFamily Family, int Count)
	{
		/// <summary>How far along the room it stands, 0 at its left end and 1 at its right (in the middle of them, if there are more).</summary>
		public float Along { get; init; } = 0.5f;
		public int Id => ItemID.Search.TryGetId(Item, out int id) ? id : 0;
		/// <summary>"Wooden Chair", or "" if its mod is gone.</summary>
		public string Label => Id > 0 ? Lang.GetItemNameValue(Id) : "";
	}

	/// <summary>
	/// Everything a Dark World is made from: the room's objects, what's in its chests, where in the world it is, and who lives
	/// around there. It's read once, as the knife lands, and saved with the room, so the same room always leads to the same
	/// place, whatever's been moved since.
	/// </summary>
	public sealed class DarkRecipe
	{
		public int Seed;
		public DarkBiome Biome;
		/// <summary>0 at the world's middle, 1 at its edges.</summary>
		public float FarOut;
		/// <summary>0 at the top of the world, 1 at the bottom.</summary>
		public float Depth;
		/// <summary>Open tiles in the room.</summary>
		public int Size = 100;
		public bool Night, Hardmode;
		/// <summary>Which fountain of this world it is, from 1. It's in the <see cref="Seed"/> already: no two are alike.</summary>
		public int Fountain;
		/// <summary>Which of the chapter's maps this is (<see cref="DarkChapter.Maps"/>).</summary>
		public string Map = "";
		/// <summary>What the last fountain in this same room made; "" if there wasn't one.</summary>
		public string LastChapter = "", LastMap = "";
		/// <summary>Chapters they've been to in this world, and how the last visit ended: "MercyMode/EmptyHouse=spared".</summary>
		public List<string> Been = new();
		public DarkThemeKind Theme;
		/// <summary>The most common first.</summary>
		public List<RoomObject> Objects = new();
		/// <summary>What the chests hold, the most valuable first (names, like the objects). It stays in them.</summary>
		public List<string> Loot = new();
		/// <summary>Enemies that live around there, by the names Terraria saves them under.</summary>
		public List<string> Locals = new();

		public int Count(ObjectFamily family) => Objects.Where(o => o.Family == family).Sum(o => o.Count);
		public bool Has(ObjectFamily family) => Count(family) > 0;
		public RoomObject First(ObjectFamily family) => Objects.FirstOrDefault(o => o.Family == family && o.Id > 0);
		public bool IsIn(params DarkBiome[] any) => any.Contains(Biome);
		public IEnumerable<int> LocalIds => Locals.Select(n => NPCID.Search.TryGetId(n, out int id) ? id : 0).Where(id => id != 0);

		/// <summary>How the last visit to a chapter ended ("spared", "beaten", "" for neither); null if it's their first.</summary>
		public string Ending(DarkChapter c) => Been.FirstOrDefault(b => b.StartsWith(c.FullName + "=", StringComparison.Ordinal))?[(c.FullName.Length + 1)..];

		/// <summary>What <see cref="DarkStory.Is"/> knows from the start.</summary>
		internal IEnumerable<string> Given(DarkChapter c)
		{
			yield return "map:" + Map;
			if (Ending(c) is not string e)
				yield break;
			yield return "been";
			if (e != "")
				yield return "last:" + e;
		}

		/// <summary>Random numbers that come out the same every time for this room; another salt, another row of them.</summary>
		public Dice Dice(string salt) => new(Seed, salt);

		// ---------------------------------------------------------------- reading

		public static DarkRecipe Read(Room room, Player p, Point at)
		{
			var r = new DarkRecipe
			{
				Seed = Chapters.Dice.Mix(Main.ActiveWorldFileData?.Seed ?? 0, at.X, at.Y),
				Biome = BiomeAt(p),
				FarOut = Math.Abs(at.X / (float)Main.maxTilesX * 2f - 1f),
				Depth = at.Y / (float)Main.maxTilesY,
				Night = !Main.dayTime,
				Hardmode = Main.hardMode,
			};
			if (room != null)
			{
				r.Size = room.Count;
				r.Theme = DarkThemes.Read(room).Kind;
				ReadObjects(r, room);
			}
			r.Locals = Neighbours(r.Biome);
			r.After(room, at);
			return r;
		}

		/// <summary>What there has been before this fountain, in this room and anywhere: it makes the room another place.</summary>
		internal void After(Room room, Point at)
		{
			Fountain = DarkHistory.All.Count + 1;
			Seed = Chapters.Dice.Mix(Seed, Fountain, 5);
			DarkVisit last = DarkHistory.LastIn(room, at);
			(LastChapter, LastMap) = (last?.Chapter ?? "", last?.Map ?? "");
			Been = DarkHistory.All.Where(v => v.Chapter != "").GroupBy(v => v.Chapter).Select(g => $"{g.Key}={g.Last().Ending}").ToList();
		}

		private static void ReadObjects(DarkRecipe r, Room room)
		{
			var seen = new HashSet<Point>();
			var found = new Dictionary<int, (ObjectFamily family, int count, float along)>();
			var loot = new HashSet<int>();
			foreach (Point p in DarkThemes.WithWalls(room))
			{
				Tile t = Main.tile[p.X, p.Y];
				if (!t.HasTile || !Main.tileFrameImportant[t.TileType])
					continue;
				Point16 corner = TileObjectData.TopLeft(p.X, p.Y);
				Point at = corner == Point16.NegativeOne ? p : new Point(corner.X, corner.Y);
				if (!seen.Add(at))
					continue;
				int item = TileLoader.GetItemDropFromTypeAndStyle(t.TileType, Math.Max(0, TileObjectData.GetTileStyle(t)));
				if (item > 0)
				{
					found.TryGetValue(item, out var was);
					found[item] = (FamilyOf(t.TileType, item), was.count + 1, was.along + (at.X - room.Bounds.Left) / (float)Math.Max(1, room.Bounds.Width));
				}
				if (Main.tileContainer[t.TileType] && Chest.FindChest(at.X, at.Y) is >= 0 and int c)
					foreach (Item i in Main.chest[c].item)
						if (i != null && !i.IsAir)
							loot.Add(i.type);
			}
			r.Objects = found.Select(f => new RoomObject(ItemID.Search.GetName(f.Key), f.Value.family, f.Value.count) { Along = Math.Clamp(f.Value.along / f.Value.count, 0f, 1f) })
				.OrderByDescending(o => o.Count).ThenBy(o => o.Item, StringComparer.Ordinal).Take(24).ToList();
			r.Loot = loot.OrderByDescending(i => ContentSamples.ItemsByType[i].value).ThenBy(i => i).Take(8).Select(ItemID.Search.GetName).ToList();
		}

		private static DarkBiome BiomeAt(Player p) =>
			p.ZoneDungeon ? DarkBiome.Dungeon
			: p.ZoneLihzhardTemple ? DarkBiome.Temple
			: p.ZoneUnderworldHeight ? DarkBiome.Underworld
			: p.ZoneSkyHeight ? DarkBiome.Sky
			: p.ZoneGlowshroom ? DarkBiome.Mushroom
			: p.ZoneCorrupt ? DarkBiome.Corruption
			: p.ZoneCrimson ? DarkBiome.Crimson
			: p.ZoneHallow ? DarkBiome.Hallow
			: p.ZoneJungle ? DarkBiome.Jungle
			: p.ZoneSnow ? DarkBiome.Snow
			: p.ZoneBeach ? DarkBiome.Ocean
			: p.ZoneDesert || p.ZoneUndergroundDesert ? DarkBiome.Desert
			: p.ZoneRockLayerHeight ? DarkBiome.Cavern
			: p.ZoneDirtLayerHeight ? DarkBiome.Underground
			: DarkBiome.Forest;

		/// <summary>What an object is: by its tile, or what a modded one counts as.</summary>
		private static ObjectFamily FamilyOf(int type, int item)
		{
			ObjectFamily f = Vanilla(type);
			if (f != ObjectFamily.Other || type < TileID.Count)
				return f;
			if (Main.tileContainer[type])
				return ObjectFamily.Storage;
			return (TileLoader.GetTile(type)?.AdjTiles ?? Array.Empty<int>()).Select(Vanilla).FirstOrDefault(v => v != ObjectFamily.Other);
		}

		private static ObjectFamily Vanilla(int type) => type switch
		{
			TileID.Chairs or TileID.Benches or TileID.Toilets or TileID.Thrones or TileID.PicnicTable => ObjectFamily.Seat,
			TileID.Tables or TileID.Tables2 => ObjectFamily.Table,
			TileID.Torches or TileID.Candles or TileID.Chandeliers or TileID.HangingLanterns or TileID.Lamps or TileID.Candelabras
				or TileID.PlatinumCandelabra or TileID.PlatinumCandle or TileID.Lampposts or TileID.Campfire or TileID.Fireplace
				or TileID.LavaLamp or TileID.PlasmaLamp or TileID.DiscoBall or TileID.ChineseLanterns or TileID.Jackolanterns => ObjectFamily.Light,
			TileID.GrandfatherClocks => ObjectFamily.Clock,
			TileID.Containers or TileID.Containers2 or TileID.FakeContainers or TileID.FakeContainers2 or TileID.Dressers
				or TileID.PiggyBank or TileID.Safes or TileID.DefendersForge => ObjectFamily.Storage,
			TileID.Beds or TileID.Bathtubs => ObjectFamily.Bed,
			TileID.ClosedDoor or TileID.OpenDoor or TileID.TallGateClosed or TileID.TallGateOpen => ObjectFamily.Door,
			TileID.ClayPot or TileID.PotsSuspended or TileID.PottedPlants1 or TileID.PottedPlants2 or TileID.Sunflower
				or TileID.ImmatureHerbs or TileID.MatureHerbs or TileID.BloomingHerbs => ObjectFamily.Plant,
			TileID.WorkBenches or TileID.Anvils or TileID.MythrilAnvil or TileID.Furnaces or TileID.Hellforge or TileID.AdamantiteForge
				or TileID.Loom or TileID.Sawmill or TileID.TinkerersWorkbench or TileID.HeavyWorkBench or TileID.Kegs or TileID.CookingPots
				or TileID.Bottles or TileID.AlchemyTable or TileID.DyeVat => ObjectFamily.Station,
			TileID.Books or TileID.Bookcases => ObjectFamily.Book,
			TileID.Pianos or TileID.MusicBoxes => ObjectFamily.Music,
			TileID.Painting2X3 or TileID.Painting3X2 or TileID.Painting3X3 or TileID.Painting4X3 or TileID.Painting6X4 => ObjectFamily.Picture,
			TileID.Statues or TileID.AlphabetStatues or TileID.MushroomStatue or TileID.Mannequin or TileID.Womannequin => ObjectFamily.Statue,
			TileID.LogicGate or TileID.LogicSensor or TileID.LogicGateLamp or TileID.Timers or TileID.Teleporter or TileID.Lever
				or TileID.Switches or TileID.AnnouncementBox or TileID.PixelBox => ObjectFamily.Machine,
			TileID.Sinks or TileID.WaterFountain => ObjectFamily.Water,
			TileID.Banners => ObjectFamily.Banner,
			TileID.Traps or TileID.PressurePlates or TileID.WeightedPressurePlate => ObjectFamily.Trap,
			_ => ObjectFamily.Other,
		};

		/// <summary>
		/// Who can turn up in a biome, from the Bestiary (so modded enemies too): ordinary enemies, none far beyond this point in
		/// the game.
		/// </summary>
		public static List<string> Neighbours(DarkBiome biome)
		{
			var tags = Tags(biome);
			int tough = NPC.downedPlantBoss ? 4000 : Main.hardMode ? 1200 : 260;
			var found = new List<string>();
			if (Main.BestiaryDB == null)
				return found;
			foreach (BestiaryEntry e in Main.BestiaryDB.Entries)
			{
				if (!e.Info.Any(tags.Contains) || e.Info.OfType<NPCNetIdBestiaryInfoElement>().FirstOrDefault() is not { } id)
					continue;
				if (id.NetId <= 0 || !ContentSamples.NpcsByNetId.TryGetValue(id.NetId, out NPC n) || n.boss || n.friendly || n.townNPC || n.CountsAsACritter
					|| n.lifeMax <= 5 || n.lifeMax > tough || n.damage <= 0 || n.dontTakeDamage)
					continue;
				found.Add(NPCID.Search.GetName(n.type));
			}
			return found.Distinct().OrderBy(n => n, StringComparer.Ordinal).ToList();
		}

		private static HashSet<IBestiaryInfoElement> Tags(DarkBiome biome) => biome switch
		{
			DarkBiome.Snow => new() { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow, BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundSnow },
			DarkBiome.Desert => new() { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Desert, BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundDesert },
			DarkBiome.Jungle => new() { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Jungle, BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundJungle },
			DarkBiome.Ocean => new() { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Ocean },
			DarkBiome.Corruption => new() { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheCorruption, BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundCorruption },
			DarkBiome.Crimson => new() { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheCrimson, BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundCrimson },
			DarkBiome.Hallow => new() { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheHallow, BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundHallow },
			DarkBiome.Mushroom => new() { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.SurfaceMushroom, BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundMushroom },
			DarkBiome.Dungeon => new() { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheDungeon },
			DarkBiome.Temple => new() { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheTemple },
			DarkBiome.Underworld => new() { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld },
			DarkBiome.Sky => new() { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky },
			DarkBiome.Underground => new() { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Underground },
			DarkBiome.Cavern => new() { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns },
			_ => new() { BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface },
		};

		/// <summary>A made-up room, for trying chapters out: some furniture, somewhere in the world, the same for each seed.</summary>
		public static DarkRecipe Sample(int seed)
		{
			var dice = new Dice(seed, "sample");
			var r = new DarkRecipe
			{
				Seed = seed, Biome = dice.Pick(Enum.GetValues<DarkBiome>()), FarOut = dice.Float(), Depth = dice.Float(), Size = dice.Between(40, 700),
				Night = dice.Chance(0.5f), Hardmode = Main.hardMode,
			};
			(int, ObjectFamily)[] shop =
			{
				(ItemID.WoodenChair, ObjectFamily.Seat), (ItemID.WoodenTable, ObjectFamily.Table), (ItemID.Torch, ObjectFamily.Light), (ItemID.GrandfatherClock, ObjectFamily.Clock),
				(ItemID.Chest, ObjectFamily.Storage), (ItemID.Bed, ObjectFamily.Bed), (ItemID.WoodenDoor, ObjectFamily.Door), (ItemID.ClayPot, ObjectFamily.Plant),
				(ItemID.IronAnvil, ObjectFamily.Station), (ItemID.WorkBench, ObjectFamily.Station), (ItemID.Bookcase, ObjectFamily.Book), (ItemID.Piano, ObjectFamily.Music),
				(ItemID.AngelStatue, ObjectFamily.Statue), (ItemID.Switch, ObjectFamily.Machine), (ItemID.MetalSink, ObjectFamily.Water), (ItemID.RedBanner, ObjectFamily.Banner),
				(ItemID.DartTrap, ObjectFamily.Trap), (ItemID.Keg, ObjectFamily.Station), (ItemID.TheEyeSeestheEnd, ObjectFamily.Picture),
			};
			// (An empty room is a room too)
			foreach ((int item, ObjectFamily family) in dice.Shuffle(shop).Take(dice.Between(0, 10)))
				r.Objects.Add(new RoomObject(ItemID.Search.GetName(item), family, dice.Between(1, 5)) { Along = dice.Float() });
			int[] things = { ItemID.LifeCrystal, ItemID.HermesBoots, ItemID.GoldBar, ItemID.Rope, ItemID.MagicMirror, ItemID.Bomb };
			r.Loot = dice.Shuffle(things).Take(dice.Between(0, 4)).Select(ItemID.Search.GetName).ToList();
			r.Locals = Neighbours(r.Biome);
			return r;
		}

		// ---------------------------------------------------------------- saving

		public TagCompound Save() => new()
		{
			["seed"] = Seed, ["biome"] = Biome.ToString(), ["farOut"] = FarOut, ["depth"] = Depth, ["size"] = Size, ["night"] = Night, ["hard"] = Hardmode,
			["fountain"] = Fountain, ["map"] = Map, ["lastChapter"] = LastChapter, ["lastMap"] = LastMap, ["been"] = Been,
			["theme"] = Theme.ToString(), ["loot"] = Loot, ["locals"] = Locals,
			["objects"] = Objects.Select(o => o.Item).ToList(), ["families"] = Objects.Select(o => o.Family.ToString()).ToList(), ["counts"] = Objects.Select(o => o.Count).ToList(), ["along"] = Objects.Select(o => o.Along).ToList(),
		};

		public static DarkRecipe Load(TagCompound t)
		{
			Enum.TryParse(t.GetString("biome"), out DarkBiome biome);
			Enum.TryParse(t.GetString("theme"), out DarkThemeKind theme);
			var items = t.GetList<string>("objects");
			var families = t.GetList<string>("families");
			var counts = t.GetList<int>("counts");
			// (None in a room saved before there were any)
			var along = t.GetList<float>("along");
			return new DarkRecipe
			{
				Seed = t.GetInt("seed"), Biome = biome, FarOut = t.GetFloat("farOut"), Depth = t.GetFloat("depth"), Size = t.GetInt("size"),
				Night = t.GetBool("night"), Hardmode = t.GetBool("hard"), Theme = theme,
				Fountain = t.GetInt("fountain"), Map = t.GetString("map"), LastChapter = t.GetString("lastChapter"), LastMap = t.GetString("lastMap"), Been = t.GetList<string>("been").ToList(),
				Loot = t.GetList<string>("loot").ToList(), Locals = t.GetList<string>("locals").ToList(),
				Objects = items.Select((o, i) => new RoomObject(o, Enum.TryParse(families[i], out ObjectFamily f) ? f : ObjectFamily.Other, counts[i]) { Along = i < along.Count ? along[i] : 0.5f }).ToList(),
			};
		}
	}

	/// <summary>
	/// Random numbers that are the same on every computer and every visit (.NET's own string hashes aren't): xorshift, seeded
	/// from the room and a word.
	/// </summary>
	public sealed class Dice
	{
		private uint state;

		public Dice(int seed, string salt)
		{
			uint h = 2166136261;
			foreach (char c in salt)
				h = (h ^ c) * 16777619;
			state = (uint)Mix(seed, (int)h, 77) | 1u;
			for (int i = 0; i < 8; i++)
				Roll();
		}

		public static int Mix(int a, int b, int c)
		{
			unchecked
			{
				uint h = (uint)a * 73856093u ^ (uint)b * 19349663u ^ (uint)c * 83492791u;
				h ^= h >> 13;
				h *= 1274126177u;
				return (int)(h ^ h >> 16);
			}
		}

		private uint Roll()
		{
			state ^= state << 13;
			state ^= state >> 17;
			return state ^= state << 5;
		}

		/// <summary>From 0 up to, not including.</summary>
		public int Next(int below) => below <= 1 ? 0 : (int)(Roll() % (uint)below);
		/// <summary>Both ends included.</summary>
		public int Between(int low, int high) => low + Next(high - low + 1);
		public float Float() => Roll() / (float)uint.MaxValue;
		public bool Chance(float part) => Float() < part;
		public T Pick<T>(IReadOnlyList<T> from) => from[Next(from.Count)];

		public List<T> Shuffle<T>(IEnumerable<T> from)
		{
			var list = from.ToList();
			for (int i = list.Count - 1; i > 0; i--)
			{
				int j = Next(i + 1);
				(list[i], list[j]) = (list[j], list[i]);
			}
			return list;
		}
	}
}
