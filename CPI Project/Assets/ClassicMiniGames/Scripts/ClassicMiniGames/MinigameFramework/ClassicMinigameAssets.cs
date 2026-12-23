using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using ClubPenguin.Classic;
using Unity.Scripting.LifecycleManagement;
using Object = UnityEngine.Object;

[AutoStaticsCleanup]
public static partial class ClassicMinigameAssets
{
	private const string LABEL = "classicminigames.sa.unity3d.txt";

	private static AsyncOperationHandle<IList<IResourceLocation>> s_locations;

	private static AsyncOperationHandle<IList<IAssetBundleResource>> s_bundles;

	private static bool s_ready;

	private static string[] s_keys;

	public static bool IsReady
	{
		get
		{
			return s_ready;
		}
	}

	public static IEnumerator Preload()
	{
		Begin();
		while (!s_ready)
		{
			yield return null;
		}
	}

	public static void Begin()
	{
		if (s_ready || s_locations.IsValid() || s_bundles.IsValid())
		{
			return;
		}
		s_locations = Addressables.LoadResourceLocationsAsync(LABEL);
		s_locations.Completed += OnLocations;
	}

	public static void Release()
	{
		if (s_locations.IsValid())
		{
			Addressables.Release(s_locations);
		}
		if (s_bundles.IsValid())
		{
			Addressables.Release(s_bundles);
		}
		s_locations = default(AsyncOperationHandle<IList<IResourceLocation>>);
		s_bundles = default(AsyncOperationHandle<IList<IAssetBundleResource>>);
		s_ready = false;
		s_keys = null;
	}

	public static T Load<T>(string _path) where T : Object
	{
		if (typeof(Component).IsAssignableFrom(typeof(T)))
		{
			GameObject gameObject = Load<GameObject>(_path);
			return (gameObject != null) ? (gameObject.GetComponent(typeof(T)) as T) : null;
		}
		EnsureReady();
		IResourceLocation location = Locate(_path, typeof(T));
		if (location == null)
		{
			return null;
		}
		AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(location);
		T result = handle.WaitForCompletion();
		bool succeeded = handle.Status == AsyncOperationStatus.Succeeded;
		Addressables.Release(handle);
		return succeeded ? result : null;
	}

	public static T[] LoadAll<T>(string _path) where T : Object
	{
		EnsureReady();
		string folder = _path.TrimEnd('/');
		string prefix = folder + "/";
		bool asList = typeof(T) == typeof(Sprite);
		List<T> result = new List<T>();
		if (Locate(folder, typeof(T)) != null)
		{
			AddAll(folder, result);
			return result.ToArray();
		}
		string[] keys = GetKeys();
		for (int i = 0; i < keys.Length; i++)
		{
			string key = keys[i];
			if (key != folder && !key.StartsWith(prefix, StringComparison.Ordinal))
			{
				continue;
			}
			if (key == folder || asList)
			{
				AddAll(key, result);
			}
			else
			{
				T asset = Load<T>(key);
				if (asset != null)
				{
					result.Add(asset);
				}
			}
		}
		return result.ToArray();
	}

	public static AsyncOperationHandle<T> LoadAsync<T>(string _path) where T : Object
	{
		IResourceLocation location = Locate(_path, typeof(T));
		if (location == null)
		{
			return default(AsyncOperationHandle<T>);
		}
		return Addressables.LoadAssetAsync<T>(location);
	}

	private static void AddAll<T>(string _key, List<T> _result) where T : Object
	{
		if (Locate(_key, typeof(T)) == null)
		{
			return;
		}
		AsyncOperationHandle<IList<T>> handle = Addressables.LoadAssetAsync<IList<T>>(_key);
		IList<T> list = handle.WaitForCompletion();
		if (handle.Status == AsyncOperationStatus.Succeeded && list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					_result.Add(list[i]);
				}
			}
		}
		Addressables.Release(handle);
	}

	private static IResourceLocation Locate(string _key, Type _type)
	{
		if (string.IsNullOrEmpty(_key))
		{
			return null;
		}
		foreach (IResourceLocator locator in Addressables.ResourceLocators)
		{
			IList<IResourceLocation> locations;
			if (locator.Locate(_key, _type, out locations) && locations != null && locations.Count > 0)
			{
				return locations[0];
			}
		}
		return null;
	}

	private static string[] GetKeys()
	{
		if (s_keys == null)
		{
			HashSet<string> keys = new HashSet<string>();
			foreach (IResourceLocator locator in Addressables.ResourceLocators)
			{
				foreach (object key in locator.Keys)
				{
					string text = key as string;
					if (text != null)
					{
						keys.Add(text);
					}
				}
			}
			s_keys = new string[keys.Count];
			keys.CopyTo(s_keys);
			Array.Sort(s_keys, StringComparer.Ordinal);
		}
		return s_keys;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Hook()
	{
		ClassicMiniGames.Launching -= Begin;
		ClassicMiniGames.Launching += Begin;
	}

	private static void EnsureReady()
	{
		if (s_ready)
		{
			return;
		}
		Begin();
		if (s_locations.IsValid())
		{
			s_locations.WaitForCompletion();
		}
		BeginBundles();
		if (s_bundles.IsValid())
		{
			s_bundles.WaitForCompletion();
		}
		Finish();
	}

	private static void OnLocations(AsyncOperationHandle<IList<IResourceLocation>> _handle)
	{
		BeginBundles();
		if (s_bundles.IsValid())
		{
			s_bundles.Completed += OnBundles;
		}
	}

	private static void OnBundles(AsyncOperationHandle<IList<IAssetBundleResource>> _handle)
	{
		Finish();
	}

	private static void BeginBundles()
	{
		if (!s_locations.IsValid() || !s_locations.IsDone)
		{
			return;
		}
		List<IResourceLocation> bundles = new List<IResourceLocation>();
		HashSet<string> seen = new HashSet<string>();
		if (s_locations.Status == AsyncOperationStatus.Succeeded && s_locations.Result != null)
		{
			foreach (IResourceLocation location in s_locations.Result)
			{
				if (!location.HasDependencies)
				{
					continue;
				}
				foreach (IResourceLocation dependency in location.Dependencies)
				{
					if (seen.Add(dependency.InternalId))
					{
						bundles.Add(dependency);
					}
				}
			}
		}
		Addressables.Release(s_locations);
		s_locations = default(AsyncOperationHandle<IList<IResourceLocation>>);
		if (bundles.Count > 0)
		{
			s_bundles = Addressables.ResourceManager.ProvideResources<IAssetBundleResource>(bundles);
		}
		else
		{
			s_ready = true;
		}
	}

	private static void Finish()
	{
		if (s_bundles.IsValid() && s_bundles.IsDone)
		{
			s_ready = true;
		}
	}
}
