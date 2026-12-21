using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public enum LauncherBuildPlatform
{
    Windows,
    Linux,
    macOS
}

/// <summary>
/// Builds the standalone launcher (Assets/Launcher/Scenes/Main.unity) on its own,
/// without the game scenes from Build Settings. The launcher downloads the game
/// (manifest + asset bundles) at runtime, so the resulting build is a small
/// executable that can be shipped as a stub installer/downloader.
///
/// Unity always packs every Resources folder and the whole StreamingAssets folder
/// into a player build, regardless of which scenes are built. To keep the launcher
/// small, those folders are temporarily moved aside (out of any Resources /
/// StreamingAssets folder) for the duration of the launcher build and moved back
/// afterwards (see ExcludeGameResources).
/// </summary>
[InitializeOnLoad]
public static class LauncherBuilder
{
    private enum RunStep
    {
        Switch,
        WaitAfterSwitch,
        Build
    }

    private const string LauncherScenePath = "Assets/Launcher/Scenes/Main.unity";
    private const string PrefPrefix = "CPI.LauncherBuild.";
    private const string RunPrefix = "CPI.LauncherBuild.Run.";
    private const string RunActiveKey = RunPrefix + "Active";
    private const string RunPlatformKey = RunPrefix + "Platform";
    private const string RunStepKey = RunPrefix + "Step";
    private const string RunProgressKey = RunPrefix + "ProgressId";
    private const string RunWaitStartKey = RunPrefix + "WaitStart";
    private const string RunIdleSinceKey = RunPrefix + "IdleSince";
    private const string RunCancelKey = RunPrefix + "Cancel";
    private const string DefaultFileName = "CP Island Launcher";
    private const float IdleSeconds = 2f;
    private const int WaitTimeoutSeconds = 300;
    private const string StashFolderName = "LauncherBuildStash";
    private const string StashManifestName = "manifest.txt";
    // Game resources are moved here (inside Assets, but outside any Resources /
    // StreamingAssets folder) for the duration of the launcher build. Using
    // AssetDatabase.MoveAsset updates the asset database synchronously, unlike
    // moving folders on disk + Refresh(), which the player build can race ahead of.
    private const string StashAssetFolder = "Assets/__LauncherStash__";

    // Resources content the launcher itself needs at runtime. Everything else under
    // any Resources folder, plus all of StreamingAssets, is stashed during the build.
    private static readonly string[] KeepResourcePrefixes =
    {
        "Assets/Generated/Resources",
        "Assets/Game/Resources/Configuration",
        "Assets/Launcher",
        // TextMeshPro loads its settings/essentials via Resources.Load at runtime.
        "Assets/TextMesh Pro/Resources"
    };

    private static bool ticking;
    private static bool reloading;

    public static readonly LauncherBuildPlatform[] AllPlatforms =
    {
        LauncherBuildPlatform.Windows,
        LauncherBuildPlatform.Linux,
        LauncherBuildPlatform.macOS
    };

    static LauncherBuilder()
    {
        AssemblyReloadEvents.beforeAssemblyReload += () => reloading = true;
        if (IsRunning)
        {
            EditorApplication.delayCall += Resume;
        }
        else if (StashManifestExists())
        {
            // A previous launcher build was interrupted while game resources were
            // stashed. Put them back before anything else touches the project.
            EditorApplication.delayCall += RestoreStashedResources;
        }
    }

    public static bool ExcludeGameResources
    {
        get { return EditorPrefs.GetBool(PrefPrefix + "ExcludeGameResources", true); }
        set { EditorPrefs.SetBool(PrefPrefix + "ExcludeGameResources", value); }
    }

    public static bool IsRunning
    {
        get { return SessionState.GetBool(RunActiveKey, false); }
    }

    public static string RunStatus
    {
        get
        {
            if (!IsRunning)
            {
                return "";
            }
            int id = SessionState.GetInt(RunProgressKey, -1);
            if (id >= 0 && Progress.Exists(id))
            {
                return Progress.GetDescription(id);
            }
            return "Running...";
        }
    }

    public static BuildTarget GetTarget(LauncherBuildPlatform platform)
    {
        switch (platform)
        {
            case LauncherBuildPlatform.Windows:
                return BuildTarget.StandaloneWindows64;
            case LauncherBuildPlatform.Linux:
                return BuildTarget.StandaloneLinux64;
            case LauncherBuildPlatform.macOS:
                return BuildTarget.StandaloneOSX;
            default:
                throw new ArgumentOutOfRangeException(nameof(platform));
        }
    }

