using MinigameFramework;
using System.Collections.Generic;
using UnityEngine;

public class mg_sd_Resources : MinigameResources<mg_sd_EResourceList>
{
	protected override string Bundle
	{
		get
		{
			return "classicminigames/mg-sushidrop.sa.unity3d.txt";
		}
	}

	private List<GameObject> m_loadedSounds = new List<GameObject>();

	public override void LoadResources()
	{
		LoadResource("SushiDrop/mg_sd_pf_TitleBG", mg_sd_EResourceList.TITLE_ASSET_BACKGROUND);
		LoadResource("SushiDrop/mg_sd_pf_GameBG", mg_sd_EResourceList.GAME_ASSET_BACKGROUND);
		LoadResource("SushiDrop/mg_sd_pf_GameSounds", mg_sd_EResourceList.GAME_ASSET_SOUNDS);
		LoadResource("SushiDrop/mg_sd_pf_GameSounds_Single", mg_sd_EResourceList.GAME_ASSET_SOUNDS_SINGLE);
	}

	public void LoadSounds(Transform _parent)
	{
		for (int i = 0; i < 3; i++)
		{
			AddSound(GetInstancedResource(mg_sd_EResourceList.GAME_ASSET_SOUNDS), _parent);
		}
		AddSound(GetInstancedResource(mg_sd_EResourceList.GAME_ASSET_SOUNDS_SINGLE), _parent);
	}

	public void UnloadSounds()
	{
		foreach (GameObject loadedSound in m_loadedSounds)
		{
			if (loadedSound != null)
			{
				Object.Destroy(loadedSound);
			}
		}
		m_loadedSounds.Clear();
	}

	private void AddSound(GameObject _sound, Transform _parent)
	{
		if (_sound != null)
		{
			_sound.transform.SetParent(_parent, false);
			m_loadedSounds.Add(_sound);
		}
	}
}
