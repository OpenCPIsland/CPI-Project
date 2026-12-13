using HutongGames.Editor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class FsmQuaternionEditor : FsmVariableEditor
	{
		public FsmQuaternionEditor(FsmVariable variable)
			: base(variable)
		{
		}

		public override void DoValueField(GUIContent label, bool isAsset)
		{
			GUIHelpers.QuaternionEulerAnglesPropertyField(valueProp, label);
		}
	}
}
