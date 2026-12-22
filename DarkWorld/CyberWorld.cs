using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.Deltarune;
using Terraria;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// Chapter 2's Cyber World, read from the player's own Deltarune while the game loads. Nothing of it ships with the mod:
	/// this only names the rooms and says how they join up. Without Deltarune it's <see cref="TextMap.Original"/>.
	/// </summary>
	public static class CyberWorld
	{
		public const int Chapter = 2;

		/// <summary>The rooms, once they're read; null until then, or if they couldn't be.</summary>
		public static DarkPlace Place { get; private set; }
		/// <summary>Why there's no Cyber World (for /drassets).</summary>
		public static string Status { get; private set; } = "not read yet";

		private const string Save = "room_dw_cyber_savepoint", Maze = "room_dw_cyber_battle_maze_1", Bullets = "room_dw_cyber_music_bullet",
			Tasque = "room_dw_cyber_tasque_battle", Before = "room_dw_mansion_prefountain", Fountain = "fountain";

		/// <summary>Walls, and everything that descends from them.</summary>
		private static readonly HashSet<string> solid = new() { "obj_solidblock", "obj_interactablesolid" };

		private static readonly DarkTrack Cyber = new("cyber.ogg"), Wind = new("wind_highplace.ogg"), Holy = new("THE_HOLY.ogg", 0.8f, 0.9f);

		private static readonly RoomPlan[] plans = Plans();
		private static string musicFolder;

		/// <summary>A track in the player's install, or null.</summary>
		public static string MusicPath(string file)
		{
			if (musicFolder == null)
				return null;
			string path = Path.Combine(musicFolder, file);
			return File.Exists(path) ? path : null;
		}

		/// <summary>
		/// The savepoint, the teacup maze, the bullet room and the Tasque room, joined by their own doors. From there, past
		/// the rest of Cyber World, to the room before the fountain, and the fountain (<see cref="FountainMap"/>).
		/// </summary>
		private static RoomPlan[] Plans()
		{
			var rooms = new[]
			{
				new RoomPlan
				{
					Room = Save,
					Start = new Point(500, 302),
					Doors = { (new Rectangle(1660, 320, 20, 80), Maze, "A") },
					Markers = { ["B"] = new Point(1616, 302) },
					Backdrops = City(0f),
				},
				new RoomPlan
				{
					Room = Maze,
					Doors = { (new Rectangle(0, 200, 20, 80), Save, "B"), (new Rectangle(1660, 160, 20, 120), Bullets, "A") },
					Markers = { ["A"] = new Point(26, 182), ["B"] = new Point(1616, 166) },
					Rides = { new RidePlan(new Point(1308, 778), new Point(1308, 240), new Point(1289, 840), new Point(1600, 166)) },
					Backdrops = City(-100f),
				},
				new RoomPlan
				{
					Room = Bullets,
					Doors = { (new Rectangle(0, 2000, 20, 120), Maze, "B"), (new Rectangle(1420, 280, 20, 80), Tasque, "A") },
					Markers = { ["A"] = new Point(26, 2006), ["B"] = new Point(1376, 262) },
					Rides =
					{
						new RidePlan(new Point(1250, 2040), new Point(1250, 1320), new Point(980, 2026), new Point(980, 1307)),
						new RidePlan(new Point(190, 1300), new Point(190, 300), new Point(420, 1306), new Point(418, 268)),
					},
					Slides = { new Rectangle(520, 1400, 400, 600), new Rectangle(520, 360, 400, 920) },
					Backdrops = City(60f, 5f),
				},
				new RoomPlan
				{
					Room = Tasque,
					Doors = { (new Rectangle(0, 240, 20, 80), Bullets, "B"), (new Rectangle(1300, 240, 20, 80), Before, "A") },
					Markers = { ["A"] = new Point(26, 222), ["B"] = new Point(1256, 222) },
					// The door down here goes to a room that isn't in this Dark World
					Extras = { (new Rectangle(1270, 1000, 50, 80), ThingKind.Look, "* (Locked. There's a note on the door.)\n* (\"Back in five minutes.\")", "* (The note is very old.)") },
					Backdrops = City(60f),
				},
				new RoomPlan
				{
					Room = Before,
					Doors = { (new Rectangle(-15, 861, 26, 94), Tasque, "B"), (new Rectangle(224, 212, 198, 21), Fountain, "in") },
					Markers = { ["A"] = new Point(19, 840), ["fountain"] = new Point(301, 250) },
					Backdrops = { new Backdrop { Sprite = "spr_mansion_ferris_wheel_bg", Depth = 1000800f, FollowX = -0.125f, FollowY = -0.125f, Y = 620f } },
				},
			};
			foreach (RoomPlan r in rooms)
			{
				r.Lively = r.Room != Before;
				r.Foes.AddRange(r.Room switch
				{
					Save => new[] { FoeKind.Naglet },
					Maze => new[] { FoeKind.Naglet, FoeKind.Cordell, FoeKind.Naglet },
					Bullets => new[] { FoeKind.Whirrby, FoeKind.Naglet, FoeKind.Whirrby, FoeKind.Cordell },
					Tasque => new[] { FoeKind.Cordell, FoeKind.Whirrby },
					_ => Array.Empty<FoeKind>(),
				});
				r.Music = r.Room == Before ? Wind : Cyber;
				r.SkipLayers.Add("TILES_BATTLEBORDER");
				if (r.Room != Before)
				{
					bool dark = r.Room is Maze or Tasque;
					r.Painted.Add((1005400f, CyberSky.Grid));
					r.Painted.Add((1005000f, (_, screen, _) => CyberSky.Haze(screen, dark)));
				}
				foreach ((string name, ObjectLook look) in Looks())
					r.Looks[name] = look;
			}
			return rooms;
		}

		/// <summary>The city behind the first rooms (obj_parallaxer_cyber_2): each layer nearer than the last.</summary>
		private static List<Backdrop> City(float y, float fall = 1f) => new()
		{
			new Backdrop { Sprite = "spr_bg_cyber_parallax_clouds", Depth = 1005500f, FollowX = 0.96f, FollowY = 1f, Y = -10f, Shadow = true },
			new Backdrop { Sprite = "spr_bg_cyber_parallax_buildings", Depth = 1005400f, FollowX = 0.94f, FollowY = 0.94f * 0.2f * fall, Y = y, Shadow = true },
			new Backdrop { Sprite = "spr_bg_cyber_parallax_buildings_lights", Depth = 1005400f, FollowX = 0.94f, FollowY = 0.94f * 0.2f * fall, Y = y + 8f, Glow = true, Alpha = 0.5f, Pulse = 0.1f },
			new Backdrop { Sprite = "spr_bg_cyber_parallax_ground", Depth = 1005200f, FollowX = 0.9f, FollowY = 0.9f * 0.2f * fall, Y = y, Shadow = true, BlackFrom = 440f },
		};

		/// <summary>What the objects in these rooms look like. The words are ours.</summary>
		private static Dictionary<string, ObjectLook> Looks()
		{
			const float light = 999000f, screen = 100000f;
			ObjectLook Light(bool wired) => new() { Sprite = "spr_bullet_laser_square", Scale = 2f, Depth = 900000f, Twinkle = true, Wired = wired };
			ObjectLook Person(string sprite, string text, string more) => new() { Sprite = sprite, Scale = 2f, Frame = 0, Kind = ThingKind.Look, Text = text, More = more };
			return new()
			{
				["obj_savepoint"] = new() { Sprite = "spr_savepoint", Scale = 2f, Fps = 6f, Kind = ThingKind.Star, Text = "* (Far below, the city never stops blinking.)" },
				["obj_treasure_room"] = new() { Sprite = "spr_treasurebox", Scale = 2f, Frame = 0, Kind = ThingKind.Chest },
				["obj_queenscreen"] = new() { Near = 150f, Sprite = "spr_queenscreen", Scale = 2f, Depth = screen, Bob = true },
				["obj_queenscreen_large"] = new() { Near = 150f, Sprite = "spr_queenscreen_large", Scale = 2f, Fps = 3f, Depth = screen, Bob = true },
				["obj_cyber_tree_spin"] = new() { Sprite = "spr_cyber_tree_black", Scale = 2f, Fps = 3.75f, Depth = 1000100f },
				["obj_cyber_light"] = Light(true),
				["obj_cyber_light_standalone"] = Light(false),
				// (The end pieces' names are swapped in the game too)
				["obj_cyber_wall_lights"] = new() { Scale = 1f, Fps = 1.875f, Depth = light, Repeat = true },
				["obj_cyber_wall_lights_left"] = new() { Sprite = "spr_cyber_wall_lights_right", Scale = 1f, Fps = 1.875f, Depth = light },
				["obj_cyber_wall_lights_right"] = new() { Sprite = "spr_cyber_wall_lights_left", Scale = 1f, Fps = 1.875f, Depth = light },
				["obj_npc_room@1168,635"] = Person("spr_plugboy_cower", "* D-don't mind me!\n* I'm just waiting for the music to stop!", "* You're still here?\n* That fan is still out there, isn't it."),
				["obj_npc_room@1197,413"] = Person("spr_npc_plugboy_girl", "* You're not from around here.\n* You have way too many swords.", "* If something's wrong with one of those things, fix THAT.\n* Hitting it is so last year."),
				["obj_npc_room@252,650"] = Person("spr_npc_plugboy_hat", "* The fountain?\n* Take the east door. It's a shortcut.", "* There's another door, way down.\n* It's been locked since the update."),
				["obj_npc_sign"] = new() { Sprite = "spr_losingrecruits", Scale = 2f, Frame = 0, Kind = ThingKind.Sign, Text = "* (The sign is covered in pawprints.)\n* (There's small print.)", More = "* (\"Do not feed the windows.\")\n* (\"They only ask for more.\")" },
				["obj_readable_room1"] = new() { Unseen = true, Kind = ThingKind.Shop },
			};
		}

		/// <summary>Reads the rooms (off the main thread). Never throws: a problem only means the original map.</summary>
		public static void Load(IEnumerable<(int chapter, string path)> dataFiles)
		{
			Place = null;
			string path = dataFiles.FirstOrDefault(f => f.chapter == Chapter).path;
			if (path == null || plans.Length == 0)
			{
				Status = path == null ? "chapter 2 isn't installed" : "no rooms picked yet";
				return;
			}
			try
			{
				// The chapters share one music folder, next to theirs (Steam's Windows layout) or in it
				string folder = Path.GetDirectoryName(path);
				musicFolder = new[] { Path.Combine(folder, "..", "mus"), Path.Combine(folder, "mus") }.FirstOrDefault(Directory.Exists);
				using var data = new DataWin(path);
				Place = Read(data, plans, solid, out string problem, FountainMap.Read(data, Fountain, Before, "fountain", Holy));
				var missing = Place?.Rooms.Values.OfType<RoomMap>().SelectMany(m => m.Missing).Distinct().ToList();
				Status = problem ?? $"{Place.Rooms.Count} rooms" + (missing.Count > 0 ? ", without " + string.Join(", ", missing) : "");
			}
			catch (Exception e)
			{
				Status = "couldn't be read: " + e.Message;
				Terraria.ModLoader.ModContent.GetInstance<MercyMode>().Logger.Warn("Cyber World couldn't be read", e);
			}
		}

		/// <summary>All the rooms or none: a missing one, or one that doesn't fit the others, would strand the player.</summary>
		public static DarkPlace Read(DataWin data, IReadOnlyList<RoomPlan> plans, ISet<string> solid, out string problem, params DarkMap[] more)
		{
			if (more.Contains(null))
			{
				problem = "the fountain's pictures aren't in this version of Deltarune";
				return null;
			}
			var maps = new List<DarkMap>(more);
			foreach (RoomPlan plan in plans)
			{
				RoomMap map = RoomMap.Read(data, plan, solid);
				if (map == null)
				{
					problem = $"{plan.Room} isn't in this version of Deltarune";
					return null;
				}
				maps.Add(map);
			}
			var place = new DarkPlace(plans[0].Room, maps);
			problem = place.Problems().FirstOrDefault();
			return problem == null ? place : null;
		}

		public static void Unload()
		{
			if (Place != null)
				foreach (DarkMap m in Place.Rooms.Values)
					Main.QueueMainThreadAction(m.Dispose);
			Place = null;
		}
	}
}
