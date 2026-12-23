using UnityEngine;

namespace SmoothieSmashClassic
{
	public class mg_sc_Player : mg_sc_Actor
	{
		private const double PUSH = 3.2;

		private const double SIDE_DRAG = 0.8;

		private const double DRAG = 0.98;

		private const double LEFT_WALL = -76.0;

		private const double RIGHT_WALL = 836.0;

		private const double CRASH_Y = 1000.0;

		private const double RESPAWN_Y = 4000.0;

		private const double SQUASH_STEP = 0.05;

		private static readonly string[] s_moveLabels = new string[3] { "jump", "air", "fall" };

		private static readonly string[] s_poseLabels = new string[8] { "airNORMAL", "airNtoU", "airUP", "airUtoN", "airNtoD", "airDOWN", "airDtoN", "hurt" };

		public mg_sc_Clip Art;

		public mg_sc_Skin Skin;

		public RectTransform Facing;

		private mg_sc_Input m_input;

		private mg_sc_EMove m_move;

		private mg_sc_EPose m_pose;

		private bool m_moveChanged;

		private bool m_poseChanged;

		private bool m_crashed;

		private double m_motionX;

		private double m_zoom;

		public double MotionY
		{
			get;
			private set;
		}

		public bool IsFalling
		{
			get
			{
				return m_move == mg_sc_EMove.FALL;
			}
		}

		public void Init(mg_sc_World _world, mg_sc_Input _input, Color _color)
		{
			m_input = _input;
			Skin.SetColor(_color);
			Place(_world, 500.0, 300.0);
			Face(1);
			m_crashed = false;
			m_motionX = 30.0;
			MotionY = -26.0;
			m_zoom = 0.0;
			Art.Begin();
			SetMove(mg_sc_EMove.AIR, mg_sc_EPose.NORMAL);
			Animate();
		}

		private void Face(int _side)
		{
			Facing.localScale = new Vector3(_side, 1f, 1f);
		}

		private void SetMove(mg_sc_EMove _move)
		{
			m_move = _move;
			m_moveChanged = true;
		}

		private void SetMove(mg_sc_EMove _move, mg_sc_EPose _pose)
		{
			SetMove(_move);
			SetPose(_pose);
		}

		private void SetPose(mg_sc_EPose _pose)
		{
			m_pose = _pose;
			m_poseChanged = true;
		}

		public override void TickArt()
		{
			Art.Tick();
		}

		public override void Tick()
		{
			MotionY += IsFalling ? 4.0 : 1.0;
			if (m_input.Up)
			{
				Rise();
			}
			else if (m_input.Down)
			{
				Dive();
			}
			if (m_input.Left)
			{
				Face(-1);
				m_motionX -= PUSH;
			}
			if (m_input.Right)
			{
				Face(1);
				m_motionX += PUSH;
			}
			m_motionX *= SIDE_DRAG;
			if (!IsFalling)
			{
				MotionY *= DRAG;
			}
			m_zoom *= DRAG;
			X += m_motionX;
			Y += MotionY;
			if (IsFalling)
			{
				ScaleX += m_zoom;
				ScaleY = ScaleX;
			}
			if (Y > World.GroundY && m_move == mg_sc_EMove.AIR)
			{
				Y = World.GroundY;
				World.Slam();
			}
			if (Y > RESPAWN_Y)
			{
				if (IsFalling)
				{
					Respawn();
				}
			}
			else if (Y > CRASH_Y && !m_crashed)
			{
				m_crashed = true;
				World.FallOff();
			}
			if (X < LEFT_WALL)
			{
				X = LEFT_WALL;
				m_motionX = System.Math.Abs(m_motionX);
			}
			if (X > RIGHT_WALL)
			{
				X = RIGHT_WALL;
				m_motionX = 0.0 - System.Math.Abs(m_motionX);
			}
			if (!m_moveChanged && m_move == mg_sc_EMove.JUMP && Art.IsFinished)
			{
				SetMove(mg_sc_EMove.AIR, mg_sc_EPose.NORMAL);
			}
			Animate();
		}

		private void Rise()
		{
			if (!IsFalling)
			{
				MotionY -= 0.1;
			}
			if (MotionY < 0.0)
			{
				MotionY -= 0.4;
			}
			if (m_move == mg_sc_EMove.JUMP)
			{
				SetMove(mg_sc_EMove.AIR, mg_sc_EPose.NORMAL_TO_UP);
			}
			else if (m_move == mg_sc_EMove.AIR && (m_pose == mg_sc_EPose.NORMAL || m_pose == mg_sc_EPose.UP_TO_NORMAL))
			{
				SetPose(mg_sc_EPose.NORMAL_TO_UP);
			}
		}

