using System;
using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_BossBoxes : mg_pl_Boss
	{
		[Serializable]
		public class Ring
		{
			public int Boxes;

			public float Radius;

			public float FirstAngle;

			public float Speed;
		}

		public Ring[] Rings;

		public mg_pl_Effect SpinOutPrefab;

		public Vector2 FightPosition = new Vector2(250f, -940f);

		public float LateDrop = 800f;

		private const int INTRO_SLOW = 72;

		private const int INTRO_MUSIC = 96;

		private const int INTRO_PLAY = 240;

		private const int INTRO_END = 336;

		private const double WALK = 300.0;

		private int m_time;

		private bool m_fighting;

		private double m_turn;

		protected override void TickBoss(double _speed)
		{
			m_time++;
			if (!m_fighting)
			{
				TickIntro();
			}
			if (CheckBlow())
			{
				PushBoxes();
				if (base.HitPoints < 2)
				{
					Explode();
					return;
				}
			}
			m_turn += _speed;
			TurnBoxes();
			MoveToTarget(_speed);
			if (m_fighting)
			{
				Patrol(WALK);
			}
		}

		private void TickIntro()
		{
			base.TargetX += 10.0;
			switch (m_time)
			{
			case 1:
				MoveTo(base.TargetX, base.TargetY);
				World.InCutscene = true;
				base.Player.MotionX = 0.0;
				base.Player.MoveTo(base.Player.StartX, base.Player.Y);
				break;
			case INTRO_SLOW:
				BeginIntro();
				World.Audio.SetMusic(mg_pl_EMusic.NONE);
				break;
			case INTRO_MUSIC:
				World.Audio.SetMusic(mg_pl_EMusic.BOSS);
				break;
			case INTRO_PLAY:
				EndIntro();
				break;
			case INTRO_END:
				m_fighting = true;
				base.TargetX = FightPosition.x;
				base.TargetY = FightPosition.y;
				base.StartX = base.TargetX;
				base.StartY = base.TargetY;
				break;
			}
		}

		private double GetAngle(Ring _ring, int _box)
		{
			return (double)_ring.FirstAngle + (double)_box * 360.0 / (double)_ring.Boxes + (double)_ring.Speed * m_turn;
		}

		private void TurnBoxes()
		{
			int num = 0;
			foreach (Ring ring in Rings)
			{
				for (int i = 0; i < ring.Boxes && num < World.Plants.Count; i++)
				{
					double angle = GetAngle(ring, i);
					mg_pl_Plant mg_pl_Plant = World.Plants[num++];
					mg_pl_Plant.HomeX = base.X + mg_pl_Math.MotionX(angle, ring.Radius);
					mg_pl_Plant.HomeY = base.Y + mg_pl_Math.MotionY(angle, ring.Radius);
				}
			}
		}

		private void PushBoxes()
		{
			int num = 0;
			foreach (Ring ring in Rings)
			{
				for (int i = 0; i < ring.Boxes && num < World.Plants.Count; i++)
				{
					double angle = GetAngle(ring, i);
					mg_pl_Plant mg_pl_Plant = World.Plants[num++];
					mg_pl_Plant.MotionX = mg_pl_Math.MotionX(angle, 50.0);
					mg_pl_Plant.MotionY = mg_pl_Math.MotionY(angle, 50.0);
					mg_pl_Plant.IsShrinking = base.HitPoints < 2;
				}
			}
		}

		private void Explode()
		{
			World.View.Follow(World.Effects.Spawn(SpinOutPrefab, base.X, base.Y), 54);
			foreach (mg_pl_Level.LatePath item in World.Level.AfterBoss)
			{
				item.Item.MoveTo(item.Position.x, item.Position.y - LateDrop);
				mg_pl_Body mg_pl_Body = item.Item as mg_pl_Body;
				if (mg_pl_Body != null)
				{
					mg_pl_Body.HomeX = item.Position.x;
					mg_pl_Body.HomeY = item.Position.y;
				}
			}
			base.Player.SetMotion(0.0, -27.0);
			IsAlive = false;
			Remove();
		}
	}
}
