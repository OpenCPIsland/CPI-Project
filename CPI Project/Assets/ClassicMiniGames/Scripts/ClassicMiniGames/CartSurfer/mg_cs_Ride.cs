using UnityEngine;

namespace CartSurfer
{
	public class mg_cs_Ride
	{
		private readonly mg_cs_Config m_config;

		private readonly mg_cs_TrackView m_track;

		private readonly mg_cs_CartView m_cart;

		private readonly mg_cs_Hud m_hud;

		private readonly mg_cs_Input m_input;

		private mg_cs_ETrack[] m_mine;

		private int m_segment;

		private int m_safeSegment;

		private int m_lives;

		private bool m_corner;

		private bool m_crashed;

		private bool m_ending;

		private int m_waitFrames;

		private mg_cs_EKey m_key;

		private mg_cs_EStance m_stance;

		private mg_cs_EMove m_move;

		private int m_moveFrames;

		private int m_bonus;

		private mg_cs_ETrick m_trick;

		private mg_cs_ETrick m_lastTrick;

		public int Score
		{
			get;
			private set;
		}

		public bool IsRiding
		{
			get;
			private set;
		}

		public bool HasFinished
		{
			get;
			private set;
		}

		public mg_cs_Ride(mg_cs_ScreenView _view, mg_cs_Input _input)
		{
			m_config = _view.Config;
			m_track = _view.Track;
			m_cart = _view.Cart;
			m_hud = _view.Hud;
			m_input = _input;
		}

		public void Begin()
		{
			m_mine = m_config.Mines[Random.Range(0, m_config.Mines.Length)].Track;
			m_safeSegment = 0;
			m_lives = m_config.Lives;
			m_ending = false;
			Score = 0;
			HasFinished = false;
			IsRiding = true;
			m_track.Clear();
			m_cart.Clear();
			m_cart.gameObject.SetActive(true);
			m_hud.Begin();
			m_hud.SetLives(m_lives);
			StartLife();
		}

		public void Stop()
		{
			IsRiding = false;
		}

		public void Tick()
		{
			if (!m_crashed && !m_ending)
			{
				CheckBalance();
			}
			StepTrack();
			StepCart();
			m_hud.Step(Score, m_input.Device);
			if (!m_crashed && !m_ending)
			{
				return;
			}
			m_waitFrames--;
			if (m_waitFrames != 0)
			{
				return;
			}
			if (m_ending)
			{
				IsRiding = false;
			}
			else
			{
				m_hud.Restart.Show(m_input.Device);
			}
		}

		public void Continue()
		{
			if (m_crashed && !m_ending && m_waitFrames <= 0)
			{
				m_hud.Restart.Leave();
				StartLife();
			}
		}

		public void KeyDown()
		{
			if (m_crashed || m_ending || m_trick != mg_cs_ETrick.NONE)
			{
				return;
			}
			mg_cs_EKey heldKey = m_input.HeldKey;
			if (heldKey != mg_cs_EKey.NONE)
			{
				m_key = heldKey;
			}
			switch (m_stance)
			{
			case mg_cs_EStance.SURFING:
				Surf();
				break;
			case mg_cs_EStance.WHEELIE:
				Wheelie();
				break;
			case mg_cs_EStance.JUMPING:
				Jump();
				break;
			default:
				Sit();
				break;
			}
		}

		public void KeyUp()
		{
			if (m_crashed || m_ending)
			{
				return;
			}
			bool flag = m_move == mg_cs_EMove.GRIND || m_move == mg_cs_EMove.LEAN;
			StopMove();
			if (flag)
			{
				NoStance();
			}
			m_key = mg_cs_EKey.NONE;
		}

		private void StartLife()
		{
			m_corner = false;
			m_crashed = false;
			m_key = mg_cs_EKey.NONE;
			m_bonus = 0;
			m_lastTrick = mg_cs_ETrick.NONE;
			NoStance();
			m_segment = m_safeSegment;
			m_track.Show(m_mine[m_segment]);
			m_cart.Show(mg_cs_ECart.ENTER);
		}

