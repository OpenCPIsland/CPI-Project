using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;

namespace SushiDrop
{
	public class mg_SushiDrop : Minigame
	{
		private mg_sd_Resources m_resources = new mg_sd_Resources();

		internal mg_sd_Resources Resources
		{
			get
			{
				return m_resources;
			}
		}

		internal mg_sd_GameLogic Logic
		{
			get;
			set;
		}

		internal mg_sd_GameScreen GameScreen
		{
			get;
			set;
		}

		private void Start()
		{
			m_resources.LoadResources();
			SetMainCamera("mg_sd_MainCamera");
			m_resources.LoadSounds(base.transform);
			UIManager.Instance.OpenScreen("mg_sd_TitleScreen", false, null, null);
		}

		private void OnDestroy()
		{
			Resources.UnloadSounds();
			Resources.UnloadAllResources();
		}

		public override void MinigameUpdate(float _deltaTime)
		{
		}

		public override string GetMinigameName()
		{
			if (Service.IsSet<Localizer>())
			{
				return Service.Get<Localizer>().GetTokenTranslation("Activity.MiniGames.SushiDrop");
			}
			return "Sushi Drop";
		}
	}
}
