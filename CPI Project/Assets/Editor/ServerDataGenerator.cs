using ClubPenguin;
using ClubPenguin.Core.StaticGameData;
using ClubPenguin.Collectibles;
using ClubPenguin.IslandTargets;
using ClubPenguin.ScheduledWorldObjects;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Assemblies;

public static class ServerDataGenerator
{
    private const string OutputDirectory = "Assets/Generated/Export/ServerData/";
    private const string LanWorldObjectsPath = "Assets/Game/Resources/Lan/world-objects.json";
    private const string GhostBattleScenePath = "Assets/Game/World/Scenes/Town.unity";
    private const string PartyCalendarFileName = "party-calendar.json";
    private const string AnnualEventsScenePath = "Assets/Game/Core/Scenes/Boot.unity";
    private static readonly string[] ReserializeAssetPaths =
    {
        "Assets/Game/Resources/Definitions/ScheduledEventDates",
        "Assets/Game/World/Resources/Definitions/Scene"
    };

    [MenuItem("Project/Server Data/Generate JSONs")]
    private static void GenerateFromMenu()
    {
        Generate(OutputDirectory);
    }

    private static void Generate(string selectedOutputDirectory)
    {
        if (string.IsNullOrWhiteSpace(selectedOutputDirectory))
        {
            EditorUtility.DisplayDialog("Server Data JSON", "Choose an output directory.", "OK");
            return;
        }

        string absoluteOutputDirectory = GetAbsolutePath(selectedOutputDirectory);
        if (Directory.Exists(absoluteOutputDirectory))
        {
            Directory.Delete(absoluteOutputDirectory, true);
        }
        Directory.CreateDirectory(absoluteOutputDirectory);
        List<StaticGameDataDefinitionConfig> configs = GetExportableConfigs();
        List<string> results = new List<string>();
        try
        {
            ForceReserializeServerDataAssets();

            for (int i = 0; i < configs.Count; i++)
            {
                StaticGameDataDefinitionConfig config = configs[i];
                EditorUtility.DisplayProgressBar("Generating Server Data JSON", config.ExportPath, (float)i / configs.Count);
                Type definitionType = GetDefinitionType(config);
                if (definitionType == null)
                {
                    Debug.LogWarning("Skipped " + config.name + ": definition type could not be resolved.");
                    continue;
                }

                List<StaticGameDataDefinition> definitions = GetDefinitions(config.DefinitionPath, definitionType);
                string json = SerializeDefinitions(definitions);
                string outputPath = Path.Combine(absoluteOutputDirectory, config.ExportPath.Replace('/', Path.DirectorySeparatorChar) + ".json");
                string outputParentDirectory = Path.GetDirectoryName(outputPath);
                if (!Directory.Exists(outputParentDirectory))
                {
                    Directory.CreateDirectory(outputParentDirectory);
                }
                File.WriteAllText(outputPath, json);
                results.Add(config.ExportPath + ".json (" + definitions.Count + ")");
            }

            EditorUtility.DisplayProgressBar("Generating Server Data JSON", "pickupables", 1f);
            SceneCollectibleExport collectibleExport = GetSceneCollectibleExport();
            WriteJsonFile(absoluteOutputDirectory, "pickupables", collectibleExport.Pickupables);
            WriteJsonFile(absoluteOutputDirectory, "pickupablegroups", collectibleExport.PickupableGroups);
            results.Add("pickupables.json (" + collectibleExport.PickupableCount + ")");
            results.Add("pickupablegroups.json (" + collectibleExport.GroupCount + ")");

            EditorUtility.DisplayProgressBar("Generating Server Data JSON", "world objects", 1f);
            JObject worldObjects = GetWorldObjectsExport();
            File.WriteAllText(GetAbsolutePath(LanWorldObjectsPath), worldObjects.ToString(Formatting.Indented));
            WriteJsonFile(absoluteOutputDirectory, "world-objects", worldObjects);
            results.Add("Lan/world-objects.json");
            results.Add("world-objects.json");

            EditorUtility.DisplayProgressBar("Generating Server Data JSON", "party calendar", 1f);
            JArray partyCalendar = GetPartyCalendarExport();
            File.WriteAllText(Path.Combine(absoluteOutputDirectory, PartyCalendarFileName), partyCalendar.ToString(Formatting.Indented) + Environment.NewLine);
            results.Add(PartyCalendarFileName + " (" + partyCalendar.Count + ")");
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorUtility.DisplayDialog("Server Data JSON", "Generation failed. See the Console for details.", "OK");
            return;
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        if (IsProjectPath(absoluteOutputDirectory))
        {
            AssetDatabase.Refresh();
        }
        EditorUtility.DisplayDialog("Server Data JSON", "Generated " + results.Count + " JSON files in:\n" + absoluteOutputDirectory, "OK");
    }

    private static void ForceReserializeServerDataAssets()
    {
        string[] assetPaths = AssetDatabase.FindAssets("", ReserializeAssetPaths)
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(path => !AssetDatabase.IsValidFolder(path))
            .ToArray();

        if (assetPaths.Length == 0)
        {
            return;
        }

        AssetDatabase.ForceReserializeAssets(assetPaths, ForceReserializeAssetsOptions.ReserializeAssets);
        AssetDatabase.SaveAssets();
    }

    private static void WriteJsonFile(string absoluteOutputDirectory, string exportPath, JObject json)
    {
        string outputPath = Path.Combine(absoluteOutputDirectory, "Assets", "Generated", "Export", exportPath + ".json");
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
        File.WriteAllText(outputPath, json.ToString(Formatting.None));
    }

    private static SceneCollectibleExport GetSceneCollectibleExport()
    {
        JObject pickupables = new JObject();
        JObject pickupableGroups = new JObject();
        JsonSerializer serializer = JsonSerializer.CreateDefault();
        List<string> scenePaths = AssetDatabase.FindAssets("t:Scene")
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(IsEditableProjectScene)
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToList();
        int pickupableCount = 0;
        int groupCount = 0;

        foreach (string scenePath in scenePaths)
        {
            Scene scene = default(Scene);
            bool closeScene = false;
            try
            {
                scene = SceneManager.GetSceneByPath(scenePath);
                if (!scene.IsValid() || !scene.isLoaded)
                {
                    scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
                    closeScene = true;
                }

                JObject scenePickupables = new JObject();
                Dictionary<string, JArray> sceneGroups = new Dictionary<string, JArray>(StringComparer.Ordinal);
                foreach (GameObject rootObject in scene.GetRootGameObjects())
                {
                    foreach (Collectible collectible in rootObject.GetComponentsInChildren<Collectible>(true))
                    {
                        JObject record;
                        try
                        {
                            record = SerializeCollectible(collectible, serializer);
                        }
                        catch (Exception exception)
                        {
                            Debug.LogWarning("Skipped collectible " + collectible.gameObject.GetPath() + " in " + scenePath + ": " + exception.Message);
                            continue;
                        }
                        string path = (string)record["path"];
                        scenePickupables[path] = record;
                        pickupableCount++;

                        string groupPath = GetValueGroupPath(collectible.transform);
                        if (!string.IsNullOrEmpty(groupPath))
                        {
                            if (!sceneGroups.TryGetValue(groupPath, out JArray group))
                            {
                                group = new JArray();
                                sceneGroups.Add(groupPath, group);
                            }
                            group.Add(record);
                        }
                    }
                }

                if (scenePickupables.Count > 0)
                {
                    pickupables[Path.GetFileNameWithoutExtension(scenePath)] = scenePickupables;
                }
                if (sceneGroups.Count > 0)
                {
                    JArray groups = new JArray();
                    foreach (KeyValuePair<string, JArray> sceneGroup in sceneGroups.OrderBy(pair => pair.Key, StringComparer.Ordinal))
                    {
                        groups.Add(new JObject
                        {
                            ["group"] = sceneGroup.Value,
                            ["path"] = sceneGroup.Key
                        });
                    }
                    pickupableGroups[Path.GetFileNameWithoutExtension(scenePath)] = groups;
                    groupCount += groups.Count;
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Skipped scene " + scenePath + ": " + exception.Message);
            }
            finally
            {
                if (closeScene)
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
            }
        }

        return new SceneCollectibleExport(pickupables, pickupableGroups, pickupableCount, groupCount);
    }

    private static JObject GetWorldObjectsExport()
    {
        string sourcePath = GetAbsolutePath(LanWorldObjectsPath);
        JObject worldObjects = JObject.Parse(File.ReadAllText(sourcePath));
        JObject islandTargets = worldObjects["islandTargets"] as JObject;
        if (islandTargets == null)
        {
            throw new InvalidDataException("The LAN world-objects file does not contain islandTargets.");
        }

        Scene scene = SceneManager.GetSceneByPath(GhostBattleScenePath);
        bool closeScene = false;
        if (!scene.IsValid() || !scene.isLoaded)
        {
            scene = EditorSceneManager.OpenScene(GhostBattleScenePath, OpenSceneMode.Additive);
            closeScene = true;
        }

        try
        {
            IslandTargetsPlayground[] playgrounds = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<IslandTargetsPlayground>(true))
                .Where(playground => playground.gameObject.name == "TargetsPlayground")
                .ToArray();
            if (playgrounds.Length > 1)
            {
                throw new InvalidDataException("Expected at most one Halloween Ghost Battle TargetsPlayground in " + GhostBattleScenePath + ", found " + playgrounds.Length + ".");
            }

            if (playgrounds.Length == 1)
            {
                islandTargets["Town"] = new JArray(SerializeIslandTargetsPlayground(playgrounds[0]));
            }
        }
        finally
        {
            if (closeScene)
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        return worldObjects;
    }

    private static JArray GetPartyCalendarExport()
    {
        AnnualEventsController3000.EventInfo[] events = FindAnnualEvents();
        SortedDictionary<int, JObject> entries = new SortedDictionary<int, JObject>();
        HashSet<string> names = new HashSet<string>(StringComparer.Ordinal);
        foreach (AnnualEventsController3000.EventInfo info in events)
        {
            if (info == null)
            {
                continue;
            }
            string label = (info.eventID ?? "") + "|" + (info.eventName ?? "");
            if (!int.TryParse(info.eventID, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int id) || id <= 0)
            {
                Debug.LogWarning("Party calendar: skipped " + label + ": the event ID is not a positive whole number.");
                continue;
            }
            string name = (info.eventName ?? "").Trim().ToLowerInvariant();
            if (name.Length == 0 || !name.All(c => (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9')))
            {
                Debug.LogWarning("Party calendar: skipped " + label + ": the event name must be letters and digits only.");
                continue;
            }
            if (!TryFormatMonthDay(info.startMonth, info.startDay, out string start) || !TryFormatMonthDay(info.endMonth, info.endDay, out string end))
            {
                Debug.LogWarning("Party calendar: skipped " + label + ": the start or end date is not a real month and day.");
                continue;
            }
            if (entries.ContainsKey(id) || !names.Add(name))
            {
                Debug.LogWarning("Party calendar: skipped " + label + ": another event already uses this ID or name.");
                continue;
            }

            JObject entry = new JObject
            {
                ["id"] = id,
                ["name"] = name,
                ["start"] = start,
                ["end"] = end,
                ["calendar"] = !info.excludeFromDateSystem
            };
            if (info.sideEvent)
            {
                entry["kind"] = "side";
            }
            entries.Add(id, entry);
        }

        return new JArray(entries.Values);
    }

    private static bool TryFormatMonthDay(int month, int day, out string monthDay)
    {
        monthDay = null;
        if (month < 1 || month > 12 || day < 1 || day > DateTime.DaysInMonth(2024, month))
        {
            return false;
        }
        monthDay = month.ToString("00", System.Globalization.CultureInfo.InvariantCulture) + "-" + day.ToString("00", System.Globalization.CultureInfo.InvariantCulture);
        return true;
    }

    private static AnnualEventsController3000.EventInfo[] FindAnnualEvents()
    {
        if (File.Exists(GetAbsolutePath(AnnualEventsScenePath)))
        {
            AnnualEventsController3000.EventInfo[] bootEvents = GetSceneAnnualEvents(AnnualEventsScenePath);
            if (bootEvents != null)
            {
                return bootEvents;
            }
            Debug.LogWarning("Party calendar: no AnnualEventsController3000 with events in " + AnnualEventsScenePath + ", searching the project instead.");
        }

        string scriptPath = AssetDatabase.FindAssets("AnnualEventsController3000 t:MonoScript")
            .Select(AssetDatabase.GUIDToAssetPath)
            .FirstOrDefault(path => Path.GetFileNameWithoutExtension(path) == nameof(AnnualEventsController3000));
        if (string.IsNullOrEmpty(scriptPath))
        {
            throw new InvalidDataException("Could not find the AnnualEventsController3000 script.");
        }
        string scriptReference = "guid: " + AssetDatabase.AssetPathToGUID(scriptPath);

        List<string> checkedPaths = new List<string>();
        foreach (string pattern in new[] { "*.prefab", "*.unity" })
        {
            foreach (string file in Directory.EnumerateFiles(Application.dataPath, pattern, SearchOption.AllDirectories).OrderBy(file => file, StringComparer.Ordinal))
            {
                if (!File.ReadAllText(file).Contains(scriptReference))
                {
                    continue;
                }
                string assetPath = "Assets" + file.Substring(Application.dataPath.Length).Replace('\\', '/');
                checkedPaths.Add(assetPath);
                AnnualEventsController3000.EventInfo[] events = pattern == "*.prefab" ? GetPrefabAnnualEvents(assetPath) : GetSceneAnnualEvents(assetPath);
                if (events != null)
                {
                    return events;
                }
            }
        }

        throw new InvalidDataException("No AnnualEventsController3000 with events was found in any prefab or scene" + (checkedPaths.Count > 0 ? " (checked " + string.Join(", ", checkedPaths) + ")" : "") + ".");
    }

    private static AnnualEventsController3000.EventInfo[] GetPrefabAnnualEvents(string assetPath)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        AnnualEventsController3000 controller = prefab != null ? prefab.GetComponentInChildren<AnnualEventsController3000>(true) : null;
        return controller != null && controller.events != null && controller.events.Length > 0 ? controller.events.ToArray() : null;
    }

    private static AnnualEventsController3000.EventInfo[] GetSceneAnnualEvents(string assetPath)
    {
        Scene scene = SceneManager.GetSceneByPath(assetPath);
        bool closeScene = false;
        if (!scene.IsValid() || !scene.isLoaded)
        {
            scene = EditorSceneManager.OpenScene(assetPath, OpenSceneMode.Additive);
            closeScene = true;
        }
        try
        {
            AnnualEventsController3000 controller = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<AnnualEventsController3000>(true))
                .FirstOrDefault(c => c.events != null && c.events.Length > 0);
            return controller != null ? controller.events.ToArray() : null;
        }
        finally
        {
            if (closeScene)
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }
    }

    private static JObject SerializeIslandTargetsPlayground(IslandTargetsPlayground playground)
    {
        IslandTargetPlaygroundController controller = playground.GetComponent<IslandTargetPlaygroundController>();
        IslandTargetRewardZone rewardZone = playground.GetComponentInChildren<IslandTargetRewardZone>(true);
        if (controller == null)
        {
            throw new InvalidDataException("Missing IslandTargetPlaygroundController on " + playground.gameObject.GetPath() + ".");
        }
        if (rewardZone == null)
        {
            throw new InvalidDataException("Missing IslandTargetRewardZone under " + playground.gameObject.GetPath() + ".");
        }

        SphereCollider rewardsCollider = GetSphereCollider(rewardZone.gameObject);
        if (rewardsCollider == null)
        {
            throw new InvalidDataException("Missing SphereCollider on the reward zone at " + rewardZone.gameObject.GetPath() + ".");
        }

        JArray supersets = new JArray();
        foreach (IslandTargetsSuperset superset in playground.GetComponentsInChildren<IslandTargetsSuperset>(true)
            .Where(superset => superset.transform.parent == playground.transform))
        {
            supersets.Add(SerializeIslandTargetsSuperset(superset));
        }

        if (supersets.Count == 0)
        {
            throw new InvalidDataException("No target supersets found under " + playground.gameObject.GetPath() + ".");
        }

        string behaviour;
        switch (playground.Behaviour)
        {
            case SelectionBehaviour.Random:
                behaviour = "random";
                break;
            case SelectionBehaviour.Ordered:
                behaviour = "ordered";
                break;
            case SelectionBehaviour.NonRepeatingRandom:
                behaviour = "nonRepeatingRandom";
                break;
            default:
                throw new InvalidDataException("Unsupported island target selection behaviour: " + playground.Behaviour + ".");
        }

        Vector3 rewardsCenter = rewardsCollider.transform.TransformPoint(rewardsCollider.center);
        return new JObject
        {
            ["path"] = playground.transform.GetPath(),
            ["position"] = SerializeVector3(playground.transform.position),
            ["everyXMinutes"] = playground.EveryXMinutesAfterTheHour,
            ["behaviour"] = behaviour,
            ["rewardsVolume"] = new JObject
            {
                ["center"] = SerializeVector3(rewardsCenter),
                ["radius"] = GetWorldSphereRadius(rewardsCollider)
            },
            ["roundDelaySeconds"] = controller.delayBetweenRounds,
            ["supersets"] = supersets
        };
    }

    private static JObject SerializeIslandTargetsSuperset(IslandTargetsSuperset superset)
    {
        JArray phases = new JArray();
        foreach (IslandTargetGroup phase in superset.GetComponentsInChildren<IslandTargetGroup>(true)
            .Where(phase => phase.transform.parent == superset.transform))
        {
            phases.Add(SerializeIslandTargetPhase(phase));
        }

        JObject serializedSuperset = new JObject
        {
            ["path"] = superset.transform.GetPath(),
            ["position"] = SerializeVector3(superset.transform.position),
            ["totalReward"] = superset.TotalRewards == null ? JValue.CreateNull() : JToken.FromObject(superset.TotalRewards.ToReward()),
            ["minPerPlayerReward"] = superset.MinPerPlayerRewards == null ? JValue.CreateNull() : JToken.FromObject(superset.MinPerPlayerRewards.ToReward()),
            ["phases"] = phases
        };
        if (phases.Count == 0)
        {
            throw new InvalidDataException("No target phases found under " + superset.gameObject.GetPath() + ".");
        }
        return serializedSuperset;
    }

    private static JObject SerializeIslandTargetPhase(IslandTargetGroup phase)
    {
        JArray targets = new JArray();
        foreach (IslandTargetConfiguration target in phase.GetComponentsInChildren<IslandTargetConfiguration>(true))
        {
            targets.Add(SerializeIslandTarget(target));
        }
        if (targets.Count == 0)
        {
            throw new InvalidDataException("No configured targets found under " + phase.gameObject.GetPath() + ".");
        }

        return new JObject
        {
            ["path"] = phase.transform.GetPath(),
            ["position"] = SerializeVector3(phase.transform.position),
            ["sessionSeconds"] = phase.SessionTimeInSeconds,
            ["targets"] = targets
        };
    }

    private static JObject SerializeIslandTarget(IslandTargetConfiguration target)
    {
        IslandTarget islandTarget = target.GetComponent<IslandTarget>();
        if (islandTarget == null || islandTarget.HitBoxObject == null)
        {
            throw new InvalidDataException("Missing IslandTarget hit box on " + target.gameObject.GetPath() + ".");
        }

        SphereCollider hitCollider = GetSphereCollider(islandTarget.HitBoxObject);
        if (hitCollider == null)
        {
            throw new InvalidDataException("Missing SphereCollider on hit box for " + target.gameObject.GetPath() + ".");
        }

        Vector3 hitCenter = hitCollider.transform.TransformPoint(hitCollider.center);
        return new JObject
        {
            ["path"] = target.transform.GetPath(),
            ["position"] = SerializeVector3(target.transform.position),
            ["minHits"] = target.MinHitCount,
            ["populationMultiplier"] = target.PopulationHitCountMultiplier,
            ["hitSphere"] = new JObject
            {
                ["center"] = SerializeVector3(hitCenter),
                ["radius"] = GetWorldSphereRadius(hitCollider),
                ["rawRadius"] = hitCollider.radius
            }
        };
    }

    private static SphereCollider GetSphereCollider(GameObject gameObject)
    {
        SphereCollider collider = gameObject.GetComponent<SphereCollider>();
        return collider != null ? collider : gameObject.GetComponentInChildren<SphereCollider>(true);
    }

    private static float GetWorldSphereRadius(SphereCollider collider)
    {
        Vector3 scale = collider.transform.lossyScale;
        return collider.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
    }

    private static bool IsEditableProjectScene(string scenePath)
    {
        if (!scenePath.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase) || !AssetDatabase.IsOpenForEdit(scenePath))
        {
            return false;
        }
        return true;
    }

    private static JObject SerializeCollectible(Collectible collectible, JsonSerializer serializer)
    {
        Bounds bounds = GetCollectibleBounds(collectible.gameObject);
        return new JObject
        {
            ["maxBounds"] = SerializeVector3(bounds.max),
            ["minBounds"] = SerializeVector3(bounds.min),
            ["path"] = GetCollectiblePath(collectible),
            ["reward"] = collectible.RewardDef == null ? JValue.CreateNull() : JToken.FromObject(collectible.RewardDef.ToReward(), serializer),
            ["tag"] = collectible.gameObject.tag,
            ["type"] = 0
        };
    }

    private static string GetCollectiblePath(Collectible collectible)
    {
        GameObject interactionObj = null;
        SceneryCollectible scenery = collectible as SceneryCollectible;
        if (scenery != null)
        {
            interactionObj = scenery.InteractionObj;
        }
        RewardCollectible reward = collectible as RewardCollectible;
        if (reward != null)
        {
            interactionObj = reward.InteractionObj;
        }
        return interactionObj != null ? interactionObj.GetPath() : collectible.gameObject.GetPath();
    }

    private static JObject SerializeVector3(Vector3 value)
    {
        return new JObject
        {
            ["x"] = value.x,
            ["y"] = value.y,
            ["z"] = value.z
        };
    }

    private static Bounds GetCollectibleBounds(GameObject collectible)
    {
        Collider collider = collectible.GetComponentInChildren<Collider>();
        if (collider != null)
        {
            return collider.bounds;
        }
        Renderer renderer = collectible.GetComponentInChildren<Renderer>();
        if (renderer != null)
        {
            return renderer.bounds;
        }
        return new Bounds(collectible.transform.position, Vector3.zero);
    }

    private static string GetValueGroupPath(Transform collectibleTransform)
    {
        Transform current = collectibleTransform.parent;
        while (current != null)
        {
            if (current.name == "Value Groups Container" && current.parent != null)
            {
                return GetImmediateChildPath(current, collectibleTransform);
            }
            current = current.parent;
        }
        return string.Empty;
    }

    private static string GetImmediateChildPath(Transform groupContainer, Transform collectibleTransform)
    {
        Transform current = collectibleTransform;
        while (current.parent != groupContainer && current.parent != null)
        {
            current = current.parent;
        }
        return current.GetPath();
    }

    private sealed class SceneCollectibleExport
    {
        public readonly JObject Pickupables;
        public readonly JObject PickupableGroups;
        public readonly int PickupableCount;
        public readonly int GroupCount;

        public SceneCollectibleExport(JObject pickupables, JObject pickupableGroups, int pickupableCount, int groupCount)
        {
            Pickupables = pickupables;
            PickupableGroups = pickupableGroups;
            PickupableCount = pickupableCount;
            GroupCount = groupCount;
        }
    }

    private static List<StaticGameDataDefinitionConfig> GetExportableConfigs()
    {
        return AssetDatabase.FindAssets("t:StaticGameDataDefinitionConfig")
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(AssetDatabase.LoadAssetAtPath<StaticGameDataDefinitionConfig>)
            .Where(config => config != null && config.IsExportable && !string.IsNullOrEmpty(config.DefinitionPath) && !string.IsNullOrEmpty(config.ExportPath))
            .OrderBy(config => config.ExportPath, StringComparer.Ordinal)
            .ToList();
    }

    private static Type GetDefinitionType(StaticGameDataDefinitionConfig config)
    {
        string typeName = config.name.EndsWith("Config", StringComparison.Ordinal) ? config.name.Substring(0, config.name.Length - "Config".Length) : config.name;
        return CurrentAssemblies.GetLoadedAssemblies()
            .SelectMany(GetTypes)
            .FirstOrDefault(type => type.Name == typeName && typeof(StaticGameDataDefinition).IsAssignableFrom(type));
    }

    private static IEnumerable<Type> GetTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            return exception.Types.Where(type => type != null);
        }
    }

