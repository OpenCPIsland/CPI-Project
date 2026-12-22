using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;

namespace PuffleScape
{
	public class mg_PuffleScape : Minigame
	{
		private readonly mg_ps_Resources m_resources = new mg_ps_Resources();

		public mg_ps_GameLogic Logic
		{
			get;
			private set;
		}

		public mg_ps_Audio Audio
		{
			get;
			private set;
		}

		private void Start()
		{
			SetMainCamera("mg_ps_MainCamera");
			m_resources.LoadResources();
			Audio = m_resources.CreateSounds(base.transform);
			Logic = m_resources.CreateGame(base.transform);
			Logic.Init(base.MainCamera, Audio);
			UIManager.Instance.OpenScreen("mg_ps_GameScreen", false, null, null);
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
				return Service.Get<Localizer>().GetTokenTranslation(mg_ps_Constants.TOKEN_NAME);
			}
			return "Puffle Scape";
		}
	}
}
