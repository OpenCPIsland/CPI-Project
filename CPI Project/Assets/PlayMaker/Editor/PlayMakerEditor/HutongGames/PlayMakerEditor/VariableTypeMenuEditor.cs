using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	internal class VariableTypeMenuEditor : UnityEditor.Editor
	{
		[MenuItem("Assets/Create/PlayMaker/New Custom Variable Type Definition", false, 3000)]
		private static void CreateCustomVariableTypeDefinitionAsset()
		{
			CreateAssetOfType<VariableTypeDefinitionAsset>("Variable Type Definition");
		}

		public static T CreateAssetOfType<T>(string preferredName) where T : ScriptableObject
		{
			string text = (string.IsNullOrEmpty(preferredName) ? typeof(T).Name : preferredName);
			string text2 = "Assets";
			Object[] filtered = Selection.GetFiltered(typeof(Object), SelectionMode.Assets);
			int num = 0;
			if (num < filtered.Length)
			{
				text2 = AssetDatabase.GetAssetPath(filtered[num]);
				if (File.Exists(text2))
				{
					text2 = Path.GetDirectoryName(text2);
				}
			}
			text2 = AssetDatabase.GenerateUniqueAssetPath(text2 + "/" + text + ".asset");
			T val = ScriptableObject.CreateInstance<T>();
			AssetDatabase.CreateAsset(val, text2);
			EditorUtility.FocusProjectWindow();
			Selection.activeObject = val;
			return val;
		}

		public static Dictionary<string, List<VariableTypeDefinition>> GetAllVariableTypesDefinitions()
		{
			Dictionary<string, List<VariableTypeDefinition>> dictionary = new Dictionary<string, List<VariableTypeDefinition>>();
			string[] array = AssetDatabase.FindAssets("t:VariableTypeDefinitionAsset");
			for (int i = 0; i < array.Length; i++)
			{
				string text = AssetDatabase.GUIDToAssetPath(array[i]);
				VariableTypeDefinitionAsset variableTypeDefinitionAsset = AssetDatabase.LoadAssetAtPath<VariableTypeDefinitionAsset>(text);
				dictionary[text] = variableTypeDefinitionAsset.VariableTypesDefinition;
			}
			return dictionary;
		}
	}
}
