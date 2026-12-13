using System.IO;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ProfessorFeedbackUpgrader
{
    const string ScenesDir = "Assets/_Game/Scenes";
    const string PrefabsDir = "Assets/_Game/Prefabs";
    const string MaterialsDir = "Assets/_Game/Materials";
    const string DesktopBuildDir = @"C:\Users\leonardo\Desktop\Videojuego_Build_Windows";
    const string OneDriveBuildDir = @"C:\Users\leonardo\OneDrive\Desktop\videojuego_leo";

    static TMP_FontAsset uiFont;
    static Material matMetal, matWood;

    [MenuItem("Operacion Frontline/5. Aplicar Mejoras del Profesor (Colliders, Torres, Headshot, Armas y Miras)")]
    public static void ApplyAllProfessorFixesAndBuild()
    {
        Debug.Log("[ProfessorUpgrader] Aplicando mejoras: sin paredes invisibles, galpones/tiendas transitables, torres escalables, Headshot 1 tiro, 4 Armas + Miras Clic Derecho...");
        LoadHelpers();
        AddHeadshotHitboxesToEnemyPrefabs();
        UpgradeMainMenuWithArmoryTab();
        UpgradeAll12Levels();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        BuildAndSyncWindows();
    }

    static void LoadHelpers()
    {
        uiFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        if (uiFont == null)
        {
            string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset");
            if (guids.Length > 0) uiFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }
        matMetal = AssetDatabase.LoadAssetAtPath<Material>(MaterialsDir + "/Metal_Mat.mat");
        matWood  = AssetDatabase.LoadAssetAtPath<Material>(MaterialsDir + "/Crate_Mat.mat");
    }

    static void AddHeadshotHitboxesToEnemyPrefabs()
    {
        var specs = new (string path, float height)[] {
            (PrefabsDir + "/Enemy_Soldier.prefab", 1.85f),
            (PrefabsDir + "/Enemy_Scout.prefab",   1.80f),
            (PrefabsDir + "/Enemy_Sniper.prefab",  1.85f),
            (PrefabsDir + "/Enemy_Heavy.prefab",   2.05f),
            (PrefabsDir + "/Enemy_Boss.prefab",    2.45f)
        };

        foreach (var (path, height) in specs)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                // Shorten body CapsuleCollider to neck height so head SphereCollider is never occluded!
                CapsuleCollider cc = root.GetComponent<CapsuleCollider>();
                if (cc != null)
                {
                    float bodyH = height * 0.76f;
                    cc.height = bodyH;
                    cc.center = new Vector3(0f, bodyH * 0.5f, 0f);
                }

                // Remove old HeadHitbox if re-running
                Transform existing = root.transform.Find("HeadHitbox");
                if (existing != null) Object.DestroyImmediate(existing.gameObject);

                GameObject headObj = new GameObject("HeadHitbox");
                headObj.transform.SetParent(root.transform, false);
                headObj.transform.localPosition = new Vector3(0f, height * 0.88f, 0f);

                SphereCollider sc = headObj.AddComponent<SphereCollider>();
                sc.radius = Mathf.Clamp(height * 0.145f, 0.24f, 0.38f);
                sc.isTrigger = false;

                headObj.AddComponent<HitboxHead>();

                PrefabUtility.SaveAsPrefabAsset(root, path);
                Debug.Log($"[ProfessorUpgrader] Headshot Hitbox added to {path} (headY={height * 0.88f:F2}m, r={sc.radius:F2}m)");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }

    static void UpgradeMainMenuWithArmoryTab()
    {
        string path = ScenesDir + "/MainMenu.unity";
        Scene s = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        MainMenu menu = Object.FindFirstObjectByType<MainMenu>();
        GameObject bg = GameObject.Find("BackgroundPanel");
        if (menu == null || bg == null) return;

        // Remove old armory UI if re-running
        DestroyChildIfExists(bg.transform, "BtnArmas");
        DestroyChildIfExists(bg.transform, "WeaponSelectPanel");
        DestroyChildIfExists(bg.transform, "EquippedWeaponBanner");

        // Reposition main buttons cleanly to fit ARMAS tab
        RepositionAnchor(bg.transform, "BtnJugar",   new Vector2(0.5f, 0.69f));
        RepositionAnchor(bg.transform, "BtnNiveles", new Vector2(0.36f, 0.59f));
        RepositionAnchor(bg.transform, "BtnSalir",   new Vector2(0.5f, 0.50f));

        // Add ARMAS / ARMERÍA button right beside SELECTOR DE 12 NIVELES!
        Button btnArmas = CreateButton(bg.transform, "BtnArmas", "ARMAS / ARMERÍA", new Vector2(0.64f, 0.59f), new Vector2(340, 56), new Color(0.62f, 0.42f, 0.14f), 24);
        UnityEventTools.AddPersistentListener(btnArmas.onClick, menu.ToggleWeaponSelect);

        // Equipped weapon status banner
        TMP_Text equippedLabel = CreateTMPText(bg.transform, "EquippedWeaponBanner", "ARMA EQUIPADA: AR-A1 (Mira Holográfica 1.6x)", 21, FontStyles.Bold, new Color(0.45f, 0.95f, 0.55f),
            new Vector2(0.5f, 0.43f), new Vector2(0.5f, 0.43f), new Vector2(1050, 38), Vector2.zero, TextAlignmentOptions.Center);

        // Weapon Selection Panel (same area as LevelSelectPanel, toggled cleanly!)
        GameObject weaponPanel = CreatePanel(bg.transform, "WeaponSelectPanel",
            new Vector2(0.5f, 0.24f), new Vector2(0.5f, 0.24f), new Vector2(1180, 260), Vector2.zero, new Color(0.11f, 0.14f, 0.18f, 0.96f));

        CreateTMPText(weaponPanel.transform, "ArmoryTitle", "ESCOGER ARMA PRINCIPAL (TAMBIÉN PUEDES CAMBIAR EN PARTIDA CON TECLAS 1, 2, 3, 4 · CLIC DER: MIRA)", 19, FontStyles.Bold, new Color(0.96f, 0.86f, 0.44f),
            new Vector2(0.5f, 0.88f), new Vector2(0.5f, 0.88f), new Vector2(1140, 36), Vector2.zero, TextAlignmentOptions.Center);

        var cards = new (string label, Color col)[] {
            ("1. AR-A1\nMira Holográfica 1.6x\nDaño: 25 | Equilibrado",    new Color(0.20f, 0.42f, 0.30f)),
            ("2. AR-B TÁCTICO\nPunto Rojo 1.5x\nDaño: 20 | Muy Rápido",    new Color(0.20f, 0.36f, 0.52f)),
            ("3. AK-47\nMira ACOG 2.0x\nDaño: 35 | Alto Impacto",          new Color(0.56f, 0.34f, 0.16f)),
            ("4. DMR FRANCOTIRADOR\nMira Telescópica 3.2x\nDaño: 55 | Silenciado", new Color(0.54f, 0.18f, 0.26f))
        };

        for (int i = 0; i < cards.Length; i++)
        {
            float x = -420f + i * 280f;
            Button wb = CreateButton(weaponPanel.transform, $"BtnWeapon_{i}", cards[i].label, new Vector2(0.5f, 0.44f), new Vector2(256, 148), cards[i].col, 19);
            wb.GetComponent<RectTransform>().anchoredPosition = new Vector2(x, -10f);
            UnityEventTools.AddIntPersistentListener(wb.onClick, menu.SelectWeapon, i);
        }
        weaponPanel.SetActive(false);

        // Update controls hint to include Right-Click Scope & 1-4 Weapons
        Transform hint = bg.transform.Find("ControlsHint");
        if (hint != null)
        {
            TMP_Text ht = hint.GetComponent<TMP_Text>();
            if (ht != null) ht.text = "WASD Mover | SHIFT Correr | ESPACIO Saltar | CLIC IZQ Disparar | CLIC DER Mira (Zoom) | 1-4 Armas | R Recargar | ESC Pausa";
        }

        SetSerializedField(menu, "weaponSelectPanel", weaponPanel);
        SetSerializedField(menu, "selectedWeaponLabel", equippedLabel);

        EditorSceneManager.SaveScene(s);
        Debug.Log("[ProfessorUpgrader] MainMenu upgraded with Armory / Weapon Selector tab.");
    }

    static void UpgradeAll12Levels()
    {
        for (int level = 1; level <= 12; level++)
        {
            string scenePath = $"{ScenesDir}/Level{level:00}.unity";
            Scene s = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            GameObject env = GameObject.Find("Environment");
            if (env != null)
            {
                FixInvisibleWallsAndBuildTowerRamps(env.transform);
            }

            SetupAll4WeaponsWithOpticsOnPlayer();
            UpgradeLevelHUDWithScopesAndHeadshot();

            // Re-bake NavMeshSurface with exact MeshColliders
            NavMeshSurface nav = Object.FindFirstObjectByType<NavMeshSurface>();
            if (nav != null)
            {
                nav.BuildNavMesh();
                EditorUtility.SetDirty(nav);
            }

            // Ensure enemies remain cleanly on NavMesh
            foreach (EnemyAI ai in Object.FindObjectsByType<EnemyAI>(FindObjectsSortMode.None))
            {
                if (NavMesh.SamplePosition(ai.transform.position, out NavMeshHit hit, 10f, NavMesh.AllAreas))
                {
                    ai.transform.position = hit.position;
                    EditorUtility.SetDirty(ai.transform);
                }
            }

            EditorSceneManager.SaveScene(s);
            Debug.Log($"[ProfessorUpgrader] Level{level:00} fixed (exact MeshColliders, enterable buildings, climbable towers, 4 weapons+optics, ADS HUD).");
        }
    }

    static void FixInvisibleWallsAndBuildTowerRamps(Transform env)
    {
        // Remove any previously generated ramps if re-running
        for (int i = env.childCount - 1; i >= 0; i--)
        {
            if (env.GetChild(i).name.StartsWith("TowerAccessRamp_"))
                Object.DestroyImmediate(env.GetChild(i).gameObject);
        }

        for (int i = 0; i < env.childCount; i++)
        {
            Transform child = env.GetChild(i);
            if (!child.name.StartsWith("MilitaryReal_")) continue;

            // Remove the giant bounding BoxCollider that caused invisible walls and blocked hangars/tents/towers!
            BoxCollider giantBox = child.GetComponent<BoxCollider>();
            if (giantBox != null) Object.DestroyImmediate(giantBox);

            // Add accurate MeshColliders directly on every actual mesh so doors/interiors are 100% enterable and silhouettes have no invisible walls!
            MeshFilter[] filters = child.GetComponentsInChildren<MeshFilter>(true);
            foreach (MeshFilter mf in filters)
            {
                if (mf.sharedMesh == null) continue;
                MeshCollider mc = mf.gameObject.GetComponent<MeshCollider>();
                if (mc == null) mc = mf.gameObject.AddComponent<MeshCollider>();
                mc.sharedMesh = mf.sharedMesh;
                mc.convex = false;
            }

            // If this is a Watchtower -> build a smooth walkable ramp + solid upper lookout platform so the player can climb up and snipe!
            if (child.name.Contains("Tower"))
            {
                BuildClimbableRampForTower(env, child);
            }
        }
    }

    static void BuildClimbableRampForTower(Transform env, Transform tower)
    {
        Bounds b = CalculateBounds(tower.gameObject);
        float deckY = Mathf.Clamp(b.min.y + b.size.y * 0.62f, 4.2f, 5.6f);

        GameObject rampRoot = new GameObject("TowerAccessRamp_" + tower.name);
        rampRoot.transform.SetParent(env, false);

        // Direction from tower toward the center of the arena (so ramp always opens cleanly toward the playable battlefield!)
        Vector3 toCenter = (new Vector3(0f, 0f, 0f) - new Vector3(tower.position.x, 0f, tower.position.z)).normalized;
        if (toCenter.sqrMagnitude < 0.01f) toCenter = Vector3.back;
        Quaternion facing = Quaternion.LookRotation(toCenter, Vector3.up);

        rampRoot.transform.position = new Vector3(tower.position.x, 0f, tower.position.z);
        rampRoot.transform.rotation = facing;
        rampRoot.isStatic = true;

        // Solid lookout floor deck right inside/beside the top of the tower
        float platformZ = 2.6f;
        CreateStaticBox(rampRoot.transform, "LookoutDeck", new Vector3(0f, deckY, platformZ), new Vector3(3.4f, 0.25f, 3.2f), matWood);
        // Waist-high protective railings on 3 sides of the lookout deck (open toward ramp)
        CreateStaticBox(rampRoot.transform, "Rail_Back",  new Vector3(0f, deckY + 0.65f, platformZ - 1.55f), new Vector3(3.4f, 1.05f, 0.16f), matMetal);
        CreateStaticBox(rampRoot.transform, "Rail_Left",  new Vector3(-1.62f, deckY + 0.65f, platformZ),     new Vector3(0.16f, 1.05f, 3.2f), matMetal);
        CreateStaticBox(rampRoot.transform, "Rail_Right", new Vector3( 1.62f, deckY + 0.65f, platformZ),     new Vector3(0.16f, 1.05f, 3.2f), matMetal);

        // Support pillars under the lookout deck
        CreateStaticBox(rampRoot.transform, "Post_FL", new Vector3(-1.5f, deckY * 0.5f, platformZ + 1.4f), new Vector3(0.24f, deckY, 0.24f), matMetal);
        CreateStaticBox(rampRoot.transform, "Post_FR", new Vector3( 1.5f, deckY * 0.5f, platformZ + 1.4f), new Vector3(0.24f, deckY, 0.24f), matMetal);

        // Smooth walkable access ramp (~28 degrees slope — super easy for CharacterController to climb!)
        float horizRun = deckY / Mathf.Tan(28f * Mathf.Deg2Rad); // ~9.4m run for 5m height
        float rampLen  = Mathf.Sqrt(horizRun * horizRun + deckY * deckY);
        float rampStartZ = platformZ + 1.55f;
        float rampMidZ   = rampStartZ + horizRun * 0.5f;

        GameObject ramp = CreateStaticBox(rampRoot.transform, "WalkableRamp", new Vector3(0f, deckY * 0.5f - 0.08f, rampMidZ), new Vector3(1.85f, 0.22f, rampLen + 0.4f), matWood);
        ramp.transform.localRotation = Quaternion.Euler(28f, 0f, 0f);

        // Side handrails along the ramp
        GameObject railL = CreateStaticBox(rampRoot.transform, "RampRail_L", new Vector3(-0.92f, deckY * 0.5f + 0.48f, rampMidZ), new Vector3(0.10f, 0.85f, rampLen), matMetal);
        railL.transform.localRotation = Quaternion.Euler(28f, 0f, 0f);
        GameObject railR = CreateStaticBox(rampRoot.transform, "RampRail_R", new Vector3( 0.92f, deckY * 0.5f + 0.48f, rampMidZ), new Vector3(0.10f, 0.85f, rampLen), matMetal);
        railR.transform.localRotation = Quaternion.Euler(28f, 0f, 0f);
    }

    static GameObject CreateStaticBox(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        go.isStatic = true;
        if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static void SetupAll4WeaponsWithOpticsOnPlayer()
    {
        GunRaycast gun = Object.FindFirstObjectByType<GunRaycast>();
        if (gun == null) return;

        Transform gunT = gun.transform;
        Transform muzzle = gunT.Find("MuzzlePoint");

        // Remove previous weapon visual children (keep MuzzlePoint!)
        for (int i = gunT.childCount - 1; i >= 0; i--)
        {
            Transform c = gunT.GetChild(i);
            if (c == muzzle) continue;
            Object.DestroyImmediate(c.gameObject);
        }

        var defs = new (string name, string weaponPath, string opticPath)[] {
            ("Weapon_0_AR_A1", "Assets/Low Poly AR Weapon Pack 1/Prefabs/Weapons/AR_A_1.prefab", "Assets/Low Poly AR Weapon Pack 1/Prefabs/Attachments/Optics/Optics/Optic_A.prefab"),
            ("Weapon_1_AR_B",  "Assets/Low Poly AR Weapon Pack 1/Prefabs/Weapons/AR_B.prefab",   "Assets/Low Poly AR Weapon Pack 1/Prefabs/Attachments/Optics/Optics/Optic_C.prefab"),
            ("Weapon_2_AK47",  "Assets/ArtStore3D/Low Poly Insurgent/Prefab/Ak47.prefab",        "Assets/Low Poly AR Weapon Pack 1/Prefabs/Attachments/Optics/Optics/Optic_F.prefab"),
            ("Weapon_3_DMR",   "Assets/Low Poly AR Weapon Pack 1/Prefabs/Weapons/AR_D.prefab",   "Assets/Low Poly AR Weapon Pack 1/Prefabs/Attachments/Optics/Optics/Optic_L.prefab")
        };

        GameObject[] models = new GameObject[defs.Length];
        for (int i = 0; i < defs.Length; i++)
        {
            GameObject holder = new GameObject(defs[i].name);
            holder.transform.SetParent(gunT, false);
            holder.transform.localPosition = Vector3.zero;
            holder.transform.localRotation = Quaternion.identity;

            GameObject wAsset = AssetDatabase.LoadAssetAtPath<GameObject>(defs[i].weaponPath);
            if (wAsset != null)
            {
                GameObject wVis = (GameObject)PrefabUtility.InstantiatePrefab(wAsset);
                wVis.name = "Mesh";
                wVis.transform.SetParent(holder.transform, false);
                wVis.transform.localPosition = Vector3.zero;
                wVis.transform.localRotation = Quaternion.identity;
                StripColliders(wVis);

                Bounds b = CalculateBounds(wVis);
                float maxAxis = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
                if (maxAxis > 0.001f)
                {
                    float targetLen = (i == 3) ? 0.92f : 0.72f;
                    float scale = targetLen / maxAxis;
                    wVis.transform.localScale = Vector3.one * scale;
                    if (b.size.x > b.size.z * 1.2f)
                        wVis.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
                }
                Bounds nb = CalculateBounds(wVis);
                Vector3 localCenter = holder.transform.InverseTransformPoint(nb.center);
                wVis.transform.localPosition -= localCenter;

                // For Sniper DMR (weapon 3), attach a real tactical Suppressor on the front barrel!
                if (i == 3)
                {
                    GameObject supAsset = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low Poly AR Weapon Pack 1/Prefabs/Attachments/Barrels/Muzzles/Muzzle_Suppressor_E.prefab");
                    if (supAsset != null)
                    {
                        GameObject supVis = (GameObject)PrefabUtility.InstantiatePrefab(supAsset);
                        supVis.name = "SniperSuppressor";
                        supVis.transform.SetParent(holder.transform, false);
                        StripColliders(supVis);
                        Bounds sb = CalculateBounds(supVis);
                        float sMax = Mathf.Max(sb.size.x, Mathf.Max(sb.size.y, sb.size.z));
                        if (sMax > 0.001f)
                        {
                            supVis.transform.localScale = Vector3.one * (0.24f / sMax);
                            if (sb.size.x > sb.size.z * 1.2f)
                                supVis.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
                        }
                        Bounds finalWB = CalculateBounds(wVis);
                        Vector3 muzzleTip = holder.transform.InverseTransformPoint(new Vector3(finalWB.center.x, finalWB.center.y + 0.02f, finalWB.max.z));
                        supVis.transform.localPosition = muzzleTip + new Vector3(0f, 0f, 0.10f);
                    }
                }

                // Mount 3D Optic Scope right on top of receiver!
                GameObject oAsset = AssetDatabase.LoadAssetAtPath<GameObject>(defs[i].opticPath);
                if (oAsset != null)
                {
                    GameObject oVis = (GameObject)PrefabUtility.InstantiatePrefab(oAsset);
                    oVis.name = "OpticSight";
                    oVis.transform.SetParent(holder.transform, false);
                    StripColliders(oVis);

                    Bounds ob = CalculateBounds(oVis);
                    float oMax = Mathf.Max(ob.size.x, Mathf.Max(ob.size.y, ob.size.z));
                    if (oMax > 0.001f)
                    {
                        float oScale = (i == 3 ? 0.25f : 0.11f) / oMax;
                        oVis.transform.localScale = Vector3.one * oScale;
                        if (ob.size.x > ob.size.z * 1.2f)
                            oVis.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
                    }
                    Bounds finalWeaponB = CalculateBounds(wVis);
                    Vector3 topCenter = holder.transform.InverseTransformPoint(new Vector3(finalWeaponB.center.x, finalWeaponB.max.y, finalWeaponB.center.z));
                    oVis.transform.localPosition = topCenter + new Vector3(0f, 0.015f, -0.04f);
                }
            }

            holder.SetActive(i == 0);
            models[i] = holder;
        }

        // Assign weaponModels array to GunRaycast via SerializedObject
        SerializedObject so = new SerializedObject(gun);
        SerializedProperty arr = so.FindProperty("weaponModels");
        if (arr != null)
        {
            arr.arraySize = models.Length;
            for (int i = 0; i < models.Length; i++)
                arr.GetArrayElementAtIndex(i).objectReferenceValue = models[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(gun);
        }
    }

    static void UpgradeLevelHUDWithScopesAndHeadshot()
    {
        ShooterHUD hud = Object.FindFirstObjectByType<ShooterHUD>();
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (hud == null || canvas == null) return;

        DestroyChildIfExists(canvas.transform, "WeaponText");
        DestroyChildIfExists(canvas.transform, "HeadshotText");
        DestroyChildIfExists(canvas.transform, "AdsDotOverlay");
        DestroyChildIfExists(canvas.transform, "SniperScopeOverlay");

        // Bottom-left Weapon name & key hint
        TMP_Text weaponText = CreateTMPText(canvas.transform, "WeaponText", "AR-A1  [1-4: Cambiar | Clic Der.: Mira]", 22, FontStyles.Bold, new Color(0.85f, 0.92f, 1f),
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(820, 40), new Vector2(430, 42), TextAlignmentOptions.Left);

        // Headshot banner above center crosshair
        TMP_Text headshotText = CreateTMPText(canvas.transform, "HeadshotText", "¡HEADSHOT! (1 TIRO)", 34, FontStyles.Bold, new Color(1f, 0.85f, 0.15f),
            new Vector2(0.5f, 0.58f), new Vector2(0.5f, 0.58f), new Vector2(520, 50), Vector2.zero, TextAlignmentOptions.Center);
        headshotText.raycastTarget = false;
        headshotText.gameObject.SetActive(false);

        // ADS Red-Dot / Holographic Sight Overlay (100% clear center view!)
        GameObject adsDot = new GameObject("AdsDotOverlay");
        adsDot.transform.SetParent(canvas.transform, false);
        RectTransform adsRt = adsDot.AddComponent<RectTransform>();
        adsRt.anchorMin = new Vector2(0.5f, 0.5f);
        adsRt.anchorMax = new Vector2(0.5f, 0.5f);
        adsRt.sizeDelta = new Vector2(240, 240);
        // Subtle open holographic ring borders (never blocks center!)
        CreateHudBar(adsDot.transform, "FrameTop",    new Vector2(0,  95),  new Vector2(190, 4), new Color(0.08f, 0.08f, 0.10f, 0.72f));
        CreateHudBar(adsDot.transform, "FrameBottom", new Vector2(0, -95),  new Vector2(190, 4), new Color(0.08f, 0.08f, 0.10f, 0.72f));
        CreateHudBar(adsDot.transform, "FrameLeft",   new Vector2(-95, 0),  new Vector2(4, 190), new Color(0.08f, 0.08f, 0.10f, 0.72f));
        CreateHudBar(adsDot.transform, "FrameRight",  new Vector2( 95, 0),  new Vector2(4, 190), new Color(0.08f, 0.08f, 0.10f, 0.72f));
        // Crisp red-dot center reticle
        CreateHudBar(adsDot.transform, "Dot",    new Vector2(0, 0),    new Vector2(7, 7),   new Color(1f, 0.12f, 0.12f, 0.98f));
        CreateHudBar(adsDot.transform, "TickL",  new Vector2(-28, 0),  new Vector2(20, 2),  new Color(1f, 0.25f, 0.25f, 0.80f));
        CreateHudBar(adsDot.transform, "TickR",  new Vector2( 28, 0),  new Vector2(20, 2),  new Color(1f, 0.25f, 0.25f, 0.80f));
        CreateHudBar(adsDot.transform, "TickT",  new Vector2(0,  28),  new Vector2(2, 20),  new Color(1f, 0.25f, 0.25f, 0.80f));
        CreateHudBar(adsDot.transform, "TickB",  new Vector2(0, -28),  new Vector2(2, 20),  new Color(1f, 0.25f, 0.25f, 0.80f));
        adsDot.SetActive(false);

        // Sniper Telescopic Scope Overlay (for AR-E 3.2x Zoom!)
        GameObject scope = new GameObject("SniperScopeOverlay");
        scope.transform.SetParent(canvas.transform, false);
        RectTransform scRt = scope.AddComponent<RectTransform>();
        scRt.anchorMin = Vector2.zero;
        scRt.anchorMax = Vector2.one;
        scRt.offsetMin = Vector2.zero;
        scRt.offsetMax = Vector2.zero;

        // Dark outer scope borders framing a crisp central telescopic aperture
        CreateAnchoredBar(scope.transform, "MaskLeft",   new Vector2(0f, 0f),    new Vector2(0.24f, 1f), new Color(0f, 0f, 0f, 0.94f));
        CreateAnchoredBar(scope.transform, "MaskRight",  new Vector2(0.76f, 0f), new Vector2(1f, 1f),    new Color(0f, 0f, 0f, 0.94f));
        CreateAnchoredBar(scope.transform, "MaskTop",    new Vector2(0.24f,0.86f),new Vector2(0.76f,1f), new Color(0f, 0f, 0f, 0.94f));
        CreateAnchoredBar(scope.transform, "MaskBottom", new Vector2(0.24f,0f),  new Vector2(0.76f,0.14f),new Color(0f, 0f, 0f, 0.94f));

        // Fine sniper crosshair lines + mil-dots + red center dot
        CreateHudBar(scope.transform, "CrossH", new Vector2(0, 0), new Vector2(1000, 2), new Color(0.05f, 0.05f, 0.05f, 0.95f));
        CreateHudBar(scope.transform, "CrossV", new Vector2(0, 0), new Vector2(2, 780),  new Color(0.05f, 0.05f, 0.05f, 0.95f));
        CreateHudBar(scope.transform, "CenterRed", new Vector2(0, 0), new Vector2(7, 7), new Color(1f, 0.1f, 0.1f, 1f));
        CreateHudBar(scope.transform, "Mil1", new Vector2(0, -45), new Vector2(18, 2), new Color(0.1f, 0.1f, 0.1f, 0.9f));
        CreateHudBar(scope.transform, "Mil2", new Vector2(0, -90), new Vector2(14, 2), new Color(0.1f, 0.1f, 0.1f, 0.9f));
        scope.SetActive(false);

        // Place overlays BEHIND EndPanel/PausePanel so menus always stay on top
        scope.transform.SetSiblingIndex(1);
        adsDot.transform.SetSiblingIndex(2);

        SetSerializedField(hud, "weaponText", weaponText);
        SetSerializedField(hud, "headshotText", headshotText);
        SetSerializedField(hud, "adsDotOverlay", adsDot);
        SetSerializedField(hud, "sniperScopeOverlay", scope);
    }

    static void CreateHudBar(Transform parent, string name, Vector2 pos, Vector2 size, Color col)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = go.AddComponent<Image>();
        img.color = col;
        img.raycastTarget = false;
    }

    static void CreateAnchoredBar(Transform parent, string name, Vector2 min, Vector2 max, Color col)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        Image img = go.AddComponent<Image>();
        img.color = col;
        img.raycastTarget = false;
    }

    static void StripColliders(GameObject go)
    {
        foreach (var c in go.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
        foreach (var rb in go.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(rb);
    }

    static Bounds CalculateBounds(GameObject go)
    {
        Renderer[] rends = go.GetComponentsInChildren<Renderer>(true);
        if (rends.Length == 0) return new Bounds(go.transform.position, Vector3.one);
        Bounds b = rends[0].bounds;
        for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
        return b;
    }

    static void DestroyChildIfExists(Transform parent, string name)
    {
        Transform t = parent.Find(name);
        if (t != null) Object.DestroyImmediate(t.gameObject);
    }

    static void RepositionAnchor(Transform parent, string name, Vector2 anchor)
    {
        Transform t = parent.Find(name);
        if (t == null) return;
        RectTransform rt = t.GetComponent<RectTransform>();
        if (rt != null) { rt.anchorMin = anchor; rt.anchorMax = anchor; rt.anchoredPosition = Vector2.zero; }
    }

    static GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 sizeDelta, Vector2 anchoredPos, Color color)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        RectTransform rt = panel.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.sizeDelta = sizeDelta;
        rt.anchoredPosition = anchoredPos;
        panel.AddComponent<Image>().color = color;
        return panel;
    }

    static TMP_Text CreateTMPText(Transform parent, string name, string text, float fontSize, FontStyles style, Color color,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 sizeDelta, Vector2 anchoredPos, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.sizeDelta = sizeDelta;
        rt.anchoredPosition = anchoredPos;
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        if (uiFont != null) tmp.font = uiFont;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = align;
        return tmp;
    }

    static Button CreateButton(Transform parent, string name, string label, Vector2 anchor, Vector2 size, Color bgColor, float fontSize)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);
        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.sizeDelta = size;
        rt.anchoredPosition = Vector2.zero;
        btnObj.AddComponent<Image>().color = bgColor;
        Button btn = btnObj.AddComponent<Button>();
        CreateTMPText(btnObj.transform, "Label", label, fontSize, FontStyles.Bold, Color.white,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, TextAlignmentOptions.Center);
        return btn;
    }

    static void SetSerializedField(Object target, string fieldName, Object value)
    {
        SerializedObject so = new SerializedObject(target);
        SerializedProperty prop = so.FindProperty(fieldName);
        if (prop != null)
        {
            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }
    }

    static void BuildAndSyncWindows()
    {
        if (Directory.Exists(DesktopBuildDir)) Directory.Delete(DesktopBuildDir, true);
        Directory.CreateDirectory(DesktopBuildDir);

        string[] scenes = new string[13];
        scenes[0] = ScenesDir + "/MainMenu.unity";
        for (int i = 1; i <= 12; i++) scenes[i] = $"{ScenesDir}/Level{i:00}.unity";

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
            Debug.LogError($"[ProfessorUpgrader] Build FAILED: {report.summary.result}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }
        Debug.Log($"[ProfessorUpgrader] Build SUCCEEDED: {opts.locationPathName} ({report.summary.totalSize / (1024 * 1024)} MB)");
    }
}
