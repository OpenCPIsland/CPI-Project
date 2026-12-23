using TMPro;
using UnityEngine;

namespace SmoothieSmashClassic
{
	public class mg_sc_Label : MonoBehaviour
	{
		private const float LINE_ROOM = 0.35f;

		private const float WRAP_STEP = 0.94f;

		private const int MAX_STEPS = 16;

		public TMP_Text Text;

		public TMP_Text[] Copies = new TMP_Text[0];

		public string Token;

		public bool PadText;

		public float Size;

		public string Group;

		public float FontSize
		{
			get
			{
				return Text.fontSize;
			}
			set
			{
				Text.fontSize = value;
				foreach (TMP_Text copy in Copies)
				{
					copy.fontSize = value;
				}
			}
		}

		public void Refresh(mg_sc_EDevice _device)
		{
			if (!string.IsNullOrEmpty(Token))
			{
				Show(mg_sc_Text.Get((PadText && _device == mg_sc_EDevice.PAD) ? (Token + mg_sc_Constants.PAD_SUFFIX) : Token));
			}
		}

		public void Show(string _text)
		{
			Text.text = _text;
			Fit();
			foreach (TMP_Text copy in Copies)
			{
				copy.text = _text;
				copy.fontSize = Text.fontSize;
			}
		}

		private void Fit()
		{
			Text.fontSize = Size;
			bool flag = Text.textWrappingMode == TextWrappingModes.NoWrap;
			for (int i = 0; i < MAX_STEPS; i++)
			{
				Rect rect = Text.rectTransform.rect;
				Vector2 preferredValues = Text.GetPreferredValues(Text.text, flag ? float.PositiveInfinity : rect.width, float.PositiveInfinity);
				float num = Mathf.Max(Mathf.Max(preferredValues.x, LongestWord()) / rect.width, preferredValues.y / (rect.height + Size * LINE_ROOM));
				if (num <= 1.001f)
				{
					break;
				}
				Text.fontSize *= flag ? (1f / num) : WRAP_STEP;
			}
		}

		private float LongestWord()
		{
			float num = 0f;
			foreach (string text in Text.text.Split(' '))
			{
				num = Mathf.Max(num, Text.GetPreferredValues(text, float.PositiveInfinity, float.PositiveInfinity).x);
			}
			return num;
		}
	}
}
