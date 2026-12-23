using TMPro;
using UnityEngine;

namespace DanceContest
{
	public class mg_dc_Label : MonoBehaviour
	{
		public TextMeshProUGUI Text;

		public TextMeshProUGUI Outline;

		public void SetText(string _text)
		{
			Text.text = _text;
			Outline.text = _text;
		}

		public void SetColor(Color _color)
		{
			Text.color = _color;
		}
	}
}
