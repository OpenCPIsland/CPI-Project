using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HutongGames.PlayMakerEditor
{
	[InitializeOnLoad]
	public class Gizmos
	{
		private static bool enableHierarchyItemGizmos;

		public static readonly Dictionary<EntityId, int> lookupFsmCount;

		private static Texture2D _wanIcon;

		private static Rect itemRect;

		public static bool EnableHierarchyItemGizmos
		{
			get
			{
				return enableHierarchyItemGizmos;
			}
			set
			{
				RemoveCallbacks();
				enableHierarchyItemGizmos = value;
				if (enableHierarchyItemGizmos)
				{
					AddCallbacks();
				}
			}
		}

		private static Texture2D WanIcon => _wanIcon ?? (_wanIcon = Files.LoadTexture("wanIcon", 15, 15));

		static Gizmos()
		{
			lookupFsmCount = new Dictionary<EntityId, int>();
			itemRect = default;
			EnableHierarchyItemGizmos = EditorPrefs.GetBool(EditorPrefStrings.DrawPlaymakerGizmoInHierarchy, defaultValue: true);
		}

		~Gizmos()
		{
			RemoveCallbacks();
		}

		public static void Update()
		{
			lookupFsmCount.Clear();
		}

		private static void AddCallbacks()
		{
			RemoveCallbacks();
			EditorSceneManager.sceneOpened += OnSceneOpened;
			EditorApplication.hierarchyWindowItemByEntityIdOnGUI = (EditorApplication.HierarchyWindowItemByEntityIdCallback)Delegate.Combine(EditorApplication.hierarchyWindowItemByEntityIdOnGUI, new EditorApplication.HierarchyWindowItemByEntityIdCallback(HierarchyWindowItemCallback));
			EditorApplication.hierarchyChanged += Update;
		}

		private static void RemoveCallbacks()
		{
			EditorSceneManager.sceneOpened -= OnSceneOpened;
			EditorApplication.hierarchyWindowItemByEntityIdOnGUI = (EditorApplication.HierarchyWindowItemByEntityIdCallback)Delegate.Remove(EditorApplication.hierarchyWindowItemByEntityIdOnGUI, new EditorApplication.HierarchyWindowItemByEntityIdCallback(HierarchyWindowItemCallback));
			EditorApplication.hierarchyChanged -= Update;
		}

		private static void OnSceneOpened(Scene scene, OpenSceneMode mode)
		{
			Update();
		}

		private static void HierarchyWindowItemCallback(EntityId entityId, Rect selectionRect)
		{
			DrawHierarchyIcon(entityId, selectionRect);
		}

		private static void DrawHierarchyIcon(EntityId objectId, Rect selectionRect)
		{
			if (!lookupFsmCount.TryGetValue(objectId, out var value))
			{
				GameObject gameObject = EditorUtility.EntityIdToObject(objectId) as GameObject;
				value = ((gameObject != null && gameObject.GetComponent<PlayMakerFSM>() != null) ? 1 : 0);
				lookupFsmCount.Add(objectId, value);
			}
			if (value > 0)
			{
				itemRect.Set(selectionRect.x + selectionRect.width - 14f, selectionRect.y + 1f, 14f, 14f);
				GUI.DrawTexture(itemRect, WanIcon);
			}
		}
	}
}
