using HutongGames.Editor;
using HutongGames.PlayMaker.ActionsInternal;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[CustomActionEditor(typeof(Header))]
	public class HeaderEditor : CustomActionEditor
	{
		private Header header;

		private HtmlTextEditor htmlTextEditor;

		public override bool showCategoryIcon => false;

		public override bool showEnabledCheckbox => false;

		public override void OnEnable()
		{
			header = (Header)target;
			htmlTextEditor = new HtmlTextEditor();
		}

		public override void OnDisable()
		{
			htmlTextEditor = null;
		}

		public override bool OnGUI()
		{
			EditorGUI.BeginChangeCheck();
			GUILayout.BeginVertical(FsmEditorStyles.StandardMargins);
			GUILayout.Space(10f);
			header.comment = htmlTextEditor.OnGUI(header.comment, CustomActionEditor.maxEditorWidth - 20f);
			if (!string.IsNullOrEmpty(header.comment))
			{
				GUILayout.Space(10f);
			}
			GUILayout.EndVertical();
			return EditorGUI.EndChangeCheck();
		}
	}
}
