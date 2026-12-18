using System; using System.Collections.Generic; using System.Linq; using UnityEditor; using UnityEngine;
// KOSTÜM ARACI (oyunun parçası değil): 3D modelin renklerini değiştirir, şapka ve maske gibi parçalar takar.
// Sonra SpriteBaker bu giyinik hâlin resmini çeker. Menü: Tools → Kostümlü Resimleri Çek
public static class Costume
{
    const int Cols = 16, Rows = 256;
    static Color C(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }
    static GameObject model; static Material paint;

    [MenuItem("Tools/Kostümlü Resimleri Çek")]
    static void BakeAll()
    {
        BakeOne("character-male-e", Chef);
        BakeOne("character-male-g", Thief);
    }

    static void BakeOne(string name, Action<GameObject> dress)
    {
        SpriteBaker.Dress = dress;
        SpriteBaker.Bake(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Characters/" + name + ".fbx"), true, 1.5f, 30f);
        SpriteBaker.Dress = null;
    }

    public static void Chef(GameObject g)
    {
        Begin(g, new[] { "FBFBFD", "D8372B", "3A4254", "2B2B30", "EBB48E" }, null);
        Paint((bone, col, hi, v) =>
        {
            if (bone.StartsWith("arm") && col == 7) return 4;                 // eldiven -> el
            if (bone.StartsWith("leg")) return col == 3 || col == 7 ? 3 : 2;  // ayakkabi, pantolon
            if (bone == "torso" && col == 1) return 1;                        // onluk
            if (col == 15 && bone != "head") return 0;                        // ceket
            return -1;
        }, (bone, col, hi, p) => bone == "head" && (col == 5 && !hi || col == 15)); // gozluk yok
        Color red = C("D8372B"), dark = C("B02A20"), hair = C("5A3424");
        // asci sapkasi
        Box("head", new Vector3(0, .665f, 0), new Vector3(.36f, .11f, .36f), .04f, C("DCDCE6"));
        Box("head", new Vector3(0, .755f, 0), new Vector3(.43f, .14f, .43f), .07f, C("F4F4F8"));
        foreach (var p in new[] { new Vector3(-.09f, .80f, .08f), new Vector3(.10f, .795f, .07f), new Vector3(-.08f, .80f, -.09f), new Vector3(.09f, .805f, -.08f), new Vector3(0, .825f, 0) })
            Box("head", p, new Vector3(.22f, .13f, .22f), .065f, C("F4F4F8"));
        // biyik
        Box("head", new Vector3(-.047f, .425f, .155f), new Vector3(.11f, .045f, .04f), .02f, hair, 14);
        Box("head", new Vector3(.047f, .425f, .155f), new Vector3(.11f, .045f, .04f), .02f, hair, -14);
        // fular
        Box("torso", new Vector3(0, .335f, -.01f), new Vector3(.29f, .06f, .27f), .03f, red);
        Box("torso", new Vector3(-.022f, .285f, .118f), new Vector3(.05f, .085f, .03f), .014f, red, -14);
        Box("torso", new Vector3(.026f, .292f, .116f), new Vector3(.045f, .07f, .03f), .014f, dark, 18);
        // onluk
        Box("torso", new Vector3(0, .255f, .088f), new Vector3(.2f, .12f, .03f), .012f, red);
        Box("torso", new Vector3(0, .165f, .098f), new Vector3(.27f, .12f, .04f), .018f, red);
        Box("torso", new Vector3(0, .17f, .12f), new Vector3(.13f, .06f, .012f), .006f, dark);
    }

    public static void Thief(GameObject g)
    {
        Begin(g, new[] { "2C2C33", "1F1F24", "3B3D48", "EBB48E", "4A3328" }, new[] { ("F3F3F0", "26262C", .09f, 5), ("26262C", "F3F3F0", .09f, 6) });
        Paint((bone, col, hi, v) =>
        {
            if (bone == "torso") return 5;
            if (bone.StartsWith("arm")) return col == 5 && !hi ? 6 : 1;       // cizgili kol, siyah eldiven
            if (bone.StartsWith("leg")) return col == 3 || col == 1 ? 1 : 2;  // ayakkabi, pantolon
            if (bone == "head" && col == 3) return 4;                         // sakal
            return -1;
        }, (bone, col, hi, p) => bone == "head" && (col == 7 || col == 5 && !hi || col == 3 && p.y < .5f && p.z > .1f) || bone == "torso" && col == 1); // goz bandi yok
        Color black = C("26262C"), soft = C("3A3A43");
        // bere
        Box("head", new Vector3(0, .645f, -.005f), new Vector3(.40f, .16f, .40f), .075f, black);
        Box("head", new Vector3(0, .582f, -.005f), new Vector3(.415f, .065f, .415f), .03f, soft);
        // sinsi gulus
        Box("head", new Vector3(.01f, .40f, .16f), new Vector3(.085f, .016f, .02f), .007f, C("5A2E22"), 10);
        // goz maskesi
        Box("head", new Vector3(0, .485f, .0f), new Vector3(.36f, .095f, .365f), .03f, black);
        foreach (int s in new[] { -1, 1 })
        {
            Box("head", new Vector3(s * .082f, .487f, .183f), new Vector3(.092f, .062f, .012f), .005f, Color.white, s * 10);
            Box("head", new Vector3(s * .074f, .483f, .19f), new Vector3(.034f, .044f, .01f), .004f, C("1A1A1E"));
        }
    }

    static void Begin(GameObject g, string[] solids, (string a, string b, float w, int col)[] stripes)
    {
        model = g;
        var tex = new Texture2D(Cols, Rows, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, hideFlags = HideFlags.HideAndDontSave };
        var px = new Color[Cols * Rows];
        for (int x = 0; x < solids.Length; x++) for (int y = 0; y < Rows; y++) px[y * Cols + x] = C(solids[x]) * Mathf.Lerp(.84f, 1.02f, y / (float)Rows);
        if (stripes != null) foreach (var s in stripes) for (int y = 0; y < Rows; y++) px[y * Cols + s.col] = ((int)(y / (float)Rows * .5f / (s.w * .5f)) % 2 == 0) ? C(s.a) : C(s.b);
        tex.SetPixels(px); tex.Apply();
        paint = new Material(Shader.Find("Universal Render Pipeline/Lit")) { mainTexture = tex, hideFlags = HideFlags.HideAndDontSave };
    }

    static void Paint(Func<string, int, bool, float, int> map, Func<string, int, bool, Vector3, bool> hide)
    {
        foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            var src = r.sharedMesh; var mesh = UnityEngine.Object.Instantiate(src); var posed = new Mesh(); r.BakeMesh(posed, true);
            var uv = mesh.uv; var bw = mesh.boneWeights; var vs = posed.vertices; var kind = new int[uv.Length];
            for (int i = 0; i < uv.Length; i++)
            {
                string bone = r.bones[bw[i].boneIndex0].name; int col = Mathf.FloorToInt(uv[i].x * 16), row = Mathf.FloorToInt(uv[i].y * 16); bool hi = row >= 4;
                if (hide(bone, col, hi, vs[i])) { kind[i] = 2; continue; }
                int c = map(bone, col, hi, uv[i].y); if (c < 0) continue;
                kind[i] = 1; float v = Mathf.Repeat(uv[i].y * 4f, 1f);
                if (bone == "torso" && c == 5) v = (vs[i].y - .15f) * 2f;
                if (bone.StartsWith("arm") && c == 6) { var b = r.bones[bw[i].boneIndex0]; var d = vs[i] - model.transform.InverseTransformPoint(b.position); v = Mathf.Clamp01((Mathf.Abs(d.x) - d.y) * .7071f * 2f + .02f); }
                uv[i] = new Vector2((c + .5f) / Cols, Mathf.Clamp(v, .002f, .998f));
            }
            mesh.uv = uv; var keep = new List<int>(); var custom = new List<int>(); var tri = src.triangles;
            for (int t = 0; t < tri.Length; t += 3) { int a = kind[tri[t]], b = kind[tri[t + 1]], c = kind[tri[t + 2]]; if (a == 2 || b == 2 || c == 2) continue; (a == 1 ? custom : keep).AddRange(new[] { tri[t], tri[t + 1], tri[t + 2] }); }
            mesh.subMeshCount = 2; mesh.SetTriangles(keep, 0); mesh.SetTriangles(custom, 1); r.sharedMesh = mesh; r.sharedMaterials = new[] { r.sharedMaterial, paint };
        }
    }

