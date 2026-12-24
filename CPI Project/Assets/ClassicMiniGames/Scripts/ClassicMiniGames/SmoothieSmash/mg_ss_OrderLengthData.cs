using System.Linq;
using System.Xml;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace SmoothieSmash
{
	public class mg_ss_OrderLengthData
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

		public mg_ss_OrderLengthData NextData;

		public int MinRecipesCompleted
		{
			get;
			private set;
		}

		public int MinLength
		{
			get;
			private set;
		}

		public int MaxLength
		{
			get;
			private set;
		}

		public bool SpecialAllowed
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
			mg_ss_OrderLengthData mg_ss_OrderLengthData = null;
			foreach (XmlElement item in xmlNode.ChildNodes.OfType<XmlElement>())
			{
				if (mg_ss_OrderLengthData == null)
				{
					mg_ss_OrderLengthData = this;
				}
				else
				{
					mg_ss_OrderLengthData.NextData = new mg_ss_OrderLengthData();
					mg_ss_OrderLengthData = mg_ss_OrderLengthData.NextData;
				}
				mg_ss_Resources.LoadXMLClass(mg_ss_OrderLengthData, item);
			}
		}
	}
}
