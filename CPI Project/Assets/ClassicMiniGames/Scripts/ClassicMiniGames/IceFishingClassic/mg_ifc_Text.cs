using DevonLocalization.Core;
using Disney.MobileNetwork;

namespace IceFishingClassic
{
	public static class mg_ifc_Text
	{
		public static string LanguageLabel
		{
			get
			{
				if (!Service.IsSet<Localizer>())
				{
					return "en";
				}
				string text = Service.Get<Localizer>().Language.ToString().Split('_')[0];
				return (text == "none") ? "en" : text;
			}
		}

		public static string Get(string _token)
		{
			if (!Service.IsSet<Localizer>())
			{
				return string.Empty;
			}
			return Service.Get<Localizer>().GetTokenTranslation(mg_ifc_Constants.TOKEN_PREFIX + _token);
		}

		public static string Get(string _token, mg_ifc_EDevice _device)
		{
			if (_device == mg_ifc_EDevice.PAD)
			{
				string text = Get(_token + mg_ifc_Constants.PAD_SUFFIX);
				if (!string.IsNullOrEmpty(text) && !text.EndsWith(mg_ifc_Constants.PAD_SUFFIX))
				{
					return text;
				}
			}
			return Get(_token);
		}

		public static string Replace(string _text, params object[] _values)
		{
			for (int i = 0; i < _values.Length; i++)
			{
				_text = _text.Replace("%" + i, _values[i].ToString());
			}
			return _text;
		}
	}
}
