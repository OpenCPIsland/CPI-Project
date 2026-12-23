using System;
using MinigameFramework;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_Audio : MonoBehaviour
	{
		[Serializable]
		public class Entry
		{
			public mg_cj_ESound Sound;

			public AudioSource Source;

			internal float Volume;
		}

		public Entry[] Sounds;

		public AudioSource Effects;

		public AudioSource MatchMusic;

		public AudioSource SenseiMusic;

		public AudioSource FireMusic;

		public AudioSource FireAmbience;

		public AudioSource WaterMusic;

		public AudioSource WaterAmbience;

		private AudioSource m_current;

		private float m_effectsVolume;

		private float m_matchVolume;

		private float m_senseiVolume;

		private float m_fireVolume;

		private float m_ambienceVolume;

		private float m_waterVolume;

		private float m_waterAmbienceVolume;

		private float m_musicSetting = -1f;

		private float m_soundSetting = -1f;

		private bool m_paused;

		private void Awake()
		{
			foreach (Entry entry in Sounds)
			{
				entry.Volume = entry.Source.volume;
			}
			m_effectsVolume = Effects.volume;
			m_matchVolume = MatchMusic.volume;
			m_senseiVolume = SenseiMusic.volume;
			m_fireVolume = FireMusic.volume;
			m_ambienceVolume = FireAmbience.volume;
			m_waterVolume = WaterMusic.volume;
			m_waterAmbienceVolume = WaterAmbience.volume;
			ApplySettings();
		}

		public void Play(mg_cj_ESound _sound)
		{
			foreach (Entry entry in Sounds)
			{
				if (entry.Sound == _sound && entry.Source.clip != null)
				{
					entry.Source.PlayOneShot(entry.Source.clip);
					return;
				}
			}
		}

		public void PlayClip(AudioClip _clip)
		{
			Effects.PlayOneShot(_clip);
		}

		public void PlayClip(AudioClip _clip, float _volume)
		{
			Effects.PlayOneShot(_clip, _volume);
		}

		public void PlayMatchMusic()
		{
			PlayMusic(MatchMusic);
		}

		public void PlaySenseiMusic()
		{
			PlayMusic(SenseiMusic);
		}

		public void PlayFireMusic()
		{
			PlayMusic(FireMusic);
			FireAmbience.loop = true;
			FireAmbience.Play();
		}

		public void PlayWaterMusic()
		{
			PlayMusic(WaterMusic);
			WaterAmbience.loop = true;
			WaterAmbience.Play();
		}

		private void PlayMusic(AudioSource _music)
		{
			if (m_current == _music)
			{
				return;
			}
			StopMusic();
			m_current = _music;
			_music.loop = true;
			_music.time = 0f;
			_music.Play();
		}

		public void StopMusic()
		{
			m_current = null;
			MatchMusic.Stop();
			SenseiMusic.Stop();
			FireMusic.Stop();
			FireAmbience.Stop();
			WaterMusic.Stop();
			WaterAmbience.Stop();
		}

		public void StopAll()
		{
			StopMusic();
			Effects.Stop();
			foreach (Entry entry in Sounds)
			{
				entry.Source.Stop();
			}
		}

		public void SetPaused(bool _paused)
		{
			if (m_paused == _paused)
			{
				return;
			}
			m_paused = _paused;
			SetPaused(MatchMusic, _paused);
			SetPaused(SenseiMusic, _paused);
			SetPaused(FireMusic, _paused);
			SetPaused(FireAmbience, _paused);
			SetPaused(WaterMusic, _paused);
			SetPaused(WaterAmbience, _paused);
			SetPaused(Effects, _paused);
			foreach (Entry entry in Sounds)
			{
				if (entry.Sound != mg_cj_ESound.CLICK)
				{
					SetPaused(entry.Source, _paused);
				}
			}
		}

		private static void SetPaused(AudioSource _source, bool _paused)
		{
			if (_paused)
			{
				_source.Pause();
			}
			else
			{
				_source.UnPause();
			}
		}

		private void Update()
		{
			ApplySettings();
		}

		private void ApplySettings()
		{
			Minigame active = MinigameManager.GetActive();
			if (active == null)
			{
				return;
			}
			if (active.MusicVolume != m_musicSetting)
			{
				m_musicSetting = active.MusicVolume;
				MinigameAudioGain.Apply(MatchMusic, m_matchVolume * m_musicSetting);
				MinigameAudioGain.Apply(SenseiMusic, m_senseiVolume * m_musicSetting);
				MinigameAudioGain.Apply(FireMusic, m_fireVolume * m_musicSetting);
				MinigameAudioGain.Apply(WaterMusic, m_waterVolume * m_musicSetting);
			}
			if (active.SFxVolume != m_soundSetting)
			{
				m_soundSetting = active.SFxVolume;
				MinigameAudioGain.Apply(Effects, m_effectsVolume * m_soundSetting);
				MinigameAudioGain.Apply(FireAmbience, m_ambienceVolume * m_soundSetting);
				MinigameAudioGain.Apply(WaterAmbience, m_waterAmbienceVolume * m_soundSetting);
				foreach (Entry entry in Sounds)
				{
					MinigameAudioGain.Apply(entry.Source, entry.Volume * m_soundSetting);
				}
			}
		}
	}
}
