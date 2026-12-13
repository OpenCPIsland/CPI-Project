using HutongGames.PlayMakerEditor;
using UnityEditor;
using UnityEngine;

namespace PlayMaker.ConditionalExpression
{
	[CustomActionEditor(typeof(ConditionalExpression))]
	public class ConditionalExpressionActionEditor : CustomActionEditor
	{
		private ConditionalExpression Target { get; set; }

		public override void OnEnable()
		{
			Target = target as ConditionalExpression;
			Target.OnUpdate();
		}

		public override void OnFocus()
		{
			Target = target as ConditionalExpression;
			Target.OnUpdate();
		}

		public override bool OnGUI()
		{
			EditorGUI.BeginChangeCheck();
			EditField("expression");
			if (EditorGUI.EndChangeCheck())
			{
				Target.Ast = null;
				Target.OnUpdate();
			}
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			FsmEditorGUILayout.ReadonlyTextField((!string.IsNullOrEmpty(Target.LastErrorMessage)) ? Target.LastErrorMessage : Target.rawResult.ToString(), new GUILayoutOption[0]);
			if (GUILayout.Button("Refresh", GUILayout.Width(70f)))
			{
				Target.OnUpdate();
			}
			GUILayout.EndHorizontal();
			EditField("storeResult");
			EditField("isTrueEvent");
			EditField("isFalseEvent");
			EditField("everyFrame");
			return GUI.changed;
		}
	}
}
