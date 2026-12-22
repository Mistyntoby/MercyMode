using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;

namespace MercyMode.Battle
{
	/// <summary>
	/// IceShock, after obj_icespell and obj_icespell_hexagon (chapter 2 decompile): three big ice crystals appear around the
	/// enemy one after another, then each breaks into six that spiral out and fade, with a white ring spreading from the
	/// middle. The damage comes 15 Deltarune frames in, while the pieces are still flying.
	/// </summary>
	public sealed class IceShockEffect : BattleEffect
	{
		private const string Crystal = "spr_icespell_hexagon";
		private const float Scale = 1.5f, PieceScale = 0.75f;
		private const float Gap = 3f, BurstFrame = 9f, PieceFrames = 20f, FadeFrames = 10f;

		private static readonly Vector2[] Spots = { new(-25f, -20f), new(25f, -20f), new(0f, 20f) };
		/// <summary>Where a piece that starts out to the right is on each frame after the burst.</summary>
		private static readonly Vector2[] Path = MakePath();

		private readonly Vector2 center;
		private float t;

		public IceShockEffect(Vector2 center) => this.center = center;

		/// <summary>Speed 8 losing 0.2 a frame, turning 12 degrees a frame.</summary>
		private static Vector2[] MakePath()
		{
			var path = new List<Vector2> { Vector2.Zero };
			float speed = 8f, angle = 0f;
			for (int i = 0; i <= PieceFrames; i++)
			{
				angle -= MathHelper.ToRadians(12f);
				speed -= 0.2f;
				path.Add(path[^1] + angle.ToRotationVector2() * speed);
			}
			return path.ToArray();
		}

		public override void Step(float dt)
		{
			t += dt;
			if (t >= BurstFrame + PieceFrames)
				Done = true;
		}

		public override void Draw()
		{
			if (t < BurstFrame)
			{
				for (int i = 0; i < Spots.Length; i++)
					if (t >= i * Gap)
						DrawCrystal(center + Spots[i], Scale, 0f, 1f);
				return;
			}
			float age = t - BurstFrame;
			float alpha = Math.Min(1f, (PieceFrames - age) / FadeFrames);
			int step = Math.Min((int)age, Path.Length - 2);
			Vector2 offset = Vector2.Lerp(Path[step], Path[step + 1], age - step);
			foreach (Vector2 spot in Spots)
				for (int j = 0; j < 6; j++)
					DrawCrystal(center + spot + offset.RotatedBy(j * MathHelper.Pi / 3f), PieceScale, -MathHelper.ToRadians(8f) * age, alpha);
			DrawRing(age * 6f, Math.Min(1f, 1.2f - age / 10f));
		}

		private void DrawRing(float radius, float alpha)
		{
			if (alpha <= 0f)
				return;
			const int segments = 32;
			for (int i = 0; i < segments; i++)
				DrDraw.Line(center + (MathHelper.TwoPi * i / segments).ToRotationVector2() * radius,
					center + (MathHelper.TwoPi * (i + 1) / segments).ToRotationVector2() * radius, 3f, Color.White * alpha);
		}

		private static void DrawCrystal(Vector2 at, float scale, float angle, float alpha)
		{
			if (DrDraw.Sprite(Crystal, 0, at.X, at.Y, Color.White, scale, angle, alpha))
				return;
			// Without Deltarune: a snowflake about as big
			float size = 14f * scale;
			var ice = new Color(170, 225, 255);
			for (int i = 0; i < 6; i++)
			{
				Vector2 arm = (i * MathHelper.Pi / 3f + angle + MathHelper.PiOver2).ToRotationVector2(), next = arm.RotatedBy(MathHelper.Pi / 3f);
				DrDraw.Line(at, at + arm * size, 2f, Color.White * alpha);
				DrDraw.Line(at + arm * size * 0.6f, at + next * size * 0.6f, 2f, ice * alpha);
			}
		}
	}
}
