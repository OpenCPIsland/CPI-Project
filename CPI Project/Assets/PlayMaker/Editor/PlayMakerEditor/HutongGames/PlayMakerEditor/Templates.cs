using System;
using System.Collections.Generic;
using HutongGames.Editor;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class Templates
	{
		private static List<FsmTemplate> list;

		private static List<string> categories;

		public static readonly Dictionary<FsmTemplate, string> CategoryLookup = new Dictionary<FsmTemplate, string>();

		private static readonly Dictionary<string, List<FsmTemplate>> templatesInCategory = new Dictionary<string, List<FsmTemplate>>();

		private static readonly Dictionary<string, int> numTemplatesInCategory = new Dictionary<string, int>();

		private static readonly Dictionary<string, int> categoryIndexLookup = new Dictionary<string, int>();

		public static List<FsmTemplate> List
		{
			get
			{
				if (list == null)
				{
					InitList();
				}
				return list;
			}
		}

		public static List<string> Categories
		{
			get
			{
				if (categories == null)
				{
					InitCategories();
				}
				return categories;
			}
		}

		public static void LoadAll()
		{
			Files.LoadAllTemplates();
			InitList();
		}

		public static void Init()
		{
			InitList();
		}

		public static void InitList()
		{
			list = new List<FsmTemplate>();
			FsmTemplate[] collection = (FsmTemplate[])Resources.FindObjectsOfTypeAll(typeof(FsmTemplate));
			list.AddRange(collection);
			SortList();
			CategorizeTemplates();
		}

		private static void InitCategories()
		{
			CategorizeTemplates();
		}

		public static void SortList()
		{
			list.Sort((FsmTemplate x, FsmTemplate y) => string.Compare(x.Category + "/" + x.name, y.Category + "/" + y.name, StringComparison.Ordinal));
		}

		public static string GetCategory(FsmTemplate template)
		{
			if (template == null)
			{
				return "";
			}
			if (!CategoryLookup.ContainsKey(template))
			{
				CategoryLookup.Add(template, template.Category);
				return template.Category;
			}
			return CategoryLookup[template];
		}

		public static List<FsmTemplate> GetTemplatesInCategory(string category)
		{
			if (templatesInCategory.ContainsKey(category))
			{
				return templatesInCategory[category];
			}
			return new List<FsmTemplate>();
		}

		public static int GetNumTemplatesInCategory(string category)
		{
			if (string.IsNullOrEmpty(category))
			{
				return 0;
			}
			if (!numTemplatesInCategory.ContainsKey(category))
			{
				return 0;
			}
			return numTemplatesInCategory[category];
		}

		public static void SetCategory(FsmTemplate template, string category)
		{
			if (!(template == null) && !(template.Category == category))
			{
				if (category == "No Category")
				{
					category = "";
				}
				UndoUtility.RecordObject(template, Strings.Label_Edit_Template_Category);
				template.Category = category;
				InitList();
			}
		}

		public static int GetCategoryIndex(string category)
		{
			if (category == null)
			{
				category = "";
			}
			if (!categoryIndexLookup.ContainsKey(category))
			{
				return 0;
			}
			return categoryIndexLookup[category];
		}

		private static void CategorizeTemplates()
		{
			categories = new List<string>();
			CategoryLookup.Clear();
			Categories.Clear();
			templatesInCategory.Clear();
			numTemplatesInCategory.Clear();
			categoryIndexLookup.Clear();
			Categories.Add("No Category");
			foreach (FsmTemplate item in List)
			{
				if (!string.IsNullOrEmpty(item.name))
				{
					string text = item.Category;
					if (string.IsNullOrEmpty(text))
					{
						text = "No Category";
					}
					AddTemplateToCategory(item, text);
				}
			}
			for (int i = 0; i < categories.Count; i++)
			{
				string text2 = categories[i];
				categoryIndexLookup.Add(text2, i);
				int count = GetTemplatesInCategory(text2).Count;
				numTemplatesInCategory.Add(text2, count);
			}
		}

		private static void AddTemplateToCategory(FsmTemplate template, string category)
		{
			CategoryLookup.Remove(template);
			CategoryLookup.Add(template, category);
			if (!Categories.Contains(category))
			{
				Categories.Add(category);
			}
			if (!templatesInCategory.TryGetValue(category, out var value))
			{
				value = new List<FsmTemplate>();
				templatesInCategory.Add(category, value);
			}
			value.Remove(template);
			value.Add(template);
		}

		public static void DoSelectTemplateMenu(FsmTemplate SelectedTemplate, GenericMenu.MenuFunction ClearTemplate, GenericMenu.MenuFunction2 SelectTemplate)
		{
			InitList();
			List<string> list = new List<string>();
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.Menu_None), on: false, ClearTemplate);
			for (int i = 0; i < Categories.Count; i++)
			{
				string text = Categories[i];
				foreach (FsmTemplate item in GetTemplatesInCategory(text))
				{
					string text2 = text + "/" + item.name;
					string text3 = Labels.GenerateUniqueLabelWithNumber(list, text2);
					list.Add(text2);
					genericMenu.AddItem(new GUIContent(text3), SelectedTemplate == item, SelectTemplate, item);
				}
			}
			genericMenu.ShowAsContext();
		}
	}
}
