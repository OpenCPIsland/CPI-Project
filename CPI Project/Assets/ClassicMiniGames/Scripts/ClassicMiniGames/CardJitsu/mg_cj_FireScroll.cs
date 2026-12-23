using System;
using TMPro;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_FireScroll : MonoBehaviour
	{
		[Serializable]
		public class Page
		{
			public GameObject Art;

			public mg_cj_Clip Star;

			public TextMeshProUGUI StarText;

			public string StarToken;

			public mg_cj_Button Button;
		}

		public mg_cj_Clip Clip;

		public RectTransform Window;

		public float[] WindowWidths;

		public Page Win;

		public Page Lose;

		private Page m_page;

		public mg_cj_Button Button
		{
			get
			{
				return m_page.Button;
			}
		}

		public bool IsOpen
		{
			get
			{
				return Clip.CurrentFrame >= WindowWidths.Length;
			}
		}

		public void Open(mg_cj_Audio _audio, bool _won)
		{
			m_page = _won ? Win : Lose;
			base.gameObject.SetActive(true);
			Win.Art.SetActive(_won);
			Lose.Art.SetActive(!_won);
			Win.Star.gameObject.SetActive(_won);
			Lose.Star.gameObject.SetActive(!_won);
			m_page.StarText.text = mg_cj_Text.Get(m_page.StarToken);
			m_page.StarText.enabled = false;
			Clip.Init(_audio);
			m_page.Star.Init(_audio);
			Clip.Begin();
			m_page.Star.Begin();
			Refresh();
		}

		public void Close()
		{
			base.gameObject.SetActive(false);
		}

		public void Tick()
		{
			if (base.gameObject.activeSelf)
			{
				Clip.Tick();
				m_page.Star.Tick();
				Refresh();
			}
		}

		private void Refresh()
		{
			Window.sizeDelta = new Vector2(WindowWidths[Mathf.Min(Clip.CurrentFrame, WindowWidths.Length) - 1], Window.sizeDelta.y);
			m_page.StarText.enabled = m_page.Star.IsDone;
		}
	}
}
