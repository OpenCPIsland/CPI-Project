using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace HydroHopper
{
	public class mg_HydroHopper : Minigame
	{
		private mg_hh_Resources m_resources = new mg_hh_Resources();

		private Transform m_background;

		internal mg_hh_Resources Resources
		{
			get
			{
				return m_resources;
			}
		}

		internal mg_hh_GameLogic Logic
		{
			get;
			private set;
		}

		internal mg_hh_GameScreen GameScreen
		{
			get;
			set;
		}

		private void Start()
		{
			m_resources.LoadResources();
			SetMainCamera("mg_hh_MainCamera");
			m_resources.LoadSounds(base.transform);
			GameObject instancedResource = m_resources.GetInstancedResource(mg_hh_EResourceList.GAME_ASSET_BACKGROUND);
			if (instancedResource != null)
			{
				m_background = instancedResource.transform;
			}
			FitCamera();
			UIManager.Instance.OpenScreen("mg_hh_TitleScreen", false, null, null);
		}

		private void LateUpdate()
		{
			FitCamera();
		}

		private void FitCamera()
		{
			if (m_mainCamera == null)
			{
				return;
			}
			float aspect = m_mainCamera.aspect;
			float num = Mathf.Max(mg_hh_Constants.STAGE_HEIGHT * 0.5f, mg_hh_Constants.STAGE_WIDTH * 0.5f / Mathf.Max(aspect, 0.01f));
			m_mainCamera.orthographicSize = num;
			if (m_background != null)
			{
				float x = num * 2f * aspect / mg_hh_Constants.STAGE_WIDTH;
				float y = num * 2f / mg_hh_Constants.STAGE_HEIGHT;
				m_background.localScale = new Vector3(Mathf.Max(1f, x), Mathf.Max(1f, y), 1f);
			}
		}

		internal void StartGame()
		{
			if (Logic == null)
			{
				Logic = new mg_hh_GameLogic(this);
			}
			Logic.StartLevel();
		}

		private void OnDestroy()
		{
			if (Logic != null)
			{
				Logic.Destroy();
				Logic = null;
			}
			Resources.UnloadSounds();
			Resources.UnloadAllResources();
		}

		public override void MinigameUpdate(float _deltaTime)
		{
			if (Logic != null)
			{
				Logic.MinigameUpdate(_deltaTime);
			}
		}

		public override string GetMinigameName()
		{
			if (Service.IsSet<Localizer>())
			{
				return Service.Get<Localizer>().GetTokenTranslation(mg_hh_Constants.TOKEN_TITLE);
			}
			return "Hydro Hopper";
		}
	}
}
