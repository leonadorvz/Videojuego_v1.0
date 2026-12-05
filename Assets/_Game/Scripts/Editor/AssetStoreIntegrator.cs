using System;
using System.Collections.Generic;
using System.IO;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public static class AssetStoreIntegrator
{
    const string ScenesDir = "Assets/_Game/Scenes";
    const string PrefabsDir = "Assets/_Game/Prefabs";
    const string DesktopBuildDir = @"C:\Users\leonardo\Desktop\Videojuego_Build_Windows";

    static readonly string[] ThirdPartyRoots = {
        "Assets/ArtStore3D",
        "Assets/ithappy",
        "Assets/Low Poly AR Weapon Pack 1",
        "Assets/Low Poly ShotGun Weapon Pack 2",
        "Assets/OlegWER",
        "Assets/Survivalist",
        "Assets/Tiny Teacup Studio",
        "Assets/Volklight",
        "Assets/ZombieMale_AAB"
    };

    [MenuItem("Operacion Frontline/4. Integrar Asset Store Packs (Modelos 3D Reales + URP + Build)")]
    public static void IntegrateAllAndBuildWindows()
    {
        Debug.Log("[AssetStoreIntegrator] Iniciando conversión URP + integración de modelos 3D reales en 12 niveles...");
        ConvertAllThirdPartyMaterialsToURP();
        UpgradeEnemyPrefabsWithRealModels();
        UpgradeAll12LevelsWithRealAssets();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        BuildWindowsExecutable();
    }

    static void ConvertAllThirdPartyMaterialsToURP()
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null)
        {
            Debug.LogError("[AssetStoreIntegrator] URP/Lit shader not found!");
            return;
        }

        int converted = 0;
        List<string> existingRoots = new List<string>();
        foreach (string r in ThirdPartyRoots)
            if (AssetDatabase.IsValidFolder(r)) existingRoots.Add(r);

        if (existingRoots.Count == 0) return;

        string[] guids = AssetDatabase.FindAssets("t:Material", existingRoots.ToArray());
        foreach (string g in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(g);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) continue;

            string sName = mat.shader != null ? mat.shader.name : "";
            if (sName == "Universal Render Pipeline/Lit" || sName == "Universal Render Pipeline/Simple Lit" || sName == "Universal Render Pipeline/Unlit")
                continue;

            // Preserve textures & colors before switching shader
            Texture baseTex = null;
            if (mat.HasProperty("_BaseMap")) baseTex = mat.GetTexture("_BaseMap");
            if (baseTex == null && mat.HasProperty("_BaseColorMap")) baseTex = mat.GetTexture("_BaseColorMap");
            if (baseTex == null && mat.HasProperty("_MainTex")) baseTex = mat.GetTexture("_MainTex");

            Color baseCol = Color.white;
            if (mat.HasProperty("_BaseColor")) baseCol = mat.GetColor("_BaseColor");
            else if (mat.HasProperty("_Color")) baseCol = mat.GetColor("_Color");

            Texture bumpTex = null;
            if (mat.HasProperty("_BumpMap")) bumpTex = mat.GetTexture("_BumpMap");
            if (bumpTex == null && mat.HasProperty("_NormalMap")) bumpTex = mat.GetTexture("_NormalMap");

            mat.shader = urpLit;
            mat.SetColor("_BaseColor", baseCol);
            if (baseTex != null) mat.SetTexture("_BaseMap", baseTex);
            if (bumpTex != null)
            {
                mat.SetTexture("_BumpMap", bumpTex);
                mat.SetFloat("_BumpScale", 1.0f);
                mat.EnableKeyword("_NORMALMAP");
            }
            mat.SetFloat("_Smoothness", 0.30f);
            mat.SetFloat("_Metallic", 0.10f);
            EditorUtility.SetDirty(mat);
            converted++;
        }
        AssetDatabase.SaveAssets();
        Debug.Log($"[AssetStoreIntegrator] Materiales convertidos a URP/Lit: {converted}");
    }

    static void UpgradeEnemyPrefabsWithRealModels()
    {
        // Map each of the 5 enemy classes to a real imported 3D character prefab!
        ReplaceEnemyPrefabVisual(PrefabsDir + "/Enemy_Soldier.prefab", "Assets/ArtStore3D/Low Poly Insurgent/Prefab/Insurgent.prefab", 1.85f);
        ReplaceEnemyPrefabVisual(PrefabsDir + "/Enemy_Scout.prefab",   "Assets/Survivalist/Prefab/Survivalist (1).prefab",            1.80f);
        ReplaceEnemyPrefabVisual(PrefabsDir + "/Enemy_Sniper.prefab",  "Assets/Survivalist/Prefab/Survivalist (2).prefab",            1.85f);
        ReplaceEnemyPrefabVisual(PrefabsDir + "/Enemy_Heavy.prefab",   "Assets/ZombieMale_AAB/Prefabs/ZombieMale_AAB.prefab",         2.05f);
        ReplaceEnemyPrefabVisual(PrefabsDir + "/Enemy_Boss.prefab",    "Assets/ArtStore3D/Fat Zombie(Low Poly)/Prefab/FatZombie.prefab", 2.45f);
    }

    static void ReplaceEnemyPrefabVisual(string enemyPrefabPath, string modelAssetPath, float targetHeight)
    {
        GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(modelAssetPath);
        if (modelAsset == null)
        {
            Debug.LogWarning($"[AssetStoreIntegrator] Model not found: {modelAssetPath}");
            return;
        }

        GameObject root = PrefabUtility.LoadPrefabContents(enemyPrefabPath);
        try
        {
            // Remove old primitive children & EnemyAnimator (preserve CapsuleCollider, NavMeshAgent, Health, EnemyAI!)
            var oldAnim = root.GetComponent<EnemyAnimator>();
            if (oldAnim != null) UnityEngine.Object.DestroyImmediate(oldAnim);

            for (int i = root.transform.childCount - 1; i >= 0; i--)
                UnityEngine.Object.DestroyImmediate(root.transform.GetChild(i).gameObject);

            // Reset root scale to (1,1,1) and adjust CapsuleCollider to match character height
            root.transform.localScale = Vector3.one;
            CapsuleCollider cc = root.GetComponent<CapsuleCollider>();
            if (cc != null)
            {
                cc.height = targetHeight;
                cc.center = new Vector3(0f, targetHeight * 0.5f, 0f);
                cc.radius = Mathf.Clamp(targetHeight * 0.24f, 0.38f, 0.70f);
            }

            // Instantiate real 3D character as child
            GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
            visual.name = "CharacterModel";
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = Vector3.one;

            // Strip any third-party colliders, rigidbodies, cameras, audio listeners, or third-party MonoBehaviours
            StripNonVisualComponents(visual);

            // Auto-normalize scale & ground alignment using renderer bounds
            NormalizeHeightAndGround(visual, targetHeight);

            PrefabUtility.SaveAsPrefabAsset(root, enemyPrefabPath);
            Debug.Log($"[AssetStoreIntegrator] Updated {enemyPrefabPath} with real 3D model {modelAsset.name} (height={targetHeight}m)");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void StripNonVisualComponents(GameObject go)
    {
        foreach (var c in go.GetComponentsInChildren<Collider>(true)) UnityEngine.Object.DestroyImmediate(c);
        foreach (var rb in go.GetComponentsInChildren<Rigidbody>(true)) UnityEngine.Object.DestroyImmediate(rb);
        foreach (var cam in go.GetComponentsInChildren<Camera>(true)) UnityEngine.Object.DestroyImmediate(cam);
        foreach (var al in go.GetComponentsInChildren<AudioListener>(true)) UnityEngine.Object.DestroyImmediate(al);
        foreach (var nav in go.GetComponentsInChildren<NavMeshAgent>(true)) UnityEngine.Object.DestroyImmediate(nav);
        foreach (var l in go.GetComponentsInChildren<Light>(true)) UnityEngine.Object.DestroyImmediate(l);
        foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (mb != null) UnityEngine.Object.DestroyImmediate(mb);
        }
    }

    static Bounds CalculateHierarchyBounds(GameObject go)
    {
        Renderer[] rends = go.GetComponentsInChildren<Renderer>(true);
        if (rends.Length == 0) return new Bounds(go.transform.position, Vector3.one);
        Bounds b = rends[0].bounds;
        for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
        return b;
    }

    static void NormalizeHeightAndGround(GameObject visual, float targetHeight)
    {
        Bounds b = CalculateHierarchyBounds(visual);
        if (b.size.y > 0.01f)
        {
            float factor = targetHeight / b.size.y;
            visual.transform.localScale *= factor;
            b = CalculateHierarchyBounds(visual);
        }
        float yShift = visual.transform.parent.position.y - b.min.y;
        visual.transform.position += new Vector3(0f, yShift, 0f);
    }

    static GameObject PlaceRealProp(Transform parent, string assetPath, string name, Vector3 pos, float yaw, float targetHeight, bool addCollider = true)
    {
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (asset == null) return null;

        GameObject wrapper = new GameObject(name);
        wrapper.transform.SetParent(parent, false);
        wrapper.transform.position = pos;
        wrapper.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        wrapper.isStatic = true;

        GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(asset);
        visual.name = "Model";
        visual.transform.SetParent(wrapper.transform, false);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localRotation = Quaternion.identity;
        visual.transform.localScale = Vector3.one;

        StripNonVisualComponents(visual);

        if (targetHeight > 0f)
            NormalizeHeightAndGround(visual, targetHeight);

        foreach (Transform t in wrapper.GetComponentsInChildren<Transform>(true))
            t.gameObject.isStatic = true;

        if (addCollider)
        {
            Bounds worldB = CalculateHierarchyBounds(visual);
            BoxCollider bc = wrapper.AddComponent<BoxCollider>();
            bc.center = wrapper.transform.InverseTransformPoint(worldB.center);
            Vector3 localSize = new Vector3(
                Mathf.Max(0.5f, worldB.size.x * 0.92f),
                Mathf.Max(0.5f, worldB.size.y * 0.95f),
                Mathf.Max(0.5f, worldB.size.z * 0.92f)
            );
            // Adjust for yaw if 90/-90 deg
            bc.size = localSize;
        }
        return wrapper;
    }

    static void UpgradePlayerWeaponInScene(int levelNum)
    {
        GunRaycast gun = UnityEngine.Object.FindFirstObjectByType<GunRaycast>();
        if (gun == null) return;

        string weaponPath;
        if (levelNum <= 3)      weaponPath = "Assets/Low Poly AR Weapon Pack 1/Prefabs/Weapons/AR_A_1.prefab";
        else if (levelNum <= 6) weaponPath = "Assets/Low Poly AR Weapon Pack 1/Prefabs/Weapons/AR_B.prefab";
        else if (levelNum <= 9) weaponPath = "Assets/ArtStore3D/Low Poly Insurgent/Prefab/Ak47.prefab";
        else                    weaponPath = "Assets/Low Poly AR Weapon Pack 1/Prefabs/Weapons/AR_E.prefab";

        GameObject weaponAsset = AssetDatabase.LoadAssetAtPath<GameObject>(weaponPath);
        if (weaponAsset == null) return;

        Transform gunT = gun.transform;
        Transform muzzle = gunT.Find("MuzzlePoint");

        // Remove old primitive gun geometry (keep MuzzlePoint!)
        for (int i = gunT.childCount - 1; i >= 0; i--)
        {
            Transform child = gunT.GetChild(i);
            if (child == muzzle) continue;
            UnityEngine.Object.DestroyImmediate(child.gameObject);
        }

        GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(weaponAsset);
        visual.name = "FPS_WeaponModel";
        visual.transform.SetParent(gunT, false);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localRotation = Quaternion.identity;
        visual.transform.localScale = Vector3.one;
        StripNonVisualComponents(visual);

        // Normalize weapon length to ~0.75m and orient longest axis along +Z (forward)
        Bounds b = CalculateHierarchyBounds(visual);
        float maxAxis = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
        if (maxAxis > 0.001f)
        {
            float scale = 0.72f / maxAxis;
            visual.transform.localScale = Vector3.one * scale;
            // If longest axis is X, rotate 90 deg around Y so barrel points along +Z
            if (b.size.x > b.size.z * 1.2f)
                visual.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
        }

        // Center weapon nicely in view
        Bounds nb = CalculateHierarchyBounds(visual);
        Vector3 localCenter = gunT.InverseTransformPoint(nb.center);
        visual.transform.localPosition -= localCenter;
    }

    static void UpgradeAll12LevelsWithRealAssets()
    {
        // Real military asset paths from imported packs
        string pTower1     = "Assets/ithappy/Military_Free/Prefabs/Buildings/Tower_003.prefab";
        string pTower2     = "Assets/Tiny Teacup Studio/Military Base Pack/Prefabs/Buildings/Tower1.prefab";
        string pRadio      = "Assets/ithappy/Military_Free/Prefabs/Buildings/Radiostation_001.prefab";
        string pTent1      = "Assets/ithappy/Military_Free/Prefabs/Buildings/Tent_002.prefab";
        string pTent2      = "Assets/ithappy/Military_Free/Prefabs/Buildings/Tent_010.prefab";
        string pHangar1    = "Assets/Tiny Teacup Studio/Military Base Pack/Prefabs/Buildings/Hangar1.prefab";
        string pHangar2    = "Assets/Tiny Teacup Studio/Military Base Pack/Prefabs/Buildings/Hangar2.prefab";
        string pGarage     = "Assets/Tiny Teacup Studio/Military Base Pack/Prefabs/Buildings/Garage1.prefab";
        string pTank       = "Assets/ithappy/Military_Free/Prefabs/Vehicles/Tank_006.prefab";
        string pHummer     = "Assets/ithappy/Military_Free/Prefabs/Vehicles/Hummer_003.prefab";
        string pHeli       = "Assets/ithappy/Military_Free/Prefabs/Vehicles/Helicopter_001.prefab";
        string pBtr        = "Assets/Volklight/BTR/BIRP/Prefab/BTR (BIRP).prefab";
        string pHedgehog   = "Assets/ithappy/Military_Free/Prefabs/Decorations/Hedgehog_001.prefab";
        string pMortar     = "Assets/ithappy/Military_Free/Prefabs/Decorations/Mortar_001.prefab";
        string pContainer1 = "Assets/Tiny Teacup Studio/Military Base Pack/Prefabs/Props/Container1.prefab";
        string pContainer2 = "Assets/Tiny Teacup Studio/Military Base Pack/Prefabs/Props/Container2.prefab";
        string pBarrier    = "Assets/ithappy/Military_Free/Prefabs/Decorations/Barrier_008.prefab";
        string pTires      = "Assets/ithappy/Military_Free/Prefabs/Decorations/Tires_001.prefab";
        string pGenerator  = "Assets/ithappy/Military_Free/Prefabs/Vehicles/Generator_004.prefab";

        for (int level = 1; level <= 12; level++)
        {
            string scenePath = $"{ScenesDir}/Level{level:00}.unity";
            Scene s = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            GameObject env = GameObject.Find("Environment");
            if (env != null)
            {
                // Replace procedural Towers, Houses, and BattleTanks with real Asset Store Military Buildings & Vehicles!
                RemoveByPrefix(env.transform, "Tower_");
                RemoveByPrefix(env.transform, "BattleTank_");
                RemoveByPrefix(env.transform, "House_");
                RemoveByPrefix(env.transform, "MilitaryReal_");

                // Real Watchtowers
                PlaceRealProp(env.transform, level % 2 == 0 ? pTower2 : pTower1, "MilitaryReal_Tower_West", new Vector3(-28f, 0f, 18f), 35f, 8.5f);
                PlaceRealProp(env.transform, level % 2 == 0 ? pTower1 : pTower2, "MilitaryReal_Tower_East", new Vector3( 28f, 0f, 18f), -35f, 8.5f);

                // Real Military Buildings (Hangars, Garages, Radio Station, Military Tents!)
                if (level <= 4)
                {
                    PlaceRealProp(env.transform, pTent1,  "MilitaryReal_Tent_West",  new Vector3(-28f, 0f, -15f), 90f,  4.2f);
                    PlaceRealProp(env.transform, pRadio,  "MilitaryReal_Radio_East", new Vector3( 28f, 0f, -12f), -90f, 5.2f);
                }
                else if (level <= 8)
                {
                    PlaceRealProp(env.transform, pGarage,  "MilitaryReal_Garage_West", new Vector3(-28f, 0f, -14f), 90f,  5.5f);
                    PlaceRealProp(env.transform, pHangar1, "MilitaryReal_Hangar_East", new Vector3( 27f, 0f, -10f), -90f, 6.2f);
                }
                else
                {
                    PlaceRealProp(env.transform, pHangar2, "MilitaryReal_Hangar_West", new Vector3(-27f, 0f, -13f), 90f,  6.5f);
                    PlaceRealProp(env.transform, pRadio,   "MilitaryReal_Radio_East",  new Vector3( 28f, 0f, -12f), -90f, 5.5f);
                    PlaceRealProp(env.transform, pTent2,   "MilitaryReal_Tent_North",  new Vector3(-24f, 0f,  30f), 140f, 4.2f);
                }

                // Real Military Vehicles (Tank, Hummer, BTR Armored APC, Helicopter!)
                PlaceRealProp(env.transform, pTank, "MilitaryReal_Tank_01", new Vector3(level % 2 == 0 ? -12f : 12f, 0f, 4f), level * 28f, 2.9f);
                PlaceRealProp(env.transform, pHummer, "MilitaryReal_Hummer_01", new Vector3(level % 2 == 0 ? 18f : -18f, 0f, -20f), -35f, 2.3f);

                if (level >= 5)
                    PlaceRealProp(env.transform, pBtr, "MilitaryReal_BTR_01", new Vector3(-20f, 0f, 2f), 115f, 2.8f);
                if (level >= 7)
                    PlaceRealProp(env.transform, pHeli, "MilitaryReal_Helicopter_01", new Vector3(24f, 0f, 28f), -135f, 4.0f);

                // Shipping Containers, Anti-Tank Hedgehogs, Mortar, Tires & Generator!
                PlaceRealProp(env.transform, pContainer1, "MilitaryReal_Container_L", new Vector3(-22f, 0f, -25f), 0f, 2.9f);
                PlaceRealProp(env.transform, pContainer2, "MilitaryReal_Container_R", new Vector3( 22f, 0f, -24f), 15f, 2.9f);
                PlaceRealProp(env.transform, pHedgehog,   "MilitaryReal_Hedgehog_1",  new Vector3(-4f, 0f, -20f), 20f, 1.3f);
                PlaceRealProp(env.transform, pHedgehog,   "MilitaryReal_Hedgehog_2",  new Vector3( 4f, 0f, -20f), -25f, 1.3f);
                PlaceRealProp(env.transform, pMortar,     "MilitaryReal_Mortar",      new Vector3( 0f, 0f,  25f), 180f, 1.4f);
                PlaceRealProp(env.transform, pTires,      "MilitaryReal_Tires",       new Vector3(-11f, 0f, -15f), 0f, 1.1f);
                PlaceRealProp(env.transform, pGenerator,  "MilitaryReal_Generator",   new Vector3( 15f, 0f, -15f), 45f, 1.6f);
                PlaceRealProp(env.transform, pBarrier,    "MilitaryReal_Barrier_Mid", new Vector3( 0f,  0f, -13f), 0f, 1.3f);
            }

            // Upgrade Player FPS Gun visual to real 3D AR / AK47!
            UpgradePlayerWeaponInScene(level);

            // Re-bake NavMeshSurface cleanly around all new real 3D structures & vehicles!
            NavMeshSurface nav = UnityEngine.Object.FindFirstObjectByType<NavMeshSurface>();
            if (nav != null)
            {
                nav.BuildNavMesh();
                EditorUtility.SetDirty(nav);
            }

            // Re-snap all enemies onto valid NavMesh positions so none get stuck inside new buildings/tanks!
            foreach (EnemyAI ai in UnityEngine.Object.FindObjectsByType<EnemyAI>(FindObjectsSortMode.None))
            {
                if (NavMesh.SamplePosition(ai.transform.position, out NavMeshHit hit, 10f, NavMesh.AllAreas))
                {
                    ai.transform.position = hit.position;
                    EditorUtility.SetDirty(ai.transform);
                }
            }

            EditorSceneManager.SaveScene(s);
            Debug.Log($"[AssetStoreIntegrator] Level{level:00} upgraded with real 3D assets & NavMesh re-baked.");
        }
    }

    static void RemoveByPrefix(Transform parent, string prefix)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Transform child = parent.GetChild(i);
            if (child.name.StartsWith(prefix))
                UnityEngine.Object.DestroyImmediate(child.gameObject);
        }
    }

    static void BuildWindowsExecutable()
    {
        if (Directory.Exists(DesktopBuildDir))
            Directory.Delete(DesktopBuildDir, true);
        Directory.CreateDirectory(DesktopBuildDir);

        string[] scenes = new string[13];
        scenes[0] = ScenesDir + "/MainMenu.unity";
        for (int i = 1; i <= 12; i++)
            scenes[i] = $"{ScenesDir}/Level{i:00}.unity";

        BuildPlayerOptions opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = Path.Combine(DesktopBuildDir, "OperacionFrontline.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(opts);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.LogError($"[AssetStoreIntegrator] Build FAILED: {report.summary.result} (Errors: {report.summary.totalErrors})");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }
        Debug.Log($"[AssetStoreIntegrator] Build SUCCEEDED: {opts.locationPathName} ({report.summary.totalSize / (1024 * 1024)} MB)");
    }
}
