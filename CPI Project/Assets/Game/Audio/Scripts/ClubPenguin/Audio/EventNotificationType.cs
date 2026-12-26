using UnityEngine;

namespace ClubPenguin.Audio
{
	public enum EventNotificationType
	{
		OnPlay,
		OnFinished,
		OnPlayNotHandled
	}

	public delegate void OnEventNotify(EventNotificationType type, string eventName, object info, GameObject gameObject);
}
