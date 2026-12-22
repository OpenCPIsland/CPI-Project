using DevonLocalization.Core;
using Disney.MobileNetwork;
using TMPro;
using UnityEngine;

namespace ThinIce
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class mg_ti_Text : MonoBehaviour
	{
		public string[] Tokens;

		public string TouchSuffix;

		public string PadSuffix;

		private mg_ti_EDevice m_device;

		private void OnEnable()
		{
			Refresh();
		}

		public void SetDevice(mg_ti_EDevice _device)
		{
			if (m_device != _device)
			{
				m_device = _device;
				Refresh();
			}
		}

		private void Refresh()
		{
			if (!Service.IsSet<Localizer>())
			{
				return;
			}
			string text = (m_device == mg_ti_EDevice.Touch) ? TouchSuffix : ((m_device == mg_ti_EDevice.Pad) ? PadSuffix : string.Empty);
			string[] array = new string[Tokens.Length];
			for (int i = 0; i < Tokens.Length; i++)
			{
				array[i] = Service.Get<Localizer>().GetTokenTranslation(mg_ti_Constants.TOKEN_PREFIX + Tokens[i] + text);
			}
			GetComponent<TextMeshProUGUI>().text = string.Join(" ", array);
		}
	}
}
