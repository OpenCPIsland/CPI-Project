using HydroHopper;
using MinigameFramework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class mg_hh_GameScreen : MinigameScreen
{
	private TMP_Text m_score1;

	private TMP_Text m_score2;

	private TMP_Text m_level1;

	private TMP_Text m_level2;

	private GameObject m_lives;

	private readonly GameObject[] m_lifeIcons = new GameObject[3];

	public override void LoadUI(Dictionary<string, string> propertyList = null)
	{
		base.LoadUI(propertyList);
		foreach (Transform item in base.gameObject.GetComponentsInChildren<Transform>(true))
		{
			string name = item.gameObject.name;
			TMP_Text component = item.GetComponent<TMP_Text>();
			switch (name)
			{
			case "mg_hh_score1":
				m_score1 = component;
				break;
			case "mg_hh_score2":
				m_score2 = component;
				break;
			case "mg_hh_level1":
				m_level1 = component;
				break;
			case "mg_hh_level2":
				m_level2 = component;
				break;
			case "mg_hh_level_label":
				component.text = mg_hh_Constants.Translate(mg_hh_Constants.TOKEN_LEVEL, "Level") + ":";
				break;
			case "mg_hh_lives":
				m_lives = item.gameObject;
				break;
			case "mg_hh_life1":
				m_lifeIcons[0] = item.gameObject;
				break;
			case "mg_hh_life2":
				m_lifeIcons[1] = item.gameObject;
				break;
			case "mg_hh_life3":
				m_lifeIcons[2] = item.gameObject;
				break;
			}
		}
		mg_HydroHopper active = MinigameManager.GetActive<mg_HydroHopper>();
		if (active != null)
		{
			active.GameScreen = this;
			SetScore(0);
			SetLevel(1);
			active.StartGame();
		}
	}

	public override void UnloadUI()
	{
		mg_HydroHopper active = MinigameManager.GetActive<mg_HydroHopper>();
		if (active != null && active.GameScreen == this)
		{
			active.GameScreen = null;
		}
		base.UnloadUI();
	}

	public void SetScore(int _score)
	{
		string text = _score.ToString();
		if (m_score1 != null)
		{
			m_score1.text = text;
		}
		if (m_score2 != null)
		{
			m_score2.text = ((text.Length < 6) ? "000000".Substring(text.Length) : "") + text;
		}
	}

	public void SetLevel(int _level)
	{
		string text = _level.ToString();
		if (m_level1 != null)
		{
			m_level1.text = text;
		}
		if (m_level2 != null)
		{
			m_level2.text = ((text.Length < 2) ? "00".Substring(text.Length) : "") + text;
		}
	}

	public void SetLives(int _count)
	{
		for (int i = 0; i < m_lifeIcons.Length; i++)
		{
			if (m_lifeIcons[i] != null)
			{
				m_lifeIcons[i].SetActive(i < _count);
			}
		}
	}

	public void ShowLives(bool _show)
	{
		if (m_lives != null)
		{
			m_lives.SetActive(_show);
		}
	}
}
