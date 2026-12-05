using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ProjectBuilder
{
    const string GameRoot = "Assets/_Game";
    const string ScenesDir = GameRoot + "/Scenes";
    const string MaterialsDir = GameRoot + "/Materials";
    const string TexturesDir = GameRoot + "/Textures";
    const string PrefabsDir = GameRoot + "/Prefabs";
    const string DesktopBuildDir = @"C:\Users\leonardo\Desktop\Videojuego_Build_Windows";

    struct LevelConfig
    {
        public int Number;
        public string Title;
        public int Soldiers;
        public int Scouts;
        public int Heavies;
        public int Snipers;
        public bool HasBoss;
        public int BaseEnemyHealth;
        public float BaseSpeed;
        public int BaseDamage;
        public float AttackInterval;
        public float DetectionDist;
        public float AttackDist;
        public int ReserveAmmo;
        public int MedkitCount;
        public int AmmoBoxCount;
        public Color SunColor;
        public float SunIntensity;
        public Vector3 SunEuler;
        public Color AmbientColor;
        public Color FogColor;
        public float FogDensity;
        public int LayoutStyle;
    }

    static readonly LevelConfig[] Levels = new LevelConfig[]
    {
        new LevelConfig { Number=1,  Title="NIVEL 1: PUESTO DE AVANZADA",      Soldiers=3, Scouts=0, Heavies=0, Snipers=0, HasBoss=false, BaseEnemyHealth=50,  BaseSpeed=2.8f, BaseDamage=8,  AttackInterval=1.20f, DetectionDist=14f, AttackDist=9f,  ReserveAmmo=48, MedkitCount=2, AmmoBoxCount=1, SunColor=new Color(0.95f,0.92f,0.85f), SunIntensity=1.25f, SunEuler=new Vector3(45,-30,0), AmbientColor=new Color(0.42f,0.45f,0.48f), FogColor=new Color(0.62f,0.66f,0.70f), FogDensity=0.004f, LayoutStyle=0 },
        new LevelConfig { Number=2,  Title="NIVEL 2: PERÍMETRO SUR",           Soldiers=3, Scouts=1, Heavies=0, Snipers=0, HasBoss=false, BaseEnemyHealth=55,  BaseSpeed=3.1f, BaseDamage=9,  AttackInterval=1.15f, DetectionDist=16f, AttackDist=10f, ReserveAmmo=48, MedkitCount=2, AmmoBoxCount=1, SunColor=new Color(0.98f,0.90f,0.78f), SunIntensity=1.20f, SunEuler=new Vector3(40,-45,0), AmbientColor=new Color(0.40f,0.42f,0.44f), FogColor=new Color(0.60f,0.62f,0.65f), FogDensity=0.005f, LayoutStyle=1 },
        new LevelConfig { Number=3,  Title="NIVEL 3: DEPÓSITO DE SUMINISTROS", Soldiers=3, Scouts=2, Heavies=0, Snipers=0, HasBoss=false, BaseEnemyHealth=60,  BaseSpeed=3.4f, BaseDamage=10, AttackInterval=1.10f, DetectionDist=17f, AttackDist=10.5f,ReserveAmmo=42, MedkitCount=2, AmmoBoxCount=1, SunColor=new Color(0.92f,0.90f,0.84f), SunIntensity=1.15f, SunEuler=new Vector3(50,-20,0), AmbientColor=new Color(0.38f,0.40f,0.42f), FogColor=new Color(0.55f,0.58f,0.60f), FogDensity=0.006f, LayoutStyle=2 },
        new LevelConfig { Number=4,  Title="NIVEL 4: TRINCHERAS DEL ESTE",     Soldiers=4, Scouts=2, Heavies=0, Snipers=0, HasBoss=false, BaseEnemyHealth=65,  BaseSpeed=3.6f, BaseDamage=11, AttackInterval=1.05f, DetectionDist=18f, AttackDist=11f, ReserveAmmo=36, MedkitCount=2, AmmoBoxCount=1, SunColor=new Color(0.88f,0.86f,0.82f), SunIntensity=1.10f, SunEuler=new Vector3(38,-60,0), AmbientColor=new Color(0.36f,0.38f,0.40f), FogColor=new Color(0.50f,0.52f,0.54f), FogDensity=0.007f, LayoutStyle=3 },
        new LevelConfig { Number=5,  Title="NIVEL 5: SECTOR INDUSTRIAL",       Soldiers=4, Scouts=2, Heavies=1, Snipers=0, HasBoss=false, BaseEnemyHealth=75,  BaseSpeed=3.8f, BaseDamage=12, AttackInterval=1.00f, DetectionDist=20f, AttackDist=12f, ReserveAmmo=36, MedkitCount=1, AmmoBoxCount=2, SunColor=new Color(0.95f,0.82f,0.68f), SunIntensity=1.10f, SunEuler=new Vector3(32,-75,0), AmbientColor=new Color(0.35f,0.34f,0.35f), FogColor=new Color(0.52f,0.48f,0.44f), FogDensity=0.007f, LayoutStyle=0 },
        new LevelConfig { Number=6,  Title="NIVEL 6: RUINAS URBANAS",          Soldiers=4, Scouts=2, Heavies=1, Snipers=1, HasBoss=false, BaseEnemyHealth=80,  BaseSpeed=4.0f, BaseDamage=13, AttackInterval=0.95f, DetectionDist=22f, AttackDist=13f, ReserveAmmo=36, MedkitCount=1, AmmoBoxCount=2, SunColor=new Color(0.96f,0.75f,0.58f), SunIntensity=1.05f, SunEuler=new Vector3(26,-90,0), AmbientColor=new Color(0.34f,0.32f,0.33f), FogColor=new Color(0.48f,0.44f,0.42f), FogDensity=0.008f, LayoutStyle=1 },
        new LevelConfig { Number=7,  Title="NIVEL 7: PUENTE FORTIFICADO",      Soldiers=4, Scouts=3, Heavies=1, Snipers=1, HasBoss=false, BaseEnemyHealth=85,  BaseSpeed=4.2f, BaseDamage=14, AttackInterval=0.90f, DetectionDist=24f, AttackDist=14f, ReserveAmmo=32, MedkitCount=1, AmmoBoxCount=2, SunColor=new Color(0.84f,0.85f,0.92f), SunIntensity=1.00f, SunEuler=new Vector3(48,-110,0),AmbientColor=new Color(0.32f,0.35f,0.40f), FogColor=new Color(0.44f,0.48f,0.54f), FogDensity=0.009f, LayoutStyle=2 },
        new LevelConfig { Number=8,  Title="NIVEL 8: BASE DE COMUNICACIONES",  Soldiers=4, Scouts=3, Heavies=2, Snipers=1, HasBoss=false, BaseEnemyHealth=90,  BaseSpeed=4.4f, BaseDamage=15, AttackInterval=0.85f, DetectionDist=25f, AttackDist=15f, ReserveAmmo=32, MedkitCount=1, AmmoBoxCount=2, SunColor=new Color(0.98f,0.64f,0.42f), SunIntensity=0.95f, SunEuler=new Vector3(18,-120,0),AmbientColor=new Color(0.32f,0.28f,0.30f), FogColor=new Color(0.45f,0.36f,0.34f), FogDensity=0.010f, LayoutStyle=3 },
        new LevelConfig { Number=9,  Title="NIVEL 9: ASALTO NOCTURNO",         Soldiers=4, Scouts=3, Heavies=2, Snipers=2, HasBoss=false, BaseEnemyHealth=95,  BaseSpeed=4.6f, BaseDamage=16, AttackInterval=0.80f, DetectionDist=26f, AttackDist=16f, ReserveAmmo=28, MedkitCount=1, AmmoBoxCount=2, SunColor=new Color(0.45f,0.55f,0.78f), SunIntensity=0.75f, SunEuler=new Vector3(55,-140,0),AmbientColor=new Color(0.22f,0.25f,0.34f), FogColor=new Color(0.14f,0.17f,0.24f), FogDensity=0.013f, LayoutStyle=0 },
        new LevelConfig { Number=10, Title="NIVEL 10: BÚNKER BLINDADO",        Soldiers=4, Scouts=4, Heavies=2, Snipers=2, HasBoss=false, BaseEnemyHealth=100, BaseSpeed=4.8f, BaseDamage=17, AttackInterval=0.78f, DetectionDist=28f, AttackDist=17f, ReserveAmmo=28, MedkitCount=1, AmmoBoxCount=2, SunColor=new Color(0.65f,0.70f,0.78f), SunIntensity=0.85f, SunEuler=new Vector3(60,-155,0),AmbientColor=new Color(0.28f,0.30f,0.34f), FogColor=new Color(0.28f,0.30f,0.34f), FogDensity=0.011f, LayoutStyle=1 },
        new LevelConfig { Number=11, Title="NIVEL 11: LÍNEA CRÍTICA",          Soldiers=5, Scouts=4, Heavies=3, Snipers=2, HasBoss=false, BaseEnemyHealth=110, BaseSpeed=5.1f, BaseDamage=18, AttackInterval=0.72f, DetectionDist=30f, AttackDist=18f, ReserveAmmo=24, MedkitCount=1, AmmoBoxCount=3, SunColor=new Color(0.95f,0.55f,0.38f), SunIntensity=0.90f, SunEuler=new Vector3(22,-165,0),AmbientColor=new Color(0.30f,0.24f,0.24f), FogColor=new Color(0.36f,0.26f,0.24f), FogDensity=0.011f, LayoutStyle=2 },
        new LevelConfig { Number=12, Title="NIVEL 12: CIUDADELA FRONTLINE",    Soldiers=4, Scouts=4, Heavies=3, Snipers=3, HasBoss=true,  BaseEnemyHealth=120, BaseSpeed=5.4f, BaseDamage=20, AttackInterval=0.68f, DetectionDist=32f, AttackDist=19f, ReserveAmmo=24, MedkitCount=2, AmmoBoxCount=3, SunColor=new Color(0.88f,0.45f,0.35f), SunIntensity=0.85f, SunEuler=new Vector3(20,-180,0),AmbientColor=new Color(0.28f,0.22f,0.24f), FogColor=new Color(0.26f,0.20f,0.22f), FogDensity=0.012f, LayoutStyle=3 },
    };

    static Material matGround, matWall, matCrate, matMetal, matBrick, matVehicle, matGun, matMedkit, matMedkitCross, matAmmo;
    static Material matSoldier, matScout, matHeavy, matSniper, matBoss, matHelmet;
    static TMP_FontAsset uiFont;

    [MenuItem("Operacion Frontline/1. Generar Proyecto Completo (12 Niveles)")]
    public static void BuildAllContent()
    {
        Debug.Log("[ProjectBuilder] Iniciando generación completa de Operación Frontline (12 niveles)...");
        EnsureDirectories();
        ConfigureTextures();
        CreateMaterials();
        EnsureTMPFont();
        CreatePrefabs();
        CreateMainMenuScene();

        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(ScenesDir + "/MainMenu.unity", true)
        };

        for (int i = 0; i < Levels.Length; i++)
        {
            string scenePath = $"{ScenesDir}/Level{Levels[i].Number:00}.unity";
            CreateLevelScene(Levels[i], scenePath);
            buildScenes.Add(new EditorBuildSettingsScene(scenePath, true));
        }

        EditorBuildSettings.scenes = buildScenes.ToArray();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ProjectBuilder] ¡Proyecto completo generado (MainMenu + Level01..Level12)!");
    }

    [MenuItem("Operacion Frontline/2. Compilar Windows x86_64 al Escritorio")]
    public static void BuildWindowsExecutable()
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
            Debug.LogError($"[ProjectBuilder] Build FAILED: {report.summary.result} (Errors: {report.summary.totalErrors})");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }
        Debug.Log($"[ProjectBuilder] Build SUCCEEDED: {opts.locationPathName} ({report.summary.totalSize / (1024 * 1024)} MB)");
    }

    public static void BuildAllAndCompileWindows()
    {
        BuildAllContent();
        BuildWindowsExecutable();
    }

    static void EnsureDirectories()
    {
        string[] dirs = { ScenesDir, MaterialsDir, TexturesDir, PrefabsDir };
        foreach (string d in dirs)
        {
            if (!Directory.Exists(d)) Directory.CreateDirectory(d);
        }
        AssetDatabase.Refresh();
    }

    static void ConfigureTextures()
    {
        string[] normalFiles = {
            TexturesDir + "/Ground_Normal.jpg",
            TexturesDir + "/Concrete_Normal.jpg",
            TexturesDir + "/WoodCrate_Normal.jpg",
            TexturesDir + "/MetalPlate_Normal.jpg",
            TexturesDir + "/BrickWall_Normal.jpg"
        };
        foreach (string path in normalFiles)
        {
            TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti != null && ti.textureType != TextureImporterType.NormalMap)
            {
                ti.textureType = TextureImporterType.NormalMap;
                ti.SaveAndReimport();
            }
        }
    }

    static Material CreateOrUpdateURPMaterial(string name, string albedoPath, string normalPath, Color tint, Vector2 tiling, float smoothness = 0.25f, float metallic = 0f)
    {
        string matPath = $"{MaterialsDir}/{name}.mat";
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) urpLit = Shader.Find("Standard");

        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            mat = new Material(urpLit);
            AssetDatabase.CreateAsset(mat, matPath);
        }
        else
        {
            mat.shader = urpLit;
        }

        mat.SetColor("_BaseColor", tint);
        mat.SetFloat("_Smoothness", smoothness);
        mat.SetFloat("_Metallic", metallic);

        if (!string.IsNullOrEmpty(albedoPath))
        {
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(albedoPath);
            if (tex != null)
            {
                mat.SetTexture("_BaseMap", tex);
                mat.SetTextureScale("_BaseMap", tiling);
            }
        }
        if (!string.IsNullOrEmpty(normalPath))
        {
            Texture2D nor = AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath);
            if (nor != null)
            {
                mat.SetTexture("_BumpMap", nor);
                mat.SetFloat("_BumpScale", 0.9f);
                mat.EnableKeyword("_NORMALMAP");
            }
        }

        EditorUtility.SetDirty(mat);
        return mat;
    }

    static void CreateMaterials()
    {
        matGround      = CreateOrUpdateURPMaterial("Ground_Mat",  TexturesDir + "/Ground_Albedo.jpg",     TexturesDir + "/Ground_Normal.jpg",     new Color(0.85f, 0.80f, 0.72f), new Vector2(18, 18), 0.15f, 0f);
        matWall        = CreateOrUpdateURPMaterial("Wall_Mat",    TexturesDir + "/Concrete_Albedo.jpg",   TexturesDir + "/Concrete_Normal.jpg",   new Color(0.80f, 0.80f, 0.78f), new Vector2(8, 1),   0.20f, 0f);
        matCrate       = CreateOrUpdateURPMaterial("Crate_Mat",   TexturesDir + "/WoodCrate_Albedo.jpg",  TexturesDir + "/WoodCrate_Normal.jpg",  new Color(0.90f, 0.82f, 0.70f), new Vector2(1, 1),   0.25f, 0f);
        matMetal       = CreateOrUpdateURPMaterial("Metal_Mat",   TexturesDir + "/MetalPlate_Albedo.jpg", TexturesDir + "/MetalPlate_Normal.jpg", new Color(0.65f, 0.68f, 0.64f), new Vector2(2, 1),   0.55f, 0.65f);
        matBrick       = CreateOrUpdateURPMaterial("Brick_Mat",   TexturesDir + "/BrickWall_Albedo.jpg",  TexturesDir + "/BrickWall_Normal.jpg",  new Color(0.85f, 0.78f, 0.74f), new Vector2(3, 1.5f),0.20f, 0f);
        matVehicle     = CreateOrUpdateURPMaterial("Vehicle_Mat", TexturesDir + "/MetalPlate_Albedo.jpg", TexturesDir + "/MetalPlate_Normal.jpg", new Color(0.32f, 0.38f, 0.28f), new Vector2(2, 2),   0.40f, 0.50f);

        matGun         = CreateOrUpdateURPMaterial("Gun_Mat",         null, null, new Color(0.18f, 0.20f, 0.22f), Vector2.one, 0.55f, 0.75f);
        matMedkit      = CreateOrUpdateURPMaterial("Medkit_Mat",      null, null, new Color(0.95f, 0.95f, 0.95f), Vector2.one, 0.45f, 0.05f);
        matMedkitCross = CreateOrUpdateURPMaterial("MedkitCross_Mat", null, null, new Color(0.85f, 0.12f, 0.12f), Vector2.one, 0.40f, 0f);
        matAmmo        = CreateOrUpdateURPMaterial("Ammo_Mat",        null, null, new Color(0.24f, 0.44f, 0.22f), Vector2.one, 0.35f, 0.35f);

        matSoldier     = CreateOrUpdateURPMaterial("Enemy_Soldier_Mat", null, null, new Color(0.65f, 0.22f, 0.18f), Vector2.one, 0.25f, 0.1f);
        matScout       = CreateOrUpdateURPMaterial("Enemy_Scout_Mat",   null, null, new Color(0.85f, 0.48f, 0.12f), Vector2.one, 0.30f, 0.1f);
        matHeavy       = CreateOrUpdateURPMaterial("Enemy_Heavy_Mat",   null, null, new Color(0.35f, 0.18f, 0.48f), Vector2.one, 0.40f, 0.45f);
        matSniper      = CreateOrUpdateURPMaterial("Enemy_Sniper_Mat",  null, null, new Color(0.16f, 0.32f, 0.48f), Vector2.one, 0.30f, 0.2f);
        matBoss        = CreateOrUpdateURPMaterial("Enemy_Boss_Mat",    null, null, new Color(0.75f, 0.10f, 0.28f), Vector2.one, 0.50f, 0.6f);
        matHelmet      = CreateOrUpdateURPMaterial("Enemy_Helmet_Mat",  null, null, new Color(0.20f, 0.22f, 0.20f), Vector2.one, 0.35f, 0.4f);

        AssetDatabase.SaveAssets();
    }

    static void EnsureTMPFont()
    {
        uiFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        if (uiFont == null)
        {
            string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset");
            if (guids.Length > 0)
                uiFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }
        if (uiFont != null)
            Debug.Log("[ProjectBuilder] TMP Font loaded: " + uiFont.name);
        else
            Debug.LogWarning("[ProjectBuilder] No TMP_FontAsset found; TMP default will be used.");
    }

    static void CreatePrefabs()
    {
        SavePrefab(BuildMedkitPrototype(), PrefabsDir + "/Medkit_01.prefab");
        SavePrefab(BuildAmmoPrototype(), PrefabsDir + "/AmmoBox_01.prefab");
        SavePrefab(BuildEnemyPrototype("Enemy_Soldier", matSoldier, 1.0f, 50, 2.8f, 8, 1.2f, 14f, 9f), PrefabsDir + "/Enemy_Soldier.prefab");
        SavePrefab(BuildEnemyPrototype("Enemy_Scout",   matScout,   0.88f,45, 4.4f, 9, 0.95f,18f, 10f),PrefabsDir + "/Enemy_Scout.prefab");
        SavePrefab(BuildEnemyPrototype("Enemy_Heavy",   matHeavy,   1.25f,130,2.2f,15, 1.35f,18f, 11f),PrefabsDir + "/Enemy_Heavy.prefab");
        SavePrefab(BuildEnemyPrototype("Enemy_Sniper",  matSniper,  0.96f,65, 2.5f,20, 1.65f,30f, 24f),PrefabsDir + "/Enemy_Sniper.prefab");
        SavePrefab(BuildEnemyPrototype("Enemy_Boss",    matBoss,    1.45f,300,3.6f,22, 0.85f,34f, 20f),PrefabsDir + "/Enemy_Boss.prefab");
    }

    static void SavePrefab(GameObject go, string path)
    {
        PrefabUtility.SaveAsPrefabAsset(go, path);
        UnityEngine.Object.DestroyImmediate(go);
    }

    static GameObject BuildMedkitPrototype()
    {
        GameObject root = new GameObject("Medkit_01");
        SphereCollider sc = root.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 0.85f;
        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        root.AddComponent<Medkit>();

        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = "Body";
        UnityEngine.Object.DestroyImmediate(box.GetComponent<Collider>());
        box.transform.SetParent(root.transform, false);
        box.transform.localScale = new Vector3(0.65f, 0.42f, 0.45f);
        box.GetComponent<Renderer>().sharedMaterial = matMedkit;

        GameObject crossH = GameObject.CreatePrimitive(PrimitiveType.Cube);
        UnityEngine.Object.DestroyImmediate(crossH.GetComponent<Collider>());
        crossH.transform.SetParent(root.transform, false);
        crossH.transform.localScale = new Vector3(0.32f, 0.08f, 0.47f);
        crossH.GetComponent<Renderer>().sharedMaterial = matMedkitCross;

        GameObject crossV = GameObject.CreatePrimitive(PrimitiveType.Cube);
        UnityEngine.Object.DestroyImmediate(crossV.GetComponent<Collider>());
        crossV.transform.SetParent(root.transform, false);
        crossV.transform.localScale = new Vector3(0.08f, 0.28f, 0.47f);
        crossV.GetComponent<Renderer>().sharedMaterial = matMedkitCross;

        return root;
    }

    static GameObject BuildAmmoPrototype()
    {
        GameObject root = new GameObject("AmmoBox_01");
        SphereCollider sc = root.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 0.85f;
        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        root.AddComponent<AmmoPickup>();

        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        UnityEngine.Object.DestroyImmediate(box.GetComponent<Collider>());
        box.transform.SetParent(root.transform, false);
        box.transform.localScale = new Vector3(0.60f, 0.38f, 0.40f);
        box.GetComponent<Renderer>().sharedMaterial = matAmmo;

        GameObject stripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        UnityEngine.Object.DestroyImmediate(stripe.GetComponent<Collider>());
        stripe.transform.SetParent(root.transform, false);
        stripe.transform.localPosition = new Vector3(0f, 0.05f, 0f);
        stripe.transform.localScale = new Vector3(0.62f, 0.08f, 0.42f);
        stripe.GetComponent<Renderer>().sharedMaterial = matCrate;

        return root;
    }

    static GameObject BuildEnemyPrototype(string name, Material bodyMat, float scale, int hp, float speed, int dmg, float interval, float detect, float atkDist)
    {
        GameObject root = new GameObject(name);
        root.transform.localScale = Vector3.one * scale;

        CapsuleCollider cc = root.AddComponent<CapsuleCollider>();
        cc.center = new Vector3(0f, 0.9f, 0f);
        cc.radius = 0.38f;
        cc.height = 1.8f;

        NavMeshAgent agent = root.AddComponent<NavMeshAgent>();
        agent.speed = speed;
        agent.angularSpeed = 240f;
        agent.acceleration = 8f;
        agent.stoppingDistance = 1.5f;
        agent.radius = 0.35f;
        agent.height = 1.8f;

        Health health = root.AddComponent<Health>();
        SetPrivateField(health, "maxHealth", hp);

        EnemyAI ai = root.AddComponent<EnemyAI>();
        SetPrivateField(ai, "detectionDistance", detect);
        SetPrivateField(ai, "attackDistance", atkDist);
        SetPrivateField(ai, "secondsBetweenAttacks", interval);
        SetPrivateField(ai, "attackDamage", dmg);

        // Stylized low-poly soldier visual
        GameObject torso = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        torso.name = "Torso";
        UnityEngine.Object.DestroyImmediate(torso.GetComponent<Collider>());
        torso.transform.SetParent(root.transform, false);
        torso.transform.localPosition = new Vector3(0f, 0.85f, 0f);
        torso.transform.localScale = new Vector3(0.65f, 0.62f, 0.55f);
        torso.GetComponent<Renderer>().sharedMaterial = bodyMat;

        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Helmet";
        UnityEngine.Object.DestroyImmediate(head.GetComponent<Collider>());
        head.transform.SetParent(root.transform, false);
        head.transform.localPosition = new Vector3(0f, 1.55f, 0f);
        head.transform.localScale = new Vector3(0.42f, 0.40f, 0.42f);
        head.GetComponent<Renderer>().sharedMaterial = matHelmet;

        GameObject visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        visor.name = "Visor";
        UnityEngine.Object.DestroyImmediate(visor.GetComponent<Collider>());
        visor.transform.SetParent(root.transform, false);
        visor.transform.localPosition = new Vector3(0f, 1.55f, 0.18f);
        visor.transform.localScale = new Vector3(0.28f, 0.10f, 0.12f);
        visor.GetComponent<Renderer>().sharedMaterial = matMedkitCross;

        GameObject rifle = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rifle.name = "EnemyRifle";
        UnityEngine.Object.DestroyImmediate(rifle.GetComponent<Collider>());
        rifle.transform.SetParent(root.transform, false);
        rifle.transform.localPosition = new Vector3(0.30f, 1.05f, 0.35f);
        rifle.transform.localScale = new Vector3(0.10f, 0.12f, 0.78f);
        rifle.GetComponent<Renderer>().sharedMaterial = matGun;

        return root;
    }

    static void CreateMainMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.08f, 0.10f, 0.12f, 1f);
        camObj.AddComponent<AudioListener>();

        CreateEventSystem();

        GameObject canvasObj = CreateCanvas("Canvas");
        GameObject menuCtrlObj = new GameObject("MenuController");
        MainMenu mainMenu = menuCtrlObj.AddComponent<MainMenu>();

        // Background panel
        GameObject bg = CreatePanel(canvasObj.transform, "BackgroundPanel", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.07f, 0.09f, 0.11f, 1f));

        // Title & subtitle
        CreateTMPText(bg.transform, "TitleText", "OPERACIÓN FRONTLINE", 68, FontStyles.Bold, new Color(0.95f, 0.85f, 0.45f),
            new Vector2(0.5f, 0.86f), new Vector2(0.5f, 0.86f), new Vector2(1100, 90), Vector2.zero, TextAlignmentOptions.Center);

        CreateTMPText(bg.transform, "SubtitleText", "CAMPAÑA TÁCTICA 3D · 12 NIVELES PROGRESIVOS · UNITY 6 URP", 24, FontStyles.Normal, new Color(0.80f, 0.84f, 0.88f),
            new Vector2(0.5f, 0.78f), new Vector2(0.5f, 0.78f), new Vector2(1000, 45), Vector2.zero, TextAlignmentOptions.Center);

        CreateTMPText(bg.transform, "ControlsHint", "CONTROLES: WASD Mover  |  SHIFT Correr  |  ESPACIO Saltar  |  CLIC Disparar  |  R Recargar  |  ESC Pausa", 19, FontStyles.Normal, new Color(0.62f, 0.68f, 0.74f),
            new Vector2(0.5f, 0.07f), new Vector2(0.5f, 0.07f), new Vector2(1300, 40), Vector2.zero, TextAlignmentOptions.Center);

        // Main buttons
        Button btnPlay = CreateButton(bg.transform, "BtnJugar", "JUGAR (NIVEL 1)", new Vector2(0.5f, 0.66f), new Vector2(360, 64), new Color(0.18f, 0.48f, 0.24f), 28);
        UnityEventTools.AddPersistentListener(btnPlay.onClick, mainMenu.Play);

        Button btnSelect = CreateButton(bg.transform, "BtnNiveles", "SELECTOR DE 12 NIVELES", new Vector2(0.5f, 0.57f), new Vector2(360, 56), new Color(0.20f, 0.34f, 0.50f), 24);
        UnityEventTools.AddPersistentListener(btnSelect.onClick, mainMenu.ToggleLevelSelect);

        Button btnExit = CreateButton(bg.transform, "BtnSalir", "SALIR", new Vector2(0.5f, 0.48f), new Vector2(360, 54), new Color(0.55f, 0.18f, 0.18f), 24);
        UnityEventTools.AddPersistentListener(btnExit.onClick, mainMenu.Exit);

        // 12-level selector grid panel (visible right below or toggled)
        GameObject levelPanel = CreatePanel(bg.transform, "LevelSelectPanel",
            new Vector2(0.5f, 0.26f), new Vector2(0.5f, 0.26f), new Vector2(1180, 260), Vector2.zero, new Color(0.12f, 0.15f, 0.19f, 0.94f));
        SetPrivateField(mainMenu, "levelSelectPanel", levelPanel);

        CreateTMPText(levelPanel.transform, "GridTitle", "SELECCIONAR MISIÓN (DIFICULTAD PROGRESIVA NIVEL 1 → NIVEL 12)", 20, FontStyles.Bold, new Color(0.95f, 0.85f, 0.45f),
            new Vector2(0.5f, 0.90f), new Vector2(0.5f, 0.90f), new Vector2(1100, 36), Vector2.zero, TextAlignmentOptions.Center);

        for (int i = 0; i < 12; i++)
        {
            int levelNum = i + 1;
            int col = i % 6;
            int row = i / 6;
            float x = -475f + col * 190f;
            float y = 26f - row * 90f;

            Color c = Color.Lerp(new Color(0.20f, 0.42f, 0.28f), new Color(0.62f, 0.18f, 0.18f), i / 11f);
            Button lvlBtn = CreateButton(levelPanel.transform, $"BtnLevel{levelNum:00}", $"NIVEL {levelNum}\n({TotalEnemies(Levels[i])} Enem.)", new Vector2(0.5f, 0.5f), new Vector2(172, 72), c, 18);
            lvlBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(x, y);
            UnityEventTools.AddIntPersistentListener(lvlBtn.onClick, mainMenu.PlayLevel, levelNum);
        }

        EditorSceneManager.SaveScene(scene, ScenesDir + "/MainMenu.unity");
    }

    static int TotalEnemies(LevelConfig cfg)
    {
        return cfg.Soldiers + cfg.Scouts + cfg.Heavies + cfg.Snipers + (cfg.HasBoss ? 1 : 0);
    }

    static void CreateLevelScene(LevelConfig cfg, string scenePath)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Lighting & Atmosphere
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = cfg.AmbientColor;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = cfg.FogColor;
        RenderSettings.fogDensity = cfg.FogDensity;

        GameObject env = new GameObject("Environment");

        // Directional Light
        GameObject lightObj = new GameObject("Directional Light");
        lightObj.transform.SetParent(env.transform, false);
        lightObj.transform.eulerAngles = cfg.SunEuler;
        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = cfg.SunColor;
        light.intensity = cfg.SunIntensity;
        light.shadows = LightShadows.Soft;

        // Ground (80x80m plane, Scale 8,1,8)
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.SetParent(env.transform, false);
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(8f, 1f, 8f);
        ground.isStatic = true;
        ground.GetComponent<Renderer>().sharedMaterial = matGround;

        // 4 Perimeter Containment Walls
        CreateWall(env.transform, "Wall_North", new Vector3(0f, 2.5f, 40f),  new Vector3(80f, 5f, 1f), matWall);
        CreateWall(env.transform, "Wall_South", new Vector3(0f, 2.5f, -40f), new Vector3(80f, 5f, 1f), matWall);
        CreateWall(env.transform, "Wall_East",  new Vector3(40f, 2.5f, 0f),  new Vector3(1f, 5f, 80f), matWall);
        CreateWall(env.transform, "Wall_West",  new Vector3(-40f, 2.5f, 0f), new Vector3(1f, 5f, 80f), matWall);

        // Build Level-Specific Tactical Geometry
        BuildLevelLayout(env.transform, cfg);

        // Navigation (NavMeshSurface) & Bake!
        GameObject navObj = new GameObject("Navigation");
        NavMeshSurface surface = navObj.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.All;
        surface.BuildNavMesh();

        // Player (exact hierarchy from guide: Player -> CameraPivot -> Main Camera, and Player -> Gun)
        GameObject player = CreatePlayer(cfg);
        Health playerHealth = player.GetComponent<Health>();
        GunRaycast gun = player.GetComponentInChildren<GunRaycast>();

        // PatrolPoints & Enemies
        GameObject patrolRoot = new GameObject("PatrolPoints");
        int totalEnemies = TotalEnemies(cfg);
        SpawnEnemiesForLevel(cfg, player.transform, patrolRoot.transform);

        // Pickups (Medkits & AmmoBoxes)
        SpawnPickupsForLevel(cfg);

        // GameManager
        GameObject gmObj = new GameObject("GameManager");
        GameManager gm = gmObj.AddComponent<GameManager>();
        SetPrivateField(gm, "playerHealth", playerHealth);
        SetPrivateField(gm, "requiredEnemies", totalEnemies);
        SetPrivateField(gm, "levelNumber", cfg.Number);
        SetPrivateField(gm, "levelTitle", cfg.Title);
        SetPrivateField(gm, "nextLevelSceneName", cfg.Number < 12 ? $"Level{cfg.Number + 1:00}" : "MainMenu");

        // AudioManager
        GameObject audioObj = new GameObject("AudioManager");
        audioObj.AddComponent<AudioManager>();

        // HUD & Canvas
        CreateEventSystem();
        CreateLevelHUD(playerHealth, gun, gm, cfg);

        EditorSceneManager.SaveScene(scene, scenePath);
    }

    static void BuildLevelLayout(Transform env, LevelConfig cfg)
    {
        Material innerWallMat = (cfg.Number >= 6 && cfg.Number <= 10) ? matBrick : matWall;

        // 2 Watchtowers (reference landmarks)
        CreateWatchTower(env, "Tower_West", new Vector3(-28f, 0f, 18f));
        CreateWatchTower(env, "Tower_East", new Vector3(28f, 0f, 18f));

        // 1 Armored Vehicle
        CreateArmoredVehicle(env, "ArmoredVehicle_01", new Vector3(cfg.Number % 2 == 0 ? -12f : 12f, 0f, 4f), cfg.Number * 25f);

        // 6 Barricades across the battlefield
        Vector3[] barricadePos = {
            new Vector3(-16f, 0.7f, -12f), new Vector3(16f, 0.7f, -12f),
            new Vector3(-8f,  0.7f, -2f),  new Vector3(8f,  0.7f, -2f),
            new Vector3(-18f, 0.7f, 12f),  new Vector3(18f, 0.7f, 12f)
        };
        for (int i = 0; i < barricadePos.Length; i++)
        {
            CreateBox(env, $"Barricade_{i + 1:00}", barricadePos[i], new Vector3(4.5f, 1.4f, 0.9f), matMetal);
        }

        // 3 Cover zones with military crates (leaving 2-3m walkable corridors)
        Vector3[] cratePositions = {
            new Vector3(-6f, 0.8f, -16f), new Vector3(-4.2f, 0.8f, -16f), new Vector3(-5.1f, 2.3f, -16f),
            new Vector3(6f,  0.8f, -16f), new Vector3(7.8f,  0.8f, -16f),
            new Vector3(0f,  0.8f, -8f),  new Vector3(1.8f,  0.8f, -8f),
            new Vector3(-12f,0.8f, 8f),   new Vector3(12f,   0.8f, 10f),
            new Vector3(0f,  0.8f, 22f),  new Vector3(2f,    0.8f, 22f)
        };
        for (int i = 0; i < cratePositions.Length; i++)
        {
            CreateBox(env, $"Crate_{i + 1:00}", cratePositions[i], new Vector3(1.6f, 1.6f, 1.6f), matCrate);
        }

        // Style-specific corridors / bunkers / chokepoints (increases complexity per level!)
        if (cfg.LayoutStyle == 0)
        {
            // Two flanking corridors + central bunker wall
            CreateWall(env, "CorridorWall_L", new Vector3(-22f, 2f, 0f), new Vector3(1f, 4f, 22f), innerWallMat);
            CreateWall(env, "CorridorWall_R", new Vector3(22f,  2f, 0f), new Vector3(1f, 4f, 22f), innerWallMat);
            CreateWall(env, "BunkerFront",    new Vector3(0f,   1.8f, 14f), new Vector3(14f, 3.6f, 1.2f), innerWallMat);
        }
        else if (cfg.LayoutStyle == 1)
        {
            // Staggered urban ruins walls (forces tight corner peeks)
            CreateWall(env, "Ruin_A", new Vector3(-14f, 2f, -6f), new Vector3(16f, 4f, 1.2f), innerWallMat);
            CreateWall(env, "Ruin_B", new Vector3(14f,  2f,  4f), new Vector3(16f, 4f, 1.2f), innerWallMat);
            CreateWall(env, "Ruin_C", new Vector3(-10f, 2f, 16f), new Vector3(18f, 4f, 1.2f), innerWallMat);
            CreateWall(env, "Ruin_D", new Vector3(18f,  2f, 22f), new Vector3(12f, 4f, 1.2f), innerWallMat);
        }
        else if (cfg.LayoutStyle == 2)
        {
            // Supply depot lanes (3 narrow parallel lanes)
            CreateWall(env, "LaneWall_1", new Vector3(-10f, 2f, -4f), new Vector3(1.5f, 4f, 24f), matMetal);
            CreateWall(env, "LaneWall_2", new Vector3(10f,  2f,  6f), new Vector3(1.5f, 4f, 24f), matMetal);
            CreateWall(env, "CrossCover", new Vector3(0f,   1.4f, 4f), new Vector3(10f, 2.8f, 1.5f), matCrate);
        }
        else
        {
            // Fortified citadel with central compound + flanking choke points
            CreateWall(env, "Citadel_W", new Vector3(-16f, 2.5f, 8f), new Vector3(1.5f, 5f, 24f), innerWallMat);
            CreateWall(env, "Citadel_E", new Vector3(16f,  2.5f, 8f), new Vector3(1.5f, 5f, 24f), innerWallMat);
            CreateWall(env, "Citadel_S1",new Vector3(-9f,  2.5f, -4f),new Vector3(12f,  5f, 1.5f), innerWallMat);
            CreateWall(env, "Citadel_S2",new Vector3(9f,   2.5f, -4f),new Vector3(12f,  5f, 1.5f), innerWallMat);
            CreateWall(env, "Citadel_N", new Vector3(0f,   2.5f, 28f),new Vector3(24f,  5f, 1.5f), innerWallMat);
        }

        // Extra obstacles on harder levels (Levels 7-12)
        if (cfg.Number >= 7)
        {
            CreateArmoredVehicle(env, "ArmoredVehicle_02", new Vector3(-22f, 0f, -14f), 110f);
            CreateWatchTower(env, "Tower_Center", new Vector3(0f, 0f, 32f));
        }
    }

    static void CreateWall(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
    {
        CreateBox(parent, name, pos, scale, mat);
    }

    static void CreateBox(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.localScale = scale;
        go.isStatic = true;
        go.GetComponent<Renderer>().sharedMaterial = mat;
    }

    static void CreateWatchTower(Transform parent, string name, Vector3 basePos)
    {
        GameObject tower = new GameObject(name);
        tower.transform.SetParent(parent, false);
        tower.transform.position = basePos;
        tower.isStatic = true;

        float legOffset = 1.6f;
        Vector3[] legs = {
            new Vector3(-legOffset, 3f, -legOffset), new Vector3(legOffset, 3f, -legOffset),
            new Vector3(-legOffset, 3f,  legOffset), new Vector3(legOffset, 3f,  legOffset)
        };
        for (int i = 0; i < legs.Length; i++)
            CreateBox(tower.transform, $"Leg_{i}", basePos + legs[i], new Vector3(0.45f, 6f, 0.45f), matCrate);

        CreateBox(tower.transform, "Deck", basePos + new Vector3(0f, 6.1f, 0f), new Vector3(4.2f, 0.35f, 4.2f), matCrate);
        CreateBox(tower.transform, "Roof", basePos + new Vector3(0f, 8.6f, 0f), new Vector3(4.5f, 0.3f, 4.5f), matMetal);
    }

    static void CreateArmoredVehicle(Transform parent, string name, Vector3 basePos, float yaw)
    {
        GameObject veh = new GameObject(name);
        veh.transform.SetParent(parent, false);
        veh.transform.position = basePos;
        veh.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        veh.isStatic = true;

        GameObject hull = GameObject.CreatePrimitive(PrimitiveType.Cube);
        hull.name = "Hull";
        hull.transform.SetParent(veh.transform, false);
        hull.transform.localPosition = new Vector3(0f, 1.0f, 0f);
        hull.transform.localScale = new Vector3(2.8f, 1.4f, 5.2f);
        hull.isStatic = true;
        hull.GetComponent<Renderer>().sharedMaterial = matVehicle;

        GameObject turret = GameObject.CreatePrimitive(PrimitiveType.Cube);
        turret.name = "Turret";
        turret.transform.SetParent(veh.transform, false);
        turret.transform.localPosition = new Vector3(0f, 2.0f, -0.2f);
        turret.transform.localScale = new Vector3(1.6f, 0.85f, 2.0f);
        turret.isStatic = true;
        turret.GetComponent<Renderer>().sharedMaterial = matVehicle;

        GameObject barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        barrel.name = "Barrel";
        barrel.transform.SetParent(veh.transform, false);
        barrel.transform.localPosition = new Vector3(0f, 2.05f, 1.8f);
        barrel.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        barrel.transform.localScale = new Vector3(0.22f, 1.4f, 0.22f);
        barrel.isStatic = true;
        barrel.GetComponent<Renderer>().sharedMaterial = matGun;
    }

    static GameObject CreatePlayer(LevelConfig cfg)
    {
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1.05f, -31f);

        CharacterController cc = player.AddComponent<CharacterController>();
        cc.center = Vector3.zero;
        cc.radius = 0.35f;
        cc.height = 1.8f;
        cc.stepOffset = 0.3f;
        cc.slopeLimit = 45f;

        Health health = player.AddComponent<Health>();
        SetPrivateField(health, "maxHealth", 100);

        FPSPlayer fps = player.AddComponent<FPSPlayer>();

        GameObject pivot = new GameObject("CameraPivot");
        pivot.transform.SetParent(player.transform, false);
        pivot.transform.localPosition = new Vector3(0f, 0.6f, 0f);
        SetPrivateField(fps, "cameraPivot", pivot.transform);

        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        camObj.transform.SetParent(pivot.transform, false);
        camObj.transform.localPosition = Vector3.zero;
        Camera cam = camObj.AddComponent<Camera>();
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 200f;
        cam.fieldOfView = 68f;
        camObj.AddComponent<AudioListener>();

        // Gun child of CameraPivot (visual rifle + GunRaycast)
        GameObject gunObj = new GameObject("Gun");
        gunObj.transform.SetParent(pivot.transform, false);
        gunObj.transform.localPosition = new Vector3(0.32f, -0.28f, 0.55f);

        GameObject receiver = GameObject.CreatePrimitive(PrimitiveType.Cube);
        receiver.name = "RifleBody";
        UnityEngine.Object.DestroyImmediate(receiver.GetComponent<Collider>());
        receiver.transform.SetParent(gunObj.transform, false);
        receiver.transform.localScale = new Vector3(0.09f, 0.11f, 0.55f);
        receiver.GetComponent<Renderer>().sharedMaterial = matGun;

        GameObject barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        barrel.name = "RifleBarrel";
        UnityEngine.Object.DestroyImmediate(barrel.GetComponent<Collider>());
        barrel.transform.SetParent(gunObj.transform, false);
        barrel.transform.localPosition = new Vector3(0f, 0.02f, 0.38f);
        barrel.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        barrel.transform.localScale = new Vector3(0.035f, 0.22f, 0.035f);
        barrel.GetComponent<Renderer>().sharedMaterial = matMetal;

        GameObject muzzle = new GameObject("MuzzlePoint");
        muzzle.transform.SetParent(gunObj.transform, false);
        muzzle.transform.localPosition = new Vector3(0f, 0.02f, 0.62f);

        GunRaycast gun = gunObj.AddComponent<GunRaycast>();
        SetPrivateField(gun, "fpsCamera", cam);
        SetPrivateField(gun, "muzzlePoint", muzzle.transform);
        SetPrivateField(gun, "damage", 25);
        SetPrivateField(gun, "maxDistance", 100f);
        SetPrivateField(gun, "shotsPerSecond", 5f);
        SetPrivateField(gun, "magazineSize", 12);
        SetPrivateField(gun, "reserveAmmo", cfg.ReserveAmmo);
        SetPrivateField(gun, "reloadSeconds", 1.8f);

        return player;
    }

    static void SpawnEnemiesForLevel(LevelConfig cfg, Transform playerTransform, Transform patrolRoot)
    {
        GameObject soldierPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabsDir + "/Enemy_Soldier.prefab");
        GameObject scoutPrefab   = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabsDir + "/Enemy_Scout.prefab");
        GameObject heavyPrefab   = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabsDir + "/Enemy_Heavy.prefab");
        GameObject sniperPrefab  = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabsDir + "/Enemy_Sniper.prefab");
        GameObject bossPrefab    = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabsDir + "/Enemy_Boss.prefab");

        Vector3[] spawnSlots = {
            new Vector3(-14f, 0f,  10f), new Vector3(14f,  0f,  10f), new Vector3(0f,   0f,  26f),
            new Vector3(-28f, 0f,  -4f), new Vector3(28f,  0f,  -4f), new Vector3(-24f, 0f,  26f),
            new Vector3(24f,  0f,  26f), new Vector3(-6f,  0f,  18f), new Vector3(6f,   0f,  18f),
            new Vector3(-30f, 0f,  12f), new Vector3(30f,  0f,  12f), new Vector3(-16f, 0f,  32f),
            new Vector3(16f,  0f,  32f), new Vector3(0f,   0f,  34f), new Vector3(0f,   0f,  10f)
        };

        int index = 0;
        Action<GameObject, string, float, float, float, float, float> spawnOne = (prefab, label, hpMult, spdMult, dmgMult, detBonus, atkBonus) =>
        {
            Vector3 desired = spawnSlots[index % spawnSlots.Length];
            if (NavMesh.SamplePosition(desired, out NavMeshHit hit, 6f, NavMesh.AllAreas))
                desired = hit.position;

            GameObject enemy = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            enemy.name = $"Enemy_{index + 1:00}_{label}";
            enemy.transform.position = desired;

            Health h = enemy.GetComponent<Health>();
            SetPrivateField(h, "maxHealth", Mathf.RoundToInt(cfg.BaseEnemyHealth * hpMult));

            NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
            agent.speed = cfg.BaseSpeed * spdMult;
            EditorUtility.SetDirty(agent);
            PrefabUtility.RecordPrefabInstancePropertyModifications(agent);

            EnemyAI ai = enemy.GetComponent<EnemyAI>();
            SetPrivateField(ai, "player", playerTransform);
            SetPrivateField(ai, "detectionDistance", cfg.DetectionDist + detBonus);
            SetPrivateField(ai, "attackDistance", cfg.AttackDist + atkBonus);
            SetPrivateField(ai, "secondsBetweenAttacks", Mathf.Max(0.45f, cfg.AttackInterval));
            SetPrivateField(ai, "attackDamage", Mathf.RoundToInt(cfg.BaseDamage * dmgMult));

            // Create 3 patrol points around the enemy's sector
            Transform[] pts = new Transform[3];
            Vector3[] offsets = {
                Vector3.zero,
                new Vector3(5.5f, 0f, -4.5f),
                new Vector3(-5.5f, 0f, 4.5f)
            };
            for (int p = 0; p < 3; p++)
            {
                Vector3 wp = desired + offsets[p];
                if (NavMesh.SamplePosition(wp, out NavMeshHit wpHit, 5f, NavMesh.AllAreas))
                    wp = wpHit.position;
                GameObject pt = new GameObject($"Patrol_{index + 1:00}_{(char)('A' + p)}");
                pt.transform.SetParent(patrolRoot, false);
                pt.transform.position = wp;
                pts[p] = pt.transform;
            }
            SetPrivateField(ai, "patrolPoints", pts);
            index++;
        };

        for (int i = 0; i < cfg.Soldiers; i++) spawnOne(soldierPrefab, "Soldier", 1.0f,  1.00f, 1.0f,  0f, 0f);
        for (int i = 0; i < cfg.Scouts;   i++) spawnOne(scoutPrefab,   "Scout",   0.85f, 1.38f, 0.9f,  3f, 0f);
        for (int i = 0; i < cfg.Heavies;  i++) spawnOne(heavyPrefab,   "Heavy",   1.75f, 0.78f, 1.35f, 2f, 1f);
        for (int i = 0; i < cfg.Snipers;  i++) spawnOne(sniperPrefab,  "Sniper",  0.90f, 0.85f, 1.55f, 10f, 10f);
        if (cfg.HasBoss)                       spawnOne(bossPrefab,    "Boss",    2.50f, 1.05f, 1.65f, 12f, 6f);
    }

    static void SpawnPickupsForLevel(LevelConfig cfg)
    {
        GameObject medPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabsDir + "/Medkit_01.prefab");
        GameObject ammoPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabsDir + "/AmmoBox_01.prefab");

        Vector3[] medSlots = {
            new Vector3(-12f, 0.6f, -22f),
            new Vector3(14f,  0.6f, -8f),
            new Vector3(-18f, 0.6f,  16f)
        };
        for (int i = 0; i < Mathf.Min(cfg.MedkitCount, medSlots.Length); i++)
        {
            GameObject m = (GameObject)PrefabUtility.InstantiatePrefab(medPrefab);
            m.name = $"Medkit_{i + 1:00}";
            m.transform.position = medSlots[i];
        }

        Vector3[] ammoSlots = {
            new Vector3(10f,  0.6f, -22f),
            new Vector3(-14f, 0.6f,  2f),
            new Vector3(16f,  0.6f,  16f)
        };
        for (int i = 0; i < Mathf.Min(cfg.AmmoBoxCount, ammoSlots.Length); i++)
        {
            GameObject a = (GameObject)PrefabUtility.InstantiatePrefab(ammoPrefab);
            a.name = $"AmmoBox_{i + 1:00}";
            a.transform.position = ammoSlots[i];
        }
    }

    static void CreateLevelHUD(Health playerHealth, GunRaycast gun, GameManager gm, LevelConfig cfg)
    {
        GameObject canvasObj = CreateCanvas("Canvas");

        // Damage vignette overlay
        GameObject dmgObj = new GameObject("DamageOverlay");
        dmgObj.transform.SetParent(canvasObj.transform, false);
        RectTransform dmgRt = dmgObj.AddComponent<RectTransform>();
        dmgRt.anchorMin = Vector2.zero;
        dmgRt.anchorMax = Vector2.one;
        dmgRt.offsetMin = Vector2.zero;
        dmgRt.offsetMax = Vector2.zero;
        Image dmgImg = dmgObj.AddComponent<Image>();
        dmgImg.color = new Color(0.85f, 0.05f, 0.05f, 0f);
        dmgImg.raycastTarget = false;

        // Top-left HealthText
        TMP_Text healthText = CreateTMPText(canvasObj.transform, "HealthText", "VIDA: 100/100", 30, FontStyles.Bold, new Color(0.35f, 0.95f, 0.45f),
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(360, 50), new Vector2(210, -45), TextAlignmentOptions.Left);

        // Top-center LevelInfo + ObjectiveText
        TMP_Text levelInfo = CreateTMPText(canvasObj.transform, "LevelInfoText", cfg.Title, 22, FontStyles.Bold, new Color(0.95f, 0.85f, 0.45f),
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(720, 38), new Vector2(0, -28), TextAlignmentOptions.Center);

        TMP_Text objText = CreateTMPText(canvasObj.transform, "ObjectiveText", $"OBJETIVO: 0/{TotalEnemies(cfg)}", 28, FontStyles.Bold, Color.white,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(420, 44), new Vector2(0, -68), TextAlignmentOptions.Center);

        // Bottom-right AmmoText
        TMP_Text ammoText = CreateTMPText(canvasObj.transform, "AmmoText", $"MUNICIÓN: 12/{cfg.ReserveAmmo}", 30, FontStyles.Bold, new Color(0.95f, 0.85f, 0.35f),
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(420, 50), new Vector2(-230, 45), TextAlignmentOptions.Right);

        // Center Crosshair
        TMP_Text crosshair = CreateTMPText(canvasObj.transform, "Crosshair", "+", 42, FontStyles.Bold, Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(60, 60), Vector2.zero, TextAlignmentOptions.Center);
        crosshair.raycastTarget = false;

        // Pause Panel
        GameObject pausePanel = CreatePanel(canvasObj.transform, "PausePanel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(540, 320), Vector2.zero, new Color(0.06f, 0.08f, 0.10f, 0.90f));
        CreateTMPText(pausePanel.transform, "PauseTitle", "PAUSA", 44, FontStyles.Bold, new Color(0.95f, 0.85f, 0.45f),
            new Vector2(0.5f, 0.80f), new Vector2(0.5f, 0.80f), new Vector2(420, 60), Vector2.zero, TextAlignmentOptions.Center);

        Button btnResume = CreateButton(pausePanel.transform, "BtnReanudar", "REANUDAR (ESC)", new Vector2(0.5f, 0.54f), new Vector2(300, 50), new Color(0.18f, 0.48f, 0.24f), 22);
        UnityEventTools.AddPersistentListener(btnResume.onClick, gm.TogglePause);

        Button btnPauseRestart = CreateButton(pausePanel.transform, "BtnReiniciarPausa", "REINICIAR NIVEL", new Vector2(0.5f, 0.35f), new Vector2(300, 48), new Color(0.25f, 0.38f, 0.52f), 22);
        UnityEventTools.AddPersistentListener(btnPauseRestart.onClick, gm.Restart);

        Button btnPauseMenu = CreateButton(pausePanel.transform, "BtnMenuPausa", "MENÚ PRINCIPAL", new Vector2(0.5f, 0.16f), new Vector2(300, 48), new Color(0.55f, 0.20f, 0.20f), 22);
        UnityEventTools.AddPersistentListener(btnPauseMenu.onClick, gm.ReturnToMenu);
        pausePanel.SetActive(false);

        // EndPanel (Victory / Defeat)
        GameObject endPanel = CreatePanel(canvasObj.transform, "EndPanel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(720, 380), Vector2.zero, new Color(0.05f, 0.07f, 0.09f, 0.92f));

        TMP_Text endText = CreateTMPText(endPanel.transform, "EndText", "MISIÓN COMPLETADA", 48, FontStyles.Bold, new Color(0.95f, 0.85f, 0.45f),
            new Vector2(0.5f, 0.78f), new Vector2(0.5f, 0.78f), new Vector2(680, 70), Vector2.zero, TextAlignmentOptions.Center);

        TMP_Text endHint = CreateTMPText(endPanel.transform, "EndHintText", "ENTER PARA REINICIAR", 21, FontStyles.Normal, new Color(0.85f, 0.88f, 0.92f),
            new Vector2(0.5f, 0.60f), new Vector2(0.5f, 0.60f), new Vector2(680, 40), Vector2.zero, TextAlignmentOptions.Center);

        Button btnNext = CreateButton(endPanel.transform, "BtnSiguienteNivel", "SIGUIENTE NIVEL (N)", new Vector2(0.5f, 0.43f), new Vector2(340, 52), new Color(0.18f, 0.52f, 0.25f), 22);
        UnityEventTools.AddPersistentListener(btnNext.onClick, gm.NextLevel);

        Button btnRestart = CreateButton(endPanel.transform, "BtnReiniciar", "REINICIAR (ENTER)", new Vector2(0.5f, 0.26f), new Vector2(340, 48), new Color(0.22f, 0.36f, 0.52f), 22);
        UnityEventTools.AddPersistentListener(btnRestart.onClick, gm.Restart);

        Button btnMenu = CreateButton(endPanel.transform, "BtnMenuPrincipal", "MENÚ PRINCIPAL (M)", new Vector2(0.5f, 0.11f), new Vector2(340, 44), new Color(0.52f, 0.20f, 0.20f), 20);
        UnityEventTools.AddPersistentListener(btnMenu.onClick, gm.ReturnToMenu);

        // HUD Controller GameObject
        GameObject hudObj = new GameObject("HUD");
        ShooterHUD hud = hudObj.AddComponent<ShooterHUD>();
        SetPrivateField(hud, "playerHealth", playerHealth);
        SetPrivateField(hud, "gun", gun);
        SetPrivateField(hud, "healthText", healthText);
        SetPrivateField(hud, "ammoText", ammoText);
        SetPrivateField(hud, "objectiveText", objText);
        SetPrivateField(hud, "levelInfoText", levelInfo);
        SetPrivateField(hud, "endText", endText);
        SetPrivateField(hud, "endHintText", endHint);
        SetPrivateField(hud, "endPanel", endPanel);
        SetPrivateField(hud, "nextLevelButton", btnNext.gameObject);
        SetPrivateField(hud, "pausePanel", pausePanel);
        SetPrivateField(hud, "damageOverlay", dmgImg);
        SetPrivateField(hud, "crosshairText", crosshair);
    }

    static void CreateEventSystem()
    {
        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<InputSystemUIInputModule>();
    }

    static GameObject CreateCanvas(string name)
    {
        GameObject canvasObj = new GameObject(name);
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();
        return canvasObj;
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
        Image img = panel.AddComponent<Image>();
        img.color = color;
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

        Image img = btnObj.AddComponent<Image>();
        img.color = bgColor;

        Button btn = btnObj.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
        cb.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        btn.colors = cb;

        CreateTMPText(btnObj.transform, "Label", label, fontSize, FontStyles.Bold, Color.white,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, TextAlignmentOptions.Center);

        return btn;
    }

    static void SetPrivateField(UnityEngine.Object target, string fieldName, object value)
    {
        SerializedObject so = new SerializedObject(target);
        SerializedProperty prop = so.FindProperty(fieldName);
        if (prop != null)
        {
            if (value is int iv) prop.intValue = iv;
            else if (value is float fv) prop.floatValue = fv;
            else if (value is bool bv) prop.boolValue = bv;
            else if (value is string sv) prop.stringValue = sv;
            else if (value is UnityEngine.Object ov) prop.objectReferenceValue = ov;
            else if (value is Transform[] arr)
            {
                prop.arraySize = arr.Length;
                for (int i = 0; i < arr.Length; i++)
                    prop.GetArrayElementAtIndex(i).objectReferenceValue = arr[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
            PrefabUtility.RecordPrefabInstancePropertyModifications(target);
            return;
        }

        var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
        var field = target.GetType().GetField(fieldName, flags);
        if (field != null)
        {
            field.SetValue(target, value);
            EditorUtility.SetDirty(target);
            PrefabUtility.RecordPrefabInstancePropertyModifications(target);
        }
        else
        {
            Debug.LogWarning($"[ProjectBuilder] Field '{fieldName}' not found on {target.GetType().Name}");
        }
    }
}
