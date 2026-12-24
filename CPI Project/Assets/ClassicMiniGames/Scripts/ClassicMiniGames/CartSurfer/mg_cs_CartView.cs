using System;
using UnityEngine;
using UnityEngine.UI;

namespace CartSurfer
{
	public class mg_cs_CartView : MonoBehaviour
	{
		[Serializable]
		public class State
		{
			public mg_cs_ECart Cart;

			public mg_cs_Anim Anim;

			public Vector2 Position;

			public bool Mirrored;

			public int SoundFrame;

			public mg_cs_ESound Sound;

			public int EndFrame;

			public mg_cs_EEndAction EndAction;

			public int CornerFrame;

			public int CornerLoopFrame;
		}

		public State[] States;

		public Image[] BodyImages;

		public GameObject[] Puffles;

		private State m_state;

		private mg_cs_Audio m_audio;

		public void Init(mg_cs_Audio _audio, Color _color, bool _puffle)
		{
			m_audio = _audio;
			foreach (Image bodyImage in BodyImages)
			{
				bodyImage.color = _color;
			}
			SetPuffle(_puffle);
		}

		public void SetPuffle(bool _puffle)
		{
			foreach (GameObject puffle in Puffles)
			{
				puffle.SetActive(_puffle);
			}
		}

		public void Clear()
		{
			m_state = null;
		}

		public void Show(mg_cs_ECart _cart)
		{
			if (m_state != null && m_state.Cart == _cart)
			{
				return;
			}
			m_state = Array.Find(States, (State _state) => _state.Cart == _cart);
			foreach (State state in States)
			{
				if (state.Anim != m_state.Anim)
				{
					state.Anim.gameObject.SetActive(false);
				}
			}
			RectTransform rectTransform = (RectTransform)m_state.Anim.transform;
			rectTransform.anchoredPosition = m_state.Position;
			rectTransform.localScale = new Vector3(m_state.Mirrored ? (-1f) : 1f, 1f, 1f);
			m_state.Anim.gameObject.SetActive(true);
			m_state.Anim.Play();
		}

		public mg_cs_EEndAction Step(bool _corner)
		{
			mg_cs_Anim anim = m_state.Anim;
			anim.Step();
			int num = anim.Frame + 1;
			if (num == m_state.SoundFrame)
			{
				m_audio.Play(m_state.Sound);
			}
			if (_corner && num == m_state.CornerFrame)
			{
				anim.GoTo(m_state.CornerLoopFrame - 1);
			}
			return (num == m_state.EndFrame) ? m_state.EndAction : mg_cs_EEndAction.NONE;
		}
	}
}
