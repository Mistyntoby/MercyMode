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

		/// <summary>A teacup's pictures, back to front.</summary>
		public static readonly string[] CupPictures = { "spr_teacup_base", "spr_teacup_screw", "spr_teacup_platform", "spr_teacup_center" };

		private static readonly DarkTrack Cyber = new("cyber.ogg"), Wind = new("wind_highplace.ogg"), Holy = new("THE_HOLY.ogg", 0.8f, 0.9f);

		private static RoomPlan[] plans = Array.Empty<RoomPlan>();
		private static string musicFolder;

		/// <summary>A track in the player's install, or null.</summary>
		public static string MusicPath(string file)
		{
			if (musicFolder == null)
				return null;
			string path = Path.Combine(musicFolder, file);
			return File.Exists(path) ? path : null;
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
				Status = problem ?? $"{Place.Rooms.Count} rooms";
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
