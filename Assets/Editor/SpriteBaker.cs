using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// FOTOĞRAF ARACI: 3D modelin hafif çapraz yukarıdan resmini çeker ve 2D sprite olarak kaydeder.
// Oyunun parçası değildir. Editor klasöründe olduğu için build'e de girmez.
public class SpriteBaker : EditorWindow
{
    private const string OutputFolder = "Assets/Art/Sprites";
    internal const int PixelsPerUnit = 128; // oyundaki 1 birim = 128 piksel
    private const int SuperSample = 4;     // 4 kat büyük çekip küçültürüz, kenarlar pürüzsüz olur
    private const float Padding = 0.05f;   // resmin kenarında bırakılan boşluk
    private const float SeatHeight = 0.3f; // oturan karakter yerden bu kadar yukarıda (sandalye oturağı)

    // Modelin çizilecek bir parçası (örneğin karakterin kafası)
    internal struct Part
    {
        public Mesh mesh;
        public Matrix4x4 matrix;
        public Material[] materials;
    }

    public static System.Action<GameObject> Dress; // resimden önce modele kostüm giydiren fonksiyon (boş olabilir)

    private GameObject model;
    private bool isCharacter;
    private bool isSitting;
    private float height = 1.5f;
    private float cameraAngle = 30f;

    [MenuItem("Tools/Sprite Baker")]
    private static void Open()
    {
        GetWindow<SpriteBaker>("Sprite Baker");
    }

