using System.Collections.Generic;
using System.IO;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class EditFsmTemplate
	{
		private static string hiddenCategory = "~Hidden";

		public static bool IsHidden(this FsmTemplate template)
		{
			return template.Category == hiddenCategory;
		}

		public static void Hide(this FsmTemplate template)
		{
			template.Category = hiddenCategory;
		}

		public static FsmTemplate Copy(this FsmTemplate template)
		{
			FsmTemplate fsmTemplate = CreateTemplate(template.fsm);
			fsmTemplate.Category = template.Category;
			return fsmTemplate;
		}

		public static void CopyFsm(this FsmTemplate template, Fsm fsm)
		{
			template.fsm = new Fsm(fsm)
			{
				UsedInTemplate = template,
				Owner = null
			};
		}

		public static FsmTemplate CreateTemplate(Fsm fsm)
		{
			FsmTemplate fsmTemplate = (FsmTemplate)ScriptableObject.CreateInstance(typeof(FsmTemplate));
			fsmTemplate.fsm = new Fsm(fsm);
			return fsmTemplate;
		}

		public static void SaveStatesAsNewTemplate(Fsm fromFsm, List<FsmState> states)
		{
			FsmTemplate fsmTemplate = CreateTemplateAsset();
			if (!(fsmTemplate == null))
			{
				FsmClipboard fsmClipboard = new FsmClipboard();
				fsmClipboard.CopyStates(fromFsm, states);
				fsmTemplate.CopyFsm(fsmClipboard.Fsm);
				fsmTemplate.fsm.CheckStartState();
				fsmClipboard.Empty();
				FsmGraphView.MoveAllStatesToOrigin(fsmTemplate.fsm);
				EditorUtility.SetDirty(fsmTemplate);
			}
		}

		public static FsmTemplate SaveFsmAsNewTemplate(Fsm fsm, string assetFilename = "")
		{
			FsmTemplate fsmTemplate = CreateTemplateAsset(assetFilename);
			if (fsmTemplate == null)
			{
				return null;
			}
			fsmTemplate.CopyFsm(fsm);
			EditorUtility.SetDirty(fsmTemplate);
			FsmErrorChecker.CheckFsmForErrors(fsmTemplate.fsm, immediate: true);
			if (FsmErrorChecker.CountFsmErrors(fsmTemplate.fsm) > 0 && EditorUtility.DisplayDialog(Strings.Dialog_Save_Template, Strings.Dialog_CreateTemplate_Errors, Strings.Dialog_Option_Select_Template, Strings.Dialog_Option_Continue))
			{
				FsmEditor.SelectFsm(fsmTemplate.fsm);
			}
			return fsmTemplate;
		}

		public static FsmTemplate CreateTemplateAsset(string assetFilename = "")
		{
			string text = assetFilename;
			if (string.IsNullOrEmpty(text))
			{
				text = DoSaveTemplateDialog();
			}
			if (!PlayMakerPaths.IsValidTemplateSavePath(text))
			{
				Debug.LogWarning("Invalid Fsm Template save path: " + text);
				EditorUtility.DisplayDialog(Strings.ProductName, Strings.Dialog_Templates_can_only_be_saved_in_the_Project_s_Assets_folder, Strings.OK);
				return null;
			}
			FsmTemplate fsmTemplate = (FsmTemplate)ScriptableObject.CreateInstance(typeof(FsmTemplate));
			fsmTemplate.fsm = new Fsm();
			fsmTemplate.fsm.Reset(null);
			fsmTemplate.fsm.UsedInTemplate = fsmTemplate;
			AssetDatabase.CreateAsset(fsmTemplate, text.Substring(Application.dataPath.Length - 6));
			return fsmTemplate;
		}

		public static Fsm AddTemplateToSelected(FsmTemplate fsmTemplate)
		{
			if (fsmTemplate == null)
			{
				return null;
			}
			GameObject[] gameObjects = Selection.gameObjects;
			if (gameObjects.Length == 0)
			{
				return null;
			}
			if (gameObjects.Length > 1 && !Dialogs.AreYouSure(Strings.Dialog_Add_FSM_Template, Strings.Dialog_Add_FSM_Template_to_multiple_objects_))
			{
				return null;
			}
			Fsm result = null;
			GameObject[] gameObjects2 = Selection.gameObjects;
			foreach (GameObject go in gameObjects2)
			{
				result = AddTemplateToGameObject(fsmTemplate, go).Fsm;
			}
			return result;
		}

		private static PlayMakerFSM AddTemplateToGameObject(FsmTemplate fsmTemplate, GameObject go, bool undo = true)
		{
			PlayMakerFSM playMakerFSM = FsmBuilder.AddFsmToGameObject(go, undo);
			playMakerFSM.Fsm = new Fsm(fsmTemplate.fsm)
			{
				UsedInTemplate = null,
				Owner = playMakerFSM
			};
			return playMakerFSM;
		}

		private static string DoSaveTemplateDialog()
		{
			string templatesDirectory = PlayMakerPaths.GetTemplatesDirectory();
			string text = EditorPrefs.GetString("PlayMaker.SaveTemplatesDir", templatesDirectory);
			if (!PlayMakerPaths.IsValidTemplateSavePath(text))
			{
				text = templatesDirectory;
			}
			string text2 = EditorUtility.SaveFilePanel(Strings.Dialog_Save_Template, text, "template", "asset");
			if (!string.IsNullOrEmpty(text2))
			{
				EditorPrefs.SetString("PlayMaker.SaveTemplatesDir", Path.GetDirectoryName(text2));
			}
			return text2;
		}
	}
}
