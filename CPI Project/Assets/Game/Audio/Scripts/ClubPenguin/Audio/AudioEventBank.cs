using System;
using System.Collections.Generic;
using UnityEngine;

namespace ClubPenguin.Audio
{
	public class AudioEventBank : MonoBehaviour
	{
		public enum StealingBehaviour
		{
			Oldest,
			Newest,
			Farthest,
			None
		}

		public enum ControlType
		{
			None,
			Switch,
			Sequence,
			Outro
		}

		public enum Category
		{
			AMB,
			MUS,
			SFX,
			DIA
		}

		[Serializable]
		public class Group
		{
			public string Name;

			public int Parent = -1;

			[NonSerialized]
			public float Volume = 1f;
		}

		[Serializable]
		public class MusicTransition
		{
			public int From;

			public int To;

			public int Value;
		}

		[Serializable]
		public class Event
		{
			public string Path;

			public int Group = -1;

			public int MaxInstances = 1;

			public StealingBehaviour Stealing;

			public bool MultiplePerObject;

			public bool KeepOnDestroy;

			public int Probability = 100;

			public float Reverb = 1f;

			public float Loudness = 1f;

			public float CurveDistance;

			public Category Category;

			public bool BypassMixer;

			public ControlType Control;

			public string ControlParameter;

			public int ControlCount;

			public int ControlDefault;

			public string[] Switches = new string[0];

			public float Tempo;

			public int WaitSwitch;

			public MusicTransition[] Transitions = new MusicTransition[0];

			public string AudibleSnapshot;

			public string[] AudibleParameters = new string[0];

			[NonSerialized]
			public AudioEventBank Bank;

			[NonSerialized]
			public Event Parent;

			[NonSerialized]
			internal FMOD.Studio.EventDescription Description;

			[NonSerialized]
			public float Volume = 1f;

			[NonSerialized]
			public float Pitch = 1f;

			[NonSerialized]
			public int ControlValue;
		}

		[Serializable]
		public class Listener
		{
			public string EventName;

			public int Target;

			public int Action = -1;

			public int IncomingAction = -1;

			public float Value;

			public string Text;

			[NonSerialized]
			public AudioEventBank Bank;
		}

		[Serializable]
		public class NestedControl
		{
			public int Event;

			public int Parent;

			public int Switch;
		}

		public string[] Banks = new string[0];

		public Group[] Groups = new Group[0];

		public Event[] Events = new Event[0];

		public Listener[] Listeners = new Listener[0];

		public NestedControl[] NestedControls = new NestedControl[0];

		private EventManager manager;

		private void Awake()
		{
			manager = EventManager.Instance;
			if (manager == null)
			{
				return;
			}
			for (int i = 0; i < Groups.Length; i++)
			{
				Groups[i].Volume = 1f;
			}
			for (int i = 0; i < Events.Length; i++)
			{
				Events[i].Bank = this;
				Events[i].Volume = 1f;
				Events[i].Pitch = 1f;
				Events[i].ControlValue = Events[i].ControlDefault;
			}
			for (int i = 0; i < NestedControls.Length; i++)
			{
				Events[NestedControls[i].Event].Parent = Events[NestedControls[i].Parent];
			}
			for (int i = 0; i < Listeners.Length; i++)
			{
				Listeners[i].Bank = this;
			}
			manager.Register(this);
		}

		private void OnDestroy()
		{
			if (manager != null)
			{
				manager.Unregister(this);
			}
		}

		public void StopAll()
		{
			if (manager != null)
			{
				manager.StopBank(this);
			}
		}

		public float GetGroupVolume(int index)
		{
			float volume = 1f;
			while (index >= 0 && index < Groups.Length)
			{
				volume *= Groups[index].Volume;
				index = Groups[index].Parent;
			}
			return volume;
		}

		public bool IsInGroup(int index, int group)
		{
			while (index >= 0 && index < Groups.Length)
			{
				if (index == group)
				{
					return true;
				}
				index = Groups[index].Parent;
			}
			return false;
		}
	}
}
