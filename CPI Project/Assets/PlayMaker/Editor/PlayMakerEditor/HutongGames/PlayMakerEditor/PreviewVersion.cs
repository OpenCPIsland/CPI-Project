using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class PreviewVersion
	{
		public static void HelpBox()
		{
			EditorGUILayout.HelpBox(Strings.Label_PREVIEW_VERSION, MessageType.None);
		}

		public static void ContextMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Preview_Version));
			genericMenu.AddItem(new GUIContent(Strings.Menu_Buy_Playmaker), on: false, EditorCommands.OpenOnlineStore);
			genericMenu.ShowAsContext();
		}
	}
}
