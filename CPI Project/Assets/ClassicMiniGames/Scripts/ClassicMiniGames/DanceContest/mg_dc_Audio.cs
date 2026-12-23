using System;
using MinigameFramework;
using UnityEngine;

namespace DanceContest
{
	public class mg_dc_Audio : MonoBehaviour
	{
		[Serializable]
		public class Entry
		{
			public mg_dc_ESound Sound;

			public AudioSource Source;

			internal float Volume;
		}

		public Entry[] Sounds;

		public AudioSource Song;

		public AudioSource NightClub;

		public AudioClip[] NightClubParts;

		private float m_songVolume;

		private float m_clubVolume;

		private float m_musicSetting = -1f;

		private float m_soundSetting = -1f;

		private bool m_paused;

		private bool m_inClub;

		private void Awake()
		{
			foreach (Entry entry in Sounds)
			{
				entry.Volume = entry.Source.volume;
			}
			m_songVolume = Song.volume;
			m_clubVolume = NightClub.volume;
			ApplySettings();
		}

		public void Play(mg_dc_ESound _sound)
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

		public void Preload(mg_dc_Song _song)
		{
			if (_song.Music != null)
			{
				_song.Music.LoadAudioData();
			}
		}

		public AudioSource PlaySong(mg_dc_Song _song)
		{
			StopMusic();
			Song.clip = _song.Music;
			Song.loop = false;
			Song.time = 0f;
			Song.Play();
			return Song;
		}

		public void PlayNightClub()
		{
			if (!m_inClub)
			{
				StopMusic();
				m_inClub = true;
				PlayNightClubPart();
			}
		}

		private void PlayNightClubPart()
		{
			NightClub.clip = NightClubParts[UnityEngine.Random.Range(0, NightClubParts.Length)];
			NightClub.loop = false;
			NightClub.Play();
		}

		public void StopMusic()
		{
			m_inClub = false;
			Song.Stop();
			NightClub.Stop();
		}

		public void StopAll()
		{
			StopMusic();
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
			SetPaused(Song, _paused);
			SetPaused(NightClub, _paused);
			foreach (Entry entry in Sounds)
			{
				SetPaused(entry.Source, _paused);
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
			if (m_inClub && !m_paused && !NightClub.isPlaying)
			{
				PlayNightClubPart();
			}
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
				MinigameAudioGain.Apply(Song, m_songVolume * m_musicSetting);
				MinigameAudioGain.Apply(NightClub, m_clubVolume * m_musicSetting);
			}
			if (active.SFxVolume != m_soundSetting)
			{
				m_soundSetting = active.SFxVolume;
				foreach (Entry entry in Sounds)
				{
					MinigameAudioGain.Apply(entry.Source, entry.Volume * m_soundSetting);
				}
			}
		}
	}
}