    private static List<StaticGameDataDefinition> GetDefinitions(string definitionPath, Type definitionType)
    {
        if (!AssetDatabase.IsValidFolder(definitionPath))
        {
            Debug.LogWarning("Definition path does not exist: " + definitionPath);
            return new List<StaticGameDataDefinition>();
        }

        FieldInfo idField = StaticGameDataDefinitionIdAttribute.GetAttributedField(definitionType);
        return AssetDatabase.FindAssets("", new[] { definitionPath })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(path => AssetDatabase.LoadAssetAtPath(path, definitionType) as StaticGameDataDefinition)
            .Where(definition => definition != null && definitionType.IsAssignableFrom(definition.GetType()))
            .OrderBy(definition => GetSortValue(definition, idField), StringComparer.Ordinal)
            .ThenBy(definition => AssetDatabase.GetAssetPath(definition), StringComparer.Ordinal)
            .ToList();
    }

    private static string GetSortValue(StaticGameDataDefinition definition, FieldInfo idField)
    {
        if (idField == null)
        {
            return AssetDatabase.GetAssetPath(definition);
        }
        object value = idField.GetValue(definition);
        if (value is IFormattable)
        {
            return ((IFormattable)value).ToString(null, System.Globalization.CultureInfo.InvariantCulture).PadLeft(20, '0');
        }
        return value == null ? string.Empty : value.ToString();
    }

