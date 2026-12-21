using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace PuffleRescue
{
	public class mg_PuffleRescue : Minigame
	{
		private mg_pres_Resources m_resources = new mg_pres_Resources();

		internal mg_pres_Resources Resources
		{
			get
			{
				return m_resources;
			}
		}

		internal mg_pres_GameLogic Logic
		{
			get;
			set;
		}

		internal string Theme
		{
			get;
			set;
		} = mg_pres_Constants.THEME_SNOW;

		private void Start()
		{
			m_resources.LoadResources();
			SetMainCamera("mg_pres_MainCamera");
			m_resources.LoadSounds(base.transform);
			UIManager.Instance.OpenScreen("mg_pres_TitleScreen", false, null, null);
		}

		internal void PlayGameMusic()
		{
			AudioSource component = GetComponent<AudioSource>();
			if (component != null && !component.isPlaying)
			{
				component.Play();
			}
		}

		internal void StopGameMusic()
		{
			AudioSource component = GetComponent<AudioSource>();
			if (component != null)
			{
				component.Stop();
			}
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
				return Service.Get<Localizer>().GetTokenTranslation("Activity.MiniGames.PuffleRescue");
			}
			return "Puffle Rescue";
		}
	}
}
