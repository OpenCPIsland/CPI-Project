using UnityEngine;
using UnityEngine.UI;

namespace ClubPenguin.UI
{
	public class SettingsPanelDailyChallengesStyle : MonoBehaviour
	{
		public DailyChallengesStyleSettings.Style ToggleStyle;

		private Toggle toggle;

		private void Start()
		{
			toggle = GetComponent<Toggle>();
			if (toggle != null && DailyChallengesStyleSettings.Current == ToggleStyle)
			{
				toggle.isOn = true;
			}
		}

		private bool isSelected()
		{
			if (toggle == null)
			{
				toggle = GetComponent<Toggle>();
			}
			return toggle != null && toggle.isOn;
		}

		public void OnSideMenuButtonClick()
		{
			if (isSelected())
			{
				DailyChallengesStyleSettings.Current = DailyChallengesStyleSettings.Style.SideMenu;
			}
		}

		public void OnCellPhoneButtonClick()
		{
			if (isSelected())
			{
				DailyChallengesStyleSettings.Current = DailyChallengesStyleSettings.Style.CellPhone;
			}
		}
	}
}
