using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using HutongGames.Extensions;
using HutongGames.PlayMaker;
using HutongGames.PlayMakerEditor;
using HutongGames.Utility;
using UnityEditor;
using UnityEngine;

[Localizable(false)]
public class PlayMakerDocHelpers : BaseEditorWindow
{
	private string screenshotsSavePath;

	private string htmlSavePath;

	private string jsonSavePath;

	private string imagesUrl;

	private string[] categoryChoices;

	private int selectedCategory;

	private string selectedCategoryName;

	private bool capturingGUI;

	private int actionIndex;

	private FsmStateAction previewAction;

	private string previewActionName;

	private bool saveScreenshot;

	private List<string> exclude = new List<string> { "PlayMakerWheelFrictionCurveClass" };

	private Stopwatch stopwatch;

	public void CaptureActionScreenshots()
	{
		StartCaptureActionScreenshots();
	}

	public override void Initialize()
	{
		SetTitle("PlayMaker Helpers");
		screenshotsSavePath = EditorPrefs.GetString("PlayMaker.DocHelpers.ScreenshotsSavePath", "PlayMaker/Screenshots/");
		htmlSavePath = EditorPrefs.GetString("PlayMaker.DocHelpers.HtmlSavePath", "PlayMaker/Html/");
		jsonSavePath = EditorPrefs.GetString("PlayMaker.DocHelpers.JsonSavePath", "PlayMaker/Json/");
		imagesUrl = EditorPrefs.GetString("PlayMaker.DocHelpers.ImagesUrl", "http://mywebsite.com/docs/img/");
		selectedCategory = Math.Min(EditorPrefs.GetInt("PlayMaker.DocHelpers.SelectedCategory", 0), Actions.Categories.Count);
		minSize = new Vector2(350f, 400f);
		maxSize = new Vector2(350f, 900f);
		List<string> list = new List<string>(Actions.Categories);
		list.Insert(0, "All Categories");
		list.Remove("Tests");
		list.Remove("Recent");
		list.Remove("Favorites");
		categoryChoices = list.ToArray();
	}

	private void OnDisable()
	{
		SavePreferences();
	}

	public override void DoGUI()
	{
		FsmEditorStyles.Init();
		EditorGUIUtility.wideMode = true;
		FsmEditorGUILayout.ToolWindowLargeTitle(this, "Doc Helpers");
		if (FsmEditor.Instance == null)
		{
			GUILayout.Label("Please open the PlayMaker Editor...");
			return;
		}
		if (!capturingGUI)
		{
			EditorGUILayout.HelpBox("This tool generates the screenshots and html required to document actions in the online wiki.", MessageType.Info);
			GUILayout.Label("Source", EditorStyles.boldLabel);
			selectedCategory = EditorGUILayout.Popup("Action Category", selectedCategory, categoryChoices);
			selectedCategoryName = categoryChoices[selectedCategory];
			FsmEditorGUILayout.Divider();
			GUILayout.Label("Export Settings", EditorStyles.boldLabel);
			screenshotsSavePath = EditorGUILayout.TextField("Save Screenshots", screenshotsSavePath);
			htmlSavePath = EditorGUILayout.TextField("Save Html", htmlSavePath);
			jsonSavePath = EditorGUILayout.TextField("Save Json", jsonSavePath);
			imagesUrl = EditorGUILayout.TextField("Images Url", imagesUrl);
			FsmEditorGUILayout.Divider();
			if (GUILayout.Button("Capture Screenshots", GUILayout.MinHeight(30f)))
			{
				StartCaptureActionScreenshots();
			}
			if (GUILayout.Button("Generate Wiki Html", GUILayout.MinHeight(30f)))
			{
				GenerateActionWikiHtml();
				GenerateActionsEnum();
			}
			if (GUILayout.Button("Generate Doc Json", GUILayout.MinHeight(30f)))
			{
				GenerateActionJson();
			}
			FsmEditorGUILayout.Divider();
			if (GUI.changed)
			{
				SavePreferences();
			}
			GUILayout.FlexibleSpace();
			GUILayout.Label("Resize window height to fit largest action screenshot...");
		}
		else
		{
			ActionEditor.PreviewMode = true;
			FsmEditorGUILayout.AutoLabelWidth(position.width);
			EditorGUILayout.Space();
			EditorGUILayout.BeginVertical(FsmEditorStyles.BottomBarBG);
			if (previewAction != null)
			{
				FsmEditor.ActionEditor.OnGUI(previewAction);
			}
			else
			{
				GUILayout.Space(20f);
			}
			EditorGUILayout.EndVertical();
			if (Event.current.type == EventType.Repaint)
			{
				SaveActionScreenshot();
				NextActionScreenshot();
			}
			GUILayout.FlexibleSpace();
			if (capturingGUI && EditorUtility.DisplayCancelableProgressBar("Saving Action Screenshots...", "", (float)actionIndex / (float)Actions.List.Count))
			{
				FinishCapture();
				GUIUtility.ExitGUI();
			}
		}
		ActionEditor.PreviewMode = false;
	}

