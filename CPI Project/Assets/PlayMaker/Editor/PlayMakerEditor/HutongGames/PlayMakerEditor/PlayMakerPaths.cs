using System.ComponentModel;
using System.IO;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class PlayMakerPaths
	{
		private const string DefaultRuntimePath = "Assets/Plugins/PlayMaker/";

		private const string DefaultEditorPath = "Assets/PlayMaker/Editor/";

		private const string EditorAssemblyFolder = "PlayMakerEditor";

		private const string EditorAssemblyDefinition = "PlayMakerEditor.asmdef";

		public static string ProjectPath { get; private set; }

		public static string RuntimePath { get; private set; }

		public static string EditorPath { get; private set; }

		public static string EditorResourcesPath { get; private set; }

		public static string WatermarksPath { get; private set; }

		public static string ResourcesPath { get; private set; }

		public static string TemplatesPath { get; private set; }

		public static string RuntimeFullPath { get; private set; }

		public static string EditorFullPath { get; private set; }

		public static string WatermarksFullPath { get; private set; }

		public static string ResourcesFullPath { get; private set; }

		public static string TemplatesFullPath { get; private set; }

		static PlayMakerPaths()
		{
			LoadPaths();
		}

		private static void LoadPaths()
		{
			RuntimePath = DefaultRuntimePath;
			EditorPath = FindEditorPath();
			EditorResourcesPath = FixPath(Path.Combine(EditorPath, "Resources"));
			WatermarksPath = FixPath(Path.Combine(EditorPath, "Watermarks"));
			string path = EditorPath.Substring(0, EditorPath.Length - 7);
			ResourcesPath = FixPath(Path.Combine(path, "Resources"));
			TemplatesPath = FixPath(Path.Combine(path, "Templates"));
			ProjectPath = FixPath(Path.GetFullPath(Path.Combine(Application.dataPath, "..")) + "/");
			RuntimeFullPath = FixPath(Path.GetFullPath(Path.Combine(ProjectPath, RuntimePath)));
			EditorFullPath = FixPath(Path.GetFullPath(Path.Combine(ProjectPath, EditorPath)));
			WatermarksFullPath = FixPath(Path.GetFullPath(Path.Combine(ProjectPath, WatermarksPath)));
			TemplatesFullPath = FixPath(Path.GetFullPath(Path.Combine(ProjectPath, TemplatesPath)));
			ResourcesFullPath = FixPath(Path.GetFullPath(Path.Combine(ProjectPath, ResourcesPath)));
		}

		private static string FindEditorPath()
		{
			string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
			if (File.Exists(Path.Combine(projectRoot, DefaultEditorPath, EditorAssemblyFolder, EditorAssemblyDefinition)))
			{
				return DefaultEditorPath;
			}
			string[] files = Directory.GetFiles(Application.dataPath, EditorAssemblyDefinition, SearchOption.AllDirectories);
			if (files.Length == 0)
			{
				Debug.LogError("PlayMakerPaths: Could not find: " + EditorAssemblyDefinition);
				return DefaultEditorPath;
			}
			string directoryName = Path.GetDirectoryName(Path.GetDirectoryName(files[0]));
			return FixPath("Assets" + directoryName.Substring(Application.dataPath.Length)) + "/";
		}

		private static string FixPath(string path)
		{
			return path.Replace("\\", "/");
		}

		public static string GetTemplatesDirectory()
		{
			if (!Directory.Exists(TemplatesFullPath))
			{
				return Application.dataPath;
			}
			return TemplatesFullPath;
		}

		public static bool IsValidTemplateSavePath(string path)
		{
			return PathIsInProject(path);
		}

		public static bool PathIsInProject(string path)
		{
			path = Path.GetDirectoryName(path);
			if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
			{
				return false;
			}
			return path.ToLowerInvariant().Replace("\\", "/").Contains(Application.dataPath.ToLowerInvariant().Replace("\\", "/"));
		}
	}
}
