using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;

namespace ThinIce
{
	public class mg_ThinIce : Minigame
	{
		private readonly mg_ti_Resources m_resources = new mg_ti_Resources();

		public mg_ti_GameLogic Logic
		{
			get;
			private set;
		}

		public mg_ti_Audio Audio
		{
			get;
			private set;
		}

		private void Start()
		{
			SetMainCamera("mg_ti_MainCamera");
			m_resources.LoadResources();
			Audio = m_resources.CreateSounds(base.transform);
			Logic = m_resources.CreateGame(base.transform);
			Logic.Init(base.MainCamera, Audio);
			UIManager.Instance.OpenScreen("mg_ti_GameScreen", false, null, null);
		}

		private void OnDestroy()
		{
			m_resources.UnloadAllResources();
		}

		public override void MinigameUpdate(float _deltaTime)
		{
		}

		public override string GetMinigameName()
		{
			if (Service.IsSet<Localizer>())
			{
				return Service.Get<Localizer>().GetTokenTranslation(mg_ti_Constants.TOKEN_NAME);
			}
			return "Thin Ice";
		}
	}
}
