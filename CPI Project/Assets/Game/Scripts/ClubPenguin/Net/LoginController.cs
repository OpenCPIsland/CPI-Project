using ClubPenguin.Mix;
using Disney.MobileNetwork;
using Tweaker.Core;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.Net
{
	[AutoStaticsCleanup]
	public partial class LoginController
	{
		private MixLoginCreateService loginService;

		private GameObject popupRoot;

		public static bool SkipAutoLogin = false;

		[Tweakable("Session.SetAutoLogin")]
		public static bool AutoLoginEnabled
		{
			get
			{
				return Service.Get<GameSettings>().AutoLogin.Value;
			}
			set
			{
				Service.Get<GameSettings>().AutoLogin.SetValue(value);
			}
		}

		public LoginController()
		{
			loginService = Service.Get<MixLoginCreateService>();
		}

		public void SetNetworkConfig(NetworkServicesConfig config)
		{
			loginService.SetNetworkConfig(config);
			loginService.GetRegistrationConfig();
		}
	}
}
