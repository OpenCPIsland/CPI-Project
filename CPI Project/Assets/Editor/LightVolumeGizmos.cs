using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

[InitializeOnLoad]
public static class LightVolumeGizmos
{
    enum Mode { Hidden, Wire, Solid, Opaque }

    const string HiddenKey = "LightVolumeGizmos.Hidden";
    const string SolidKey = "LightVolumeGizmos.Solid";
    const string ModesKey = "LightVolumeGizmos.Modes";
    const string ColorsKey = "LightVolumeGizmos.Colors";
    const Mode DefaultMode = Mode.Hidden;

    static readonly string[] modeLabels = { "Hidden", "Wire", "Solid", "Opaque" };
    static readonly Dictionary<string, Mode> modes = new Dictionary<string, Mode>();
    static readonly Dictionary<string, Color> colors = new Dictionary<string, Color>();
    static readonly Dictionary<Light, string> idCache = new Dictionary<Light, string>();
    static readonly List<Light> headerLights = new List<Light>();

    static Material opaqueMaterial;
    static Mesh cubeMesh;
    static Mesh sphereMesh;

    static LightVolumeGizmos()
    {
        string savedModes = EditorPrefs.GetString(ModesKey, string.Empty);
        if (!string.IsNullOrEmpty(savedModes))
            foreach (string entry in savedModes.Split('|'))
            {
                int split = entry.LastIndexOf('=');
                if (split <= 0)
                    continue;
                if (int.TryParse(entry.Substring(split + 1), out int m) && System.Enum.IsDefined(typeof(Mode), m))
                    modes[entry.Substring(0, split)] = (Mode)m;
            }

        string saved = EditorPrefs.GetString(HiddenKey, string.Empty);
        if (!string.IsNullOrEmpty(saved))
        {
            foreach (string id in saved.Split('|'))
                if (!string.IsNullOrEmpty(id) && !modes.ContainsKey(id))
                    modes[id] = Mode.Hidden;
            SaveModes();
        }
        EditorPrefs.DeleteKey(HiddenKey);
        EditorPrefs.DeleteKey(SolidKey);

        string savedColors = EditorPrefs.GetString(ColorsKey, string.Empty);
        if (!string.IsNullOrEmpty(savedColors))
            foreach (string entry in savedColors.Split('|'))
            {
                int split = entry.LastIndexOf('=');
                if (split <= 0)
                    continue;
                if (ColorUtility.TryParseHtmlString("#" + entry.Substring(split + 1), out Color c))
                    colors[entry.Substring(0, split)] = c;
            }

        Editor.finishedDefaultHeaderGUI -= OnHeaderGUI;
        Editor.finishedDefaultHeaderGUI += OnHeaderGUI;
        EditorApplication.hierarchyChanged -= idCache.Clear;
        EditorApplication.hierarchyChanged += idCache.Clear;
        AssemblyReloadEvents.beforeAssemblyReload -= Cleanup;
        AssemblyReloadEvents.beforeAssemblyReload += Cleanup;
    }

    static void Cleanup()
    {
        if (opaqueMaterial != null)
            Object.DestroyImmediate(opaqueMaterial);
        if (cubeMesh != null)
            Object.DestroyImmediate(cubeMesh);
        if (sphereMesh != null)
            Object.DestroyImmediate(sphereMesh);
    }

    static bool Supported(Light light)
    {
        return light != null && (light.type == LightType.Rectangle || light.type == LightType.Disc || light.type == LightType.Point);
    }

    static string GetId(Light light)
    {
        if (!idCache.TryGetValue(light, out string id))
        {
            id = GlobalObjectId.GetGlobalObjectIdSlow(light).ToString();
            idCache[light] = id;
        }
        return id;
    }

    static Mode GetMode(Light light)
    {
        return modes.Count > 0 && modes.TryGetValue(GetId(light), out Mode m) ? m : DefaultMode;
    }

    static void SetMode(Light light, Mode mode)
    {
        string id = GetId(light);
        if (mode == DefaultMode)
            modes.Remove(id);
        else
            modes[id] = mode;
    }

