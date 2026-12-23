using UnityEngine;

namespace SmoothieSmashClassic
{
	public class mg_sc_ScreenView : MonoBehaviour
	{
		public RectTransform Stage;

		public RectTransform Covers;

		public mg_sc_World World;

		public mg_sc_MenuPage Menu;

		public mg_sc_MenuPage NormalPage;

		public mg_sc_MenuPage SurvivalPage;

		public mg_sc_ResultPage Result;

		public mg_sc_Page Hint;

		public mg_sc_Button LeaveButton;

		public void Fit()
		{
			Rect rect = ((RectTransform)base.transform).rect;
			if (rect.width > 0f && rect.height > 0f)
			{
				float num = Mathf.Min(rect.width / mg_sc_Constants.STAGE_W, rect.height / mg_sc_Constants.STAGE_H);
				Stage.localScale = new Vector3(num, num, 1f);
				Covers.localScale = Stage.localScale;
			}
		}
	}
}