	private void SavePreferences()
	{
		EditorPrefs.SetString("PlayMaker.DocHelpers.ImagesUrl", imagesUrl);
		EditorPrefs.SetInt("PlayMaker.DocHelpers.SelectedCategory", selectedCategory);
		EditorPrefs.SetString("PlayMaker.DocHelpers.ScreenshotsSavePath", screenshotsSavePath);
		EditorPrefs.SetString("PlayMaker.DocHelpers.HtmlSavePath", htmlSavePath);
	}

	private void StartCaptureActionScreenshots()
	{
		UnityEngine.Debug.Log("StartCaptureActionScreenshots: " + selectedCategoryName);
		if (!Files.CreateFilePath(screenshotsSavePath))
		{
			UnityEngine.Debug.LogError("Could not create Screenshots folder: " + screenshotsSavePath);
			return;
		}
		stopwatch = new Stopwatch();
		stopwatch.Start();
		capturingGUI = true;
		actionIndex = 0;
		NextActionScreenshot();
	}

	private void GenerateActionJson()
	{
		UnityEngine.Debug.Log("GenerateActionJson: " + selectedCategoryName);
		if (!Files.CreateFilePath(jsonSavePath))
		{
			UnityEngine.Debug.LogError("Could not create Json Directory: " + jsonSavePath);
			return;
		}
		string text = "";
		string text2 = "";
		StreamWriter streamWriter = File.CreateText(jsonSavePath + "/actions.json");
		streamWriter.WriteLine("[");
		actionIndex = -1;
		while (actionIndex < Actions.List.Count - 1)
		{
			actionIndex++;
			if (EditorUtility.DisplayCancelableProgressBar("Saving Action Json...", "", (float)actionIndex / (float)Actions.List.Count))
			{
				return;
			}
			if (selectedCategory > 0 && Actions.CategoryLookup[actionIndex] != selectedCategoryName)
			{
				continue;
			}
			Type type = Actions.List[actionIndex];
			string item = Labels.StripNamespace(type.ToString());
			string actionLabel = Labels.GetActionLabel(type);
			if (exclude.Contains(item))
			{
				continue;
			}
			string category = Actions.GetCategory(type);
			if (SkipCategory(category))
			{
				continue;
			}
			text = text + actionLabel + Environment.NewLine;
			streamWriter.WriteLine("\t{");
			streamWriter.WriteLine("\t\t\"name\":\"{0}\",", actionLabel);
			streamWriter.WriteLine("\t\t\"category\":\"{0}\",", category);
			string text3 = Actions.GetTooltipCodedText(type);
			if (string.IsNullOrEmpty(text3))
			{
				text3 = "TODO";
				text2 = text2 + actionLabel + ": Description\n";
			}
			streamWriter.WriteLine("\t\t\"image\":\"./images/{0}.png\",", Labels.StripNamespace(type.ToString()).Replace(" ", ""));
			streamWriter.WriteLine("\t\t\"description\":\"{0}\",", text3);
			FieldInfo[] fields = ActionData.GetFields(type);
			streamWriter.WriteLine("\t\t\"params\": [");
			for (int i = 0; i < fields.Length; i++)
			{
				FieldInfo fieldInfo = fields[i];
				if (!fieldInfo.IsNotSerialized)
				{
					string text4 = Actions.GetTooltipCodedText(fieldInfo);
					if (string.IsNullOrEmpty(text4))
					{
						text4 = "TODO";
						text2 += $"{actionLabel}: {fieldInfo.Name}\n";
					}
					streamWriter.WriteLine("\t\t\t{");
					streamWriter.WriteLine("\t\t\t\t\"name\":\"{0}\",", ObjectNames.NicifyVariableName(fieldInfo.Name));
					streamWriter.WriteLine("\t\t\t\t\"description\":\"{0}\"", text4);
					streamWriter.WriteLine("\t\t\t}" + ((i < fields.Length - 1) ? "," : ""));
				}
			}
			streamWriter.WriteLine("\t\t]");
			streamWriter.WriteLine("\t\t,\"seeAlso\": [");
			List<SeeAlsoAttribute> list = CustomAttributeHelpers.GetAttributes<SeeAlsoAttribute>(type).ToList();
			if (list.Count > 0)
			{
				for (int j = 0; j < list.Count; j++)
				{
					SeeAlsoAttribute seeAlsoAttribute = list[j];
					streamWriter.WriteLine("\t\t\t{{\"li\":\"{0}\"}}" + ((j < list.Count - 1) ? "," : ""), StringUtils.Escape(seeAlsoAttribute.Text));
				}
			}
			streamWriter.WriteLine("\t\t]");
			if (actionIndex < Actions.List.Count - 3)
			{
				streamWriter.WriteLine("\t},");
			}
		}
		streamWriter.WriteLine("\t}");
		streamWriter.WriteLine("]");
		streamWriter.Close();
		EditorUtility.ClearProgressBar();
		using (StreamWriter streamWriter2 = new StreamWriter(Path.Combine(jsonSavePath, "_allActions.txt")))
		{
			streamWriter2.Write(text);
		}
		using StreamWriter streamWriter3 = new StreamWriter(Path.Combine(jsonSavePath, "_missingTooltips.txt"));
		streamWriter3.Write(text2);
	}

