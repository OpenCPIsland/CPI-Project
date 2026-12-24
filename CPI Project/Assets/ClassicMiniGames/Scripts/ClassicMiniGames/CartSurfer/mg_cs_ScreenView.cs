using UnityEngine;

namespace CartSurfer
{
	public class mg_cs_ScreenView : MonoBehaviour
	{
		public RectTransform Stage;

		public RectTransform Covers;

		public mg_cs_TrackView Track;

		public mg_cs_CartView Cart;

		public mg_cs_Hud Hud;

		public mg_cs_Menu Menu;

		public mg_cs_Button ExitButton;

		public mg_cs_Config Config;

		public mg_PuffleToggle PuffleToggle;

		public void Fit()
		{
			Rect rect = ((RectTransform)base.transform).rect;
			if (rect.width > 0f && rect.height > 0f)
			{
				float num = Mathf.Min(rect.width / mg_cs_Constants.STAGE_W, rect.height / mg_cs_Constants.STAGE_H);
				Stage.localScale = new Vector3(num, num, 1f);
				Covers.localScale = Stage.localScale;
			}
		}
	}
}
