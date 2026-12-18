using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;

// ANİMASYON KARELERİ ARACI (oyunun parçası değil).
// 3D modelin yürüme, koşma gibi hareketlerini kare kare çeker ve karakter başına TEK büyük resme (sprite sheet) dizer.
// Sonra kareleri karakterin görünüş kartına yazar. Menü: Tools → Animasyon Karelerini Çek
public static class SheetBaker
{
    private const string OutputFolder = "Assets/Art/Sprites/Sheets";
    private const int SheetWidth = 4096;
    private const int Gap = 2;             // kareler arasında boş piksel
    private const float Height = 1.5f;     // karakterin boyu (kostümsüz)
    private static readonly Quaternion Camera = Quaternion.Euler(30f, 0f, 0f);
    private static readonly (string name, float yaw)[] Views = { ("front", 180f), ("back", 0f), ("right", 90f), ("left", 270f) };

    private class Move
    {
        public CharacterPose pose;
        public string clip;         // modelin içindeki hareketin adı
        public int frames;
        public bool loop = true;    // döngüyse son kare = ilk kare, o yüzden sonu çekmeyiz
        public bool armsUp;         // elindekileri başının üstünde taşıyor
        public float lean;          // öne eğilme (derece)
        public float start;         // hareketin başından ne kadarını atla (0.6 = yüzde 60)
        public bool sidesOnly;      // önden ve arkadan da yandan çekilmiş kareleri kullan
    }

    private static Move Idle => new Move { pose = CharacterPose.Idle, clip = "idle", frames = 4 };
    private static Move Walk => new Move { pose = CharacterPose.Walk, clip = "walk", frames = 8 };
    private static Move Run  => new Move { pose = CharacterPose.Run, clip = "sprint", frames = 8 };
    private static Move Work => new Move { pose = CharacterPose.Work, clip = "interact-right", frames = 6 };

    [MenuItem("Tools/Animasyon Karelerini Çek")]
    public static void BakeAll()
    {
        Bake("Usta", "character-male-e", Costume.Chef, Idle, Walk, Run, Work,
            new Move { pose = CharacterPose.CarryIdle, clip = "idle", frames = 4, armsUp = true },
            new Move { pose = CharacterPose.CarryRun, clip = "sprint", frames = 8, armsUp = true },
            new Move { pose = CharacterPose.Hit, clip = "attack-melee-right", frames = 4, loop = false, start = 0.62f });
        Bake("Hirsiz", "character-male-g", Costume.Thief, Idle, Run, Work,
            new Move { pose = CharacterPose.Walk, clip = "walk", frames = 8, lean = 22f }, // sinsice, öne eğilerek
            new Move { pose = CharacterPose.Fall, clip = "die", frames = 6, loop = false, sidesOnly = true });
        Bake("Garson", "character-female-e", null, Idle, Walk, Work);
        Bake("MorCeketli", "character-female-d", null, Idle, Walk);
        Bake("Sakalli", "character-male-b", null, Idle, Walk);
        Bake("TakimElbiseli", "character-male-d", null, Idle, Walk);
        AssetDatabase.SaveAssets();
    }

    private static void Bake(string lookName, string modelName, Action<GameObject> dress, params Move[] moves)
    {
        string modelPath = "Assets/Art/Characters/" + modelName + ".fbx";
        AnimationClip[] clips = AssetDatabase.LoadAllAssetsAtPath(modelPath).OfType<AnimationClip>()
            .Where(c => !c.name.StartsWith("__preview__")).ToArray();

        var photos = new List<(string name, Texture2D image, Vector2 pivot)>();
        Scene scene = EditorSceneManager.NewPreviewScene();
        var tempMeshes = new List<Mesh>();
        try
        {
            var root = new GameObject("SheetBakerRoot");
            SceneManager.MoveGameObjectToScene(root, scene);
            GameObject body = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(modelPath), root.transform);

            clips.First(c => c.name == "idle").SampleAnimation(body, 0f);
            float modelHeight = SpriteBaker.WorldBounds(SpriteBaker.CollectParts(root, tempMeshes)).size.y;
            dress?.Invoke(body);
            root.transform.localScale = Vector3.one * (Height / modelHeight);

            foreach (Move move in moves)
            {
                AnimationClip clip = clips.First(c => c.name == move.clip);
                var shots = new List<(string name, List<SpriteBaker.Part> parts)>();
                foreach (var view in Views)
                {
                    if (move.sidesOnly && (view.name == "front" || view.name == "back")) continue;
                    root.transform.rotation = Quaternion.Euler(0f, view.yaw, 0f);
                    for (int i = 0; i < move.frames; i++)
                    {
                        float steps = move.loop ? move.frames : move.frames - 1;
                        clip.SampleAnimation(body, clip.length * Mathf.Lerp(move.start, 1f, i / steps));
                        Adjust(body, move);
                        shots.Add((move.pose + "_" + view.name + "_" + i, SpriteBaker.CollectParts(root, tempMeshes)));
                    }
                }

                // Bir hareketin bütün kareleri aynı çerçeveyle çekilir, yoksa karakter titrer.
                Rect frame = SpriteBaker.FindFrame(shots.SelectMany(s => s.parts), Camera);
                Texture2D[] images = shots.Select(s => SpriteBaker.Render(s.parts, frame, Camera)).ToArray();
                RectInt used = UsedArea(images);
                var foot = new Vector2(-frame.xMin, -frame.yMin) * SpriteBaker.PixelsPerUnit; // ayak bastığı yer (piksel)
                var pivot = new Vector2((foot.x - used.x) / used.width, (foot.y - used.y) / used.height);
                for (int i = 0; i < images.Length; i++) photos.Add((shots[i].name, Cut(images[i], used), pivot));
            }
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
            foreach (Mesh mesh in tempMeshes) UnityEngine.Object.DestroyImmediate(mesh);
        }

