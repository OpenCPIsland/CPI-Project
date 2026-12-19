using System;
using System.ComponentModel;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace HutongGames.PlayMakerEditor
{
	public class BugReportWindow : BaseEditorWindow
	{
		private enum ScoutArea
		{
			Editor,
			Runtime,
			Actions,
			API,
			Documentation
		}

		private UnityWebRequest www;

		private Vector2 controlsScrollPosition;

		[SerializeField]
		private ScoutArea area;

		public static string[] frequencyChoices = new string[3]
		{
			Strings.BugReportWindow_FrequencyChoices_Always,
			Strings.BugReportWindow_FrequencyChoices_Sometimes__but_not_always,
			Strings.BugReportWindow_FrequencyChoices_This_is_the_first_time
		};

		[SerializeField]
		private int frequencyIndex;

		[SerializeField]
		private string description;

		[SerializeField]
		private string extraInfo;

		[SerializeField]
		private string email;

		private bool isValid;

		private string errorString;

		[Localizable(false)]
		private void Reset()
		{
			string newLine = Environment.NewLine;
			area = ScoutArea.Editor;
			frequencyIndex = 0;
			description = "";
			extraInfo = Strings.BugReportWindow_What_happened + newLine + newLine + newLine + newLine + Strings.BugReportWindow_How_can_we_reproduce_it + newLine + newLine;
			email = EditorPrefs.GetString(EditorPrefStrings.UserEmail, "");
			Repaint();
		}

		public override void Initialize()
		{
			SetTitle(Strings.ProductName);
			SetMinSize(new Vector2(500f, 400f));
			wantsMouseMove = true;
			Reset();
		}

		public override void InitWindowTitle()
		{
			SetTitle(Strings.ProductName);
		}

		public override void DoGUI()
		{
			LargeHeader(Strings.BugReportWindow_Title);
			FsmEditorGUILayout.AutoLabelWidth();
			EditorGUI.BeginChangeCheck();
			controlsScrollPosition = EditorGUILayout.BeginScrollView(controlsScrollPosition);
			GUILayout.Label(Strings.BugReportWindow_Bug_Title_Label, EditorStyles.boldLabel);
			string text = EditorGUILayout.TextField(description);
			GUILayout.Label(Strings.BugReportWindow_Bug_Description_Label, EditorStyles.boldLabel);
			string text2 = EditorGUILayout.TextArea(extraInfo, FsmEditorStyles.TextAreaWithWordWrap, GUILayout.ExpandHeight(expand: true));
			ScoutArea scoutArea = (ScoutArea)(object)EditorGUILayout.EnumPopup(Strings.BugReportWindow_Where_does_it_happen, area);
			int num = EditorGUILayout.Popup(Strings.BugReportWindow_How_often_does_it_happen, frequencyIndex, frequencyChoices);
			string text3 = EditorGUILayout.TextField(new GUIContent(Strings.BugReportWindow_Your_E_mail, Strings.BugReportWindow_Your_E_mail_Tooltip), email);
			EditorGUILayout.EndScrollView();
			FsmEditorGUILayout.Divider();
			GUILayout.BeginHorizontal();
			GUILayout.Label("PlayMaker: " + VersionInfo.AssemblyVersion);
			GUILayout.Label("Unity: " + Application.unityVersion);
			GUILayout.Label("Build Target: " + EditorUserBuildSettings.activeBuildTarget);
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			FsmEditorGUILayout.Divider();
			GUILayout.Space(5f);
			GUILayout.BeginHorizontal();
			if (GUILayout.Button(Strings.BugReportWindow_Submit_Button))
			{
				if (!isValid)
				{
					EditorUtility.DisplayDialog(Strings.BugReportWindow_Title, errorString, Strings.OK);
				}
				else
				{
					SubmitBugReportByMail();
				}
				GUIUtility.ExitGUI();
				return;
			}
			if (GUILayout.Button(new GUIContent(Strings.Command_Copy, Strings.BugReportWindow_Copy_Tooltip), GUILayout.MaxWidth(100f)))
			{
				CopyReportToClipboard();
			}
			if (GUILayout.Button(new GUIContent(Strings.Command_Reset), GUILayout.MaxWidth(100f)))
			{
				GUIUtility.keyboardControl = 0;
				Reset();
				GUI.changed = false;
			}
			GUILayout.EndHorizontal();
			GUILayout.Space(10f);
			if (EditorGUI.EndChangeCheck())
			{
				Undo.RecordObject(this, "Edit Bug Report");
				description = text;
				extraInfo = text2;
				frequencyIndex = num;
				area = scoutArea;
				email = text3;
				UpdateGUI();
				GUIUtility.ExitGUI();
			}
		}

		private void OnFocus()
		{
			UpdateGUI();
		}

		private void Update()
		{
			if (www != null)
			{
				if (www.isDone)
				{
					EditorUtility.ClearProgressBar();
					EditorUtility.DisplayDialog(Strings.ProductName, www.result == UnityWebRequest.Result.Success ? Strings.BugReportWindow_Success : string.Format(Strings.BugReportWindow_Error, www.error), Strings.OK);
					www.Dispose();
					www = null;
				}
				else
				{
					EditorUtility.DisplayProgressBar(Strings.ProductName, Strings.BugReportWindow_Progress, www.uploadProgress);
				}
			}
		}

		private void UpdateGUI()
		{
			isValid = IsValidSetup();
		}

		private bool IsValidSetup()
		{
			errorString = "";
			if (string.IsNullOrEmpty(description))
			{
				errorString += Strings.BugReportWindow_MissingTitle;
			}
			if (string.IsNullOrEmpty(extraInfo))
			{
				errorString += Strings.BugReportWindow_MissingDescription;
			}
			if (string.IsNullOrEmpty(email))
			{
				errorString += Strings.BugReportWindow_MissingEmail;
			}
			return errorString == "";
		}

		[Localizable(false)]
		public void SubmitBugzScoutReport()
		{
			WWWForm wWWForm = new WWWForm();
			wWWForm.AddField("Description", description);
			wWWForm.AddField("ScoutProject", "playMaker");
			wWWForm.AddField("ScoutUsername", "Test User");
			wWWForm.AddField("ScoutArea", area.ToString());
			wWWForm.AddField("Extra", BuildReportBody());
			if (!string.IsNullOrEmpty(email))
			{
				wWWForm.AddField("Email", email);
				EditorPrefs.SetString("PlayMaker.UserEmail", email);
			}
			SendForm("https://hutonggames.com/scoutSubmit.php", wWWForm);
		}

		[Localizable(false)]
		public void SubmitBugReportByMail()
		{
			WWWForm wWWForm = new WWWForm();
			wWWForm.AddField("object", description);
			wWWForm.AddField("text", BuildReportBody());
			wWWForm.AddField("email", email);
			EditorPrefs.SetString(EditorPrefStrings.BugReportWindow_UserEmail, email);
			SendForm("https://www.hutonggames.com/SubmitBug.php", wWWForm);
		}

		private void SendForm(string url, WWWForm form)
		{
			www?.Dispose();
			www = UnityWebRequest.Post(url, form);
			www.SendWebRequest();
		}

		[Localizable(false)]
		private string BuildReportBody(bool offline = false)
		{
			string text = "";
			string newLine = Environment.NewLine;
			if (offline)
			{
				text = text + description + newLine;
			}
			text = text + "Area: " + area.ToString() + newLine;
			text = text + "Frequency: " + frequencyChoices[frequencyIndex] + newLine;
			text = text + newLine + extraInfo + newLine;
			if (offline)
			{
				text = text + email + newLine;
			}
			text = text + newLine + "Unity Info:" + newLine;
			text = text + "Unity Version: " + Application.unityVersion + newLine;
			text = text + "Playmaker Version: " + VersionInfo.GetAssemblyInformationalVersion() + newLine;
			text = text + "BuildTarget: " + EditorUserBuildSettings.activeBuildTarget.ToString() + newLine;
			text = text + newLine + "System Info:" + newLine;
			text = text + "OS: " + SystemInfo.operatingSystem + newLine;
			text = text + "Processor: " + SystemInfo.processorType + newLine;
			text = text + "System Memory: " + SystemInfo.systemMemorySize + newLine;
			return text + "Graphics Device: " + SystemInfo.graphicsDeviceName + newLine;
		}

		private void CopyReportToClipboard()
		{
			EditorGUIUtility.systemCopyBuffer = BuildReportBody(offline: true);
		}
	}
}
