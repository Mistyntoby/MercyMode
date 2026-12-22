using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace MercyMode.DarkWorld
{
	/// <summary>
	/// Kris's walking in a Dark World, after chapter 2's obj_mainchara (its numbers and rules re-implemented). One
	/// <see cref="Step"/> is one of Deltarune's frames, 30 a second. Everything in here is in its Dark World pixels: whole
	/// numbers, two to a map pixel (the Dark World is drawn at double size).
	/// </summary>
	public sealed class DarkWalk
	{
		public enum Way { Down, Right, Up, Left }

		/// <summary>Kris's collision box is 19 x 13 map pixels, standing on the feet.</summary>
		public const float BoxW = 19f, BoxH = 13f;
		private const int Walk = 4;

		public Way Facing { get; internal set; } = Way.Down;
		/// <summary>Frames spent running without touching anything: the run picks up at 10 and again at 60.</summary>
		public int RunFrames { get; private set; }
		/// <summary>Actually getting somewhere (not pushing at a wall).</summary>
		public bool Moving { get; private set; }
		/// <summary>Which of the walk cycle's 4 pictures Kris would be on; a foot comes down on 1 and on 3.</summary>
		public int Picture { get; private set; }
		/// <summary>How far through the walk cycle, 0 to 1.</summary>
		public float Cycle => time / 40f;
		/// <summary>Still in the walk (it holds its last picture for a moment after stopping).</summary>
		public bool Walking => buffer > 0f;
		/// <summary>The foot that came down this frame: 0 none, 1 or 2.</summary>
		public int Footstep { get; private set; }

		private float time, buffer;
		private bool stepped, idleKeys = true;

		public DarkWalk(int facing) => Facing = facing < 0 ? Way.Left : Way.Right;

		private int Speed(bool run) => !run ? Walk : RunFrames > 60 ? Walk + 5 : RunFrames > 10 ? Walk + 4 : Walk + 2;

		/// <summary>One frame: where the feet end up. <paramref name="solid"/> says whether standing at a point hits a wall.</summary>
		public Point Step(Point at, bool left, bool right, bool up, bool down, bool run, Func<int, int, bool> solid)
		{
			Point from = at;
			int speed = Speed(run);
			// With both held, left beats right and up beats down
			int dx = left ? -speed : right ? speed : 0, dy = up ? -speed : down ? speed : 0;
			Turn(left, right, up, down);

			bool touched = solid(at.X + dx, at.Y + dy);
			if (solid(at.X + dx, at.Y))
			{
				touched = true;
				// Round the corner: as much as a step up or down if that clears the way
				int slip = Slip(speed, !down, !up, by => !solid(at.X + dx, at.Y + by));
				if (slip != 0)
				{
					at.Y += slip;
					dy = 0;
				}
				dx = Reach(dx, by => !solid(at.X + by, at.Y));
			}
			if (solid(at.X, at.Y + dy))
			{
				touched = true;
				int slip = Slip(speed, !right, !left, by => !solid(at.X + by, at.Y + dy));
				if (slip != 0)
				{
					at.X += slip;
					dx = 0;
				}
				dy = Reach(dy, by => !solid(at.X, at.Y + by));
			}
			// Both ways clear but not together: a corner met head on
			while ((dx != 0 || dy != 0) && solid(at.X + dx, at.Y + dy))
			{
				touched = true;
				dx -= Math.Sign(dx);
				dy -= Math.Sign(dy);
			}
			at.X += dx;
			at.Y += dy;

			bool running = run && !touched && (dx != 0 || dy != 0);
			RunFrames = running ? RunFrames + 1 : 0;
			Moving = at != from;
			Animate(running);
			return at;
		}

		/// <summary>No keys this frame, or not in control.</summary>
		public void Stand()
		{
			Turn(false, false, false, false);
			RunFrames = 0;
			Moving = false;
			Animate(false);
		}

		/// <summary>The biggest sidestep, up to a full step, that clears the way. Never against a key that's held.</summary>
		private static int Slip(int most, bool back, bool forward, Func<int, bool> free)
		{
			for (int by = most; by > 0; by--)
			{
				if (back && free(-by))
					return -by;
				if (forward && free(by))
					return by;
			}
			return 0;
		}

		/// <summary>As far as there's room for.</summary>
		private static int Reach(int by, Func<int, bool> free)
		{
			while (by != 0 && !free(by))
				by -= Math.Sign(by);
			return by;
		}

		/// <summary>Which way they face: it only changes when the key for the way they're facing isn't the one held.</summary>
		private void Turn(bool left, bool right, bool up, bool down)
		{
			if (!left && !right && !up && !down)
			{
				idleKeys = true;
				return;
			}
			Way last = up ? Way.Up : down ? Way.Down : left ? Way.Left : Way.Right;
			if (idleKeys)
				Facing = last;
			idleKeys = false;
			// (In the game's order, and each looks at what the one before left)
			foreach ((Way way, bool held, Way opposite, bool other) in new[]
			{
				(Way.Up, up, Way.Down, down), (Way.Down, down, Way.Up, up), (Way.Left, left, Way.Right, right), (Way.Right, right, Way.Left, left),
			})
			{
				if (Facing != way)
					continue;
				if (other)
					Facing = opposite;
				if (!held)
					Facing = last;
			}
		}

		private void Animate(bool running)
		{
			Footstep = 0;
			if (Moving)
				buffer = 6f;
			if (buffer > 3f)
			{
				time = (time + (running ? 3f : 1.5f)) % 40f;
				Picture = (int)(time / 10f);
			}
			else if (buffer <= 0f)
			{
				// Stopped: the next step is just about to land
				time = (int)(time / 10f) * 10f + 9.5f;
				Picture = 0;
			}
			buffer = Math.Max(0f, buffer - 0.75f);
			if (Picture is 0 or 2)
				stepped = false;
			else if (!stepped)
			{
				stepped = true;
				Footstep = Picture == 1 ? 1 : 2;
			}
		}

		/// <summary>Where Z reaches from these feet, in map pixels: a little way in front, wide enough not to need aiming.</summary>
		public RectangleF Reach(Vector2 feet)
		{
			// Kris's picture is 19 x 38
			float x = feet.X - 9.5f, y = feet.Y - 38f;
			return Facing switch
			{
				Way.Right => new RectangleF(x + 9.5f, y + 25f, 22.5f, 13f),
				Way.Left => new RectangleF(x - 13f, y + 25f, 22.5f, 13f),
				Way.Down => new RectangleF(x + 4f, y + 28f, 11f, 25f),
				_ => new RectangleF(x + 1.5f, y + 5f, 12.5f, 28f),
			};
		}
	}
}
