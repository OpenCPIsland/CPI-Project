using System;
using UnityEngine;
using UnityEngine.UI;

namespace ThinIce
{
	public class mg_ti_TitleMenu : MonoBehaviour
	{
		public mg_ti_TitlePage[] Pages;

		private int m_page;

		public event Action Played;

		public event Action MakerOpened;

		public bool IsOpen
		{
			get
			{
				return base.gameObject.activeSelf;
			}
		}

		public bool InstructionsOpen
		{
			get
			{
				return IsOpen && m_page > 0;
			}
		}

		public mg_ti_TitlePage Page
		{
			get
			{
				return Pages[m_page];
			}
		}

		private void Awake()
		{
			foreach (mg_ti_TitlePage page in Pages)
			{
				Listen(page.NextButton, delegate
				{
					ShowPage(m_page + 1);
				});
				Listen(page.BackButton, delegate
				{
					ShowPage(m_page - 1);
				});
				Listen(page.PlayButton, delegate
				{
					if (Played != null)
					{
						Played();
					}
				});
				Listen(page.MakerButton, delegate
				{
					if (MakerOpened != null)
					{
						MakerOpened();
					}
				});
			}
		}

		public void Open()
		{
			base.gameObject.SetActive(true);
			ShowPage(0);
		}

		public void Close()
		{
			base.gameObject.SetActive(false);
		}

		public void ShowPage(int _page)
		{
			m_page = Mathf.Clamp(_page, 0, Pages.Length - 1);
			for (int i = 0; i < Pages.Length; i++)
			{
				if (i == m_page)
				{
					Pages[i].Open();
				}
				else
				{
					Pages[i].Close();
				}
			}
		}

		public void SetDevice(mg_ti_EDevice _device)
		{
			foreach (mg_ti_TitlePage page in Pages)
			{
				if (page.DeviceText != null)
				{
					page.DeviceText.SetDevice(_device);
				}
			}
		}

		private static void Listen(Button _button, UnityEngine.Events.UnityAction _action)
		{
			if (_button != null)
			{
				_button.onClick.AddListener(_action);
			}
		}
	}
}
