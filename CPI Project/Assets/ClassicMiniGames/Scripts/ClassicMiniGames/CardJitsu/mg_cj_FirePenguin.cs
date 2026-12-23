using UnityEngine;
using UnityEngine.UI;

namespace CardJitsu
{
	public class mg_cj_FirePenguin : MonoBehaviour
	{
		private const string IDLE = "idle_react";

		private const string AIR = "jump_land";

		private const string JUMP = "jump";

		private const string LAND = "land";

		private const string START = "start";

		private const string REACT = "react";

		private const float LAND_AT = 0.8f;

		private const float LONG_JUMP = 240f;

		private const float JUMP_BASE = 50f;

		private const float JUMP_MAX = 200f;

		private static readonly Vector2 CENTER = new Vector2(380f, 240f);

		public mg_cj_Clip Clip;

		public mg_cj_Clip IdleArt;

		public mg_cj_Clip JumpArt;

		public Image[] Body;

		public Image Highlight;

		public float ShortStep = 0.1f;

		public float LongStep = 0.08f;

		[Range(0f, 1f)]
		public float IdleHighlight = 0.75f;

		private Vector2 m_position;

		private Vector2 m_start;

		private Vector2 m_end;

		private Vector2 m_top;

		private Vector2 m_lookAt;

		private float m_time;

		private float m_step;

		private bool m_reacts;

		private bool m_landing;

		public Vector2 Position
		{
			get
			{
				return m_position;
			}
		}

		public bool IsJumping
		{
			get;
			private set;
		}

		public void Init(mg_cj_Audio _audio, Color _color, Vector2 _position)
		{
			foreach (Image image in Body)
			{
				image.color = _color;
			}
			Clip.Init(_audio);
			Clip.Begin();
			m_lookAt = CENTER;
			Place(_position);
			Look();
		}

		public void ShowHighlight(Color _color, bool _active)
		{
			_color.a = _active ? 1f : IdleHighlight;
			Highlight.color = _color;
		}

		public void JumpTo(Vector2 _position, Vector2? _friend, bool _reacts)
		{
			m_lookAt = _friend ?? CENTER;
			m_reacts = _reacts;
			m_start = m_position;
			m_end = _position;
			Look();
			float num = Vector2.Distance(m_start, m_end);
			m_top = (m_start + m_end) * 0.5f;
			m_top.y -= Mathf.Clamp(JUMP_BASE + num * 0.5f, JUMP_BASE, JUMP_MAX);
			m_step = (num > LONG_JUMP) ? LongStep : ShortStep;
			m_time = 0f;
			m_landing = false;
			IsJumping = true;
			Highlight.enabled = false;
			Clip.Stop(AIR);
			JumpArt.PlayChildren(JUMP);
		}

		public void Tick()
		{
			Clip.Tick();
			if (!IsJumping)
			{
				return;
			}
			m_time = Mathf.Min(1f, m_time + m_step);
			if (m_time >= LAND_AT && !m_landing)
			{
				m_landing = true;
				JumpArt.PlayChildren(LAND);
			}
			float num = 1f - m_time;
			Place(num * num * m_start + 2f * num * m_time * m_top + m_time * m_time * m_end);
			if (m_time >= 1f)
			{
				IsJumping = false;
				Highlight.enabled = true;
				Clip.Stop(IDLE);
				IdleArt.PlayChildren(m_reacts ? REACT : START);
			}
			Look();
		}

		private void Place(Vector2 _position)
		{
			m_position = _position;
			((RectTransform)base.transform).anchoredPosition = new Vector2(_position.x, 0f - _position.y);
		}

		private void Look()
		{
			base.transform.localScale = new Vector3((m_position.x < m_lookAt.x) ? 1f : (-1f), 1f, 1f);
		}
	}
}
