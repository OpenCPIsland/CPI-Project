using System.Collections.Generic;
using MinigameFramework;
using UnityEngine;

namespace AquaGrabber
{
	internal class mg_ag_Audio
	{
		private class Voice
		{
			public AudioSource Source;

			public int Handle;

			public int LoopsLeft;

			public float BaseVolume;

			public float Level;

			public bool Paused;
		}

		private readonly Dictionary<string, AudioSource> m_templates = new Dictionary<string, AudioSource>();

		private readonly List<Voice> m_voices = new List<Voice>();

		private Transform m_root;

		private int m_nextHandle = 1;

		private AudioSource m_music;

		private float m_musicLevel = 1f;

		private float m_musicSetting = 1f;

		private float m_soundSetting = 1f;

		private List<AudioClip> m_musicClips = new List<AudioClip>();

		private bool m_musicShuffle;

		private bool m_paused;

		public void Init(Transform _root, mg_ag_SoundBank _bank)
		{
			m_root = _root;
			if (_bank != null && _bank.Sources != null)
			{
				foreach (AudioSource source in _bank.Sources)
				{
					if (source != null)
					{
						m_templates[source.gameObject.name] = source;
					}
				}
			}
			GameObject gameObject = new GameObject("mg_ag_Music", typeof(AudioSource));
			gameObject.transform.SetParent(_root, false);
			m_music = gameObject.GetComponent<AudioSource>();
			m_music.playOnAwake = false;
			ApplySettings();
		}

		public int Play(string _key, int _loops, double _volume, double _offset)
		{
			AudioSource value;
			if (!m_templates.TryGetValue(_key, out value) || value.clip == null)
			{
				return 0;
			}
			Voice voice = null;
			foreach (Voice voice2 in m_voices)
			{
				if (voice2.Handle == 0)
				{
					voice = voice2;
					break;
				}
			}
			if (voice == null)
			{
				voice = new Voice();
				GameObject gameObject = new GameObject("mg_ag_Voice", typeof(AudioSource));
				gameObject.transform.SetParent(m_root, false);
				voice.Source = gameObject.GetComponent<AudioSource>();
				voice.Source.playOnAwake = false;
				m_voices.Add(voice);
			}
			voice.Handle = m_nextHandle++;
			voice.LoopsLeft = Mathf.Max(1, _loops) - 1;
			voice.BaseVolume = value.volume;
			voice.Paused = false;
			AudioSource source = voice.Source;
			source.clip = value.clip;
			source.outputAudioMixerGroup = value.outputAudioMixerGroup;
			source.pitch = 1f;
			source.loop = false;
			voice.Level = value.volume * Mathf.Clamp01((float)_volume / 100f);
			MinigameAudioGain.Apply(source, voice.Level * m_soundSetting);
			source.time = Mathf.Clamp((float)_offset, 0f, Mathf.Max(0f, value.clip.length - 0.01f));
			source.Play();
			if (m_paused)
			{
				source.Pause();
				voice.Paused = true;
			}
			return voice.Handle;
		}

		public void Stop(int _handle)
		{
			foreach (Voice voice in m_voices)
			{
				if (voice.Handle == _handle && _handle != 0)
				{
					voice.Source.Stop();
					voice.Handle = 0;
				}
			}
		}

		public void StopAll()
		{
			foreach (Voice voice in m_voices)
			{
				voice.Source.Stop();
				voice.Handle = 0;
			}
		}

		public void SetVolume(int _handle, double _volume)
		{
			foreach (Voice voice in m_voices)
			{
				if (voice.Handle == _handle && _handle != 0)
				{
					voice.Level = voice.BaseVolume * Mathf.Clamp01((float)_volume / 100f);
					MinigameAudioGain.Apply(voice.Source, voice.Level * m_soundSetting);
				}
			}
		}

		public bool IsPlaying(int _handle)
		{
			foreach (Voice voice in m_voices)
			{
				if (voice.Handle == _handle && _handle != 0)
				{
					return true;
				}
			}
			return false;
		}

		private void ApplySettings()
		{
			Minigame active = MinigameManager.GetActive();
			if (active == null)
			{
				return;
			}
			if (m_musicSetting != active.MusicVolume)
			{
				m_musicSetting = active.MusicVolume;
				MinigameAudioGain.Apply(m_music, m_musicLevel * m_musicSetting);
			}
			if (m_soundSetting != active.SFxVolume)
			{
				m_soundSetting = active.SFxVolume;
				foreach (Voice voice in m_voices)
				{
					MinigameAudioGain.Apply(voice.Source, voice.Level * m_soundSetting);
				}
			}
		}

		public void Update()
		{
			ApplySettings();
			foreach (Voice voice in m_voices)
			{
				if (voice.Handle == 0 || voice.Paused || voice.Source.isPlaying)
				{
					continue;
				}
				if (voice.LoopsLeft > 0)
				{
					voice.LoopsLeft--;
					voice.Source.time = 0f;
					voice.Source.Play();
				}
				else
				{
					voice.Handle = 0;
				}
			}
			if (m_music != null && m_musicClips.Count > 0 && !m_paused && !m_music.isPlaying)
			{
				PlayNextMusic();
			}
		}

		public void SetPaused(bool _paused)
		{
			m_paused = _paused;
			foreach (Voice voice in m_voices)
			{
				if (voice.Handle == 0)
				{
					continue;
				}
				if (_paused && voice.Source.isPlaying)
				{
					voice.Source.Pause();
					voice.Paused = true;
				}
				else if (!_paused && voice.Paused)
				{
					voice.Source.UnPause();
					voice.Paused = false;
				}
			}
			if (m_music != null)
			{
				if (_paused)
				{
					m_music.Pause();
				}
				else
				{
					m_music.UnPause();
				}
			}
		}

		public void PlayMusic(int _id)
		{
			StopMusic();
			string[] array;
			switch (_id)
			{
			case mg_ag_Constants.MUSIC_CLAM_WATERS:
				array = mg_ag_Constants.MUSIC_CLAM_WATERS_CLIPS;
				m_musicShuffle = true;
				break;
			case mg_ag_Constants.MUSIC_SODA_SEAS:
				array = mg_ag_Constants.MUSIC_SODA_SEAS_CLIPS;
				m_musicShuffle = false;
				break;
			default:
				return;
			}
			foreach (string key in array)
			{
				AudioSource value;
				if (m_templates.TryGetValue(key, out value) && value.clip != null)
				{
					m_musicClips.Add(value.clip);
					m_music.outputAudioMixerGroup = value.outputAudioMixerGroup;
					m_musicLevel = value.volume;
					MinigameAudioGain.Apply(m_music, m_musicLevel * m_musicSetting);
				}
			}
			m_music.loop = !m_musicShuffle && m_musicClips.Count == 1;
			PlayNextMusic();
		}

		private void PlayNextMusic()
		{
			if (m_musicClips.Count == 0)
			{
				return;
			}
			m_music.clip = m_musicClips[m_musicShuffle ? Random.Range(0, m_musicClips.Count) : 0];
			m_music.Play();
		}

		public void StopMusic()
		{
			m_musicClips.Clear();
			if (m_music != null)
			{
				m_music.Stop();
				m_music.clip = null;
			}
		}

		public void Destroy()
		{
			StopAll();
			StopMusic();
			foreach (Voice voice in m_voices)
			{
				if (voice.Source != null)
				{
					Object.Destroy(voice.Source.gameObject);
				}
			}
			m_voices.Clear();
			if (m_music != null)
			{
				Object.Destroy(m_music.gameObject);
			}
		}
	}
}
