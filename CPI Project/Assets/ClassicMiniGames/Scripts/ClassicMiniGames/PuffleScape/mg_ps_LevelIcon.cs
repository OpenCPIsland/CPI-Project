using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PuffleScape
{
	public class mg_ps_LevelIcon : MonoBehaviour
	{
		public Button Button;

		public GameObject Unlocked;

		public GameObject Locked;

		public TextMeshProUGUI[] Numbers;

		public GameObject[] EmptyPuffleOs;

		public GameObject[] FullPuffleOs;

		public GameObject EmptyBunch;

		public GameObject FullBunch;

		public int Level
		{
			get;
			private set;
		}

		public bool IsExtreme
		{
			get;
			private set;
		}

		public void Setup(int _level, bool _extreme)
		{
			Level = _level;
			IsExtreme = _extreme;
			foreach (TextMeshProUGUI number in Numbers)
			{
				number.text = (_level + 1).ToString();
			}
		}

		public void Refresh(mg_ps_Config _config, mg_ps_Progress _progress)
		{
			bool flag = _progress.IsUnlocked(Level, IsExtreme);
			mg_ps_Progress.Score score = _progress.GetScore(Level, IsExtreme);
			Button.interactable = flag;
			Unlocked.SetActive(flag);
			Locked.SetActive(!flag);
			for (int i = 0; i < EmptyPuffleOs.Length; i++)
			{
				bool flag2 = i < _config.Levels[Level].PuffleOs;
				EmptyPuffleOs[i].SetActive(flag2 && i >= score.PuffleOs);
				FullPuffleOs[i].SetActive(flag2 && i < score.PuffleOs);
			}
			if (EmptyBunch != null)
			{
				EmptyBunch.SetActive(!score.Bunch);
				FullBunch.SetActive(score.Bunch);
			}
		}
	}
}
