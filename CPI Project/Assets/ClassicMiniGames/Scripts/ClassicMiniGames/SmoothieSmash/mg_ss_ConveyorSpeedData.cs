using System.Linq;
using System.Xml;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace SmoothieSmash
{
	public class mg_ss_ConveyorSpeedData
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

		public float ItemSpacing
		{
			get;
			private set;
		}

		public float BaseSpeed
		{
			get;
			private set;
		}

		public float MinSpeedPercent
		{
			get;
			private set;
		}

		public float SpeedRegainPercent
		{
			get;
			private set;
		}

		public mg_ss_ConveyorTimeData TimeDataHead
		{
			get;
			set;
		}

		public mg_ss_ConveyorSpeedData(string p_xmlPath)
		{
			TextAsset textAsset = LoadFromBundle<TextAsset>(p_xmlPath);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(textAsset.text);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/data");
			mg_ss_Resources.LoadXMLClass(this, xmlNode);
			mg_ss_ConveyorTimeData mg_ss_ConveyorTimeData = null;
			foreach (XmlElement item in xmlNode.ChildNodes.OfType<XmlElement>())
			{
				if (TimeDataHead == null)
				{
					TimeDataHead = new mg_ss_ConveyorTimeData();
					mg_ss_ConveyorTimeData = TimeDataHead;
				}
				else
				{
					mg_ss_ConveyorTimeData.NextData = new mg_ss_ConveyorTimeData();
					mg_ss_ConveyorTimeData = mg_ss_ConveyorTimeData.NextData;
				}
				mg_ss_Resources.LoadXMLClass(mg_ss_ConveyorTimeData, item);
			}
		}
	}
}
