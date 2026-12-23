using UnityEngine;
using UnityEngine.UI;

namespace DanceContest
{
	public class mg_dc_Hud : MonoBehaviour
	{
		private const string INACTIVE = "Inactive";

		public mg_dc_Label ScoreLabel;

		public mg_dc_Label ScoreValue;

		public mg_dc_Label ComboLabel;

		public mg_dc_Label ComboValue;

		public Color[] ComboColors;

		public mg_dc_Popup[] ResultPopups;

		public string[] ResultTokens;

		public mg_dc_Popup[] HoldPopups;

		public mg_dc_ComboPopup ComboPopup;

		public mg_dc_Anim Board;

		public Image[] ComboLights;

		public Sprite[] ComboLightSprites;

		private int m_level = -1;

		public void Clear()
		{
			m_level = -1;
			ScoreLabel.SetText(string.Empty);
			ScoreValue.SetText(string.Empty);
			ComboLabel.SetText(string.Empty);
			ComboValue.SetText(string.Empty);
			Board.Play(INACTIVE);
			foreach (mg_dc_Popup popup in ResultPopups)
			{
				popup.Hide();
			}
			foreach (mg_dc_Popup popup2 in HoldPopups)
			{
				popup2.Hide();
			}
			ComboPopup.Hide();
			foreach (Image light in ComboLights)
			{
				light.sprite = ComboLightSprites[0];
			}
		}

		public void ShowResult(mg_dc_EResult _result, mg_dc_Score _score)
		{
			for (int i = 0; i < ResultPopups.Length; i++)
			{
				if (i == (int)_result)
				{
					ResultPopups[i].Show(mg_dc_Text.Get(ResultTokens[i]).ToUpper());
				}
				else
				{
					ResultPopups[i].Hide();
				}
			}
			int level = _score.Level;
			bool flag = level > 0;
			ComboLabel.SetText(flag ? mg_dc_Text.Get("ui_combo").ToUpper() : string.Empty);
			ComboValue.SetText(flag ? _score.Combo.ToString() : string.Empty);
			ComboLabel.SetColor(ComboColors[level]);
			ComboValue.SetColor(ComboColors[level]);
			if (m_level != level)
			{
				m_level = level;
				Board.Play("X" + _score.Multiplier);
			}
			int num = _score.Combo % ComboLights.Length;
			for (int j = 0; j < ComboLights.Length; j++)
			{
				ComboLights[j].sprite = ComboLightSprites[(j < num) ? (level + 1) : level];
			}
			ShowScore(_score.Points);
		}

		public void ShowHold(mg_dc_EArrow _arrow, int _bonus, int _points)
		{
			HoldPopups[(int)_arrow].Show("+" + _bonus);
			ShowScore(_points);
		}

		public void Tick(float _deltaTime)
		{
			Board.Tick(_deltaTime);
			foreach (mg_dc_Popup popup in ResultPopups)
			{
				popup.Tick(_deltaTime);
			}
			foreach (mg_dc_Popup popup2 in HoldPopups)
			{
				popup2.Tick(_deltaTime);
			}
			ComboPopup.Tick(_deltaTime);
		}

		private void ShowScore(int _points)
		{
			ScoreLabel.SetText(mg_dc_Text.Get("ui_score") + ":");
			ScoreValue.SetText(_points.ToString());
		}
	}
}
