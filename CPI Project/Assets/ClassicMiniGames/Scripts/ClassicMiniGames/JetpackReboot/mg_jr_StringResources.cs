using System;
using System.Xml;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace JetpackReboot
{
	public class mg_jr_StringResources : mg_jr_MappedResources<string, mg_jr_Text>
	{
		private const string BUNDLE = "classicminigames/mg-jetpackreboot.sa.unity3d.txt";

		private static T LoadFromBundle<T>(string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		private const string TEXT_RESOURCE_FOLDER = "JetpackReboot/Text/";

		private const string TEXT_RESOURCE_FILENAME = "msg";

		public override void LoadResources()
		{
			TextAsset textAsset = LoadFromBundle<TextAsset>("JetpackReboot/Text/msg");
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(textAsset.text);
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/TextArr/Text");
			foreach (XmlNode item in xmlNodeList)
			{
				string value = item.Attributes["id_utf8_r0"].Value;
				value = value.Remove(0, value.IndexOf(".") + 1);
				mg_jr_Text key = (mg_jr_Text)Enum.Parse(typeof(mg_jr_Text), value);
				string value2 = item.Attributes["texts_utf8_r1"].Value;
				AddResourceMapping(key, value2);
			}
		}
	}
}