		private void Dive()
		{
			if (!IsFalling)
			{
				MotionY += 1.0;
				if (MotionY > 0.0)
				{
					MotionY += 1.0;
				}
			}
			if (m_move == mg_sc_EMove.JUMP)
			{
				SetMove(mg_sc_EMove.AIR, mg_sc_EPose.NORMAL_TO_DOWN);
			}
			else if (m_move == mg_sc_EMove.AIR && (m_pose == mg_sc_EPose.NORMAL || m_pose == mg_sc_EPose.DOWN_TO_NORMAL))
			{
				SetPose(mg_sc_EPose.NORMAL_TO_DOWN);
			}
		}

		private void Animate()
		{
			bool moveChanged = m_moveChanged;
			if (m_moveChanged)
			{
				m_moveChanged = false;
				m_poseChanged = true;
				Art.Goto(s_moveLabels[(int)m_move]);
			}
			ScaleX = Settle(ScaleX);
			ScaleY = Settle(ScaleY);
			if (m_move != mg_sc_EMove.AIR)
			{
				return;
			}
			if (!moveChanged && !m_poseChanged && Art.ActiveChild.IsFinished)
			{
				SetPose(m_input.Up ? Raise(m_pose) : (m_input.Down ? Lower(m_pose) : Relax(m_pose)));
			}
			if (m_poseChanged)
			{
				m_poseChanged = false;
				Art.ActiveChild.Goto(s_poseLabels[(int)m_pose]);
			}
		}

		private static double Settle(double _scale)
		{
			if (System.Math.Abs(_scale - 1.0) <= SQUASH_STEP)
			{
				return 1.0;
			}
			return (_scale < 1.0) ? (_scale + SQUASH_STEP) : (_scale - SQUASH_STEP);
		}

		private static mg_sc_EPose Raise(mg_sc_EPose _pose)
		{
			switch (_pose)
			{
			case mg_sc_EPose.NORMAL_TO_UP:
			case mg_sc_EPose.UP:
				return mg_sc_EPose.UP;
			case mg_sc_EPose.DOWN:
			case mg_sc_EPose.NORMAL_TO_DOWN:
				return mg_sc_EPose.DOWN_TO_NORMAL;
			default:
				return mg_sc_EPose.NORMAL_TO_UP;
			}
		}

		private static mg_sc_EPose Lower(mg_sc_EPose _pose)
		{
			switch (_pose)
			{
			case mg_sc_EPose.NORMAL_TO_DOWN:
			case mg_sc_EPose.DOWN:
				return mg_sc_EPose.DOWN;
			case mg_sc_EPose.UP:
			case mg_sc_EPose.NORMAL_TO_UP:
				return mg_sc_EPose.UP_TO_NORMAL;
			default:
				return mg_sc_EPose.NORMAL_TO_DOWN;
			}
		}

		private static mg_sc_EPose Relax(mg_sc_EPose _pose)
		{
			switch (_pose)
			{
			case mg_sc_EPose.UP:
			case mg_sc_EPose.NORMAL_TO_UP:
				return mg_sc_EPose.UP_TO_NORMAL;
			case mg_sc_EPose.DOWN:
			case mg_sc_EPose.NORMAL_TO_DOWN:
				return mg_sc_EPose.DOWN_TO_NORMAL;
			default:
				return mg_sc_EPose.NORMAL;
			}
		}

		public void Bounce(mg_sc_Item _item)
		{
			ScaleX = 0.7;
			ScaleY = 1.4;
			if (_item.IsHazard)
			{
				SetMove(mg_sc_EMove.AIR, mg_sc_EPose.HURT);
			}
			else if (m_move == mg_sc_EMove.AIR && m_pose == mg_sc_EPose.NORMAL)
			{
				SetMove(mg_sc_EMove.JUMP);
			}
			MotionY = 0.0 - (m_input.Up ? _item.HighBounceSpeed : _item.BounceSpeed);
		}

		public void KnockOff()
		{
			SetMove(mg_sc_EMove.FALL);
			ScaleX = 1.2;
			ScaleY = 0.8;
			MotionY = -30.0;
			m_zoom = 0.1;
		}

		private void Respawn()
		{
			X = 500.0;
			Y = 100.0;
			ScaleX = 1.0;
			ScaleY = 1.0;
			SetMove(mg_sc_EMove.AIR, mg_sc_EPose.NORMAL);
			m_motionX = 0.0;
			MotionY = -10.0;
			m_zoom = 0.0;
			Face(1);
			m_crashed = false;
		}
	}
}
