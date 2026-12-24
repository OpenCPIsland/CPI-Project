using DisneyMobile.CoreUnitySystems;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace MinigameFramework
{
	public abstract class MinigameResources<E>
	{
		protected abstract string Bundle
		{
			get;
		}

		protected T LoadFromBundle<T>(string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, Bundle }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		protected T[] LoadFolderFromBundle<T>(string _folder) where T : UnityEngine.Object
		{
			string prefix = _folder.TrimEnd('/') + "/";
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(Bundle, typeof(T));
			SortedDictionary<string, IResourceLocation> matches = new SortedDictionary<string, IResourceLocation>(System.StringComparer.Ordinal);
			foreach (IResourceLocation location in locations.WaitForCompletion())
			{
				if (location.PrimaryKey.StartsWith(prefix, System.StringComparison.OrdinalIgnoreCase) && !matches.ContainsKey(location.PrimaryKey))
				{
					matches.Add(location.PrimaryKey, location);
				}
			}
			List<T> assets = new List<T>();
			foreach (IResourceLocation match in matches.Values)
			{
				T asset = Addressables.LoadAssetAsync<T>(match).WaitForCompletion();
				if (asset != null)
				{
					assets.Add(asset);
				}
			}
			Addressables.Release(locations);
			return assets.ToArray();
		}

		private Dictionary<E, GameObject> m_resources = new Dictionary<E, GameObject>();

		public virtual void LoadResources()
		{
		}

		protected void LoadResource(string _resourcePath, E _assetTag)
		{
			if (!m_resources.ContainsKey(_assetTag))
			{
				m_resources.Add(_assetTag, LoadFromBundle<GameObject>(_resourcePath));
			}
			else
			{
				DisneyMobile.CoreUnitySystems.Logger.LogWarning(this, "Attempting to register same resource twice");
			}
		}

		public GameObject GetInstancedResource(E _assetTag)
		{
			if (m_resources.ContainsKey(_assetTag))
			{
				return Object.Instantiate(m_resources[_assetTag]);
			}
			return null;
		}

		public void UnloadResource(E _key)
		{
			if (m_resources.ContainsKey(_key))
			{
				m_resources.Remove(_key);
			}
		}

		public void UnloadAllResources()
		{
			m_resources.Clear();
			Resources.UnloadUnusedAssets();
		}
	}
}
