using System;
using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_BossAnvil : mg_pl_Boss
	{
		public Vector2 IntroStart = new Vector2(2020f, -1740f);

		public Vector2[] IntroPath;

		public Vector2[] Path;

		public float ArmLength = 200f;

		public float AnvilRadius = 120f;

		private const int INTRO_SLOW = 72;

		private const int INTRO_MUSIC = 96;

		private const int INTRO_PLAY = 240;

		private const int INTRO_END = 336;

		private const int CHASE_FRAMES = 120;

		private const double REACHED = 100.0;

		private int m_time;

		private bool m_fighting;

		private Vector2[] m_path;

		private int m_point = -1;

		private bool m_moving;

		private bool m_forward = true;

		private bool m_attacking = true;

		private int m_attackEnd = -1;

		private bool m_chasing;

		private int m_chaseStart;

		private double m_armMotion;

		private double m_armAngle;

		private double m_armTurn;

		private double m_anvilX;

		private double m_anvilY;

		public override void Setup(mg_pl_World _world)
		{
			base.Setup(_world);
			MoveTo(IntroStart.x, IntroStart.y);
			m_path = IntroPath;
		}

		protected override void TickBoss(double _speed)
		{
			m_time++;
			if (!m_fighting)
			{
				TickIntro();
			}
			CheckBlow();
			Fall();
			if (base.IsAlive)
			{
				FollowPath();
				if (m_fighting)
				{
					Chase();
				}
			}
			else
			{
				m_attacking = false;
			}
			MoveToTarget(_speed);
			SwingArm();
			if (base.IsAlive && base.IsCollidable)
			{
				HitWithAnvil();
			}
		}

		private void TickIntro()
		{
			switch (m_time)
			{
			case 1:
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
				m_point = 0;
				SetTarget(IntroPath[0]);
				m_path = Path;
				m_attacking = false;
				break;
			}
		}

		private void SetTarget(Vector2 _point)
		{
			base.TargetX = _point.x;
			base.TargetY = _point.y;
		}

		private void FollowPath()
		{
			if (m_moving)
			{
				m_moving = mg_pl_Math.Distance(base.X, base.Y, base.TargetX, base.TargetY) >= REACHED;
				return;
			}
			m_point = Neighbor(m_forward ? 1 : (-1));
			if (m_point == m_attackEnd)
			{
				m_attacking = false;
			}
			SetTarget(m_path[m_point]);
			m_moving = true;
		}

		private int Neighbor(int _step)
		{
			return (Math.Max(m_point, (_step > 0) ? (-1) : 0) + _step + m_path.Length) % m_path.Length;
		}

		private void Chase()
		{
			double num = DistanceTo(base.Player);
			base.MoveSpeed = (num > 1500.0) ? 0.02 : ((num > 1000.0) ? 0.01 : ((num > 600.0) ? 0.006 : 0.003));
			if (!base.Player.IsAlive)
			{
				m_attacking = true;
				m_attackEnd = m_point;
			}
			if (m_chasing)
			{
				if (m_chaseStart + CHASE_FRAMES < m_time)
				{
					m_chasing = false;
				}
				m_forward = PlayerDistance(Neighbor(1)) < PlayerDistance(Neighbor(-1));
			}
		}

		private double PlayerDistance(int _point)
		{
			return mg_pl_Math.Distance(m_path[_point].x, m_path[_point].y, base.Player.X, base.Player.Y);
		}

		private void SwingArm()
		{
			if (m_attacking)
			{
				m_armMotion += (base.MotionX > 0.0) ? 4.0 : (-4.0);
			}
			m_armMotion += base.MotionX / 10.0;
			m_armTurn += Math.Abs(m_armMotion);
			if (m_armTurn > 360.0)
			{
				m_armTurn = 0.0;
				if (Math.Abs(m_armMotion) > 10.0)
				{
					PlaySwing();
				}
			}
			if (!m_attacking)
			{
				m_armMotion -= m_armAngle / 10.0;
			}
			m_armMotion *= 0.9;
			m_armAngle = (m_armAngle + m_armMotion) % 360.0;
			mg_pl_Clip mg_pl_Clip = Art.Find("arm");
			if (mg_pl_Clip != null)
			{
				mg_pl_Clip.Rotation = m_armAngle + 90.0;
			}
		}

		private void PlaySwing()
		{
			double num = DistanceTo(base.Player);
			mg_pl_ESound sound = (num < 400.0) ? mg_pl_ESound.SWING : ((base.Player.X > base.X) ? mg_pl_ESound.SWING_LEFT : mg_pl_ESound.SWING_RIGHT);
			World.Audio.PlayFrom(sound, (num < 500.0) ? 0 : ((int)(num / 100.0) - 4));
		}

		private void HitWithAnvil()
		{
			double anvilX = m_anvilX;
			double anvilY = m_anvilY;
			m_anvilX = base.X + mg_pl_Math.MotionX(m_armAngle + 90.0, ArmLength);
			m_anvilY = base.Y + mg_pl_Math.MotionY(m_armAngle + 90.0, ArmLength);
			double angle = mg_pl_Math.Angle(anvilX, anvilY, m_anvilX, m_anvilY);
			double _x;
			double _y;
			foreach (mg_pl_SodaBalloon balloon in World.Balloons)
			{
				if (GetPush(balloon.X, balloon.Y, 50.0, angle, out _x, out _y))
				{
					balloon.Knock(_x, _y);
				}
			}
			if (!base.Player.InCannon && GetPush(base.Player.X, base.Player.Y, 25.0, angle, out _x, out _y))
			{
				base.Player.SetMotion(_x, _y);
				World.Audio.Play(mg_pl_ESound.BOSS_ANVIL, 1f);
			}
		}

		private bool GetPush(double _x, double _y, double _strength, double _swing, out double _pushX, out double _pushY)
		{
			_pushX = 0.0;
			_pushY = 0.0;
			if (mg_pl_Math.Distance(m_anvilX, m_anvilY, _x, _y) >= (double)AnvilRadius || (!m_attacking && _y <= m_anvilY - 50.0))
			{
				return false;
			}
			double angle = mg_pl_Math.Angle(m_anvilX, m_anvilY, _x, _y);
			_pushX = mg_pl_Math.MotionX(angle, _strength);
			_pushY = mg_pl_Math.MotionY(angle, _strength);
			if (m_attacking)
			{
				_pushX += mg_pl_Math.MotionX(_swing, _strength * 2.0);
				_pushY += mg_pl_Math.MotionY(_swing, _strength * 2.0);
			}
			return true;
		}

		protected override void Recover()
		{
			base.Recover();
			if (base.HitPoints <= 0)
			{
				World.Finish.HasBox = true;
				return;
			}
			m_chasing = true;
			m_chaseStart = m_time;
			m_attacking = true;
			m_attackEnd = m_point;
		}
	}
}
