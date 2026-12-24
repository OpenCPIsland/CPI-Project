using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using Unity.Scripting.LifecycleManagement;

namespace DisneyMobile.CoreUnitySystems
{
	[AutoStaticsCleanup]
	public partial class UIBuilder
	{
		public const string LAYOUT_FILE_FOLDER = "Screens/";

		public const string UI_ELEMENT_FOLDER = "ScreenElements/";

		private const string SCREENS_BUNDLE = "classicminigames/mg-screens.sa.unity3d.txt";

		private const string SCREEN_ELEMENTS_BUNDLE = "classicminigames/mg-screenelements.sa.unity3d.txt";

		private static T LoadFromBundle<T>(string _bundle, string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, _bundle }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		private static UIBuilder instance;

		private Dictionary<string, string> attributes = new Dictionary<string, string>();

		private bool isCurrentNodePrefab = false;

		public static UIBuilder Instance
		{
			get
			{
				if (instance == null)
				{
					instance = new UIBuilder();
				}
				return instance;
			}
		}

		private UIBuilder()
		{
		}

		public void buildScreen(string screenName, GameObject screenRootGameObject)
		{
			TextAsset textAsset = LoadFromBundle<TextAsset>(SCREENS_BUNDLE, "Screens/" + screenName);
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(textAsset.text));
			string text = "";
			IUIElementsXMLHandler iUIElementsXMLHandler = null;
			while (xmlTextReader.Read())
			{
				switch (xmlTextReader.NodeType)
				{
				case XmlNodeType.Element:
					if (xmlTextReader.Name == "Panels")
					{
						isCurrentNodePrefab = true;
						if (xmlTextReader.MoveToNextAttribute() && xmlTextReader.Name == "controlScript" && screenRootGameObject.GetComponent(xmlTextReader.Value) == null)
						{
							UIControlBase uIControlBase = screenRootGameObject.AddComponent(Type.GetType(xmlTextReader.Value)) as UIControlBase;
							if (uIControlBase != null)
							{
								uIControlBase.ScreenName = screenName;
							}
						}
					}
					else
					{
						if (!isCurrentNodePrefab)
						{
							break;
						}
						text = xmlTextReader.Name;
						attributes.Clear();
						while (xmlTextReader.MoveToNextAttribute())
						{
							if (xmlTextReader.IsEmptyElement)
							{
								Logger.LogWarning(this, "#EnptyElement\n");
							}
							else
							{
								attributes[xmlTextReader.Name] = xmlTextReader.Value;
							}
						}
						GameObject gameObject = UnityEngine.Object.Instantiate(LoadFromBundle<GameObject>(SCREEN_ELEMENTS_BUNDLE, "ScreenElements/" + text));
						gameObject.transform.SetParent(screenRootGameObject.transform, false);
						iUIElementsXMLHandler = gameObject.GetComponent<UIElementBase>();
						iUIElementsXMLHandler.ReadAttributesFromDictionary(attributes);
					}
					break;
				case XmlNodeType.EndElement:
					if (xmlTextReader.Name == "Panels")
					{
						isCurrentNodePrefab = false;
					}
					break;
				}
			}
		}
	}
}
