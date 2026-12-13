using System;
using System.Collections.Generic;
using System.Reflection;
using HutongGames.PlayMaker;
using UnityEditor;

namespace HutongGames.PlayMakerEditor
{
	public abstract class CustomActionEditor
	{
		private readonly Dictionary<string, FieldInfo> fields = new Dictionary<string, FieldInfo>();

		public static float maxEditorWidth;

		public FsmStateAction target;

		public virtual bool showCategoryIcon => true;

		public virtual bool showEnabledCheckbox => true;

		public virtual void OnEnable()
		{
		}

		public virtual void OnFocus()
		{
		}

		public abstract bool OnGUI();

		public virtual void OnSceneGUI()
		{
		}

		public bool DrawDefaultInspector()
		{
			return FsmEditor.ActionEditor.DrawDefaultInspector(target);
		}

		public void EditField(string fieldName, string label = null, object[] attributes = null)
		{
			if (!fields.TryGetValue(fieldName, out var value))
			{
				value = FsmEditor.ActionEditor.FindField(fieldName);
				if (value == null)
				{
					EditorGUILayout.HelpBox(Strings.Label_Could_Not_Find_Field + fieldName, MessageType.Error);
					return;
				}
				fields.Add(fieldName, value);
			}
			FsmEditor.ActionEditor.EditField(target, value, label, attributes);
		}

		public object EditField(Type type, object value)
		{
			return FsmEditor.ActionEditor.EditField(type, value);
		}

		public void Hint(string text)
		{
			EditorGUILayout.HelpBox(text, MessageType.None);
		}

		public virtual void OnDisable()
		{
		}
	}
}
