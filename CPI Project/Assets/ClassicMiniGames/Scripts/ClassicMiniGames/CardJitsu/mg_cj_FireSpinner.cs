using System;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_FireSpinner : MonoBehaviour
	{
		[Serializable]
		public class Tablet
		{
			public mg_cj_Clip Clip;

			public mg_cj_Clip[] Numbers;

			public mg_cj_Clip[] Flames;

			public mg_cj_Button Button;
		}

		private const string RISE = "rise";

		private const string FLIP = "flip";

		private const string SINK = "sink";

		private const int FLIP_START = 4;

		public mg_cj_Clip Clip;

		public int RiseFrame;

		public Tablet[] Tablets;

		public AudioClip FlareSound;

		private mg_cj_Audio m_audio;

		private bool m_sinking;

		public bool IsUp
		{
			get
			{
				return Clip.CurrentFrame >= RiseFrame;
			}
		}

		public bool IsFlipped
		{
			get
			{
				return Array.TrueForAll(Tablets, (Tablet tablet) => tablet.Clip.IsDone);
			}
		}

		public void Init(mg_cj_Audio _audio)
		{
			m_audio = _audio;
			Clip.Init(_audio);
			base.gameObject.SetActive(false);
		}

		public void Rise()
		{
			m_sinking = false;
			base.gameObject.SetActive(true);
			SetChoosing(false);
			Clip.End();
			Clip.Play(RISE);
		}

		public void SetChoosing(bool _choosing)
		{
			foreach (Tablet tablet in Tablets)
			{
				tablet.Button.gameObject.SetActive(_choosing);
			}
		}

		public void Flip(int _tablet, int _number)
		{
			SetChoosing(false);
			Clip.Stop(FLIP);
			for (int i = 0; i < Tablets.Length; i++)
			{
				Tablet tablet = Tablets[(_tablet + i) % Tablets.Length];
				foreach (mg_cj_Clip number in tablet.Numbers)
				{
					number.SetFirstFrame((_number - 1 + i) % Tablets.Length + 1);
				}
				foreach (mg_cj_Clip flame in tablet.Flames)
				{
					flame.SetVisible(i == 0);
				}
				tablet.Clip.Play(FLIP_START);
			}
			m_audio.PlayClip(FlareSound, 1f);
		}

		public void Sink()
		{
			if (base.gameObject.activeSelf && !m_sinking)
			{
				m_sinking = true;
				SetChoosing(false);
				Clip.Play(SINK);
			}
		}

		public void Tick()
		{
			if (!base.gameObject.activeSelf)
			{
				return;
			}
			Clip.Tick();
			if (m_sinking && Clip.IsDone)
			{
				Clip.End();
				base.gameObject.SetActive(false);
			}
		}
	}
}
