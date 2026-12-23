using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_ScreenView : MonoBehaviour
	{
		public RectTransform Stage;

		public RectTransform Covers;

		public mg_pl_World World;

		public mg_pl_PuffleSelect PuffleSelect;

		public mg_pl_Cutscene Cutscene;

		public mg_pl_LevelSelect LevelSelect;

		public mg_pl_Loading Loading;

		public mg_pl_Config Config;

		public void Fit()
		{
			Rect rect = ((RectTransform)base.transform).rect;
			if (rect.width > 0f && rect.height > 0f)
			{
				float num = Mathf.Min(rect.width / mg_pl_Constants.STAGE_W, rect.height / mg_pl_Constants.STAGE_H);
				Stage.localScale = new Vector3(num, num, 1f);
				Covers.localScale = Stage.localScale;
			}
		}
	}
}
