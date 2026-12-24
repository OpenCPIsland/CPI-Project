using System.Collections.Generic;
using System.Linq;
using System.Xml;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace Pizzatron
{
	public class mg_pt_ConveyorSpeedData
	{
		private const string BUNDLE = "classicminigames/mg-pizzatron.sa.unity3d.txt";

		private static T LoadFromBundle<T>(string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		private List<mg_pt_ConveyorTierData> m_tiers;

		public mg_pt_ConveyorSpeedData(string p_xmlPath)
		{
			m_tiers = new List<mg_pt_ConveyorTierData>();
			TextAsset textAsset = LoadFromBundle<TextAsset>(p_xmlPath);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(textAsset.text);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/data");
			foreach (XmlElement item in xmlNode.ChildNodes.OfType<XmlElement>())
			{
				mg_pt_ConveyorTierData mg_pt_ConveyorTierData = new mg_pt_ConveyorTierData();
				mg_pt_Resources.LoadXMLClass(mg_pt_ConveyorTierData, item);
				m_tiers.Add(mg_pt_ConveyorTierData);
			}
		}

		public int NormalizeTier(int p_tier)
		{
			int result = p_tier;
			if (p_tier < m_tiers[0].Tier)
			{
				result = m_tiers[0].Tier;
			}
			else if (p_tier > m_tiers[m_tiers.Count - 1].Tier)
			{
				result = m_tiers[m_tiers.Count - 1].Tier;
			}
			return result;
		}

		public mg_pt_ConveyorTierData GetTier(int p_tier)
		{
			return m_tiers.Find((mg_pt_ConveyorTierData tier) => tier.Tier == p_tier);
		}
	}
}
