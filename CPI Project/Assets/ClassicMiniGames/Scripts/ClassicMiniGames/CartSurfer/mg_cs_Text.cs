using DevonLocalization.Core;
using Disney.MobileNetwork;
using TMPro;
using UnityEngine;

namespace CartSurfer
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class mg_cs_Text : MonoBehaviour
	{
		public string Token;

		private void OnEnable()
		{
			GetComponent<TextMeshProUGUI>().text = Get(Token);
		}

		public static string Get(string _token)
		{
			if (!Service.IsSet<Localizer>())
			{
				return string.Empty;
			}
			return Service.Get<Localizer>().GetTokenTranslation(mg_cs_Constants.TOKEN_PREFIX + _token);
		}

		public static string Get(string _token, params object[] _values)
		{
			return string.Format(Get(_token), _values);
		}

		public static string Get(string _token, mg_cs_EDevice _device)
		{
			return Get((_device == mg_cs_EDevice.PAD) ? (_token + mg_cs_Constants.PAD_SUFFIX) : _token);
		}
	}
}
