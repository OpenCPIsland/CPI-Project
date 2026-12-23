using DevonLocalization.Core;
using Disney.MobileNetwork;

namespace SmoothieSmashClassic
{
	public static class mg_sc_Text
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
			return Service.Get<Localizer>().GetTokenTranslation(mg_sc_Constants.TOKEN_PREFIX + _token);
		}
	}
}
