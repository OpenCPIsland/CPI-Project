using System.Collections.Generic;
using System.Linq;
using System.Xml;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace SmoothieSmash
{
	public class mg_ss_SpecialOrderData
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

		public string Tag
		{
			get;
			private set;
		}

		public int Percentage
		{
			get;
			private set;
		}

		public List<mg_ss_EItemTypes> Order
		{
			get;
			private set;
		}

		public mg_ss_SpecialOrderData NextOrder
		{
			get;
			private set;
		}

		public mg_ss_SpecialOrderData()
		{
			Order = new List<mg_ss_EItemTypes>();
		}

		public void LoadXML(string p_xmlPath)
		{
			TextAsset textAsset = LoadFromBundle<TextAsset>(p_xmlPath);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(textAsset.text);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/data");
			mg_ss_SpecialOrderData mg_ss_SpecialOrderData = null;
			foreach (XmlElement item in xmlNode.ChildNodes.OfType<XmlElement>())
			{
				if (mg_ss_SpecialOrderData == null)
				{
					mg_ss_SpecialOrderData = this;
				}
				else
				{
					mg_ss_SpecialOrderData.NextOrder = new mg_ss_SpecialOrderData();
					mg_ss_SpecialOrderData = mg_ss_SpecialOrderData.NextOrder;
				}
				mg_ss_Resources.LoadXMLClass(mg_ss_SpecialOrderData, item);
				LoadOrder(item, mg_ss_SpecialOrderData);
			}
		}

		private void LoadOrder(XmlElement p_xmlOrder, mg_ss_SpecialOrderData p_data)
		{
			foreach (XmlElement item in p_xmlOrder.ChildNodes.OfType<XmlElement>())
			{
				p_data.Order.Add(mg_ss_ItemGeneratorData.CalculateItemType(item.Attributes["Tag"].Value));
			}
		}
	}
}
