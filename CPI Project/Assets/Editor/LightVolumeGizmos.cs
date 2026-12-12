using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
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
    static readonly Dictionary<Light, List<string>> chainCache = new Dictionary<Light, List<string>>();
    static readonly List<Light> headerLights = new List<Light>();

    static Material opaqueMaterial;
    static Mesh cubeMesh;
    static Mesh sphereMesh;
    static Mesh coneMesh;
    static Mesh shadedConeMesh;
    const int ConeSegments = 32;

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
        EditorApplication.hierarchyChanged -= chainCache.Clear;
        EditorApplication.hierarchyChanged += chainCache.Clear;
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
        if (coneMesh != null)
            Object.DestroyImmediate(coneMesh);
        if (shadedConeMesh != null)
            Object.DestroyImmediate(shadedConeMesh);
    }

    static bool Supported(Light light)
    {
        return light != null && (light.type == LightType.Rectangle || light.type == LightType.Disc || light.type == LightType.Point || light.type == LightType.Spot);
    }

    static string GetId(Light light)
    {
        if (!idCache.TryGetValue(light, out string id))
        {
            PrefabStage stage = PrefabStageUtility.GetPrefabStage(light.gameObject);
            if (stage != null && stage.prefabContentsRoot != null)
            {
                id = PrefabKey(stage.assetPath, stage.prefabContentsRoot.transform, light.transform);
                idCache[light] = id;
                return id;
            }

            GlobalObjectId gid = GlobalObjectId.GetGlobalObjectIdSlow(light);
            if (gid.identifierType != 0 && (gid.targetObjectId != 0 || gid.targetPrefabId != 0))
                id = gid.ToString();
            else
                id = GetPathId(light);
            idCache[light] = id;
        }
        return id;
    }

    static string PrefabKey(string assetPath, Transform root, Transform target)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        Transform tr = target;
        while (tr != null && tr != root)
        {
            sb.Insert(0, "/" + tr.name + "#" + tr.GetSiblingIndex());
            tr = tr.parent;
        }
        return ("Prefab:" + AssetDatabase.AssetPathToGUID(assetPath) + ":" + sb).Replace('|', '_');
    }

    static List<string> GetKeys(Light light)
    {
        if (chainCache.TryGetValue(light, out List<string> keys))
            return keys;

        keys = new List<string>();
        List<string> inherited = new List<string>();
        GameObject current = light.gameObject;
        while (current != null)
        {
            GameObject instanceRoot = PrefabUtility.GetNearestPrefabInstanceRoot(current);
            if (instanceRoot == null)
                break;
            string assetPath = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(instanceRoot);
            if (!string.IsNullOrEmpty(assetPath))
                inherited.Add(PrefabKey(assetPath, instanceRoot.transform, light.transform));
            current = instanceRoot.transform.parent != null ? instanceRoot.transform.parent.gameObject : null;
        }

        keys.Add(GetId(light));
        for (int i = inherited.Count - 1; i >= 0; i--)
            if (!keys.Contains(inherited[i]))
                keys.Add(inherited[i]);

        chainCache[light] = keys;
        return keys;
    }

    static string GetPathId(Light light)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        Transform tr = light.transform;
        while (tr != null)
        {
            sb.Insert(0, "/" + tr.name + "#" + tr.GetSiblingIndex());
            tr = tr.parent;
        }
        string scene = light.gameObject.scene.path;
        if (string.IsNullOrEmpty(scene))
            scene = light.gameObject.scene.name;
        return ("Path:" + scene + ":" + sb).Replace('|', '_');
    }

    static Mode GetMode(Light light)
    {
        if (modes.Count > 0)
            foreach (string key in GetKeys(light))
                if (modes.TryGetValue(key, out Mode m))
                    return m;
        return DefaultMode;
    }

    static void SetMode(Light light, Mode mode)
    {
        modes[GetId(light)] = mode;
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
        if (colors.Count > 0)
            foreach (string key in GetKeys(light))
                if (colors.TryGetValue(key, out Color c))
                    return c;
        return light.color;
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

            case LightType.Spot:
            {
                DrawCone(t, light.range, light.spotAngle, mode, baseColor, selected);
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

    static void DrawCone(Transform t, float range, float angle, Mode mode, Color baseColor, bool selected)
    {
        float radius = range * Mathf.Tan(Mathf.Clamp(angle, 1f, 179f) * 0.5f * Mathf.Deg2Rad);
        Matrix4x4 matrix = Matrix4x4.TRS(t.position, t.rotation, Vector3.one);
        Vector3 scale = new Vector3(radius, radius, range);
        Gizmos.matrix = matrix;

        if (mode == Mode.Solid)
        {
            Gizmos.color = FillColor(baseColor, selected);
            Gizmos.DrawMesh(GetConeMesh(), Vector3.zero, Quaternion.identity, scale);
        }
        else if (mode == Mode.Opaque)
        {
            if (shadedConeMesh == null)
            {
                shadedConeMesh = Object.Instantiate(GetConeMesh());
                shadedConeMesh.hideFlags = HideFlags.HideAndDontSave;
                Shade(shadedConeMesh);
            }
            DrawOpaque(shadedConeMesh, matrix * Matrix4x4.Scale(scale), baseColor);
            Gizmos.color = Color.clear;
            Gizmos.DrawMesh(GetConeMesh(), Vector3.zero, Quaternion.identity, scale);
        }

        Gizmos.color = WireColor(baseColor, selected);
        Vector3 prev = new Vector3(radius, 0f, range);
        for (int i = 1; i <= ConeSegments; i++)
        {
            float a = i * Mathf.PI * 2f / ConeSegments;
            Vector3 next = new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, range);
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
        Gizmos.DrawLine(Vector3.zero, new Vector3(radius, 0f, range));
        Gizmos.DrawLine(Vector3.zero, new Vector3(-radius, 0f, range));
        Gizmos.DrawLine(Vector3.zero, new Vector3(0f, radius, range));
        Gizmos.DrawLine(Vector3.zero, new Vector3(0f, -radius, range));
    }

    static Mesh GetConeMesh()
    {
        if (coneMesh != null)
            return coneMesh;

        List<Vector3> vertices = new List<Vector3>();
        List<Vector3> normals = new List<Vector3>();
        List<int> triangles = new List<int>();

        for (int i = 0; i < ConeSegments; i++)
        {
            float a0 = i * Mathf.PI * 2f / ConeSegments;
            float a1 = (i + 1) * Mathf.PI * 2f / ConeSegments;
            float am = (a0 + a1) * 0.5f;
            Vector3 p0 = new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 1f);
            Vector3 p1 = new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 1f);

            int b = vertices.Count;
            vertices.Add(Vector3.zero);
            vertices.Add(p1);
            vertices.Add(p0);
            normals.Add(new Vector3(Mathf.Cos(am), Mathf.Sin(am), -1f).normalized);
            normals.Add(new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), -1f).normalized);
            normals.Add(new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), -1f).normalized);
            triangles.Add(b);
            triangles.Add(b + 1);
            triangles.Add(b + 2);

            b = vertices.Count;
            vertices.Add(new Vector3(0f, 0f, 1f));
            vertices.Add(p0);
            vertices.Add(p1);
            normals.Add(Vector3.forward);
            normals.Add(Vector3.forward);
            normals.Add(Vector3.forward);
            triangles.Add(b);
            triangles.Add(b + 1);
            triangles.Add(b + 2);
        }

        coneMesh = new Mesh { name = "LightVolumeCone", hideFlags = HideFlags.HideAndDontSave };
        coneMesh.SetVertices(vertices);
        coneMesh.SetNormals(normals);
        coneMesh.SetTriangles(triangles, 0);
        coneMesh.RecalculateBounds();
        return coneMesh;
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
            Shade(cache);
        }
        return cache;
    }

    static void Shade(Mesh mesh)
    {
        Vector3[] normals = mesh.normals;
        Color[] shade = new Color[normals.Length];
        Vector3 dir = new Vector3(0.4f, 0.8f, -0.45f).normalized;
        for (int i = 0; i < normals.Length; i++)
        {
            float l = 0.45f + 0.55f * Mathf.Clamp01(Vector3.Dot(normals[i], dir));
            shade[i] = new Color(l, l, l, 1f);
        }
        mesh.colors = shade;
    }

    static void DrawOpaque(Mesh mesh, Matrix4x4 matrix, Color color)
    {
        Material mat = OpaqueMaterial;
        mat.SetColor("_Color", new Color(color.r, color.g, color.b, 1f));
        mat.SetPass(0);
        Graphics.DrawMeshNow(mesh, matrix);
    }
}
