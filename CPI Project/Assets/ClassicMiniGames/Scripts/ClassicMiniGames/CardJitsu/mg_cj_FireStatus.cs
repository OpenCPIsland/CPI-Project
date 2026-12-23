using TMPro;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_FireStatus : MonoBehaviour
	{
		public mg_cj_Clip Clip;

		public TextMeshProUGUI[] Texts;

		public bool IsDone
		{
			get
			{
				return !base.gameObject.activeSelf;
			}
		}

		public void Show(string _text)
		{
			foreach (TextMeshProUGUI text in Texts)
			{
				text.text = _text;
			}
			base.gameObject.SetActive(true);
			Clip.End();
			Clip.Begin();
		}

		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		public void Tick()
		{
			if (!base.gameObject.activeSelf)
			{
				return;
			}
			if (Clip.IsDone)
			{
				Hide();
			}
			else
			{
				Clip.Tick();
			}
		}
	}
}
