using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.DarkWorld.Chapters;
using Terraria;
using Terraria.ModLoader;

namespace MercyMode.DarkWorld
{
	/// <summary>Test helpers for the Dark Fountain and the Dark World.</summary>
	public class DarkWorldCommand : ModCommand
	{
		public override CommandType Type => CommandType.Chat;
		public override string Command => "darkworld";
		public override string Usage => "/darkworld [kit|build|unbuild|room|stab|fill|enter|exit|seal|clear]";
		public override string Description => "Dark Fountain test helpers";

		public override void Action(CommandCaller caller, string input, string[] args)
		{
			Player p = caller.Player;
			string cmd = args.Length > 0 ? args[0].ToLowerInvariant() : "";
			switch (cmd)
			{
				case "kit":
					p.QuickSpawnItem(p.GetSource_GiftOrReward(), ModContent.ItemType<DarkKnife>());
					caller.Reply("* Here's the knife. In a closed room: jump, then right click.", MercyMode.Gray);
					return;
				case "room":
				{
					Room room = RoomScanner.Scan(RoomScanner.StartFor(p));
					DarkFountain.ShowRoom(room);
					if (room.Enclosed)
					{
						caller.Reply($"* Closed room: {room.Count} tiles, {room.Bounds.Width}x{room.Bounds.Height}" +
							(room.PlatformsAsWalls ? ", platforms count as walls" : "") +
							(room.OpenDoors.Count > 0 ? $", {room.OpenDoors.Count} open door tiles (they'll shut)" : "") + ". Shown in purple.", MercyMode.MercyYellow);
						ReplyTheme(caller, DarkThemes.Read(room));
						DarkRecipe r = DarkRecipe.Read(room, p, p.Bottom.ToTileCoordinates());
						caller.Reply($"* Its chapter: {DarkChapters.For(r)?.Title ?? "none"} ({r.Biome}, {r.Objects.Count} kinds of furniture, {r.Locals.Count} kinds of enemies around).", MercyMode.MercyYellow);
					}
					else
						caller.Reply($"* Not a room: {room.Reason} (checked {room.Count} tiles, shown in red)", MercyMode.Gray);
					return;
				}
				case "build":
				{
					string why = RoomBuilder.Build(p);
					if (why != null)
						caller.Reply("* " + why, MercyMode.Gray);
					else
					{
						DarkFountain.ShowRoom(RoomScanner.Scan(RoomScanner.StartFor(p)));
						caller.Reply("* Built a closed room around you. /darkworld unbuild takes it down.", MercyMode.MercyYellow);
					}
					return;
				}
				case "unbuild":
				{
					int n = RoomBuilder.Unbuild();
					caller.Reply(n > 0 ? $"* Took the room down ({n} tiles)." : "* No built room to take down.", MercyMode.Gray);
					return;
				}
				case "stab":
					Reply(caller, DarkFountain.TryBegin(p, needKnife: false, needJump: false));
					return;
				case "fill":
					Reply(caller, DarkFountain.BeginFillHere(p));
					return;
				case "enter":
					if (args.Length > 1 && DarkChapters.All.FirstOrDefault(c => c.Name.Contains(args[1], System.StringComparison.OrdinalIgnoreCase)) is { } chapter)
					{
						// A made-up room; the same number, the same rooms
						int seed = args.Length > 2 && int.TryParse(args[2], out int n) ? n : Main.rand.Next(10000);
						caller.Reply($"* {chapter.Title}, number {seed}.", MercyMode.MercyYellow);
						Reply(caller, DarkFountain.EnterDirectly(p, DarkThemeKind.None, chapter, DarkRecipe.Sample(seed)));
						return;
					}
					Reply(caller, DarkFountain.EnterDirectly(p, args.Length > 1 && System.Enum.TryParse(args[1], true, out DarkThemeKind theme) ? theme : DarkThemeKind.None));
					return;
				case "exit":
					if (DarkWorldSystem.Active)
						DarkWorldSystem.Exit();
					else
						DarkFountain.Reset();
					caller.Reply("* Back to normal.", MercyMode.Gray);
					return;
				case "seal":
					// As if someone else had got to the fountain while you're wherever you are
					if (!DarkWorldSystem.Active || DarkFall.Active)
						caller.Reply("* You have to be in the Dark World for that.", MercyMode.Gray);
					else
						DarkSeal.Begin(p, elsewhere: true);
					return;
				case "clear":
				{
					if (DarkFountain.Active)
					{
						caller.Reply("* Not while you're in it.", MercyMode.Gray);
						return;
					}
					int n = DarkRooms.Clear();
					caller.Reply(n > 0 ? $"* The darkness left {n} room{(n == 1 ? "" : "s")}." : "* No dark rooms.", MercyMode.Gray);
					return;
				}
				default:
					caller.Reply("* /darkworld kit: get the knife", MercyMode.Gray);
					caller.Reply("* /darkworld build / unbuild: put up a closed stone room around you / take it down", MercyMode.Gray);
					caller.Reply("* /darkworld room: check the room you're in and which Dark World it makes", MercyMode.Gray);
					caller.Reply("* /darkworld stab: the whole jump-stab from where you are, no knife or jump needed", MercyMode.Gray);
					caller.Reply("* /darkworld fill: skip the stab, darkness fills the room from your feet", MercyMode.Gray);
					caller.Reply("* /darkworld enter [cyber|tv|flower|card|house 12] / exit: straight into / out of the Dark World (the room stays dark)", MercyMode.Gray);
					caller.Reply("* /darkworld seal: in the Dark World, see the fountain being sealed as if someone else did it", MercyMode.Gray);
					caller.Reply("* /darkworld clear: every dark room goes back to normal", MercyMode.Gray);
					return;
			}
		}

		/// <summary>Which Dark World the room makes and why, then what else it had some of.</summary>
		private static void ReplyTheme(CommandCaller caller, DarkThemes.Reading r)
		{
			caller.Reply($"* It makes {DarkThemes.Name(r.Kind)}" + (r.Kind == DarkThemeKind.None ? "." : $" ({r.Why(r.Kind)})."), MercyMode.MercyYellow);
			foreach (DarkThemeKind kind in System.Enum.GetValues<DarkThemeKind>())
				if (kind != r.Kind && r.Why(kind) != "")
					caller.Reply($"* Also a bit of {DarkThemes.Name(kind)}: {r.Why(kind)} ({r.Points(kind)} points, {DarkThemes.Needed} needed)", MercyMode.Gray);
		}

		private static void Reply(CommandCaller caller, string why)
		{
			if (why == null)
				return;
			caller.Reply("* " + (why == "" ? "Already going." : why), MercyMode.Gray);
		}
	}
}
