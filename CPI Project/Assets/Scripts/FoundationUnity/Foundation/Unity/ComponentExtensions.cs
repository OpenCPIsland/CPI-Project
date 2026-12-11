using UnityEngine;

namespace Foundation.Unity
{
	public static class ComponentExtensions
	{
		private static bool isRuntimeInstance(Object obj)
		{
#if UNITY_EDITOR
			return !UnityEditor.EditorUtility.IsPersistent(obj);
#else
			string name = obj.name;
			return name.EndsWith(" (Instance)") || name.EndsWith("(Clone)");
#endif
		}

		public static void DestroyIfInstance(Object obj)
		{
			if (obj != null && isRuntimeInstance(obj))
			{
				Object.Destroy(obj);
			}
		}

		public static void DestroyIfAsset(Object obj)
		{
			if (obj != null && !isRuntimeInstance(obj) && obj.GetType() != typeof(GameObject))
			{
				Resources.UnloadAsset(obj);
			}
		}

		public static void DestroyResource(Object obj)
		{
			if (obj != null)
			{
				if (isRuntimeInstance(obj))
				{
					Object.Destroy(obj);
				}
				else if (obj.GetType() != typeof(GameObject))
				{
					Resources.UnloadAsset(obj);
				}
			}
		}

		public static void UnloadAssets(this GameObject go)
		{
			Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				cleanupMaterials(componentsInChildren[i].sharedMaterials);
			}
		}

		public static void DestroyResources(this Component component)
		{
			Renderer[] componentsInChildren = component.GetComponentsInChildren<Renderer>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				cleanupMaterials(componentsInChildren[i].sharedMaterials);
				cleanupMaterials(componentsInChildren[i].materials);
			}
		}

		private static void cleanupMaterials(Material[] materials)
		{
			for (int i = 0; i < materials.Length; i++)
			{
				DestroyResource(materials[i]);
			}
		}
	}
}
