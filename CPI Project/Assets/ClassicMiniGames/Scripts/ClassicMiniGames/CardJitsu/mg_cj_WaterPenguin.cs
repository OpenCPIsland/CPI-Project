using System;
using UnityEngine;
using UnityEngine.UI;

namespace CardJitsu
{
	public class mg_cj_WaterPenguin : MonoBehaviour
	{
		[Serializable]
		public class Action
		{
			public mg_cj_EWaterAction Type;

			public string Label;

			public int Frames;

			public mg_cj_EWaterAction Next;
		}

		public mg_cj_Clip Art;

		public Image[] Body;

		public mg_cj_Clip[] Elements;

		public Action[] Actions;

		public Color Shade = Color.white;

		public Vector2 Offset;

		public float JumpSeconds = 0.5f;

		public float LandSeconds = 0.1f;

		public float JumpHeight = 50f;

		public float MaxJumpHeight = 200f;

		public int KickFrame = 12;

		private Action m_action;

		private int m_frame;

		private float m_time;

		private bool m_throws;

		private Vector2 m_from;

		private Func<Vector2> m_target;

		private RectTransform m_goal;

		private bool m_landing;

		public bool IsJumping
		{
			get;
			private set;
		}

		public bool HasKicked
		{
			get
			{
				return m_action.Type == mg_cj_EWaterAction.VICTORY && m_frame >= KickFrame;
			}
		}

		public bool HasCelebrated
		{
			get;
			private set;
		}

		public void Init(mg_cj_Audio _audio, Color _color)
		{
			foreach (Image image in GetComponentsInChildren<Image>(true))
			{
				image.color = new Color(image.color.r * Shade.r, image.color.g * Shade.g, image.color.b * Shade.b, image.color.a);
			}
			foreach (Image image2 in Body)
			{
				image2.color = new Color(_color.r * Shade.r, _color.g * Shade.g, _color.b * Shade.b, 1f);
			}
			Art.Init(_audio);
			Art.Begin();
			Play(mg_cj_EWaterAction.IDLE);
		}

		public void PlaceOn(RectTransform _slot)
		{
			base.transform.SetParent(_slot, false);
			((RectTransform)base.transform).anchoredPosition = new Vector2(Offset.x, 0f - Offset.y);
		}

		public void Summon(mg_cj_EElement _element)
		{
			foreach (mg_cj_Clip clip in Elements)
			{
				clip.SetFirstFrame((int)_element + 1);
			}
			m_throws = false;
			Play(mg_cj_EWaterAction.SUMMON);
		}

		public void Throw(mg_cj_EElement _element)
		{
			if (m_action.Type == mg_cj_EWaterAction.SUMMON || m_action.Type == mg_cj_EWaterAction.SUMMON_IDLE)
			{
				Play(mg_cj_EWaterAction.THROW);
				return;
			}
			Summon(_element);
			m_throws = true;
		}

		public void Idle()
		{
			if (!IsJumping)
			{
				Play(mg_cj_EWaterAction.IDLE);
			}
		}

		public void Fall()
		{
			Play(mg_cj_EWaterAction.FALL);
		}

		public void Celebrate()
		{
			Play(mg_cj_EWaterAction.VICTORY);
		}

		public void JumpTo(RectTransform _layer, Vector2 _from, Func<Vector2> _target, RectTransform _goal)
		{
			base.transform.SetParent(_layer, false);
			m_from = _from + Offset;
			m_target = _target;
			m_goal = _goal;
			m_time = 0f;
			m_landing = false;
			IsJumping = true;
			Play(mg_cj_EWaterAction.JUMP);
			UpdateJump(0f);
		}

		public void UpdateJump(float _deltaTime)
		{
			if (!IsJumping)
			{
				return;
			}
			m_time = Mathf.Min(JumpSeconds, m_time + _deltaTime);
			if (JumpSeconds - m_time <= LandSeconds && !m_landing)
			{
				m_landing = true;
				Play(mg_cj_EWaterAction.LAND);
			}
			float num = m_time / JumpSeconds;
			Vector2 vector = m_target() + Offset;
			Vector2 vector2 = (m_from + vector) * 0.5f;
			vector2.y -= Mathf.Clamp(JumpHeight + Vector2.Distance(m_from, vector) * 0.5f, JumpHeight, MaxJumpHeight);
			Vector2 vector3 = (1f - num) * (1f - num) * m_from + 2f * num * (1f - num) * vector2 + num * num * vector;
			((RectTransform)base.transform).anchoredPosition = new Vector2(vector3.x, 0f - vector3.y);
			if (num >= 1f)
			{
				IsJumping = false;
				PlaceOn(m_goal);
			}
		}

		public void Tick()
		{
			m_frame++;
			if (m_frame >= m_action.Frames)
			{
				Finish();
			}
			else
			{
				Art.Tick();
			}
		}

		private void Finish()
		{
			if (m_action.Type == mg_cj_EWaterAction.VICTORY)
			{
				HasCelebrated = true;
				m_frame = m_action.Frames;
				return;
			}
			if (m_action.Type == mg_cj_EWaterAction.SUMMON && m_throws)
			{
				m_throws = false;
				Play(mg_cj_EWaterAction.THROW);
				return;
			}
			Play(m_action.Next);
		}

		private void Play(mg_cj_EWaterAction _action)
		{
			m_action = Array.Find(Actions, (Action action) => action.Type == _action);
			m_frame = 0;
			Art.PlayChildren(m_action.Label);
		}
	}
}
