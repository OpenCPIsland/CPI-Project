using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThinIce
{
	public class mg_ti_Hud : MonoBehaviour
	{
		public TextMeshProUGUI LevelText;

		public TextMeshProUGUI MeltedText;

		public TextMeshProUGUI GoalText;

		public TextMeshProUGUI SolvedText;

		public TextMeshProUGUI PointsText;

		public Button ResetButton;

		private int[] m_values;

		public event Action ResetPressed;

		private void Awake()
		{
			ResetButton.onClick.AddListener(delegate
			{
				if (ResetPressed != null)
				{
					ResetPressed();
				}
			});
		}

		public void Show(mg_ti_Maze _maze)
		{
			if (m_values == null)
			{
				m_values = new int[5] { -1, -1, -1, -1, -1 };
			}
			SetValue(0, LevelText, _maze.Stage);
			SetValue(1, MeltedText, _maze.Melted);
			SetValue(2, GoalText, _maze.Goal);
			SetValue(3, SolvedText, _maze.SolvedStages);
			SetValue(4, PointsText, _maze.Tally);
		}

		private void SetValue(int _index, TextMeshProUGUI _text, int _value)
		{
			if (m_values[_index] != _value)
			{
				m_values[_index] = _value;
				_text.text = _value.ToString();
			}
		}
	}
}
