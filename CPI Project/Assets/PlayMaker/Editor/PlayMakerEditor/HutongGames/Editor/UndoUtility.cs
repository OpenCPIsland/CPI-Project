using System;
using HutongGames.PlayMakerEditor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace HutongGames.Editor
{
	public class UndoUtility
	{
		public static void RecordObject(UnityEngine.Object obj, string name)
		{
			if (obj == null)
			{
				return;
			}
			if (FsmEditorSettings.DisableUndoRedo)
			{
				MarkSceneDirty();
				return;
			}
			Undo.RegisterCompleteObjectUndo(obj, name);
			if (!obj.IsSceneBound())
			{
				EditorUtility.SetDirty(obj);
			}
			if (obj.IsPrefabInstance())
			{
				EditorApplication.delayCall = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.delayCall, (EditorApplication.CallbackFunction)(() =>
				{
					PrefabUtility.RecordPrefabInstancePropertyModifications(obj);
				}));
			}
		}

		public static void RegisterCompleteObjectUndo(UnityEngine.Object obj, string name)
		{
			if (obj == null)
			{
				return;
			}
			if (FsmEditorSettings.DisableUndoRedo)
			{
				MarkSceneDirty();
				return;
			}
			Undo.RegisterCompleteObjectUndo(obj, "PlayMaker: " + name);
			if (EditorUtility.IsPersistent(obj))
			{
				EditorUtility.SetDirty(obj);
			}
			if (obj.IsPrefabInstance())
			{
				EditorApplication.delayCall = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.delayCall, (EditorApplication.CallbackFunction)(() =>
				{
					PrefabUtility.RecordPrefabInstancePropertyModifications(obj);
				}));
			}
		}

		public static void MarkSceneDirty()
		{
			if (!EditorApplication.isPlaying)
			{
				EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
				FsmEditor.IgnoreHierarchyChange = true;
			}
		}

		public static void RegisterUndo(UnityEngine.Object[] objectsToUndo, string message)
		{
			if (FsmEditorSettings.DisableUndoRedo)
			{
				MarkSceneDirty();
			}
			else
			{
				Undo.RecordObjects(objectsToUndo, message);
			}
		}
	}
}