		private void Surf()
		{
			switch (m_key)
			{
			case mg_cs_EKey.LEFT:
				StartMove(mg_cs_EMove.SLIDE, mg_cs_ECart.SLIDE_LEFT);
				break;
			case mg_cs_EKey.RIGHT:
				StartMove(mg_cs_EMove.SLIDE, mg_cs_ECart.SLIDE_RIGHT);
				break;
			case mg_cs_EKey.JUMP:
				StartTrick(mg_cs_ETrick.OLLIE, mg_cs_ECart.OLLIE);
				break;
			case mg_cs_EKey.UP:
				StartTrick(mg_cs_ETrick.HANDSTAND, mg_cs_ECart.HANDSTAND);
				break;
			case mg_cs_EKey.DOWN:
				NoStance();
				break;
			}
		}

		private void Wheelie()
		{
			switch (m_key)
			{
			case mg_cs_EKey.LEFT:
				StartMove(mg_cs_EMove.GRIND, mg_cs_ECart.GRIND_LEFT);
				break;
			case mg_cs_EKey.RIGHT:
				StartMove(mg_cs_EMove.GRIND, mg_cs_ECart.GRIND_RIGHT);
				break;
			case mg_cs_EKey.DOWN:
				StartTrick(mg_cs_ETrick.RUN, mg_cs_ECart.RUN);
				break;
			case mg_cs_EKey.JUMP:
				StartTrick(mg_cs_ETrick.BACKFLIP, mg_cs_ECart.BACKFLIP);
				break;
			case mg_cs_EKey.UP:
				NoStance();
				break;
			}
		}

		private void Jump()
		{
			switch (m_key)
			{
			case mg_cs_EKey.LEFT:
				StartTrick(mg_cs_ETrick.SPIN, mg_cs_ECart.SPIN_LEFT);
				break;
			case mg_cs_EKey.RIGHT:
				StartTrick(mg_cs_ETrick.SPIN, mg_cs_ECart.SPIN_RIGHT);
				break;
			case mg_cs_EKey.UP:
				StartTrick(mg_cs_ETrick.FLAP, mg_cs_ECart.FLAP);
				break;
			case mg_cs_EKey.DOWN:
				StartTrick(mg_cs_ETrick.SLAM, mg_cs_ECart.SLAM);
				break;
			}
		}

		private void Sit()
		{
			switch (m_key)
			{
			case mg_cs_EKey.LEFT:
				StartMove(mg_cs_EMove.LEAN, mg_cs_ECart.LEAN_LEFT);
				break;
			case mg_cs_EKey.RIGHT:
				StartMove(mg_cs_EMove.LEAN, mg_cs_ECart.LEAN_RIGHT);
				break;
			case mg_cs_EKey.UP:
				SetStance(mg_cs_EStance.SURFING, mg_cs_ECart.STAND_UP);
				break;
			case mg_cs_EKey.DOWN:
				SetStance(mg_cs_EStance.WHEELIE, mg_cs_ECart.WHEELIE);
				break;
			case mg_cs_EKey.JUMP:
				SetStance(mg_cs_EStance.JUMPING, mg_cs_ECart.JUMP);
				break;
			}
		}

		private void SetStance(mg_cs_EStance _stance, mg_cs_ECart _cart)
		{
			m_stance = _stance;
			m_cart.Show(_cart);
		}

		private void StartMove(mg_cs_EMove _move, mg_cs_ECart _cart)
		{
			m_move = _move;
			m_cart.Show(_cart);
		}

		private void StartTrick(mg_cs_ETrick _trick, mg_cs_ECart _cart)
		{
			m_trick = _trick;
			m_cart.Show(_cart);
		}

		private void NoStance()
		{
			m_trick = mg_cs_ETrick.NONE;
			m_move = mg_cs_EMove.NONE;
			m_moveFrames = 0;
			m_stance = mg_cs_EStance.NONE;
			m_cart.Show(mg_cs_ECart.SIT);
		}

