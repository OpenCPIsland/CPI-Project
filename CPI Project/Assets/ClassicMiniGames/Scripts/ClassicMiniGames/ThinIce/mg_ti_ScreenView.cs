using UnityEngine;
using UnityEngine.UI;

namespace ThinIce
{
	public class mg_ti_ScreenView : MonoBehaviour
	{
		public RectTransform Stage;

		public Button ExitButton;

		public mg_ti_TitleMenu TitleMenu;

		public mg_ti_Hud Hud;

		public mg_ti_EndMenu EndMenu;

		public mg_ti_LevelMaker LevelMaker;

		public mg_ti_LevelList LevelList;

		public mg_ti_SteerArea SteerArea;

		public mg_ti_Arrow[] Arrows;

		public mg_ti_TouchControls Touch;

		public void Fit()
		{
			Rect rect = ((RectTransform)base.transform).rect;
			if (rect.width > 0f && rect.height > 0f)
			{
				float num = Mathf.Min(rect.width / mg_ti_Constants.STAGE_W, rect.height / mg_ti_Constants.STAGE_H);
				if (Stage.localScale.x != num)
				{
					Stage.localScale = new Vector3(num, num, 1f);
				}
			}
		}

		public void ShowTitle()
		{
			LevelList.Close();
			LevelMaker.Close();
			EndMenu.Close();
			SetPlaying(false);
			TitleMenu.Open();
		}

		public void ShowLevels()
		{
			TitleMenu.Close();
			EndMenu.Close();
			LevelMaker.Close();
			SetPlaying(false);
			LevelList.Open();
		}

		public void ShowMaker()
		{
			LevelList.Close();
			TitleMenu.Close();
			EndMenu.Close();
			SetPlaying(false);
			LevelMaker.Open();
		}

		public void ShowGame()
		{
			LevelList.Close();
			LevelMaker.Close();
			TitleMenu.Close();
			EndMenu.Close();
			SetPlaying(true);
		}

		public void ShowEnd(mg_ti_Maze _maze)
		{
			SetPlaying(false);
			EndMenu.Show(_maze);
		}

		public mg_ti_Panel TopPanel()
		{
			if (TitleMenu.IsOpen)
			{
				return TitleMenu.Page;
			}
			if (LevelList.IsOpen)
			{
				return LevelList;
			}
			return EndMenu.IsOpen ? EndMenu : null;
		}

		private void SetPlaying(bool _playing)
		{
			Hud.gameObject.SetActive(_playing);
			SteerArea.gameObject.SetActive(_playing);
		}
	}
}
