using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class CustomActionWizard : BaseEditorWindow
	{
		private Vector2 controlsScrollPosition;

		private Vector2 previewScrollPosition;

		private Rect previewDividerRect;

		private float previewHeight;

		private bool draggingPreviewDivider;

		private string actionName = "";

		private string tooltip = "";

		private string[] actionCategories;

		private int selectedCategory;

		private string customCategory = "";

		private string rootFolder = "PlayMaker/Actions/";

		private string actionFolder = "Animation";

		private bool folderSameAsCategory = true;

		private bool handlesOnEnter = true;

		private bool handlesOnUpdate;

		private bool handlesOnFixedUpdate;

		private bool handlesOnLateUpdate;

		private bool handlesOnExit;

		private bool hasCustomErrorChecker;

		private bool isValid;

		private string errorString;

		private string code;

		private string fullFileName;

		private string localAssetFilename;

		[Localizable(false)]
		public override void Initialize()
		{
			SetTitle(Strings.CustomActionWizard_Title);
			rootFolder = EditorPrefs.GetString("PlayMaker.CustomActionWizard.RootFolder", "PlayMaker/Actions/");
			previewHeight = EditorPrefs.GetFloat("PlayMaker.CustomActionWizard.PreviewHeight", 200f);
			wantsMouseMove = true;
			List<string> list = Enum.GetNames(typeof(ActionCategory)).ToList();
			list.Sort();
			actionCategories = list.ToArray();
			if (position.height < 400f)
			{
				position = new Rect(position.x, position.y, position.width, 600f);
			}
			minSize = new Vector2(500f, 400f);
			UpdateGUI();
		}

		private void Reset()
		{
			EditorPrefs.DeleteKey("PlayMaker.CustomActionWizard.RootFolder");
			EditorPrefs.DeleteKey("PlayMaker.CustomActionWizard.PreviewHeight");
			rootFolder = "PlayMaker/Actions/";
			customCategory = "";
		}

		public override void DoGUI()
		{
			FsmEditorStyles.Init();
			FsmEditorGUILayout.ToolWindowLargeTitle(this, Strings.CustomActionWizard_Full_Title);
			EditorGUIUtility.labelWidth = 200f;
			HandleDragPreviewDivider();
			controlsScrollPosition = EditorGUILayout.BeginScrollView(controlsScrollPosition);
			ControlGroup(Strings.CustomActionWizard_Group_Name_and_Description);
			actionName = FsmEditorGUILayout.TextFieldWithHint(actionName, Strings.CustomActionWizard_Label_Action_Name);
			tooltip = FsmEditorGUILayout.TextAreaWithHint(tooltip, Strings.CustomActionWizard_Label_Description, GUILayout.Height(80f));
			ControlGroup(Strings.CustomActionWizard_Group_Category);
			GUI.enabled = string.IsNullOrEmpty(customCategory);
			selectedCategory = EditorGUILayout.Popup(Strings.CustomActionWizard_Select_Category, selectedCategory, actionCategories);
			GUI.enabled = true;
			customCategory = EditorGUILayout.TextField(Strings.CustomActionWizard_Custom_Category, customCategory);
			ControlGroup(Strings.CustomActionWizard_Generated_Code_Folder);
			rootFolder = EditorGUILayout.TextField(Strings.CustomActionWizard_Root_Folder, rootFolder);
			GUI.enabled = !folderSameAsCategory;
			actionFolder = EditorGUILayout.TextField(Strings.CustomActionWizard_Action_Folder, actionFolder);
			GUI.enabled = true;
			folderSameAsCategory = EditorGUILayout.Toggle(Strings.CustomActionWizard_Same_as_Category, folderSameAsCategory);
			ControlGroup(Strings.CustomActionWizard_Add_Methods);
			handlesOnEnter = EditorGUILayout.Toggle("OnEnter", handlesOnEnter);
			handlesOnUpdate = EditorGUILayout.Toggle("OnUpdate", handlesOnUpdate);
			handlesOnFixedUpdate = EditorGUILayout.Toggle("OnFixedUpdate", handlesOnFixedUpdate);
			handlesOnLateUpdate = EditorGUILayout.Toggle("OnLateUpdate", handlesOnLateUpdate);
			handlesOnExit = EditorGUILayout.Toggle("OnExit", handlesOnExit);
			hasCustomErrorChecker = EditorGUILayout.Toggle(Strings.CustomActionWizard_Custom_Error_Checker, hasCustomErrorChecker);
			EditorGUILayout.EndScrollView();
			if (!isValid)
			{
				FsmEditorGUILayout.Divider();
				EditorGUI.indentLevel = 0;
				EditorGUILayout.HelpBox(errorString, MessageType.Error, wide: true);
			}
			FsmEditorGUILayout.Divider();
			GUILayout.BeginHorizontal(EditorStyles.toolbar);
			GUILayout.Label(Strings.CustomActionWizard_Code_Preview);
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			if (Event.current.type == EventType.Repaint)
			{
				previewDividerRect = GUILayoutUtility.GetLastRect();
			}
			EditorGUIUtility.AddCursorRect(previewDividerRect, MouseCursor.ResizeVertical);
			previewScrollPosition = EditorGUILayout.BeginScrollView(previewScrollPosition, GUILayout.MinHeight(previewHeight));
			GUILayout.Label(code);
			EditorGUILayout.EndScrollView();
			GUILayout.BeginVertical(FsmEditorStyles.BottomBarBG);
			GUILayout.Label(Strings.CustomActionWizard_File_Path_Prefix + localAssetFilename);
			GUILayout.BeginHorizontal();
			GUI.enabled = isValid;
			if (GUILayout.Button(Strings.CustomActionWizard_Save_Button))
			{
				SaveCustomAction();
				GUIUtility.ExitGUI();
				return;
			}
			GUI.enabled = true;
			if (GUILayout.Button(new GUIContent(Strings.CustomActionWizard_Find_File, Strings.CustomActionWizard_Find_File_Tooltip), GUILayout.MaxWidth(100f)))
			{
				PingScriptFile();
			}
			if (GUILayout.Button(new GUIContent(Strings.CustomActionWizard_Copy_Code, Strings.CustomActionWizard_Copy_Code_Tooltip), GUILayout.MaxWidth(100f)))
			{
				CopyCodeToClipboard();
			}
			GUILayout.EndHorizontal();
			GUILayout.EndVertical();
			EditorGUI.indentLevel = 0;
			if (GUI.changed)
			{
				UpdateGUI();
				GUIUtility.ExitGUI();
			}
		}

		private void OnFocus()
		{
			if (Initialized)
			{
				UpdateGUI();
			}
			draggingPreviewDivider = false;
		}

		[Localizable(false)]
		private void HandleDragPreviewDivider()
		{
			switch (Event.current.type)
			{
			case EventType.MouseDown:
				if (previewDividerRect.Contains(Event.current.mousePosition))
				{
					draggingPreviewDivider = true;
				}
				break;
			case EventType.MouseUp:
				draggingPreviewDivider = false;
				EditorPrefs.SetFloat("PlayMaker.CustomActionWizard.PreviewHeight", previewHeight);
				break;
			default:
				if (draggingPreviewDivider && Event.current.isMouse)
				{
					previewHeight = position.height - Event.current.mousePosition.y - 60f;
					Repaint();
				}
				break;
			}
			previewHeight = Mathf.Clamp(previewHeight, 40f, position.height - 200f);
		}

		private static void ControlGroup(string title)
		{
			GUILayout.Space(10f);
			GUILayout.Label(title, EditorStyles.boldLabel);
			GUILayout.Space(5f);
		}

		[Localizable(false)]
		private void UpdateGUI()
		{
			previewHeight = Mathf.Clamp(previewHeight, 40f, position.height - 190f);
			EditorPrefs.SetString("PlayMaker.CustomActionWizard.RootFolder", rootFolder);
			if (folderSameAsCategory)
			{
				actionFolder = (string.IsNullOrEmpty(customCategory) ? actionCategories[selectedCategory] : customCategory);
			}
			try
			{
				string path = Path.Combine(rootFolder, actionFolder);
				localAssetFilename = Path.Combine(path, actionName + ".cs");
				fullFileName = Path.Combine(Application.dataPath, localAssetFilename);
			}
			catch (Exception message)
			{
				Debug.LogWarning(message);
				Reset();
				return;
			}
			localAssetFilename = localAssetFilename.Replace('\\', '/');
			fullFileName = fullFileName.Replace('\\', '/');
			BuildCustomAction();
			isValid = IsValidSetup();
		}

		private static bool IsValidMethodName(string identifier)
		{
			if (string.IsNullOrEmpty(identifier))
			{
				return false;
			}
			if (!char.IsLetter(identifier[0]) && identifier[0] != '_')
			{
				return false;
			}
			for (int i = 1; i < identifier.Length; i++)
			{
				if (!char.IsLetterOrDigit(identifier[i]) && identifier[i] != '_')
				{
					return false;
				}
			}
			if (new string[77]
			{
				"abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
				"class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else", "enum",
				"event", "explicit", "extern", "false", "finally", "fixed", "float", "for", "foreach", "goto",
				"if", "implicit", "in", "int", "interface", "internal", "is", "lock", "long", "namespace",
				"new", "null", "object", "operator", "out", "override", "params", "private", "protected", "public",
				"readonly", "ref", "return", "sbyte", "sealed", "short", "sizeof", "stackalloc", "static", "string",
				"struct", "switch", "this", "throw", "true", "try", "typeof", "uint", "ulong", "unchecked",
				"unsafe", "ushort", "using", "virtual", "void", "volatile", "while"
			}.Contains(identifier))
			{
				return false;
			}
			return true;
		}

		private bool IsValidSetup()
		{
			errorString = "";
			if (string.IsNullOrEmpty(actionName))
			{
				errorString = errorString + Strings.CustomActionWizard_Invalid_Action_Name + Environment.NewLine;
			}
			if (!IsValidMethodName(actionName))
			{
				errorString = errorString + Strings.CustomActionWizard_Action_Name_contains_invalid_characters + Environment.NewLine;
			}
			if (File.Exists(fullFileName))
			{
				errorString = errorString + Strings.CustomActionWizard_FileExists_Error + Environment.NewLine;
			}
			return errorString == "";
		}

		private void SaveCustomAction()
		{
			Debug.Log(Strings.CustomActionWizard_Log_Creating_custom_action__ + fullFileName);
			string directoryName = Path.GetDirectoryName(fullFileName);
			if (string.IsNullOrEmpty(directoryName))
			{
				Debug.LogError(string.Format(Strings.CustomActionWizard_Error_InvalidPath, fullFileName));
				return;
			}
			try
			{
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
			}
			catch (Exception)
			{
				Debug.LogError(Strings.CustomActionWizard_Error_Could_not_create_directory + directoryName);
				return;
			}
			using (StreamWriter streamWriter = new StreamWriter(fullFileName))
			{
				streamWriter.Write(code);
				streamWriter.Close();
			}
			AssetDatabase.Refresh();
			PingScriptFile();
		}

		[Localizable(false)]
		private void PingScriptFile()
		{
			EditorGUIUtility.PingObject(AssetDatabase.LoadMainAssetAtPath("Assets/" + localAssetFilename));
		}

		private void CopyCodeToClipboard()
		{
			EditorGUIUtility.systemCopyBuffer = code;
		}

		[Localizable(false)]
		private void BuildCustomAction()
		{
			code = "using UnityEngine;\n\nnamespace HutongGames.PlayMaker.Actions\n{\n\n";
			if (string.IsNullOrEmpty(customCategory))
			{
				code = code + "\t[ActionCategory(ActionCategory." + actionCategories[selectedCategory] + ")]\n";
			}
			else
			{
				code = code + "\t[ActionCategory(\"" + customCategory + "\")]\n";
			}
			if (!string.IsNullOrEmpty(tooltip))
			{
				code = code + "\t[Tooltip(\"" + tooltip + "\")]\n";
			}
			code = code + "\tpublic class " + actionName + " : FsmStateAction\n\t{\n\n";
			if (handlesOnEnter)
			{
				code += BuildOverrideMethod("void OnEnter()", "Code that runs on entering the state.", HasUpdateMethod() ? "" : "Finish();");
			}
			if (handlesOnUpdate)
			{
				code += BuildOverrideMethod("void OnUpdate()", "Code that runs every frame.");
			}
			if (handlesOnFixedUpdate)
			{
				code += BuildOverrideMethod("void OnFixedUpdate()");
			}
			if (handlesOnLateUpdate)
			{
				code += BuildOverrideMethod("void OnLateUpdate()");
			}
			if (handlesOnExit)
			{
				code += BuildOverrideMethod("void OnExit()", "Code that runs when exiting the state.");
			}
			if (hasCustomErrorChecker)
			{
				code += BuildOverrideMethod("string ErrorCheck()", "Perform custom error checking here.", "// Return an error string or null if no error.\n\nreturn null;");
			}
			code += "\n\t}\n\n}\n";
		}

		[Localizable(false)]
		private static string BuildOverrideMethod(string methodName, string comment = "", string body = "")
		{
			string text = "";
			if (!string.IsNullOrEmpty(comment))
			{
				text = text + "\t\t// " + comment + "\n";
			}
			text = text + "\t\tpublic override " + methodName + "\n\t\t{\n";
			text = text + "\t\t\t" + body.Replace("\n", "\n\t\t\t") + "\n";
			return text + "\t\t}\n\n";
		}

		private bool HasUpdateMethod()
		{
			if (!handlesOnUpdate && !handlesOnFixedUpdate)
			{
				return handlesOnLateUpdate;
			}
			return true;
		}
	}
}
