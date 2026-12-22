using System;
using UnityEngine;
using UnityEngine.UI;

namespace PuffleScape
{
	public class mg_ps_LevelSelect : mg_ps_Panel
	{
		public Button InstructionsButton;

		public Button[] TabButtons;

		public RectTransform[] Tabs;

		public GameObject[] TabShadows;

		public mg_ps_LevelIcon[] Levels;

		public mg_ps_LevelIcon[] Extremes;

		private mg_ps_Config m_config;

		private mg_ps_Progress m_progress;

		public int Tab
		{
			get;
			private set;
		}

		public event Action<int, bool> LevelChosen;

		public event Action InstructionsChosen;

		public event Action Closed;

		public void Init(mg_ps_Config _config, mg_ps_Progress _progress)
		{
			m_config = _config;
			m_progress = _progress;
			SetupIcons(Levels, false);
			SetupIcons(Extremes, true);
			for (int i = 0; i < TabButtons.Length; i++)
			{
				int tab = i;
				TabButtons[i].onClick.AddListener(delegate
				{
					ShowTab(tab);
				});
			}
			InstructionsButton.onClick.AddListener(delegate
			{
				if (InstructionsChosen != null)
				{
					InstructionsChosen();
				}
			});
			CancelButton.onClick.AddListener(delegate
			{
				if (Closed != null)
				{
					Closed();
				}
			});
			ShowTab(_progress.NextLevel / mg_ps_Constants.LEVELS_PER_TAB);
		}

		public override void Open()
		{
			base.Open();
			Refresh();
		}

		public void OnProgressLoaded()
		{
			Tab = m_progress.NextLevel / mg_ps_Constants.LEVELS_PER_TAB;
			Refresh();
		}

		public void ShowTab(int _tab)
		{
			Tab = Mathf.Clamp(_tab, 0, Tabs.Length - 1);
			int num = 0;
			foreach (RectTransform tab in Tabs)
			{
				num = Mathf.Max(num, tab.GetSiblingIndex());
			}
			Tabs[Tab].SetSiblingIndex(num);
			for (int i = 0; i < TabShadows.Length; i++)
			{
				TabShadows[i].SetActive(i == Tab);
			}
			SetTabInteractable();
			mg_ps_LevelIcon mg_ps_LevelIcon = Levels[Mathf.Min(Tab * mg_ps_Constants.LEVELS_PER_TAB, Levels.Length - 1)];
			for (int j = Tab * mg_ps_Constants.LEVELS_PER_TAB; j < Mathf.Min(Levels.Length, (Tab + 1) * mg_ps_Constants.LEVELS_PER_TAB); j++)
			{
				if (m_progress.IsUnlocked(j, false))
				{
					mg_ps_LevelIcon = Levels[j];
				}
			}
			DefaultButton = mg_ps_LevelIcon.Button.interactable ? mg_ps_LevelIcon.Button : TabButtons[Tab];
		}

		private void Refresh()
		{
			foreach (mg_ps_LevelIcon level in Levels)
			{
				level.Refresh(m_config, m_progress);
			}
			foreach (mg_ps_LevelIcon extreme in Extremes)
			{
				extreme.Refresh(m_config, m_progress);
			}
			ShowTab(Tab);
		}

		private void SetTabInteractable()
		{
			for (int i = 0; i < Tabs.Length; i++)
			{
				foreach (mg_ps_LevelIcon icon in Tabs[i].GetComponentsInChildren<mg_ps_LevelIcon>(true))
				{
					icon.Button.interactable = i == Tab && m_progress.IsUnlocked(icon.Level, icon.IsExtreme);
				}
			}
		}

		private void SetupIcons(mg_ps_LevelIcon[] _icons, bool _extreme)
		{
			for (int i = 0; i < _icons.Length; i++)
			{
				int level = i;
				_icons[i].Setup(i, _extreme);
				_icons[i].Button.onClick.AddListener(delegate
				{
					if (LevelChosen != null)
					{
						LevelChosen(level, _extreme);
					}
				});
			}
		}
	}
}
