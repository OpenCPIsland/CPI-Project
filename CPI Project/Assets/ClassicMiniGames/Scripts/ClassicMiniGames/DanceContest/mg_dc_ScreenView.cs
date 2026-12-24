using UnityEngine;

namespace DanceContest
{
	public class mg_dc_ScreenView : MonoBehaviour
	{
		public RectTransform Stage;

		public RectTransform Covers;

		public mg_dc_Club Club;

		public mg_dc_NoteTrack Notes;

		public mg_dc_Hud Hud;

		public mg_dc_Menu Menu;

		public mg_dc_TouchControls TouchControls;

		public mg_dc_EffectsButton EffectsButton;

		public mg_dc_Button ExitButton;

		public mg_dc_Config Config;

		public mg_PuffleToggle PuffleToggle;

		public void Fit()
		{
			Rect rect = ((RectTransform)base.transform).rect;
			if (rect.width > 0f && rect.height > 0f)
			{
				float num = Mathf.Min(rect.width / mg_dc_Constants.STAGE_W, rect.height / mg_dc_Constants.STAGE_H);
				Stage.localScale = new Vector3(num, num, 1f);
				Covers.localScale = Stage.localScale;
				RectTransform rectTransform = (RectTransform)TouchControls.transform;
				rectTransform.localScale = Stage.localScale;
				rectTransform.sizeDelta = new Vector2(rect.width / num, rect.height / num);
			}
		}
	}
}