    static void SaveModes()
    {
        List<string> entries = new List<string>();
        foreach (KeyValuePair<string, Mode> pair in modes)
            entries.Add(pair.Key + "=" + (int)pair.Value);
        EditorPrefs.SetString(ModesKey, string.Join("|", entries));
        SceneView.RepaintAll();
    }

    static Color GetColor(Light light)
    {
        return colors.Count > 0 && colors.TryGetValue(GetId(light), out Color c) ? c : light.color;
    }

    static bool HasCustomColor(Light light)
    {
        return colors.ContainsKey(GetId(light));
    }

    static void SaveColors()
    {
        List<string> entries = new List<string>();
        foreach (KeyValuePair<string, Color> pair in colors)
            entries.Add(pair.Key + "=" + ColorUtility.ToHtmlStringRGB(pair.Value));
        EditorPrefs.SetString(ColorsKey, string.Join("|", entries));
        SceneView.RepaintAll();
    }

    static void OnHeaderGUI(Editor editor)
    {
        headerLights.Clear();

        foreach (Object target in editor.targets)
        {
            GameObject go = target as GameObject;
            if (go == null)
                continue;

            foreach (Light light in go.GetComponents<Light>())
                if (Supported(light))
                    headerLights.Add(light);
        }

        if (headerLights.Count == 0)
            return;

        Mode firstMode = GetMode(headerLights[0]);
        bool mixedMode = false;
        foreach (Light light in headerLights)
            if (GetMode(light) != firstMode)
            {
                mixedMode = true;
                break;
            }

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Light Volume", GUILayout.Width(EditorGUIUtility.labelWidth - 4f));

        int selected = mixedMode ? -1 : (int)firstMode;
        int newSelected = GUILayout.Toolbar(selected, modeLabels, EditorStyles.miniButton);
        if (newSelected != selected && newSelected >= 0)
        {
            foreach (Light light in headerLights)
                SetMode(light, (Mode)newSelected);
            SaveModes();
        }

        EditorGUILayout.EndHorizontal();

        Color first = GetColor(headerLights[0]);
        bool mixed = false;
        bool anyCustom = false;
        foreach (Light light in headerLights)
        {
            if (GetColor(light) != first)
                mixed = true;
            if (HasCustomColor(light))
                anyCustom = true;
        }

        using (new EditorGUI.DisabledScope(!mixedMode && firstMode == Mode.Hidden))
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUI.showMixedValue = mixed;
            EditorGUI.BeginChangeCheck();
            Color newColor = EditorGUILayout.ColorField(new GUIContent("Gizmo Color"), first, true, false, false);
            if (EditorGUI.EndChangeCheck())
            {
                newColor.a = 1f;
                foreach (Light light in headerLights)
                    colors[GetId(light)] = newColor;
                SaveColors();
            }
            EditorGUI.showMixedValue = false;

            using (new EditorGUI.DisabledScope(!anyCustom))
            {
                if (GUILayout.Button("Use Light Color", EditorStyles.miniButton, GUILayout.Width(100f)))
                {
                    foreach (Light light in headerLights)
                        colors.Remove(GetId(light));
                    SaveColors();
                }
            }

            EditorGUILayout.EndHorizontal();
        }
    }

    [DrawGizmo(GizmoType.Selected | GizmoType.NonSelected | GizmoType.InSelectionHierarchy | GizmoType.Pickable)]
    static void DrawLightVolume(Light light, GizmoType gizmoType)
    {
        if (!Supported(light) || !light.enabled)
            return;

        Mode mode = GetMode(light);
        if (mode == Mode.Hidden)
            return;

        bool selected = (gizmoType & (GizmoType.Selected | GizmoType.InSelectionHierarchy)) != 0;
        Color baseColor = GetColor(light);

        Matrix4x4 oldMatrix = Gizmos.matrix;
        Color oldColor = Gizmos.color;
        Transform t = light.transform;

        switch (light.type)
        {
            case LightType.Rectangle:
            {
                Vector2 size = light.areaSize;
                DrawBox(t, new Vector3(size.x, size.y, light.range), mode, baseColor, selected);
                break;
            }

            case LightType.Disc:
            {
                float d = light.areaSize.x * 2f;
                DrawBox(t, new Vector3(d, d, light.range), mode, baseColor, selected);
                break;
            }

            case LightType.Point:
            {
                DrawSphere(t, light.range, mode, baseColor, selected);
                break;
            }
        }

        Gizmos.matrix = oldMatrix;
        Gizmos.color = oldColor;
    }

    static Color WireColor(Color c, bool selected)
    {
        return new Color(c.r, c.g, c.b, selected ? 1f : 0.6f);
    }

    static Color FillColor(Color c, bool selected)
    {
        return new Color(c.r, c.g, c.b, selected ? 0.15f : 0.06f);
    }

    static void DrawBox(Transform t, Vector3 size, Mode mode, Color baseColor, bool selected)
    {
        Matrix4x4 matrix = Matrix4x4.TRS(t.position, t.rotation, Vector3.one);
        Vector3 center = new Vector3(0f, 0f, size.z * 0.5f);
        Gizmos.matrix = matrix;

        if (mode == Mode.Solid)
        {
            Gizmos.color = FillColor(baseColor, selected);
            Gizmos.DrawCube(center, size);
        }
        else if (mode == Mode.Opaque)
        {
            DrawOpaque(GetShadedMesh(ref cubeMesh, "Cube.fbx"), matrix * Matrix4x4.TRS(center, Quaternion.identity, size), baseColor);
            Gizmos.color = Color.clear;
            Gizmos.DrawCube(center, size);
        }

        Gizmos.color = WireColor(baseColor, selected);
        Gizmos.DrawWireCube(center, size);
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(size.x, size.y, 0f));
    }

    static void DrawSphere(Transform t, float radius, Mode mode, Color baseColor, bool selected)
    {
        Matrix4x4 matrix = Matrix4x4.TRS(t.position, Quaternion.identity, Vector3.one);
        Gizmos.matrix = matrix;

        if (mode == Mode.Solid)
        {
            Gizmos.color = FillColor(baseColor, selected);
            Gizmos.DrawSphere(Vector3.zero, radius);
        }
        else if (mode == Mode.Opaque)
        {
            DrawOpaque(GetShadedMesh(ref sphereMesh, "New-Sphere.fbx"), matrix * Matrix4x4.Scale(Vector3.one * radius * 2f), baseColor);
            Gizmos.color = Color.clear;
            Gizmos.DrawSphere(Vector3.zero, radius);
        }

        Gizmos.color = WireColor(baseColor, selected);
        Gizmos.DrawWireSphere(Vector3.zero, radius);
    }

    static Material OpaqueMaterial
    {
        get
        {
            if (opaqueMaterial == null)
            {
                opaqueMaterial = new Material(Shader.Find("Hidden/Internal-Colored")) { hideFlags = HideFlags.HideAndDontSave };
                opaqueMaterial.SetInt("_SrcBlend", (int)BlendMode.One);
                opaqueMaterial.SetInt("_DstBlend", (int)BlendMode.Zero);
                opaqueMaterial.SetInt("_Cull", (int)CullMode.Back);
                opaqueMaterial.SetInt("_ZWrite", 1);
                opaqueMaterial.SetInt("_ZTest", (int)CompareFunction.LessEqual);
            }
            return opaqueMaterial;
        }
    }

    static Mesh GetShadedMesh(ref Mesh cache, string builtinName)
    {
        if (cache == null)
        {
            cache = Object.Instantiate(Resources.GetBuiltinResource<Mesh>(builtinName));
            cache.hideFlags = HideFlags.HideAndDontSave;

            Vector3[] normals = cache.normals;
            Color[] shade = new Color[normals.Length];
            Vector3 dir = new Vector3(0.4f, 0.8f, -0.45f).normalized;
            for (int i = 0; i < normals.Length; i++)
            {
                float l = 0.45f + 0.55f * Mathf.Clamp01(Vector3.Dot(normals[i], dir));
                shade[i] = new Color(l, l, l, 1f);
            }
            cache.colors = shade;
        }
        return cache;
    }

    static void DrawOpaque(Mesh mesh, Matrix4x4 matrix, Color color)
    {
        Material mat = OpaqueMaterial;
        mat.SetColor("_Color", new Color(color.r, color.g, color.b, 1f));
        mat.SetPass(0);
        Graphics.DrawMeshNow(mesh, matrix);
    }
}
