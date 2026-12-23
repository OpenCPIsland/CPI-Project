using DevonLocalization.Core;
using Disney.MobileNetwork;
using TMPro;
using UnityEngine;

namespace DanceContest
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class mg_dc_Text : MonoBehaviour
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
			return Service.Get<Localizer>().GetTokenTranslation(mg_dc_Constants.TOKEN_PREFIX + _token);
		}

		public static string Get(string _token, params object[] _values)
		{
			return string.Format(Get(_token), _values);
		}

		public static string Get(string _token, mg_dc_EDevice _device)
		{
			switch (_device)
			{
			case mg_dc_EDevice.TOUCH:
				return Get(_token + mg_dc_Constants.TOUCH_SUFFIX);
			case mg_dc_EDevice.PAD:
				return Get(_token + mg_dc_Constants.PAD_SUFFIX);
			default:
				return Get(_token);
			}
		}
	}
}
