using System;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public abstract class PropertyDrawer
	{
		public abstract object OnGUI(GUIContent label, object obj, bool isSceneObject, params object[] attributes);

		public void EditField(string fieldName, object fieldValue, object[] attributes)
		{
			FsmEditor.ActionEditor.EditField(fieldName, ObjectNames.NicifyVariableName(fieldName), fieldValue, attributes);
		}

		public void EditField(string fieldName, string label, object fieldValue, object[] attributes)
		{
			FsmEditor.ActionEditor.EditField(fieldName, label, fieldValue, attributes);
		}

		public object EditField(string label, Type type, object obj, object[] attributes)
		{
			return FsmEditor.ActionEditor.EditField(label, type, obj, attributes);
		}
	}
}