    public static bool IsModuleInstalled(LauncherBuildPlatform platform)
    {
        BuildTarget target = GetTarget(platform);
        return BuildPipeline.IsBuildTargetSupported(BuildPipeline.GetBuildTargetGroup(target), target);
    }

    public static string GetFolder(LauncherBuildPlatform platform)
    {
        string folder = EditorPrefs.GetString(PrefPrefix + platform + ".Folder", "");
        return string.IsNullOrWhiteSpace(folder) ? DefaultFolder(platform) : folder.Trim();
    }

    public static void SetFolder(LauncherBuildPlatform platform, string folder)
    {
        EditorPrefs.SetString(PrefPrefix + platform + ".Folder", folder ?? "");
    }

    public static string GetFileName(LauncherBuildPlatform platform)
    {
        return EditorPrefs.GetString(PrefPrefix + platform + ".FileName", DefaultFileName);
    }

    public static void SetFileName(LauncherBuildPlatform platform, string fileName)
    {
        EditorPrefs.SetString(PrefPrefix + platform + ".FileName", fileName ?? "");
    }

    private static string DefaultFolder(LauncherBuildPlatform platform)
    {
        return Path.Combine(
            Directory.GetParent(Application.dataPath).FullName,
            "Builds", "Launcher", platform.ToString()
        );
    }

    public static string GetOutputPath(LauncherBuildPlatform platform)
    {
        string fileName = GetFileName(platform);
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return "";
        }

