using FMOD.Studio;
using FMODUnity;
using System.Collections;
using UnityEngine;

namespace ClubPenguin.Audio
{
	public class AudioController : MonoBehaviour
	{
		private const string VCA_PATH = "vca:/";

		private VCA amb;

		private VCA music;

		private VCA sfx;

		private VCA dia;

		private float musicVolume = 1f;

		private float sfxVolume = 1f;

		private float cachedMusicVolume = 2f;

		private float cachedSFXVolume = 2f;

		private bool muted = false;

		public float MusicVolume
		{
			get
			{
				return musicVolume;
			}
		}

		public float SFXVolume
		{
			get
			{
				return sfxVolume;
			}
		}

		public void Initialize()
		{
			StartCoroutine(connectVCAs());
			StartCoroutine(otherAudioCheck());
		}

		private IEnumerator connectVCAs()
		{
			while (!EventManager.MasterBanksLoaded)
			{
				yield return null;
			}
			amb = RuntimeManager.GetVCA(VCA_PATH + "AMB");
			music = RuntimeManager.GetVCA(VCA_PATH + "MUS");
			sfx = RuntimeManager.GetVCA(VCA_PATH + "SFX");
			dia = RuntimeManager.GetVCA(VCA_PATH + "DIA");
			amb.setVolume(sfxVolume);
			music.setVolume(musicVolume);
			sfx.setVolume(sfxVolume);
			dia.setVolume(sfxVolume);
			applySFXCategories();
			applyMusicCategory();
		}

		public void SetSFXVolume(float sfxVolume, bool cache = true)
		{
            float volume = Mathf.Clamp(sfxVolume, 0f, 4f);
			this.sfxVolume = volume;
			amb.setVolume(volume);
			sfx.setVolume(volume);
			dia.setVolume(volume);
			applySFXCategories();
			if (cache)
			{
				cachedSFXVolume = volume;
			}
		}

		public void SetMusicVolume(float musicVolume)
		{
            float volume = Mathf.Clamp(musicVolume, 0f, 4f);
            applyMusicVolume(volume);
			if (isOtherAudioPlaying())
			{
				applyMusicVolume(0f);
				return;
			}
			applyMusicVolume(volume);
			cachedMusicVolume = volume;
		}

		private void applyMusicVolume(float volume)
		{
			musicVolume = volume;
			music.setVolume(volume);
			applyMusicCategory();
		}

		private void applySFXCategories()
		{
			if (EventManager.Instance != null)
			{
				EventManager.Instance.SetCategoryVolume(AudioEventBank.Category.AMB, sfxVolume);
				EventManager.Instance.SetCategoryVolume(AudioEventBank.Category.SFX, sfxVolume);
				EventManager.Instance.SetCategoryVolume(AudioEventBank.Category.DIA, sfxVolume);
			}
		}

		private void applyMusicCategory()
		{
			if (EventManager.Instance != null)
			{
				EventManager.Instance.SetCategoryVolume(AudioEventBank.Category.MUS, musicVolume);
			}
		}

		private IEnumerator otherAudioCheck()
		{
			while (true)
			{
				if (!muted)
				{
					SetMusicVolume(cachedMusicVolume);
				}
				yield return new WaitForSeconds(1f);
			}
		}

		private bool isOtherAudioPlaying()
		{
			return false;
		}

		public void MuteAll(bool mute)
		{
			if (mute)
			{
				muted = true;
				applyMusicVolume(0f);
				SetSFXVolume(0f, false);
			}
			else
			{
				muted = false;
				applyMusicVolume(cachedMusicVolume);
				SetSFXVolume(cachedSFXVolume);
			}
		}

		public void StopAllEvents()
		{
			if (EventManager.Instance != null)
			{
				EventManager.Instance.StopAll();
			}
		}
	}
}