    private static string SerializeDefinitions(IEnumerable<StaticGameDataDefinition> definitions)
    {
        JsonSerializer serializer = new JsonSerializer
        {
            NullValueHandling = NullValueHandling.Include,
            Formatting = Formatting.None,
            ContractResolver = new FieldOnlyContractResolver()
        };
        serializer.Converters.Add(new StaticDefinitionReferenceConverter());
        JArray output = new JArray();
        foreach (StaticGameDataDefinition definition in definitions)
        {
            output.Add(SerializeDefinition(definition, serializer));
        }
        return output.ToString(Formatting.None);
    }

    private static JObject SerializeDefinition(StaticGameDataDefinition definition, JsonSerializer serializer)
    {
        JObject output = new JObject();
        foreach (FieldInfo field in GetSerializableFields(definition.GetType()).OrderBy(GetJsonPropertyName, StringComparer.Ordinal))
        {
            string propertyName = GetJsonPropertyName(field);
            object value = field.GetValue(definition);
            output[propertyName] = value == null ? JValue.CreateNull() : SerializeFieldValue(definition, field, value, serializer);
        }
        return output;
    }

    private static JToken SerializeFieldValue(StaticGameDataDefinition definition, FieldInfo field, object value, JsonSerializer serializer)
    {
        if (definition.GetType().Name == "GlobalChatPhrasesDefinition" && field.Name == "ChatPhraseDefinitions")
        {
            JArray phrases = new JArray();
            foreach (StaticGameDataDefinition phrase in (System.Collections.IEnumerable)value)
            {
                phrases.Add(phrase == null ? JValue.CreateNull() : SerializeDefinition(phrase, serializer));
            }
            return phrases;
        }
        return JToken.FromObject(value, serializer);
    }

