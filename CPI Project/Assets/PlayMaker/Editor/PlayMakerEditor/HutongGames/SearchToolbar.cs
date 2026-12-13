using System;
using HutongGames.Editor;
using HutongGames.PlayMakerEditor;
using UnityEditor;

namespace HutongGames
{
	public class SearchToolbar
	{
		public Action SearchChanged;

		public Action SettingsButtonClicked;

		public bool ShowSettingsButton = true;

		private readonly EditorWindow window;

		private SearchBox searchBox;

		public SearchBox SearchBox => searchBox;

		public string SearchString => searchBox.SearchString;

		public SearchToolbar(EditorWindow _window)
		{
			window = _window;
			InitControls();
		}

		public void SetSearchModes(string[] searchModes)
		{
			searchBox.SearchModes = searchModes;
		}

		private void InitControls()
		{
			if (this.searchBox != null)
			{
				return;
			}
			this.searchBox = new SearchBox(window);
			SearchBox searchBox = this.searchBox;
			searchBox.SearchChanged = (EditorApplication.CallbackFunction)Delegate.Combine(searchBox.SearchChanged, (EditorApplication.CallbackFunction)(() =>
			{
				if (SearchChanged != null)
				{
					SearchChanged();
				}
			}));
			this.searchBox.Focus();
		}

		public void OnGUI()
		{
			InitControls();
			EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
			searchBox.OnGUI();
			if (ShowSettingsButton && FsmEditorGUILayout.ToolbarSettingsButton() && SettingsButtonClicked != null)
			{
				SettingsButtonClicked();
			}
			EditorGUILayout.EndHorizontal();
		}
	}
}
