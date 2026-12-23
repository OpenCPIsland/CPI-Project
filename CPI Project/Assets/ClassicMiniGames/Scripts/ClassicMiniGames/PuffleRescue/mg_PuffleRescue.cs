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

		internal bool IntroPlaying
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

		private AudioClip m_iceMusic;

		internal void PlayGameMusic()
		{
			AudioSource component = GetComponent<AudioSource>();
			if (component == null)
			{
				return;
			}
			if (m_iceMusic == null)
			{
				m_iceMusic = component.clip;
			}
			AudioClip audioClip = m_iceMusic;
			string text = "MUS_MG_PuffleRescue_IceThemeAmb";
			if (Theme == mg_pres_Constants.THEME_CAVE)
			{
				text = "MUS_MG_PuffleRescue_CaveThemeAmb";
			}
			else if (Theme == mg_pres_Constants.THEME_VOLCANO)
			{
				text = "MUS_MG_PuffleRescue_WaterThemeAmb";
			}
			GameObject gameObject = ClassicMinigameAssets.Load<GameObject>("PuffleRescue/mg_pres_pf_GameMusic");
			if (gameObject != null)
			{
				foreach (AudioSource item in gameObject.GetComponentsInChildren<AudioSource>(true))
				{
					if (item.gameObject.name == text && item.clip != null)
					{
						audioClip = item.clip;
						break;
					}
				}
			}
			if (audioClip == null)
			{
				audioClip = m_iceMusic;
			}
			if (component.clip != audioClip)
			{
				component.Stop();
				component.clip = audioClip;
			}
			if (!component.isPlaying)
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
			if (Logic != null && !IntroPlaying)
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
