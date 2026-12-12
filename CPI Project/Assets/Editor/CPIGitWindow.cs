using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEditor.SceneManagement;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace CPI.EditorTools.Git
{
    internal readonly struct GitResult
    {
        public readonly int Code;
        public readonly string Out;
        public readonly string Err;
        public readonly byte[] Bytes;

        public GitResult(int code, string output, string error, byte[] bytes)
        {
            Code = code;
            Out = output ?? "";
            Err = error ?? "";
            Bytes = bytes;
        }

        public bool Ok => Code == 0;
        public string Message => string.IsNullOrWhiteSpace(Err) ? (Out ?? "") : Err;
        public static GitResult Success(string output = "") => new GitResult(0, output, "", null);
        public static GitResult Fail(string message, int code = 1) => new GitResult(code, "", message, null);
    }

    internal static class GitCli
    {
        public static GitResult Run(string dir, string args, byte[] stdin = null)
        {
            var psi = new ProcessStartInfo("git", "--no-optional-locks -c core.quotepath=off -c color.ui=never " + args)
            {
                WorkingDirectory = dir,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = true,
                CreateNoWindow = true,
                StandardErrorEncoding = Encoding.UTF8
            };
            psi.EnvironmentVariables["GIT_TERMINAL_PROMPT"] = "0";
            psi.EnvironmentVariables["GIT_LITERAL_PATHSPECS"] = "1";
            try
            {
                using var p = new Process { StartInfo = psi };
                p.Start();
                var ms = new MemoryStream();
                var outTask = Task.Run(() => p.StandardOutput.BaseStream.CopyTo(ms));
                var errTask = p.StandardError.ReadToEndAsync();
                try
                {
                    if (stdin != null && stdin.Length > 0) p.StandardInput.BaseStream.Write(stdin, 0, stdin.Length);
                    p.StandardInput.Close();
                }
                catch (IOException)
                {
                }
                outTask.Wait();
                p.WaitForExit();
                var bytes = ms.ToArray();
                return new GitResult(p.ExitCode, Encoding.UTF8.GetString(bytes), errTask.Result, bytes);
            }
            catch (Exception e)
            {
                return new GitResult(-1, "", e.Message, null);
            }
        }

        public static string Q(string s) => "\"" + s.Replace("\"", "\\\"") + "\"";
        public static byte[] Nul(IEnumerable<string> paths) => Encoding.UTF8.GetBytes(string.Join("\0", paths) + "\0");
    }

    internal static class RecycleBin
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct SHFILEOPSTRUCT
        {
            public IntPtr hwnd;
            public uint wFunc;
            [MarshalAs(UnmanagedType.LPWStr)] public string pFrom;
            [MarshalAs(UnmanagedType.LPWStr)] public string pTo;
            public ushort fFlags;
            [MarshalAs(UnmanagedType.Bool)] public bool fAnyOperationsAborted;
            public IntPtr hNameMappings;
            [MarshalAs(UnmanagedType.LPWStr)] public string lpszProgressTitle;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        static extern int SHFileOperation(ref SHFILEOPSTRUCT op);

        public static void Send(List<string> paths)
        {
            if (paths == null || paths.Count == 0) return;
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                try
                {
                    var op = new SHFILEOPSTRUCT
                    {
                        wFunc = 3,
                        pFrom = string.Join("\0", paths.Select(p => p.Replace('/', '\\'))) + "\0",
                        fFlags = 0x40 | 0x10 | 0x04 | 0x400
                    };
                    if (SHFileOperation(ref op) == 0) return;
                }
                catch
                {
                }
            }
            foreach (var p in paths)
                if (File.Exists(p))
                    File.Delete(p);
        }
    }

    internal static class ImageDecoder
    {
        public static Texture2D Decode(byte[] data, string path)
        {
            if (data == null || data.Length == 0) return null;
            Texture2D tex = null;
            var ext = Path.GetExtension(path ?? "").ToLowerInvariant();
            try
            {
                if (IsPng(data) || IsJpg(data))
                {
                    tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    if (!tex.LoadImage(data, false))
                    {
                        Object.DestroyImmediate(tex);
                        tex = null;
                    }
                }
                else if (ext == ".tga") tex = Tga(data);
                else if (ext == ".bmp") tex = Bmp(data);
            }
            catch
            {
                if (tex) Object.DestroyImmediate(tex);
                tex = null;
            }
            if (tex)
            {
                tex.hideFlags = HideFlags.HideAndDontSave;
                tex.filterMode = FilterMode.Bilinear;
                tex.wrapMode = TextureWrapMode.Clamp;
            }
            return tex;
        }

        static bool IsPng(byte[] b) => b.Length > 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47;
        static bool IsJpg(byte[] b) => b.Length > 3 && b[0] == 0xFF && b[1] == 0xD8;

        static Texture2D Tga(byte[] b)
        {
            if (b.Length < 18) return null;
            int idLen = b[0], cmType = b[1], type = b[2];
            int w = b[12] | (b[13] << 8), h = b[14] | (b[15] << 8), bpp = b[16], desc = b[17];
            if (cmType != 0 || w == 0 || h == 0) return null;
            bool rle = type == 10 || type == 11;
            int baseType = rle ? type - 8 : type;
            if (baseType != 2 && baseType != 3) return null;
            int bytesPP = bpp / 8;
            if (bytesPP < 1 || bytesPP > 4) return null;
            int pos = 18 + idLen;
            int total = w * h, n = 0;
            var px = new Color32[total];

            Color32 ReadPx()
            {
                Color32 c;
                switch (bytesPP)
                {
                    case 1:
                        c = new Color32(b[pos], b[pos], b[pos], 255);
                        break;
                    case 2:
                    {
                        int v = b[pos] | (b[pos + 1] << 8);
                        c = new Color32((byte)(((v >> 10) & 31) * 255 / 31), (byte)(((v >> 5) & 31) * 255 / 31), (byte)((v & 31) * 255 / 31), 255);
                        break;
                    }
                    case 3:
                        c = new Color32(b[pos + 2], b[pos + 1], b[pos], 255);
                        break;
                    default:
                        c = new Color32(b[pos + 2], b[pos + 1], b[pos], b[pos + 3]);
                        break;
                }
                pos += bytesPP;
                return c;
            }

            if (!rle)
            {
                while (n < total) px[n++] = ReadPx();
            }
            else
            {
                while (n < total)
                {
                    int hdr = b[pos++];
                    int cnt = (hdr & 0x7f) + 1;
                    if ((hdr & 0x80) != 0)
                    {
                        var c = ReadPx();
                        for (int k = 0; k < cnt && n < total; k++) px[n++] = c;
                    }
                    else
                    {
                        for (int k = 0; k < cnt && n < total; k++) px[n++] = ReadPx();
                    }
                }
            }

            bool top = (desc & 0x20) != 0, right = (desc & 0x10) != 0;
            if (top || right)
            {
                var o = new Color32[total];
                for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int sy = top ? h - 1 - y : y;
                    int sx = right ? w - 1 - x : x;
                    o[y * w + x] = px[sy * w + sx];
                }
                px = o;
            }

            if (bytesPP == 4 && (desc & 0x0f) == 0)
                for (int i = 0; i < total; i++)
                    px[i].a = 255;

            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(px);
            t.Apply();
            return t;
        }

        static Texture2D Bmp(byte[] b)
        {
            if (b.Length < 54 || b[0] != 'B' || b[1] != 'M') return null;
            int off = BitConverter.ToInt32(b, 10);
            int w = BitConverter.ToInt32(b, 18);
            int h = BitConverter.ToInt32(b, 22);
            int bpp = BitConverter.ToInt16(b, 28);
            int comp = BitConverter.ToInt32(b, 30);
            if ((bpp != 24 && bpp != 32) || (comp != 0 && comp != 3) || w <= 0 || h == 0) return null;
            bool topDown = h < 0;
            h = Math.Abs(h);
            int bytesPP = bpp / 8;
            int stride = (w * bytesPP + 3) & ~3;
            var px = new Color32[w * h];
            bool anyAlpha = false;
            for (int y = 0; y < h; y++)
            {
                int row = off + (topDown ? (h - 1 - y) : y) * stride;
                for (int x = 0; x < w; x++)
                {
                    int i = row + x * bytesPP;
                    byte a = bpp == 32 ? b[i + 3] : (byte)255;
                    if (a != 0) anyAlpha = true;
                    px[y * w + x] = new Color32(b[i + 2], b[i + 1], b[i], a);
                }
            }
            if (!anyAlpha)
                for (int i = 0; i < px.Length; i++)
                    px[i].a = 255;
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(px);
            t.Apply();
            return t;
        }

        public static Texture2D Difference(Texture2D a, Texture2D b)
        {
            int w = Math.Max(a.width, b.width), h = Math.Max(a.height, b.height);
            var pa = a.GetPixels32();
            var pb = b.GetPixels32();
            var o = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                int yt = h - 1 - y;
                for (int x = 0; x < w; x++)
                {
                    var ca = Sample(pa, a.width, a.height, x, yt);
                    var cb = Sample(pb, b.width, b.height, x, yt);
                    o[y * w + x] = new Color32(
                        (byte)Math.Abs(ca.r * ca.a / 255 - cb.r * cb.a / 255),
                        (byte)Math.Abs(ca.g * ca.a / 255 - cb.g * cb.a / 255),
                        (byte)Math.Abs(ca.b * ca.a / 255 - cb.b * cb.a / 255),
                        255);
                }
            }
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            t.SetPixels32(o);
            t.Apply();
            return t;
        }

        static Color32 Sample(Color32[] p, int w, int h, int x, int yTop)
        {
            if (x >= w || yTop >= h) return new Color32(0, 0, 0, 0);
            return p[(h - 1 - yTop) * w + x];
        }
    }

    internal enum ChangeKind
    {
        Modified,
        New,
        Deleted,
        Renamed,
        Conflicted
    }

    internal class FileChange
    {
        public string Path;
        public string OldPath;
        public ChangeKind Kind;
        public bool Untracked;
        public string OldRev;
        public string NewRev;
    }

    internal class CommitInfo
    {
        public string Hash;
        public string Short;
        public string[] Parents;
        public string Author;
        public string Email;
        public long Time;
        public string Summary;
        public string[] Tags;
    }

    internal class CommitDetail
    {
        public string Hash;
        public string Body;
        public int Adds;
        public int Dels;
    }

    internal class BranchInfo
    {
        public string Name;
        public string Ref;
        public string Upstream;
        public bool Remote;
        public bool Head;
        public long Time;
    }

    internal class Snapshot
    {
        public string Oid;
        public string Head;
        public string Upstream;
        public string UpstreamRemote;
        public string UpstreamBranch;
        public string Remote;
        public string BaseRev;
        public string State;
        public string StashRef;
        public string StashHash;
        public string Error;
        public string MergeMsg;
        public bool Detached;
        public bool Unborn;
        public int Ahead;
        public int Behind;
        public DateTime? LastFetch;
        public List<FileChange> Changes = new List<FileChange>();
        public List<string> Remotes = new List<string>();
        public HashSet<string> Unpushed = new HashSet<string>();
        public int Conflicts => Changes.Count(c => c.Kind == ChangeKind.Conflicted);
    }

    internal enum LineKind
    {
        Context,
        Add,
        Del,
        Hunk,
        Meta
    }

    internal struct DiffLine
    {
        public LineKind Kind;
        public int Old;
        public int New;
        public string Text;
    }

    internal static class DiffParser
    {
        static readonly Regex HunkRx = new Regex(@"^@@+ -(\d+)(?:,\d+)? \+(\d+)(?:,\d+)? @@+", RegexOptions.Compiled);

        public static List<DiffLine> Parse(string raw, out bool binary, out int maxLen, out int maxNum)
        {
            var list = new List<DiffLine>();
            binary = false;
            maxLen = 0;
            maxNum = 0;
            int o = 0, n = 0;
            bool inHunk = false;
            var lines = raw.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                var l = lines[i];
                if (l.Length > 0 && l[l.Length - 1] == '\r') l = l.Substring(0, l.Length - 1);
                if (l.StartsWith("diff --git") || l.StartsWith("diff --cc"))
                {
                    inHunk = false;
                    continue;
                }
                if (l.StartsWith("@@"))
                {
                    var m = HunkRx.Match(l);
                    if (m.Success)
                    {
                        o = int.Parse(m.Groups[1].Value);
                        n = int.Parse(m.Groups[2].Value);
                        inHunk = true;
                        list.Add(new DiffLine { Kind = LineKind.Hunk, Text = l });
                        maxLen = Math.Max(maxLen, l.Length);
                        continue;
                    }
                }
                if (!inHunk)
                {
                    if (l.StartsWith("Binary files ") || l.StartsWith("GIT binary patch")) binary = true;
                    continue;
                }
                if (l.Length == 0 && i == lines.Length - 1) continue;
                char c = l.Length > 0 ? l[0] : ' ';
                var text = l.Length > 0 ? l.Substring(1).Replace("\t", "    ") : "";
                maxLen = Math.Max(maxLen, text.Length);
                switch (c)
                {
                    case '+':
                        list.Add(new DiffLine { Kind = LineKind.Add, New = n++, Text = text });
                        break;
                    case '-':
                        list.Add(new DiffLine { Kind = LineKind.Del, Old = o++, Text = text });
                        break;
                    case '\\':
                        list.Add(new DiffLine { Kind = LineKind.Meta, Text = l });
                        break;
                    default:
                        list.Add(new DiffLine { Kind = LineKind.Context, Old = o++, New = n++, Text = text });
                        break;
                }
            }
            maxNum = Math.Max(o, n);
            return list;
        }

        public static List<Vector2Int> BuildSplit(List<DiffLine> lines)
        {
            var rows = new List<Vector2Int>();
            int i = 0;
            while (i < lines.Count)
            {
                var k = lines[i].Kind;
                if (k == LineKind.Del || k == LineKind.Add)
                {
                    var dels = new List<int>();
                    var adds = new List<int>();
                    while (i < lines.Count && lines[i].Kind == LineKind.Del) dels.Add(i++);
                    while (i < lines.Count && lines[i].Kind == LineKind.Add) adds.Add(i++);
                    int m = Math.Max(dels.Count, adds.Count);
                    for (int j = 0; j < m; j++) rows.Add(new Vector2Int(j < dels.Count ? dels[j] : -1, j < adds.Count ? adds[j] : -1));
                }
                else
                {
                    rows.Add(new Vector2Int(i, i));
                    i++;
                }
            }
            return rows;
        }
    }

    internal static class UnityAssetDumper
    {
        static readonly HashSet<string> Exts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".prefab", ".unity", ".asset", ".mat", ".anim", ".controller", ".overrideController", ".physicMaterial", ".physicsMaterial2D",
            ".mask", ".playable", ".lighting", ".preset", ".spriteatlas", ".spriteatlasv2", ".guiskin", ".fontsettings", ".mixer",
            ".renderTexture", ".cubemap", ".flare", ".brush", ".terrainlayer", ".signal", ".giparams", ".shadervariants", ".mesh"
        };

        public static bool IsSerializedAsset(string path) => Exts.Contains(Path.GetExtension(path ?? ""));

        public static bool IsBinary(byte[] b)
        {
            if (b == null) return false;
            int n = Math.Min(b.Length, 8000);
            for (int i = 0; i < n; i++)
                if (b[i] == 0)
                    return true;
            return false;
        }

        static string TempDir()
        {
            var dir = Path.Combine(Path.GetTempPath(), "CPIGitDiff");
            Directory.CreateDirectory(dir);
            try
            {
                foreach (var f in Directory.GetFiles(dir))
                    if (File.GetLastWriteTimeUtc(f) < DateTime.UtcNow.AddHours(-1))
                        File.Delete(f);
            }
            catch
            {
            }
            return dir;
        }

        public static string Dump(byte[] data, string path, string tag)
        {
            if (data == null) return null;
            var dir = TempDir();
            var ext = Path.GetExtension(path);
            var id = Guid.NewGuid().ToString("N");
            var src = Path.Combine(dir, $"{tag}_{id}{ext}");
            File.WriteAllBytes(src, data);
            Object[] objs = null;
            try
            {
                objs = UnityEditorInternal.InternalEditorUtility.LoadSerializedFileAndForget(src);
                var text = DumpObjects(objs ?? new Object[0]);
                var outPath = Path.Combine(dir, $"{tag}_{id}_{Path.GetFileName(path)}.txt");
                File.WriteAllText(outPath, text, new UTF8Encoding(false));
                return outPath.Replace('\\', '/');
            }
            finally
            {
                try
                {
                    File.Delete(src);
                }
                catch
                {
                }
                if (objs != null)
                {
                    foreach (var o in objs)
                        if (o is GameObject)
                            Object.DestroyImmediate(o, true);
                    foreach (var o in objs)
                        if (o != null && !(o is Component))
                            Object.DestroyImmediate(o, true);
                }
            }
        }

        static string PathOf(Transform t)
        {
            var s = t.name;
            while (t.parent != null)
            {
                t = t.parent;
                s = t.name + "/" + s;
            }
            return s;
        }

        static string Key(Object o)
        {
            try
            {
                if (o is GameObject go) return PathOf(go.transform);
                if (o is Component c) return c.gameObject != null ? $"{PathOf(c.transform)} : {c.GetType().Name}" : $"~ {c.GetType().Name}";
            }
            catch
            {
            }
            return $"~ {o.GetType().Name} '{o.name}'";
        }

        static string DumpObjects(Object[] objs)
        {
            var entries = new List<KeyValuePair<string, Object>>();
            var counts = new Dictionary<string, int>();
            foreach (var o in objs)
            {
                if (o == null) continue;
                var k = Key(o);
                counts.TryGetValue(k, out var c);
                counts[k] = c + 1;
                entries.Add(new KeyValuePair<string, Object>(c == 0 ? k : $"{k} #{c + 1}", o));
            }
            entries.Sort((a, b) => string.CompareOrdinal(a.Key, b.Key));
            var local = new Dictionary<Object, string>();
            foreach (var e in entries) local[e.Value] = e.Key;
            var sb = new StringBuilder();
            foreach (var e in entries)
            {
                sb.Append("--- ").Append(e.Key).Append('\n');
                using (var so = new SerializedObject(e.Value))
                {
                    var it = so.GetIterator();
                    bool enter = true;
                    while (it.Next(enter)) enter = Append(sb, it, local);
                }
                sb.Append('\n');
                if (sb.Length > 20000000) break;
            }
            return sb.ToString();
        }

        static string F(float f) => f.ToString("R", System.Globalization.CultureInfo.InvariantCulture);

        static string Escape(string s)
        {
            if (s == null) return "";
            s = s.Replace("\r", "\\r").Replace("\n", "\\n");
            return s.Length > 4000 ? s.Substring(0, 4000) + "…" : s;
        }

        static string Ref(SerializedProperty p, Dictionary<Object, string> local)
        {
            var o = p.objectReferenceValue;
            if (o == null) return "None";
            if (local.TryGetValue(o, out var k)) return "{" + k + "}";
            var path = AssetDatabase.GetAssetPath(o);
            return string.IsNullOrEmpty(path) ? $"{o.GetType().Name} '{o.name}'" : $"{o.GetType().Name} '{o.name}' ({path})";
        }

        static bool Append(StringBuilder sb, SerializedProperty p, Dictionary<Object, string> local)
        {
            if (p.name == "Array" && p.propertyType == SerializedPropertyType.Generic) return true;
            sb.Append(' ', p.depth * 2).Append(p.name).Append(": ");
            bool enter = false;
            try
            {
                switch (p.propertyType)
                {
                    case SerializedPropertyType.Integer:
                        sb.Append(p.longValue);
                        break;
                    case SerializedPropertyType.Boolean:
                        sb.Append(p.boolValue ? "1" : "0");
                        break;
                    case SerializedPropertyType.Float:
                        sb.Append(p.doubleValue.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
                        break;
                    case SerializedPropertyType.String:
                        sb.Append(Escape(p.stringValue));
                        break;
                    case SerializedPropertyType.Color:
                    {
                        var c = p.colorValue;
                        sb.Append($"({F(c.r)}, {F(c.g)}, {F(c.b)}, {F(c.a)})");
                        break;
                    }
                    case SerializedPropertyType.ObjectReference:
                        sb.Append(Ref(p, local));
                        break;
                    case SerializedPropertyType.LayerMask:
                    case SerializedPropertyType.Character:
                    case SerializedPropertyType.ArraySize:
                    case SerializedPropertyType.FixedBufferSize:
                        sb.Append(p.intValue);
                        break;
                    case SerializedPropertyType.Enum:
                    {
                        var names = p.enumDisplayNames;
                        int idx = p.enumValueIndex;
                        sb.Append(idx >= 0 && idx < names.Length ? names[idx] : p.intValue.ToString());
                        break;
                    }
                    case SerializedPropertyType.Vector2:
                    {
                        var v = p.vector2Value;
                        sb.Append($"({F(v.x)}, {F(v.y)})");
                        break;
                    }
                    case SerializedPropertyType.Vector3:
                    {
                        var v = p.vector3Value;
                        sb.Append($"({F(v.x)}, {F(v.y)}, {F(v.z)})");
                        break;
                    }
                    case SerializedPropertyType.Vector4:
                    {
                        var v = p.vector4Value;
                        sb.Append($"({F(v.x)}, {F(v.y)}, {F(v.z)}, {F(v.w)})");
                        break;
                    }
                    case SerializedPropertyType.Quaternion:
                    {
                        var q = p.quaternionValue;
                        var e = q.eulerAngles;
                        sb.Append($"({F(q.x)}, {F(q.y)}, {F(q.z)}, {F(q.w)})  euler ({F(e.x)}, {F(e.y)}, {F(e.z)})");
                        break;
                    }
                    case SerializedPropertyType.Rect:
                    {
                        var r = p.rectValue;
                        sb.Append($"(x {F(r.x)}, y {F(r.y)}, w {F(r.width)}, h {F(r.height)})");
                        break;
                    }
                    case SerializedPropertyType.Bounds:
                    {
                        var b = p.boundsValue;
                        sb.Append($"(center ({F(b.center.x)}, {F(b.center.y)}, {F(b.center.z)}), extents ({F(b.extents.x)}, {F(b.extents.y)}, {F(b.extents.z)}))");
                        break;
                    }
                    case SerializedPropertyType.Vector2Int:
                        sb.Append(p.vector2IntValue);
                        break;
                    case SerializedPropertyType.Vector3Int:
                        sb.Append(p.vector3IntValue);
                        break;
                    case SerializedPropertyType.RectInt:
                        sb.Append(p.rectIntValue);
                        break;
                    case SerializedPropertyType.BoundsInt:
                        sb.Append(p.boundsIntValue);
                        break;
                    case SerializedPropertyType.Hash128:
                        sb.Append(p.hash128Value);
                        break;
                    case SerializedPropertyType.AnimationCurve:
                    {
                        var ac = p.animationCurveValue;
                        sb.Append(ac == null ? "None" : string.Join(" ", ac.keys.Select(k => $"[{F(k.time)}, {F(k.value)}, {F(k.inTangent)}, {F(k.outTangent)}]")));
                        break;
                    }
                    case SerializedPropertyType.Gradient:
                    {
                        var g = p.gradientValue;
                        sb.Append(g == null ? "None" : string.Join(" ", g.colorKeys.Select(k => $"[{F(k.time)} ({F(k.color.r)}, {F(k.color.g)}, {F(k.color.b)})]")) + " | " + string.Join(" ", g.alphaKeys.Select(k => $"[{F(k.time)} {F(k.alpha)}]")));
                        break;
                    }
                    case SerializedPropertyType.ManagedReference:
                        sb.Append(p.managedReferenceFullTypename);
                        enter = p.hasChildren;
                        break;
                    default:
                        if (p.isArray)
                        {
                            if (p.arraySize > 2000)
                            {
                                sb.Append($"[{p.arraySize} elements]");
                            }
                            else
                            {
                                sb.Append($"[{p.arraySize}]");
                                enter = true;
                            }
                        }
                        else if (p.hasChildren)
                        {
                            enter = true;
                        }
                        else
                        {
                            try
                            {
                                sb.Append(p.boxedValue);
                            }
                            catch
                            {
                            }
                        }
                        break;
                }
            }
            catch
            {
            }
            sb.Append('\n');
            return enter;
        }
    }

    internal class DiffView
    {
        public FileChange Change;
        public int Req;
        public bool Loading;
        public string Message;
        public List<DiffLine> Lines;
        public List<Vector2Int> SplitRows;
        public int MaxLen;
        public int MaxNum;
        public string PendingRaw;
        public bool IsImage;
        public Texture2D Old;
        public Texture2D New;
        public Texture2D Diff;
        public long OldSize = -1;
        public long NewSize = -1;
        public Vector2 Scroll;
        public int ImageMode;
        public float Swipe = 0.5f;
        public float Onion = 0.5f;

        public void Clear()
        {
            Req++;
            Change = null;
            Loading = false;
            Message = null;
            Lines = null;
            SplitRows = null;
            PendingRaw = null;
            IsImage = false;
            MaxLen = 0;
            MaxNum = 0;
            OldSize = NewSize = -1;
            Scroll = Vector2.zero;
            DestroyTextures();
        }

        public void DestroyTextures()
        {
            if (Old) Object.DestroyImmediate(Old);
            if (New) Object.DestroyImmediate(New);
            if (Diff) Object.DestroyImmediate(Diff);
            Old = New = Diff = null;
        }

        public void SetText(string raw)
        {
            Lines = DiffParser.Parse(raw, out var binary, out MaxLen, out MaxNum);
            SplitRows = null;
            if (binary)
            {
                Lines = null;
                Message = "This binary file has changed.";
                return;
            }
            if (Lines.Count == 0)
            {
                Lines = null;
                Message = Change == null ? "No changes." : Change.Kind switch
                {
                    ChangeKind.New => "This file is empty.",
                    ChangeKind.Deleted => "This empty file was deleted.",
                    ChangeKind.Renamed => "This file was renamed without changes.",
                    _ => "No content changes in this file."
                };
            }
        }

        public void SetImages(byte[] a, byte[] b)
        {
            DestroyTextures();
            IsImage = true;
            OldSize = a?.LongLength ?? -1;
            NewSize = b?.LongLength ?? -1;
            var p = Change?.Path ?? "";
            var op = Change?.OldPath ?? p;
            if (a != null) Old = ImageDecoder.Decode(a, op);
            if (b != null) New = ImageDecoder.Decode(b, p);
        }
    }

    internal class PromptPopup : PopupWindowContent
    {
        readonly string _title;
        readonly string _label;
        readonly string _ok;
        readonly Action<string> _submit;
        readonly Func<string, string> _transform;
        string _value;
        bool _focus = true;

        public PromptPopup(string title, string label, string value, string ok, Action<string> submit, Func<string, string> transform = null)
        {
            _title = title;
            _label = label;
            _value = value ?? "";
            _ok = ok;
            _submit = submit;
            _transform = transform;
        }

        public override Vector2 GetWindowSize() => new Vector2(340, 130);

        string Result => _transform != null ? _transform(_value ?? "") : (_value ?? "").Trim();

        public override void OnGUI(Rect r)
        {
            var e = Event.current;
            if (e.type == EventType.KeyDown && (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter))
            {
                Submit();
                e.Use();
                return;
            }
            if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
            {
                editorWindow.Close();
                e.Use();
                return;
            }
            GUI.Label(new Rect(12, 10, r.width - 24, 20), _title, EditorStyles.boldLabel);
            GUI.Label(new Rect(12, 32, r.width - 24, 18), _label, EditorStyles.miniLabel);
            GUI.SetNextControlName("cpi_prompt");
            _value = EditorGUI.TextField(new Rect(12, 52, r.width - 24, 20), _value);
            if (_focus && e.type == EventType.Repaint)
            {
                EditorGUI.FocusTextInControl("cpi_prompt");
                _focus = false;
            }
            var t = Result;
            if (_transform != null && !string.IsNullOrWhiteSpace(_value) && t != _value.Trim())
                GUI.Label(new Rect(12, 74, r.width - 24, 16), "Will be created as " + t, EditorStyles.miniLabel);
            if (GUI.Button(new Rect(r.width - 188, r.height - 32, 84, 22), "Cancel")) editorWindow.Close();
            using (new EditorGUI.DisabledScope(string.IsNullOrWhiteSpace(t)))
                if (GUI.Button(new Rect(r.width - 96, r.height - 32, 84, 22), _ok))
                    Submit();
        }

        void Submit()
        {
            var t = Result;
            if (string.IsNullOrWhiteSpace(t)) return;
            editorWindow.Close();
            var s = _submit;
            EditorApplication.delayCall += () => s(t);
        }
    }

    internal class BranchPopup : PopupWindowContent
    {
        const float Row = 30f;
        const float Header = 26f;
        readonly CPIGitWindow _w;
        readonly bool _merge;
        string _filter = "";
        Vector2 _scroll;
        SearchField _search;

        public BranchPopup(CPIGitWindow w, bool merge)
        {
            _w = w;
            _merge = merge;
        }

        public override Vector2 GetWindowSize() => new Vector2(380, 480);

        public override void OnOpen()
        {
            _search = new SearchField();
            _search.SetFocus();
        }

        List<object> Build()
        {
            var f = (_filter ?? "").Trim();
            bool M(BranchInfo b) => f.Length == 0 || b.Name.IndexOf(f, StringComparison.OrdinalIgnoreCase) >= 0;
            var all = _w.Branches;
            var locals = all.Where(b => !b.Remote).ToList();
            var localNames = new HashSet<string>(locals.Select(b => b.Name));
            var upstreams = new HashSet<string>(locals.Where(b => !string.IsNullOrEmpty(b.Upstream)).Select(b => b.Upstream));
            var def = locals.FirstOrDefault(b => b.Name == _w.DefaultBranch);
            var recent = _w.Recent.Select(n => locals.FirstOrDefault(b => b.Name == n)).Where(b => b != null && b != def).Take(5).ToList();
            var used = new HashSet<BranchInfo>(recent);
            if (def != null) used.Add(def);
            var other = locals.Where(b => !used.Contains(b))
                .Concat(all.Where(b => b.Remote && !upstreams.Contains(b.Name) && !localNames.Contains(CPIGitWindow.StripRemote(b.Name))))
                .OrderBy(b => b.Name, StringComparer.OrdinalIgnoreCase).ToList();
            var items = new List<object>();

            void Section(string title, IEnumerable<BranchInfo> src)
            {
                var l = src.Where(M).Where(b => !_merge || !b.Head).ToList();
                if (l.Count == 0) return;
                items.Add(title);
                items.AddRange(l);
            }

            if (def != null) Section("Default branch", new[] { def });
            Section("Recent branches", recent);
            Section("Other branches", other);
            return items;
        }

        public override void OnGUI(Rect rect)
        {
            var e = Event.current;
            if (e.type == EventType.MouseMove) editorWindow.Repaint();
            var items = Build();
            if (e.type == EventType.KeyDown && (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter))
            {
                var first = items.OfType<BranchInfo>().FirstOrDefault(b => !b.Head);
                if (first != null)
                {
                    e.Use();
                    Pick(first);
                    GUIUtility.ExitGUI();
                }
            }
            if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
            {
                e.Use();
                editorWindow.Close();
                GUIUtility.ExitGUI();
            }

            var pro = EditorGUIUtility.isProSkin;
            var headerBg = pro ? new Color(0.2f, 0.2f, 0.2f) : new Color(0.85f, 0.85f, 0.85f);
            var sectionBg = pro ? new Color(0.17f, 0.17f, 0.17f) : new Color(0.9f, 0.9f, 0.9f);
            var hover = pro ? new Color(1, 1, 1, 0.06f) : new Color(0, 0, 0, 0.06f);
            EditorGUI.DrawRect(new Rect(0, 0, rect.width, 40), headerBg);
            GUI.Label(new Rect(12, 0, rect.width - 24, 40), _merge ? $"Merge into {_w.CurrentBranch}" : "Branches", EditorStyles.boldLabel);

            float y = 50;
            float bw = _merge ? 0 : 96;
            _filter = _search.OnGUI(new Rect(12, y, rect.width - 24 - (bw > 0 ? bw + 8 : 0), 20), _filter);
            if (bw > 0 && GUI.Button(new Rect(rect.width - 12 - bw, y - 1, bw, 22), "New branch"))
            {
                var f = _filter;
                var w = _w;
                editorWindow.Close();
                EditorApplication.delayCall += () => w.PromptNewBranch(null, CPIGitWindow.SanitizeBranch(f ?? ""));
                GUIUtility.ExitGUI();
            }
            y += 30;

            float footer = 40;
            var list = new Rect(0, y, rect.width, rect.height - y - footer);
            if (items.Count == 0)
            {
                GUI.Label(new Rect(0, list.y + 20, rect.width, 20), "Sorry, I can't find that branch", new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleCenter });
                if (!_merge && GUI.Button(new Rect(rect.width / 2 - 80, list.y + 48, 160, 24), "Create new branch"))
                {
                    var f = _filter;
                    var w = _w;
                    editorWindow.Close();
                    EditorApplication.delayCall += () => w.PromptNewBranch(null, CPIGitWindow.SanitizeBranch(f ?? ""));
                    GUIUtility.ExitGUI();
                }
            }
            else
            {
                float total = items.Sum(i => i is string ? Header : Row);
                var view = new Rect(0, 0, list.width - (total > list.height ? 14 : 0), total);
                _scroll = GUI.BeginScrollView(list, _scroll, view);
                float yy = 0;
                var dim = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleRight };
                var bold = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleLeft };
                var normal = new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleLeft };
                foreach (var it in items)
                {
                    if (it is string s)
                    {
                        var hr = new Rect(0, yy, view.width, Header);
                        yy += Header;
                        EditorGUI.DrawRect(hr, sectionBg);
                        GUI.Label(new Rect(12, hr.y, view.width - 24, Header), s, EditorStyles.miniBoldLabel);
                        continue;
                    }
                    var b = (BranchInfo)it;
                    var r = new Rect(0, yy, view.width, Row);
                    yy += Row;
                    if (r.yMax < _scroll.y || r.y > _scroll.y + list.height) continue;
                    if (e.type == EventType.Repaint && r.Contains(e.mousePosition)) EditorGUI.DrawRect(r, hover);
                    if (b.Head) CPIGitWindow.DrawCheck(new Rect(12, r.y + 9, 12, 12), EditorStyles.label.normal.textColor);
                    GUI.Label(new Rect(32, r.y, r.width - 140, Row), b.Name, b.Head ? bold : normal);
                    GUI.Label(new Rect(r.xMax - 110, r.y, 98, Row), b.Time > 0 ? CPIGitWindow.Ago(b.Time) : "", dim);
                    if (e.type == EventType.MouseDown && r.Contains(e.mousePosition))
                    {
                        if (e.button == 0)
                        {
                            e.Use();
                            Pick(b);
                            GUIUtility.ExitGUI();
                        }
                        else if (e.button == 1)
                        {
                            e.Use();
                            Context(b);
                        }
                    }
                }
                GUI.EndScrollView();
            }

            var fr = new Rect(0, rect.height - footer, rect.width, footer);
            EditorGUI.DrawRect(fr, headerBg);
            if (_merge)
            {
                GUI.Label(new Rect(12, fr.y, fr.width - 24, footer), "Click a branch to merge it into the current branch.", EditorStyles.miniLabel);
            }
            else if (GUI.Button(new Rect(12, fr.y + 8, fr.width - 24, 24), $"Choose a branch to merge into {_w.CurrentBranch}"))
            {
                var w = _w;
                editorWindow.Close();
                EditorApplication.delayCall += () => w.OpenBranchPopup(true);
                GUIUtility.ExitGUI();
            }
        }

        void Pick(BranchInfo b)
        {
            editorWindow.Close();
            if (b.Head && !_merge) return;
            var w = _w;
            var merge = _merge;
            EditorApplication.delayCall += () =>
            {
                if (merge) w.MergeBranch(b);
                else w.SwitchBranch(b);
            };
        }

        void Context(BranchInfo b)
        {
            var m = new GenericMenu();
            var w = _w;
            var win = editorWindow;
            if (!b.Remote)
                m.AddItem(new GUIContent("Rename…"), false, () =>
                {
                    win.Close();
                    EditorApplication.delayCall += () => w.PromptRename(b);
                });
            m.AddItem(new GUIContent("Copy branch name"), false, () => EditorGUIUtility.systemCopyBuffer = b.Name);
            if (!b.Head)
            {
                m.AddItem(new GUIContent("Merge into current branch"), false, () =>
                {
                    win.Close();
                    EditorApplication.delayCall += () => w.MergeBranch(b);
                });
                m.AddSeparator("");
                m.AddItem(new GUIContent("Delete…"), false, () =>
                {
                    win.Close();
                    EditorApplication.delayCall += () => w.DeleteBranch(b);
                });
            }
            m.ShowAsContext();
        }
    }

    public class CPIGitWindow : EditorWindow
    {
        const string WindowTitle = "CPI Project";
        const string StashMarker = "!!GitHub_Desktop";
        const float ToolbarH = 52f;
        const float TabH = 34f;
        const float FilterH = 34f;
        const float HeaderRowH = 32f;
        const float RowH = 28f;
        const float CommitRowH = 50f;
        const float BannerH = 34f;
        const float LineH = 20f;

        static readonly Color Blue = new Color(0.035f, 0.41f, 0.85f);
        static readonly Color BlueHover = new Color(0.02f, 0.35f, 0.75f);
        static readonly Color GreenC = new Color(0.16f, 0.66f, 0.27f);
        static readonly Color RedC = new Color(0.84f, 0.23f, 0.29f);
        static readonly Color YellowC = new Color(0.86f, 0.67f, 0.04f);
        static readonly Color OrangeC = new Color(0.89f, 0.38f, 0.04f);
        static readonly Color ToolbarBg = new Color(0.141f, 0.161f, 0.18f);
        static readonly Color ToolbarHover = new Color(0.2f, 0.226f, 0.255f);
        static readonly Color ToolbarDivider = new Color(0f, 0f, 0f, 0.45f);
        static readonly string[] SplitLabels = { "Unified", "Split" };
        static readonly string[] ImageModes = { "2-up", "Swipe", "Onion Skin", "Difference" };

        [SerializeField] float _sidebarW = 320f;
        [SerializeField] float _filesW = 280f;
        [SerializeField] int _tab;
        [SerializeField] bool _split;
        [SerializeField] bool _hideWs;
        [SerializeField] string _summary = "";
        [SerializeField] string _description = "";
        [SerializeField] List<string> _excludedList = new List<string>();
        [SerializeField] string _changesFilter = "";
        [SerializeField] string _historyFilter = "";
        [SerializeField] bool _fIncluded, _fExcluded, _fNew, _fModified, _fDeleted;
        [SerializeField] bool _amend;
        [SerializeField] string _undoHash;
        [SerializeField] string _undoSummary;
        [SerializeField] string _selectedCommit;

        enum Focus
        {
            None,
            Changes,
            History,
            Files
        }

        enum Icon
        {
            None,
            Sync,
            Up,
            Down
        }

        readonly ConcurrentQueue<Action> _main = new ConcurrentQueue<Action>();
        readonly object _laneLock = new object();
        Task _lane = Task.CompletedTask;
        int _busyWrites;
        string _busyLabel;
        bool _networkBusy;
        double _lastRepaint;
        double _refreshAt;

        string _projectDir, _root, _gitDir, _emptyTree, _defaultBranch, _error;
        bool _initialized, _notRepo;
        Snapshot _snap;
        bool _statusLoading, _statusDirty;

        HashSet<string> _excluded = new HashSet<string>();
        readonly List<FileChange> _visibleChanges = new List<FileChange>();
        readonly HashSet<string> _selChanges = new HashSet<string>();
        string _anchor;
        Vector2 _changesScroll;
        Rect _changesListRect;

        bool _stashSelected;
        List<FileChange> _stashFiles;
        string _stashSel;
        Vector2 _stashScroll;

        readonly List<CommitInfo> _commits = new List<CommitInfo>();
        readonly List<CommitInfo> _visibleCommits = new List<CommitInfo>();
        bool _historyLoading, _historyEnd;
        int _historyGen;
        Vector2 _historyScroll;
        Rect _historyListRect;
        CommitDetail _detail;
        List<FileChange> _commitFiles;
        string _commitFileSel;
        Vector2 _commitFilesScroll;
        float _filesListH = 300f;

        List<BranchInfo> _branches = new List<BranchInfo>();
        List<string> _recent = new List<string>();

        readonly DiffView _changesDiff = new DiffView();
        readonly DiffView _historyDiff = new DiffView();
        SearchField _changesSearch, _historySearch;
        Rect _repoRect, _branchRect;
        Focus _focus;
        PopupWindowContent _pendingPopup;
        Rect _pendingRect;
        Texture2D _checker;

        bool _pro;
        Font _mono;
        float _charW = 7f;
        GUIStyle _sLabel, _sBold, _sDim, _sDimSmall, _sBoldSmall, _sWhite, _sWhiteDim, _sWhiteBold, _sWhiteDimSmall;
        GUIStyle _sCenter, _sCenterBold, _sCenterDim, _sCenterWrap, _sHero, _sTitle, _sWrapDim, _sWrapDimSmall;
        GUIStyle _sPlaceholder, _sPlaceholderTop, _sField, _sArea, _sButtonText, _sBadge, _sIcon, _sTag;
        GUIStyle _sToolbarCaption, _sToolbarTitle, _sToolbarIcon, _sToolbarBadge, _sMono, _sMonoDim, _sNum, _sGreen, _sRed, _sBlueBold;

        Color ListBg => _pro ? new Color(0.176f, 0.176f, 0.176f) : new Color(0.9f, 0.9f, 0.9f);
        Color ContentBg => _pro ? new Color(0.157f, 0.157f, 0.157f) : new Color(0.97f, 0.97f, 0.97f);
        Color HeaderBg => _pro ? new Color(0.21f, 0.21f, 0.21f) : new Color(0.84f, 0.84f, 0.84f);
        Color Border => _pro ? new Color(0f, 0f, 0f, 0.5f) : new Color(0f, 0f, 0f, 0.2f);
        Color RowLine => _pro ? new Color(1f, 1f, 1f, 0.04f) : new Color(0f, 0f, 0f, 0.06f);
        Color Hover => _pro ? new Color(1f, 1f, 1f, 0.05f) : new Color(0f, 0f, 0f, 0.05f);
        Color SelUnfocused => _pro ? new Color(0.3f, 0.3f, 0.3f) : new Color(0.75f, 0.75f, 0.75f);
        Color BannerBg => _pro ? new Color(0.36f, 0.3f, 0.1f) : new Color(1f, 0.96f, 0.78f);
        Color CardBg => _pro ? new Color(0.2f, 0.2f, 0.2f) : Color.white;
        Color BadgeBg => _pro ? new Color(1f, 1f, 1f, 0.12f) : new Color(0f, 0f, 0f, 0.1f);
        Color TextColor => EditorStyles.label.normal.textColor;
        Color DimColor => _pro ? new Color(0.6f, 0.6f, 0.6f) : new Color(0.38f, 0.4f, 0.42f);
        Color AddBg => _pro ? new Color(0.18f, 0.63f, 0.26f, 0.18f) : new Color(0.9f, 1f, 0.93f);
        Color AddGutter => _pro ? new Color(0.18f, 0.63f, 0.26f, 0.32f) : new Color(0.8f, 0.95f, 0.85f);
        Color DelBg => _pro ? new Color(0.97f, 0.32f, 0.29f, 0.18f) : new Color(1f, 0.93f, 0.94f);
        Color DelGutter => _pro ? new Color(0.97f, 0.32f, 0.29f, 0.32f) : new Color(1f, 0.86f, 0.88f);
        Color HunkBg => _pro ? new Color(0.22f, 0.55f, 0.99f, 0.12f) : new Color(0.95f, 0.97f, 1f);
        Color HunkGutter => _pro ? new Color(0.22f, 0.55f, 0.99f, 0.2f) : new Color(0.86f, 0.92f, 1f);
        Color GutterBg => _pro ? new Color(1f, 1f, 1f, 0.025f) : new Color(0f, 0f, 0f, 0.03f);
        Color EmptySideBg => _pro ? new Color(0f, 0f, 0f, 0.15f) : new Color(0f, 0f, 0f, 0.04f);

        internal List<BranchInfo> Branches => _branches;
        internal List<string> Recent => _recent;
        internal string DefaultBranch => _defaultBranch;
        internal string CurrentBranch => _snap == null ? "" : _snap.Detached ? "detached HEAD" : _snap.Head;

        static bool IsWindows => RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        static bool IsMac => RuntimeInformation.IsOSPlatform(OSPlatform.OSX);
        static string RevealLabel => IsWindows ? "Show in Explorer" : IsMac ? "Show in Finder" : "Show in file manager";
        static string Q(string s) => GitCli.Q(s);

        [MenuItem("Project/Git")]
        static void Open()
        {
            var w = GetWindow<CPIGitWindow>();
            w.titleContent = new GUIContent(WindowTitle);
            w.minSize = new Vector2(820, 460);
            w.Show();
        }

        void OnEnable()
        {
            titleContent = new GUIContent(WindowTitle);
            wantsMouseMove = true;
            _excluded = new HashSet<string>(_excludedList);
            _changesSearch = new SearchField();
            _historySearch = new SearchField();
            _projectDir = Directory.GetParent(Application.dataPath).FullName;
            EditorApplication.update += Tick;
            EditorApplication.projectChanged += OnProjectChanged;
            Init();
        }

        void OnDisable()
        {
            EditorApplication.update -= Tick;
            EditorApplication.projectChanged -= OnProjectChanged;
            _changesDiff.DestroyTextures();
            _historyDiff.DestroyTextures();
            if (_checker) DestroyImmediate(_checker);
        }

        void OnFocus()
        {
            if (_initialized && !_notRepo) RequestRefresh(0.05);
        }

        void OnProjectChanged() => RequestRefresh(0.75);

        void RequestRefresh(double delay)
        {
            var t = EditorApplication.timeSinceStartup + delay;
            if (_refreshAt <= 0 || t < _refreshAt) _refreshAt = t;
        }

        void Tick()
        {
            bool any = false;
            while (_main.TryDequeue(out var a))
            {
                any = true;
                try
                {
                    a();
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                }
            }
            if (_refreshAt > 0 && EditorApplication.timeSinceStartup >= _refreshAt)
            {
                _refreshAt = 0;
                RefreshStatus();
            }
            var now = EditorApplication.timeSinceStartup;
            if (any || (_busyWrites > 0 && now - _lastRepaint > 0.05))
            {
                _lastRepaint = now;
                Repaint();
            }
        }

        void Read<T>(Func<T> work, Action<T> done)
        {
            Task.Run(() =>
            {
                T r;
                try
                {
                    r = work();
                }
                catch (Exception ex)
                {
                    _main.Enqueue(() => Debug.LogException(ex));
                    return;
                }
                _main.Enqueue(() => done(r));
            });
        }

        void Write(string label, Func<GitResult> work, Action<GitResult> done = null, bool network = false, bool assets = false)
        {
            _busyWrites++;
            _busyLabel = label;
            if (network) _networkBusy = true;
            lock (_laneLock)
            {
                _lane = _lane.ContinueWith(_ =>
                {
                    GitResult r;
                    try
                    {
                        r = work();
                    }
                    catch (Exception ex)
                    {
                        r = GitResult.Fail(ex.Message, -1);
                    }
                    _main.Enqueue(() =>
                    {
                        _busyWrites = Math.Max(0, _busyWrites - 1);
                        if (_busyWrites == 0) _busyLabel = null;
                        if (network) _networkBusy = false;
                        if (!r.Ok && r.Code != -2) EditorUtility.DisplayDialog(WindowTitle, Trim(r.Message), "OK");
                        done?.Invoke(r);
                        if (assets) AssetDatabase.Refresh();
                        RefreshAll();
                        ReloadHistory();
                    });
                }, TaskScheduler.Default);
            }
        }

        static string Trim(string s)
        {
            s = (s ?? "").Trim();
            return s.Length > 2000 ? s.Substring(0, 2000) + "…" : s;
        }

        void Init()
        {
            _initialized = false;
            _notRepo = false;
            _error = null;
            var dir = _projectDir;
            Read(() =>
            {
                var top = GitCli.Run(dir, "rev-parse --show-toplevel");
                if (top.Code == -1) return new[] { "nogit" };
                if (!top.Ok) return new[] { "norepo" };
                var root = top.Out.Trim();
                var gitDir = GitCli.Run(root, "rev-parse --absolute-git-dir").Out.Trim();
                var empty = GitCli.Run(root, "hash-object -t tree --stdin", Array.Empty<byte>()).Out.Trim();
                var def = GitCli.Run(root, "symbolic-ref --short refs/remotes/origin/HEAD");
                return new[] { "ok", root, gitDir, empty, def.Ok ? def.Out.Trim() : "" };
            }, r =>
            {
                _initialized = true;
                if (r[0] == "nogit")
                {
                    _error = "Git was not found. Install Git and make sure it is on your PATH.";
                    _notRepo = true;
                    Repaint();
                    return;
                }
                if (r[0] == "norepo")
                {
                    _notRepo = true;
                    Repaint();
                    return;
                }
                _root = r[1];
                _gitDir = r[2];
                _emptyTree = string.IsNullOrEmpty(r[3]) ? "4b825dc642cb6eb9a060e54bf8d69288fbee4904" : r[3];
                var d = r[4];
                int slash = d.IndexOf('/');
                _defaultBranch = slash >= 0 ? d.Substring(slash + 1) : null;
                RefreshAll();
                Repaint();
            });
        }

        void RefreshAll()
        {
            RefreshStatus();
            LoadBranches();
        }

        void RefreshStatus()
        {
            if (!_initialized || _notRepo || _root == null) return;
            if (_statusLoading)
            {
                _statusDirty = true;
                return;
            }
            _statusLoading = true;
            var root = _root;
            var gitDir = _gitDir;
            var et = _emptyTree;
            Read(() =>
            {
                try
                {
                    return BuildSnapshot(root, gitDir, et);
                }
                catch (Exception ex)
                {
                    return new Snapshot { Error = ex.Message };
                }
            }, s =>
            {
                _statusLoading = false;
                ApplySnapshot(s);
                if (_statusDirty)
                {
                    _statusDirty = false;
                    RefreshStatus();
                }
            });
        }

        static Snapshot BuildSnapshot(string root, string gitDir, string emptyTree)
        {
            var s = new Snapshot();
            var st = GitCli.Run(root, "status --porcelain=v2 --branch -z --untracked-files=all");
            if (!st.Ok)
            {
                s.Error = Trim(st.Message);
                return s;
            }
            ParseStatusV2(st.Out, s);
            s.Unborn = s.Oid == "(initial)";
            s.BaseRev = s.Unborn ? emptyTree : "HEAD";
            foreach (var c in s.Changes)
            {
                c.OldRev = s.BaseRev;
                c.NewRev = null;
            }
            var rem = GitCli.Run(root, "remote");
            s.Remotes = rem.Out.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).Where(x => x.Length > 0).ToList();
            s.Remote = s.Remotes.Contains("origin") ? "origin" : s.Remotes.FirstOrDefault();
            if (!string.IsNullOrEmpty(s.Upstream))
            {
                s.UpstreamRemote = s.Remotes.Where(r => s.Upstream.StartsWith(r + "/")).OrderByDescending(r => r.Length).FirstOrDefault() ?? s.Remote;
                s.UpstreamBranch = s.UpstreamRemote != null && s.Upstream.Length > s.UpstreamRemote.Length ? s.Upstream.Substring(s.UpstreamRemote.Length + 1) : s.Upstream;
            }
            if (!s.Detached)
            {
                var sl = GitCli.Run(root, "stash list --format=%gd%x1f%H%x1f%gs");
                if (sl.Ok)
                    foreach (var line in sl.Out.Split('\n'))
                    {
                        var p = line.Trim().Split('\x1f');
                        if (p.Length == 3 && p[2].Contains(StashMarker + "<" + s.Head + ">"))
                        {
                            s.StashRef = p[0];
                            s.StashHash = p[1];
                            break;
                        }
                    }
            }
            var fh = Path.Combine(gitDir, "FETCH_HEAD");
            if (File.Exists(fh)) s.LastFetch = File.GetLastWriteTime(fh);
            if (File.Exists(Path.Combine(gitDir, "MERGE_HEAD"))) s.State = "merge";
            else if (Directory.Exists(Path.Combine(gitDir, "rebase-merge")) || Directory.Exists(Path.Combine(gitDir, "rebase-apply"))) s.State = "rebase";
            else if (File.Exists(Path.Combine(gitDir, "CHERRY_PICK_HEAD"))) s.State = "cherry-pick";
            else if (File.Exists(Path.Combine(gitDir, "REVERT_HEAD"))) s.State = "revert";
            if (s.State == "merge")
            {
                var mm = Path.Combine(gitDir, "MERGE_MSG");
                if (File.Exists(mm)) s.MergeMsg = File.ReadAllLines(mm).FirstOrDefault(l => !l.StartsWith("#") && l.Trim().Length > 0)?.Trim();
            }
            if (!s.Unborn)
            {
                var range = string.IsNullOrEmpty(s.Upstream) ? "HEAD --not --remotes" : Q("@{u}..HEAD");
                var rl = GitCli.Run(root, "rev-list -n 1000 " + range);
                if (rl.Ok) s.Unpushed = new HashSet<string>(rl.Out.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()));
            }
            return s;
        }

        static void ParseStatusV2(string text, Snapshot s)
        {
            s.Changes = new List<FileChange>();
            var t = text.Split('\0');
            for (int i = 0; i < t.Length; i++)
            {
                var e = t[i];
                if (e.Length == 0) continue;
                if (e[0] == '#')
                {
                    if (e.StartsWith("# branch.oid ")) s.Oid = e.Substring(13);
                    else if (e.StartsWith("# branch.head "))
                    {
                        s.Head = e.Substring(14);
                        s.Detached = s.Head == "(detached)";
                    }
                    else if (e.StartsWith("# branch.upstream ")) s.Upstream = e.Substring(18);
                    else if (e.StartsWith("# branch.ab "))
                    {
                        var ab = e.Substring(12).Split(' ');
                        int.TryParse(ab[0].TrimStart('+'), out s.Ahead);
                        if (ab.Length > 1) int.TryParse(ab[1].TrimStart('-'), out s.Behind);
                    }
                    continue;
                }
                if (e[0] == '?')
                {
                    s.Changes.Add(new FileChange { Path = e.Substring(2), Kind = ChangeKind.New, Untracked = true });
                    continue;
                }
                if (e[0] == '1')
                {
                    var f = e.Split(new[] { ' ' }, 9);
                    if (f.Length == 9) s.Changes.Add(new FileChange { Path = f[8], Kind = KindOf(f[1]) });
                }
                else if (e[0] == '2')
                {
                    var f = e.Split(new[] { ' ' }, 10);
                    var orig = i + 1 < t.Length ? t[++i] : null;
                    if (f.Length == 10) s.Changes.Add(new FileChange { Path = f[9], OldPath = orig, Kind = ChangeKind.Renamed });
                }
                else if (e[0] == 'u')
                {
                    var f = e.Split(new[] { ' ' }, 11);
                    if (f.Length == 11) s.Changes.Add(new FileChange { Path = f[10], Kind = ChangeKind.Conflicted });
                }
            }
        }

        static ChangeKind KindOf(string xy)
        {
            char x = xy[0], y = xy.Length > 1 ? xy[1] : '.';
            if (x == 'A') return ChangeKind.New;
            if (x == 'D' || y == 'D') return ChangeKind.Deleted;
            return ChangeKind.Modified;
        }

        void ApplySnapshot(Snapshot s)
        {
            if (s == null) return;
            var prev = _snap;
            _snap = s;
            var paths = new HashSet<string>(s.Changes.Select(c => c.Path));
            if (_excluded.RemoveWhere(p => !paths.Contains(p)) > 0) SyncExcluded();
            _selChanges.RemoveWhere(p => !paths.Contains(p));
            RebuildVisibleChanges();
            if (_stashSelected && (s.StashHash == null || prev?.StashHash != s.StashHash))
            {
                _stashSelected = false;
                _stashFiles = null;
                _changesDiff.Clear();
            }
            if (!_stashSelected)
            {
                if (_selChanges.Count == 0 && _visibleChanges.Count > 0)
                {
                    _selChanges.Add(_visibleChanges[0].Path);
                    _anchor = _visibleChanges[0].Path;
                }
                if (_selChanges.Count == 1)
                {
                    var p = _selChanges.First();
                    LoadDiff(_changesDiff, s.Changes.First(c => c.Path == p), true);
                }
                else _changesDiff.Clear();
            }
            if (prev == null || prev.Oid != s.Oid || prev.Head != s.Head)
            {
                ReloadHistory();
                LoadBranches();
            }
            if (_undoHash != null && (s.Oid != _undoHash || !s.Unpushed.Contains(_undoHash))) _undoHash = null;
            if (s.State == "merge" && prev?.State != "merge" && string.IsNullOrEmpty(_summary) && !string.IsNullOrEmpty(s.MergeMsg)) _summary = s.MergeMsg;
            Repaint();
        }

        void SyncExcluded() => _excludedList = _excluded.ToList();

        void RebuildVisibleChanges()
        {
            _visibleChanges.Clear();
            if (_snap?.Changes == null) return;
            var f = (_changesFilter ?? "").Trim();
            bool anyKind = _fNew || _fModified || _fDeleted;
            foreach (var c in _snap.Changes)
            {
                if (f.Length > 0 && c.Path.IndexOf(f, StringComparison.OrdinalIgnoreCase) < 0) continue;
                bool inc = !_excluded.Contains(c.Path);
                if (_fIncluded && !inc) continue;
                if (_fExcluded && inc) continue;
                if (anyKind)
                {
                    bool ok = (_fNew && c.Kind == ChangeKind.New) ||
                              (_fModified && (c.Kind == ChangeKind.Modified || c.Kind == ChangeKind.Renamed || c.Kind == ChangeKind.Conflicted)) ||
                              (_fDeleted && c.Kind == ChangeKind.Deleted);
                    if (!ok) continue;
                }
                _visibleChanges.Add(c);
            }
        }

        void SetIncluded(IEnumerable<FileChange> files, bool include)
        {
            foreach (var c in files.ToList())
            {
                if (include) _excluded.Remove(c.Path);
                else _excluded.Add(c.Path);
            }
            SyncExcluded();
            if (_fIncluded || _fExcluded) RebuildVisibleChanges();
            Repaint();
        }

        List<FileChange> SelectedChanges() => _snap == null ? new List<FileChange>() : _snap.Changes.Where(c => _selChanges.Contains(c.Path)).ToList();

        int IncludedCount => _snap?.Changes.Count(c => !_excluded.Contains(c.Path)) ?? 0;

        string DefaultSummary
        {
            get
            {
                if (_snap == null || _amend || _snap.State != null) return null;
                FileChange only = null;
                foreach (var c in _snap.Changes)
                {
                    if (_excluded.Contains(c.Path)) continue;
                    if (only != null) return null;
                    only = c;
                }
                if (only == null) return null;
                var name = Path.GetFileName(only.Path);
                switch (only.Kind)
                {
                    case ChangeKind.New:
                        return "Create " + name;
                    case ChangeKind.Deleted:
                        return "Delete " + name;
                    case ChangeKind.Renamed:
                        return $"Rename {Path.GetFileName(only.OldPath ?? only.Path)} to {name}";
                    default:
                        return "Update " + name;
                }
            }
        }

        bool CanCommit
        {
            get
            {
                if (_snap == null || _busyWrites > 0 || (string.IsNullOrWhiteSpace(_summary) && DefaultSummary == null)) return false;
                if (_snap.State == "merge") return _snap.Conflicts == 0;
                if (_snap.Changes.Any(c => c.Kind == ChangeKind.Conflicted && !_excluded.Contains(c.Path))) return false;
                return IncludedCount > 0 || _amend;
            }
        }

        void OnChangesSelectionChanged()
        {
            if (_selChanges.Count == 1)
            {
                var p = _selChanges.First();
                var f = _snap?.Changes.FirstOrDefault(c => c.Path == p);
                if (f != null) LoadDiff(_changesDiff, f);
            }
            else _changesDiff.Clear();
            Repaint();
        }

        void ReloadHistory()
        {
            if (_root == null || _snap == null) return;
            _historyGen++;
            _historyLoading = false;
            _historyEnd = false;
            if (_snap.Unborn)
            {
                _commits.Clear();
                _visibleCommits.Clear();
                _historyEnd = true;
                return;
            }
            LoadHistoryPage(0);
        }

        void LoadMoreHistory()
        {
            if (_historyLoading || _historyEnd || _root == null || _snap == null || _snap.Unborn) return;
            LoadHistoryPage(_commits.Count);
        }

        void LoadHistoryPage(int skip)
        {
            _historyLoading = true;
            var gen = _historyGen;
            var root = _root;
            Read(() => GitCli.Run(root, $"log --format=%H%x1f%P%x1f%an%x1f%ae%x1f%at%x1f%s%x1f%D%x1e -n 100 --skip={skip} HEAD"), r =>
            {
                if (gen != _historyGen) return;
                _historyLoading = false;
                var list = ParseLog(r.Out);
                if (skip == 0) _commits.Clear();
                _commits.AddRange(list);
                if (list.Count < 100) _historyEnd = true;
                RebuildVisibleCommits();
                if (_commits.Count > 0)
                {
                    var cur = _commits.FirstOrDefault(c => c.Hash == _selectedCommit);
                    if (cur == null)
                    {
                        if (skip == 0) SelectCommit(_commits[0]);
                    }
                    else if (_detail == null || _detail.Hash != _selectedCommit) SelectCommit(cur);
                }
                Repaint();
            });
        }

        static List<CommitInfo> ParseLog(string text)
        {
            var list = new List<CommitInfo>();
            foreach (var rec in (text ?? "").Split('\x1e'))
            {
                var t = rec.Trim('\n', '\r');
                if (t.Length == 0) continue;
                var p = t.Split('\x1f');
                if (p.Length < 7) continue;
                list.Add(new CommitInfo
                {
                    Hash = p[0],
                    Short = p[0].Substring(0, Math.Min(7, p[0].Length)),
                    Parents = p[1].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries),
                    Author = p[2],
                    Email = p[3],
                    Time = long.TryParse(p[4], out var tm) ? tm : 0,
                    Summary = p[5],
                    Tags = p[6].Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries).Where(x => x.StartsWith("tag: ")).Select(x => x.Substring(5)).ToArray()
                });
            }
            return list;
        }

        void RebuildVisibleCommits()
        {
            _visibleCommits.Clear();
            var f = (_historyFilter ?? "").Trim();
            foreach (var c in _commits)
            {
                if (f.Length > 0 &&
                    c.Summary.IndexOf(f, StringComparison.OrdinalIgnoreCase) < 0 &&
                    c.Author.IndexOf(f, StringComparison.OrdinalIgnoreCase) < 0 &&
                    !c.Hash.StartsWith(f, StringComparison.OrdinalIgnoreCase) &&
                    !c.Tags.Any(t => t.IndexOf(f, StringComparison.OrdinalIgnoreCase) >= 0)) continue;
                _visibleCommits.Add(c);
            }
        }

        void SelectCommit(CommitInfo c)
        {
            _selectedCommit = c.Hash;
            _detail = null;
            _commitFiles = null;
            _commitFileSel = null;
            _historyDiff.Clear();
            var root = _root;
            var parent = c.Parents.Length > 0 ? c.Parents[0] : _emptyTree;
            var hash = c.Hash;
            Read(() =>
            {
                var d = GitCli.Run(root, $"show -s --format=%H%x1f%b {hash}");
                var ns = GitCli.Run(root, $"diff --no-color --no-ext-diff -M --name-status -z {parent} {hash}");
                var st = GitCli.Run(root, $"diff --no-ext-diff -M --shortstat {parent} {hash}");
                return (d, ns, st);
            }, res =>
            {
                if (_selectedCommit != hash) return;
                var (d, ns, st) = res;
                var p = d.Out.Split('\x1f');
                _detail = new CommitDetail { Hash = hash, Body = p.Length > 1 ? p[1].Trim() : "" };
                var m = Regex.Match(st.Out, @"(\d+) insertion");
                _detail.Adds = m.Success ? int.Parse(m.Groups[1].Value) : 0;
                m = Regex.Match(st.Out, @"(\d+) deletion");
                _detail.Dels = m.Success ? int.Parse(m.Groups[1].Value) : 0;
                _commitFiles = ParseNameStatus(ns.Out, parent, hash);
                _commitFilesScroll = Vector2.zero;
                if (_commitFiles.Count > 0)
                {
                    _commitFileSel = _commitFiles[0].Path;
                    LoadDiff(_historyDiff, _commitFiles[0]);
                }
                Repaint();
            });
        }

        static List<FileChange> ParseNameStatus(string text, string oldRev, string newRev)
        {
            var list = new List<FileChange>();
            var t = (text ?? "").Split('\0');
            for (int i = 0; i < t.Length; i++)
            {
                var s = t[i].Trim('\n');
                if (s.Length == 0) continue;
                char k = s[0];
                if (k == 'R' || k == 'C')
                {
                    if (i + 2 >= t.Length) break;
                    var o = t[++i];
                    var n = t[++i];
                    list.Add(new FileChange { Path = n, OldPath = o, Kind = k == 'R' ? ChangeKind.Renamed : ChangeKind.New, OldRev = oldRev, NewRev = newRev });
                }
                else
                {
                    if (i + 1 >= t.Length) break;
                    var p = t[++i];
                    var kind = k == 'A' ? ChangeKind.New : k == 'D' ? ChangeKind.Deleted : k == 'U' ? ChangeKind.Conflicted : ChangeKind.Modified;
                    list.Add(new FileChange { Path = p, Kind = kind, OldRev = oldRev, NewRev = newRev });
                }
            }
            return list;
        }

        void SelectStash()
        {
            if (_snap?.StashHash == null) return;
            _stashSelected = true;
            _selChanges.Clear();
            _stashFiles = null;
            _stashSel = null;
            _stashScroll = Vector2.zero;
            _changesDiff.Clear();
            var h = _snap.StashHash;
            var root = _root;
            var et = _emptyTree;
            Read(() =>
            {
                var a = GitCli.Run(root, $"diff --no-color --no-ext-diff -M --name-status -z {h}^1 {h}");
                var u = GitCli.Run(root, $"ls-tree -r --name-only -z {h}^3");
                var list = ParseNameStatus(a.Out, h + "^1", h);
                if (u.Ok)
                    foreach (var p in u.Out.Split('\0'))
                        if (p.Length > 0)
                            list.Add(new FileChange { Path = p, Kind = ChangeKind.New, OldRev = et, NewRev = h + "^3" });
                return list.OrderBy(x => x.Path, StringComparer.Ordinal).ToList();
            }, list =>
            {
                if (!_stashSelected || _snap?.StashHash != h) return;
                _stashFiles = list;
                if (_stashFiles.Count > 0)
                {
                    _stashSel = _stashFiles[0].Path;
                    LoadDiff(_changesDiff, _stashFiles[0]);
                }
                Repaint();
            });
        }

        void LoadBranches()
        {
            if (_root == null) return;
            var root = _root;
            Read(() =>
            {
                var r = GitCli.Run(root, "for-each-ref --format=%(refname)%1f%(refname:short)%1f%(upstream:short)%1f%(committerdate:unix)%1f%(HEAD) refs/heads refs/remotes");
                var rl = GitCli.Run(root, "reflog show --format=%gs -n 300 HEAD");
                return (r, rl);
            }, res =>
            {
                var (refs, reflog) = res;
                var list = new List<BranchInfo>();
                foreach (var line in refs.Out.Split('\n'))
                {
                    var p = line.TrimEnd('\r').Split('\x1f');
                    if (p.Length < 5 || p[0].EndsWith("/HEAD")) continue;
                    list.Add(new BranchInfo
                    {
                        Ref = p[0],
                        Name = p[1],
                        Upstream = p[2],
                        Time = long.TryParse(p[3], out var t) ? t : 0,
                        Head = p[4].Trim() == "*",
                        Remote = p[0].StartsWith("refs/remotes/")
                    });
                }
                _branches = list;
                var recent = new List<string>();
                foreach (var l in reflog.Out.Split('\n'))
                {
                    var m = Regex.Match(l.Trim(), @"^checkout: moving from (.+) to (.+)$");
                    if (!m.Success) continue;
                    foreach (var g in new[] { m.Groups[2].Value.Trim(), m.Groups[1].Value.Trim() })
                        if (!recent.Contains(g))
                            recent.Add(g);
                    if (recent.Count > 12) break;
                }
                _recent = recent;
                if (string.IsNullOrEmpty(_defaultBranch))
                    _defaultBranch = list.Any(b => !b.Remote && b.Name == "main") ? "main" : list.Any(b => !b.Remote && b.Name == "master") ? "master" : null;
                Repaint();
            });
        }

        static bool IsImagePath(string p)
        {
            switch (Path.GetExtension(p ?? "").ToLowerInvariant())
            {
                case ".png":
                case ".jpg":
                case ".jpeg":
                case ".tga":
                case ".bmp":
                case ".gif":
                case ".psd":
                case ".tif":
                case ".tiff":
                case ".exr":
                case ".hdr":
                case ".webp":
                case ".ico":
                    return true;
                default:
                    return false;
            }
        }

        void LoadDiff(DiffView dv, FileChange f, bool keepScroll = false)
        {
            if (f == null || _root == null) return;
            bool same = dv.Change != null && dv.Change.Path == f.Path;
            var scroll = dv.Scroll;
            var mode = dv.ImageMode;
            var swipe = dv.Swipe;
            var onion = dv.Onion;
            dv.Clear();
            dv.Change = f;
            dv.Loading = true;
            dv.ImageMode = mode;
            dv.Swipe = swipe;
            dv.Onion = onion;
            if (same && keepScroll) dv.Scroll = scroll;
            var id = ++dv.Req;
            var root = _root;
            var hideWs = _hideWs;
            if (IsImagePath(f.Path))
            {
                Read(() => (OldBytes(root, f), NewBytes(root, f)), res =>
                {
                    if (id != dv.Req) return;
                    dv.Loading = false;
                    dv.SetImages(res.Item1, res.Item2);
                    Repaint();
                });
                return;
            }
            if (UnityAssetDumper.IsSerializedAsset(f.Path))
            {
                Read(() => (OldBytes(root, f), NewBytes(root, f)), res =>
                {
                    if (id != dv.Req) return;
                    if (!UnityAssetDumper.IsBinary(res.Item1) && !UnityAssetDumper.IsBinary(res.Item2))
                    {
                        Read(() => GitCli.Run(root, DiffArgs(f, hideWs)), r2 => ApplyTextDiff(dv, id, r2));
                        return;
                    }
                    string a, b;
                    try
                    {
                        a = UnityAssetDumper.Dump(res.Item1, f.OldPath ?? f.Path, "old");
                        b = UnityAssetDumper.Dump(res.Item2, f.Path, "new");
                    }
                    catch (Exception ex)
                    {
                        dv.Loading = false;
                        dv.Message = "Could not decode this asset: " + ex.Message;
                        Repaint();
                        return;
                    }
                    var args = $"diff --no-index --no-color --no-ext-diff{(hideWs ? " -w" : "")} -- {(a == null ? "/dev/null" : Q(a))} {(b == null ? "/dev/null" : Q(b))}";
                    Read(() => GitCli.Run(root, args), r2 => ApplyTextDiff(dv, id, r2));
                });
                return;
            }
            Read(() => GitCli.Run(root, DiffArgs(f, hideWs)), res => ApplyTextDiff(dv, id, res));
        }

        void ApplyTextDiff(DiffView dv, int id, GitResult res)
        {
            if (id != dv.Req) return;
            dv.Loading = false;
            if (res.Code < 0 || (res.Code > 1 && string.IsNullOrEmpty(res.Out))) dv.Message = Trim(res.Message);
            else if (res.Out.Length > 3000000) dv.PendingRaw = res.Out;
            else dv.SetText(res.Out);
            Repaint();
        }

        void ReloadDiffs()
        {
            if (_changesDiff.Change != null) LoadDiff(_changesDiff, _changesDiff.Change, true);
            if (_historyDiff.Change != null) LoadDiff(_historyDiff, _historyDiff.Change, true);
        }

        static string DiffArgs(FileChange f, bool hideWs)
        {
            var basic = "diff --no-color --no-ext-diff -M" + (hideWs ? " -w" : "");
            if (f.NewRev == null && f.Untracked) return $"{basic} --no-index -- /dev/null {Q(f.Path)}";
            var paths = f.OldPath != null && f.OldPath != f.Path ? $"{Q(f.OldPath)} {Q(f.Path)}" : Q(f.Path);
            if (f.NewRev == null) return $"{basic} {f.OldRev} -- {paths}";
            return $"{basic} {f.OldRev} {f.NewRev} -- {paths}";
        }

        static byte[] OldBytes(string root, FileChange f)
        {
            if (f.Kind == ChangeKind.New && f.OldPath == null) return null;
            var p = f.OldPath ?? f.Path;
            var r = GitCli.Run(root, $"cat-file blob {Q(f.OldRev + ":" + p)}");
            return r.Ok ? Smudge(root, r.Bytes) : null;
        }

        static byte[] NewBytes(string root, FileChange f)
        {
            if (f.Kind == ChangeKind.Deleted) return null;
            if (f.NewRev == null)
            {
                var full = Path.Combine(root, f.Path);
                return File.Exists(full) ? File.ReadAllBytes(full) : null;
            }
            var r = GitCli.Run(root, $"cat-file blob {Q(f.NewRev + ":" + f.Path)}");
            return r.Ok ? Smudge(root, r.Bytes) : null;
        }

        static byte[] Smudge(string root, byte[] b)
        {
            if (b == null || b.Length > 1024 || b.Length < 24) return b;
            var head = Encoding.ASCII.GetString(b, 0, Math.Min(b.Length, 40));
            if (!head.StartsWith("version https://git-lfs")) return b;
            var r = GitCli.Run(root, "lfs smudge", b);
            return r.Ok && r.Bytes != null && r.Bytes.Length > 0 ? r.Bytes : b;
        }

        bool SaveScenes() => EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

        static bool Confirm(string title, string msg, string ok) => EditorUtility.DisplayDialog(title, msg, ok, "Cancel");

        static void ClearTextFocus()
        {
            GUIUtility.keyboardControl = 0;
            EditorGUIUtility.editingTextField = false;
        }

        static void SplitMessage(string msg, out string summary, out string desc)
        {
            msg = (msg ?? "").Replace("\r\n", "\n").Trim();
            int i = msg.IndexOf('\n');
            summary = i < 0 ? msg : msg.Substring(0, i).Trim();
            desc = i < 0 ? "" : msg.Substring(i + 1).Trim();
        }

        internal static string SanitizeBranch(string s)
        {
            s = Regex.Replace((s ?? "").Trim(), @"[\s~^:?*\[\\\x00-\x1f\x7f]+", "-");
            s = Regex.Replace(s, @"\.{2,}", ".");
            s = s.Replace("@{", "-");
            s = s.Trim('-', '.', '/');
            if (s.EndsWith(".lock")) s = s.Substring(0, s.Length - 5);
            return s;
        }

        internal static string StripRemote(string name)
        {
            int i = name.IndexOf('/');
            return i >= 0 ? name.Substring(i + 1) : name;
        }

        internal static string Ago(long unix) => Ago(DateTimeOffset.FromUnixTimeSeconds(unix).LocalDateTime);

        internal static string Ago(DateTime t)
        {
            var d = DateTime.Now - t;
            if (d.TotalSeconds < 60) return "just now";
            if (d.TotalMinutes < 60) return Plural((int)d.TotalMinutes, "minute");
            if (d.TotalHours < 24) return Plural((int)d.TotalHours, "hour");
            if (d.TotalDays < 30) return Plural((int)d.TotalDays, "day");
            if (d.TotalDays < 365) return Plural((int)(d.TotalDays / 30), "month");
            return Plural((int)(d.TotalDays / 365), "year");
        }

        static string Plural(int n, string unit) => n == 1 ? $"1 {unit} ago" : $"{n} {unit}s ago";

        static string FormatSize(long b)
        {
            if (b < 1024) return $"{b} B";
            if (b < 1024 * 1024) return $"{b / 1024f:0.#} KB";
            return $"{b / (1024f * 1024f):0.##} MB";
        }

        string LastFetchedText(Snapshot s) => s.LastFetch == null ? "Never fetched" : "Last fetched " + Ago(s.LastFetch.Value);

        Rect PromptAnchor => new Rect(position.width / 2f - 170f, ToolbarH, 340f, 0f);

        void ShowPopupDeferred(PopupWindowContent c, Rect anchor)
        {
            _pendingPopup = c;
            _pendingRect = anchor;
            Repaint();
        }

        internal void OpenBranchPopup(bool merge)
        {
            LoadBranches();
            ShowPopupDeferred(new BranchPopup(this, merge), _branchRect);
        }

        void Fetch()
        {
            if (_snap?.Remote == null) return;
            var root = _root;
            var remote = _snap.UpstreamRemote ?? _snap.Remote;
            Write($"Fetching {remote}", () => GitCli.Run(root, $"fetch --prune {Q(remote)}"), null, true);
        }

        void Pull(string mode)
        {
            if (_snap == null || string.IsNullOrEmpty(_snap.Upstream)) return;
            if (!SaveScenes()) return;
            var root = _root;
            var remote = _snap.UpstreamRemote;
            Write($"Pulling {remote}", () =>
            {
                var m = mode;
                if (m == null)
                {
                    var c = GitCli.Run(root, "config --get pull.rebase");
                    var v = c.Out.Trim();
                    m = c.Ok && v.Length > 0 && v != "false" ? "--rebase" : "--no-rebase";
                }
                var r = GitCli.Run(root, $"pull {m}{(m == "--rebase" ? "" : " --no-edit")}");
                if (!r.Ok && (r.Out.Contains("CONFLICT") || r.Err.Contains("CONFLICT")))
                    return GitResult.Fail("There were conflicts while pulling. Resolve them in the Changes tab, then commit.");
                return r;
            }, null, true, true);
        }

        void Push(bool force)
        {
            var s = _snap;
            if (s == null || s.Remote == null || s.Detached) return;
            var target = s.UpstreamRemote ?? s.Remote;
            if (force && !Confirm("Force push", $"Are you sure you want to force push {s.Head} to {target}?\n\nThis can overwrite commits on the remote that you don't have locally.", "Force push")) return;
            var root = _root;
            string args = string.IsNullOrEmpty(s.Upstream)
                ? $"push --follow-tags --set-upstream {Q(s.Remote)} {Q(s.Head + ":" + s.Head)}"
                : $"push --follow-tags{(force ? " --force-with-lease" : "")} {Q(s.UpstreamRemote)} {Q("HEAD:refs/heads/" + s.UpstreamBranch)}";
            var label = string.IsNullOrEmpty(s.Upstream) ? $"Publishing {s.Head}" : $"Pushing to {target}";
            Write(label, () =>
            {
                var r = GitCli.Run(root, args);
                if (!r.Ok && (r.Err.Contains("[rejected]") || r.Err.Contains("non-fast-forward") || r.Err.Contains("fetch first")))
                    return GitResult.Fail($"The repository has been updated since you last pulled. Pull from {target} before pushing.");
                return r;
            }, null, true);
        }

        void Commit()
        {
            if (!CanCommit) return;
            var inc = _snap.Changes.Where(c => !_excluded.Contains(c.Path)).ToList();
            var sumText = string.IsNullOrWhiteSpace(_summary) ? DefaultSummary : _summary.Trim();
            var msg = sumText + (string.IsNullOrWhiteSpace(_description) ? "" : "\n\n" + _description.Trim()) + "\n";
            var paths = new List<string>();
            foreach (var c in inc)
            {
                paths.Add(c.Path);
                if (c.OldPath != null) paths.Add(c.OldPath);
            }
            var merging = _snap.State != null;
            var unborn = _snap.Unborn;
            var amend = _amend;
            var root = _root;
            var summary = sumText;
            Write(amend ? "Amending commit" : "Committing", () =>
            {
                GitResult r;
                if (!merging)
                {
                    r = unborn ? GitCli.Run(root, "rm --cached -r -q --ignore-unmatch -- .") : GitCli.Run(root, "reset -q");
                    if (!r.Ok) return r;
                }
                if (paths.Count > 0)
                {
                    r = GitCli.Run(root, "add -A --pathspec-from-file=- --pathspec-file-nul", GitCli.Nul(paths));
                    if (!r.Ok) return r;
                }
                r = GitCli.Run(root, "commit --cleanup=strip -F -" + (amend ? " --amend" : ""), Encoding.UTF8.GetBytes(msg));
                if (!r.Ok) return r;
                return GitResult.Success(GitCli.Run(root, "rev-parse HEAD").Out.Trim());
            }, r =>
            {
                if (!r.Ok) return;
                ClearTextFocus();
                _undoHash = r.Out;
                _undoSummary = summary;
                _summary = "";
                _description = "";
                _amend = false;
            });
        }

        void UndoCommit()
        {
            var root = _root;
            Write("Undoing commit", () =>
            {
                var m = GitCli.Run(root, "log -1 --format=%B HEAD");
                var p = GitCli.Run(root, "rev-parse --verify -q HEAD^");
                var r = p.Ok ? GitCli.Run(root, "reset --soft HEAD^") : GitCli.Run(root, "update-ref -d HEAD");
                return r.Ok ? GitResult.Success(m.Out) : r;
            }, r =>
            {
                if (!r.Ok) return;
                ClearTextFocus();
                SplitMessage(r.Out, out _summary, out _description);
                _undoHash = null;
                _tab = 0;
            });
        }

        void StartAmend()
        {
            if (_snap == null || _snap.Unborn) return;
            if (!_snap.Unpushed.Contains(_snap.Oid) && !Confirm("Amend commit", "This commit has already been pushed. Amending it will require a force push.", "Amend")) return;
            var root = _root;
            Read(() => GitCli.Run(root, "log -1 --format=%B HEAD"), r =>
            {
                ClearTextFocus();
                SplitMessage(r.Out, out _summary, out _description);
                _amend = true;
                _tab = 0;
                Repaint();
            });
        }

        void Discard(List<FileChange> files)
        {
            if (files == null || files.Count == 0 || _snap == null) return;
            var msg = files.Count == 1
                ? $"Are you sure you want to discard all changes to:\n\n{files[0].Path}"
                : $"Are you sure you want to discard all changes to {files.Count} files?";
            msg += $"\n\nChanged files will be moved to the {(IsWindows ? "Recycle Bin" : "Trash")}.";
            if (!Confirm("Confirm discard changes", msg, "Discard changes")) return;
            if (!SaveScenes()) return;
            var root = _root;
            var unborn = _snap.Unborn;
            var restore = new List<string>();
            var remove = new List<string>();
            var trash = new List<string>();
            foreach (var f in files)
            {
                switch (f.Kind)
                {
                    case ChangeKind.New:
                        remove.Add(f.Path);
                        trash.Add(f.Path);
                        break;
                    case ChangeKind.Deleted:
                        restore.Add(f.Path);
                        break;
                    case ChangeKind.Renamed:
                        remove.Add(f.Path);
                        trash.Add(f.Path);
                        if (f.OldPath != null) restore.Add(f.OldPath);
                        break;
                    default:
                        restore.Add(f.Path);
                        trash.Add(f.Path);
                        break;
                }
            }
            Write("Discarding changes", () =>
            {
                RecycleBin.Send(trash.Select(p => Path.Combine(root, p)).Where(File.Exists).ToList());
                if (remove.Count > 0)
                {
                    var r = GitCli.Run(root, "rm --cached -q --ignore-unmatch --pathspec-from-file=- --pathspec-file-nul", GitCli.Nul(remove));
                    if (!r.Ok) return r;
                }
                if (restore.Count > 0 && !unborn)
                {
                    var r = GitCli.Run(root, "restore --source=HEAD --staged --worktree --pathspec-from-file=- --pathspec-file-nul", GitCli.Nul(restore));
                    if (!r.Ok) return r;
                }
                return GitResult.Success();
            }, null, false, true);
        }

        void StashAll()
        {
            var s = _snap;
            if (s == null || s.Detached || s.Changes.Count == 0) return;
            if (s.StashHash != null && !Confirm("Overwrite stash?", $"You already have a stash on {s.Head}. Stashing again will replace it.", "Overwrite")) return;
            var root = _root;
            var oldHash = s.StashHash;
            var msg = StashMarker + "<" + s.Head + ">";
            Write("Stashing changes", () =>
            {
                var r = GitCli.Run(root, $"stash push --include-untracked -m {Q(msg)}");
                if (r.Ok && oldHash != null) DropStashByHash(root, oldHash);
                return r;
            }, null, false, true);
        }

        static void DropStashByHash(string root, string hash)
        {
            var l = GitCli.Run(root, "stash list --format=%gd%x1f%H");
            foreach (var line in l.Out.Split('\n'))
            {
                var p = line.Trim().Split('\x1f');
                if (p.Length == 2 && p[1] == hash)
                {
                    GitCli.Run(root, $"stash drop {Q(p[0])}");
                    return;
                }
            }
        }

        void RestoreStash()
        {
            if (_snap?.StashHash == null) return;
            if (!SaveScenes()) return;
            var root = _root;
            var hash = _snap.StashHash;
            Write("Restoring stash", () =>
            {
                var l = GitCli.Run(root, "stash list --format=%gd%x1f%H");
                foreach (var line in l.Out.Split('\n'))
                {
                    var p = line.Trim().Split('\x1f');
                    if (p.Length == 2 && p[1] == hash) return GitCli.Run(root, $"stash pop {Q(p[0])}");
                }
                return GitResult.Fail("Stash not found.");
            }, _ => _stashSelected = false, false, true);
        }

        void DropStash()
        {
            if (_snap?.StashHash == null) return;
            if (!Confirm("Discard stash?", "Are you sure you want to discard these stashed changes? This cannot be undone.", "Discard")) return;
            var root = _root;
            var hash = _snap.StashHash;
            Write("Discarding stash", () =>
            {
                DropStashByHash(root, hash);
                return GitResult.Success();
            }, _ => _stashSelected = false);
        }

        internal void SwitchBranch(BranchInfo b)
        {
            var s = _snap;
            if (s == null || b == null || b.Head) return;
            if (!SaveScenes()) return;
            var root = _root;
            string target, args;
            if (b.Remote)
            {
                target = StripRemote(b.Name);
                bool localExists = _branches.Any(x => !x.Remote && x.Name == target);
                args = localExists ? $"checkout {Q(target)} --" : $"checkout -b {Q(target)} --track {Q(b.Name)}";
            }
            else
            {
                target = b.Name;
                args = $"checkout {Q(target)} --";
            }
            int choice = 2;
            if (s.Changes.Count > 0 && !s.Detached)
            {
                choice = EditorUtility.DisplayDialogComplex("Switch branch", "You have changes on this branch. What would you like to do with them?", $"Leave my changes on {s.Head}", "Cancel", $"Bring my changes to {target}");
                if (choice == 1) return;
                if (choice == 0 && s.StashHash != null && !Confirm("Overwrite stash?", $"You already have a stash on {s.Head}. Stashing again will replace it.", "Overwrite")) return;
            }
            var stash = choice == 0;
            var head = s.Head;
            var oldHash = s.StashHash;
            Write($"Switching to {target}", () =>
            {
                if (stash)
                {
                    var p = GitCli.Run(root, $"stash push --include-untracked -m {Q(StashMarker + "<" + head + ">")}");
                    if (!p.Ok) return p;
                    if (oldHash != null) DropStashByHash(root, oldHash);
                }
                var r = GitCli.Run(root, args);
                if (!r.Ok && stash) GitCli.Run(root, "stash pop");
                return r;
            }, _ =>
            {
                _stashSelected = false;
                _selChanges.Clear();
            }, false, true);
        }

        internal void MergeBranch(BranchInfo b)
        {
            var s = _snap;
            if (s == null || b == null || b.Head) return;
            if (!Confirm("Merge", $"Merge {b.Name} into {CurrentBranch}?", "Create a merge commit")) return;
            if (!SaveScenes()) return;
            var root = _root;
            var name = b.Name;
            var head = CurrentBranch;
            Write($"Merging {name}", () =>
            {
                var r = GitCli.Run(root, $"merge --no-edit {Q(name)}");
                if (!r.Ok && (r.Out.Contains("CONFLICT") || r.Err.Contains("CONFLICT")))
                    return GitResult.Fail($"There are conflicts merging {name} into {head}. Resolve them in the Changes tab, then commit the merge.");
                return r;
            }, null, false, true);
        }

        internal void DeleteBranch(BranchInfo b)
        {
            if (b == null || _snap == null) return;
            if (b.Head)
            {
                EditorUtility.DisplayDialog(WindowTitle, "You can't delete the current branch.", "OK");
                return;
            }
            var root = _root;
            if (b.Remote)
            {
                var remote = _snap.Remotes.Where(rm => b.Name.StartsWith(rm + "/")).OrderByDescending(rm => rm.Length).FirstOrDefault() ?? _snap.Remote;
                if (remote == null) return;
                var name = b.Name.Substring(remote.Length + 1);
                if (!Confirm("Delete remote branch", $"Delete {b.Name} from the remote?\n\nThis action cannot be undone.", "Delete")) return;
                Write($"Deleting {b.Name}", () => GitCli.Run(root, $"push {Q(remote)} --delete {Q(name)}"), null, true);
                return;
            }
            if (!Confirm("Delete branch", $"Are you sure you want to delete the branch {b.Name}?\n\nThis action cannot be undone.", "Delete")) return;
            var n = b.Name;
            Write($"Deleting {n}", () => GitCli.Run(root, $"branch -D {Q(n)}"));
        }

        internal void PromptRename(BranchInfo b)
        {
            var root = _root;
            var old = b.Name;
            ShowPopupDeferred(new PromptPopup("Rename branch", $"Rename {old}", old, "Rename",
                n => Write($"Renaming {old}", () => GitCli.Run(root, $"branch -m {Q(old)} {Q(n)}")), SanitizeBranch), PromptAnchor);
        }

        internal void PromptNewBranch(string at = null, string initial = "")
        {
            var label = at == null ? $"Based on {(string.IsNullOrEmpty(CurrentBranch) ? "HEAD" : CurrentBranch)}" : $"Based on commit {at.Substring(0, Math.Min(7, at.Length))}";
            ShowPopupDeferred(new PromptPopup("Create a branch", label, initial, "Create branch", n => CreateBranch(n, at), SanitizeBranch), PromptAnchor);
        }

        void CreateBranch(string name, string at)
        {
            if (_branches.Any(b => !b.Remote && b.Name == name))
            {
                EditorUtility.DisplayDialog(WindowTitle, $"A branch named {name} already exists.", "OK");
                return;
            }
            var root = _root;
            Write($"Creating {name}", () => GitCli.Run(root, at == null ? $"checkout -b {Q(name)}" : $"checkout -b {Q(name)} {at}"), null, false, at != null);
        }

        void CreateTag(CommitInfo c)
        {
            var root = _root;
            var hash = c.Hash;
            ShowPopupDeferred(new PromptPopup("Create a tag", $"On commit {c.Short}", "", "Create tag",
                n => Write($"Creating tag {n}", () => GitCli.Run(root, $"tag {Q(n)} {hash}")), SanitizeBranch), PromptAnchor);
        }

        void Revert(CommitInfo c)
        {
            if (!SaveScenes()) return;
            var root = _root;
            var m = c.Parents.Length > 1 ? "-m 1 " : "";
            var hash = c.Hash;
            Write("Reverting commit", () =>
            {
                var r = GitCli.Run(root, $"revert --no-edit {m}{hash}");
                if (!r.Ok && (r.Out.Contains("CONFLICT") || r.Err.Contains("CONFLICT")))
                    return GitResult.Fail("There were conflicts while reverting. Resolve them in the Changes tab, then commit.");
                return r;
            }, null, false, true);
        }

        void ResetTo(CommitInfo c)
        {
            if (!Confirm("Reset to commit", $"Reset {CurrentBranch} to {c.Short}?\n\nCommits after this one will be removed from the branch and their changes kept as uncommitted changes.", "Reset")) return;
            var root = _root;
            var hash = c.Hash;
            Write("Resetting", () => GitCli.Run(root, $"reset --mixed {hash}"));
        }

        void CheckoutCommit(CommitInfo c)
        {
            if (!SaveScenes()) return;
            if (!Confirm("Checkout commit", $"Checking out {c.Short} will put you in a detached HEAD state.", "Checkout")) return;
            var root = _root;
            var hash = c.Hash;
            Write($"Checking out {c.Short}", () => GitCli.Run(root, $"checkout {hash}"), null, false, true);
        }

        void ResolveConflict(List<FileChange> files, string side)
        {
            var root = _root;
            var paths = files.Where(f => f.Kind == ChangeKind.Conflicted).Select(f => f.Path).ToList();
            Write("Resolving conflicts", () =>
            {
                foreach (var p in paths)
                {
                    var r = GitCli.Run(root, $"checkout {side} -- {Q(p)}");
                    if (!r.Ok) return r;
                    r = GitCli.Run(root, $"add -A -- {Q(p)}");
                    if (!r.Ok) return r;
                }
                return GitResult.Success();
            }, null, false, true);
        }

        void MarkResolved(List<FileChange> files)
        {
            var root = _root;
            var paths = files.Select(f => f.Path).ToList();
            Write("Marking resolved", () => GitCli.Run(root, "add -A --pathspec-from-file=- --pathspec-file-nul", GitCli.Nul(paths)));
        }

        void AbortState(string state)
        {
            if (!Confirm($"Abort {state}", $"Are you sure you want to abort the {state}? Any conflict resolutions will be lost.", "Abort")) return;
            var root = _root;
            Write($"Aborting {state}", () => GitCli.Run(root, $"{state} --abort"), null, false, true);
        }

        void ContinueState(string state)
        {
            var root = _root;
            Write($"Continuing {state}", () =>
            {
                var a = GitCli.Run(root, "add -A -- .");
                if (!a.Ok) return a;
                return GitCli.Run(root, $"-c core.editor=true {state} --continue");
            }, null, false, true);
        }

        void Ignore(params string[] patterns)
        {
            var gi = Path.Combine(_root, ".gitignore");
            var txt = File.Exists(gi) ? File.ReadAllText(gi) : "";
            var nl = txt.Contains("\r\n") ? "\r\n" : "\n";
            var sb = new StringBuilder();
            if (txt.Length > 0 && !txt.EndsWith("\n")) sb.Append(nl);
            foreach (var p in patterns) sb.Append(EscapeIgnore(p)).Append(nl);
            File.AppendAllText(gi, sb.ToString());
            RefreshStatus();
        }

        static string EscapeIgnore(string p)
        {
            if (p.StartsWith("*.")) return p;
            var s = Regex.Replace(p, @"([\[\]\*\?\\])", @"\$1");
            if (s.StartsWith("#") || s.StartsWith("!")) s = "\\" + s;
            return s;
        }

        string FullPath(string rel) => Path.GetFullPath(Path.Combine(_root, rel));

        string ToAssetPath(string full, bool stripMeta)
        {
            var proj = Path.GetFullPath(_projectDir).Replace('\\', '/').TrimEnd('/') + "/";
            var f = full.Replace('\\', '/');
            if (!f.StartsWith(proj, StringComparison.OrdinalIgnoreCase)) return null;
            var rel = f.Substring(proj.Length);
            if (stripMeta && rel.EndsWith(".meta")) rel = rel.Substring(0, rel.Length - 5);
            return rel.StartsWith("Assets/") || rel.StartsWith("Packages/") ? rel : null;
        }

        void OpenFile(string rel)
        {
            var full = FullPath(rel);
            var asset = ToAssetPath(full, false);
            if (asset != null && !asset.EndsWith(".meta"))
            {
                var o = AssetDatabase.LoadMainAssetAtPath(asset);
                if (o != null && AssetDatabase.OpenAsset(o)) return;
            }
            if (File.Exists(full)) EditorUtility.OpenWithDefaultApp(full);
        }

        void SelectInProject(string rel)
        {
            var asset = ToAssetPath(FullPath(rel), true);
            if (asset == null) return;
            var o = AssetDatabase.LoadMainAssetAtPath(asset);
            if (o == null) return;
            Selection.activeObject = o;
            EditorGUIUtility.PingObject(o);
        }

        void OpenTerminal()
        {
            try
            {
                if (IsWindows) Process.Start(new ProcessStartInfo("cmd.exe") { WorkingDirectory = _root, UseShellExecute = true });
                else if (IsMac) Process.Start("open", $"-a Terminal {Q(_root)}");
                else Process.Start(new ProcessStartInfo("x-terminal-emulator") { WorkingDirectory = _root, UseShellExecute = false });
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }

        void EnsureStyles()
        {
            if (_sLabel != null && _pro == EditorGUIUtility.isProSkin) return;
            _pro = EditorGUIUtility.isProSkin;
            GUIStyle S(GUIStyle b, Action<GUIStyle> f)
            {
                var s = new GUIStyle(b);
                f(s);
                return s;
            }

            var zero = new RectOffset(0, 0, 0, 0);
            _sLabel = new GUIStyle(EditorStyles.label) { padding = zero, margin = zero, alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip, wordWrap = false, richText = false, fontSize = 12 };
            _sLabel.normal.textColor = TextColor;
            _sBold = S(_sLabel, s => s.fontStyle = FontStyle.Bold);
            _sDim = S(_sLabel, s => s.normal.textColor = DimColor);
            _sDimSmall = S(_sDim, s => s.fontSize = 11);
            _sBoldSmall = S(_sBold, s => s.fontSize = 11);
            _sWhite = S(_sLabel, s => s.normal.textColor = Color.white);
            _sWhiteDim = S(_sLabel, s => s.normal.textColor = new Color(1, 1, 1, 0.75f));
            _sWhiteBold = S(_sBold, s => s.normal.textColor = Color.white);
            _sWhiteDimSmall = S(_sWhiteDim, s => s.fontSize = 11);
            _sCenter = S(_sLabel, s => s.alignment = TextAnchor.MiddleCenter);
            _sCenterBold = S(_sBold, s => s.alignment = TextAnchor.MiddleCenter);
            _sCenterDim = S(_sDim, s => s.alignment = TextAnchor.MiddleCenter);
            _sCenterWrap = S(_sDim, s =>
            {
                s.alignment = TextAnchor.UpperCenter;
                s.wordWrap = true;
            });
            _sHero = S(_sBold, s =>
            {
                s.fontSize = 18;
                s.alignment = TextAnchor.MiddleCenter;
            });
            _sTitle = S(_sBold, s =>
            {
                s.fontSize = 15;
                s.wordWrap = true;
                s.alignment = TextAnchor.UpperLeft;
            });
            _sWrapDim = S(_sDim, s =>
            {
                s.wordWrap = true;
                s.alignment = TextAnchor.UpperLeft;
            });
            _sWrapDimSmall = S(_sWrapDim, s => s.fontSize = 11);
            _sPlaceholder = S(_sLabel, s => s.normal.textColor = new Color(DimColor.r, DimColor.g, DimColor.b, 0.8f));
            _sPlaceholderTop = S(_sPlaceholder, s => s.alignment = TextAnchor.UpperLeft);
            _sField = new GUIStyle(EditorStyles.textField) { fontSize = 12, padding = new RectOffset(6, 6, 4, 4), alignment = TextAnchor.MiddleLeft, fixedHeight = 0 };
            _sArea = new GUIStyle(EditorStyles.textArea) { fontSize = 12, wordWrap = true, padding = new RectOffset(6, 6, 6, 6) };
            _sButtonText = S(_sCenterBold, s => s.normal.textColor = Color.white);
            _sBadge = S(_sCenterBold, s => s.fontSize = 10);
            _sIcon = S(_sCenterBold, s => s.fontSize = 11);
            _sTag = S(_sCenter, s => s.fontSize = 10);
            _sToolbarCaption = S(_sLabel, s =>
            {
                s.fontSize = 11;
                s.normal.textColor = new Color(0.62f, 0.66f, 0.71f);
            });
            _sToolbarTitle = S(_sBold, s =>
            {
                s.fontSize = 13;
                s.normal.textColor = Color.white;
            });
            _sToolbarIcon = S(_sCenterBold, s =>
            {
                s.fontSize = 16;
                s.normal.textColor = new Color(0.85f, 0.87f, 0.9f);
            });
            _sToolbarBadge = S(_sCenterBold, s =>
            {
                s.fontSize = 10;
                s.normal.textColor = Color.white;
            });
            _mono = EditorGUIUtility.Load("Fonts/RobotoMono/RobotoMono-Regular.ttf") as Font;
            if (_mono == null) _mono = Font.CreateDynamicFontFromOSFont(new[] { "Consolas", "Menlo", "Courier New" }, 12);
            _sMono = S(_sLabel, s =>
            {
                s.font = _mono;
                s.fontSize = 12;
                s.normal.textColor = _pro ? Color.white : Color.black;
            });
            _sMonoDim = S(_sMono, s => s.normal.textColor = DimColor);
            _sNum = S(_sMono, s =>
            {
                s.fontSize = 11;
                s.alignment = TextAnchor.MiddleRight;
                s.normal.textColor = DimColor;
            });
            _sGreen = S(_sBoldSmall, s => s.normal.textColor = GreenC);
            _sRed = S(_sBoldSmall, s => s.normal.textColor = RedC);
            _sBlueBold = S(_sCenterBold, s => s.normal.textColor = Blue);
            _charW = Mathf.Max(6f, _sMono.CalcSize(new GUIContent(new string('0', 20))).x / 20f);
        }

        void OnGUI()
        {
            EnsureStyles();
            var e = Event.current;
            if (_pendingPopup != null)
            {
                var p = _pendingPopup;
                _pendingPopup = null;
                PopupWindow.Show(_pendingRect, p);
            }
            if (e.type == EventType.MouseMove) Repaint();
            var full = new Rect(0, 0, position.width, position.height);
            if (!_initialized)
            {
                GUI.Label(full, "Loading repository…", _sCenterDim);
                return;
            }
            if (_notRepo)
            {
                DrawNotRepo(full);
                return;
            }
            HandleKeys(e);
            DrawToolbar(new Rect(0, 0, full.width, ToolbarH));
            float y = ToolbarH;
            var banner = BannerText();
            if (banner != null)
            {
                DrawBanner(new Rect(0, y, full.width, BannerH), banner);
                y += BannerH;
            }
            var body = new Rect(0, y, full.width, full.height - y);
            _sidebarW = Mathf.Clamp(_sidebarW, 220, Mathf.Max(220, body.width - 360));
            _sidebarW = Splitter(new Rect(body.x + _sidebarW - 1, body.y, 6, body.height), _sidebarW, 220, Mathf.Max(220, body.width - 360));
            var side = new Rect(body.x, body.y, _sidebarW, body.height);
            var content = new Rect(side.xMax + 1, body.y, body.width - side.width - 1, body.height);
            DrawSidebar(side);
            EditorGUI.DrawRect(new Rect(side.xMax, body.y, 1, body.height), Border);
            if (_tab == 0) DrawChangesContent(content);
            else DrawHistoryContent(content);
        }

        void DrawNotRepo(Rect r)
        {
            var c = new Rect(r.center.x - 220, r.center.y - 70, 440, 140);
            GUI.Label(new Rect(c.x, c.y, c.width, 30), _error != null ? "Git not found" : "No repository", _sHero);
            GUI.Label(new Rect(c.x, c.y + 38, c.width, 40), _error ?? "This Unity project is not inside a Git repository.", _sCenterWrap);
            if (_error == null)
            {
                if (GUI.Button(new Rect(c.center.x - 110, c.y + 88, 220, 28), "Create a repository here"))
                {
                    var d = _projectDir;
                    Write("Creating repository", () => GitCli.Run(d, "init"), _ => Init());
                }
            }
            else if (GUI.Button(new Rect(c.center.x - 60, c.y + 88, 120, 28), "Retry")) Init();
        }

        void HandleKeys(Event e)
        {
            if (e.type != EventType.KeyDown) return;
            if ((e.control || e.command) && (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) && _tab == 0)
            {
                if (CanCommit)
                {
                    e.Use();
                    Commit();
                }
                return;
            }
            if (e.keyCode == KeyCode.F5)
            {
                e.Use();
                RefreshAll();
                ReloadHistory();
                return;
            }
            if (EditorGUIUtility.editingTextField) return;
            int dir = e.keyCode == KeyCode.UpArrow ? -1 : e.keyCode == KeyCode.DownArrow ? 1 : 0;
            if (_tab == 0 && _focus == Focus.Changes && !_stashSelected && _visibleChanges.Count > 0)
            {
                if (dir != 0)
                {
                    int i = _visibleChanges.FindIndex(c => c.Path == _anchor);
                    i = Mathf.Clamp(i < 0 ? 0 : i + dir, 0, _visibleChanges.Count - 1);
                    var c = _visibleChanges[i];
                    if (!e.shift) _selChanges.Clear();
                    _selChanges.Add(c.Path);
                    _anchor = c.Path;
                    EnsureVisible(ref _changesScroll, i, RowH, _changesListRect.height);
                    OnChangesSelectionChanged();
                    e.Use();
                }
                else if (e.keyCode == KeyCode.Space && _selChanges.Count > 0)
                {
                    var sel = SelectedChanges();
                    SetIncluded(sel, sel.Any(x => _excluded.Contains(x.Path)));
                    e.Use();
                }
            }
            else if (_tab == 1 && _focus == Focus.History && dir != 0 && _visibleCommits.Count > 0)
            {
                int i = _visibleCommits.FindIndex(c => c.Hash == _selectedCommit);
                i = Mathf.Clamp(i < 0 ? 0 : i + dir, 0, _visibleCommits.Count - 1);
                if (_visibleCommits[i].Hash != _selectedCommit) SelectCommit(_visibleCommits[i]);
                EnsureVisible(ref _historyScroll, i, CommitRowH, _historyListRect.height);
                e.Use();
            }
            else if (_focus == Focus.Files && dir != 0)
            {
                bool hist = _tab == 1;
                var files = hist ? _commitFiles : _stashFiles;
                if (files == null || files.Count == 0) return;
                var sel = hist ? _commitFileSel : _stashSel;
                int i = files.FindIndex(f => f.Path == sel);
                i = Mathf.Clamp(i < 0 ? 0 : i + dir, 0, files.Count - 1);
                var f2 = files[i];
                if (hist)
                {
                    _commitFileSel = f2.Path;
                    EnsureVisible(ref _commitFilesScroll, i, RowH, _filesListH);
                    LoadDiff(_historyDiff, f2);
                }
                else
                {
                    _stashSel = f2.Path;
                    EnsureVisible(ref _stashScroll, i, RowH, _filesListH);
                    LoadDiff(_changesDiff, f2);
                }
                e.Use();
            }
        }

        static void EnsureVisible(ref Vector2 scroll, int i, float rowH, float viewH)
        {
            float top = i * rowH, bottom = top + rowH;
            if (top < scroll.y) scroll.y = top;
            else if (bottom > scroll.y + viewH) scroll.y = bottom - viewH;
        }

        static float Splitter(Rect r, float value, float min, float max)
        {
            var id = GUIUtility.GetControlID(FocusType.Passive);
            EditorGUIUtility.AddCursorRect(r, MouseCursor.ResizeHorizontal);
            var e = Event.current;
            switch (e.GetTypeForControl(id))
            {
                case EventType.MouseDown:
                    if (e.button == 0 && r.Contains(e.mousePosition))
                    {
                        GUIUtility.hotControl = id;
                        e.Use();
                    }
                    break;
                case EventType.MouseDrag:
                    if (GUIUtility.hotControl == id)
                    {
                        value = Mathf.Clamp(value + e.delta.x, min, max);
                        e.Use();
                    }
                    break;
                case EventType.MouseUp:
                    if (GUIUtility.hotControl == id)
                    {
                        GUIUtility.hotControl = 0;
                        e.Use();
                    }
                    break;
            }
            return value;
        }

        static void DrawCaret(Rect r, Color c)
        {
            if (Event.current.type != EventType.Repaint) return;
            var old = Handles.color;
            Handles.color = c;
            Handles.DrawAAConvexPolygon(new Vector3(r.x, r.y), new Vector3(r.xMax, r.y), new Vector3(r.center.x, r.yMax));
            Handles.color = old;
        }

        internal static void DrawCheck(Rect r, Color c)
        {
            if (Event.current.type != EventType.Repaint) return;
            var old = Handles.color;
            Handles.color = c;
            Handles.DrawAAPolyLine(2.5f, new Vector3(r.x, r.center.y), new Vector3(r.x + r.width * 0.38f, r.yMax - 1), new Vector3(r.xMax, r.y + 1));
            Handles.color = old;
        }

        static void DrawSync(Rect r, Color c)
        {
            if (Event.current.type != EventType.Repaint) return;
            var ctr = r.center;
            float rad = Mathf.Min(r.width, r.height) * 0.4f;
            var pts = new Vector3[20];
            for (int i = 0; i < 20; i++)
            {
                float a = Mathf.Deg2Rad * (40f + i * 14f);
                pts[i] = new Vector3(ctr.x + Mathf.Cos(a) * rad, ctr.y + Mathf.Sin(a) * rad);
            }
            var old = Handles.color;
            Handles.color = c;
            Handles.DrawAAPolyLine(2f, pts);
            float ea = Mathf.Deg2Rad * 306f;
            var end = pts[19];
            var tan = new Vector3(-Mathf.Sin(ea), Mathf.Cos(ea));
            var nrm = new Vector3(Mathf.Cos(ea), Mathf.Sin(ea));
            Handles.DrawAAConvexPolygon(end + tan * 3.5f, end + nrm * 3.5f, end - nrm * 3.5f);
            Handles.color = old;
        }

        void DrawFunnel(Rect r, Color c)
        {
            if (Event.current.type != EventType.Repaint) return;
            var old = Handles.color;
            Handles.color = c;
            Handles.DrawAAConvexPolygon(new Vector3(r.x, r.y), new Vector3(r.xMax, r.y), new Vector3(r.center.x, r.y + r.height * 0.55f));
            Handles.color = old;
            EditorGUI.DrawRect(new Rect(r.center.x - 1.5f, r.y + r.height * 0.45f, 3, r.height * 0.55f), c);
        }

        void Placeholder(Rect r, string value, string text, GUIStyle style = null)
        {
            if (Event.current.type == EventType.Repaint && string.IsNullOrEmpty(value)) GUI.Label(r, text, style ?? _sPlaceholder);
        }

        bool ToolbarButton(Rect r, string caption, string title, bool caret, Icon icon, bool enabled, string badge = null)
        {
            var e = Event.current;
            bool hover = enabled && r.Contains(e.mousePosition);
            if (e.type == EventType.Repaint)
            {
                if (hover) EditorGUI.DrawRect(r, ToolbarHover);
                EditorGUI.DrawRect(new Rect(r.xMax - 1, r.y, 1, r.height), ToolbarDivider);
                float x = r.x + 12;
                var iconColor = enabled ? new Color(0.85f, 0.87f, 0.9f) : new Color(0.5f, 0.52f, 0.55f);
                if (icon != Icon.None)
                {
                    var ir = new Rect(x, r.center.y - 9, 18, 18);
                    if (icon == Icon.Sync) DrawSync(ir, iconColor);
                    else GUI.Label(ir, icon == Icon.Up ? "↑" : "↓", _sToolbarIcon);
                    x += 28;
                }
                if (title != null)
                {
                    float avail = r.xMax - x - (caret ? 28 : 10);
                    GUI.Label(new Rect(x, r.y + 9, avail, 16), caption, _sToolbarCaption);
                    var tr = new Rect(x, r.y + 25, avail, 18);
                    GUI.Label(tr, title, _sToolbarTitle);
                    if (!string.IsNullOrEmpty(badge))
                    {
                        var tw = _sToolbarTitle.CalcSize(new GUIContent(title)).x;
                        var bw = _sToolbarBadge.CalcSize(new GUIContent(badge)).x + 12;
                        var br = new Rect(Mathf.Min(x + tw + 8, r.xMax - bw - 6), r.y + 26, bw, 16);
                        GUI.DrawTexture(br, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, new Color(1, 1, 1, 0.18f), 0, 8);
                        GUI.Label(br, badge, _sToolbarBadge);
                    }
                }
                if (caret) DrawCaret(title == null ? new Rect(r.center.x - 5, r.center.y - 3, 10, 6) : new Rect(r.xMax - 22, r.center.y - 3, 10, 6), iconColor);
            }
            if (enabled) EditorGUIUtility.AddCursorRect(r, MouseCursor.Link);
            if (enabled && e.type == EventType.MouseDown && e.button == 0 && r.Contains(e.mousePosition))
            {
                e.Use();
                return true;
            }
            return false;
        }

        void DrawToolbar(Rect r)
        {
            EditorGUI.DrawRect(r, ToolbarBg);
            float w1 = Mathf.Min(260, r.width * 0.3f), w2 = Mathf.Min(260, r.width * 0.3f), w3 = Mathf.Min(320, r.width * 0.36f);
            _repoRect = new Rect(r.x, r.y, w1, r.height);
            _branchRect = new Rect(_repoRect.xMax, r.y, w2, r.height);
            var remoteRect = new Rect(_branchRect.xMax, r.y, w3, r.height);
            var repoName = string.IsNullOrEmpty(_root) ? "" : Path.GetFileName(_root.TrimEnd('/', '\\'));
            if (ToolbarButton(_repoRect, "Current repository", repoName, true, Icon.None, true)) RepoMenu();
            string branchCaption = _snap != null && _snap.Detached ? "Detached HEAD" : "Current branch";
            string branchTitle = _snap == null ? "…" : _snap.Detached ? (_snap.Oid ?? "").Substring(0, Math.Min(7, (_snap.Oid ?? "").Length)) : _snap.Head;
            if (ToolbarButton(_branchRect, branchCaption, branchTitle, true, Icon.None, _snap != null)) OpenBranchPopup(false);
            DrawRemoteButton(remoteRect);
        }

        void DrawRemoteButton(Rect r)
        {
            var s = _snap;
            var main = new Rect(r.x, r.y, r.width - 30, r.height);
            var drop = new Rect(main.xMax, r.y, 30, r.height);
            string caption, title, badge = null;
            var icon = Icon.Sync;
            bool enabled = s != null && s.Remote != null && !_networkBusy;
            Action act = null;
            if (_networkBusy)
            {
                title = _busyLabel ?? "Working";
                caption = "Hang on…";
                enabled = false;
            }
            else if (s == null || s.Remote == null)
            {
                title = "Fetch origin";
                caption = "No remote configured";
                enabled = false;
            }
            else if (s.Detached)
            {
                title = "Fetch " + s.Remote;
                caption = LastFetchedText(s);
                act = Fetch;
            }
            else if (string.IsNullOrEmpty(s.Upstream))
            {
                title = "Publish branch";
                caption = "Publish this branch to " + s.Remote;
                icon = Icon.Up;
                act = () => Push(false);
            }
            else if (s.Behind > 0)
            {
                title = "Pull " + s.UpstreamRemote;
                caption = LastFetchedText(s);
                icon = Icon.Down;
                badge = s.Ahead > 0 ? $"{s.Behind}↓ {s.Ahead}↑" : $"{s.Behind}↓";
                act = () => Pull(null);
            }
            else if (s.Ahead > 0)
            {
                title = "Push " + s.UpstreamRemote;
                caption = LastFetchedText(s);
                icon = Icon.Up;
                badge = $"{s.Ahead}↑";
                act = () => Push(false);
            }
            else
            {
                title = "Fetch " + s.UpstreamRemote;
                caption = LastFetchedText(s);
                act = Fetch;
            }
            if (ToolbarButton(main, caption, title, false, icon, enabled, badge)) act?.Invoke();
            if (ToolbarButton(drop, null, null, true, Icon.None, s != null && s.Remote != null && !_networkBusy)) RemoteMenu(drop);
            if (_networkBusy && Event.current.type == EventType.Repaint)
            {
                float t = (float)(EditorApplication.timeSinceStartup % 1.2 / 1.2);
                EditorGUI.DrawRect(new Rect(main.x + (main.width - 60) * t, main.yMax - 3, 60, 3), Blue);
            }
        }

        void RemoteMenu(Rect r)
        {
            var s = _snap;
            var m = new GenericMenu();
            bool up = s != null && !string.IsNullOrEmpty(s.Upstream);
            m.AddItem(new GUIContent("Fetch"), false, Fetch);
            if (up)
            {
                m.AddItem(new GUIContent("Pull"), false, () => Pull(null));
                m.AddItem(new GUIContent("Pull (rebase)"), false, () => Pull("--rebase"));
                m.AddItem(new GUIContent("Pull (fast-forward only)"), false, () => Pull("--ff-only"));
            }
            else
            {
                m.AddDisabledItem(new GUIContent("Pull"));
            }
            m.AddSeparator("");
            if (s != null && !s.Detached)
            {
                m.AddItem(new GUIContent(up ? "Push" : "Publish branch"), false, () => Push(false));
                if (up) m.AddItem(new GUIContent("Force push…"), false, () => Push(true));
            }
            m.DropDown(r);
        }

        void RepoMenu()
        {
            var m = new GenericMenu();
            bool changes = _snap != null && _snap.Changes.Count > 0;
            m.AddItem(new GUIContent(RevealLabel), false, () => EditorUtility.OpenWithDefaultApp(_root));
            m.AddItem(new GUIContent(IsWindows ? "Open in Command Prompt" : "Open in Terminal"), false, OpenTerminal);
            m.AddItem(new GUIContent("Open .gitignore"), false, () =>
            {
                var gi = Path.Combine(_root, ".gitignore");
                if (!File.Exists(gi)) File.WriteAllText(gi, "");
                EditorUtility.OpenWithDefaultApp(gi);
            });
            m.AddItem(new GUIContent("Copy repository path"), false, () => EditorGUIUtility.systemCopyBuffer = _root.Replace('/', Path.DirectorySeparatorChar));
            m.AddSeparator("");
            if (changes && _snap != null && !_snap.Detached) m.AddItem(new GUIContent("Stash all changes"), false, StashAll);
            else m.AddDisabledItem(new GUIContent("Stash all changes"));
            if (changes) m.AddItem(new GUIContent("Discard all changes…"), false, () => Discard(_snap.Changes.ToList()));
            else m.AddDisabledItem(new GUIContent("Discard all changes…"));
            m.AddSeparator("");
            m.AddItem(new GUIContent("Create branch…"), false, () => PromptNewBranch());
            m.AddItem(new GUIContent("Merge into current branch…"), false, () => OpenBranchPopup(true));
            m.AddSeparator("");
            m.AddItem(new GUIContent("Refresh"), false, () =>
            {
                RefreshAll();
                ReloadHistory();
            });
            m.DropDown(_repoRect);
        }

        string BannerText()
        {
            var s = _snap;
            if (s == null) return null;
            if (s.Error != null) return s.Error;
            switch (s.State)
            {
                case "merge":
                    return s.Conflicts > 0 ? $"Merge in progress — {s.Conflicts} conflicted file{(s.Conflicts == 1 ? "" : "s")} to resolve" : "Merge in progress — all conflicts resolved. Commit to finish the merge.";
                case "rebase":
                    return s.Conflicts > 0 ? $"Rebase in progress — {s.Conflicts} conflicted file{(s.Conflicts == 1 ? "" : "s")} to resolve" : "Rebase in progress — continue when ready.";
                case "cherry-pick":
                    return "Cherry-pick in progress";
                case "revert":
                    return s.Conflicts > 0 ? $"Revert in progress — {s.Conflicts} conflicted file{(s.Conflicts == 1 ? "" : "s")} to resolve" : "Revert in progress — commit to finish.";
            }
            if (s.Detached) return "You are in a detached HEAD state. Create a branch or switch to one to keep your work.";
            return null;
        }

        void DrawBanner(Rect r, string text)
        {
            EditorGUI.DrawRect(r, BannerBg);
            EditorGUI.DrawRect(new Rect(r.x, r.yMax - 1, r.width, 1), Border);
            GUI.Label(new Rect(r.x + 14, r.y, r.width - 300, r.height), text, _sBold);
            float x = r.xMax - 10;

            bool Btn(string label)
            {
                const float w = 130;
                x -= w;
                var rr = new Rect(x, r.y + 5, w, r.height - 10);
                x -= 6;
                return GUI.Button(rr, label);
            }

            var s = _snap;
            switch (s.State)
            {
                case "merge":
                    if (Btn("Abort merge")) AbortState("merge");
                    break;
                case "rebase":
                    if (Btn("Abort rebase")) AbortState("rebase");
                    if (s.Conflicts == 0 && Btn("Continue rebase")) ContinueState("rebase");
                    break;
                case "cherry-pick":
                    if (Btn("Abort cherry-pick")) AbortState("cherry-pick");
                    if (s.Conflicts == 0 && Btn("Continue")) ContinueState("cherry-pick");
                    break;
                case "revert":
                    if (Btn("Abort revert")) AbortState("revert");
                    if (s.Conflicts == 0 && Btn("Continue")) ContinueState("revert");
                    break;
                default:
                    if (s.Detached && s.Error == null && Btn("Create branch")) PromptNewBranch();
                    break;
            }
        }

        void DrawSidebar(Rect r)
        {
            EditorGUI.DrawRect(r, ListBg);
            var tabs = new Rect(r.x, r.y, r.width, TabH);
            EditorGUI.DrawRect(tabs, HeaderBg);
            EditorGUI.DrawRect(new Rect(tabs.x, tabs.yMax - 1, tabs.width, 1), Border);
            var a = new Rect(tabs.x, tabs.y, tabs.width / 2f, tabs.height);
            var b = new Rect(a.xMax, tabs.y, tabs.width - a.width, tabs.height);
            DrawTab(a, "Changes", _snap?.Changes.Count ?? 0, 0);
            DrawTab(b, "History", 0, 1);
            var rest = new Rect(r.x, tabs.yMax, r.width, r.height - TabH);
            if (_tab == 0) DrawChangesSidebar(rest);
            else DrawHistorySidebar(rest);
        }

        void DrawTab(Rect r, string label, int count, int idx)
        {
            var e = Event.current;
            bool sel = _tab == idx;
            if (e.type == EventType.Repaint)
            {
                if (!sel && r.Contains(e.mousePosition)) EditorGUI.DrawRect(r, Hover);
                if (sel) EditorGUI.DrawRect(new Rect(r.x, r.yMax - 3, r.width, 3), Blue);
                var st = sel ? _sCenterBold : _sCenter;
                float lw = st.CalcSize(new GUIContent(label)).x;
                float bw = count > 0 ? _sBadge.CalcSize(new GUIContent(count.ToString())).x + 12 : 0;
                float x = r.center.x - (lw + (bw > 0 ? bw + 6 : 0)) / 2f;
                GUI.Label(new Rect(x, r.y, lw, r.height), label, st);
                if (bw > 0)
                {
                    var br = new Rect(x + lw + 6, r.center.y - 8, bw, 16);
                    GUI.DrawTexture(br, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, BadgeBg, 0, 8);
                    GUI.Label(br, count.ToString(), _sBadge);
                }
            }
            if (e.type == EventType.MouseDown && e.button == 0 && r.Contains(e.mousePosition))
            {
                _tab = idx;
                GUI.FocusControl(null);
                if (idx == 1)
                {
                    if (_commits.Count == 0) ReloadHistory();
                    else if (_selectedCommit == null) SelectCommit(_commits[0]);
                }
                e.Use();
            }
        }

        void DrawChangesSidebar(Rect r)
        {
            float commitH = _amend ? 200f : 176f;
            float undoH = _undoHash != null ? 44f : 0f;
            float stashH = _snap?.StashHash != null ? 34f : 0f;
            float listH = Mathf.Max(0, r.height - FilterH - HeaderRowH - commitH - undoH - stashH);
            var filter = new Rect(r.x, r.y, r.width, FilterH);
            var header = new Rect(r.x, filter.yMax, r.width, HeaderRowH);
            var list = new Rect(r.x, header.yMax, r.width, listH);
            var stash = new Rect(r.x, list.yMax, r.width, stashH);
            var undo = new Rect(r.x, stash.yMax, r.width, undoH);
            var commit = new Rect(r.x, undo.yMax, r.width, commitH);
            DrawChangesFilter(filter);
            DrawChangesHeader(header);
            DrawChangesList(list);
            if (stashH > 0) DrawStashRow(stash);
            if (undoH > 0) DrawUndoBar(undo);
            DrawCommitArea(commit);
        }

        void DrawChangesFilter(Rect r)
        {
            EditorGUI.DrawRect(new Rect(r.x, r.yMax - 1, r.width, 1), Border);
            var fr = new Rect(r.x + 8, r.y + 8, r.width - 16 - 32, 18);
            EditorGUI.BeginChangeCheck();
            _changesFilter = _changesSearch.OnGUI(fr, _changesFilter);
            if (EditorGUI.EndChangeCheck()) RebuildVisibleChanges();
            Placeholder(new Rect(fr.x + 18, fr.y, fr.width - 36, fr.height), _changesFilter, "Filter");
            var fb = new Rect(fr.xMax + 6, r.y + 6, 26, 22);
            bool active = _fIncluded || _fExcluded || _fNew || _fModified || _fDeleted;
            if (GUI.Button(fb, GUIContent.none, EditorStyles.miniButton)) FilterMenu(fb);
            DrawFunnel(new Rect(fb.x + 7, fb.y + 5, 12, 12), active ? Blue : TextColor);
        }

        void FilterMenu(Rect r)
        {
            var m = new GenericMenu();
            m.AddItem(new GUIContent("Included in commit"), _fIncluded, () =>
            {
                _fIncluded = !_fIncluded;
                if (_fIncluded) _fExcluded = false;
                RebuildVisibleChanges();
            });
            m.AddItem(new GUIContent("Excluded from commit"), _fExcluded, () =>
            {
                _fExcluded = !_fExcluded;
                if (_fExcluded) _fIncluded = false;
                RebuildVisibleChanges();
            });
            m.AddSeparator("");
            m.AddItem(new GUIContent("New files"), _fNew, () =>
            {
                _fNew = !_fNew;
                RebuildVisibleChanges();
            });
            m.AddItem(new GUIContent("Modified files"), _fModified, () =>
            {
                _fModified = !_fModified;
                RebuildVisibleChanges();
            });
            m.AddItem(new GUIContent("Deleted files"), _fDeleted, () =>
            {
                _fDeleted = !_fDeleted;
                RebuildVisibleChanges();
            });
            m.AddSeparator("");
            m.AddItem(new GUIContent("Clear filters"), false, () =>
            {
                _fIncluded = _fExcluded = _fNew = _fModified = _fDeleted = false;
                _changesFilter = "";
                RebuildVisibleChanges();
            });
            m.DropDown(r);
        }

        void DrawChangesHeader(Rect r)
        {
            var e = Event.current;
            EditorGUI.DrawRect(r, HeaderBg);
            EditorGUI.DrawRect(new Rect(r.x, r.yMax - 1, r.width, 1), Border);
            int total = _snap?.Changes.Count ?? 0;
            int inc = _visibleChanges.Count(c => !_excluded.Contains(c.Path));
            bool all = _visibleChanges.Count > 0 && inc == _visibleChanges.Count;
            var cb = new Rect(r.x + 10, r.y + (r.height - 16) / 2f, 16, 16);
            using (new EditorGUI.DisabledScope(_visibleChanges.Count == 0))
            {
                EditorGUI.showMixedValue = inc > 0 && !all;
                EditorGUI.BeginChangeCheck();
                var v = EditorGUI.Toggle(cb, all);
                bool changed = EditorGUI.EndChangeCheck();
                EditorGUI.showMixedValue = false;
                if (changed) SetIncluded(_visibleChanges, v);
            }
            var label = _visibleChanges.Count != total ? $"{_visibleChanges.Count} of {total} changed files" : $"{total} changed file{(total == 1 ? "" : "s")}";
            GUI.Label(new Rect(cb.xMax + 10, r.y, r.width - 50, r.height), label, _sBold);
            if (e.type == EventType.MouseDown && e.button == 1 && r.Contains(e.mousePosition))
            {
                e.Use();
                var m = new GenericMenu();
                if (total > 0)
                {
                    m.AddItem(new GUIContent("Include all"), false, () => SetIncluded(_snap.Changes, true));
                    m.AddItem(new GUIContent("Exclude all"), false, () => SetIncluded(_snap.Changes, false));
                    m.AddSeparator("");
                    if (!_snap.Detached) m.AddItem(new GUIContent("Stash all changes"), false, StashAll);
                    m.AddItem(new GUIContent("Discard all changes…"), false, () => Discard(_snap.Changes.ToList()));
                }
                else m.AddDisabledItem(new GUIContent("No changes"));
                m.ShowAsContext();
            }
        }

        void RowBackground(Rect r, bool sel, bool focused)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (sel) EditorGUI.DrawRect(r, focused ? Blue : SelUnfocused);
            else if (r.Contains(Event.current.mousePosition)) EditorGUI.DrawRect(r, Hover);
        }

        void DrawChangesList(Rect r)
        {
            _changesListRect = r;
            int n = _visibleChanges.Count;
            if (r.height <= 0) return;
            if (n == 0)
            {
                if (_snap != null && _snap.Changes.Count > 0) GUI.Label(r, "No files match your filter", _sCenterDim);
                return;
            }
            var view = new Rect(0, 0, r.width - (n * RowH > r.height ? 14 : 0), n * RowH);
            _changesScroll = GUI.BeginScrollView(r, _changesScroll, view);
            int first = Mathf.Max(0, (int)(_changesScroll.y / RowH));
            int last = Mathf.Min(n - 1, (int)((_changesScroll.y + r.height) / RowH) + 1);
            bool focused = _focus == Focus.Changes && focusedWindow == this && !_stashSelected;
            for (int i = first; i <= last; i++)
            {
                var c = _visibleChanges[i];
                var row = new Rect(0, i * RowH, view.width, RowH);
                bool sel = !_stashSelected && _selChanges.Contains(c.Path);
                DrawChangeRow(row, c, sel, focused, i);
            }
            GUI.EndScrollView();
        }

        void DrawChangeRow(Rect row, FileChange c, bool sel, bool focused, int index)
        {
            var e = Event.current;
            RowBackground(row, sel, focused);
            var cb = new Rect(row.x + 10, row.y + (row.height - 16) / 2f, 16, 16);
            bool inc = !_excluded.Contains(c.Path);
            EditorGUI.BeginChangeCheck();
            var ninc = EditorGUI.Toggle(cb, inc);
            if (EditorGUI.EndChangeCheck())
            {
                if (sel && _selChanges.Count > 1) SetIncluded(SelectedChanges(), ninc);
                else SetIncluded(new[] { c }, ninc);
            }
            var icon = new Rect(row.xMax - 26, row.y + (row.height - 14) / 2f, 14, 14);
            DrawPath(new Rect(cb.xMax + 8, row.y, icon.x - cb.xMax - 14, row.height), c.Path, c.Kind == ChangeKind.Renamed ? c.OldPath : null, sel && focused);
            DrawStatusIcon(icon, c.Kind, sel && focused);
            if (e.type == EventType.MouseDown && row.Contains(e.mousePosition))
            {
                _focus = Focus.Changes;
                GUI.FocusControl(null);
                if (e.button == 0)
                {
                    _stashSelected = false;
                    ClickSelect(index, e);
                    OnChangesSelectionChanged();
                    if (e.clickCount == 2) OpenFile(c.Path);
                    e.Use();
                }
                else if (e.button == 1)
                {
                    if (!_selChanges.Contains(c.Path) || _stashSelected)
                    {
                        _stashSelected = false;
                        _selChanges.Clear();
                        _selChanges.Add(c.Path);
                        _anchor = c.Path;
                        OnChangesSelectionChanged();
                    }
                    e.Use();
                    ChangesContextMenu();
                }
            }
        }

        void ClickSelect(int index, Event e)
        {
            var k = _visibleChanges[index].Path;
            bool ctrl = e.control || e.command;
            if (e.shift && _anchor != null)
            {
                int a = _visibleChanges.FindIndex(x => x.Path == _anchor);
                if (a < 0) a = index;
                if (!ctrl) _selChanges.Clear();
                for (int i = Mathf.Min(a, index); i <= Mathf.Max(a, index); i++) _selChanges.Add(_visibleChanges[i].Path);
            }
            else if (ctrl)
            {
                if (!_selChanges.Add(k)) _selChanges.Remove(k);
                _anchor = k;
            }
            else
            {
                _selChanges.Clear();
                _selChanges.Add(k);
                _anchor = k;
            }
        }

        void DrawPath(Rect r, string path, string oldPath, bool white)
        {
            if (Event.current.type != EventType.Repaint || r.width <= 0) return;
            var text = oldPath != null ? oldPath + " → " + path : path;
            var nameStyle = white ? _sWhite : _sLabel;
            var dirStyle = white ? _sWhiteDim : _sDim;
            var shown = Ellipsize(text, r.width, nameStyle);
            int idx = shown.LastIndexOf('/');
            if (idx >= 0)
            {
                var dir = shown.Substring(0, idx + 1);
                var dw = dirStyle.CalcSize(new GUIContent(dir)).x;
                GUI.Label(new Rect(r.x, r.y, dw, r.height), dir, dirStyle);
                GUI.Label(new Rect(r.x + dw, r.y, Mathf.Max(0, r.width - dw), r.height), shown.Substring(idx + 1), nameStyle);
            }
            else GUI.Label(r, shown, nameStyle);
        }

        static string Ellipsize(string s, float w, GUIStyle st)
        {
            if (st.CalcSize(new GUIContent(s)).x <= w) return s;
            int lo = 0, hi = s.Length;
            while (lo < hi)
            {
                int mid = (lo + hi) / 2;
                if (st.CalcSize(new GUIContent("…" + s.Substring(mid))).x <= w) hi = mid;
                else lo = mid + 1;
            }
            return "…" + s.Substring(lo);
        }

        void DrawStatusIcon(Rect r, ChangeKind k, bool white = false)
        {
            if (Event.current.type != EventType.Repaint) return;
            Color c;
            string g;
            switch (k)
            {
                case ChangeKind.New:
                    c = GreenC;
                    g = "+";
                    break;
                case ChangeKind.Deleted:
                    c = RedC;
                    g = "−";
                    break;
                case ChangeKind.Renamed:
                    c = Blue;
                    g = "→";
                    break;
                case ChangeKind.Conflicted:
                    c = OrangeC;
                    g = "!";
                    break;
                default:
                    c = YellowC;
                    g = "•";
                    break;
            }
            if (white) c = Color.white;
            GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, c, 1.5f, 3f);
            var prev = _sIcon.normal.textColor;
            _sIcon.normal.textColor = c;
            GUI.Label(r, g, _sIcon);
            _sIcon.normal.textColor = prev;
        }

        void DrawStashRow(Rect r)
        {
            var e = Event.current;
            bool sel = _stashSelected;
            bool focused = focusedWindow == this;
            if (e.type == EventType.Repaint)
            {
                if (sel) EditorGUI.DrawRect(r, focused ? Blue : SelUnfocused);
                else if (r.Contains(e.mousePosition)) EditorGUI.DrawRect(r, Hover);
                EditorGUI.DrawRect(new Rect(r.x, r.y, r.width, 1), Border);
            }
            GUI.Label(new Rect(r.x + 14, r.y, r.width - 28, r.height), "Stashed Changes", sel && focused ? _sWhiteBold : _sBold);
            if (e.type == EventType.MouseDown && e.button == 0 && r.Contains(e.mousePosition))
            {
                _focus = Focus.Files;
                GUI.FocusControl(null);
                SelectStash();
                e.Use();
            }
        }

        void DrawUndoBar(Rect r)
        {
            EditorGUI.DrawRect(r, HeaderBg);
            EditorGUI.DrawRect(new Rect(r.x, r.y, r.width, 1), Border);
            GUI.Label(new Rect(r.x + 12, r.y + 5, r.width - 100, 16), "Committed just now", _sDimSmall);
            GUI.Label(new Rect(r.x + 12, r.y + 21, r.width - 100, 18), _undoSummary ?? "", _sBold);
            using (new EditorGUI.DisabledScope(_busyWrites > 0))
                if (GUI.Button(new Rect(r.xMax - 76, r.y + 10, 64, 24), "Undo"))
                    UndoCommit();
        }

        string CommitLabel()
        {
            if (_snap == null) return "Commit";
            var branch = _snap.Detached ? "detached HEAD" : _snap.Head;
            if (_snap.State == "merge") return "Commit merge";
            if (_amend) return "Amend last commit";
            int n = IncludedCount;
            return n == 0 ? $"Commit to {branch}" : $"Commit {n} file{(n == 1 ? "" : "s")} to {branch}";
        }

        void DrawCommitArea(Rect r)
        {
            EditorGUI.DrawRect(new Rect(r.x, r.y, r.width, 1), Border);
            float x = r.x + 10, w = r.width - 20, y = r.y + 10;
            if (_amend)
            {
                GUI.Label(new Rect(x, y, w - 70, 20), "Amending last commit", _sBold);
                if (GUI.Button(new Rect(x + w - 64, y + 1, 64, 18), "Cancel", EditorStyles.miniButton))
                {
                    _amend = false;
                    _summary = "";
                    _description = "";
                    GUI.FocusControl(null);
                }
                y += 24;
            }
            var sr = new Rect(x, y, w, 26);
            GUI.SetNextControlName("cpi_summary");
            _summary = EditorGUI.TextField(sr, _summary, _sField);
            Placeholder(new Rect(sr.x + 7, sr.y, sr.width - 14, sr.height), _summary, DefaultSummary ?? "Summary (required)");
            y += 32;
            var dr = new Rect(x, y, w, 80);
            _description = EditorGUI.TextArea(dr, _description, _sArea);
            Placeholder(new Rect(dr.x + 7, dr.y + 6, dr.width - 14, 18), _description, "Description", _sPlaceholderTop);
            y += 88;
            if (BlueButton(new Rect(x, y, w, 32), CommitLabel(), CanCommit)) Commit();
        }

        bool BlueButton(Rect r, string text, bool enabled)
        {
            var e = Event.current;
            bool hover = enabled && r.Contains(e.mousePosition);
            if (e.type == EventType.Repaint)
            {
                var c = enabled ? (hover ? BlueHover : Blue) : new Color(Blue.r, Blue.g, Blue.b, 0.45f);
                GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, c, 0, 5);
                GUI.Label(r, text, _sButtonText);
            }
            if (enabled) EditorGUIUtility.AddCursorRect(r, MouseCursor.Link);
            if (enabled && e.type == EventType.MouseDown && e.button == 0 && r.Contains(e.mousePosition))
            {
                e.Use();
                return true;
            }
            return false;
        }

        void ChangesContextMenu()
        {
            var files = SelectedChanges();
            if (files.Count == 0) return;
            var m = new GenericMenu();
            bool one = files.Count == 1;
            var f = files[0];
            if (files.Any(x => x.Kind == ChangeKind.Conflicted))
            {
                m.AddItem(new GUIContent("Use our version (current branch)"), false, () => ResolveConflict(files, "--ours"));
                m.AddItem(new GUIContent("Use their version (incoming branch)"), false, () => ResolveConflict(files, "--theirs"));
                m.AddItem(new GUIContent("Mark as resolved"), false, () => MarkResolved(files.Where(x => x.Kind == ChangeKind.Conflicted).ToList()));
                m.AddSeparator("");
            }
            m.AddItem(new GUIContent(one ? "Discard changes…" : $"Discard {files.Count} selected changes…"), false, () => Discard(files));
            m.AddSeparator("");
            if (one)
            {
                m.AddItem(new GUIContent("Ignore file (add to .gitignore)"), false, () => Ignore(f.Path));
                var ext = Path.GetExtension(f.Path);
                if (!string.IsNullOrEmpty(ext)) m.AddItem(new GUIContent($"Ignore all {ext} files (add to .gitignore)"), false, () => Ignore("*" + ext));
            }
            else
            {
                m.AddItem(new GUIContent($"Ignore {files.Count} selected files (add to .gitignore)"), false, () => Ignore(files.Select(x => x.Path).ToArray()));
            }
            m.AddSeparator("");
            m.AddItem(new GUIContent(one ? "Include in commit" : "Include selected in commit"), false, () => SetIncluded(files, true));
            m.AddItem(new GUIContent(one ? "Exclude from commit" : "Exclude selected from commit"), false, () => SetIncluded(files, false));
            m.AddSeparator("");
            m.AddItem(new GUIContent("Copy file path"), false, () => EditorGUIUtility.systemCopyBuffer = string.Join("\n", files.Select(x => FullPath(x.Path).Replace('/', Path.DirectorySeparatorChar))));
            m.AddItem(new GUIContent("Copy relative file path"), false, () => EditorGUIUtility.systemCopyBuffer = string.Join("\n", files.Select(x => x.Path)));
            if (one)
            {
                var full = FullPath(f.Path);
                if (File.Exists(full))
                {
                    m.AddSeparator("");
                    m.AddItem(new GUIContent(RevealLabel), false, () => EditorUtility.RevealInFinder(full));
                    m.AddItem(new GUIContent("Open with default program"), false, () => EditorUtility.OpenWithDefaultApp(full));
                    if (ToAssetPath(full, true) != null) m.AddItem(new GUIContent("Select in Project window"), false, () => SelectInProject(f.Path));
                }
            }
            m.ShowAsContext();
        }

        void FileContextMenu(FileChange f)
        {
            var m = new GenericMenu();
            var full = FullPath(f.Path);
            m.AddItem(new GUIContent("Copy file path"), false, () => EditorGUIUtility.systemCopyBuffer = full.Replace('/', Path.DirectorySeparatorChar));
            m.AddItem(new GUIContent("Copy relative file path"), false, () => EditorGUIUtility.systemCopyBuffer = f.Path);
            if (File.Exists(full))
            {
                m.AddSeparator("");
                m.AddItem(new GUIContent(RevealLabel), false, () => EditorUtility.RevealInFinder(full));
                m.AddItem(new GUIContent("Open with default program"), false, () => EditorUtility.OpenWithDefaultApp(full));
                if (ToAssetPath(full, true) != null) m.AddItem(new GUIContent("Select in Project window"), false, () => SelectInProject(f.Path));
            }
            m.ShowAsContext();
        }

        void DrawChangesContent(Rect r)
        {
            EditorGUI.DrawRect(r, ContentBg);
            if (_snap == null) return;
            if (_stashSelected)
            {
                DrawStashContent(r);
                return;
            }
            if (_snap.Changes.Count == 0)
            {
                DrawNoChanges(r);
                return;
            }
            if (_selChanges.Count > 1)
            {
                GUI.Label(r, $"{_selChanges.Count} files selected", _sHero);
                return;
            }
            if (_selChanges.Count == 0)
            {
                GUI.Label(r, "No file selected", _sCenterDim);
                return;
            }
            DrawDiffPanel(r, _changesDiff);
        }

        void DrawNoChanges(Rect r)
        {
            float w = Mathf.Min(560, r.width - 60);
            float x = r.center.x - w / 2f;
            float y = r.y + Mathf.Max(30, r.height * 0.1f);
            GUI.Label(new Rect(x, y, w, 30), "No local changes", _sHero);
            y += 38;
            GUI.Label(new Rect(x, y, w, 40), "There are no uncommitted changes in this repository. Here are some friendly suggestions for what to do next.", _sCenterWrap);
            y += 54;
            var s = _snap;
            if (s.State == null && !s.Detached && s.Remote != null)
            {
                if (string.IsNullOrEmpty(s.Upstream))
                {
                    if (Card(ref y, x, w, "Publish your branch", $"The current branch ({s.Head}) hasn't been published to the remote yet.", "Publish branch")) Push(false);
                }
                else if (s.Behind > 0)
                {
                    if (Card(ref y, x, w, $"Pull {s.Behind} commit{(s.Behind == 1 ? "" : "s")} from the {s.UpstreamRemote} remote", "The current branch has commits on the remote that do not exist on your machine.", "Pull " + s.UpstreamRemote)) Pull(null);
                }
                else if (s.Ahead > 0)
                {
                    if (Card(ref y, x, w, $"Push {s.Ahead} commit{(s.Ahead == 1 ? "" : "s")} to the {s.UpstreamRemote} remote", "You have commits on this branch that haven't been pushed yet.", "Push " + s.UpstreamRemote)) Push(false);
                }
            }
            if (s.StashHash != null && Card(ref y, x, w, "View your stashed changes", "You have stashed changes on this branch.", "View stash")) SelectStash();
            if (Card(ref y, x, w, $"Open the repository in {(IsWindows ? "Explorer" : IsMac ? "Finder" : "your file manager")}", "Browse the files of this repository.", RevealLabel)) EditorUtility.OpenWithDefaultApp(_root);
            if (Card(ref y, x, w, "Open a terminal", "Run Git commands directly in this repository.", IsWindows ? "Open Command Prompt" : "Open Terminal")) OpenTerminal();
        }

        bool Card(ref float y, float x, float w, string title, string desc, string button)
        {
            var r = new Rect(x, y, w, 66);
            GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, CardBg, 0, 6);
            GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, Border, 1, 6);
            GUI.Label(new Rect(r.x + 16, r.y + 12, r.width - 200, 18), title, _sBold);
            GUI.Label(new Rect(r.x + 16, r.y + 32, r.width - 200, 30), desc, _sWrapDimSmall);
            y += 78;
            return GUI.Button(new Rect(r.xMax - 172, r.y + 19, 156, 28), button);
        }

        void DrawStashContent(Rect r)
        {
            var header = new Rect(r.x, r.y, r.width, 46);
            EditorGUI.DrawRect(header, HeaderBg);
            EditorGUI.DrawRect(new Rect(header.x, header.yMax - 1, header.width, 1), Border);
            GUI.Label(new Rect(header.x + 16, header.y + 14, 240, 20), "Stashed changes", _sTitle);
            using (new EditorGUI.DisabledScope(_busyWrites > 0))
            {
                if (GUI.Button(new Rect(header.xMax - 100, header.y + 11, 88, 24), "Restore")) RestoreStash();
                if (GUI.Button(new Rect(header.xMax - 196, header.y + 11, 88, 24), "Discard")) DropStash();
            }
            var lower = new Rect(r.x, header.yMax, r.width, r.height - header.height);
            DrawFilesAndDiff(lower, _stashFiles, ref _stashSel, ref _stashScroll, _changesDiff);
        }

        void DrawHistorySidebar(Rect r)
        {
            var e = Event.current;
            var filter = new Rect(r.x, r.y, r.width, FilterH);
            EditorGUI.DrawRect(new Rect(filter.x, filter.yMax - 1, filter.width, 1), Border);
            var fr = new Rect(r.x + 8, r.y + 8, r.width - 16, 18);
            EditorGUI.BeginChangeCheck();
            _historyFilter = _historySearch.OnGUI(fr, _historyFilter);
            if (EditorGUI.EndChangeCheck()) RebuildVisibleCommits();
            Placeholder(new Rect(fr.x + 18, fr.y, fr.width - 36, fr.height), _historyFilter, "Filter");
            var list = new Rect(r.x, filter.yMax, r.width, r.height - FilterH);
            _historyListRect = list;
            int n = _visibleCommits.Count;
            if (n == 0)
            {
                GUI.Label(list, _historyLoading ? "Loading…" : _snap?.Unborn == true ? "No commits yet" : "No commits", _sCenterDim);
                return;
            }
            var view = new Rect(0, 0, list.width - (n * CommitRowH > list.height ? 14 : 0), n * CommitRowH);
            _historyScroll = GUI.BeginScrollView(list, _historyScroll, view);
            int first = Mathf.Max(0, (int)(_historyScroll.y / CommitRowH));
            int last = Mathf.Min(n - 1, (int)((_historyScroll.y + list.height) / CommitRowH) + 1);
            bool focused = _focus == Focus.History && focusedWindow == this;
            for (int i = first; i <= last; i++)
            {
                var c = _visibleCommits[i];
                var row = new Rect(0, i * CommitRowH, view.width, CommitRowH);
                DrawCommitRow(row, c, c.Hash == _selectedCommit, focused);
                if (e.type == EventType.MouseDown && row.Contains(e.mousePosition))
                {
                    _focus = Focus.History;
                    GUI.FocusControl(null);
                    if (c.Hash != _selectedCommit) SelectCommit(c);
                    e.Use();
                    if (e.button == 1) CommitContextMenu(c);
                }
            }
            GUI.EndScrollView();
            if (last >= n - 5) LoadMoreHistory();
        }

        void DrawCommitRow(Rect r, CommitInfo c, bool sel, bool focused)
        {
            if (Event.current.type != EventType.Repaint) return;
            RowBackground(r, sel, focused);
            EditorGUI.DrawRect(new Rect(r.x, r.yMax - 1, r.width, 1), RowLine);
            bool white = sel && focused;
            float right = r.xMax - 10;
            if (_snap != null && _snap.Unpushed.Contains(c.Hash))
            {
                GUI.Label(new Rect(right - 14, r.y, 14, r.height), "↑", white ? _sWhiteBold : _sBlueBold);
                right -= 22;
            }
            if (c.Tags != null)
                foreach (var t in c.Tags)
                {
                    var tw = Mathf.Min(90, _sTag.CalcSize(new GUIContent(t)).x + 12);
                    var tr = new Rect(right - tw, r.y + 8, tw, 16);
                    GUI.DrawTexture(tr, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, BadgeBg, 0, 8);
                    GUI.Label(tr, t, _sTag);
                    right -= tw + 4;
                }
            GUI.Label(new Rect(r.x + 12, r.y + 7, right - r.x - 16, 18), c.Summary, white ? _sWhite : _sLabel);
            GUI.Label(new Rect(r.x + 12, r.y + 27, r.xMax - r.x - 24, 16), $"{c.Author} • {Ago(c.Time)}", white ? _sWhiteDimSmall : _sDimSmall);
        }

        void CommitContextMenu(CommitInfo c)
        {
            var m = new GenericMenu();
            bool isHead = _snap != null && c.Hash == _snap.Oid;
            bool unpushed = _snap != null && _snap.Unpushed.Contains(c.Hash);
            if (isHead && unpushed) m.AddItem(new GUIContent("Undo commit"), false, UndoCommit);
            if (isHead) m.AddItem(new GUIContent("Amend commit…"), false, StartAmend);
            m.AddItem(new GUIContent("Reset to commit…"), false, () => ResetTo(c));
            m.AddItem(new GUIContent("Checkout commit"), false, () => CheckoutCommit(c));
            m.AddSeparator("");
            m.AddItem(new GUIContent("Revert changes in commit"), false, () => Revert(c));
            m.AddSeparator("");
            m.AddItem(new GUIContent("Create branch from commit"), false, () => PromptNewBranch(c.Hash));
            m.AddItem(new GUIContent("Create tag…"), false, () => CreateTag(c));
            m.AddSeparator("");
            m.AddItem(new GUIContent("Copy SHA"), false, () => EditorGUIUtility.systemCopyBuffer = c.Hash);
            if (c.Tags != null && c.Tags.Length > 0) m.AddItem(new GUIContent("Copy tag"), false, () => EditorGUIUtility.systemCopyBuffer = c.Tags[0]);
            m.ShowAsContext();
        }

        float CommitHeaderHeight(float width, CommitInfo c)
        {
            float w = width - 32;
            float h = 14 + _sTitle.CalcHeight(new GUIContent(c.Summary), w);
            var body = _detail != null && _detail.Hash == c.Hash ? _detail.Body : null;
            if (!string.IsNullOrWhiteSpace(body)) h += 6 + Mathf.Min(110, _sWrapDim.CalcHeight(new GUIContent(body), w));
            return h + 38;
        }

        void DrawHistoryContent(Rect r)
        {
            EditorGUI.DrawRect(r, ContentBg);
            var c = _commits.FirstOrDefault(x => x.Hash == _selectedCommit);
            if (c == null)
            {
                GUI.Label(r, _snap?.Unborn == true ? "No history yet" : "No commit selected", _sCenterDim);
                return;
            }
            float hh = CommitHeaderHeight(r.width, c);
            var header = new Rect(r.x, r.y, r.width, hh);
            DrawCommitHeader(header, c);
            var lower = new Rect(r.x, header.yMax, r.width, r.height - hh);
            DrawFilesAndDiff(lower, _commitFiles, ref _commitFileSel, ref _commitFilesScroll, _historyDiff);
        }

        void DrawCommitHeader(Rect r, CommitInfo c)
        {
            var e = Event.current;
            EditorGUI.DrawRect(r, HeaderBg);
            EditorGUI.DrawRect(new Rect(r.x, r.yMax - 1, r.width, 1), Border);
            float x = r.x + 16, w = r.width - 32, y = r.y + 12;
            var sh = _sTitle.CalcHeight(new GUIContent(c.Summary), w);
            GUI.Label(new Rect(x, y, w, sh), c.Summary, _sTitle);
            y += sh;
            var body = _detail != null && _detail.Hash == c.Hash ? _detail.Body : null;
            if (!string.IsNullOrWhiteSpace(body))
            {
                y += 6;
                var bh = Mathf.Min(110, _sWrapDim.CalcHeight(new GUIContent(body), w));
                GUI.Label(new Rect(x, y, w, bh), body, _sWrapDim);
                y += bh;
            }
            y += 10;
            float cx = x;

            void Item(string text, GUIStyle st, Action click = null)
            {
                var gc = new GUIContent(text);
                var sz = st.CalcSize(gc);
                var rr = new Rect(cx, y, sz.x, 18);
                GUI.Label(rr, gc, st);
                if (click != null)
                {
                    EditorGUIUtility.AddCursorRect(rr, MouseCursor.Link);
                    if (e.type == EventType.MouseDown && e.button == 0 && rr.Contains(e.mousePosition))
                    {
                        e.Use();
                        click();
                    }
                }
                cx += sz.x + 14;
            }

            Item(c.Author, _sBoldSmall);
            Item(c.Short, _sMonoDim, () =>
            {
                EditorGUIUtility.systemCopyBuffer = c.Hash;
                ShowNotification(new GUIContent("Copied SHA"));
            });
            Item(Ago(c.Time), _sDimSmall);
            if (_detail != null && _detail.Hash == c.Hash)
            {
                Item($"+{_detail.Adds}", _sGreen);
                cx -= 8;
                Item($"−{_detail.Dels}", _sRed);
                if (_commitFiles != null) Item($"{_commitFiles.Count} changed file{(_commitFiles.Count == 1 ? "" : "s")}", _sDimSmall);
            }
        }

        void DrawFilesAndDiff(Rect r, List<FileChange> files, ref string sel, ref Vector2 scroll, DiffView dv)
        {
            float max = Mathf.Max(160, r.width - 300);
            _filesW = Mathf.Clamp(_filesW, 160, max);
            _filesW = Splitter(new Rect(r.x + _filesW - 1, r.y, 6, r.height), _filesW, 160, max);
            var left = new Rect(r.x, r.y, _filesW, r.height);
            var right = new Rect(left.xMax + 1, r.y, r.width - _filesW - 1, r.height);
            DrawFileList(left, files, ref sel, ref scroll, dv);
            EditorGUI.DrawRect(new Rect(left.xMax, r.y, 1, r.height), Border);
            DrawDiffPanel(right, dv);
        }

        void DrawFileList(Rect r, List<FileChange> files, ref string sel, ref Vector2 scroll, DiffView dv)
        {
            EditorGUI.DrawRect(r, ListBg);
            _filesListH = r.height;
            if (files == null)
            {
                GUI.Label(r, "Loading…", _sCenterDim);
                return;
            }
            if (files.Count == 0)
            {
                GUI.Label(r, "No changed files", _sCenterDim);
                return;
            }
            var e = Event.current;
            int n = files.Count;
            var view = new Rect(0, 0, r.width - (n * RowH > r.height ? 14 : 0), n * RowH);
            scroll = GUI.BeginScrollView(r, scroll, view);
            int first = Mathf.Max(0, (int)(scroll.y / RowH));
            int last = Mathf.Min(n - 1, (int)((scroll.y + r.height) / RowH) + 1);
            bool focused = _focus == Focus.Files && focusedWindow == this;
            for (int i = first; i <= last; i++)
            {
                var f = files[i];
                var row = new Rect(0, i * RowH, view.width, RowH);
                bool s = f.Path == sel;
                RowBackground(row, s, focused);
                DrawPath(new Rect(row.x + 12, row.y, row.width - 46, row.height), f.Path, f.Kind == ChangeKind.Renamed ? f.OldPath : null, s && focused);
                DrawStatusIcon(new Rect(row.xMax - 26, row.y + 7, 14, 14), f.Kind, s && focused);
                if (e.type == EventType.MouseDown && row.Contains(e.mousePosition))
                {
                    _focus = Focus.Files;
                    GUI.FocusControl(null);
                    if (sel != f.Path)
                    {
                        sel = f.Path;
                        LoadDiff(dv, f);
                    }
                    if (e.button == 0 && e.clickCount == 2) OpenFile(f.Path);
                    e.Use();
                    if (e.button == 1) FileContextMenu(f);
                }
            }
            GUI.EndScrollView();
        }

        void DrawDiffPanel(Rect r, DiffView dv)
        {
            var header = new Rect(r.x, r.y, r.width, 34);
            var body = new Rect(r.x, header.yMax, r.width, r.height - header.height);
            EditorGUI.DrawRect(body, ContentBg);
            EditorGUI.DrawRect(header, HeaderBg);
            EditorGUI.DrawRect(new Rect(header.x, header.yMax - 1, header.width, 1), Border);
            if (dv.Change == null) return;
            float right = header.xMax - 8;
            if (!dv.IsImage)
            {
                var tr = new Rect(right - 130, header.y + 7, 130, 20);
                right = tr.x - 10;
                var ns = GUI.Toolbar(tr, _split ? 1 : 0, SplitLabels, EditorStyles.miniButton) == 1;
                if (ns != _split) _split = ns;
                var wr = new Rect(right - 120, header.y + 7, 120, 20);
                right = wr.x - 10;
                var nw = GUI.Toggle(wr, _hideWs, "Hide whitespace");
                if (nw != _hideWs)
                {
                    _hideWs = nw;
                    ReloadDiffs();
                }
            }
            DrawPath(new Rect(header.x + 14, header.y, Mathf.Max(0, right - header.x - 14), header.height), dv.Change.Path, dv.Change.Kind == ChangeKind.Renamed ? dv.Change.OldPath : null, false);
            if (dv.Loading)
            {
                GUI.Label(body, "Loading…", _sCenterDim);
                return;
            }
            if (dv.PendingRaw != null)
            {
                var mr = new Rect(body.center.x - 220, body.center.y - 44, 440, 44);
                GUI.Label(mr, "The diff is too large to be displayed by default.\nYou can try to show it anyway, but performance may be negatively impacted.", _sCenterWrap);
                if (GUI.Button(new Rect(body.center.x - 60, mr.yMax + 10, 120, 26), "Show diff"))
                {
                    var raw = dv.PendingRaw;
                    dv.PendingRaw = null;
                    dv.SetText(raw);
                }
                return;
            }
            if (dv.IsImage)
            {
                DrawImageDiff(body, dv);
                return;
            }
            if (dv.Message != null)
            {
                GUI.Label(body, dv.Message, _sCenterDim);
                return;
            }
            if (dv.Lines == null) return;
            if (_split) DrawSplitDiff(body, dv);
            else DrawUnifiedDiff(body, dv);
        }

        void LineColors(LineKind k, out Color bg, out Color gutter)
        {
            switch (k)
            {
                case LineKind.Add:
                    bg = AddBg;
                    gutter = AddGutter;
                    break;
                case LineKind.Del:
                    bg = DelBg;
                    gutter = DelGutter;
                    break;
                case LineKind.Hunk:
                case LineKind.Meta:
                    bg = HunkBg;
                    gutter = HunkGutter;
                    break;
                default:
                    bg = Color.clear;
                    gutter = Color.clear;
                    break;
            }
        }

        void DrawLineText(Rect r, DiffLine l, int startChar, int visChars)
        {
            var t = l.Text ?? "";
            var st = l.Kind == LineKind.Hunk || l.Kind == LineKind.Meta ? _sMonoDim : _sMono;
            if (t.Length > 400)
            {
                if (startChar >= t.Length) return;
                var sub = t.Substring(startChar, Math.Min(visChars, t.Length - startChar));
                GUI.Label(new Rect(r.x + startChar * _charW, r.y, visChars * _charW + 50, r.height), sub, st);
            }
            else GUI.Label(r, t, st);
        }

        void DiffContextMenu(DiffView dv, int idx)
        {
            if (dv.Lines == null || idx < 0 || idx >= dv.Lines.Count) return;
            var lines = dv.Lines;
            var m = new GenericMenu();
            m.AddItem(new GUIContent("Copy line"), false, () => EditorGUIUtility.systemCopyBuffer = lines[idx].Text);
            m.AddItem(new GUIContent("Copy all"), false, () => EditorGUIUtility.systemCopyBuffer = string.Join("\n", lines.Where(x => x.Kind != LineKind.Hunk && x.Kind != LineKind.Meta).Select(x => (x.Kind == LineKind.Add ? "+" : x.Kind == LineKind.Del ? "-" : " ") + x.Text)));
            m.ShowAsContext();
        }

        void DrawUnifiedDiff(Rect r, DiffView dv)
        {
            var e = Event.current;
            bool inside = r.Contains(e.mousePosition);
            var lines = dv.Lines;
            int n = lines.Count;
            float numW = Mathf.Max(3, dv.MaxNum.ToString().Length) * _charW + 14;
            float gutter = numW * 2;
            float textX = gutter + 10;
            float contentW = textX + dv.MaxLen * _charW + 24;
            bool vbar = n * LineH > r.height;
            var view = new Rect(0, 0, Mathf.Max(contentW, r.width - (vbar ? 14 : 0)), n * LineH);
            dv.Scroll = GUI.BeginScrollView(r, dv.Scroll, view);
            int first = Mathf.Max(0, (int)(dv.Scroll.y / LineH));
            int last = Mathf.Min(n - 1, (int)((dv.Scroll.y + r.height) / LineH) + 1);
            if (e.type == EventType.Repaint)
            {
                int startChar = Mathf.Max(0, (int)((dv.Scroll.x - textX) / _charW) - 4);
                int visChars = (int)(r.width / _charW) + 8;
                for (int i = first; i <= last; i++)
                {
                    var l = lines[i];
                    var row = new Rect(0, i * LineH, view.width, LineH);
                    LineColors(l.Kind, out var bg, out var gbg);
                    if (bg.a > 0) EditorGUI.DrawRect(row, bg);
                    EditorGUI.DrawRect(new Rect(0, row.y, gutter, LineH), gbg.a > 0 ? gbg : GutterBg);
                    if (l.Kind != LineKind.Hunk && l.Kind != LineKind.Meta)
                    {
                        if (l.Old > 0) GUI.Label(new Rect(0, row.y, numW - 6, LineH), l.Old.ToString(), _sNum);
                        if (l.New > 0) GUI.Label(new Rect(numW, row.y, numW - 6, LineH), l.New.ToString(), _sNum);
                    }
                    DrawLineText(new Rect(textX, row.y, view.width - textX, LineH), l, startChar, visChars);
                }
                EditorGUI.DrawRect(new Rect(gutter, first * LineH, 1, (last - first + 1) * LineH), Border);
            }
            if (inside && e.type == EventType.ContextClick)
            {
                int idx = (int)(e.mousePosition.y / LineH);
                e.Use();
                DiffContextMenu(dv, idx);
            }
            GUI.EndScrollView();
        }

        void DrawSplitDiff(Rect r, DiffView dv)
        {
            var e = Event.current;
            bool inside = r.Contains(e.mousePosition);
            var rows = dv.SplitRows ??= DiffParser.BuildSplit(dv.Lines);
            int n = rows.Count;
            bool vbar = n * LineH > r.height;
            var view = new Rect(0, 0, r.width - (vbar ? 14 : 0), n * LineH);
            float half = Mathf.Floor(view.width / 2f);
            float numW = Mathf.Max(3, dv.MaxNum.ToString().Length) * _charW + 14;
            dv.Scroll = GUI.BeginScrollView(r, dv.Scroll, view);
            int first = Mathf.Max(0, (int)(dv.Scroll.y / LineH));
            int last = Mathf.Min(n - 1, (int)((dv.Scroll.y + r.height) / LineH) + 1);
            if (e.type == EventType.Repaint)
            {
                for (int i = first; i <= last; i++)
                {
                    var rw = rows[i];
                    var row = new Rect(0, i * LineH, view.width, LineH);
                    if (rw.x >= 0 && rw.x == rw.y && (dv.Lines[rw.x].Kind == LineKind.Hunk || dv.Lines[rw.x].Kind == LineKind.Meta))
                    {
                        var l = dv.Lines[rw.x];
                        EditorGUI.DrawRect(row, HunkBg);
                        EditorGUI.DrawRect(new Rect(0, row.y, numW, LineH), HunkGutter);
                        GUI.BeginClip(new Rect(numW + 8, row.y, row.width - numW - 8, LineH));
                        GUI.Label(new Rect(0, 0, 4000, LineH), Clip(l.Text, (int)(row.width / _charW) + 4), _sMonoDim);
                        GUI.EndClip();
                        continue;
                    }
                    DrawSide(new Rect(0, row.y, half, LineH), rw.x, dv, true, numW);
                    DrawSide(new Rect(half + 1, row.y, view.width - half - 1, LineH), rw.y, dv, false, numW);
                    EditorGUI.DrawRect(new Rect(half, row.y, 1, LineH), Border);
                }
            }
            if (inside && e.type == EventType.ContextClick)
            {
                int ri = (int)(e.mousePosition.y / LineH);
                e.Use();
                if (ri >= 0 && ri < n)
                {
                    var rw = rows[ri];
                    DiffContextMenu(dv, e.mousePosition.x < half ? (rw.x >= 0 ? rw.x : rw.y) : (rw.y >= 0 ? rw.y : rw.x));
                }
            }
            GUI.EndScrollView();
        }

        static string Clip(string s, int max) => s == null ? "" : s.Length > max ? s.Substring(0, max) : s;

        void DrawSide(Rect r, int idx, DiffView dv, bool left, float numW)
        {
            if (idx < 0)
            {
                EditorGUI.DrawRect(r, EmptySideBg);
                return;
            }
            var l = dv.Lines[idx];
            LineColors(l.Kind, out var bg, out var gbg);
            if (bg.a > 0) EditorGUI.DrawRect(r, bg);
            EditorGUI.DrawRect(new Rect(r.x, r.y, numW, r.height), gbg.a > 0 ? gbg : GutterBg);
            int num = left ? l.Old : l.New;
            if (num > 0) GUI.Label(new Rect(r.x, r.y, numW - 6, r.height), num.ToString(), _sNum);
            GUI.BeginClip(new Rect(r.x + numW + 8, r.y, Mathf.Max(0, r.width - numW - 8), r.height));
            GUI.Label(new Rect(0, 0, 4000, r.height), Clip(l.Text, (int)(r.width / _charW) + 4), _sMono);
            GUI.EndClip();
        }

        void DrawChecker(Rect r)
        {
            if (Event.current.type != EventType.Repaint || r.width <= 0 || r.height <= 0) return;
            if (_checker == null)
            {
                _checker = new Texture2D(2, 2, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
                var a = new Color32(255, 255, 255, 255);
                var b = new Color32(220, 220, 220, 255);
                _checker.SetPixels32(new[] { a, b, b, a });
                _checker.Apply();
            }
            GUI.DrawTextureWithTexCoords(r, _checker, new Rect(0, 0, r.width / 16f, r.height / 16f));
        }

        static Rect Centered(Rect a, float w, float h) => new Rect(Mathf.Round(a.x + (a.width - w) / 2f), Mathf.Round(a.y + (a.height - h) / 2f), Mathf.Round(w), Mathf.Round(h));

        static Rect FitRect(Rect area, float w, float h)
        {
            if (w <= 0 || h <= 0 || area.width <= 0 || area.height <= 0) return new Rect(area.center, Vector2.zero);
            float s = Mathf.Min(1f, Mathf.Min(area.width / w, area.height / h));
            return Centered(area, w * s, h * s);
        }

        void DrawImageDiff(Rect r, DiffView dv)
        {
            bool hasOld = dv.OldSize >= 0, hasNew = dv.NewSize >= 0;
            var area = new Rect(r.x + 20, r.y + 16, r.width - 40, r.height - 32);
            if (hasOld && hasNew)
            {
                bool canBlend = dv.Old != null && dv.New != null;
                if (canBlend)
                {
                    var tb = new Rect(r.center.x - 180, r.y + 12, 360, 22);
                    dv.ImageMode = GUI.Toolbar(tb, dv.ImageMode, ImageModes, EditorStyles.miniButton);
                    area.yMin = tb.yMax + 16;
                }
                switch (canBlend ? dv.ImageMode : 0)
                {
                    case 1:
                        DrawSwipe(area, dv);
                        break;
                    case 2:
                        DrawOnion(area, dv);
                        break;
                    case 3:
                        DrawDifference(area, dv);
                        break;
                    default:
                    {
                        float hw = (area.width - 20) / 2f;
                        DrawImageBox(new Rect(area.x, area.y, hw, area.height), dv.Old, dv.OldSize, -1, "Deleted", RedC);
                        DrawImageBox(new Rect(area.x + hw + 20, area.y, hw, area.height), dv.New, dv.NewSize, dv.OldSize, "Added", GreenC);
                        break;
                    }
                }
            }
            else if (hasNew) DrawImageBox(area, dv.New, dv.NewSize, -1, "Added", GreenC);
            else if (hasOld) DrawImageBox(area, dv.Old, dv.OldSize, -1, "Deleted", RedC);
            else GUI.Label(r, "Image could not be loaded", _sCenterDim);
        }

        void DrawImageBox(Rect area, Texture2D tex, long size, long prevSize, string label, Color color)
        {
            var prev = GUI.contentColor;
            GUI.contentColor = color;
            GUI.Label(new Rect(area.x, area.y, area.width, 18), label, _sCenterBold);
            GUI.contentColor = prev;
            var img = new Rect(area.x, area.y + 24, area.width, Mathf.Max(0, area.height - 24 - 44));
            var info = new Rect(area.x, img.yMax + 6, area.width, 38);
            if (tex == null)
            {
                var box = Centered(img, Mathf.Min(img.width, 240), Mathf.Min(img.height, 120));
                if (Event.current.type == EventType.Repaint) GUI.DrawTexture(box, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 1, 4);
                GUI.Label(box, "Preview not available\nfor this image format", _sCenterWrap);
            }
            else
            {
                var fr = FitRect(img, tex.width, tex.height);
                DrawChecker(fr);
                if (Event.current.type == EventType.Repaint)
                {
                    GUI.DrawTexture(fr, tex, ScaleMode.StretchToFill, true);
                    GUI.DrawTexture(new Rect(fr.x - 1, fr.y - 1, fr.width + 2, fr.height + 2), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 1, 0);
                }
            }
            var line1 = tex != null ? $"W: {tex.width}px   H: {tex.height}px" : "";
            var line2 = $"Size: {FormatSize(size)}";
            if (prevSize > 0 && prevSize != size)
            {
                var pct = (size - prevSize) * 100.0 / prevSize;
                line2 += pct >= 0 ? $"  (+{pct:0.#}%)" : $"  (−{-pct:0.#}%)";
            }
            GUI.Label(new Rect(info.x, info.y, info.width, 18), line1, _sCenterDim);
            GUI.Label(new Rect(info.x, info.y + 18, info.width, 18), line2, _sCenterDim);
        }

        Rect BlendCanvas(Rect area, DiffView dv, out Rect ro, out Rect rn)
        {
            var canvasArea = new Rect(area.x, area.y, area.width, Mathf.Max(0, area.height - 40));
            int w = Mathf.Max(dv.Old.width, dv.New.width), h = Mathf.Max(dv.Old.height, dv.New.height);
            var canvas = FitRect(canvasArea, w, h);
            float s = canvas.width / Mathf.Max(1, w);
            ro = Centered(canvas, dv.Old.width * s, dv.Old.height * s);
            rn = Centered(canvas, dv.New.width * s, dv.New.height * s);
            return canvas;
        }

        void DrawSwipe(Rect area, DiffView dv)
        {
            var e = Event.current;
            var canvas = BlendCanvas(area, dv, out var ro, out var rn);
            var id = GUIUtility.GetControlID(FocusType.Passive);
            var et = e.GetTypeForControl(id);
            if (et == EventType.MouseDown && e.button == 0 && canvas.Contains(e.mousePosition))
            {
                GUIUtility.hotControl = id;
                dv.Swipe = Mathf.Clamp01((e.mousePosition.x - canvas.x) / canvas.width);
                e.Use();
            }
            else if (et == EventType.MouseDrag && GUIUtility.hotControl == id)
            {
                dv.Swipe = Mathf.Clamp01((e.mousePosition.x - canvas.x) / canvas.width);
                e.Use();
            }
            else if (et == EventType.MouseUp && GUIUtility.hotControl == id)
            {
                GUIUtility.hotControl = 0;
                e.Use();
            }
            EditorGUIUtility.AddCursorRect(canvas, MouseCursor.ResizeHorizontal);
            if (e.type == EventType.Repaint)
            {
                DrawChecker(canvas);
                GUI.DrawTexture(rn, dv.New, ScaleMode.StretchToFill, true);
                float cut = canvas.width * dv.Swipe;
                GUI.BeginClip(new Rect(canvas.x, canvas.y, cut, canvas.height));
                DrawChecker(new Rect(0, 0, canvas.width, canvas.height));
                GUI.DrawTexture(new Rect(ro.x - canvas.x, ro.y - canvas.y, ro.width, ro.height), dv.Old, ScaleMode.StretchToFill, true);
                GUI.EndClip();
                EditorGUI.DrawRect(new Rect(canvas.x + cut - 1, canvas.y, 2, canvas.height), Blue);
                GUI.DrawTexture(new Rect(canvas.x - 1, canvas.y - 1, canvas.width + 2, canvas.height + 2), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, Border, 1, 0);
            }
            GUI.Label(new Rect(canvas.x, canvas.yMax + 4, 60, 16), "Deleted", _sRed);
            var addSize = _sGreen.CalcSize(new GUIContent("Added"));
            GUI.Label(new Rect(canvas.xMax - addSize.x, canvas.yMax + 4, addSize.x, 16), "Added", _sGreen);
            dv.Swipe = GUI.HorizontalSlider(new Rect(canvas.x, canvas.yMax + 22, canvas.width, 16), dv.Swipe, 0f, 1f);
        }

        void DrawOnion(Rect area, DiffView dv)
        {
            var canvas = BlendCanvas(area, dv, out var ro, out var rn);
            if (Event.current.type == EventType.Repaint)
            {
                DrawChecker(canvas);
                GUI.DrawTexture(ro, dv.Old, ScaleMode.StretchToFill, true);
                var prev = GUI.color;
                GUI.color = new Color(1, 1, 1, dv.Onion);
                GUI.DrawTexture(rn, dv.New, ScaleMode.StretchToFill, true);
                GUI.color = prev;
                GUI.DrawTexture(new Rect(canvas.x - 1, canvas.y - 1, canvas.width + 2, canvas.height + 2), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, Border, 1, 0);
            }
            GUI.Label(new Rect(canvas.x, canvas.yMax + 4, 60, 16), "Deleted", _sRed);
            var addSize = _sGreen.CalcSize(new GUIContent("Added"));
            GUI.Label(new Rect(canvas.xMax - addSize.x, canvas.yMax + 4, addSize.x, 16), "Added", _sGreen);
            dv.Onion = GUI.HorizontalSlider(new Rect(canvas.x, canvas.yMax + 22, canvas.width, 16), dv.Onion, 0f, 1f);
        }

        void DrawDifference(Rect area, DiffView dv)
        {
            if (dv.Diff == null) dv.Diff = ImageDecoder.Difference(dv.Old, dv.New);
            var canvas = FitRect(new Rect(area.x, area.y, area.width, Mathf.Max(0, area.height - 40)), dv.Diff.width, dv.Diff.height);
            if (Event.current.type == EventType.Repaint)
            {
                EditorGUI.DrawRect(canvas, Color.black);
                GUI.DrawTexture(canvas, dv.Diff, ScaleMode.StretchToFill, true);
                GUI.DrawTexture(new Rect(canvas.x - 1, canvas.y - 1, canvas.width + 2, canvas.height + 2), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, Border, 1, 0);
            }
            GUI.Label(new Rect(canvas.x, canvas.yMax + 6, canvas.width, 18), $"W: {dv.Diff.width}px   H: {dv.Diff.height}px", _sCenterDim);
        }
    }
}
