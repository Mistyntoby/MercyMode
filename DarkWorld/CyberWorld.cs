using System;
using System.Collections.Generic;
using System.Linq;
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

		// Filled in from the chapter's own object names once they're checked against a real install
		private static readonly RoomRules rules = new();
		private static readonly RoomPlan[] plans = Array.Empty<RoomPlan>();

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
				using var data = new DataWin(path);
				Place = Read(data, plans, rules, out string problem);
				Status = problem ?? $"{Place.Rooms.Count} rooms";
			}
			catch (Exception e)
			{
				Status = "couldn't be read: " + e.Message;
				Terraria.ModLoader.ModContent.GetInstance<MercyMode>().Logger.Warn("Cyber World couldn't be read", e);
			}
		}

		/// <summary>All the rooms or none: a missing one, or one that doesn't fit the others, would strand the player.</summary>
		public static DarkPlace Read(DataWin data, IReadOnlyList<RoomPlan> plans, RoomRules rules, out string problem)
		{
			var maps = new List<DarkMap>();
			foreach (RoomPlan plan in plans)
			{
				RoomMap map = RoomMap.Read(data, plan, rules);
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
					if (m is RoomMap r)
						Main.QueueMainThreadAction(r.Dispose);
			Place = null;
		}
	}
}
