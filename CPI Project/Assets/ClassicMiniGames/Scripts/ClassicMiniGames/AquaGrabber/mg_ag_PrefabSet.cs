using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace AquaGrabber
{
	public class mg_ag_PrefabSet : ScriptableObject
	{
		private const string BUNDLE = "classicminigames/mg-aquagrabber.sa.unity3d.txt";

		private static T LoadFromBundle<T>(string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		public mg_ag_Clip Bubble;

		public mg_ag_Clip TinyBubble;

		public mg_ag_Clip Splash;

		public mg_ag_Clip SmallItem;

		public mg_ag_Clip HelperArrow;

		public mg_ag_Clip ItemPopup;

		public mg_ag_Clip AllPartsFound;

		public mg_ag_Clip Alarm;

		public mg_ag_Clip HudBar;

		public mg_ag_Clip Sub;

		public mg_ag_Clip EscapeCabin;

		public mg_ag_Clip Puffle;

		public mg_ag_Clip LoadingDot;

		public mg_ag_Clip GrandPuffyDot;

		public mg_ag_Clip TitleScreen;

		public mg_ag_Clip TitleEnglish;

		public mg_ag_Clip TitleSpanish;

		public mg_ag_Clip TitleFrench;

		public mg_ag_Clip TitlePortuguese;

		public mg_ag_Clip Level(int _level)
		{
			return LoadFromBundle<GameObject>("AquaGrabber/Levels/mg_ag_pf_Level" + _level).GetComponent<mg_ag_Clip>();
		}

		public mg_ag_Clip Title(string _locale)
		{
			switch (_locale)
			{
			case "es":
				return TitleSpanish;
			case "fr":
				return TitleFrench;
			case "pt":
				return TitlePortuguese;
			default:
				return TitleEnglish;
			}
		}
	}
}