        string path = OutputFolder + "/" + lookName + ".png";
        SaveSheet(photos, path);
        FillLook(lookName, path, moves);
    }

    // Modelde hazır olmayan küçük duruş değişiklikleri
    private static void Adjust(GameObject body, Move move)
    {
        Transform Bone(string name) => body.GetComponentsInChildren<Transform>().First(t => t.name == name);

        if (move.lean != 0f)
        {
            Bone("torso").localRotation *= Quaternion.Euler(move.lean, 0f, 0f);
            Bone("head").localRotation *= Quaternion.Euler(-move.lean * 0.6f, 0f, 0f); // yine de önüne baksın
        }
        if (move.armsUp)
        {
            Bone("arm-left").localRotation = Quaternion.Euler(0f, 0f, -55f);
            Bone("arm-right").localRotation = Quaternion.Euler(0f, 0f, 55f);
        }
    }

    // Hiçbir karede kullanılmayan boş kenarları bul (hepsi için ortak).
    private static RectInt UsedArea(Texture2D[] images)
    {
        int width = images[0].width, tall = images[0].height;
        int left = width, right = 0, bottom = tall, top = 0;
        foreach (Texture2D image in images)
        {
            Color32[] pixels = image.GetPixels32();
            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].a == 0) continue;
                left = Mathf.Min(left, i % width);
                right = Mathf.Max(right, i % width);
                bottom = Mathf.Min(bottom, i / width);
                top = Mathf.Max(top, i / width);
            }
        }
        return new RectInt(left, bottom, right - left + 1, top - bottom + 1);
    }

    private static Texture2D Cut(Texture2D image, RectInt area)
    {
        var small = new Texture2D(area.width, area.height, TextureFormat.RGBA32, false);
        small.SetPixels(image.GetPixels(area.x, area.y, area.width, area.height));
        UnityEngine.Object.DestroyImmediate(image);
        return small;
    }

    // Kareleri soldan sağa, satır satır tek resme diz ve Unity'ye her karenin yerini söyle.
    private static void SaveSheet(List<(string name, Texture2D image, Vector2 pivot)> photos, string path)
    {
        var places = new List<RectInt>();
        int x = Gap, y = Gap, rowHeight = 0;
        foreach (var photo in photos)
        {
            if (x + photo.image.width + Gap > SheetWidth)
            {
                x = Gap;
                y += rowHeight + Gap;
                rowHeight = 0;
            }
            places.Add(new RectInt(x, y, photo.image.width, photo.image.height));
            x += photo.image.width + Gap;
            rowHeight = Mathf.Max(rowHeight, photo.image.height);
        }
        int tall = Mathf.CeilToInt((y + rowHeight + Gap) / 4f) * 4; // sıkıştırma 4'ün katını ister

        var sheet = new Texture2D(SheetWidth, tall, TextureFormat.RGBA32, false);
        sheet.SetPixels32(new Color32[SheetWidth * tall]);
        for (int i = 0; i < photos.Count; i++)
        {
            sheet.SetPixels32(places[i].x, places[i].y, places[i].width, places[i].height, photos[i].image.GetPixels32());
            UnityEngine.Object.DestroyImmediate(photos[i].image);
        }
        Directory.CreateDirectory(OutputFolder);
        File.WriteAllBytes(path, sheet.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(sheet);
        AssetDatabase.ImportAsset(path);

        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = SpriteBaker.PixelsPerUnit;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.maxTextureSize = 8192;
        importer.textureCompression = TextureImporterCompression.CompressedHQ;

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        ISpriteEditorDataProvider data = factory.GetSpriteEditorDataProviderFromObject(importer);
        data.InitSpriteEditorDataProvider();
        Dictionary<string, GUID> oldIds = data.GetSpriteRects().ToDictionary(r => r.name, r => r.spriteID); // tekrar çekince bağlantılar kopmasın
        SpriteRect[] rects = photos.Select((photo, i) => new SpriteRect
        {
            name = photo.name,
            spriteID = oldIds.TryGetValue(photo.name, out GUID id) ? id : GUID.Generate(),
            rect = new Rect(places[i].x, places[i].y, places[i].width, places[i].height),
            alignment = SpriteAlignment.Custom,
            pivot = photo.pivot
        }).ToArray();
        data.SetSpriteRects(rects);
        data.GetDataProvider<ISpriteNameFileIdDataProvider>()
            .SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));
        data.Apply();
        importer.SaveAndReimport();
    }

    private static void FillLook(string lookName, string sheetPath, Move[] moves)
    {
        Dictionary<string, Sprite> sprites = AssetDatabase.LoadAllAssetsAtPath(sheetPath).OfType<Sprite>().ToDictionary(s => s.name);
        var look = AssetDatabase.LoadAssetAtPath<CharacterLook>("Assets/Data/Looks/" + lookName + ".asset");
        look.moves = moves.Select(move =>
        {
            Sprite[] Frames(string view) => Enumerable.Range(0, move.frames).Select(i => sprites[move.pose + "_" + view + "_" + i]).ToArray();
            return new CharacterLook.MoveFrames
            {
                pose = move.pose,
                front = Frames(move.sidesOnly ? "right" : "front"),
                back = Frames(move.sidesOnly ? "left" : "back"),
                right = Frames("right"),
                left = Frames("left")
            };
        }).ToArray();
        EditorUtility.SetDirty(look);
    }
}
