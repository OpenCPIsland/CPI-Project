using System;
using UnityEngine;
using UnityEngine.UI;

namespace CardJitsu
{
	public class mg_cj_BattleActor : MonoBehaviour
	{
		[Serializable]
		public class Cue
		{
			public float Time;

			public mg_cj_ESound Sound;

			public AudioClip Clip;
		}

		public mg_cj_Anim Anim;

		public Image[] BodyImages;

		public Image[] BeltImages;

		public GameObject[] BeltParts;

		public GameObject[] SenseiParts;

		public Cue[] Sounds;

		private int m_nextSound;

		public void Show(mg_cj_Look _look)
		{
			foreach (Image image in BodyImages)
			{
				image.color = _look.Color;
			}
			foreach (Image image2 in BeltImages)
			{
				image2.color = _look.BeltColor;
			}
			foreach (GameObject part in BeltParts)
			{
				part.SetActive(_look.HasBelt && !_look.IsSensei);
			}
			foreach (GameObject part2 in SenseiParts)
			{
				part2.SetActive(_look.IsSensei);
			}
			m_nextSound = 0;
			Anim.Restart();
		}

		public void Tick(float _deltaTime, mg_cj_Audio _audio)
		{
			Anim.Tick(_deltaTime);
			while (m_nextSound < Sounds.Length && Anim.Time >= Sounds[m_nextSound].Time)
			{
				if (_audio != null && Sounds[m_nextSound].Clip != null)
				{
					_audio.PlayClip(Sounds[m_nextSound].Clip);
				}
				else if (_audio != null)
				{
					_audio.Play(Sounds[m_nextSound].Sound);
				}
				m_nextSound++;
			}
		}
	}
}
