using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class L5Builder
{
    const string Dir = "Assets/Khaled_Level5/";
    const string ScenePath = "Assets/Scenes/Khaled-level5.unity";
    const string Source = "Assets/Scenes/Bashar-level1.unity";
    const float LavaTop = -4f;
    const string GateArt = "Assets/Bashar1/TheLostTreasure_Level1_Assets/TheLostTreasure_Level1_Assets/Animations/Gate/opening/Gate_opening_0";
    static Transform root;

    [MenuItem("Tools/Build Khaled Level 5")]
    static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (System.IO.File.Exists(ScenePath) &&
            !EditorUtility.DisplayDialog("Rebuild?", "This replaces your Level 5 scene and any hand edits.", "Replace", "Cancel")) return;

        if (!ImportTextures()) return;
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        AssetDatabase.DeleteAsset(ScenePath);
        AssetDatabase.CopyAsset(Source, ScenePath);
        var scene = EditorSceneManager.OpenScene(ScenePath);

        // keep the wired-up shared objects, remove level 1 content
        foreach (var go in scene.GetRootGameObjects())
            if (!go.GetComponentInChildren<PlayerController>(true) && !go.GetComponentInChildren<Camera>(true) &&
                !go.GetComponentInChildren<Canvas>(true) && !go.GetComponentInChildren<UnityEngine.EventSystems.EventSystem>(true))
                Object.DestroyImmediate(go);

        var player = scene.GetRootGameObjects().Select(g => g.GetComponentInChildren<PlayerController>(true)).First(p => p);
        var cam = scene.GetRootGameObjects().Select(g => g.GetComponentInChildren<Camera>(true)).First(c => c);
        // level 1 hangs its blue sky on the camera; it would hide our background
        foreach (var sky in cam.GetComponentsInChildren<SpriteRenderer>(true))
            Object.DestroyImmediate(sky.gameObject);
        root = new GameObject("Level5").transform;
        player.transform.position = new Vector3(0, 1, 0);
        cam.transform.position = new Vector3(0, 2, -10);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.12f, 0.02f, 0.05f);

        var bg = Make("Background", "background", 0, 0, -100);
        bg.transform.SetParent(cam.transform, false);
        bg.transform.localPosition = new Vector3(0, 0, 20);
        bg.transform.localScale = Vector3.one * (cam.orthographicSize * 2f / 11.25f * 1.4f);

        // 1. safe start
        Ground(-6, 14, 0);
        for (int i = 0; i < 5; i++) Coin(3 + i * 2, 1);
        float x = 14;

        // 2. precise jumps with fireballs
        for (int i = 0; i < 8; i++)
        {
            float top = i % 2;
            Coin(x + 1.1f, top + 1.8f);
            if (i == 2 || i == 5) Fireball(x + 1.1f, i * 0.4f);
            x += 2.2f;
            Ground(x, x + 3, top, false);
            x += 3;
        }

        // 3. blob shelf and spikes
        x += 2;
        Ground(x, x + 18, 0);
        Enemy("blob", x + 6, 0.55f, 3, 2);
        Spike(x + 13, 0);
        for (int i = 0; i < 6; i++) Coin(x + 3 + i * 2.4f, 2);
        x += 18;

        // 4. fire bats
        for (int i = 0; i < 5; i++)
        {
            Coin(x + 0.7f, 2); Coin(x + 1.8f, 2);
            x += 2.5f;
            if (i == 4) break;
            Ground(x, x + 4, 0, false);
            if (i % 2 == 1) Enemy("bat", x + 2, 2.6f, 1.5f, 2.5f);
            x += 4;
        }

        // 5. checkpoint in the middle
        Ground(x, x + 10, 0);
        var flag = Make("Checkpoint", "flag", x + 4, 0.75f, 1);
        Trigger(flag);
        flag.AddComponent<L5Checkpoint>();
        for (int i = 0; i < 3; i++) Coin(x + 6 + i, 1);
        x += 10;

        // 6. fast moving platforms
        for (int i = 0; i < 4; i++)
        {
            var m = Block("Mover", "platform", x + 4.5f, -0.5f, 3, 1);
            m.layer = LayerMask.NameToLayer("Ground");
            m.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            m.AddComponent<L5MovingPlatform>().speed = 2.2f + i * 0.35f;
            for (int c = 0; c < 3; c++) Coin(x + 2.5f + c * 2, 1.5f);
            if (i % 2 == 1) Fireball(x + 0.5f, i);
            x += 9;
            Ground(x, x + 2.5f, 0, false);
            x += 2.5f;
        }

        // 7. climb to the crater
        for (int i = 1; i <= 6; i++)
        {
            x += 2;
            Ground(x, x + 3, i, false);
            Coin(x + 1.5f, i + 1.2f);
            if (i == 3 || i == 5) Fireball(x - 1, i * 0.5f, 12);
            x += 3;
        }

        // 8. crater: artifact and exit
        x += 2;
        Ground(x, x + 30, 6);
        Enemy("blob", x + 7, 6.55f, 3, 3);
        Spike(x + 13, 6); Spike(x + 18, 6);
        for (int i = 0; i < 6; i++) Coin(x + 4 + i * 3, 8);

        var gem = Make("Artifact", "gem", x + 22, 7, 2);
        gem.tag = "Artifact";
        Trigger(gem);

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/T-Use/exit.prefab");
        var gate = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        gate.transform.position = new Vector3(x + 27, 7.25f, 0);
        gate.transform.localScale = Vector3.one;

        // lava under everything
        float width = x + 60;
        var lava = Block("Lava", "lava", width / 2 - 15, LavaTop - 2, width, 4);
        lava.tag = "DeathZone";
        lava.GetComponent<BoxCollider2D>().isTrigger = true;

        // the shared gate animation points at a missing picture and makes the door vanish, so L5Gate plays the frames
        gate.GetComponent<Animator>().enabled = false;
        var opening = gate.AddComponent<L5Gate>();
        opening.frames = Enumerable.Range(0, 6).Select(i => AssetDatabase.LoadAssetAtPath<Sprite>(GateArt + i + ".png")).ToArray();
        gate.GetComponent<SpriteRenderer>().sprite = opening.frames[0];
        foreach (var part in gate.GetComponents<Component>()) PrefabUtility.RecordPrefabInstancePropertyModifications(part);

        // the screen layout was made for 1920x1080; scale it so hearts and buttons fit any window
        foreach (var scaler in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<UnityEngine.UI.CanvasScaler>(true)))
        {
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            PrefabUtility.RecordPrefabInstancePropertyModifications(scaler);
        }
        // these were placed from the screen centre and slid off wide phone screens
        PinToCorner(scene, "JumpBtn", new Vector2(1, 0), new Vector2(-130, 51));
        PinToCorner(scene, "HeartsContainer", new Vector2(0, 1), new Vector2(54, -131));

        player.nextSceneName = "MainMenu"; // change when Level 6 exists
        PrefabUtility.RecordPrefabInstancePropertyModifications(player);
        PrefabUtility.RecordPrefabInstancePropertyModifications(player.transform);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        var list = EditorBuildSettings.scenes.ToList();
        if (list.All(s => s.path != ScenePath))
        {
            list.Add(new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
        }
        Debug.Log("Level 5 built. Coins: " + root.Cast<Transform>().Count(t => t.name == "Coin"));
    }

    // reimports the art and checks every image really became a sprite
    static bool ImportTextures()
    {
        string[] names = { "background", "bat", "coin", "fireball", "flag", "blob", "gem", "lava", "platform", "rock", "spike" };
        bool ok = true;
        foreach (var name in names)
        {
            string path = Dir + "Textures/" + name + ".png";
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
            if (AssetDatabase.LoadAssetAtPath<Sprite>(path) != null) continue;
            Debug.LogError("Level 5 NOT built. Image did not load as a sprite: " + path);
            ok = false;
        }
        return ok;
    }

    static void PinToCorner(UnityEngine.SceneManagement.Scene scene, string name, Vector2 corner, Vector2 offset)
    {
        var rect = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<RectTransform>(true)).First(r => r.name == name);
        rect.anchorMin = rect.anchorMax = corner;
        rect.anchoredPosition = offset;
        PrefabUtility.RecordPrefabInstancePropertyModifications(rect);
    }

    static GameObject Make(string name, string art, float x, float y, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root);
        go.transform.position = new Vector3(x, y, 0);
        var r = go.AddComponent<SpriteRenderer>();
        r.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Dir + "Textures/" + art + ".png");
        r.sortingOrder = order;
        return go;
    }

    static GameObject Block(string name, string art, float x, float y, float w, float h)
    {
        var go = Make(name, art, x, y, 0);
        var r = go.GetComponent<SpriteRenderer>();
        r.drawMode = SpriteDrawMode.Tiled;
        r.size = new Vector2(w, h);
        go.AddComponent<BoxCollider2D>().size = new Vector2(w, h);
        return go;
    }

    static void Ground(float x0, float x1, float top, bool solidColumn = true)
    {
        float h = solidColumn ? top - LavaTop + 1 : 1;
        var go = Block("Ground", solidColumn ? "rock" : "platform", (x0 + x1) / 2, top - h / 2, x1 - x0, h);
        go.layer = LayerMask.NameToLayer("Ground");
    }

    static BoxCollider2D Trigger(GameObject go)
    {
        var c = go.AddComponent<BoxCollider2D>();
        c.isTrigger = true;
        return c;
    }

    static void Coin(float x, float y)
    {
        var go = Make("Coin", "coin", x, y, 2);
        go.tag = "Coin";
        Trigger(go);
    }

    static void Spike(float x, float top)
    {
        var go = Make("Spike", "spike", x, top + 0.25f, 2);
        Trigger(go).size = new Vector2(0.8f, 0.4f);
        go.AddComponent<L5Hazard>();
    }

    static void Fireball(float x, float delay, float height = 7)
    {
        var go = Make("Fireball", "fireball", x, LavaTop - 1, 1);
        go.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        Trigger(go).size = new Vector2(0.7f, 0.7f);
        var f = go.AddComponent<L5Fireball>();
        f.delay = delay;
        f.height = height;
        go.AddComponent<L5Hazard>();
    }

    static void Enemy(string art, float x, float y, float range, float speed)
    {
        var go = Make(art, art, x, y, 3);
        go.tag = "Enemy";
        go.AddComponent<BoxCollider2D>().size = art == "blob" ? new Vector2(1.05f, 0.85f) : new Vector2(0.9f, 0.8f);
        var rb = go.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        if (art == "bat") rb.bodyType = RigidbodyType2D.Kinematic;
        var p = go.AddComponent<EnemyPatrol>();
        p.moveDistance = range;
        p.speed = speed;
    }
}