    // Penceredeki kutucuklar ve düğme
    private void OnGUI()
    {
        model = (GameObject)EditorGUILayout.ObjectField("3D Model", model, typeof(GameObject), false);
        isCharacter = EditorGUILayout.Toggle("Karakter mi? (4 yön)", isCharacter);
        if (isCharacter) isSitting = EditorGUILayout.Toggle("Oturuyor mu?", isSitting);
        height = EditorGUILayout.Slider("Oyundaki boyu", height, 0.1f, 5f);
        cameraAngle = EditorGUILayout.Slider("Kamera açısı", cameraAngle, 20f, 80f);

        EditorGUI.BeginDisabledGroup(model == null);
        if (GUILayout.Button("Bake (Resim Çek)", GUILayout.Height(40)))
        {
            List<string> paths = Bake(model, isCharacter, height, cameraAngle, isCharacter && isSitting);
            Debug.Log("Resimler kaydedildi: " + string.Join(", ", paths));
            EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<Object>(paths[0]));
        }
        EditorGUI.EndDisabledGroup();
    }

    public static List<string> Bake(GameObject model, bool isCharacter, float height, float cameraAngle, bool isSitting = false)
    {
        // Hangi yönlerden çekeceğiz? (dosya adının sonu, modelin dönüş açısı)
        (string suffix, float yaw)[] views = isCharacter
            ? new[] { ("_on", 180f), ("_arka", 0f), ("_sag", 90f), ("_sol", 270f) }
            : new[] { ("", 180f) };

        // Oturan karakter yana bakarken hafif kameraya döner, yoksa yüzü görünmez
        if (isSitting) views = new[] { ("_on", 180f), ("_arka", 0f), ("_sag", 125f), ("_sol", 235f) };

        // Modeli senin sahnene değil, geçici bir sahneye koyarız
        Scene scene = EditorSceneManager.NewPreviewScene();
        var tempMeshes = new List<Mesh>();
        var paths = new List<string>();
        try
        {
            var root = new GameObject("SpriteBakerRoot");
            SceneManager.MoveGameObjectToScene(root, scene);
            GameObject instance = Instantiate(model, root.transform);
            if (isCharacter) Pose(model, instance, "idle");

            // Modeli istenen boya getir (boyu ayakta dururken ölçeriz, oturunca kısalmasın diye)
            float currentHeight = WorldBounds(CollectParts(root, tempMeshes)).size.y;
            Dress?.Invoke(instance);
            root.transform.localScale = Vector3.one * (height / currentHeight);
            if (isSitting)
            {
                Pose(model, instance, "sit");
                root.transform.position = Vector3.up * SeatHeight;  // sandalyenin oturağına kaldır
            }

            // Her yön için parçaları hazırla ve hepsinin sığdığı ortak bir çerçeve bul
            Quaternion cameraRotation = Quaternion.Euler(cameraAngle, 0f, 0f);
            var partsPerView = new List<List<Part>>();
            foreach (var view in views)
            {
                root.transform.rotation = Quaternion.Euler(0f, view.yaw, 0f);
                partsPerView.Add(CollectParts(root, tempMeshes));
            }
            Rect frame = FindFrame(partsPerView.SelectMany(p => p), cameraRotation);

            // Pivot (tutma noktası) = modelin ayak bastığı yer. Y'ye göre sıralama buna bakar.
            var pivot = new Vector2(-frame.xMin / frame.width, -frame.yMin / frame.height);

            Directory.CreateDirectory(OutputFolder);
            for (int i = 0; i < views.Length; i++)
            {
                string path = OutputFolder + "/" + model.name + (isSitting ? "_otur" : "") + views[i].suffix + ".png";
                Texture2D photo = Render(partsPerView[i], frame, cameraRotation);
                File.WriteAllBytes(path, photo.EncodeToPNG());
                DestroyImmediate(photo);
                ImportAsSprite(path, pivot);
                paths.Add(path);
            }
        }
        finally
        {
            // Geçici her şeyi temizle
            EditorSceneManager.ClosePreviewScene(scene);
            foreach (Mesh mesh in tempMeshes) DestroyImmediate(mesh);
        }
        return paths;
    }

    // Karakteri bir animasyonun ilk karesine sokar ("idle" = durma, "sit" = oturma)
    private static void Pose(GameObject model, GameObject instance, string clipName)
    {
        AnimationClip clip = AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(model))
            .OfType<AnimationClip>()
            .FirstOrDefault(c => !c.name.StartsWith("__preview__") && c.name.EndsWith(clipName));

        if (clip != null) clip.SampleAnimation(instance, 0f);
        else Debug.LogWarning(model.name + " modelinde " + clipName + " animasyonu bulunamadı.");
    }

    // Modelin bütün parçalarını toplar
    internal static List<Part> CollectParts(GameObject root, List<Mesh> tempMeshes)
    {
        var parts = new List<Part>();
        foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>())
        {
            Mesh mesh = null;
            if (renderer is SkinnedMeshRenderer skinned)
            {
                mesh = new Mesh();
                skinned.BakeMesh(mesh, true);
                mesh.RecalculateBounds();
                tempMeshes.Add(mesh);
            }
            else if (renderer.TryGetComponent(out MeshFilter filter))
            {
                mesh = filter.sharedMesh;
            }

            if (mesh == null) continue;
            parts.Add(new Part
            {
                mesh = mesh,
                matrix = renderer.transform.localToWorldMatrix,
                materials = renderer.sharedMaterials
            });
        }
        return parts;
    }

    private static IEnumerable<Vector3> Corners(Part part)
    {
        Vector3 min = part.mesh.bounds.min;
        Vector3 max = part.mesh.bounds.max;
        for (int i = 0; i < 8; i++)
        {
            var corner = new Vector3(
                (i & 1) == 0 ? min.x : max.x,
                (i & 2) == 0 ? min.y : max.y,
                (i & 4) == 0 ? min.z : max.z);
            yield return part.matrix.MultiplyPoint3x4(corner);
        }
    }

    internal static Bounds WorldBounds(List<Part> parts)
    {
        List<Vector3> points = parts.SelectMany(Corners).ToList();
        var bounds = new Bounds(points[0], Vector3.zero);
        foreach (Vector3 point in points) bounds.Encapsulate(point);
        return bounds;
    }

    // Kameradan bakınca model ekranda ne kadar yer kaplıyor?
    internal static Rect FindFrame(IEnumerable<Part> parts, Quaternion cameraRotation)
    {
        Quaternion toCamera = Quaternion.Inverse(cameraRotation);
        Vector2 min = Vector2.positiveInfinity;
        Vector2 max = Vector2.negativeInfinity;
        foreach (Vector3 point in parts.SelectMany(Corners))
        {
            Vector2 onScreen = toCamera * point;
            min = Vector2.Min(min, onScreen);
            max = Vector2.Max(max, onScreen);
        }

        min -= Vector2.one * Padding;
        max += Vector2.one * Padding;
        // Boyutu tam piksele yuvarla
        float width = Mathf.Ceil((max.x - min.x) * PixelsPerUnit) / PixelsPerUnit;
        float tall = Mathf.Ceil((max.y - min.y) * PixelsPerUnit) / PixelsPerUnit;
        return new Rect(min.x, min.y, width, tall);
    }

    // Fotoğrafı çeker
    internal static Texture2D Render(List<Part> parts, Rect frame, Quaternion cameraRotation)
    {
        int width = Mathf.RoundToInt(frame.width * PixelsPerUnit);
        int tall = Mathf.RoundToInt(frame.height * PixelsPerUnit);
        var target = new RenderTexture(width * SuperSample, tall * SuperSample, 24,
            RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        var material = new Material(Shader.Find("Hidden/SpriteBaker"));
        var commands = new CommandBuffer();

        // Kamerayı modelden 20 birim geriye koy. Ortho = perspektif yok, 2D görünüm.
        Vector3 cameraPosition = cameraRotation * new Vector3(0f, 0f, -20f);
        Matrix4x4 view = Matrix4x4.Scale(new Vector3(1f, 1f, -1f))
            * Matrix4x4.TRS(cameraPosition, cameraRotation, Vector3.one).inverse;
        Matrix4x4 projection = Matrix4x4.Ortho(frame.xMin, frame.xMax, frame.yMin, frame.yMax, 0.1f, 50f);

        commands.SetRenderTarget(target);
        commands.ClearRenderTarget(true, true, Color.clear); // şeffaf arka plan
        commands.SetViewProjectionMatrices(view, projection);
        foreach (Part part in parts)
        {
            for (int i = 0; i < part.mesh.subMeshCount; i++)
            {
                Material source = part.materials[Mathf.Min(i, part.materials.Length - 1)];
                var properties = new MaterialPropertyBlock();
                properties.SetTexture("_MainTex", source.mainTexture != null ? source.mainTexture : Texture2D.whiteTexture);
                properties.SetColor("_Color", source.color);
                commands.DrawMesh(part.mesh, part.matrix, material, i, 0, properties);
            }
        }
        Graphics.ExecuteCommandBuffer(commands);

        // Ekran kartındaki resmi oku
        var big = new Texture2D(target.width, target.height, TextureFormat.RGBA32, false);
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = target;
        big.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
        RenderTexture.active = previous;

        Texture2D result = Shrink(big, width, tall);

        commands.Release();
        target.Release();
        DestroyImmediate(target);
        DestroyImmediate(material);
        DestroyImmediate(big);
        return result;
    }

    // Büyük resmi küçültür: her 4x4 pikselin ortalamasını alır
    private static Texture2D Shrink(Texture2D big, int width, int tall)
    {
        Color32[] source = big.GetPixels32();
        var pixels = new Color32[width * tall];
        for (int y = 0; y < tall; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int r = 0, g = 0, b = 0, filled = 0;
                for (int sy = 0; sy < SuperSample; sy++)
                {
                    for (int sx = 0; sx < SuperSample; sx++)
                    {
                        Color32 c = source[(y * SuperSample + sy) * big.width + x * SuperSample + sx];
                        if (c.a == 0) continue; // boş piksel renge karışmasın
                        r += c.r; g += c.g; b += c.b; filled++;
                    }
                }
                if (filled == 0) continue;
                int alpha = 255 * filled / (SuperSample * SuperSample);
                pixels[y * width + x] = new Color32((byte)(r / filled), (byte)(g / filled), (byte)(b / filled), (byte)alpha);
            }
        }

        var result = new Texture2D(width, tall, TextureFormat.RGBA32, false);
        result.SetPixels32(pixels);
        result.Apply();
        return result;
    }

    // PNG'yi Unity'ye "bu bir 2D sprite" diye tanıtır
    private static void ImportAsSprite(string path, Vector2 pivot)
    {
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = PixelsPerUnit;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;

        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        settings.spritePivot = pivot;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
    }
}
