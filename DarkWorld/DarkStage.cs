using System;
using System.Linq;
using Microsoft.Xna.Framework;
using MercyMode.DarkWorld.Chapters;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// One thing that happens while nobody can move: somebody walks to a mark, turns round, or nothing does for a moment.
	/// <paramref name="Who"/> is a <see cref="DarkCast.Key"/>, or "you" for the player.
	/// </summary>
	public sealed record DarkMove(string Who, char To = '\0', int Face = 0, int Ticks = 0, float Speed = 1.5f, string Sound = null)
	{
		/// <summary>In a straight line, through anything: give it a mark at each corner.</summary>
		public static DarkMove Walk(string who, char to, float speed = 1.5f) => new(who, To: to, Speed: speed);
		/// <summary>-1 left, 1 right.</summary>
		public static DarkMove Turn(string who, int way) => new(who, Face: way);
		public static DarkMove Wait(int ticks) => new("", Ticks: ticks);
		/// <summary>One of the game's sounds, by its role (Deltarune/DeltaruneAssets).</summary>
		public static DarkMove Play(string sound) => new("", Sound: sound);
	}

	/// <summary>Plays a scene's <see cref="DarkScene.Moves"/>, one after another.</summary>
	public static class DarkStage
	{
		private static DarkMove[] moves;
		private static int at, ticks;
		private static Action after;
		public static bool Active => moves != null;

		public static void Begin(DarkMove[] list, Action then)
		{
			(moves, at, ticks, after) = (list, 0, 0, then);
		}

		public static void Stop()
		{
			moves = null;
			after = null;
		}

		/// <summary>One tick; true while it's going on.</summary>
		public static bool Update(ChapterMap map)
		{
			if (moves == null)
				return false;
			while (at < moves.Length && Done(map, moves[at]))
			{
				at++;
				ticks = 0;
			}
			if (at < moves.Length)
				return true;
			Action then = after;
			Stop();
			then?.Invoke();
			return true;
		}

		private static bool Done(ChapterMap map, DarkMove m)
		{
			if (m.Sound != null)
				DarkFountain.Sound(m.Sound, Terraria.ID.SoundID.MenuTick, Terraria.Main.LocalPlayer.Center);
			bool you = m.Who == "you";
			DarkCast who = you || map == null ? null : map.Cast.FirstOrDefault(c => c.Key == m.Who && c.Here);
			if (m.Face != 0)
			{
				if (you)
					DarkWorldSystem.Facing = m.Face;
				else if (who != null)
					who.Facing = m.Face;
			}
			if (m.To != '\0' && map != null && (you || who != null))
			{
				Vector2 from = you ? DarkWorldSystem.Pos : who.Feet, to = map.Mark(m.To), d = to - from;
				bool there = d.Length() <= m.Speed;
				Vector2 next = there ? to : from + Vector2.Normalize(d) * m.Speed;
				if (you)
					DarkWorldSystem.Carry(next, !there);
				else
				{
					who.Feet = next;
					who.Walking = !there;
					if (Math.Abs(d.X) > 1f)
						who.Facing = Math.Sign(d.X);
				}
				return there;
			}
			return ticks++ >= m.Ticks;
		}
	}
}
