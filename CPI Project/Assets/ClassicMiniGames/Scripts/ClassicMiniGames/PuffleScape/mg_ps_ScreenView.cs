using UnityEngine;
using UnityEngine.UI;

namespace PuffleScape
{
	public class mg_ps_ScreenView : MonoBehaviour
	{
		public RectTransform Stage;

		public RectTransform IntroRoot;

		public RectTransform PadCursor;

		public RectTransform PlayCursor;

		public Image Fade;

		public mg_ps_Hud Hud;

		public mg_ps_Countdown Countdown;

		public mg_ps_TouchControls Touch;

		public mg_ps_PuffleSelect PuffleSelect;

		public mg_ps_LevelSelect LevelSelect;

		public mg_ps_Instructions Instructions;

		public mg_ps_PauseMenu PauseMenu;

		public mg_ps_WinMenu WinMenu;

		public mg_ps_WinMenu FinalWinMenu;

		public mg_ps_TimeUpMenu TimeUpMenu;

		public void Fit()
		{
			Rect rect = ((RectTransform)base.transform).rect;
			if (rect.width > 0f && rect.height > 0f)
			{
				float num = Mathf.Min(rect.width / mg_ps_Constants.STAGE_W, rect.height / mg_ps_Constants.STAGE_H);
				if (Stage.localScale.x != num)
				{
					Stage.localScale = new Vector3(num, num, 1f);
					Touch.transform.localScale = Stage.localScale;
				}
			}
		}

		public void HideAll()
		{
			PuffleSelect.Close();
			LevelSelect.Close();
			Instructions.Close();
			ClosePlayPanels();
			Hud.Hide();
			Countdown.Stop();
			Touch.Visible = false;
			PadCursor.gameObject.SetActive(false);
			PlayCursor.gameObject.SetActive(false);
			Fade.gameObject.SetActive(false);
		}

		public void ClosePlayPanels()
		{
			PauseMenu.Close();
			WinMenu.Close();
			FinalWinMenu.Close();
			TimeUpMenu.Close();
		}

		public mg_ps_Panel TopPanel()
		{
			if (Instructions.IsOpen)
			{
				return Instructions;
			}
			if (PuffleSelect.IsOpen)
			{
				return PuffleSelect;
			}
			if (LevelSelect.IsOpen)
			{
				return LevelSelect;
			}
			if (TimeUpMenu.IsOpen)
			{
				return TimeUpMenu;
			}
			if (WinMenu.IsOpen)
			{
				return WinMenu;
			}
			if (FinalWinMenu.IsOpen)
			{
				return FinalWinMenu;
			}
			if (PauseMenu.IsOpen)
			{
				return PauseMenu;
			}
			return null;
		}
	}
}