    static void Box(string bone, Vector3 pos, Vector3 size, float radius, Color color, float tilt = 0)
    {
        var go = new GameObject("kostum"); go.AddComponent<MeshFilter>().sharedMesh = Rounded(size, radius);
        go.AddComponent<MeshRenderer>().sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color, hideFlags = HideFlags.HideAndDontSave };
        var b = model.GetComponentsInChildren<Transform>().First(t => t.name == bone);
        go.transform.SetParent(b, false); go.transform.position = model.transform.TransformPoint(pos); go.transform.rotation = model.transform.rotation * Quaternion.Euler(0, 0, tilt);
    }

    // Kenarlari yuvarlatilmis kutu
    static Mesh Rounded(Vector3 size, float r)
    {
        const int n = 12; var v = new List<Vector3>(); var nrm = new List<Vector3>(); var tr = new List<int>(); Vector3 inner = size * .5f - Vector3.one * r;
        inner = Vector3.Max(inner, Vector3.zero);
        foreach (var f in new[] { Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back })
        {
            Vector3 u = new Vector3(f.y, f.z, f.x), w = Vector3.Cross(f, u); int o = v.Count;
            for (int y = 0; y <= n; y++) for (int x = 0; x <= n; x++)
            {
                Vector3 p = Vector3.Scale(f + u * (2f * x / n - 1) + w * (2f * y / n - 1), size * .5f);
                Vector3 c = new Vector3(Mathf.Clamp(p.x, -inner.x, inner.x), Mathf.Clamp(p.y, -inner.y, inner.y), Mathf.Clamp(p.z, -inner.z, inner.z));
                Vector3 d = (p - c).normalized; v.Add(c + d * Mathf.Min(r, size.x * .5f)); nrm.Add(d);
            }
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { int a = o + y * (n + 1) + x; tr.AddRange(new[] { a, a + 1, a + n + 1, a + 1, a + n + 2, a + n + 1 }); }
        }
        var m = new Mesh { hideFlags = HideFlags.HideAndDontSave }; m.SetVertices(v); m.SetNormals(nrm); m.SetTriangles(tr, 0); m.RecalculateBounds(); return m;
    }
}
