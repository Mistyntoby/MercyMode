using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace MercyMode.DarkWorld.Chapters
{
	/// <summary>What's different when it's the same map again: a small room off the way, and one singer who isn't themselves tonight.</summary>
	public sealed partial class BoneChoir
	{
		/// <summary>One of these, by a door that's always open. Nothing in it is needed.</summary>
		private static ChapterMap Side(DarkRecipe r, Hue hue, string back, params string[] kinds)
		{
			Dice dice = r.Dice("choir/side");
			string kind = dice.Pick(kinds);
			var m = new ChapterMap("side", hue.Room, Plan(14, 12, (2, 6, 11, 10, '.'), (4, 4, 5, 6, '.'), (4, 4, 5, 4, '8')));
			m.Way('8', back);
			m.Arrivals["8"] = new Vector2(100f, 158f);
			m.With(new StageDoor("sidedoor", hue.Door("SideDoor", 42), new Vector2(100f, 122f), null));
			switch (kind)
			{
				case "lost":
				{
					// Out of the real room's chests, handed in tonight
					var mine = r.Loot.Select(n => ItemID.Search.TryGetId(n, out int id) ? Lang.GetItemNameValue(id) : "").Where(n => n.Length is > 0 and <= 20).Distinct().Take(1).ToList();
					m.Stand(hue.Big("LostShelf", 67, 10), 186f, 134f, true, mine.Count > 0 ? $"* (LOST PROPERTY. Ticket 41:)\n* ({mine[0]}.)\n* (Lost by: you. Soon.)" : "* (LOST PROPERTY.)\n* (Eleven hats and one left ear.)", "");
					m.Stand(hue.Big("Suitcases", 42, 10), 196f, 190f, true, "* (Ticket 1: one last page.)\n* (Handed in by the owner.)\n* (Asked us not to look for him.)", "");
					break;
				}
				case "props":
				{
					m.Stand(hue.Big("Spotlight", 28, 8), 186f, 134f, true, "* (For whichever of them gets the\npart.)", "");
					var skull = new Strip($"BoneChoir/{hue.Name}/Singers", 18);
					string[] labels = { "* (It's a skull.)\n* (The label says APPLE.)", "* (It's a skull.)\n* (The label says CROWN.)", "* (It's a skull.)\n* (The label says BABY.)", "* (The label says SKULL.)\n* (It's an apple.)" };
					int[] spots = { 3, 6, 9, 11 };
					m.With(new Shown("propskulls", spots.Select(x => new Point(x, 9)), (i, feet) => skull.Draw(feet, i * 3 + 5)));
					for (int i = 0; i < 4; i++)
						m.Things.Add(new DarkThing(ThingKind.Look, new RectangleF(spots[i] * DarkMap.Tile, 9 * DarkMap.Tile, DarkMap.Tile, DarkMap.Tile), labels[i]));
					break;
				}
				case "vestry":
				{
					m.Stand(hue.Big("Cloakroom", 80, 12), 182f, 134f, true, "* (Forty black coats.)\n* (All back by midnight.)", "");
					m.Stand(hue.Big("Settee", 70, 10), 176f, 204f, true, "* (For fainting on.)\n* (There's a rota.)", "");
					break;
				}
				case "spare":
				{
					m.Stand(hue.Big("Metronome", 40, 10), 190f, 136f, true, "", "");
					m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(168f, 122f, 44f, 20f))
					{
						Scenes = new[]
						{
							new DarkScene("* (It's not doing anything.)\n* (It seems relieved.)") { When = "stopped" },
							new DarkScene
							{
								Ask = "* (A metronome. Nobody's playing.)", Yes = "Stop it", No = "Let it",
								IfYes = new DarkScene("* (...)", "* VOICE: (from down the hall) ...Thank you.") { Sets = "stopped" },
							},
						},
					});
					break;
				}
				default:
				{
					m.Stand(hue.Big("Rail4", 118, 5), 150f, 221f, true, "* (You can see him from here.)\n* (He's practising being angry.)", "");
					m.Stand(hue.Big("BoxChair0", 26, 10), 176f, 150f, true, "* (The best box in the house.)\n* (RESERVED: SOMEONE WHO STAYS.)", "").Stand(hue.Big("BoxChair1", 26, 10), 212f, 150f, true, "* (RESERVED: SOMEONE WHO STAYS\nWITH THEM.)", "");
					m.Things.Add(new DarkThing(ThingKind.Talk, new RectangleF(180f, 212f, 40f, 10f))
					{
						When = "!beat:Mori&!spared:Mori", Scenes = new[]
						{
							new DarkScene("* MAESTRO MORI: (far below) You're LATE! ...No.", "* MAESTRO MORI: (far below) You're late. ...Oh, that's much worse. That's good."),
						},
					});
					break;
				}
			}
			return m;
		}

		/// <summary>One of the three isn't themselves tonight, and says so first.</summary>
		private static void OffNight(DarkRecipe r, List<DarkMap> rooms)
		{
			string who = r.Dice("choir/off").Pick(new[] { "Tibias", "Upright", "Mezza" });
			var said = who switch
			{
				"Tibias" => new DarkScene("* TIBIAS: (whispering) I've lost my voice.", "* TIBIAS: (whispering) Nobody's told me to be quiet all NIGHT! It's WONDERFUL!", "* TIBIAS: Oh. It's back."),
				"Upright" => new DarkScene("* UPRIGHT: Don't play the F. There's a mouse asleep on it.", "* UPRIGHT: I've been going round it all evening. Not one of them noticed."),
				_ => new DarkScene("* MEZZA MORTA: Hic.", "* MEZZA MORTA: You heard nothing. I haven't got the parts for it."),
			};
			said.When = "!offnight";
			said.Sets = "offnight";
			foreach (ChapterMap m in rooms.OfType<ChapterMap>())
				foreach (DarkCast c in m.Cast.Where(c => c.Key == who))
				{
					// (Only themselves: not what belongs to them)
					DarkScene[] before = c.Scenes;
					c.Scenes = before.Prepend(said).ToArray();
					foreach (DarkThing t in m.Things.Where(t => t.Who == c && t.Scenes == before))
						t.Scenes = c.Scenes;
				}
		}
	}

	/// <summary>Things in a row that are only there to be looked at.</summary>
	public sealed class Shown : TileGadget
	{
		private readonly Point[] at;
		private readonly Action<int, Vector2> draw;

		public Shown(string key, IEnumerable<Point> at, Action<int, Vector2> draw) : base(key) => (this.at, this.draw) = (at.ToArray(), draw);

		public override bool Blocks(RectangleF r) => at.Any(p => Square(p, 2f).Touches(r));

		public override void Draw(int age)
		{
			for (int i = 0; i < at.Length; i++)
			{
				int n = i;
				Map.Actors.Add((Middle(at[i]).Y, () => draw(n, Middle(at[n]) + new Vector2(0f, 2f))));
			}
		}

		public override IEnumerable<PuzzleStep> Solution() => Array.Empty<PuzzleStep>();
	}
}
