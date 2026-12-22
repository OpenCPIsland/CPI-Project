using System;
using UnityEngine.UI;

namespace PuffleScape
{
	public class mg_ps_TimeUpMenu : mg_ps_Panel
	{
		public Button RetryButton;

		public Button LevelSelectButton;

		public event Action Retried;

		public event Action LevelSelectChosen;

		private void Awake()
		{
			RetryButton.onClick.AddListener(delegate
			{
				Close();
				if (Retried != null)
				{
					Retried();
				}
			});
			LevelSelectButton.onClick.AddListener(delegate
			{
				Close();
				if (LevelSelectChosen != null)
				{
					LevelSelectChosen();
				}
			});
		}
	}
}
