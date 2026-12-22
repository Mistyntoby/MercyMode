using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;

namespace MercyMode.Battle
{
	/// <summary>
	/// Rude Buster's bolt, after obj_rudebuster_bolt (chapter 2 decompile): a big purple crescent that leaves aimed 20
	/// degrees low, curves back onto the enemy while speeding up, trails thinning copies of itself, and bursts into eight
	/// pieces along the diagonals. Everything is worked out from the time, so it moves at 60 fps.
	/// </summary>
	public sealed class RudeBusterEffect : BattleEffect
	{
		private const string Beam = "spr_rudebuster_beam";
		private const float Scale = 2f;
		/// <summary>It hits once it's this close to the enemy's centre.</summary>
		private const float HitRange = 40f;
		private const float LaunchAngle = 20f * MathHelper.Pi / 180f;
		private const float StartSpeed = 24f, Acceleration = 1.5f;
		/// <summary>The burst's pieces fade 0.04 a frame.</summary>
		private const float BurstFrames = 25f;

		/// <summary>The beam's frames are one shape in changing purples.</summary>
		private static readonly Color[] Purples =
		{
			new(222, 166, 255), new(255, 166, 255), new(226, 77, 253), new(204, 77, 253), new(173, 75, 254), new(160, 78, 252), new(226, 77, 253),
		};

		private readonly Vector2 target;
		// Where the bolt is on each Deltarune frame of its flight, and which way it points
		private readonly List<Vector2> spots = new();
		private readonly List<float> angles = new();
		private float t;

		/// <summary>Deltarune frames from leaving the hero to hitting.</summary>
		public int FlightFrames => spots.Count - 1;

		public RudeBusterEffect(Vector2 from, Vector2 target)
		{
			this.target = target;
			Vector2 pos = from;
			// (On screen y goes down, so adding to the angle dips it)
			float angle = Toward(pos) + LaunchAngle, speed = StartSpeed;
			spots.Add(pos);
			angles.Add(angle);
			// The limit is only a safety net: it takes about 11 frames
			while (spots.Count < 30 && (spots.Count < 2 || Vector2.Distance(pos, target) > HitRange))
			{
				speed += Acceleration;
				pos += angle.ToRotationVector2() * speed;
				angle += MathHelper.WrapAngle(Toward(pos) - angle) / 4f;
				spots.Add(pos);
				angles.Add(angle);
			}
		}

		private float Toward(Vector2 pos) => (float)Math.Atan2(target.Y - pos.Y, target.X - pos.X);

		public override void Step(float dt)
		{
			t += dt;
			if (t >= FlightFrames + BurstFrames)
				Done = true;
		}

		public override void Draw()
		{
			DrawTrail();
			if (t < FlightFrames)
			{
				int i = (int)t;
				float k = t - i;
				DrawBeam((int)t, Vector2.Lerp(spots[i], spots[i + 1], k), new Vector2(Scale), MathHelper.Lerp(angles[i], angles[i + 1], k), FadeIn(t));
			}
			else
				DrawBurst(t - FlightFrames);
		}

		private static float FadeIn(float frame) => Math.Min(1f, 0.25f * (frame + 1f));

		/// <summary>A copy left behind on every frame of the flight, thinning and fading where it was; faster after the hit.</summary>
		private void DrawTrail()
		{
			float after = Math.Max(0f, t - FlightFrames);
			for (int i = 0; i < FlightFrames && i <= t; i++)
			{
				float age = t - i;
				float alpha = FadeIn(i) - 0.2f - 0.04f * age - 0.07f * after;
				float thick = (1.8f - 0.1f * age) * (float)Math.Pow(0.9f, after);
				if (alpha > 0f && thick > 0.1f)
					DrawBeam(4 + (int)(age / 2f), spots[i], new Vector2(Scale, thick), angles[i], alpha);
			}
		}

		/// <summary>Two pieces along each diagonal, one slowing down sooner, squashing flat as they go.</summary>
		private void DrawBurst(float age)
		{
			float alpha = 1f - age / BurstFrames;
			var scale = new Vector2(Scale * (float)Math.Pow(0.8f, age), Scale);
			if (alpha <= 0f || scale.X < 0.02f)
				return;
			foreach (float slow in new[] { 0.75f, 0.8f })
			{
				float distance = 25f * (1f - (float)Math.Pow(slow, age)) / (1f - slow);
				for (int i = 0; i < 4; i++)
				{
					float angle = MathHelper.PiOver4 + i * MathHelper.PiOver2;
					DrawBeam((int)(age / 2f), target + angle.ToRotationVector2() * distance, scale, angle, alpha);
				}
			}
		}

		private static void DrawBeam(int frame, Vector2 at, Vector2 scale, float angle, float alpha)
		{
			if (DrDraw.Sprite(Beam, frame, at.X, at.Y, Color.White, scale, angle, alpha))
				return;
			// Without Deltarune: a crescent of the same size (43 x 62), black behind purple, its tip pointing ahead
			Color purple = Purples[frame % Purples.Length];
			for (int pass = 0; pass < 2; pass++)
			{
				Vector2 last = Vector2.Zero;
				for (int i = 0; i <= 8; i++)
				{
					float y = MathHelper.Lerp(-28f, 28f, i / 8f);
					Vector2 point = at + (new Vector2(14f - y * y / 28f, y) * scale).RotatedBy(angle);
					// Thickest in the middle, tapering to the points
					float thick = (4f + 8f * (1f - Math.Abs(i - 4.5f) / 4.5f)) * Math.Min(scale.X, scale.Y);
					if (i > 0)
						DrDraw.Line(last, point, pass == 0 ? thick + 4f : thick, (pass == 0 ? Color.Black : purple) * alpha);
					last = point;
				}
			}
		}
	}

	/// <summary>obj_oflash: an enemy flashes white when a spell hits it, alpha sin(n / 3) per Deltarune frame.</summary>
	public sealed class EnemyFlash : BattleEffect
	{
		private readonly Func<EnemySnapshot?> enemy;
		private float t;

		/// <param name="enemy">How the enemy looks now, or null once there's nothing to flash.</param>
		public EnemyFlash(Func<EnemySnapshot?> enemy) => this.enemy = enemy;

		public override void Step(float dt)
		{
			t += dt;
			if (t / 3f >= MathHelper.Pi)
				Done = true;
		}

		public override void Draw()
		{
			if (enemy() is EnemySnapshot snap && snap.Valid)
				snap.DrawWhite(Vector2.Zero, (float)Math.Sin(t / 3f));
		}
	}
}
