using System.Linq;
using System.Xml;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace SmoothieSmash
{
	public class mg_ss_CoinTierData
	{
		private const string BUNDLE = "classicminigames/mg-smoothiesmash.sa.unity3d.txt";

		private static T LoadFromBundle<T>(string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		public int MinScore
		{
			get;
			private set;
		}

		public int Points
		{
			get;
			private set;
		}

		public mg_ss_CoinTierData NextTier
		{
			get;
			private set;
		}

		public void LoadXML(string p_xmlPath)
		{
			TextAsset textAsset = LoadFromBundle<TextAsset>(p_xmlPath);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(textAsset.text);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/data");
			mg_ss_CoinTierData mg_ss_CoinTierData = null;
			foreach (XmlElement item in xmlNode.ChildNodes.OfType<XmlElement>())
			{
				if (mg_ss_CoinTierData == null)
				{
					mg_ss_CoinTierData = this;
				}
				else
				{
					mg_ss_CoinTierData.NextTier = new mg_ss_CoinTierData();
					mg_ss_CoinTierData = mg_ss_CoinTierData.NextTier;
				}
				mg_ss_Resources.LoadXMLClass(mg_ss_CoinTierData, item);
			}
		}
	}
}
