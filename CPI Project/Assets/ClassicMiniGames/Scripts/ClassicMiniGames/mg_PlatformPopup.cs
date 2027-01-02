using System;
using System.Collections.Generic;
using ClubPenguin.Classic;
using DevonLocalization.Core;
using Disney.MobileNetwork;
using MinigameFramework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class mg_PlatformPopup : MonoBehaviour
{
	[Serializable]
	public class GameEntry
	{
		public string Name;
		public EMinigameTypes Minigame;
		public bool DesktopOnly;
	}

	[Header("Games")]
	public List<GameEntry> Games = new List<GameEntry>();
	public bool TestInEditor;

	[Header("Text")]
	public TextMeshProUGUI Message;
	public string MessageToken;
	public TextMeshProUGUI OkLabel;
	public string OkToken;

	[Header("Button")]
	public Button OkButton;

	private AudioSource m_closeSound;
	private GameObject m_previousSelection;

	public bool Blocks(EMinigameTypes _minigame)
	{
		if (!IsBlockedPlatform())
		{
			return false;
		}
		foreach (GameEntry game in Games)
		{
			if (game.Minigame == _minigame)
			{
				return game.DesktopOnly;
			}
		}
		return false;
	}

	public void Show(Transform _parent, AudioSource _closeSound)
	{
		mg_PlatformPopup popup = Instantiate(this, _parent, false);
		popup.m_closeSound = _closeSound;
	}

	private bool IsBlockedPlatform()
	{
		switch (Application.platform)
		{
		case RuntimePlatform.WebGLPlayer:
		case RuntimePlatform.Android:
		case RuntimePlatform.IPhonePlayer:
			return true;
		default:
			return Application.isEditor && TestInEditor;
		}
	}

	private void Start()
	{
		Message.text = GetText(MessageToken);
		OkLabel.text = GetText(OkToken);
		OkButton.onClick.AddListener(Close);
		ClassicMiniGames.PushBackButtonHandler(Close);
		if (EventSystem.current != null)
		{
			m_previousSelection = EventSystem.current.currentSelectedGameObject;
			EventSystem.current.SetSelectedGameObject(OkButton.gameObject);
		}
	}

	private void OnDestroy()
	{
		ClassicMiniGames.RemoveBackButtonHandler(Close);
	}

	private void Close()
	{
		if (m_closeSound != null)
		{
			m_closeSound.Play();
		}
		ClassicMiniGames.PlayMenuMusic();
		if (EventSystem.current != null)
		{
			EventSystem.current.SetSelectedGameObject(m_previousSelection);
		}
		Destroy(gameObject);
	}

	private static string GetText(string _token)
	{
		return Service.IsSet<Localizer>() ? Service.Get<Localizer>().GetTokenTranslation(_token) : string.Empty;
	}
}
