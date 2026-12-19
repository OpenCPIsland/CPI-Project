using System.ComponentModel;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class FsmVariableEditor
	{
		public static bool UnityInspectorMode;

		protected FsmVariable fsmVariable;

		protected bool propertyPathsInitialized;

		protected SerializedObject serializedOwner;

		protected SerializedProperty valueProp;

		protected SerializedProperty tooltipProp;

		protected SerializedProperty inspectorProp;

		protected SerializedProperty networkSyncProp;

		private VariableTypeMenu _typeMenu;

		private VariableTypeMenu typeMenu => _typeMenu ?? (_typeMenu = new VariableTypeMenu());

		public FsmVariableEditor(FsmVariable variable)
		{
			fsmVariable = variable;
			serializedOwner = fsmVariable.SerializedObject;
			if (serializedOwner != null)
			{
				valueProp = FindProperty("value");
				tooltipProp = FindProperty("tooltip");
				inspectorProp = FindProperty("showInInspector");
				networkSyncProp = FindProperty("networkSync");
				propertyPathsInitialized = true;
			}
		}

		protected SerializedProperty FindProperty(string field)
		{
			return serializedOwner.FindProperty(fsmVariable.PropertyPath + "." + field);
		}

		public void Update()
		{
			if (serializedOwner != null && serializedOwner.targetObject != null)
			{
				serializedOwner.Update();
			}
		}

		public bool IsValid()
		{
			return propertyPathsInitialized;
		}

		public virtual void DoValueField(GUIContent label, bool isAsset)
		{
			if (valueProp != null)
			{
				if (valueProp.serializedObject != null && valueProp.serializedObject.targetObject != null)
				{
					EditorGUILayout.PropertyField(valueProp, label, true);
				}
			}
			else
			{
				fsmVariable.DoInspectorGUI(label, isAsset);
			}
		}

		public void DoTypeField(GUIContent label)
		{
			GUILayout.BeginHorizontal();
			EditorGUILayout.PrefixLabel(label, EditorStyles.popup);
			if (GUILayout.Button(fsmVariable.TypeLabel, EditorStyles.popup))
			{
				typeMenu.SelectVariableType(fsmVariable);
			}
			GUILayout.EndHorizontal();
		}

		public void DoTypeField(params GUILayoutOption[] layoutOptions)
		{
			if (GUILayout.Button(fsmVariable.TypeLabel, EditorStyles.popup, layoutOptions))
			{
				typeMenu.SelectVariableType(fsmVariable);
			}
		}

		public virtual void DoTypeSelector()
		{
		}

		public void DoTooltipField(GUIContent label, params GUILayoutOption[] options)
		{
			if (tooltipProp != null)
			{
				FsmEditorGUILayout.TextFieldWithWordWrap(label, tooltipProp, options);
			}
			else
			{
				fsmVariable.Tooltip = EditorGUILayout.DelayedTextField(label, fsmVariable.Tooltip, options);
			}
		}

		public void DoNetworkSyncField(GUIContent label)
		{
			if (networkSyncProp != null)
			{
				EditorGUILayout.PropertyField(networkSyncProp, label);
			}
			else
			{
				fsmVariable.NetworkSync = EditorGUILayout.Toggle(label, fsmVariable.NetworkSync);
			}
		}

		public void DoShowInInspectorField(GUIContent label)
		{
			if (inspectorProp != null)
			{
				EditorGUILayout.PropertyField(inspectorProp, label);
			}
			else
			{
				fsmVariable.ShowInInspector = EditorGUILayout.Toggle(label, fsmVariable.ShowInInspector);
			}
		}

		public void SaveChanges()
		{
			if (serializedOwner != null && serializedOwner.ApplyModifiedProperties())
			{
				fsmVariable.UpdateVariable();
			}
		}
	}
}
