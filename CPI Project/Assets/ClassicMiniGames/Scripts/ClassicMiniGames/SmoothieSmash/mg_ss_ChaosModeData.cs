using System.Linq;
using System.Xml;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace SmoothieSmash
{
	public class mg_ss_ChaosModeData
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

		public float TimeActive
		{
			get;
			private set;
		}

		public int FruitPerSecond
		{
			get;
			private set;
		}

		public mg_ss_ChaosModeData NextData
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
			mg_ss_ChaosModeData mg_ss_ChaosModeData = null;
			foreach (XmlElement item in xmlNode.ChildNodes.OfType<XmlElement>())
			{
				if (mg_ss_ChaosModeData == null)
				{
					mg_ss_ChaosModeData = this;
				}
				else
				{
					mg_ss_ChaosModeData.NextData = new mg_ss_ChaosModeData();
					mg_ss_ChaosModeData = mg_ss_ChaosModeData.NextData;
				}
				mg_ss_Resources.LoadXMLClass(mg_ss_ChaosModeData, item);
			}
		}
	}
}
