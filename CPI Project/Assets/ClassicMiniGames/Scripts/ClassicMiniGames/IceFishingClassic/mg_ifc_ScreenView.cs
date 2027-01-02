using UnityEngine;

namespace IceFishingClassic
{
	public class mg_ifc_ScreenView : MonoBehaviour
	{
		public RectTransform Stage;

		public RectTransform Covers;

		public mg_ifc_Engine Engine;

		public GameObject LureToggle;

		public void Fit()
		{
			Rect rect = ((RectTransform)base.transform).rect;
			if (rect.width > 0f && rect.height > 0f)
			{
				float num = Mathf.Min(rect.width / mg_ifc_Constants.STAGE_W, rect.height / mg_ifc_Constants.STAGE_H);
				Stage.localScale = new Vector3(num, num, 1f);
				Covers.localScale = Stage.localScale;
			}
		}

		public float StageY(Vector2 _screen, Camera _camera)
		{
			Vector2 localPoint;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(Stage, _screen, _camera, out localPoint);
			return mg_ifc_Constants.STAGE_H * 0.5f - localPoint.y;
		}
	}
}