	private void GenerateActionCategoriesWikiHtml()
	{
		if (selectedCategory == 0)
		{
			foreach (string category in Actions.Categories)
			{
				GenerateActionCategoryWikiHtml(category);
			}
			return;
		}
		GenerateActionCategoryWikiHtml(selectedCategoryName);
	}

	private void GenerateActionCategoryWikiHtml(string actionCategory)
	{
		string text = Path.Combine(htmlSavePath, actionCategory ?? "");
		string fullPath = Path.GetFullPath(Application.dataPath + "/../" + text + ".txt");
		if (!Files.CreateFilePath(fullPath))
		{
			return;
		}
		StreamWriter streamWriter = File.CreateText(fullPath);
		streamWriter.WriteLine("<p>TODO: Category description...</p>");
		streamWriter.WriteLine("<div id=\"linkList\"><ul>");
		List<Type> list = new List<Type>(Actions.List);
		list.Sort((Type x, Type y) => string.Compare(x.Name, y.Name, StringComparison.Ordinal));
		foreach (Type item in list)
		{
			if (Actions.GetActionCategory(item) == actionCategory)
			{
				streamWriter.WriteLine("<li>" + Labels.NicifyVariableName(Labels.StripNamespace(item.ToString())) + "</li>");
			}
		}
		streamWriter.WriteLine("</ul></div>");
		streamWriter.Close();
	}