		private void CheckBalance()
		{
			if (m_corner)
			{
				mg_cs_EKey mg_cs_EKey2 = (m_mine[m_segment] == mg_cs_ETrack.CURVE_RIGHT) ? mg_cs_EKey.RIGHT : mg_cs_EKey.LEFT;
				if (m_trick != mg_cs_ETrick.NONE || m_key != mg_cs_EKey2)
				{
					Crash(mg_cs_ECart.CRASH_MIDDLE);
				}
				return;
			}
			if (m_move == mg_cs_EMove.NONE)
			{
				return;
			}
			m_moveFrames++;
			if (m_moveFrames > m_config.GetMove(m_move).CrashFrames)
			{
				Crash((m_move == mg_cs_EMove.GRIND) ? mg_cs_ECart.CRASH_MIDDLE : ((m_key == mg_cs_EKey.LEFT) ? mg_cs_ECart.CRASH_LEFT : mg_cs_ECart.CRASH_RIGHT));
			}
		}

		private void StepTrack()
		{
			m_track.Step();
			if (m_track.IsCornerStart)
			{
				m_corner = true;
			}
			else if (m_track.IsCornerStop)
			{
				StopCorner();
			}
			if (m_track.IsLastFrame)
			{
				if (m_mine[m_segment] == mg_cs_ETrack.END)
				{
					Finish();
				}
				else
				{
					NextSegment();
				}
			}
		}

		private void StepCart()
		{
			switch (m_cart.Step(m_corner))
			{
			case mg_cs_EEndAction.STOP_TRICK:
				StopTrick();
				break;
			case mg_cs_EEndAction.NO_STANCE:
				NoStance();
				break;
			}
		}

		private void NextSegment()
		{
			if (m_mine[m_segment] == mg_cs_ETrack.STRAIGHT)
			{
				m_safeSegment = m_segment;
			}
			m_segment = m_crashed ? m_safeSegment : (m_segment + 1);
			m_track.Show(m_mine[m_segment]);
		}

		private void StopCorner()
		{
			m_corner = false;
			if (m_crashed)
			{
				return;
			}
			if (m_move == mg_cs_EMove.GRIND || m_move == mg_cs_EMove.SLIDE)
			{
				m_bonus = m_config.CornerPoints;
			}
			else
			{
				AddPoints(m_config.CornerPoints);
			}
		}

		private void StopTrick()
		{
			if (m_trick == mg_cs_ETrick.NONE || m_crashed)
			{
				return;
			}
			mg_cs_Config.TrickScore trick = m_config.GetTrick(m_trick);
			AddPoints((m_lastTrick == m_trick) ? (trick.Points / 2) : trick.Points);
			m_lastTrick = m_trick;
			m_trick = mg_cs_ETrick.NONE;
			m_stance = trick.StanceAfter;
			m_cart.Show((m_stance == mg_cs_EStance.SURFING) ? mg_cs_ECart.SURF : mg_cs_ECart.SIT);
		}

		private void StopMove()
		{
			if (m_move == mg_cs_EMove.NONE)
			{
				return;
			}
			if (m_move != mg_cs_EMove.LEAN && (m_moveFrames > m_config.MinMoveFrames || m_bonus > 0))
			{
				mg_cs_Config.MoveScore move = m_config.GetMove(m_move);
				AddPoints(Mathf.FloorToInt((float)m_moveFrames * move.Points / move.CrashFrames + 0.5f) + m_bonus);
				m_bonus = 0;
			}
			m_move = mg_cs_EMove.NONE;
			m_moveFrames = 0;
			m_cart.Show((m_stance == mg_cs_EStance.SURFING) ? mg_cs_ECart.SURF : mg_cs_ECart.SIT);
		}

		private void AddPoints(int _points)
		{
			Score += _points;
			m_hud.Points.Show(_points);
		}

		private void Crash(mg_cs_ECart _cart)
		{
			m_crashed = true;
			m_lives--;
			m_hud.SetLives(m_lives);
			m_cart.Show(_cart);
			m_ending = m_lives <= 0;
			m_waitFrames = m_ending ? m_config.CrashResultFrames : m_config.RestartFrames;
		}

		private void Finish()
		{
			if (m_ending)
			{
				return;
			}
			m_ending = true;
			HasFinished = true;
			m_waitFrames = m_config.FinishResultFrames;
			m_cart.gameObject.SetActive(false);
			m_hud.Show(false);
		}
	}
}
