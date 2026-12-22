using DevonLocalization.Core;
using Disney.MobileNetwork;
using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_LocalizedObjects : MonoBehaviour
	{
		public GameObject English;

		public GameObject Spanish;

		public GameObject French;

		public GameObject Portuguese;

		private void OnEnable()
		{
			GameObject gameObject = English;
			if (Service.IsSet<Localizer>())
			{
				switch (Service.Get<Localizer>().Language)
				{
				case DevonLocalization.Core.Language.es_LA:
					gameObject = Spanish;
					break;
				case DevonLocalization.Core.Language.fr_FR:
					gameObject = French;
					break;
				case DevonLocalization.Core.Language.pt_BR:
					gameObject = Portuguese;
					break;
				}
			}
			English.SetActive(gameObject == English);
			Spanish.SetActive(gameObject == Spanish);
			French.SetActive(gameObject == French);
			Portuguese.SetActive(gameObject == Portuguese);
		}
	}
}
