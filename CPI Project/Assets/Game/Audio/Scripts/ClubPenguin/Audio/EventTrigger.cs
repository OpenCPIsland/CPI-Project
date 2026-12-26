using System;
using System.Collections.Generic;
using UnityEngine;

namespace ClubPenguin.Audio
{
	public enum EventTriggerEnterType
	{
		Default,
		OnAudioListener,
		OnTag
	}

	public enum EventTriggerType
	{
		Start,
		Destroy,
		Update,
		Enable,
		Disable,
		TriggerEnter,
		TriggerExit,
		CollisionEnter,
		CollisionExit,
		MouseUp,
		MouseDown,
		MouseOver,
		MouseEnter,
		MouseExit,
		TriggerOnUpdate,
		TriggerEnter2D,
		TriggerExit2D,
		CollisionEnter2D,
		CollisionExit2D,
		OnMouseUpAsButton,
		OnParticleCollision,
		OnJointBreak
	}

	public class EventTrigger : MonoBehaviour
	{
		public TransitionToSnapshotData transitionToSnapshotData;

		public string _eventName = "_UnSet_";

		public EventAction _eventAction;

		public EventTriggerEnterType _eventTriggerOnEnter;

		public string _triggerEnterTag = "";

		public bool _trigger;

		public string _eventValue = "";

		public float _eventParameter = 1f;

		public string _eventParameterName = "";

		public float _delay;

		public int _probability = 100;

		public EventTriggerType _eventTriggerType;

		public bool _ignoreGameObject;

		public GameObject _parentGameObject;

		public int _postCountMax;

		[NonSerialized]
		public int _postCount;

		public void PostEvent()
		{
			if (_probability < 100 && UnityEngine.Random.Range(0, 100) > _probability)
			{
				return;
			}
			if (_postCountMax > 0)
			{
				if (_postCount >= _postCountMax)
				{
					return;
				}
				_postCount++;
			}
			EventManager manager = EventManager.Instance;
			if (manager == null)
			{
				return;
			}
			GameObject parentGameObject = null;
			if (!_ignoreGameObject)
			{
				if (_parentGameObject == null)
				{
					_parentGameObject = base.gameObject;
				}
				parentGameObject = _parentGameObject;
			}
			if (_delay > 0f)
			{
				manager.PostEventDelayed(_eventName, _eventAction, getParameter(), parentGameObject, _delay);
			}
			else
			{
				manager.PostEvent(_eventName, _eventAction, getParameter(), parentGameObject);
			}
		}

		private object getParameter()
		{
			switch (_eventAction)
			{
			case EventAction.SetPitch:
			case EventAction.SetVolume:
			case EventAction.SetPan:
			case EventAction.SetTime:
			case EventAction.SetVolumeProperty:
			case EventAction.SetPitchProperty:
				return _eventParameter;
			case EventAction.SetParameter:
				return new KeyValuePair<string, float>(_eventParameterName, _eventParameter);
			case EventAction.TransitionToSnapshot:
				return transitionToSnapshotData;
			default:
				return _eventValue;
			}
		}

		private void post(EventTriggerType type)
		{
			if (_eventTriggerType == type)
			{
				PostEvent();
			}
		}

		private void postOnTrigger(EventTriggerType type, Component other)
		{
			if (_eventTriggerType != type)
			{
				return;
			}
			if (_eventTriggerOnEnter == EventTriggerEnterType.OnAudioListener)
			{
				if (other.GetComponent<AudioListener>() != null)
				{
					PostEvent();
				}
			}
			else if (_eventTriggerOnEnter != EventTriggerEnterType.OnTag || other.CompareTag(_triggerEnterTag))
			{
				PostEvent();
			}
		}

		private void Start()
		{
			post(EventTriggerType.Start);
			if (_eventTriggerType == EventTriggerType.TriggerOnUpdate)
			{
				_trigger = true;
			}
		}

		private void Update()
		{
			post(EventTriggerType.Update);
			if (_trigger)
			{
				PostEvent();
				_trigger = false;
			}
		}

		private void OnEnable()
		{
			post(EventTriggerType.Enable);
		}

		private void OnDisable()
		{
			post(EventTriggerType.Disable);
		}

		private void OnDestroy()
		{
			post(EventTriggerType.Destroy);
		}

		private void OnTriggerEnter(Collider other)
		{
			postOnTrigger(EventTriggerType.TriggerEnter, other);
		}

		private void OnTriggerExit(Collider other)
		{
			postOnTrigger(EventTriggerType.TriggerExit, other);
		}

		private void OnTriggerEnter2D(Collider2D other)
		{
			postOnTrigger(EventTriggerType.TriggerEnter2D, other);
		}

		private void OnTriggerExit2D(Collider2D other)
		{
			postOnTrigger(EventTriggerType.TriggerExit2D, other);
		}

		private void OnCollisionEnter()
		{
			post(EventTriggerType.CollisionEnter);
		}

		private void OnCollisionExit()
		{
			post(EventTriggerType.CollisionExit);
		}

		private void OnCollisionEnter2D()
		{
			post(EventTriggerType.CollisionEnter2D);
		}

		private void OnCollisionExit2D()
		{
			post(EventTriggerType.CollisionExit2D);
		}

		private void OnParticleCollision()
		{
			post(EventTriggerType.OnParticleCollision);
		}

		private void OnJointBreak()
		{
			post(EventTriggerType.OnJointBreak);
		}

		private void OnMouseUp()
		{
			post(EventTriggerType.MouseUp);
		}

		private void OnMouseDown()
		{
			post(EventTriggerType.MouseDown);
		}

		private void OnMouseOver()
		{
			post(EventTriggerType.MouseOver);
		}

		private void OnMouseEnter()
		{
			post(EventTriggerType.MouseEnter);
		}

		private void OnMouseExit()
		{
			post(EventTriggerType.MouseExit);
		}

		private void OnMouseUpAsButton()
		{
			post(EventTriggerType.OnMouseUpAsButton);
		}
	}
}
