using UnityEngine;

namespace PuffleRescue
{
	public class mg_pres_SpriteAnim : MonoBehaviour
	{
		private SpriteRenderer m_renderer;

		private mg_pres_ThemeArt.Clip m_clip;

		private float m_time;

		private bool m_done;

		private int m_frame = -1;

		internal string ClipName
		{
			get
			{
				return (m_clip != null) ? m_clip.Name : null;
			}
		}

		internal bool IsDone
		{
			get
			{
				return m_clip == null || m_done;
			}
		}

		internal float NormalizedTime
		{
			get
			{
				if (m_clip == null || m_clip.Length <= 0f)
				{
					return 0f;
				}
				return m_time / m_clip.Length;
			}
		}

		internal SpriteRenderer Renderer
		{
			get
			{
				if (m_renderer == null)
				{
					m_renderer = GetComponent<SpriteRenderer>();
				}
				return m_renderer;
			}
		}

		internal float Speed { get; set; } = 1f;

		internal void Play(string _clip, float _normalizedTime = 0f)
		{
			mg_pres_ThemeArt.Clip clip = mg_pres_ThemeArt.GetClip(_clip);
			m_clip = clip;
			m_done = false;
			m_frame = -1;
			if (clip == null)
			{
				Renderer.sprite = null;
				return;
			}
			m_time = Mathf.Clamp01(_normalizedTime) * clip.Length;
			if (clip.Loop && clip.Length > 0f)
			{
				m_time %= clip.Length;
			}
			Apply();
		}

		internal void PlayIfNew(string _clip)
		{
			if (ClipName != _clip)
			{
				Play(_clip);
			}
		}

		internal void Hide()
		{
			m_clip = null;
			m_done = true;
			m_frame = -1;
			Renderer.sprite = null;
		}

		private void Update()
		{
			if (m_clip == null || m_done)
			{
				return;
			}
			m_time += Time.deltaTime * Speed;
			if (m_time >= m_clip.Length)
			{
				if (m_clip.Loop && m_clip.Length > 0f)
				{
					m_time %= m_clip.Length;
				}
				else
				{
					m_time = m_clip.Length;
					m_done = true;
				}
			}
			Apply();
		}

		private void Apply()
		{
			int num = m_clip.FrameAt(m_time);
			if (num != m_frame)
			{
				m_frame = num;
				Renderer.sprite = m_clip.Sprites[num];
			}
		}
	}
}
