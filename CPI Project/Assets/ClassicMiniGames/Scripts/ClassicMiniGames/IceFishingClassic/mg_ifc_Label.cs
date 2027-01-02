using TMPro;
using UnityEngine;

namespace IceFishingClassic
{
	public class mg_ifc_Label : MonoBehaviour
	{
		public TMP_Text Text;

		public string Token;

		public bool Upper;

		public bool PadText;

		public void Refresh(mg_ifc_EDevice _device)
		{
			if (string.IsNullOrEmpty(Token))
			{
				return;
			}
			string text = PadText ? mg_ifc_Text.Get(Token, _device) : mg_ifc_Text.Get(Token);
			Text.text = Upper ? text.ToUpperInvariant() : text;
		}
	}
}
