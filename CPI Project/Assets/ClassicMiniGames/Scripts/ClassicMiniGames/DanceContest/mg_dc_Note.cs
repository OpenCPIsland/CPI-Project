using UnityEngine;

namespace DanceContest
{
	public class mg_dc_Note
	{
		public readonly mg_dc_EArrow Arrow;

		public readonly float Time;

		public readonly float Length;

		private float m_pressTime;

		private float m_releaseTime;

		public bool IsPressed
		{
			get;
			private set;
		}

		public bool IsReleased
		{
			get;
			private set;
		}

		public bool IsMissed
		{
			get;
			set;
		}

		public bool HasBonus
		{
			get;
			set;
		}

		public mg_dc_EResult Result
		{
			get;
			private set;
		}

		public mg_dc_NoteView View
		{
			get;
			set;
		}

		public float HoldTime
		{
			get
			{
				return IsReleased ? Mathf.Min(m_releaseTime - m_pressTime, Length) : 0f;
			}
		}

		public mg_dc_Note(mg_dc_EArrow _arrow, float _time, float _length)
		{
			Arrow = _arrow;
			Time = _time;
			Length = _length;
		}

		public void Press(float _time, mg_dc_EResult _result)
		{
			IsPressed = true;
			m_pressTime = _time;
			Result = _result;
			HasBonus = Length > 0f;
			if (View != null)
			{
				View.ShowPressed();
			}
		}

		public void Release(float _time)
		{
			IsReleased = true;
			m_releaseTime = _time;
			if (View != null)
			{
				View.ShowReleased();
			}
		}

		public float GetHoldLeft(float _time)
		{
			return m_pressTime + Length - _time;
		}
	}
}
