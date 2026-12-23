using DevonLocalization.Core;
using Disney.MobileNetwork;

namespace PuffleLaunch
{
	public static class mg_pl_Text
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
			return Service.Get<Localizer>().GetTokenTranslation(mg_pl_Constants.TOKEN_PREFIX + _token);
		}

		public static string Get(mg_pl_Clip _clip, mg_pl_EDevice _device)
		{
			return Get((_clip.PadText && _device == mg_pl_EDevice.PAD) ? (_clip.Token + mg_pl_Constants.PAD_SUFFIX) : _clip.Token);
		}

		public static string Time(int _seconds, string _separator)
		{
			int num = _seconds % 60;
			return _seconds / 60 + _separator + ((num < 10) ? "0" : string.Empty) + num;
		}
	}
}
