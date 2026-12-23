using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_ScreenView : MonoBehaviour
	{
		public RectTransform Stage;

		public RectTransform Covers;

		public mg_cj_SenseiMenu Menu;

		public mg_cj_Table Table;

		public mg_cj_Collection Collection;

		public RectTransform FireLayer;

		public GameObject Loading;

		public mg_cj_Button ExitButton;

		public mg_cj_Config Config;

		public mg_cj_CardList CardList;

		public void Fit()
		{
			Rect rect = ((RectTransform)base.transform).rect;
			if (rect.width > 0f && rect.height > 0f)
			{
				float num = Mathf.Min(rect.width / mg_cj_Constants.STAGE_W, rect.height / mg_cj_Constants.STAGE_H);
				Stage.localScale = new Vector3(num, num, 1f);
				Covers.localScale = Stage.localScale;
			}
		}
	}
}
