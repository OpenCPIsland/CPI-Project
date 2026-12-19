using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace hg.ApiWebKit.apis
{
	[AutoStaticsCleanup]
	public abstract partial class Singleton<T> : SingletonBehavior where T : SingletonBehavior
	{
		private static T _instance;

		[NoAutoStaticsCleanup]
		private static object _lock = new object();

		private static bool applicationIsQuitting = false;

		public static T Instance
		{
			get
			{
				if (!Application.isEditor && applicationIsQuitting)
				{
					Debug.LogWarning(string.Concat("[Singleton] Instance '", typeof(T), "' already destroyed on application quit. Won't create again - returning null."));
					return (T)null;
				}
				lock (_lock)
				{
					if ((Object)_instance == (Object)null)
					{
				_instance = Object.FindAnyObjectByType<T>();
				if (Object.FindObjectsByType<T>().Length > 1)
						{
							Debug.LogError("[Singleton] Something went really wrong  - there should never be more than 1 singleton! Reopenning the scene might fix it.");
							return _instance;
						}
						if ((Object)_instance == (Object)null)
						{
							GameObject gameObject = Configuration.Bootstrap();
							_instance = gameObject.AddComponent<T>();
							_instance.InstanceCreated(gameObject);
						}
						else
						{
							Debug.Log("[Singleton] Using instance already created: " + _instance.gameObject.name);
						}
					}
					return _instance;
				}
			}
		}

		public void OnDestroy()
		{
			applicationIsQuitting = true;
		}
	}
}
