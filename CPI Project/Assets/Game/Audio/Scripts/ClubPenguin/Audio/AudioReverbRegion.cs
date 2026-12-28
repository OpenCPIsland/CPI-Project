using FMOD;
using FMODUnity;
using UnityEngine;

namespace ClubPenguin.Audio
{
	[RequireComponent(typeof(AudioReverbZone))]
	public class AudioReverbRegion : MonoBehaviour
	{
		private Reverb3D reverb;

		private FMOD.System system;

		private bool isQuitting;

		private void OnEnable()
		{
			AudioReverbZone zone = GetComponent<AudioReverbZone>();
			system = RuntimeManager.CoreSystem;
			if (system.createReverb3D(out reverb) != RESULT.OK)
			{
				return;
			}
			REVERB_PROPERTIES properties = getProperties(zone);
			reverb.setProperties(ref properties);
			VECTOR position = base.transform.position.ToFMODVector();
			reverb.set3DAttributes(ref position, zone.minDistance, zone.maxDistance);
			reverb.setActive(true);
			if (EventManager.Instance != null)
			{
				EventManager.Instance.AddReverbRegion();
			}
		}

		private void OnApplicationQuit()
		{
			isQuitting = true;
		}

		private void OnDisable()
		{
			if (reverb.hasHandle())
			{
				if (!isQuitting && RuntimeManager.IsInitialized && RuntimeManager.CoreSystem.handle == system.handle)
				{
					reverb.release();
				}
				reverb.clearHandle();
				if (EventManager.Instance != null)
				{
					EventManager.Instance.RemoveReverbRegion();
				}
			}
		}

		private static REVERB_PROPERTIES getProperties(AudioReverbZone zone)
		{
			switch (zone.reverbPreset)
			{
			case AudioReverbPreset.Off:
				return PRESET.OFF();
			case AudioReverbPreset.Generic:
				return PRESET.GENERIC();
			case AudioReverbPreset.PaddedCell:
				return PRESET.PADDEDCELL();
			case AudioReverbPreset.Room:
				return PRESET.ROOM();
			case AudioReverbPreset.Bathroom:
				return PRESET.BATHROOM();
			case AudioReverbPreset.Livingroom:
				return PRESET.LIVINGROOM();
			case AudioReverbPreset.Stoneroom:
				return PRESET.STONEROOM();
			case AudioReverbPreset.Auditorium:
				return PRESET.AUDITORIUM();
			case AudioReverbPreset.Concerthall:
				return PRESET.CONCERTHALL();
			case AudioReverbPreset.Cave:
				return PRESET.CAVE();
			case AudioReverbPreset.Arena:
				return PRESET.ARENA();
			case AudioReverbPreset.Hangar:
				return PRESET.HANGAR();
			case AudioReverbPreset.CarpetedHallway:
				return PRESET.CARPETTEDHALLWAY();
			case AudioReverbPreset.Hallway:
				return PRESET.HALLWAY();
			case AudioReverbPreset.StoneCorridor:
				return PRESET.STONECORRIDOR();
			case AudioReverbPreset.Alley:
				return PRESET.ALLEY();
			case AudioReverbPreset.Forest:
				return PRESET.FOREST();
			case AudioReverbPreset.City:
				return PRESET.CITY();
			case AudioReverbPreset.Mountains:
				return PRESET.MOUNTAINS();
			case AudioReverbPreset.Quarry:
				return PRESET.QUARRY();
			case AudioReverbPreset.Plain:
				return PRESET.PLAIN();
			case AudioReverbPreset.ParkingLot:
				return PRESET.PARKINGLOT();
			case AudioReverbPreset.SewerPipe:
				return PRESET.SEWERPIPE();
			case AudioReverbPreset.Underwater:
				return PRESET.UNDERWATER();
			default:
				return getCustomProperties(zone);
			}
		}

		private static REVERB_PROPERTIES getCustomProperties(AudioReverbZone zone)
		{
			float early = Mathf.Pow(10f, (zone.room + zone.reflections) / 2000f);
			float late = Mathf.Pow(10f, (zone.room + zone.reverb) / 2000f);
			float wetLevel = 10f * Mathf.Log10(early * early + late * late);
			float highCut = 20000f;
			if (zone.roomHF < 0)
			{
				highCut = Mathf.Clamp(zone.HFReference / Mathf.Sqrt(Mathf.Pow(10f, -zone.roomHF / 2000f) - 1f), 20f, 20000f);
			}
			return new REVERB_PROPERTIES(zone.decayTime * 1000f, zone.reflectionsDelay * 1000f, Mathf.Min(zone.reverbDelay * 1000f, 100f), zone.HFReference, Mathf.Clamp(zone.decayHFRatio * 100f, 10f, 100f), zone.diffusion, zone.density, Mathf.Clamp(zone.LFReference, 20f, 1000f), Mathf.Clamp(zone.roomLF / 100f, -36f, 12f), highCut, 100f * late / (early + late), Mathf.Clamp(wetLevel, -80f, 20f));
		}
	}
}
