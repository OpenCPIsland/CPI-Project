using System;
using System.ComponentModel;
using HutongGames.Editor;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class SearchWindow : BaseEditorWindow
	{
		private SearchBox searchBox;

		private string searchString = "";

		public override void InitWindowTitle()
		{
			SetTitle("FSM Search");
		}

		public override void Initialize()
		{
			isToolWindow = true;
			minSize = new Vector2(200f, 100f);
			InitSearchBox();
			Repaint();
		}

		private void InitSearchBox()
		{
			if (this.searchBox == null)
			{
				this.searchBox = new SearchBox(this);
				SearchBox searchBox = this.searchBox;
				searchBox.SearchChanged = (EditorApplication.CallbackFunction)Delegate.Combine(searchBox.SearchChanged, new EditorApplication.CallbackFunction(UpdateSearchResults));
				this.searchBox.Focus();
			}
		}

		private void UpdateSearchResults()
		{
			Debug.Log("Search!");
			searchString = searchBox.SearchString;
			string.IsNullOrEmpty(searchString);
		}

		public override void DoGUI()
		{
			DoMainToolbar();
		}

		private void DoMainToolbar()
		{
			EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
			searchBox.OnGUI();
			FsmEditorGUILayout.ToolbarSettingsButton();
			EditorGUILayout.EndHorizontal();
		}
	}
}