    private static IEnumerable<FieldInfo> GetSerializableFields(Type type)
    {
        for (Type currentType = type; currentType != null && currentType != typeof(ScriptableObject); currentType = currentType.BaseType)
        {
            foreach (FieldInfo field in currentType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            {
                if (!field.IsStatic && (field.IsPublic || field.GetCustomAttributes(typeof(JsonPropertyAttribute), true).Length > 0))
                {
                    yield return field;
                }
            }
        }
    }

    private static string GetJsonPropertyName(FieldInfo field)
    {
        JsonPropertyAttribute property = field.GetCustomAttributes(typeof(JsonPropertyAttribute), true).OfType<JsonPropertyAttribute>().FirstOrDefault();
        return property != null && !string.IsNullOrEmpty(property.PropertyName) ? property.PropertyName : field.Name;
    }

    private static string GetAbsolutePath(string path)
    {
        return Path.GetFullPath(Path.IsPathRooted(path) ? path : Path.Combine(Directory.GetParent(Application.dataPath).FullName, path));
    }

    private static bool IsProjectPath(string path)
    {
        string projectPath = AppendDirectorySeparator(Directory.GetParent(Application.dataPath).FullName);
        return AppendDirectorySeparator(path).StartsWith(projectPath, StringComparison.OrdinalIgnoreCase);
    }

    private static string AppendDirectorySeparator(string path)
    {
        return path.EndsWith(Path.DirectorySeparatorChar.ToString()) ? path : path + Path.DirectorySeparatorChar;
    }

    private class FieldOnlyContractResolver : Newtonsoft.Json.Serialization.DefaultContractResolver
    {
        protected override IList<Newtonsoft.Json.Serialization.JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
        {
            return base.CreateProperties(type, MemberSerialization.Fields)
                .Where(IsSerializableField)
                .OrderBy(property => property.PropertyName, StringComparer.Ordinal)
                .ToList();
        }

        private static bool IsSerializableField(Newtonsoft.Json.Serialization.JsonProperty property)
        {
            FieldInfo field = property.DeclaringType.GetField(property.UnderlyingName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            return field != null && (field.IsPublic || field.GetCustomAttributes(typeof(JsonPropertyAttribute), true).Length > 0);
        }
    }

    private class StaticDefinitionReferenceConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return typeof(StaticGameDataDefinition).IsAssignableFrom(objectType);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }
            FieldInfo idField = StaticGameDataDefinitionIdAttribute.GetAttributedField(value.GetType());
            if (idField == null)
            {
                writer.WriteNull();
                return;
            }
            serializer.Serialize(writer, idField.GetValue(value));
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            throw new NotSupportedException();
        }

        public override bool CanRead
        {
            get { return false; }
        }
    }
}
