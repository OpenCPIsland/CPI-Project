using System;
using DevonLocalization.Core;
using Disney.MobileNetwork;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CartSurfer
{
	public class mg_cs_Menu : MonoBehaviour
	{
		[Serializable]
		public class Title
		{
			public DevonLocalization.Core.Language Language;

			public GameObject Logo;
		}

		[Serializable]
		public class DeviceText
		{
			public TextMeshProUGUI Text;

			public string Token;
		}

		public GameObject StartScreen;

		public GameObject Instructions;

		public GameObject Result;

		public Title[] Titles;

		public Image[] BodyImages;

		public GameObject[] Puffles;

		public mg_cs_Button PlayButton;

		public mg_cs_Button InstructionsButton;

		public mg_cs_Button InstructionsPlayButton;

		public mg_cs_Button ContinueButton;

		public DeviceText[] DeviceTexts;

		public TextMeshProUGUI ResultTitle;

		public TextMeshProUGUI ResultScore;

		public TextMeshProUGUI ResultCoins;

		public string FinishToken;

		public string CrashToken;

		public string ScoreToken;

		public string CoinsToken;

		public float ResultLockTime;

		private mg_cs_Audio m_audio;

		private mg_cs_Input m_input;

		private mg_cs_EDevice m_device;

		private int m_focus = -1;

		private float m_lock;

		public event Action RideStarted;

		public event Action ResultClosed;

		public mg_cs_EMenu Current
		{
			get;
			private set;
		}

		public void Init(mg_cs_Audio _audio, mg_cs_Input _input, Color _color, bool _puffle)
		{
			m_audio = _audio;
			m_input = _input;
			foreach (Image bodyImage in BodyImages)
			{
				bodyImage.color = _color;
			}
			SetPuffle(_puffle);
			ShowTitle();
			PlayButton.Clicked += OnPlayClicked;
			InstructionsPlayButton.Clicked += OnPlayClicked;
			InstructionsButton.Clicked += OnInstructionsClicked;
			ContinueButton.Clicked += OnContinueClicked;
			SetDevice(m_input.Device);
		}

		public void SetPuffle(bool _puffle)
		{
			foreach (GameObject puffle in Puffles)
			{
				puffle.SetActive(_puffle);
			}
		}

		public void Show(mg_cs_EMenu _menu)
		{
			Current = _menu;
			SetFocus(-1);
			StartScreen.SetActive(_menu == mg_cs_EMenu.START || _menu == mg_cs_EMenu.INSTRUCTIONS);
			Instructions.SetActive(_menu == mg_cs_EMenu.INSTRUCTIONS);
			Result.SetActive(_menu == mg_cs_EMenu.RESULT);
		}

		public void ShowResult(bool _finished, int _score, int _coins)
		{
			ResultTitle.text = mg_cs_Text.Get(_finished ? FinishToken : CrashToken);
			ResultScore.text = mg_cs_Text.Get(ScoreToken, _score);
			ResultCoins.text = mg_cs_Text.Get(CoinsToken, _coins);
			m_lock = ResultLockTime;
			Show(mg_cs_EMenu.RESULT);
		}

		public void Tick(float _deltaTime)
		{
			m_lock -= _deltaTime;
			if (m_input.Device != m_device)
			{
				SetDevice(m_input.Device);
			}
			switch (Current)
			{
			case mg_cs_EMenu.START:
				if (m_input.Move != 0)
				{
					SetFocus((m_input.Move > 0) ? 1 : 0);
				}
				if (m_input.Submit)
				{
					((m_focus == 1) ? InstructionsButton : PlayButton).Click();
				}
				break;
			case mg_cs_EMenu.INSTRUCTIONS:
				if (m_input.Submit)
				{
					InstructionsPlayButton.Click();
				}
				break;
			case mg_cs_EMenu.RESULT:
				if (m_input.Submit && m_lock <= 0f)
				{
					ContinueButton.Click();
				}
				break;
			}
		}

		private void SetFocus(int _focus)
		{
			m_focus = _focus;
			PlayButton.SetHovered(_focus == 0);
			InstructionsButton.SetHovered(_focus == 1);
		}

		private void SetDevice(mg_cs_EDevice _device)
		{
			m_device = _device;
			foreach (DeviceText deviceText in DeviceTexts)
			{
				deviceText.Text.text = mg_cs_Text.Get(deviceText.Token, _device);
			}
		}

		private void ShowTitle()
		{
			DevonLocalization.Core.Language language = Service.IsSet<Localizer>() ? Service.Get<Localizer>().Language : DevonLocalization.Core.Language.en_US;
			int num = Mathf.Max(0, Array.FindIndex(Titles, (Title _title) => _title.Language == language));
			for (int i = 0; i < Titles.Length; i++)
			{
				Titles[i].Logo.SetActive(i == num);
			}
		}

		private void OnPlayClicked(mg_cs_Button _button)
		{
			m_audio.Play(mg_cs_ESound.CLICK);
			RideStarted();
		}

		private void OnInstructionsClicked(mg_cs_Button _button)
		{
			m_audio.Play(mg_cs_ESound.CLICK);
			Show(mg_cs_EMenu.INSTRUCTIONS);
		}

		private void OnContinueClicked(mg_cs_Button _button)
		{
			m_audio.Play(mg_cs_ESound.CLICK);
			ResultClosed();
		}
	}
}
