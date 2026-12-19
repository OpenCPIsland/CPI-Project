using System;
using System.ComponentModel;
using UnityEditor;
using UnityEditor.AssetPackage;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class GlobalsAsset
	{
		private static PlayMakerGlobals projectGlobals;

		[Localizable(false)]
		public static void Export()
		{
			AssetDatabase.Refresh();
			FsmEditor.SaveGlobals();
			AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(PlayMakerGlobals.Instance), "Assets/PlaymakerGlobals_EXPORTED.asset");
			AssetDatabase.Refresh();
			string text = EditorUtility.SaveFilePanel(Strings.Dialog_Export_Globals, "", "PlayMakerGlobals.unitypackage", "unitypackage");
			if (text.Length != 0)
			{
				Package.Export(new ExportPackageParameters("Assets/PlaymakerGlobals_EXPORTED.asset", text));
				AssetDatabase.DeleteAsset("Assets/PlaymakerGlobals_EXPORTED.asset");
				AssetDatabase.Refresh();
				Dialogs.OkDialog(Strings.Labels_Use_Import_Globals_);
			}
		}

		[Localizable(false)]
		public static void Import()
		{
			AssetDatabase.Refresh();
			projectGlobals = PlayMakerGlobals.Instance;
			string text = EditorUtility.OpenFilePanel(Strings.Dialog_Import_Globals, "", "unitypackage");
			if (text.Length != 0)
			{
				Package.Import(text, interactive: false);
				EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Remove(EditorApplication.update, new EditorApplication.CallbackFunction(DoImport));
				EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.update, new EditorApplication.CallbackFunction(DoImport));
			}
		}

		private static void DoImport()
		{
			EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Remove(EditorApplication.update, new EditorApplication.CallbackFunction(DoImport));
			Debug.Log(Strings.Label_Importing_Globals_);
			PlayMakerGlobals[] array = (PlayMakerGlobals[])Resources.FindObjectsOfTypeAll(typeof(PlayMakerGlobals));
			if (array.Length == 1)
			{
				Dialogs.OkDialog(Strings.Dialog_No_Globals_to_import);
				return;
			}
			string text = "";
			PlayMakerGlobals[] array2 = array;
			foreach (PlayMakerGlobals playMakerGlobals in array2)
			{
				if (playMakerGlobals != projectGlobals)
				{
					Debug.Log(Strings.Label_Importing_ + AssetDatabase.GetAssetPath(playMakerGlobals));
					text += FsmBuilder.MergeGlobals(playMakerGlobals, projectGlobals);
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				Dialogs.OkDialog(Strings.Dialog_ImportGlobals_Error + Environment.NewLine + text);
			}
			array2 = array;
			foreach (PlayMakerGlobals playMakerGlobals2 in array2)
			{
				if (playMakerGlobals2 != projectGlobals)
				{
					AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(playMakerGlobals2));
				}
			}
			FsmEditor.SaveGlobals();
		}
	}
}
