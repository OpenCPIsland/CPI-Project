using System;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_WaterBurst : MonoBehaviour
	{
		[Serializable]
		public class Spark
		{
			public mg_cj_Clip Clip;

			public int Row;

			public int Column;
		}

		private const string BURST = "burst";

		public mg_cj_Clip Clip;

		public Spark[] Sparks;

		private bool m_playing;

		public void Init(mg_cj_Audio _audio)
		{
			Clip.Init(_audio);
			Clip.Begin();
			Hide();
		}

		public void Hide()
		{
			foreach (Spark spark in Sparks)
			{
				spark.Clip.SetVisible(false);
			}
		}

		public void Charge(mg_cj_EElement _element, int _row, int _column)
		{
			foreach (Spark spark in Sparks)
			{
				if (spark.Row == _row && spark.Column == _column)
				{
					spark.Clip.SetFirstFrame((int)_element + 1);
					spark.Clip.SetVisible(true);
				}
			}
		}

		public void Play(Vector2 _position)
		{
			((RectTransform)base.transform).anchoredPosition = new Vector2(_position.x, 0f - _position.y);
			Clip.Play(BURST);
			m_playing = true;
		}

		public void Tick()
		{
			Clip.Tick();
			if (m_playing && Clip.CurrentFrame == 1)
			{
				m_playing = false;
				Hide();
			}
		}
	}
}
