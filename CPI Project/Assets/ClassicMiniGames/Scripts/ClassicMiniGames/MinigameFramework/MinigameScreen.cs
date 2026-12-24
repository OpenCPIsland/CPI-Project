using DisneyMobile.CoreUnitySystems;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace MinigameFramework
{
	public class MinigameScreen : UIControlBase
	{
		private const string BUNDLE = "classicminigames/mg-screenelements.sa.unity3d.txt";

		private static T LoadFromBundle<T>(string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		private Button m_btnPause;

		public bool ShouldShowPauseOver
		{
			get;
			protected set;
		}

		protected bool HasPauseButton
		{
			get;
			set;
		}

		public MinigameScreen()
		{
			HasPauseButton = true;
			ShouldShowPauseOver = true;
		}

		public override void LoadUI(Dictionary<string, string> propertyList = null)
		{
			if (HasPauseButton)
			{
				GameObject prefab = LoadFromBundle<GameObject>("ScreenElements/Common/mg_btn_pause");
				m_btnPause = CreateUIElement(prefab).GetComponent<Button>();
				m_btnPause.onClick.AddListener(OnCloseClicked);
			}
			base.LoadUI(propertyList);
		}

		public override void UnloadUI()
		{
			if (m_btnPause != null)
			{
				m_btnPause.onClick.RemoveListener(OnCloseClicked);
			}
			base.UnloadUI();
		}

		protected virtual void OnCloseClicked()
		{
			MinigameManager.GetActive().PauseGame();
		}

		private void EnableButtons(bool _enabled = true)
		{
			if (m_btnPause != null)
			{
				m_btnPause.gameObject.SetActive(_enabled);
			}
			Button[] componentsInChildren = GetComponentsInChildren<Button>();
			Button[] array = componentsInChildren;
			foreach (Button button in array)
			{
				button.interactable = _enabled;
			}
		}

		public override void OnStacked(string prevTopName)
		{
			base.OnStacked(prevTopName);
			EnableButtons(false);
		}

		public override void OnPoppedToTop(string prevTopName)
		{
			base.OnPoppedToTop(prevTopName);
			EnableButtons();
		}
	}
}
