using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace PuffleRescue
{
	public class mg_pres_HudBlink : MonoBehaviour
	{
		private const string BUNDLE = "classicminigames/mg-pufflerescue.sa.unity3d.txt";

		private static T LoadFromBundle<T>(string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		private const string ROOT = "PuffleRescue/HudBlink/mg_pres_hudpuffle_";

		private const float FRAME = 1f / 24f;

		private static readonly string[] STATES = new string[4]
		{
			"open",
			"half",
			"mid",
			"closed"
		};

		private static readonly int[] BLINK = new int[7]
		{
			1,
			2,
			3,
			3,
			3,
			2,
			1
		};

		private Image m_image;

		private Sprite[] m_sprites;

		private int m_frame;

		private int m_open;

		private float m_time;

		private int m_shown = -1;

		internal void SetTheme(string _theme)
		{
			if (m_image == null)
			{
				m_image = GetComponent<Image>();
			}
			m_sprites = new Sprite[STATES.Length];
			for (int i = 0; i < STATES.Length; i++)
			{
				m_sprites[i] = LoadFromBundle<Sprite>(ROOT + _theme + "_" + STATES[i]);
				if (m_sprites[i] == null)
				{
					m_sprites = null;
					return;
				}
			}
			m_shown = -1;
			Restart();
			Show(0);
		}

		private void Restart()
		{
			m_frame = 0;
			m_open = Random.Range(56, 96);
		}

		private void Show(int _state)
		{
			if (_state != m_shown && m_image != null)
			{
				m_shown = _state;
				m_image.sprite = m_sprites[_state];
			}
		}

		private void Update()
		{
			if (m_sprites == null)
			{
				return;
			}
			m_time += Time.deltaTime;
			while (m_time >= FRAME)
			{
				m_time -= FRAME;
				m_frame++;
				int num = m_frame - m_open;
				if (num < 0)
				{
					Show(0);
					continue;
				}
				if (num >= BLINK.Length)
				{
					Restart();
					Show(0);
					continue;
				}
				Show(BLINK[num]);
			}
		}
	}
}
