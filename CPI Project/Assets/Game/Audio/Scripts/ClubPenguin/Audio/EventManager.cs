using System;
using System.Collections.Generic;
using FMODUnity;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace ClubPenguin.Audio
{
	[AutoStaticsCleanup]
	[DefaultExecutionOrder(-100)]
	public partial class EventManager : MonoBehaviour
	{
		private const string MASTER_BANK = "Master";

		private const string STRINGS_BANK = "Master.strings";

		private const string DEFAULT_SNAPSHOT = "Default";

		private const string SNAPSHOT_INTENSITY = "Intensity";

		private const float BANK_UNLOAD_DELAY = 1f;

		private const float MIXER_GAIN = 2.5f;

		private const float MIXER_MUTED = -80f;

		private const float SNAPSHOT_FULL = 100f;

		private const int BEATS_PER_BAR = 4;

		private static readonly float[] bypassGains = new float[4] { 0.4f, 0.316f, 0.316f, 0.4f };

		private class ActiveEvent
		{
			public AudioEventBank.Event Definition;

			public FMOD.Studio.EventInstance Instance;

			public GameObject Owner;

			public string EventName;

			public OnEventNotify Notify;

			public float Volume = 1f;

			public float Pitch = 1f;

			public int ControlValue;

			public bool Stopping;

			public bool EntryPlaying;

			public bool EntryFinished;

			public float CurveVolume = 1f;

			public AudioEventBank.Event Music;

			public int MusicSwitch;

			public int PendingMusicSwitch;

			public double MusicTime = -1.0;
		}

		private class ActiveSnapshot
		{
			public FMOD.Studio.EventInstance Instance;

			public float Intensity;

			public float Target;

			public float Speed;
		}

		private class DelayedEvent
		{
			public string EventName;

			public EventAction Action;

			public object Parameter;

			public bool HasOwner;

			public GameObject Owner;

			public float Time;
		}

		private class PendingPlay
		{
			public AudioEventBank.Event Definition;

			public string EventName;

			public GameObject Owner;

			public OnEventNotify Notify;
		}

		private struct PendingUnload
		{
			public string Bank;

			public float Time;
		}

		private static EventManager instance;

		public Transform Listener;

		private readonly Dictionary<string, List<AudioEventBank.Listener>> listeners = new Dictionary<string, List<AudioEventBank.Listener>>();

		private readonly List<ActiveEvent> activeEvents = new List<ActiveEvent>();

		private readonly List<DelayedEvent> delayedEvents = new List<DelayedEvent>();

		private readonly List<PendingUnload> pendingUnloads = new List<PendingUnload>();

		private readonly List<PendingPlay> pendingPlays = new List<PendingPlay>();

		private readonly Dictionary<string, int> bankReferences = new Dictionary<string, int>();

		private string pendingSnapshot;

		private float pendingSnapshotTime;

		private readonly Dictionary<string, ActiveSnapshot> snapshots = new Dictionary<string, ActiveSnapshot>();

		private readonly List<string> finishedSnapshots = new List<string>();

		private readonly Dictionary<string, float> mixerParameters = new Dictionary<string, float>();

		private readonly float[] categoryVolumes = new float[4] { 1f, 1f, 1f, 1f };

		private int reverbRegions;

		private bool initialized;

		private AudioListener audioListener;

		private bool muted;

		public static EventManager Instance
		{
			get
			{
				if (instance == null)
				{
					instance = FindAnyObjectByType<EventManager>();
				}
				return instance;
			}
		}

		public static bool MasterBanksLoaded
		{
			get
			{
				return RuntimeManager.HasBankLoaded(MASTER_BANK) && RuntimeManager.HasBankLoaded(STRINGS_BANK);
			}
		}

		public Vector3 ListenerPosition
		{
			get
			{
				return (Listener != null) ? Listener.position : Vector3.zero;
			}
		}

		public bool HasListener
		{
			get
			{
				return audioListener != null;
			}
		}

		public void SetAudioListener(AudioListener listener)
		{
			audioListener = listener;
		}

		public void AddReverbRegion()
		{
			reverbRegions++;
			if (reverbRegions == 1)
			{
				applyVolumes();
			}
		}

		public void RemoveReverbRegion()
		{
			reverbRegions--;
			if (reverbRegions == 0 && RuntimeManager.IsInitialized)
			{
				FMOD.REVERB_PROPERTIES properties = FMOD.PRESET.OFF();
				RuntimeManager.CoreSystem.setReverbProperties(0, ref properties);
				applyVolumes();
			}
		}

		private void applyVolumes()
		{
			for (int i = 0; i < activeEvents.Count; i++)
			{
				applyVolume(activeEvents[i]);
			}
		}

		public void SetCategoryVolume(AudioEventBank.Category category, float volume)
		{
			if (categoryVolumes[(int)category] == volume)
			{
				return;
			}
			categoryVolumes[(int)category] = volume;
			for (int i = 0; i < activeEvents.Count; i++)
			{
				if (activeEvents[i].Definition.Category == category)
				{
					applyVolume(activeEvents[i]);
				}
			}
		}

		public void SetMixerParameter(string parameterName, float value)
		{
			if (RuntimeManager.IsInitialized)
			{
				RuntimeManager.StudioSystem.setParameterByName(parameterName, value);
			}
			mixerParameters[parameterName] = value;
			applyAudibility();
		}

		private void applyAudibility()
		{
			for (int i = 0; i < activeEvents.Count; i++)
			{
				if (!string.IsNullOrEmpty(activeEvents[i].Definition.AudibleSnapshot))
				{
					applyVolume(activeEvents[i]);
				}
			}
		}

		private float getAudibility(AudioEventBank.Event definition)
		{
			if (string.IsNullOrEmpty(definition.AudibleSnapshot))
			{
				return 1f;
			}
			for (int i = 0; i < definition.AudibleParameters.Length; i++)
			{
				float value;
				if (mixerParameters.TryGetValue(definition.AudibleParameters[i], out value) && value > MIXER_MUTED)
				{
					return 1f;
				}
			}
			ActiveSnapshot snapshot;
			return snapshots.TryGetValue(definition.AudibleSnapshot, out snapshot) ? (snapshot.Intensity / SNAPSHOT_FULL) : 0f;
		}

		private void Awake()
		{
			instance = this;
			initialize();
		}

		private void OnDestroy()
		{
			if (instance == this)
			{
				instance = null;
			}
		}

		private void initialize()
		{
			if (!initialized)
			{
				initialized = true;
				RuntimeManager.LoadBank(MASTER_BANK);
				RuntimeManager.LoadBank(STRINGS_BANK);
			}
		}

		public void Register(AudioEventBank bank)
		{
			initialize();
			for (int i = 0; i < bank.Banks.Length; i++)
			{
				int references;
				bankReferences.TryGetValue(bank.Banks[i], out references);
				bankReferences[bank.Banks[i]] = references + 1;
				if (references == 0)
				{
					RuntimeManager.LoadBank(bank.Banks[i]);
				}
			}
			for (int i = 0; i < bank.Listeners.Length; i++)
			{
				AudioEventBank.Listener listener = bank.Listeners[i];
				List<AudioEventBank.Listener> list;
				if (!listeners.TryGetValue(listener.EventName, out list))
				{
					list = new List<AudioEventBank.Listener>();
					listeners.Add(listener.EventName, list);
				}
				list.Add(listener);
			}
		}

		public void Unregister(AudioEventBank bank)
		{
			for (int i = 0; i < bank.Listeners.Length; i++)
			{
				AudioEventBank.Listener listener = bank.Listeners[i];
				List<AudioEventBank.Listener> list;
				if (listeners.TryGetValue(listener.EventName, out list))
				{
					list.Remove(listener);
					if (list.Count == 0)
					{
						listeners.Remove(listener.EventName);
					}
				}
			}
			if (!RuntimeManager.IsInitialized)
			{
				return;
			}
			for (int i = activeEvents.Count - 1; i >= 0; i--)
			{
				ActiveEvent activeEvent = activeEvents[i];
				if (activeEvent.Definition.Bank == bank)
				{
					activeEvents.RemoveAt(i);
					activeEvent.Instance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
					activeEvent.Instance.release();
				}
			}
			for (int i = pendingPlays.Count - 1; i >= 0; i--)
			{
				if (pendingPlays[i].Definition.Bank == bank)
				{
					pendingPlays.RemoveAt(i);
				}
			}
			for (int i = 0; i < bank.Banks.Length; i++)
			{
				PendingUnload pendingUnload = default(PendingUnload);
				pendingUnload.Bank = bank.Banks[i];
				pendingUnload.Time = Time.realtimeSinceStartup + BANK_UNLOAD_DELAY;
				pendingUnloads.Add(pendingUnload);
			}
		}

		public void StopBank(AudioEventBank bank)
		{
			if (!RuntimeManager.IsInitialized)
			{
				return;
			}
			for (int i = pendingPlays.Count - 1; i >= 0; i--)
			{
				if (pendingPlays[i].Definition.Bank == bank)
				{
					pendingPlays.RemoveAt(i);
				}
			}
			for (int i = activeEvents.Count - 1; i >= 0; i--)
			{
				if (activeEvents[i].Definition.Bank == bank)
				{
					stopEvent(activeEvents[i], true);
				}
			}
		}

		public void StopAll()
		{
			if (!RuntimeManager.IsInitialized)
			{
				return;
			}
			pendingPlays.Clear();
			for (int i = activeEvents.Count - 1; i >= 0; i--)
			{
				stopEvent(activeEvents[i], true);
			}
		}

		public bool PostEvent(string eventName)
		{
			return postEvent(eventName, EventAction.PlaySound, null, null, null);
		}

		public bool PostEvent(string eventName, GameObject parentGameObject)
		{
			return postEvent(eventName, EventAction.PlaySound, null, parentGameObject, null);
		}

		public bool PostEvent(string eventName, EventAction eventAction)
		{
			return postEvent(eventName, eventAction, null, null, null);
		}

		public bool PostEvent(string eventName, EventAction eventAction, GameObject parentGameObject)
		{
			return postEvent(eventName, eventAction, null, parentGameObject, null);
		}

		public bool PostEvent(string eventName, EventAction eventAction, object parameter)
		{
			return postEvent(eventName, eventAction, parameter, null, null);
		}

		public bool PostEvent(string eventName, EventAction eventAction, object parameter, GameObject parentGameObject)
		{
			return postEvent(eventName, eventAction, parameter, parentGameObject, null);
		}

		public bool PostEventNotify(string eventName, OnEventNotify onEventNotify)
		{
			return postEvent(eventName, EventAction.PlaySound, null, null, onEventNotify);
		}

		public bool PostEventNotify(string eventName, GameObject parentGameObject, OnEventNotify onEventNotify)
		{
			return postEvent(eventName, EventAction.PlaySound, null, parentGameObject, onEventNotify);
		}

		public bool PostEventNotify(string eventName, EventAction eventAction, OnEventNotify onEventNotify)
		{
			return postEvent(eventName, eventAction, null, null, onEventNotify);
		}

		public bool PostEventNotify(string eventName, EventAction eventAction, object parameter, OnEventNotify onEventNotify)
		{
			return postEvent(eventName, eventAction, parameter, null, onEventNotify);
		}

		public bool PostEventNotify(string eventName, EventAction eventAction, object parameter, GameObject parentGameObject, OnEventNotify onEventNotify)
		{
			return postEvent(eventName, eventAction, parameter, parentGameObject, onEventNotify);
		}

		public void PostEventDelayed(string eventName, EventAction eventAction, object parameter, GameObject parentGameObject, float delay)
		{
			DelayedEvent delayedEvent = new DelayedEvent();
			delayedEvent.EventName = eventName;
			delayedEvent.Action = eventAction;
			delayedEvent.Parameter = parameter;
			delayedEvent.HasOwner = parentGameObject != null;
			delayedEvent.Owner = parentGameObject;
			delayedEvent.Time = Time.realtimeSinceStartup + delay;
			delayedEvents.Add(delayedEvent);
		}

		public bool SetParameter(string eventName, string parameterName, float value, GameObject parentGameObject = null)
		{
			return postEvent(eventName, EventAction.SetParameter, new KeyValuePair<string, float>(parameterName, value), parentGameObject, null);
		}

		public bool IsEventActive(string eventName, GameObject parentGameObject)
		{
			List<AudioEventBank.Listener> list;
			if (string.IsNullOrEmpty(eventName) || !listeners.TryGetValue(eventName, out list))
			{
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].Target < 0)
				{
					continue;
				}
				AudioEventBank.Event definition = list[i].Bank.Events[list[i].Target];
				for (int j = 0; j < pendingPlays.Count; j++)
				{
					if (pendingPlays[j].Definition == definition && (parentGameObject == null || pendingPlays[j].Owner == parentGameObject))
					{
						return true;
					}
				}
				for (int j = 0; j < activeEvents.Count; j++)
				{
					if (activeEvents[j].Definition == definition && (parentGameObject == null || activeEvents[j].Owner == parentGameObject))
					{
						return true;
					}
				}
			}
			return false;
		}

		private bool postEvent(string eventName, EventAction eventAction, object parameter, GameObject parentGameObject, OnEventNotify onEventNotify)
		{
			if (!RuntimeManager.IsInitialized)
			{
				return false;
			}
			if (eventAction == EventAction.TransitionToSnapshot)
			{
				TransitionToSnapshotData data = parameter as TransitionToSnapshotData;
				if (data != null)
				{
					transitionToSnapshot(data._snapshot, data._timeToReach);
				}
				return data != null;
			}
			List<AudioEventBank.Listener> list;
			if (string.IsNullOrEmpty(eventName) || !listeners.TryGetValue(eventName, out list))
			{
				return false;
			}
			GameObject owner = (parentGameObject != null) ? parentGameObject : base.gameObject;
			bool result = false;
			for (int i = 0; i < list.Count; i++)
			{
				AudioEventBank.Listener listener = list[i];
				EventAction action = eventAction;
				object value = parameter;
				if (listener.Action >= 0)
				{
					if (listener.IncomingAction >= 0 && listener.IncomingAction != (int)eventAction)
					{
						continue;
					}
					action = (EventAction)listener.Action;
					if (action == EventAction.SetVolume || action == EventAction.SetPitch)
					{
						value = listener.Value;
					}
					else if (action == EventAction.SetSwitch)
					{
						value = listener.Text;
					}
				}
				if (listener.Target < 0)
				{
					result |= processGroup(listener.Bank, -listener.Target - 1, action, value);
				}
				else
				{
					result |= processEvent(listener.Bank.Events[listener.Target], eventName, action, value, owner, onEventNotify);
				}
			}
			return result;
		}

		private bool processGroup(AudioEventBank bank, int group, EventAction action, object parameter)
		{
			if (action == EventAction.SetVolume)
			{
				bank.Groups[group].Volume = Convert.ToSingle(parameter);
			}
			else if (action != EventAction.StopSound && action != EventAction.StopAll && action != EventAction.PauseSound && action != EventAction.UnpauseSound)
			{
				return false;
			}
			for (int i = activeEvents.Count - 1; i >= 0; i--)
			{
				ActiveEvent activeEvent = activeEvents[i];
				if (activeEvent.Definition.Bank != bank || !bank.IsInGroup(activeEvent.Definition.Group, group))
				{
					continue;
				}
				switch (action)
				{
				case EventAction.SetVolume:
					applyVolume(activeEvent);
					break;
				case EventAction.PauseSound:
					activeEvent.Instance.setPaused(true);
					break;
				case EventAction.UnpauseSound:
					activeEvent.Instance.setPaused(false);
					break;
				default:
					stopEvent(activeEvent, false);
					break;
				}
			}
			return true;
		}

		private bool processEvent(AudioEventBank.Event definition, string eventName, EventAction action, object parameter, GameObject owner, OnEventNotify onEventNotify)
		{
			switch (action)
			{
			case EventAction.PlaySound:
			case EventAction.PlayScheduled:
				return playEvent(definition, eventName, owner, onEventNotify);
			case EventAction.LoadAudio:
				return getDescription(definition) && definition.Description.loadSampleData() == FMOD.RESULT.OK;
			case EventAction.UnloadAudio:
				return getDescription(definition) && definition.Description.unloadSampleData() == FMOD.RESULT.OK;
			}
			if (definition.Parent != null && (action == EventAction.SetSwitch || action == EventAction.AdvanceSequence || action == EventAction.ResetSequence))
			{
				return processNestedControl(definition, action, parameter as string, owner);
			}
			if (action == EventAction.StopSound || action == EventAction.StopScheduled || action == EventAction.StopAll)
			{
				for (int i = pendingPlays.Count - 1; i >= 0; i--)
				{
					if (pendingPlays[i].Definition == definition && (action == EventAction.StopAll || pendingPlays[i].Owner == owner))
					{
						pendingPlays.RemoveAt(i);
					}
				}
			}
			bool found = false;
			if (action != EventAction.StopAll)
			{
				for (int i = activeEvents.Count - 1; i >= 0; i--)
				{
					if (activeEvents[i].Definition == definition && activeEvents[i].Owner == owner)
					{
						found = true;
						applyAction(activeEvents[i], action, parameter, false);
					}
				}
			}
			if (found || action == EventAction.StopSound || action == EventAction.StopScheduled)
			{
				if (action == EventAction.SetSwitch)
				{
					setDefaultSwitch(definition, parameter as string);
				}
				return found;
			}
			switch (action)
			{
			case EventAction.SetVolume:
				definition.Volume = Convert.ToSingle(parameter);
				break;
			case EventAction.SetPitch:
				definition.Pitch = Convert.ToSingle(parameter);
				break;
			case EventAction.SetSwitch:
				setDefaultSwitch(definition, parameter as string);
				return true;
			case EventAction.SetParameter:
				return false;
			}
			for (int i = activeEvents.Count - 1; i >= 0; i--)
			{
				if (activeEvents[i].Definition == definition)
				{
					applyAction(activeEvents[i], action, parameter, true);
				}
			}
			return true;
		}

		private bool processNestedControl(AudioEventBank.Event definition, EventAction action, string switchName, GameObject owner)
		{
			bool found = false;
			for (int i = 0; i < activeEvents.Count; i++)
			{
				if (activeEvents[i].Definition != definition.Parent || activeEvents[i].Owner != owner)
				{
					continue;
				}
				float value = 0f;
				if (action == EventAction.SetSwitch)
				{
					value = Array.IndexOf(definition.Switches, switchName);
					if (definition.Tempo > 0f)
					{
						found |= setMusicSwitch(activeEvents[i], definition, (int)value);
						continue;
					}
				}
				else if (action == EventAction.AdvanceSequence)
				{
					activeEvents[i].Instance.getParameterByName(definition.ControlParameter, out value);
					value = Mathf.Min(value + 1f, definition.ControlCount - 1);
				}
				if (value >= 0f)
				{
					activeEvents[i].Instance.setParameterByName(definition.ControlParameter, value);
					found = true;
				}
			}
			return found;
		}

		private bool setMusicSwitch(ActiveEvent activeEvent, AudioEventBank.Event definition, int value)
		{
			if (activeEvent.Music != definition)
			{
				return false;
			}
			for (int i = 0; i < definition.Transitions.Length; i++)
			{
				if (definition.Transitions[i].From == activeEvent.MusicSwitch && definition.Transitions[i].To == value)
				{
					activeEvent.PendingMusicSwitch = definition.Transitions[i].Value;
					activeEvent.MusicTime = getMusicTime(definition, 1);
					return true;
				}
			}
			return false;
		}

		private double getMusicTime(AudioEventBank.Event definition, int beats)
		{
			double beat = 60.0 / definition.Tempo;
			double length = beat * beats;
			return Math.Ceiling((Time.realtimeSinceStartupAsDouble + beat) / length) * length;
		}

		private void updateMusic(ActiveEvent activeEvent)
		{
			if (activeEvent.MusicTime >= 0.0 && Time.realtimeSinceStartupAsDouble >= activeEvent.MusicTime)
			{
				activeEvent.MusicTime = -1.0;
				activeEvent.MusicSwitch = activeEvent.PendingMusicSwitch;
				activeEvent.Instance.setParameterByName(activeEvent.Music.ControlParameter, activeEvent.MusicSwitch);
			}
		}

		private void resetNestedControls(ActiveEvent activeEvent, int value)
		{
			activeEvent.Music = null;
			activeEvent.MusicTime = -1.0;
			AudioEventBank bank = activeEvent.Definition.Bank;
			for (int i = 0; i < bank.NestedControls.Length; i++)
			{
				AudioEventBank.Event nested = bank.Events[bank.NestedControls[i].Event];
				if (nested.Parent == activeEvent.Definition && bank.NestedControls[i].Switch == value)
				{
					if (nested.Tempo > 0f)
					{
						activeEvent.Music = nested;
						activeEvent.MusicSwitch = nested.ControlDefault;
						activeEvent.PendingMusicSwitch = nested.ControlDefault;
						activeEvent.MusicTime = getMusicTime(nested, BEATS_PER_BAR);
						activeEvent.Instance.setParameterByName(nested.ControlParameter, nested.WaitSwitch);
						continue;
					}
					activeEvent.Instance.setParameterByName(nested.ControlParameter, nested.ControlDefault);
				}
			}
		}

		private void applyAction(ActiveEvent activeEvent, EventAction action, object parameter, bool shared)
		{
			switch (action)
			{
			case EventAction.StopSound:
			case EventAction.StopScheduled:
			case EventAction.StopAll:
				stopEvent(activeEvent, false);
				break;
			case EventAction.PauseSound:
				activeEvent.Instance.setPaused(true);
				break;
			case EventAction.UnpauseSound:
				activeEvent.Instance.setPaused(false);
				break;
			case EventAction.SetVolume:
				activeEvent.Volume = shared ? 1f : Convert.ToSingle(parameter);
				applyVolume(activeEvent);
				break;
			case EventAction.SetPitch:
				activeEvent.Pitch = shared ? 1f : Convert.ToSingle(parameter);
				activeEvent.Instance.setPitch(activeEvent.Definition.Pitch * activeEvent.Pitch);
				break;
			case EventAction.SetTime:
				activeEvent.Instance.setTimelinePosition((int)(Convert.ToSingle(parameter) * 1000f));
				break;
			case EventAction.SetSwitch:
				if (activeEvent.Definition.Control == AudioEventBank.ControlType.Switch)
				{
					int index = Array.IndexOf(activeEvent.Definition.Switches, parameter as string);
					if (index >= 0)
					{
						setControl(activeEvent, index);
					}
				}
				break;
			case EventAction.AdvanceSequence:
				if (activeEvent.Definition.Control == AudioEventBank.ControlType.Sequence && activeEvent.ControlValue < activeEvent.Definition.ControlCount - 1)
				{
					if (activeEvent.Definition.Category == AudioEventBank.Category.DIA)
					{
						stopSequenceEntry(activeEvent);
					}
					setControl(activeEvent, activeEvent.ControlValue + 1);
				}
				break;
			case EventAction.ResetSequence:
				if (activeEvent.Definition.Control == AudioEventBank.ControlType.Sequence)
				{
					setControl(activeEvent, 0);
				}
				break;
			case EventAction.SetParameter:
				if (parameter is KeyValuePair<string, float>)
				{
					KeyValuePair<string, float> pair = (KeyValuePair<string, float>)parameter;
					activeEvent.Instance.setParameterByName(pair.Key, pair.Value);
				}
				break;
			}
		}

		private void setDefaultSwitch(AudioEventBank.Event definition, string switchName)
		{
			if (definition.Control == AudioEventBank.ControlType.Switch)
			{
				int index = Array.IndexOf(definition.Switches, switchName);
				if (index >= 0)
				{
					definition.ControlValue = index;
				}
			}
		}

		private bool playEvent(AudioEventBank.Event definition, string eventName, GameObject owner, OnEventNotify onEventNotify)
		{
			if (definition.Probability < 100 && UnityEngine.Random.Range(0, 100) > definition.Probability)
			{
				return false;
			}
			if (!getDescription(definition))
			{
				if (RuntimeManager.HaveAllBanksLoaded)
				{
					return false;
				}
				PendingPlay pendingPlay = new PendingPlay();
				pendingPlay.Definition = definition;
				pendingPlay.EventName = eventName;
				pendingPlay.Owner = owner;
				pendingPlay.Notify = onEventNotify;
				pendingPlays.Add(pendingPlay);
				return true;
			}
			return startEvent(definition, eventName, owner, onEventNotify);
		}

		private bool startEvent(AudioEventBank.Event definition, string eventName, GameObject owner, OnEventNotify onEventNotify)
		{
			int count = 0;
			ActiveEvent existing = null;
			for (int i = 0; i < activeEvents.Count; i++)
			{
				if (activeEvents[i].Definition == definition)
				{
					count++;
					if (!definition.MultiplePerObject && existing == null && activeEvents[i].Owner == owner)
					{
						existing = activeEvents[i];
					}
				}
			}
			if (existing == null && count >= definition.MaxInstances)
			{
				existing = getInstanceToSteal(definition);
				if (existing == null)
				{
					return false;
				}
			}
			if (existing != null)
			{
				activeEvents.Remove(existing);
				existing.Instance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
				existing.Instance.release();
			}
			FMOD.Studio.EventInstance eventInstance;
			if (definition.Description.createInstance(out eventInstance) != FMOD.RESULT.OK)
			{
				return false;
			}
			ActiveEvent activeEvent = new ActiveEvent();
			activeEvent.Definition = definition;
			activeEvent.Instance = eventInstance;
			activeEvent.Owner = owner;
			activeEvent.EventName = eventName;
			activeEvent.Notify = onEventNotify;
			if (definition.Control != AudioEventBank.ControlType.None)
			{
				setControl(activeEvent, (definition.Control == AudioEventBank.ControlType.Switch) ? definition.ControlValue : 0);
			}
			applyVolume(activeEvent);
			eventInstance.setPitch(definition.Pitch);
			bool is3D;
			definition.Description.is3D(out is3D);
			if (is3D)
			{
				RuntimeManager.AttachInstanceToGameObject(eventInstance, owner, true);
			}
			eventInstance.start();
			activeEvents.Add(activeEvent);
			return true;
		}

		private bool getDescription(AudioEventBank.Event definition)
		{
			if (definition.Description.isValid())
			{
				return true;
			}
			return RuntimeManager.StudioSystem.getEvent("event:/" + definition.Path, out definition.Description) == FMOD.RESULT.OK;
		}

		private ActiveEvent getInstanceToSteal(AudioEventBank.Event definition)
		{
			ActiveEvent result = null;
			float distance = -1f;
			for (int i = 0; i < activeEvents.Count; i++)
			{
				ActiveEvent activeEvent = activeEvents[i];
				if (activeEvent.Definition != definition)
				{
					continue;
				}
				if (activeEvent.EntryFinished)
				{
					return activeEvent;
				}
				switch (definition.Stealing)
				{
				case AudioEventBank.StealingBehaviour.Oldest:
					return activeEvent;
				case AudioEventBank.StealingBehaviour.Newest:
					result = activeEvent;
					break;
				case AudioEventBank.StealingBehaviour.Farthest:
					if (activeEvent.Owner == null)
					{
						return activeEvent;
					}
					float sqrMagnitude = (activeEvent.Owner.transform.position - ListenerPosition).sqrMagnitude;
					if (sqrMagnitude > distance)
					{
						distance = sqrMagnitude;
						result = activeEvent;
					}
					break;
				}
			}
			return result;
		}

		private void stopEvent(ActiveEvent activeEvent, bool skipOutro)
		{
			if (!skipOutro && !activeEvent.Stopping && activeEvent.Definition.Control == AudioEventBank.ControlType.Outro)
			{
				setControl(activeEvent, 1);
			}
			else
			{
				activeEvent.Instance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
			}
			activeEvent.Stopping = true;
		}

		private void setControl(ActiveEvent activeEvent, int value)
		{
			if (activeEvent.ControlValue != value)
			{
				resetNestedControls(activeEvent, value);
			}
			activeEvent.ControlValue = value;
			activeEvent.EntryFinished = false;
			activeEvent.Instance.setParameterByName(activeEvent.Definition.ControlParameter, value);
		}

		private void applyVolume(ActiveEvent activeEvent)
		{
			AudioEventBank.Event definition = activeEvent.Definition;
			float volume = definition.Volume * activeEvent.Volume * definition.Bank.GetGroupVolume(definition.Group) * getAudibility(definition);
			float categoryVolume = categoryVolumes[(int)definition.Category];
			float loudness = definition.Loudness * volume * categoryVolume;
			if (loudness > 1f)
			{
				volume /= loudness;
			}
			float bypassGain = definition.BypassMixer ? bypassGains[(int)definition.Category] : 1f;
			activeEvent.Instance.setVolume(volume * bypassGain * getCurveVolume(activeEvent));
			activeEvent.Instance.setReverbLevel(0, (reverbRegions > 0) ? (definition.Reverb * Mathf.Min(loudness, 1f) / (MIXER_GAIN * bypassGain)) : 0f);
		}

		private float getCurveVolume(ActiveEvent activeEvent)
		{
			if (activeEvent.Definition.CurveDistance > 0f && activeEvent.Owner != null)
			{
				float distance = Vector3.Distance(activeEvent.Owner.transform.position, ListenerPosition);
				activeEvent.CurveVolume = Mathf.SmoothStep(1f, 0f, distance / activeEvent.Definition.CurveDistance);
			}
			return activeEvent.CurveVolume;
		}

		private void transitionToSnapshot(string snapshotName, float timeToReach)
		{
			pendingSnapshot = null;
			float speed = (timeToReach > 0f) ? (100f / timeToReach) : float.MaxValue;
			foreach (KeyValuePair<string, ActiveSnapshot> pair in snapshots)
			{
				pair.Value.Target = 0f;
				pair.Value.Speed = speed;
			}
			if (string.IsNullOrEmpty(snapshotName) || snapshotName == DEFAULT_SNAPSHOT)
			{
				return;
			}
			ActiveSnapshot snapshot;
			if (!snapshots.TryGetValue(snapshotName, out snapshot))
			{
				FMOD.Studio.EventDescription description;
				if (RuntimeManager.StudioSystem.getEvent("snapshot:/" + snapshotName, out description) != FMOD.RESULT.OK)
				{
					if (!MasterBanksLoaded)
					{
						pendingSnapshot = snapshotName;
						pendingSnapshotTime = timeToReach;
					}
					return;
				}
				snapshot = new ActiveSnapshot();
				description.createInstance(out snapshot.Instance);
				snapshot.Instance.setParameterByName(SNAPSHOT_INTENSITY, 0f);
				snapshot.Instance.start();
				snapshots.Add(snapshotName, snapshot);
			}
			snapshot.Target = 100f;
			snapshot.Speed = speed;
		}

		private void Update()
		{
			if (!RuntimeManager.IsInitialized)
			{
				return;
			}
			updatePendingPlays();
			updateEvents();
			updateSnapshots();
			updateDelayedEvents();
			updateUnloads();
		}

		private void LateUpdate()
		{
			if (audioListener == null || !audioListener.isActiveAndEnabled)
			{
				audioListener = FindAnyObjectByType<AudioListener>();
			}
			if (audioListener != null && Listener != null)
			{
				Listener.SetPositionAndRotation(audioListener.transform.position, audioListener.transform.rotation);
			}
			updateMute();
		}

		private void updateMute()
		{
			bool mute = audioListener == null;
			FMOD.ChannelGroup masterGroup;
			if (muted != mute && RuntimeManager.IsInitialized && RuntimeManager.CoreSystem.getMasterChannelGroup(out masterGroup) == FMOD.RESULT.OK && masterGroup.setMute(mute) == FMOD.RESULT.OK)
			{
				muted = mute;
			}
		}

		private void updatePendingPlays()
		{
			if (pendingSnapshot != null && MasterBanksLoaded)
			{
				transitionToSnapshot(pendingSnapshot, pendingSnapshotTime);
			}
			for (int i = 0; i < pendingPlays.Count; i++)
			{
				PendingPlay pendingPlay = pendingPlays[i];
				bool available = getDescription(pendingPlay.Definition);
				if ((pendingPlay.Owner == null && !pendingPlay.Definition.KeepOnDestroy) || (!available && RuntimeManager.HaveAllBanksLoaded))
				{
					pendingPlays.RemoveAt(i);
					i--;
				}
				else if (available)
				{
					pendingPlays.RemoveAt(i);
					i--;
					startEvent(pendingPlay.Definition, pendingPlay.EventName, (pendingPlay.Owner != null) ? pendingPlay.Owner : base.gameObject, pendingPlay.Notify);
				}
			}
		}

		private void updateEvents()
		{
			for (int i = activeEvents.Count - 1; i >= 0; i--)
			{
				if (i >= activeEvents.Count)
				{
					continue;
				}
				ActiveEvent activeEvent = activeEvents[i];
				if (activeEvent.Music != null)
				{
					updateMusic(activeEvent);
				}
				if (activeEvent.Definition.CurveDistance > 0f)
				{
					applyVolume(activeEvent);
				}
				FMOD.Studio.PLAYBACK_STATE state;
				if (activeEvent.Instance.getPlaybackState(out state) != FMOD.RESULT.OK || state == FMOD.Studio.PLAYBACK_STATE.STOPPED)
				{
					activeEvents.RemoveAt(i);
					activeEvent.Instance.release();
					if (!activeEvent.EntryFinished)
					{
						notifyFinished(activeEvent);
					}
				}
				else if (activeEvent.Owner == null && !activeEvent.Definition.KeepOnDestroy && !activeEvent.Stopping)
				{
					stopEvent(activeEvent, true);
				}
				else if (activeEvent.Definition.Control == AudioEventBank.ControlType.Sequence)
				{
					updateSequenceEntry(activeEvent);
				}
			}
		}

		private void updateSequenceEntry(ActiveEvent activeEvent)
		{
			FMOD.ChannelGroup channelGroup;
			bool playing;
			if (activeEvent.Instance.getChannelGroup(out channelGroup) != FMOD.RESULT.OK || channelGroup.isPlaying(out playing) != FMOD.RESULT.OK)
			{
				return;
			}
			if (playing)
			{
				activeEvent.EntryPlaying = true;
			}
			else if (activeEvent.EntryPlaying)
			{
				activeEvent.EntryPlaying = false;
				activeEvent.EntryFinished = true;
				notifyFinished(activeEvent);
			}
		}

		private void stopSequenceEntry(ActiveEvent activeEvent)
		{
			FMOD.ChannelGroup channelGroup;
			if (activeEvent.Instance.getChannelGroup(out channelGroup) == FMOD.RESULT.OK)
			{
				channelGroup.stop();
			}
			activeEvent.EntryPlaying = false;
		}

		private void notifyFinished(ActiveEvent activeEvent)
		{
			if (activeEvent.Notify != null)
			{
				activeEvent.Notify(EventNotificationType.OnFinished, activeEvent.EventName, null, activeEvent.Owner);
			}
		}

		private void updateSnapshots()
		{
			if (snapshots.Count == 0)
			{
				return;
			}
			finishedSnapshots.Clear();
			bool changed = false;
			foreach (KeyValuePair<string, ActiveSnapshot> pair in snapshots)
			{
				ActiveSnapshot snapshot = pair.Value;
				if (snapshot.Intensity != snapshot.Target)
				{
					snapshot.Intensity = (snapshot.Speed == float.MaxValue) ? snapshot.Target : Mathf.MoveTowards(snapshot.Intensity, snapshot.Target, snapshot.Speed * Time.unscaledDeltaTime);
					snapshot.Instance.setParameterByName(SNAPSHOT_INTENSITY, snapshot.Intensity);
					changed = true;
				}
				if (snapshot.Intensity == 0f && snapshot.Target == 0f)
				{
					finishedSnapshots.Add(pair.Key);
				}
			}
			for (int i = 0; i < finishedSnapshots.Count; i++)
			{
				ActiveSnapshot snapshot = snapshots[finishedSnapshots[i]];
				snapshot.Instance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
				snapshot.Instance.release();
				snapshots.Remove(finishedSnapshots[i]);
			}
			if (changed)
			{
				applyAudibility();
			}
		}

		private void updateDelayedEvents()
		{
			for (int i = delayedEvents.Count - 1; i >= 0; i--)
			{
				DelayedEvent delayedEvent = delayedEvents[i];
				if (Time.realtimeSinceStartup >= delayedEvent.Time)
				{
					delayedEvents.RemoveAt(i);
					if (!delayedEvent.HasOwner || delayedEvent.Owner != null)
					{
						postEvent(delayedEvent.EventName, delayedEvent.Action, delayedEvent.Parameter, delayedEvent.Owner, null);
					}
				}
			}
		}

		private void updateUnloads()
		{
			for (int i = pendingUnloads.Count - 1; i >= 0; i--)
			{
				string bank = pendingUnloads[i].Bank;
				if (Time.realtimeSinceStartup >= pendingUnloads[i].Time && (RuntimeManager.HasBankLoaded(bank) || RuntimeManager.HaveAllBanksLoaded))
				{
					pendingUnloads.RemoveAt(i);
					bankReferences[bank]--;
					if (bankReferences[bank] == 0)
					{
						RuntimeManager.UnloadBank(bank);
					}
				}
			}
		}
	}
}
