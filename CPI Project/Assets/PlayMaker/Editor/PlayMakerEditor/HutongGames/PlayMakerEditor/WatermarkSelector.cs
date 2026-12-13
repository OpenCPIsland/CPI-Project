using HutongGames.Editor;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	internal class WatermarkSelector
	{
		private static Vector2 scrollViewPosition;

		private static GUIContent[] watermarkThumbs;

		private static float gridWidth;

		private static float gridHeight;

		private static int selectedWatermarkIndex;

		public static void Init()
		{
			Texture[] textures = Watermarks.GetTextures();
			string[] names = Watermarks.GetNames();
			watermarkThumbs = new GUIContent[textures.Length];
			for (int i = 0; i < textures.Length; i++)
			{
				watermarkThumbs[i] = new GUIContent(textures[i], names[i]);
			}
			gridWidth = FsmEditor.InspectorPanelWidth - 24f;
			gridHeight = (float)(textures.Length / 4) * gridWidth / 4f;
		}

		public static void ResetSelection()
		{
			if (watermarkThumbs == null)
			{
				Init();
			}
			if (watermarkThumbs == null)
			{
				Debug.LogError(Strings.Error_Could_not_load_watermarks);
				return;
			}
			Texture texture = Watermarks.Get(FsmEditor.SelectedFsm);
			selectedWatermarkIndex = -1;
			for (int i = 0; i < watermarkThumbs.Length; i++)
			{
				if (texture == watermarkThumbs[i].image)
				{
					selectedWatermarkIndex = i;
				}
			}
		}

		public static void OnGUI()
		{
			if (!FsmEditorSettings.EnableWatermarks)
			{
				GUILayout.Label(Strings.Label_Watermarks_Are_Disabled);
				if (GUILayout.Button(Strings.Command_Enable_Watermarks))
				{
					FsmEditorSettings.EnableWatermarks = true;
				}
				if (GUILayout.Button(Strings.Command_Finished))
				{
					Cancel();
				}
				GUILayout.FlexibleSpace();
				return;
			}
			GUILayout.Label(Strings.Label_Select_A_Watermark);
			FsmEditorGUILayout.PanelDivider();
			if (watermarkThumbs == null || watermarkThumbs.Length == 0)
			{
				EditorGUILayout.HelpBox(Strings.Error_Missing_Watermark_Texture, MessageType.Warning);
				GUILayout.FlexibleSpace();
			}
			else
			{
				scrollViewPosition = GUILayout.BeginScrollView(scrollViewPosition);
				GUIHelpers.BeginGuiContentColor(FsmEditorStyles.WatermarkTintSolid);
				int num = GUILayout.SelectionGrid(selectedWatermarkIndex, watermarkThumbs, 4, GUILayout.Width(gridWidth), GUILayout.Height(gridHeight));
				if (num != selectedWatermarkIndex)
				{
					SelectWatermark(num);
				}
				GUIHelpers.EndGuiContentColor();
				GUILayout.EndScrollView();
			}
			FsmEditorGUILayout.PanelDivider();
			if (GUILayout.Button(Strings.Command_Clear_Watermark))
			{
				Watermarks.Set(FsmEditor.SelectedFsm, "");
				Cancel();
			}
			if (GUILayout.Button(Strings.Command_Finished))
			{
				Cancel();
			}
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box(Strings.Hint_Watermarks, FsmEditorStyles.HintBox);
			}
			EditorGUILayout.Space();
		}

		private static void SelectWatermark(int index)
		{
			string[] names = Watermarks.GetNames();
			Watermarks.Set(FsmEditor.SelectedFsm, names[index]);
			FsmEditor.SetFsmDirty(errorCheck: false);
			selectedWatermarkIndex = index;
		}

		private static void Cancel()
		{
			FsmEditor.Inspector.SetMode(InspectorMode.FsmInspector);
		}
	}
}