        fileName = fileName.Trim();
        switch (platform)
        {
            case LauncherBuildPlatform.Windows:
                fileName = WithExtension(fileName, ".exe", ".exe");
                break;
            case LauncherBuildPlatform.Linux:
                fileName = WithExtension(fileName, ".x86_64", ".x86_64");
                break;
            case LauncherBuildPlatform.macOS:
                fileName = WithExtension(fileName, ".app", ".app");
                break;
        }
        return Path.Combine(GetFolder(platform), fileName);
    }

    private static string WithExtension(string fileName, string extension, params string[] replaceable)
    {
        string current = Path.GetExtension(fileName);
        if (replaceable.Any(e => string.Equals(e, current, StringComparison.OrdinalIgnoreCase)))
        {
            fileName = fileName.Substring(0, fileName.Length - current.Length);
        }
        return fileName + extension;
    }

    [MenuItem("Build/Launcher/Windows", false, 0)]
    private static void BuildWindowsMenu()
    {
        Build(LauncherBuildPlatform.Windows);
    }

    [MenuItem("Build/Launcher/Linux", false, 1)]
    private static void BuildLinuxMenu()
    {
        Build(LauncherBuildPlatform.Linux);
    }

    [MenuItem("Build/Launcher/macOS", false, 2)]
    private static void BuildMacOSMenu()
    {
        Build(LauncherBuildPlatform.macOS);
    }

    [MenuItem("Build/Launcher/Cancel Running Build", false, 20)]
    private static void CancelMenu()
    {
        Cancel();
    }

    [MenuItem("Build/Launcher/Cancel Running Build", true)]
    private static bool CancelMenuValidate()
    {
        return IsRunning;
    }

    [MenuItem("Build/Launcher/Settings...", false, 25)]
    private static void OpenSettingsMenu()
    {
        LauncherBuildSettingsWindow.Open();
    }

    public static List<string> Validate(LauncherBuildPlatform platform)
    {
        List<string> errors = new List<string>();
        if (!File.Exists(LauncherScenePath))
        {
            errors.Add("Launcher scene not found: " + LauncherScenePath);
        }
        if (!IsModuleInstalled(platform))
        {
            errors.Add(platform + ": build support module is not installed.");
        }
        if (string.IsNullOrWhiteSpace(GetFileName(platform)))
        {
            errors.Add(platform + ": no file name set.");
        }

        string folder = Path.GetFullPath(GetFolder(platform));
        foreach (ClientBuildPlatform clientPlatform in ClientPlatformBuilder.AllPlatforms)
        {
            string clientFolder = ClientPlatformBuilder.GetFolder(clientPlatform);
            if (!string.IsNullOrWhiteSpace(clientFolder) &&
                string.Equals(Path.GetFullPath(clientFolder.Trim()), folder, StringComparison.OrdinalIgnoreCase))
            {
                errors.Add(platform + ": output folder is the same as the " + clientPlatform +
                    " client build folder. Choose a separate folder so the launcher build does not delete the game files.");
            }
        }
        return errors;
    }

    public static void Build(LauncherBuildPlatform platform)
    {
        if (IsRunning || BuildPipeline.isBuildingPlayer)
        {
            EditorUtility.DisplayDialog("Launcher Build", "A build is already running.", "OK");
            return;
        }
        if (ClientPlatformBuilder.IsRunning)
        {
            EditorUtility.DisplayDialog("Launcher Build", "A client build is already running.", "OK");
            return;
        }

        List<string> errors = Validate(platform);
        if (errors.Count > 0)
        {
            EditorUtility.DisplayDialog("Launcher Build", string.Join("\n", errors.ToArray()), "OK");
            LauncherBuildSettingsWindow.Open();
            return;
        }

        if (StashManifestExists())
        {
            RestoreStashedResources();
        }

        SaveProject();

        SessionState.SetInt(RunPlatformKey, (int)platform);
        SessionState.SetInt(RunStepKey, (int)RunStep.Switch);
        SessionState.SetBool(RunCancelKey, false);
        SessionState.SetInt(RunProgressKey, Progress.Start("Launcher Build", "Starting..."));
        SessionState.SetBool(RunActiveKey, true);

        Resume();
    }

    public static void Cancel()
    {
        if (!IsRunning)
        {
            return;
        }
        SessionState.SetBool(RunCancelKey, true);
        Resume();
    }

    private static void Resume()
    {
        if (!IsRunning)
        {
            return;
        }

        int id = SessionState.GetInt(RunProgressKey, -1);
        if (id < 0 || !Progress.Exists(id) || Progress.GetStatus(id) != Progress.Status.Running)
        {
            id = Progress.Start("Launcher Build", "Resuming...");
            SessionState.SetInt(RunProgressKey, id);
        }
        Progress.RegisterCancelCallback(id, OnCancelRequested);

        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }

    private static bool OnCancelRequested()
    {
        if (ticking || reloading)
        {
            return false;
        }
        SessionState.SetBool(RunCancelKey, true);
        return true;
    }

    private static void Tick()
    {
        if (ticking)
        {
            return;
        }
        if (!IsRunning)
        {
            EditorApplication.update -= Tick;
            return;
        }
        if (BuildPipeline.isBuildingPlayer)
        {
            return;
        }

        LauncherBuildPlatform platform = (LauncherBuildPlatform)SessionState.GetInt(RunPlatformKey, -1);
        RunStep step = (RunStep)SessionState.GetInt(RunStepKey, 0);

        if (!Enum.IsDefined(typeof(LauncherBuildPlatform), platform))
        {
            Finish(Progress.Status.Failed, "Launcher build state is invalid. Run the build again.");
            return;
        }
        if (SessionState.GetBool(RunCancelKey, false))
        {
            Finish(Progress.Status.Canceled, "Build canceled.");
            return;
        }

        ticking = true;
        try
        {
            switch (step)
            {
                case RunStep.Switch:
                    Report(platform, step, "Switching platform...");
                    if (SwitchPlatform(platform))
                    {
                        BeginWait();
                        SetStep(RunStep.WaitAfterSwitch);
                    }
                    else
                    {
                        SetStep(RunStep.Build);
                    }
                    break;
                case RunStep.WaitAfterSwitch:
                    if (WaitForBackground(platform, step))
                    {
                        SetStep(RunStep.Build);
                    }
                    break;
                case RunStep.Build:
                    Report(platform, step, "Saving project...");
                    SaveProject();
                    Report(platform, step, "Building player...");
                    BuildPlayerFor(platform);
                    Finish(Progress.Status.Succeeded, "Launcher build finished.\n\n" + GetOutputPath(platform));
                    break;
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            Finish(Progress.Status.Failed, platform + " launcher build failed during " + step + ". Check the Console.");
        }
        finally
        {
            ticking = false;
            EditorUtility.ClearProgressBar();
        }
    }

    private static void SetStep(RunStep step)
    {
        SessionState.SetInt(RunStepKey, (int)step);
    }

    private static void Report(LauncherBuildPlatform platform, RunStep step, string description)
    {
        int id = SessionState.GetInt(RunProgressKey, -1);
        if (id < 0 || !Progress.Exists(id))
        {
            return;
        }
        float fraction = (int)step / (float)Enum.GetValues(typeof(RunStep)).Length;
        Progress.Report(id, fraction, platform + ": " + description);
    }

    private static void BeginWait()
    {
        SessionState.SetFloat(RunWaitStartKey, (float)EditorApplication.timeSinceStartup);
        SessionState.SetFloat(RunIdleSinceKey, -1f);
    }

    private static bool WaitForBackground(LauncherBuildPlatform platform, RunStep step)
    {
        float now = (float)EditorApplication.timeSinceStartup;
        float waitStart = SessionState.GetFloat(RunWaitStartKey, now);
        string busyWith = GetBusyReason();

        if (busyWith != null)
        {
            SessionState.SetFloat(RunIdleSinceKey, -1f);
            Report(platform, step, "Waiting for " + busyWith + "...");
        }
        else
        {
            float idleSince = SessionState.GetFloat(RunIdleSinceKey, -1f);
            if (idleSince < 0f)
            {
                SessionState.SetFloat(RunIdleSinceKey, now);
            }
            else if (now - idleSince >= IdleSeconds)
            {
                return true;
            }
            Report(platform, step, "Waiting for background tasks to settle...");
        }

        if (now - waitStart >= WaitTimeoutSeconds)
        {
            Debug.LogWarning("[LauncherBuild] Gave up waiting for " + (busyWith ?? "background tasks") +
                " after " + WaitTimeoutSeconds + "s. Continuing.");
            return true;
        }
        return false;
    }

    private static string GetBusyReason()
    {
        if (EditorApplication.isCompiling)
        {
            return "script compilation";
        }
        if (EditorApplication.isUpdating)
        {
            return "asset import";
        }
        if (ShaderUtil.anythingCompiling)
        {
            return "shader compilation";
        }
        return null;
    }

    private static void Finish(Progress.Status status, string message)
    {
        int id = SessionState.GetInt(RunProgressKey, -1);

        EditorApplication.update -= Tick;
        SessionState.EraseBool(RunActiveKey);
        SessionState.EraseInt(RunPlatformKey);
        SessionState.EraseInt(RunStepKey);
        SessionState.EraseInt(RunProgressKey);
        SessionState.EraseFloat(RunWaitStartKey);
        SessionState.EraseFloat(RunIdleSinceKey);
        SessionState.EraseBool(RunCancelKey);

        if (id >= 0 && Progress.Exists(id) && Progress.GetStatus(id) == Progress.Status.Running)
        {
            Progress.Finish(id, status);
        }
        EditorUtility.ClearProgressBar();

        if (status == Progress.Status.Failed)
        {
            Debug.LogError("[LauncherBuild] " + message);
        }
        EditorUtility.DisplayDialog("Launcher Build", message, "OK");
    }

    private static bool SwitchPlatform(LauncherBuildPlatform platform)
    {
        BuildTarget target = GetTarget(platform);
        if (EditorUserBuildSettings.activeBuildTarget == target)
        {
            return false;
        }
        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(target), target))
        {
            throw new InvalidOperationException("Failed to switch to " + platform + ".");
        }
        return true;
    }

    private static void BuildPlayerFor(LauncherBuildPlatform platform)
    {
        BuildTarget target = GetTarget(platform);
        string outputPath = GetOutputPath(platform);
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
        DeletePreviousBuild(platform, outputPath);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { LauncherScenePath },
            locationPathName = outputPath,
            target = target,
            targetGroup = BuildPipeline.GetBuildTargetGroup(target),
            options = BuildOptions.CleanBuildCache
        };

        // Build the launcher under its own product name so its PlayerPrefs
        // (including the Screenmanager resolution the launcher window sets)
        // are isolated from the game's shared company/product key. The game's
        // own resolution settings must not be overwritten by the launcher
        // forcing its 1024x768 window. Restored in the finally below.
        string originalProductName = PlayerSettings.productName;
        PlayerSettings.productName = "CP Island Launcher";
        AssetDatabase.SaveAssets();

        bool stashed = false;
        try
        {
            if (ExcludeGameResources)
            {
                stashed = StashGameResources();
            }

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException(platform + " launcher build " + report.summary.result +
                    " with " + report.summary.totalErrors + " error(s).");
            }

            RemoveUnneededPlugins(platform, outputPath);
        }
        finally
        {
            if (stashed)
            {
                RestoreStashedResources();
            }
            PlayerSettings.productName = originalProductName;
            AssetDatabase.SaveAssets();
        }
    }

    /// <summary>
    /// Unity packs every native plugin that targets the build platform, including
    /// ones the launcher never uses (e.g. the ~88 MB OpenImageDenoise path-tracing
    /// denoiser, in both x86_64 and arm64 variants). Delete those from the launcher
    /// output only; project plugin settings are left untouched.
    /// </summary>
    private static void RemoveUnneededPlugins(LauncherBuildPlatform platform, string outputPath)
    {
        string pluginsFolder;
        if (outputPath.EndsWith(".app", StringComparison.OrdinalIgnoreCase))
        {
            pluginsFolder = Path.Combine(outputPath, "Contents", "Plugins");
        }
        else
        {
            string folder = Path.GetDirectoryName(outputPath);
            string name = Path.GetFileNameWithoutExtension(outputPath);
            pluginsFolder = Path.Combine(folder, name + "_Data", "Plugins");
        }
        if (!Directory.Exists(pluginsFolder))
        {
            return;
        }

        List<string> toRemove = new List<string>();
        if (platform != LauncherBuildPlatform.macOS)
        {
            toRemove.Add(Path.Combine(pluginsFolder, "arm64"));
        }
        string x64Folder = Path.Combine(pluginsFolder, "x86_64");
        toRemove.Add(Path.Combine(x64Folder, "OpenImageDenoise.dll"));
        toRemove.Add(Path.Combine(x64Folder, "UnityDenoisingPlugin.dll"));

        foreach (string path in toRemove)
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
                Debug.Log("[LauncherBuild] Removed unneeded plugin folder from launcher output: " + path);
            }
            else if (File.Exists(path))
            {
                File.Delete(path);
                Debug.Log("[LauncherBuild] Removed unneeded plugin from launcher output: " + path);
            }
        }
    }

    private static string StashFolderPath
    {
        get
        {
            return Path.Combine(
                Directory.GetParent(Application.dataPath).FullName,
                "Library", StashFolderName
            );
        }
    }

    private static string StashManifestPath
    {
        get { return Path.Combine(StashFolderPath, StashManifestName); }
    }

    private static bool StashManifestExists()
    {
        return File.Exists(StashManifestPath);
    }

    private static bool IsKeptResourcePath(string assetPath)
    {
        foreach (string prefix in KeepResourcePrefixes)
        {
            if (string.Equals(assetPath, prefix, StringComparison.OrdinalIgnoreCase) ||
                assetPath.StartsWith(prefix + "/", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// The Assets-relative paths (folders or files, without their .meta) that are
    /// moved out of the project while the launcher builds: all of StreamingAssets
    /// and every Resources folder except content the launcher needs (kept prefixes
    /// plus anything the launcher scene depends on, e.g. directly referenced
    /// sprites or the embedded content manifest loaded via Resources.Load).
    /// </summary>
    private static List<string> GetGameResourceUnits()
    {
        List<string> units = new List<string>();

        string streamingAssets = Path.Combine(Application.dataPath, "StreamingAssets");
        if (Directory.Exists(streamingAssets))
        {
            units.Add("Assets/StreamingAssets");
        }

        HashSet<string> keptFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string dependency in AssetDatabase.GetDependencies(LauncherScenePath, true))
        {
            keptFiles.Add(dependency.Replace('\\', '/'));
        }

        List<string> resourcesFolders = new List<string>();
        foreach (string folder in Directory.GetDirectories(Application.dataPath, "Resources", SearchOption.AllDirectories))
        {
            string assetPath = ToAssetPath(folder);
            if (assetPath == null || IsKeptResourcePath(assetPath))
            {
                continue;
            }
            resourcesFolders.Add(assetPath);
        }
        resourcesFolders.Sort((a, b) => a.Length.CompareTo(b.Length));

        foreach (string folder in resourcesFolders)
        {
            // Skip nested Resources folders already covered by a parent unit.
            if (units.Any(u => folder.StartsWith(u + "/", StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }
            CollectStashUnits(folder, keptFiles, units);
        }
        return units;
    }

    private static bool HasKeptDescendant(string assetFolderPath, HashSet<string> keptFiles)
    {
        if (IsKeptResourcePath(assetFolderPath))
        {
            return true;
        }
        string prefix = assetFolderPath + "/";
        return keptFiles.Any(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
    }

    private static void CollectStashUnits(string assetFolderPath, HashSet<string> keptFiles, List<string> units)
    {
        if (!HasKeptDescendant(assetFolderPath, keptFiles))
        {
            units.Add(assetFolderPath);
            return;
        }

        string fullPath = ToFullPath(assetFolderPath);
        foreach (string childFolder in Directory.GetDirectories(fullPath))
        {
            string childAssetPath = ToAssetPath(childFolder);
            if (childAssetPath != null)
            {
                CollectStashUnits(childAssetPath, keptFiles, units);
            }
        }
        foreach (string file in Directory.GetFiles(fullPath))
        {
            string fileAssetPath = ToAssetPath(file);
            if (fileAssetPath == null ||
                fileAssetPath.EndsWith(".meta", StringComparison.OrdinalIgnoreCase) ||
                keptFiles.Contains(fileAssetPath) ||
                IsKeptResourcePath(fileAssetPath))
            {
                continue;
            }
            units.Add(fileAssetPath);
        }
    }

    private static string ToAssetPath(string fullPath)
    {
        string assetsPath = Application.dataPath.Replace('\\', '/');
        string path = fullPath.Replace('\\', '/');
        if (!path.StartsWith(assetsPath + "/", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }
        return "Assets/" + path.Substring(assetsPath.Length + 1);
    }

    private static string ToFullPath(string assetPath)
    {
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        return Path.Combine(projectRoot, assetPath.Replace('/', Path.DirectorySeparatorChar));
    }

    private static void MoveUnit(string sourceFullPath, string destFullPath)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(destFullPath));
        if (Directory.Exists(sourceFullPath))
        {
            Directory.Move(sourceFullPath, destFullPath);
        }
        else if (File.Exists(sourceFullPath))
        {
            File.Move(sourceFullPath, destFullPath);
        }

        string sourceMeta = sourceFullPath + ".meta";
        if (File.Exists(sourceMeta))
        {
            File.Move(sourceMeta, destFullPath + ".meta");
        }
    }

    private static bool StashGameResources()
    {
        List<string> units = GetGameResourceUnits();
        if (units.Count == 0)
        {
            return false;
        }
        if (StashManifestExists())
        {
            RestoreStashedResources();
        }
        if (AssetDatabase.IsValidFolder(StashAssetFolder) ||
            File.Exists(ToFullPath(StashAssetFolder)))
        {
            AssetDatabase.DeleteAsset(StashAssetFolder);
        }
        AssetDatabase.CreateFolder("Assets", "__LauncherStash__");

        Directory.CreateDirectory(StashFolderPath);
        List<string> manifest = new List<string>();
        List<string> destinations = new List<string>();
        for (int i = 0; i < units.Count; i++)
        {
            string dest = Directory.Exists(ToFullPath(units[i]))
                ? StashAssetFolder + "/" + i
                : StashAssetFolder + "/" + i + "_" + Path.GetFileName(units[i]);
            destinations.Add(dest);
            manifest.Add(units[i] + "\t" + dest);
        }
        // Write the manifest first so an interrupted build can still be restored.
        File.WriteAllLines(StashManifestPath, manifest.ToArray());

        List<string> errors = new List<string>();
        for (int i = 0; i < units.Count; i++)
        {
            string error = AssetDatabase.MoveAsset(units[i], destinations[i]);
            if (!string.IsNullOrEmpty(error))
            {
                errors.Add(units[i] + " -> " + destinations[i] + ": " + error);
            }
        }
        AssetDatabase.SaveAssets();

        if (errors.Count > 0)
        {
            RestoreStashedResources();
            throw new InvalidOperationException(
                "Failed to stash game resources for the launcher build:\n" +
                string.Join("\n", errors.ToArray()));
        }

        Debug.Log("[LauncherBuild] Stashed " + units.Count +
            " game resource folder(s) out of the launcher build.");
        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        return true;
    }

    public static void RestoreStashedResources()
    {
        if (!StashManifestExists())
        {
            return;
        }

        string[] lines = File.ReadAllLines(StashManifestPath);
        int restored = 0;
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line))
            {
                continue;
            }

            string[] parts = line.Split('\t');
            string assetPath = parts[0].Trim();
            if (parts.Length > 1)
            {
                string stashedAssetPath = parts[1].Trim();
                if (AssetDatabase.IsValidFolder(stashedAssetPath) ||
                    File.Exists(ToFullPath(stashedAssetPath)))
                {
                    string error = AssetDatabase.MoveAsset(stashedAssetPath, assetPath);
                    if (!string.IsNullOrEmpty(error))
                    {
                        Debug.LogWarning("[LauncherBuild] Could not restore " + assetPath + ": " + error);
                    }
                    else
                    {
                        restored++;
                    }
                }
            }
            else
            {
                // Legacy manifest format: units were moved to Library on disk.
                string stashed = Path.Combine(StashFolderPath, i.ToString());
                if (Directory.Exists(stashed) || File.Exists(stashed))
                {
                    MoveUnit(stashed, ToFullPath(assetPath));
                    restored++;
                }
            }
        }

        if (AssetDatabase.IsValidFolder(StashAssetFolder) ||
            File.Exists(ToFullPath(StashAssetFolder)))
        {
            AssetDatabase.DeleteAsset(StashAssetFolder);
        }

        try
        {
            Directory.Delete(StashFolderPath, true);
        }
        catch (Exception e)
        {
            Debug.LogWarning("[LauncherBuild] Could not delete the resource stash folder: " + e.Message);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("[LauncherBuild] Restored " + restored + " game resource folder(s).");
        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
    }

    private static void DeletePreviousBuild(LauncherBuildPlatform platform, string outputPath)
    {
        string folder = Path.GetDirectoryName(outputPath);
        string name = Path.GetFileNameWithoutExtension(outputPath);
        List<string> paths = new List<string> { outputPath };
        switch (platform)
        {
            case LauncherBuildPlatform.Windows:
                paths.Add(Path.Combine(folder, name + "_Data"));
                paths.Add(Path.Combine(folder, name + "_BurstDebugInformation_DoNotShip"));
                paths.Add(Path.Combine(folder, name + "_BackUpThisFolder_ButDontShipItWithYourGame"));
                paths.Add(Path.Combine(folder, "MonoBleedingEdge"));
                paths.Add(Path.Combine(folder, "D3D12"));
                paths.Add(Path.Combine(folder, "UnityPlayer.dll"));
                paths.Add(Path.Combine(folder, "UnityCrashHandler64.exe"));
                paths.Add(Path.Combine(folder, "GameAssembly.dll"));
                paths.Add(Path.Combine(folder, "baselib.dll"));
                break;
            case LauncherBuildPlatform.Linux:
                paths.Add(Path.Combine(folder, name + "_Data"));
                paths.Add(Path.Combine(folder, name + "_BurstDebugInformation_DoNotShip"));
                paths.Add(Path.Combine(folder, name + "_BackUpThisFolder_ButDontShipItWithYourGame"));
                paths.Add(Path.Combine(folder, "UnityPlayer.so"));
                paths.Add(Path.Combine(folder, "GameAssembly.so"));
                break;
            case LauncherBuildPlatform.macOS:
                paths.Add(Path.Combine(folder, name + "_BurstDebugInformation_DoNotShip"));
                paths.Add(Path.Combine(folder, name + "_BackUpThisFolder_ButDontShipItWithYourGame"));
                break;
        }
        foreach (string path in paths)
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
            }
            else if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    private static void SaveProject()
    {
        for (int i = 0; i < EditorSceneManager.sceneCount; i++)
        {
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.GetSceneAt(i);
            if (scene.isDirty && !string.IsNullOrEmpty(scene.path))
            {
                EditorSceneManager.SaveScene(scene);
            }
        }
        AssetDatabase.SaveAssets();
    }
}

public sealed class LauncherBuildSettingsWindow : EditorWindow
{
    private Vector2 scroll;

    public static void Open()
    {
        LauncherBuildSettingsWindow window = GetWindow<LauncherBuildSettingsWindow>("Launcher Build");
        window.minSize = new Vector2(460f, 320f);
        window.Show();
    }

    private void OnInspectorUpdate()
    {
        if (LauncherBuilder.IsRunning)
        {
            Repaint();
        }
    }

    private void OnGUI()
    {
        EditorGUILayout.HelpBox("Builds only the launcher scene (Assets/Launcher/Scenes/Main.unity). " +
            "The game scenes in Build Settings are not included; the launcher downloads the game at runtime.",
            MessageType.None);

        EditorGUI.BeginChangeCheck();
        bool excludeResources = EditorGUILayout.Toggle("Exclude Game Resources", LauncherBuilder.ExcludeGameResources);
        if (EditorGUI.EndChangeCheck())
        {
            LauncherBuilder.ExcludeGameResources = excludeResources;
        }
        if (LauncherBuilder.ExcludeGameResources)
        {
            EditorGUILayout.LabelField("All Resources folders and StreamingAssets are moved out of the " +
                "project during the build and restored afterwards, except Assets/Generated/Resources, " +
                "Assets/Game/Resources/Configuration, Assets/TextMesh Pro/Resources, anything under " +
                "Assets/Launcher, and any asset the launcher scene depends on.",
                EditorStyles.wordWrappedMiniLabel);
        }
        EditorGUILayout.HelpBox("Active platform: " + EditorUserBuildSettings.activeBuildTarget, MessageType.None);
        DrawRunStatus();

        scroll = EditorGUILayout.BeginScrollView(scroll);
        foreach (LauncherBuildPlatform platform in LauncherBuilder.AllPlatforms)
        {
            DrawPlatform(platform);
            EditorGUILayout.Space();
        }
        EditorGUILayout.EndScrollView();

        DrawBuildButtons();
    }

    private void DrawRunStatus()
    {
        if (!LauncherBuilder.IsRunning)
        {
            return;
        }

        using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
        {
            EditorGUILayout.LabelField(LauncherBuilder.RunStatus, EditorStyles.wordWrappedLabel);
            if (GUILayout.Button("Cancel", GUILayout.Width(70f)))
            {
                LauncherBuilder.Cancel();
            }
        }
    }

    private void DrawPlatform(LauncherBuildPlatform platform)
    {
        EditorGUILayout.LabelField(platform.ToString(), EditorStyles.boldLabel);
        using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
        {
            if (!LauncherBuilder.IsModuleInstalled(platform))
            {
                EditorGUILayout.HelpBox(platform + " build support is not installed for this Unity version.", MessageType.Warning);
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUI.BeginChangeCheck();
                string folder = EditorGUILayout.TextField("Output Folder", LauncherBuilder.GetFolder(platform));
                if (EditorGUI.EndChangeCheck())
                {
                    LauncherBuilder.SetFolder(platform, folder);
                }

                if (GUILayout.Button("Browse", GUILayout.Width(70f)))
                {
                    string current = LauncherBuilder.GetFolder(platform);
                    string picked = EditorUtility.OpenFolderPanel(platform + " Output Folder", Directory.Exists(current) ? current : "", "");
                    if (!string.IsNullOrEmpty(picked))
                    {
                        LauncherBuilder.SetFolder(platform, picked);
                        GUI.FocusControl(null);
                    }
                    GUIUtility.ExitGUI();
                }
            }

            EditorGUI.BeginChangeCheck();
            string fileName = EditorGUILayout.TextField("File Name", LauncherBuilder.GetFileName(platform));
            if (EditorGUI.EndChangeCheck())
            {
                LauncherBuilder.SetFileName(platform, fileName);
            }

            string outputPath = LauncherBuilder.GetOutputPath(platform);
            EditorGUILayout.LabelField("Output", string.IsNullOrEmpty(outputPath) ? "-" : outputPath, EditorStyles.miniLabel);
        }
    }

    private void DrawBuildButtons()
    {
        using (new EditorGUI.DisabledScope(LauncherBuilder.IsRunning || BuildPipeline.isBuildingPlayer))
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                foreach (LauncherBuildPlatform platform in LauncherBuilder.AllPlatforms)
                {
                    if (GUILayout.Button("Build " + platform, GUILayout.Height(28f)))
                    {
                        Queue(platform);
                    }
                }
            }
        }
    }

    private static void Queue(LauncherBuildPlatform platform)
    {
        EditorApplication.delayCall += () => LauncherBuilder.Build(platform);
    }
}
