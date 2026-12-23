using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_ResultPopup : MonoBehaviour
	{
		private enum Phase
		{
			NONE,
			PUFFLE_OS,
			TIME,
			REWARD,
			SHRINK
		}

		public Vector2 LevelOffset = new Vector2(40f, 40f);

		private mg_pl_LevelSelect m_menu;

		private mg_pl_Config m_config;

		private mg_pl_Clip m_page;

		private mg_pl_Clip m_popup;

		private mg_pl_Clip m_content;

		private mg_pl_Clip m_level;

		private mg_pl_Result m_result;

		private mg_pl_Progress m_progress;

		private Phase m_phase;

		private Phase m_next;

		private int m_wait;

		private int m_shown;

		private double m_motionX;

		private double m_motionY;

		private double m_motionScale;

		public bool IsRunning
		{
			get;
			private set;
		}

		public void Init(mg_pl_LevelSelect _menu, mg_pl_Config _config)
		{
			m_menu = _menu;
			m_config = _config;
		}

		public void Begin(mg_pl_Clip _page, mg_pl_Clip _level, mg_pl_Result _result, mg_pl_Progress _progress)
		{
			IsRunning = true;
			m_page = _page;
			m_level = _level;
			m_result = _result;
			m_progress = _progress;
			m_shown = 0;
			m_motionX = 0.0;
			m_motionY = 0.0;
			m_motionScale = 0.0;
			m_popup = _page.Child("popup");
			m_popup.GotoAndStop("show");
			_page.Child("fadebox").GotoAndStop("show");
			m_content = m_popup.Find("art.art");
			WaitFor(Phase.PUFFLE_OS, m_config.ResultWaitFrames);
		}

		public void End()
		{
			if (IsRunning)
			{
				IsRunning = false;
				m_popup.GotoAndStop("hide");
				m_page.Child("fadebox").GotoAndStop("hide");
			}
		}

		private void WaitFor(Phase _phase, int _frames)
		{
			m_phase = Phase.NONE;
			m_next = _phase;
			m_wait = _frames;
		}

		public void Tick()
		{
			switch (m_phase)
			{
			case Phase.NONE:
				if (m_wait > 0)
				{
					m_wait--;
				}
				else
				{
					m_phase = m_next;
				}
				break;
			case Phase.PUFFLE_OS:
				CountPuffleOs();
				break;
			case Phase.TIME:
				ShowTime();
				break;
			case Phase.REWARD:
				ShowReward();
				break;
			case Phase.SHRINK:
				Shrink();
				break;
			}
		}

		private mg_pl_Clip OpenBar(string _name, string _label)
		{
			mg_pl_Clip mg_pl_Clip = m_content.Child(_name);
			mg_pl_Clip.GotoAndStop("show");
			mg_pl_Clip.Find("art.art").GotoAndStop(_label);
			return mg_pl_Clip.Child("art");
		}

		private static void ShowRecord(mg_pl_Clip _bar)
		{
			_bar.Find("art.recordtxt").GotoAndStop("show");
		}

		private void CountPuffleOs()
		{
			mg_pl_Clip mg_pl_Clip = OpenBar("statbar1", "currentPuffleOs");
			mg_pl_Clip mg_pl_Clip2 = mg_pl_Clip.Find("art.tallyN");
			mg_pl_Clip2.SetText(m_shown.ToString());
			if (m_shown >= m_result.PuffleOs)
			{
				if (m_result.IsBest)
				{
					ShowRecord(mg_pl_Clip);
				}
				WaitFor((m_progress.IsMastered) ? Phase.TIME : Phase.REWARD, m_config.ResultWaitFrames);
			}
			else if (mg_pl_Clip.CurrentFrame == mg_pl_Clip.Frames)
			{
				m_shown++;
				mg_pl_Clip2.SetText(m_shown.ToString());
				m_content.Child("progressbar").GotoAndStop(Mathf.Max(1, m_shown * 100 / m_result.Total));
			}
		}

		private void ShowTime()
		{
			mg_pl_Clip mg_pl_Clip = OpenBar("statbar2", "currentTime");
			mg_pl_Clip.Find("art.tallyN").SetText(mg_pl_Text.Time(m_result.Seconds, " : "));
			if (m_result.IsBestTime)
			{
				ShowRecord(mg_pl_Clip);
			}
			WaitFor(Phase.REWARD, m_config.ResultWaitFrames);
		}

		private void ShowReward()
		{
			if (!m_progress.HasNewCannonPart)
			{
				WaitFor(Phase.SHRINK, 0);
				return;
			}
			m_content.Child("statbar1").GotoAndStop("hide");
			m_content.Child("statbar2").GotoAndStop("hide");
			m_content.Child("reward").GotoAndStop(m_progress.Reward + 1);
			WaitFor(Phase.SHRINK, m_config.ResultWaitFrames);
		}

		private void Shrink()
		{
			double num = m_level.X + (double)LevelOffset.x;
			double num2 = m_level.Y + (double)LevelOffset.y;
			double num3 = mg_pl_Math.Distance(m_popup.X, m_popup.Y, num, num2);
			double angle = mg_pl_Math.Angle(m_popup.X, m_popup.Y, num, num2);
			m_motionX = (m_motionX + mg_pl_Math.MotionX(angle, num3 / 20.0)) * 0.9;
			m_motionY = (m_motionY + mg_pl_Math.MotionY(angle, num3 / 20.0)) * 0.9;
			m_motionScale = (m_motionScale - 1.0) * 0.9;
			m_popup.SetPosition(m_popup.X + m_motionX, m_popup.Y + m_motionY);
			double num4 = System.Math.Max(10.0, m_popup.XScale + m_motionScale);
			m_popup.XScale = num4;
			m_popup.YScale = num4;
			if (num4 < 20.0 && num3 < 30.0)
			{
				mg_pl_Clip mg_pl_Clip = m_page.Child("levelSplosion");
				mg_pl_Clip.SetPosition(m_level.X, m_level.Y);
				mg_pl_Clip.GotoAndStop("show");
				m_menu.FinishSetup();
			}
		}
	}
}
