using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class LostTreasureImporter : AssetPostprocessor
{
    const string Root = "TheLostTreasure_Level1_Assets";

    void OnPreprocessTexture()
    {
        if (!assetPath.Contains(Root) || assetPath.Contains("/Previews/")) return;
        var t = (TextureImporter)assetImporter;
        t.textureType = TextureImporterType.Sprite;
        t.spriteImportMode = SpriteImportMode.Single;
        t.spritePixelsPerUnit = 32;
        t.filterMode = FilterMode.Point;
        t.textureCompression = TextureImporterCompression.Uncompressed;
        t.mipmapEnabled = false;
        if (assetPath.Contains("panel_9slice")) t.spriteBorder = new Vector4(10, 12, 10, 10);
    }

    [MenuItem("Tools/Lost Treasure/Create Animation Clips")]
    static void CreateClips()
    {
        var folders = AssetDatabase.GetAllAssetPaths()
            .Where(p => p.Contains(Root + "/Animations/") && AssetDatabase.IsValidFolder(p)
                        && Directory.GetFiles(p, "*.png").Length > 0);
        foreach (var folder in folders.ToArray())
        {
            var sprites = Directory.GetFiles(folder, "*.png").OrderBy(f => f)
                .Select(f => AssetDatabase.LoadAssetAtPath<Sprite>(f.Replace('\\', '/'))).ToArray();
            var name = Path.GetFileName(folder);
            var clip = new AnimationClip { frameRate = name == "run" ? 12 : 8 };
            var keys = new ObjectReferenceKeyframe[sprites.Length + 1];
            for (int i = 0; i <= sprites.Length; i++)
                keys[i] = new ObjectReferenceKeyframe {
                    time = i / clip.frameRate,
                    value = sprites[Mathf.Min(i, sprites.Length - 1)] };
            AnimationUtility.SetObjectReferenceCurve(clip,
                EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = name == "idle" || name == "run" || name == "walk"
                || name == "spin" || name == "float" || name == "active";
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            var owner = Path.GetFileName(Path.GetDirectoryName(folder));
            AssetDatabase.CreateAsset(clip, Path.GetDirectoryName(folder).Replace('\\', '/') + "/" + owner + "_" + name + ".anim");
        }
        AssetDatabase.SaveAssets();
    }
}