	private void GenerateActionWikiHtml()
	{
		UnityEngine.Debug.Log("GenerateActionWikiHtml: " + selectedCategoryName);
		if (!Files.CreateFilePath(htmlSavePath))
		{
			return;
		}
		GenerateActionCategoriesWikiHtml();
		actionIndex = 0;
		while (actionIndex < Actions.List.Count)
		{
			EditorUtility.DisplayProgressBar("Saving Action Wiki Html...", "Press Escape to cancel", (float)actionIndex / (float)Actions.List.Count);
			if (Event.current.keyCode == KeyCode.Escape)
			{
				return;
			}
			if (selectedCategory > 0 && Actions.CategoryLookup[actionIndex] != selectedCategoryName)
			{
				actionIndex++;
				continue;
			}
			Type type = Actions.List[actionIndex];
			string text = Labels.StripNamespace(type.ToString());
			string category = Actions.GetCategory(type);
			string fullPath = Path.GetFullPath(Application.dataPath + "/../" + htmlSavePath + "/" + category + "/");
			if (!Files.CreateFilePath(fullPath))
			{
				UnityEngine.Debug.LogError("Could not create category path: " + fullPath);
				continue;
			}
			StreamWriter streamWriter = File.CreateText(fullPath + text + ".txt");
			streamWriter.WriteLine("<div id=\"actionImg\"><p><img src=\"" + imagesUrl + text + ".png\" title=\"\" width=\"350\" /></p></div>");
			string text2 = Actions.GetTooltip(type);
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "TODO";
			}
			streamWriter.WriteLine("<div id=\"actionDesc\">\n<p>");
			streamWriter.WriteLine(text2 + "</p>\n</div>");
			FieldInfo[] fields = ActionData.GetFields(type);
			foreach (FieldInfo fieldInfo in fields)
			{
				string text3 = Actions.GetTooltip(fieldInfo);
				if (string.IsNullOrEmpty(text3))
				{
					text3 = "TODO";
				}
				streamWriter.WriteLine("<div id=\"paramRow\">");
				streamWriter.WriteLine("\t<div id=\"paramName\">");
				streamWriter.WriteLine(ObjectNames.NicifyVariableName(fieldInfo.Name) + "</div>");
				streamWriter.WriteLine("\t<div id=\"paramDesc\">");
				streamWriter.WriteLine(text3 + "</div>");
				streamWriter.WriteLine("</div>");
				streamWriter.WriteLine("");
			}
			streamWriter.Close();
			actionIndex++;
		}
		EditorUtility.ClearProgressBar();
	}

	private void GenerateActionsEnum()
	{
		StreamWriter streamWriter = File.CreateText(Path.Combine(htmlSavePath, "ActionsEnum.txt"));
		for (int i = 0; i < Actions.List.Count; i++)
		{
			if (!(Actions.CategoryLookup[i] == "Tests"))
			{
				string text = Labels.StripNamespace(Actions.List[i].ToString());
				if (Enum.IsDefined(typeof(WikiPages), text))
				{
					WikiPages wikiPages = StringToEnum<WikiPages>(text);
					string[] array = new string[5] { "\t\t\t", text, " = ", null, null };
					int num = (int)wikiPages;
					array[3] = num.ToString();
					array[4] = ",";
					streamWriter.WriteLine(string.Concat(array));
				}
				else
				{
					streamWriter.WriteLine("\t\t\t" + text + " = TODO,");
				}
			}
		}
		streamWriter.Close();
	}

	private static T StringToEnum<T>(string name)
	{
		return (T)Enum.Parse(typeof(T), name);
	}

	private void NextActionScreenshot()
	{
		if (actionIndex >= Actions.List.Count)
		{
			FinishCapture();
			return;
		}
		saveScreenshot = false;
		Type type = Actions.List[actionIndex];
		previewActionName = Labels.StripNamespace(type.ToString());
		if (!SkipCategory(Actions.CategoryLookup[actionIndex]) && !exclude.Contains(previewActionName))
		{
			previewAction = (FsmStateAction)Activator.CreateInstance(type);
			previewAction.Reset();
			saveScreenshot = true;
			GUIUtility.hotControl = 0;
			GUIUtility.keyboardControl = 0;
		}
		actionIndex++;
		Repaint();
	}

	private bool SkipCategory(string categoryName)
	{
		if (selectedCategory > 0)
		{
			return selectedCategoryName != categoryName;
		}
		if (!(categoryName == "Tests") && !categoryName.EndsWith("Test") && !(categoryName == "Temp"))
		{
			return categoryName == "PlayMakerInternal";
		}
		return true;
	}

	private void FinishCapture()
	{
		EditorUtility.ClearProgressBar();
		capturingGUI = false;
		stopwatch.Stop();
		UnityEngine.Debug.Log("Captured action screenshots (" + stopwatch.Elapsed.TotalSeconds + "s)");
	}

	private void SaveActionScreenshot()
	{
		if (saveScreenshot)
		{
			SaveScreenshot(Labels.StripNamespace(previewActionName), GUILayoutUtility.GetLastRect());
		}
	}

	private void SaveScreenshot(string actionName, Rect region)
	{
		if (!(region.height < 1f))
		{
			region.y = position.height - region.height - 49f;
			region = region.Scale(EditorGUIUtility.pixelsPerPoint);
			Texture2D texture2D = new Texture2D((int)region.width, (int)region.height, TextureFormat.RGB24, mipChain: false);
			texture2D.ReadPixels(region, 0, 0);
			texture2D.Apply();
			string text = Path.Combine(screenshotsSavePath, actionName);
			string fullPath = Path.GetFullPath(Application.dataPath + "/../" + text + ".png");
			if (Files.CreateFilePath(fullPath))
			{
				byte[] bytes = texture2D.EncodeToPNG();
				UnityEngine.Object.DestroyImmediate(texture2D, allowDestroyingAssets: true);
				File.WriteAllBytes(fullPath, bytes);
			}
		}
	}
}
