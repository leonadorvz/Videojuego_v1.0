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
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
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
        public Color SkyTint;
        public Color SkyGround;
        public float SkyExposure;
        public float SkyAtmosphere;
        public int Biome;       // 0=Mud/Field, 1=Asphalt/Urban, 2=Concrete/NightBase, 3=Rocks/Citadel
        public int LayoutStyle;
        public bool IsDark;
    }

    static readonly LevelConfig[] Levels = new LevelConfig[]
    {
        new LevelConfig { Number=1,  Title="NIVEL 1: PUESTO DE AVANZADA",      Soldiers=3, Scouts=0, Heavies=0, Snipers=0, HasBoss=false, BaseEnemyHealth=50,  BaseSpeed=2.8f, BaseDamage=8,  AttackInterval=1.20f, DetectionDist=14f, AttackDist=9f,  ReserveAmmo=48, MedkitCount=2, AmmoBoxCount=1, SunColor=new Color(1.00f,0.94f,0.84f), SunIntensity=1.55f, SunEuler=new Vector3(44,-32,0), AmbientColor=new Color(0.42f,0.46f,0.52f), FogColor=new Color(0.62f,0.68f,0.74f), FogDensity=0.0045f, SkyTint=new Color(0.48f,0.58f,0.70f), SkyGround=new Color(0.30f,0.28f,0.25f), SkyExposure=1.15f, SkyAtmosphere=1.0f, Biome=0, LayoutStyle=0, IsDark=false },
        new LevelConfig { Number=2,  Title="NIVEL 2: PERÍMETRO SUR",           Soldiers=3, Scouts=1, Heavies=0, Snipers=0, HasBoss=false, BaseEnemyHealth=55,  BaseSpeed=3.1f, BaseDamage=9,  AttackInterval=1.15f, DetectionDist=16f, AttackDist=10f, ReserveAmmo=48, MedkitCount=2, AmmoBoxCount=1, SunColor=new Color(1.00f,0.90f,0.76f), SunIntensity=1.50f, SunEuler=new Vector3(38,-48,0), AmbientColor=new Color(0.40f,0.44f,0.48f), FogColor=new Color(0.60f,0.63f,0.66f), FogDensity=0.0050f, SkyTint=new Color(0.52f,0.56f,0.62f), SkyGround=new Color(0.28f,0.26f,0.23f), SkyExposure=1.10f, SkyAtmosphere=1.15f,Biome=0, LayoutStyle=1, IsDark=false },
        new LevelConfig { Number=3,  Title="NIVEL 3: DEPÓSITO DE SUMINISTROS", Soldiers=3, Scouts=2, Heavies=0, Snipers=0, HasBoss=false, BaseEnemyHealth=60,  BaseSpeed=3.4f, BaseDamage=10, AttackInterval=1.10f, DetectionDist=17f, AttackDist=10.5f,ReserveAmmo=42, MedkitCount=2, AmmoBoxCount=1, SunColor=new Color(0.94f,0.91f,0.85f), SunIntensity=1.40f, SunEuler=new Vector3(50,-22,0), AmbientColor=new Color(0.38f,0.41f,0.44f), FogColor=new Color(0.54f,0.58f,0.62f), FogDensity=0.0060f, SkyTint=new Color(0.45f,0.50f,0.56f), SkyGround=new Color(0.26f,0.25f,0.24f), SkyExposure=1.05f, SkyAtmosphere=1.25f,Biome=0, LayoutStyle=2, IsDark=false },
        new LevelConfig { Number=4,  Title="NIVEL 4: TRINCHERAS DEL ESTE",     Soldiers=4, Scouts=2, Heavies=0, Snipers=0, HasBoss=false, BaseEnemyHealth=65,  BaseSpeed=3.6f, BaseDamage=11, AttackInterval=1.05f, DetectionDist=18f, AttackDist=11f, ReserveAmmo=36, MedkitCount=2, AmmoBoxCount=1, SunColor=new Color(0.95f,0.85f,0.72f), SunIntensity=1.35f, SunEuler=new Vector3(34,-62,0), AmbientColor=new Color(0.36f,0.38f,0.42f), FogColor=new Color(0.48f,0.50f,0.54f), FogDensity=0.0065f, SkyTint=new Color(0.50f,0.48f,0.46f), SkyGround=new Color(0.22f,0.22f,0.24f), SkyExposure=1.00f, SkyAtmosphere=1.35f,Biome=1, LayoutStyle=3, IsDark=false },
        new LevelConfig { Number=5,  Title="NIVEL 5: SECTOR INDUSTRIAL",       Soldiers=4, Scouts=2, Heavies=1, Snipers=0, HasBoss=false, BaseEnemyHealth=75,  BaseSpeed=3.8f, BaseDamage=12, AttackInterval=1.00f, DetectionDist=20f, AttackDist=12f, ReserveAmmo=36, MedkitCount=1, AmmoBoxCount=2, SunColor=new Color(1.00f,0.78f,0.56f), SunIntensity=1.40f, SunEuler=new Vector3(26,-78,0), AmbientColor=new Color(0.38f,0.34f,0.32f), FogColor=new Color(0.52f,0.44f,0.38f), FogDensity=0.0070f, SkyTint=new Color(0.68f,0.48f,0.34f), SkyGround=new Color(0.24f,0.20f,0.18f), SkyExposure=1.05f, SkyAtmosphere=1.60f,Biome=1, LayoutStyle=0, IsDark=false },
        new LevelConfig { Number=6,  Title="NIVEL 6: RUINAS URBANAS",          Soldiers=4, Scouts=2, Heavies=1, Snipers=1, HasBoss=false, BaseEnemyHealth=80,  BaseSpeed=4.0f, BaseDamage=13, AttackInterval=0.95f, DetectionDist=22f, AttackDist=13f, ReserveAmmo=36, MedkitCount=1, AmmoBoxCount=2, SunColor=new Color(1.00f,0.68f,0.45f), SunIntensity=1.35f, SunEuler=new Vector3(20,-95,0), AmbientColor=new Color(0.36f,0.31f,0.30f), FogColor=new Color(0.48f,0.38f,0.34f), FogDensity=0.0075f, SkyTint=new Color(0.72f,0.42f,0.28f), SkyGround=new Color(0.22f,0.18f,0.17f), SkyExposure=1.00f, SkyAtmosphere=1.80f,Biome=1, LayoutStyle=1, IsDark=false },
        new LevelConfig { Number=7,  Title="NIVEL 7: PUENTE FORTIFICADO",      Soldiers=4, Scouts=3, Heavies=1, Snipers=1, HasBoss=false, BaseEnemyHealth=85,  BaseSpeed=4.2f, BaseDamage=14, AttackInterval=0.90f, DetectionDist=24f, AttackDist=14f, ReserveAmmo=32, MedkitCount=1, AmmoBoxCount=2, SunColor=new Color(0.84f,0.88f,0.96f), SunIntensity=1.25f, SunEuler=new Vector3(46,-112,0),AmbientColor=new Color(0.32f,0.36f,0.44f), FogColor=new Color(0.40f,0.45f,0.52f), FogDensity=0.0080f, SkyTint=new Color(0.38f,0.45f,0.58f), SkyGround=new Color(0.18f,0.20f,0.24f), SkyExposure=0.95f, SkyAtmosphere=1.40f,Biome=2, LayoutStyle=2, IsDark=false },
        new LevelConfig { Number=8,  Title="NIVEL 8: BASE DE COMUNICACIONES",  Soldiers=4, Scouts=3, Heavies=2, Snipers=1, HasBoss=false, BaseEnemyHealth=90,  BaseSpeed=4.4f, BaseDamage=15, AttackInterval=0.85f, DetectionDist=25f, AttackDist=15f, ReserveAmmo=32, MedkitCount=1, AmmoBoxCount=2, SunColor=new Color(1.00f,0.56f,0.34f), SunIntensity=1.20f, SunEuler=new Vector3(14,-125,0),AmbientColor=new Color(0.30f,0.26f,0.30f), FogColor=new Color(0.42f,0.30f,0.28f), FogDensity=0.0085f, SkyTint=new Color(0.76f,0.34f,0.22f), SkyGround=new Color(0.18f,0.14f,0.16f), SkyExposure=0.90f, SkyAtmosphere=2.10f,Biome=2, LayoutStyle=3, IsDark=true },
        new LevelConfig { Number=9,  Title="NIVEL 9: ASALTO NOCTURNO",         Soldiers=4, Scouts=3, Heavies=2, Snipers=2, HasBoss=false, BaseEnemyHealth=95,  BaseSpeed=4.6f, BaseDamage=16, AttackInterval=0.80f, DetectionDist=26f, AttackDist=16f, ReserveAmmo=28, MedkitCount=1, AmmoBoxCount=2, SunColor=new Color(0.48f,0.62f,0.92f), SunIntensity=0.85f, SunEuler=new Vector3(55,-140,0),AmbientColor=new Color(0.18f,0.22f,0.32f), FogColor=new Color(0.08f,0.11f,0.18f), FogDensity=0.0115f, SkyTint=new Color(0.08f,0.12f,0.24f), SkyGround=new Color(0.04f,0.05f,0.09f), SkyExposure=0.45f, SkyAtmosphere=0.60f,Biome=2, LayoutStyle=0, IsDark=true },
        new LevelConfig { Number=10, Title="NIVEL 10: BÚNKER BLINDADO",        Soldiers=4, Scouts=4, Heavies=2, Snipers=2, HasBoss=false, BaseEnemyHealth=100, BaseSpeed=4.8f, BaseDamage=17, AttackInterval=0.78f, DetectionDist=28f, AttackDist=17f, ReserveAmmo=28, MedkitCount=1, AmmoBoxCount=2, SunColor=new Color(0.68f,0.74f,0.84f), SunIntensity=1.05f, SunEuler=new Vector3(58,-155,0),AmbientColor=new Color(0.24f,0.27f,0.32f), FogColor=new Color(0.22f,0.25f,0.30f), FogDensity=0.0095f, SkyTint=new Color(0.24f,0.28f,0.35f), SkyGround=new Color(0.12f,0.13f,0.15f), SkyExposure=0.70f, SkyAtmosphere=1.30f,Biome=3, LayoutStyle=1, IsDark=true },
        new LevelConfig { Number=11, Title="NIVEL 11: LÍNEA CRÍTICA",          Soldiers=5, Scouts=4, Heavies=3, Snipers=2, HasBoss=false, BaseEnemyHealth=110, BaseSpeed=5.1f, BaseDamage=18, AttackInterval=0.72f, DetectionDist=30f, AttackDist=18f, ReserveAmmo=24, MedkitCount=1, AmmoBoxCount=3, SunColor=new Color(1.00f,0.48f,0.30f), SunIntensity=1.15f, SunEuler=new Vector3(18,-168,0),AmbientColor=new Color(0.28f,0.20f,0.20f), FogColor=new Color(0.32f,0.20f,0.18f), FogDensity=0.0100f, SkyTint=new Color(0.65f,0.22f,0.16f), SkyGround=new Color(0.16f,0.10f,0.10f), SkyExposure=0.75f, SkyAtmosphere=2.30f,Biome=3, LayoutStyle=2, IsDark=true },
        new LevelConfig { Number=12, Title="NIVEL 12: CIUDADELA FRONTLINE",    Soldiers=4, Scouts=4, Heavies=3, Snipers=3, HasBoss=true,  BaseEnemyHealth=120, BaseSpeed=5.4f, BaseDamage=20, AttackInterval=0.68f, DetectionDist=32f, AttackDist=19f, ReserveAmmo=24, MedkitCount=2, AmmoBoxCount=3, SunColor=new Color(0.95f,0.38f,0.28f), SunIntensity=1.10f, SunEuler=new Vector3(16,-180,0),AmbientColor=new Color(0.26f,0.18f,0.20f), FogColor=new Color(0.22f,0.14f,0.16f), FogDensity=0.0105f, SkyTint=new Color(0.55f,0.14f,0.16f), SkyGround=new Color(0.12f,0.08f,0.09f), SkyExposure=0.65f, SkyAtmosphere=2.50f,Biome=3, LayoutStyle=3, IsDark=true },
    };

    static Material[] matGroundBiomes;
    static Material matWall, matCrate, matMetal, matRusty, matBrick, matVehicle, matGun, matGunWood, matTire;
    static Material matRoof, matWindowDark, matWindowLit, matSkin, matBoot, matSandbag;
    static Material matPhAmmo, matPhBarrier, matPhBarrel, matPhCrate;
    static Material matMedkit, matMedkitCross, matAmmo, matAmmoGlow;
    static Material matSoldier, matScout, matHeavy, matSniper, matBoss, matHelmet;
    static Material matVisorRed, matVisorOrange, matVisorPurple, matVisorCyan, matVisorGold;
    static Material matLampWarm, matLampEmergency, matHoloRed;
    static VolumeProfile ppDay, ppSunset, ppNight, ppStorm;
    static Mesh gableRoofMesh;
    static GameObject fbxAmmo, fbxBarrier, fbxBarrel, fbxCrate;
    static TMP_FontAsset uiFont;

    [MenuItem("Operacion Frontline/1. Generar Proyecto Completo (12 Niveles PBR)")]
    public static void BuildAllContent()
    {
        Debug.Log("[ProjectBuilder] Iniciando generación visual 2K PBR + Modelos FBX CC0 + Casas/Tanques/Soldados (12 niveles)...");
        EnsureDirectories();
        ConfigureTextures();
        CreateMaterials();
        LoadPolyHavenModels();
        CreateGableRoofMesh();
        CreatePostProcessProfiles();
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
        Debug.Log("[ProjectBuilder] ¡Proyecto 2K PBR completo generado (MainMenu + Level01..Level12)!");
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
        string[] files = Directory.GetFiles(TexturesDir, "*.jpg");
        foreach (string full in files)
        {
            string assetPath = full.Replace("\\", "/");
            TextureImporter ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (ti == null) continue;

            bool dirty = false;
            if (assetPath.EndsWith("_Normal.jpg"))
            {
                if (ti.textureType != TextureImporterType.NormalMap) { ti.textureType = TextureImporterType.NormalMap; dirty = true; }
                if (ti.maxTextureSize != 2048) { ti.maxTextureSize = 2048; dirty = true; }
            }
            else if (assetPath.EndsWith("_AO.jpg"))
            {
                if (ti.sRGBTexture) { ti.sRGBTexture = false; dirty = true; }
                if (ti.maxTextureSize != 1024) { ti.maxTextureSize = 1024; dirty = true; }
            }
            else
            {
                if (ti.maxTextureSize != 2048) { ti.maxTextureSize = 2048; dirty = true; }
            }
            if (ti.anisoLevel != 8) { ti.anisoLevel = 8; dirty = true; }
            if (dirty) ti.SaveAndReimport();
        }
    }

    static Material CreateOrUpdateURPMaterial(string name, string albedoPath, string normalPath, string aoPath, Color tint, Vector2 tiling,
        float smoothness = 0.25f, float metallic = 0f, float bumpScale = 1.0f, Color? emission = null)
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
                mat.SetTextureScale("_BumpMap", tiling);
                mat.SetFloat("_BumpScale", bumpScale);
                mat.EnableKeyword("_NORMALMAP");
            }
        }
        if (!string.IsNullOrEmpty(aoPath))
        {
            Texture2D ao = AssetDatabase.LoadAssetAtPath<Texture2D>(aoPath);
            if (ao != null)
            {
                mat.SetTexture("_OcclusionMap", ao);
                mat.SetFloat("_OcclusionStrength", 1.0f);
            }
        }
        if (emission.HasValue)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission.Value);
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        else
        {
            mat.DisableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", Color.black);
        }

        EditorUtility.SetDirty(mat);
        return mat;
    }

    static void CreateMaterials()
    {
        // 4 Ground Biome Materials (2K Albedo + 2K Normal + AO)
        matGroundBiomes = new Material[4];
        matGroundBiomes[0] = CreateOrUpdateURPMaterial("Ground_Mat",          TexturesDir + "/Ground_Mud_Albedo.jpg",      TexturesDir + "/Ground_Mud_Normal.jpg",      TexturesDir + "/Ground_Mud_AO.jpg",      new Color(0.92f, 0.88f, 0.82f), new Vector2(18, 18), 0.18f, 0.00f, 1.15f);
        matGroundBiomes[1] = CreateOrUpdateURPMaterial("Ground_Asphalt_Mat",  TexturesDir + "/Ground_Asphalt_Albedo.jpg",  TexturesDir + "/Ground_Asphalt_Normal.jpg",  TexturesDir + "/Ground_Asphalt_AO.jpg",  new Color(0.88f, 0.88f, 0.90f), new Vector2(16, 16), 0.30f, 0.05f, 1.10f);
        matGroundBiomes[2] = CreateOrUpdateURPMaterial("Ground_Concrete_Mat", TexturesDir + "/Ground_Concrete_Albedo.jpg", TexturesDir + "/Ground_Concrete_Normal.jpg", TexturesDir + "/Ground_Concrete_AO.jpg", new Color(0.82f, 0.84f, 0.88f), new Vector2(16, 16), 0.36f, 0.08f, 1.05f);
        matGroundBiomes[3] = CreateOrUpdateURPMaterial("Ground_Rocks_Mat",    TexturesDir + "/Ground_Rocks_Albedo.jpg",    TexturesDir + "/Ground_Rocks_Normal.jpg",    TexturesDir + "/Ground_Rocks_AO.jpg",    new Color(0.75f, 0.70f, 0.68f), new Vector2(14, 14), 0.22f, 0.05f, 1.25f);

        // Architecture & Props (2K Albedo + Normal + AO)
        matWall    = CreateOrUpdateURPMaterial("Wall_Mat",    TexturesDir + "/Concrete_Albedo.jpg",      TexturesDir + "/Concrete_Normal.jpg",      TexturesDir + "/Concrete_AO.jpg",      new Color(0.84f, 0.84f, 0.82f), new Vector2(6, 1.2f),  0.22f, 0.00f, 1.15f);
        matCrate   = CreateOrUpdateURPMaterial("Crate_Mat",   TexturesDir + "/WoodCrate_Albedo.jpg",     TexturesDir + "/WoodCrate_Normal.jpg",     TexturesDir + "/WoodCrate_AO.jpg",     new Color(0.94f, 0.86f, 0.74f), new Vector2(1, 1),     0.25f, 0.00f, 1.15f);
        matMetal   = CreateOrUpdateURPMaterial("Metal_Mat",   TexturesDir + "/MetalPlate_Albedo.jpg",    TexturesDir + "/MetalPlate_Normal.jpg",    TexturesDir + "/MetalPlate_AO.jpg",    new Color(0.72f, 0.75f, 0.72f), new Vector2(2, 1),     0.58f, 0.72f, 1.10f);
        matRusty   = CreateOrUpdateURPMaterial("Rusty_Mat",   TexturesDir + "/RustyMetal_Albedo.jpg",    TexturesDir + "/RustyMetal_Normal.jpg",    TexturesDir + "/RustyMetal_AO.jpg",    new Color(0.90f, 0.84f, 0.78f), new Vector2(2, 1),     0.38f, 0.55f, 1.20f);
        matBrick   = CreateOrUpdateURPMaterial("Brick_Mat",   TexturesDir + "/BrickWall_Albedo.jpg",     TexturesDir + "/BrickWall_Normal.jpg",     TexturesDir + "/BrickWall_AO.jpg",     new Color(0.88f, 0.80f, 0.76f), new Vector2(3, 1.5f),  0.20f, 0.00f, 1.20f);
        matVehicle = CreateOrUpdateURPMaterial("Vehicle_Mat", TexturesDir + "/TacticalMetal_Albedo.jpg", TexturesDir + "/TacticalMetal_Normal.jpg", TexturesDir + "/TacticalMetal_AO.jpg", new Color(0.32f, 0.40f, 0.28f), new Vector2(2, 2),     0.48f, 0.65f, 1.00f);

        // Weapon & Tires
        matGun     = CreateOrUpdateURPMaterial("Gun_Mat",     TexturesDir + "/TacticalMetal_Albedo.jpg", TexturesDir + "/TacticalMetal_Normal.jpg", TexturesDir + "/TacticalMetal_AO.jpg", new Color(0.22f, 0.24f, 0.26f), new Vector2(2, 2),     0.65f, 0.85f, 0.85f);
        matGunWood = CreateOrUpdateURPMaterial("GunWood_Mat", TexturesDir + "/WoodCrate_Albedo.jpg",     TexturesDir + "/WoodCrate_Normal.jpg",     TexturesDir + "/WoodCrate_AO.jpg",     new Color(0.55f, 0.36f, 0.22f), new Vector2(1, 1),     0.35f, 0.05f, 0.80f);
        matTire    = CreateOrUpdateURPMaterial("Tire_Mat",    null, TexturesDir + "/Ground_Asphalt_Normal.jpg", null, new Color(0.10f, 0.10f, 0.11f), new Vector2(2, 2), 0.18f, 0.05f, 1.0f);

        // Pickups (with subtle HDR emission accents)
        matMedkit      = CreateOrUpdateURPMaterial("Medkit_Mat",      null, TexturesDir + "/TacticalMetal_Normal.jpg", null, new Color(0.95f, 0.96f, 0.98f), Vector2.one, 0.55f, 0.15f, 0.35f);
        matMedkitCross = CreateOrUpdateURPMaterial("MedkitCross_Mat", null, null, null, new Color(0.95f, 0.12f, 0.12f), Vector2.one, 0.50f, 0f, 1f, new Color(1.8f, 0.15f, 0.15f));
        matAmmo        = CreateOrUpdateURPMaterial("Ammo_Mat",        TexturesDir + "/TacticalMetal_Albedo.jpg", TexturesDir + "/TacticalMetal_Normal.jpg", TexturesDir + "/TacticalMetal_AO.jpg", new Color(0.26f, 0.48f, 0.22f), Vector2.one, 0.45f, 0.50f, 0.7f);
        matAmmoGlow    = CreateOrUpdateURPMaterial("AmmoGlow_Mat",    null, null, null, new Color(1.0f, 0.78f, 0.20f), Vector2.one, 0.60f, 0.2f, 1f, new Color(2.2f, 1.5f, 0.2f));

        // Enemy Tactical Fabric Armor (FabricArmor Normal + AO!)
        string fabNor = TexturesDir + "/FabricArmor_Normal.jpg";
        string fabAO  = TexturesDir + "/FabricArmor_AO.jpg";
        matSoldier = CreateOrUpdateURPMaterial("Enemy_Soldier_Mat", null, fabNor, fabAO, new Color(0.58f, 0.20f, 0.16f), new Vector2(3, 3), 0.22f, 0.08f, 1.15f);
        matScout   = CreateOrUpdateURPMaterial("Enemy_Scout_Mat",   null, fabNor, fabAO, new Color(0.80f, 0.42f, 0.10f), new Vector2(3, 3), 0.28f, 0.10f, 1.15f);
        matHeavy   = CreateOrUpdateURPMaterial("Enemy_Heavy_Mat",   TexturesDir + "/TacticalMetal_Albedo.jpg", TexturesDir + "/TacticalMetal_Normal.jpg", TexturesDir + "/TacticalMetal_AO.jpg", new Color(0.32f, 0.18f, 0.46f), new Vector2(2, 2), 0.52f, 0.72f, 1.0f);
        matSniper  = CreateOrUpdateURPMaterial("Enemy_Sniper_Mat",  null, fabNor, fabAO, new Color(0.14f, 0.30f, 0.46f), new Vector2(3, 3), 0.25f, 0.12f, 1.15f);
        matBoss    = CreateOrUpdateURPMaterial("Enemy_Boss_Mat",    TexturesDir + "/TacticalMetal_Albedo.jpg", TexturesDir + "/TacticalMetal_Normal.jpg", TexturesDir + "/TacticalMetal_AO.jpg", new Color(0.68f, 0.10f, 0.22f), new Vector2(2, 2), 0.62f, 0.82f, 1.1f);
        matHelmet  = CreateOrUpdateURPMaterial("Enemy_Helmet_Mat",  TexturesDir + "/TacticalMetal_Albedo.jpg", TexturesDir + "/TacticalMetal_Normal.jpg", TexturesDir + "/TacticalMetal_AO.jpg", new Color(0.22f, 0.24f, 0.22f), Vector2.one, 0.55f, 0.70f, 0.7f);

        // HDR Emissive Visors, Lights & Holographic Sight (Bloom!)
        matVisorRed      = CreateOrUpdateURPMaterial("Visor_Red_Mat",    null, null, null, Color.red,    Vector2.one, 0.8f, 0.2f, 1f, new Color(3.2f, 0.35f, 0.25f));
        matVisorOrange   = CreateOrUpdateURPMaterial("Visor_Orange_Mat", null, null, null, Color.yellow, Vector2.one, 0.8f, 0.2f, 1f, new Color(3.4f, 1.40f, 0.20f));
        matVisorPurple   = CreateOrUpdateURPMaterial("Visor_Purple_Mat", null, null, null, Color.magenta,Vector2.one, 0.8f, 0.2f, 1f, new Color(2.6f, 0.45f, 3.60f));
        matVisorCyan     = CreateOrUpdateURPMaterial("Visor_Cyan_Mat",   null, null, null, Color.cyan,   Vector2.one, 0.8f, 0.2f, 1f, new Color(0.30f, 2.80f, 3.60f));
        matVisorGold     = CreateOrUpdateURPMaterial("Visor_Gold_Mat",   null, null, null, Color.yellow, Vector2.one, 0.9f, 0.3f, 1f, new Color(4.0f, 2.80f, 0.40f));
        matLampWarm      = CreateOrUpdateURPMaterial("Lamp_Warm_Mat",    null, null, null, Color.white,  Vector2.one, 0.9f, 0.0f, 1f, new Color(3.2f, 2.70f, 1.80f));
        matLampEmergency = CreateOrUpdateURPMaterial("Lamp_Emerg_Mat",   null, null, null, Color.red,    Vector2.one, 0.9f, 0.0f, 1f, new Color(3.8f, 0.40f, 0.25f));
        matHoloRed       = CreateOrUpdateURPMaterial("Holo_Dot_Mat",     null, null, null, Color.red,    Vector2.one, 0.9f, 0.0f, 1f, new Color(4.2f, 0.35f, 0.25f));

        // Architectural & Character realism materials
        matRoof       = CreateOrUpdateURPMaterial("Roof_Tile_Mat",   TexturesDir + "/BrickWall_Albedo.jpg",     TexturesDir + "/BrickWall_Normal.jpg",     TexturesDir + "/BrickWall_AO.jpg",     new Color(0.36f, 0.24f, 0.20f), new Vector2(4, 2),   0.25f, 0.05f, 1.15f);
        matWindowDark = CreateOrUpdateURPMaterial("Window_Dark_Mat", null, null, null, new Color(0.08f, 0.12f, 0.16f), Vector2.one, 0.92f, 0.45f, 1f);
        matWindowLit  = CreateOrUpdateURPMaterial("Window_Lit_Mat",  null, null, null, new Color(0.95f, 0.78f, 0.45f), Vector2.one, 0.85f, 0.10f, 1f, new Color(2.2f, 1.55f, 0.65f));
        matSkin       = CreateOrUpdateURPMaterial("Soldier_Skin_Mat",null, null, null, new Color(0.76f, 0.58f, 0.46f), Vector2.one, 0.22f, 0.00f, 1f);
        matBoot       = CreateOrUpdateURPMaterial("Soldier_Boot_Mat",null, TexturesDir + "/FabricArmor_Normal.jpg", null, new Color(0.12f, 0.11f, 0.10f), Vector2.one, 0.32f, 0.10f, 0.8f);
        matSandbag    = CreateOrUpdateURPMaterial("Sandbag_Mat",     null, TexturesDir + "/FabricArmor_Normal.jpg", TexturesDir + "/FabricArmor_AO.jpg", new Color(0.62f, 0.56f, 0.44f), new Vector2(2, 2), 0.12f, 0f, 1.2f);

        // Poly Haven FBX Materials (URP/Lit with real Poly Haven PBR maps)
        string ph = GameRoot + "/Models/PolyHaven";
        matPhAmmo    = CreateOrUpdateURPMaterial("PH_AmmoBox_Mat",  ph + "/ammo_box/textures/ammo_box_diff_1k.jpg",               null, null, Color.white, Vector2.one, 0.45f, 0.45f, 1f);
        matPhBarrier = CreateOrUpdateURPMaterial("PH_Barrier_Mat",  ph + "/concrete_road_barrier/textures/concrete_road_barrier_diff_1k.jpg", TexturesDir + "/Concrete_Normal.jpg", null, Color.white, Vector2.one, 0.22f, 0.0f, 0.8f);
        matPhBarrel  = CreateOrUpdateURPMaterial("PH_Barrel_Mat",   ph + "/barrel_03/textures/barrel_03_diff_1k.jpg",             null, null, Color.white, Vector2.one, 0.52f, 0.65f, 1f);
        matPhCrate   = CreateOrUpdateURPMaterial("PH_Crate_Mat",    ph + "/wooden_crate_01/textures/wooden_crate_01_diff_1k.jpg", TexturesDir + "/WoodCrate_Normal.jpg", null, Color.white, Vector2.one, 0.28f, 0.05f, 0.7f);

        AssetDatabase.SaveAssets();
    }

    static void LoadPolyHavenModels()
    {
        string ph = GameRoot + "/Models/PolyHaven";
        fbxAmmo    = AssetDatabase.LoadAssetAtPath<GameObject>(ph + "/ammo_box/ammo_box.fbx");
        fbxBarrier = AssetDatabase.LoadAssetAtPath<GameObject>(ph + "/concrete_road_barrier/concrete_road_barrier.fbx");
        fbxBarrel  = AssetDatabase.LoadAssetAtPath<GameObject>(ph + "/barrel_03/barrel_03.fbx");
        fbxCrate   = AssetDatabase.LoadAssetAtPath<GameObject>(ph + "/wooden_crate_01/wooden_crate_01.fbx");
        Debug.Log($"[ProjectBuilder] PolyHaven FBX loaded -> Ammo:{fbxAmmo!=null}, Barrier:{fbxBarrier!=null}, Barrel:{fbxBarrel!=null}, Crate:{fbxCrate!=null}");
    }

    static void CreateGableRoofMesh()
    {
        string path = GameRoot + "/Models/GableRoof.asset";
        gableRoofMesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (gableRoofMesh != null) return;

        // Unit triangular prism roof: width 1 (X: -0.5..0.5), height 1 (Y: 0..1), length 1 (Z: -0.5..0.5)
        Mesh m = new Mesh { name = "GableRoof" };
        Vector3[] v = {
            // Left slope
            new Vector3(-0.55f, 0f, -0.55f), new Vector3(0f, 1f, -0.55f), new Vector3(0f, 1f, 0.55f), new Vector3(-0.55f, 0f, 0.55f),
            // Right slope
            new Vector3(0.55f, 0f, 0.55f), new Vector3(0f, 1f, 0.55f), new Vector3(0f, 1f, -0.55f), new Vector3(0.55f, 0f, -0.55f),
            // Front gable triangle
            new Vector3(-0.55f, 0f, -0.55f), new Vector3(0.55f, 0f, -0.55f), new Vector3(0f, 1f, -0.55f),
            // Back gable triangle
            new Vector3(0.55f, 0f, 0.55f), new Vector3(-0.55f, 0f, 0.55f), new Vector3(0f, 1f, 0.55f),
            // Bottom
            new Vector3(-0.55f, 0f, 0.55f), new Vector3(0.55f, 0f, 0.55f), new Vector3(0.55f, 0f, -0.55f), new Vector3(-0.55f, 0f, -0.55f)
        };
        Vector2[] uv = {
            new Vector2(0,0), new Vector2(0,1), new Vector2(1,1), new Vector2(1,0),
            new Vector2(0,0), new Vector2(0,1), new Vector2(1,1), new Vector2(1,0),
            new Vector2(0,0), new Vector2(1,0), new Vector2(0.5f,1),
            new Vector2(0,0), new Vector2(1,0), new Vector2(0.5f,1),
            new Vector2(0,0), new Vector2(1,0), new Vector2(1,1), new Vector2(0,1)
        };
        int[] tris = {
            0,2,1, 0,3,2,
            4,6,5, 4,7,6,
            8,10,9,
            11,13,12,
            14,16,15, 14,17,16
        };
        m.vertices = v;
        m.uv = uv;
        m.triangles = tris;
        m.RecalculateNormals();
        m.RecalculateBounds();
        AssetDatabase.CreateAsset(m, path);
        gableRoofMesh = m;
    }

    static VolumeProfile CreateOrUpdatePostProcess(string name, float bloomIntensity, float vignetteIntensity, float contrast, float saturation, float postExposure)
    {
        string path = $"{MaterialsDir}/{name}.asset";
        VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
        }
        profile.components.Clear();

        Tonemapping tm = profile.Add<Tonemapping>(true);
        tm.mode.Override(TonemappingMode.ACES);

        Bloom bloom = profile.Add<Bloom>(true);
        bloom.threshold.Override(1.05f);
        bloom.intensity.Override(bloomIntensity);
        bloom.scatter.Override(0.68f);

        Vignette vig = profile.Add<Vignette>(true);
        vig.intensity.Override(vignetteIntensity);
        vig.smoothness.Override(0.45f);

        ColorAdjustments ca = profile.Add<ColorAdjustments>(true);
        ca.postExposure.Override(postExposure);
        ca.contrast.Override(contrast);
        ca.saturation.Override(saturation);

        EditorUtility.SetDirty(profile);
        return profile;
    }

    static void CreatePostProcessProfiles()
    {
        ppDay    = CreateOrUpdatePostProcess("PostProcess_Day",    0.55f, 0.20f, 12f,  8f,  0.05f);
        ppSunset = CreateOrUpdatePostProcess("PostProcess_Sunset", 0.72f, 0.24f, 15f, 12f,  0.05f);
        ppNight  = CreateOrUpdatePostProcess("PostProcess_Night",  0.95f, 0.30f, 16f,  6f,  0.15f);
        ppStorm  = CreateOrUpdatePostProcess("PostProcess_Storm",  0.90f, 0.28f, 18f, 14f,  0.10f);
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
        SavePrefab(BuildAmmoPrototype(),   PrefabsDir + "/AmmoBox_01.prefab");
        SavePrefab(BuildEnemyPrototype("Enemy_Soldier", matSoldier, matVisorRed,    1.00f, 50,  2.8f, 8,  1.20f, 14f, 9f),  PrefabsDir + "/Enemy_Soldier.prefab");
        SavePrefab(BuildEnemyPrototype("Enemy_Scout",   matScout,   matVisorOrange, 0.90f, 45,  4.4f, 9,  0.95f, 18f, 10f), PrefabsDir + "/Enemy_Scout.prefab");
        SavePrefab(BuildEnemyPrototype("Enemy_Heavy",   matHeavy,   matVisorPurple, 1.25f, 130, 2.2f, 15, 1.35f, 18f, 11f), PrefabsDir + "/Enemy_Heavy.prefab");
        SavePrefab(BuildEnemyPrototype("Enemy_Sniper",  matSniper,  matVisorCyan,   0.96f, 65,  2.5f, 20, 1.65f, 30f, 24f), PrefabsDir + "/Enemy_Sniper.prefab");
        SavePrefab(BuildEnemyPrototype("Enemy_Boss",    matBoss,    matVisorGold,   1.48f, 300, 3.6f, 22, 0.85f, 34f, 20f), PrefabsDir + "/Enemy_Boss.prefab");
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

        CreateVisualChild(root.transform, "Body",   PrimitiveType.Cube, Vector3.zero,              new Vector3(0.68f, 0.44f, 0.46f), matMedkit);
        CreateVisualChild(root.transform, "Handle", PrimitiveType.Cube, new Vector3(0, 0.26f, 0),  new Vector3(0.28f, 0.08f, 0.10f), matGun);
        CreateVisualChild(root.transform, "CrossH", PrimitiveType.Cube, Vector3.zero,              new Vector3(0.34f, 0.09f, 0.49f), matMedkitCross);
        CreateVisualChild(root.transform, "CrossV", PrimitiveType.Cube, Vector3.zero,              new Vector3(0.09f, 0.28f, 0.49f), matMedkitCross);
        return root;
    }

    static GameObject BuildAmmoPrototype()
    {
        GameObject root = new GameObject("AmmoBox_01");
        SphereCollider sc = root.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 0.90f;
        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        root.AddComponent<AmmoPickup>();

        if (fbxAmmo != null)
        {
            GameObject visual = UnityEngine.Object.Instantiate(fbxAmmo, root.transform);
            visual.name = "AmmoBox_Mesh";
            visual.transform.localPosition = new Vector3(0f, -0.18f, 0f);
            visual.transform.localScale = Vector3.one * 2.2f;
            StripCollidersAndApplyMat(visual, matPhAmmo);
            CreateVisualChild(root.transform, "GlowRing", PrimitiveType.Cube, new Vector3(0, 0.25f, 0), new Vector3(0.45f, 0.04f, 0.25f), matAmmoGlow);
        }
        else
        {
            CreateVisualChild(root.transform, "Body",   PrimitiveType.Cube, Vector3.zero,              new Vector3(0.64f, 0.40f, 0.42f), matAmmo);
            CreateVisualChild(root.transform, "Lid",    PrimitiveType.Cube, new Vector3(0, 0.21f, 0),  new Vector3(0.68f, 0.06f, 0.46f), matGun);
            CreateVisualChild(root.transform, "Stripe", PrimitiveType.Cube, new Vector3(0, 0.02f, 0),  new Vector3(0.66f, 0.07f, 0.44f), matAmmoGlow);
        }
        return root;
    }

    static void StripCollidersAndApplyMat(GameObject go, Material mat)
    {
        foreach (var c in go.GetComponentsInChildren<Collider>())
            UnityEngine.Object.DestroyImmediate(c);
        if (mat != null)
        {
            foreach (var r in go.GetComponentsInChildren<Renderer>())
                r.sharedMaterial = mat;
        }
    }

    static GameObject BuildEnemyPrototype(string name, Material bodyMat, Material visorMat, float scale, int hp, float speed, int dmg, float interval, float detect, float atkDist)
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

        // Articulated realistic soldier hierarchy
        GameObject torsoPivot = new GameObject("TorsoPivot");
        torsoPivot.transform.SetParent(root.transform, false);
        torsoPivot.transform.localPosition = new Vector3(0f, 0.88f, 0f);

        // Left & Right Legs (pivoted at hip)
        GameObject leftLeg = new GameObject("LeftLegPivot");
        leftLeg.transform.SetParent(root.transform, false);
        leftLeg.transform.localPosition = new Vector3(-0.13f, 0.84f, 0f);
        CreateVisualChild(leftLeg.transform, "ThighL",   PrimitiveType.Capsule, new Vector3(0f, -0.22f, 0f),   new Vector3(0.16f, 0.24f, 0.17f), bodyMat);
        CreateVisualChild(leftLeg.transform, "KneePadL", PrimitiveType.Cube,    new Vector3(0f, -0.42f, 0.08f),new Vector3(0.13f, 0.12f, 0.08f), matBoot);
        CreateVisualChild(leftLeg.transform, "ShinL",    PrimitiveType.Capsule, new Vector3(0f, -0.58f, 0f),   new Vector3(0.14f, 0.22f, 0.15f), bodyMat);
        CreateVisualChild(leftLeg.transform, "BootL",    PrimitiveType.Cube,    new Vector3(0f, -0.78f, 0.06f),new Vector3(0.15f, 0.14f, 0.28f), matBoot);

        GameObject rightLeg = new GameObject("RightLegPivot");
        rightLeg.transform.SetParent(root.transform, false);
        rightLeg.transform.localPosition = new Vector3(0.13f, 0.84f, 0f);
        CreateVisualChild(rightLeg.transform, "ThighR",   PrimitiveType.Capsule, new Vector3(0f, -0.22f, 0f),   new Vector3(0.16f, 0.24f, 0.17f), bodyMat);
        CreateVisualChild(rightLeg.transform, "KneePadR", PrimitiveType.Cube,    new Vector3(0f, -0.42f, 0.08f),new Vector3(0.13f, 0.12f, 0.08f), matBoot);
        CreateVisualChild(rightLeg.transform, "ShinR",    PrimitiveType.Capsule, new Vector3(0f, -0.58f, 0f),   new Vector3(0.14f, 0.22f, 0.15f), bodyMat);
        CreateVisualChild(rightLeg.transform, "BootR",    PrimitiveType.Cube,    new Vector3(0f, -0.78f, 0.06f),new Vector3(0.15f, 0.14f, 0.28f), matBoot);

        // Pelvis, Belt, Pouches, Torso, MOLLE Tactical Vest, Backpack
        CreateVisualChild(torsoPivot.transform, "Pelvis",      PrimitiveType.Cube, new Vector3(0f,  0.00f, 0f),    new Vector3(0.40f, 0.18f, 0.24f), bodyMat);
        CreateVisualChild(torsoPivot.transform, "Belt",        PrimitiveType.Cube, new Vector3(0f,  0.08f, 0f),    new Vector3(0.43f, 0.07f, 0.27f), matBoot);
        CreateVisualChild(torsoPivot.transform, "PouchL",      PrimitiveType.Cube, new Vector3(-0.18f,0.10f, 0.15f), new Vector3(0.11f, 0.13f, 0.08f), matHelmet);
        CreateVisualChild(torsoPivot.transform, "PouchR",      PrimitiveType.Cube, new Vector3( 0.18f,0.10f, 0.15f), new Vector3(0.11f, 0.13f, 0.08f), matHelmet);
        CreateVisualChild(torsoPivot.transform, "Chest",       PrimitiveType.Cube, new Vector3(0f,  0.30f, 0f),    new Vector3(0.44f, 0.44f, 0.26f), bodyMat);
        CreateVisualChild(torsoPivot.transform, "ArmorVest",   PrimitiveType.Cube, new Vector3(0f,  0.32f, 0.01f), new Vector3(0.48f, 0.38f, 0.31f), matHelmet);
        CreateVisualChild(torsoPivot.transform, "ChestPlate",  PrimitiveType.Cube, new Vector3(0f,  0.34f, 0.16f), new Vector3(0.32f, 0.26f, 0.05f), bodyMat);
        CreateVisualChild(torsoPivot.transform, "Backpack",    PrimitiveType.Cube, new Vector3(0f,  0.32f,-0.22f), new Vector3(0.34f, 0.38f, 0.18f), matBoot);

        // Head, Neck, Face, Tactical Helmet with Rim & Glowing Visor Goggles
        GameObject headPivot = new GameObject("HeadPivot");
        headPivot.transform.SetParent(torsoPivot.transform, false);
        headPivot.transform.localPosition = new Vector3(0f, 0.56f, 0f);
        CreateVisualChild(headPivot.transform, "Neck",       PrimitiveType.Cylinder, new Vector3(0f, 0.04f, 0f),    new Vector3(0.12f, 0.06f, 0.12f), matSkin);
        CreateVisualChild(headPivot.transform, "Head",       PrimitiveType.Sphere,   new Vector3(0f, 0.18f, 0f),    new Vector3(0.24f, 0.27f, 0.25f), matSkin);
        CreateVisualChild(headPivot.transform, "Balaclava",  PrimitiveType.Sphere,   new Vector3(0f, 0.16f, -0.01f),new Vector3(0.25f, 0.22f, 0.25f), matBoot);
        CreateVisualChild(headPivot.transform, "HelmetDome", PrimitiveType.Sphere,   new Vector3(0f, 0.24f, -0.01f),new Vector3(0.30f, 0.22f, 0.32f), matHelmet);
        CreateVisualChild(headPivot.transform, "HelmetRim",  PrimitiveType.Cube,     new Vector3(0f, 0.22f, 0.12f), new Vector3(0.26f, 0.04f, 0.14f), matHelmet);
        CreateVisualChild(headPivot.transform, "VisorGoggle",PrimitiveType.Cube,     new Vector3(0f, 0.18f, 0.13f), new Vector3(0.22f, 0.075f,0.06f), visorMat);

        // Left Arm (supporting rifle forend)
        GameObject leftArm = new GameObject("LeftArmPivot");
        leftArm.transform.SetParent(torsoPivot.transform, false);
        leftArm.transform.localPosition = new Vector3(-0.29f, 0.44f, 0.02f);
        leftArm.transform.localRotation = Quaternion.Euler(-56f, 18f, 0f);
        CreateVisualChild(leftArm.transform, "ShoulderPadL", PrimitiveType.Sphere,  new Vector3(0f,  0.00f, 0f), new Vector3(0.16f, 0.16f, 0.16f), matHelmet);
        CreateVisualChild(leftArm.transform, "UpperArmL",    PrimitiveType.Capsule, new Vector3(0f, -0.16f, 0f), new Vector3(0.12f, 0.16f, 0.12f), bodyMat);
        CreateVisualChild(leftArm.transform, "ForearmL",     PrimitiveType.Capsule, new Vector3(0f, -0.38f, 0f), new Vector3(0.10f, 0.16f, 0.10f), bodyMat);
        CreateVisualChild(leftArm.transform, "GloveL",       PrimitiveType.Sphere,  new Vector3(0f, -0.52f, 0f), new Vector3(0.09f, 0.09f, 0.10f), matBoot);

        // Right Arm + Detailed Assault Rifle
        GameObject rightArm = new GameObject("RightArmPivot");
        rightArm.transform.SetParent(torsoPivot.transform, false);
        rightArm.transform.localPosition = new Vector3(0.29f, 0.44f, 0.02f);
        rightArm.transform.localRotation = Quaternion.Euler(-60f, -8f, 0f);
        CreateVisualChild(rightArm.transform, "ShoulderPadR", PrimitiveType.Sphere,  new Vector3(0f,  0.00f, 0f), new Vector3(0.16f, 0.16f, 0.16f), matHelmet);
        CreateVisualChild(rightArm.transform, "UpperArmR",    PrimitiveType.Capsule, new Vector3(0f, -0.16f, 0f), new Vector3(0.12f, 0.16f, 0.12f), bodyMat);
        CreateVisualChild(rightArm.transform, "ForearmR",     PrimitiveType.Capsule, new Vector3(0f, -0.38f, 0f), new Vector3(0.10f, 0.16f, 0.10f), bodyMat);
        CreateVisualChild(rightArm.transform, "GloveR",       PrimitiveType.Sphere,  new Vector3(0f, -0.52f, 0f), new Vector3(0.09f, 0.09f, 0.10f), matBoot);

        // Assault rifle attached to right hand
        GameObject gunHolder = new GameObject("EnemyWeapon");
        gunHolder.transform.SetParent(rightArm.transform, false);
        gunHolder.transform.localPosition = new Vector3(-0.04f, -0.50f, 0.04f);
        gunHolder.transform.localRotation = Quaternion.Euler(60f, 0f, 0f);
        CreateVisualChild(gunHolder.transform, "Stock",    PrimitiveType.Cube,     new Vector3(0f, 0.00f, -0.22f), new Vector3(0.055f, 0.09f, 0.24f), matGunWood);
        CreateVisualChild(gunHolder.transform, "Receiver", PrimitiveType.Cube,     new Vector3(0f, 0.01f,  0.04f), new Vector3(0.065f, 0.10f, 0.34f), matGun);
        CreateVisualChild(gunHolder.transform, "Mag",      PrimitiveType.Cube,     new Vector3(0f,-0.09f,  0.06f), new Vector3(0.045f, 0.14f, 0.08f), matGun, Quaternion.Euler(12f,0,0));
        CreateVisualChild(gunHolder.transform, "Barrel",   PrimitiveType.Cylinder, new Vector3(0f, 0.02f,  0.34f), new Vector3(0.028f, 0.20f, 0.028f), matMetal, Quaternion.Euler(90f, 0f, 0f));

        // Attach EnemyAnimator for procedural walking, breathing & death animation!
        EnemyAnimator anim = root.AddComponent<EnemyAnimator>();
        SetPrivateField(anim, "leftLegPivot", leftLeg.transform);
        SetPrivateField(anim, "rightLegPivot", rightLeg.transform);
        SetPrivateField(anim, "leftArmPivot", leftArm.transform);
        SetPrivateField(anim, "rightArmPivot", rightArm.transform);
        SetPrivateField(anim, "torsoPivot", torsoPivot.transform);
        SetPrivateField(anim, "headPivot", headPivot.transform);

        return root;
    }

    static GameObject CreateVisualChild(Transform parent, string name, PrimitiveType type, Vector3 localPos, Vector3 localScale, Material mat, Quaternion? localRot = null)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = localScale;
        if (localRot.HasValue) go.transform.localRotation = localRot.Value;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static void CreateMainMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.06f, 0.08f, 0.11f, 1f);
        camObj.AddComponent<AudioListener>();

        CreateEventSystem();

        GameObject canvasObj = CreateCanvas("Canvas");
        GameObject menuCtrlObj = new GameObject("MenuController");
        MainMenu mainMenu = menuCtrlObj.AddComponent<MainMenu>();

        GameObject bg = CreatePanel(canvasObj.transform, "BackgroundPanel", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.06f, 0.08f, 0.11f, 1f));

        CreateTMPText(bg.transform, "TitleText", "OPERACIÓN FRONTLINE", 68, FontStyles.Bold, new Color(0.96f, 0.86f, 0.44f),
            new Vector2(0.5f, 0.87f), new Vector2(0.5f, 0.87f), new Vector2(1150, 90), Vector2.zero, TextAlignmentOptions.Center);

        CreateTMPText(bg.transform, "SubtitleText", "CAMPAÑA TÁCTICA 3D · 12 NIVELES · 4 BIOMAS PBR 2K · UNITY 6 URP", 23, FontStyles.Normal, new Color(0.80f, 0.85f, 0.90f),
            new Vector2(0.5f, 0.79f), new Vector2(0.5f, 0.79f), new Vector2(1100, 45), Vector2.zero, TextAlignmentOptions.Center);

        CreateTMPText(bg.transform, "ControlsHint", "CONTROLES: WASD Mover  |  SHIFT Correr  |  ESPACIO Saltar  |  CLIC Disparar  |  R Recargar  |  ESC Pausa", 19, FontStyles.Normal, new Color(0.62f, 0.68f, 0.74f),
            new Vector2(0.5f, 0.06f), new Vector2(0.5f, 0.06f), new Vector2(1300, 40), Vector2.zero, TextAlignmentOptions.Center);

        Button btnPlay = CreateButton(bg.transform, "BtnJugar", "JUGAR (NIVEL 1)", new Vector2(0.5f, 0.67f), new Vector2(360, 64), new Color(0.18f, 0.48f, 0.24f), 28);
        UnityEventTools.AddPersistentListener(btnPlay.onClick, mainMenu.Play);

        Button btnSelect = CreateButton(bg.transform, "BtnNiveles", "SELECTOR DE 12 NIVELES", new Vector2(0.5f, 0.58f), new Vector2(360, 56), new Color(0.20f, 0.34f, 0.50f), 24);
        UnityEventTools.AddPersistentListener(btnSelect.onClick, mainMenu.ToggleLevelSelect);

        Button btnExit = CreateButton(bg.transform, "BtnSalir", "SALIR", new Vector2(0.5f, 0.49f), new Vector2(360, 54), new Color(0.55f, 0.18f, 0.18f), 24);
        UnityEventTools.AddPersistentListener(btnExit.onClick, mainMenu.Exit);

        GameObject levelPanel = CreatePanel(bg.transform, "LevelSelectPanel",
            new Vector2(0.5f, 0.26f), new Vector2(0.5f, 0.26f), new Vector2(1180, 265), Vector2.zero, new Color(0.11f, 0.14f, 0.18f, 0.95f));
        SetPrivateField(mainMenu, "levelSelectPanel", levelPanel);

        CreateTMPText(levelPanel.transform, "GridTitle", "SELECCIONAR MISIÓN (DIFICULTAD PROGRESIVA NIVEL 1 → NIVEL 12)", 20, FontStyles.Bold, new Color(0.96f, 0.86f, 0.44f),
            new Vector2(0.5f, 0.90f), new Vector2(0.5f, 0.90f), new Vector2(1100, 36), Vector2.zero, TextAlignmentOptions.Center);

        for (int i = 0; i < 12; i++)
        {
            int levelNum = i + 1;
            int col = i % 6;
            int row = i / 6;
            float x = -475f + col * 190f;
            float y = 26f - row * 92f;

            Color c = Color.Lerp(new Color(0.18f, 0.44f, 0.28f), new Color(0.64f, 0.16f, 0.18f), i / 11f);
            Button lvlBtn = CreateButton(levelPanel.transform, $"BtnLevel{levelNum:00}", $"NIVEL {levelNum}\n({TotalEnemies(Levels[i])} Enem.)", new Vector2(0.5f, 0.5f), new Vector2(172, 74), c, 18);
            lvlBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(x, y);
            UnityEventTools.AddIntPersistentListener(lvlBtn.onClick, mainMenu.PlayLevel, levelNum);
        }

        EditorSceneManager.SaveScene(scene, ScenesDir + "/MainMenu.unity");
    }

    static int TotalEnemies(LevelConfig cfg)
    {
        return cfg.Soldiers + cfg.Scouts + cfg.Heavies + cfg.Snipers + (cfg.HasBoss ? 1 : 0);
    }

    static Material CreateLevelSkybox(LevelConfig cfg)
    {
        string skyPath = $"{MaterialsDir}/Skybox_Level{cfg.Number:00}.mat";
        Shader skyShader = Shader.Find("Skybox/Procedural");
        if (skyShader == null) return null;

        Material sky = AssetDatabase.LoadAssetAtPath<Material>(skyPath);
        if (sky == null)
        {
            sky = new Material(skyShader);
            AssetDatabase.CreateAsset(sky, skyPath);
        }
        else sky.shader = skyShader;

        sky.SetFloat("_SunSize", 0.045f);
        sky.SetFloat("_SunSizeConvergence", 6f);
        sky.SetFloat("_AtmosphereThickness", cfg.SkyAtmosphere);
        sky.SetColor("_SkyTint", cfg.SkyTint);
        sky.SetColor("_GroundColor", cfg.SkyGround);
        sky.SetFloat("_Exposure", cfg.SkyExposure);
        EditorUtility.SetDirty(sky);
        return sky;
    }

    static void CreateLevelScene(LevelConfig cfg, string scenePath)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Skybox, Lighting & Atmosphere
        Material sky = CreateLevelSkybox(cfg);
        if (sky != null) RenderSettings.skybox = sky;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = cfg.AmbientColor * 1.25f;
        RenderSettings.ambientEquatorColor = cfg.AmbientColor;
        RenderSettings.ambientGroundColor = cfg.AmbientColor * 0.55f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = cfg.FogColor;
        RenderSettings.fogDensity = cfg.FogDensity;

        GameObject env = new GameObject("Environment");

        // Directional Light (Sun / Moon)
        GameObject lightObj = new GameObject("Directional Light");
        lightObj.transform.SetParent(env.transform, false);
        lightObj.transform.eulerAngles = cfg.SunEuler;
        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = cfg.SunColor;
        light.intensity = cfg.SunIntensity;
        light.shadows = LightShadows.Soft;
        light.shadowStrength = 0.85f;
        RenderSettings.sun = light;

        // Global URP Post-Processing Volume (ACES + Bloom + Vignette)
        GameObject volObj = new GameObject("GlobalPostProcess");
        volObj.transform.SetParent(env.transform, false);
        Volume vol = volObj.AddComponent<Volume>();
        vol.isGlobal = true;
        if (cfg.Number == 9 || cfg.Number == 10) vol.sharedProfile = ppNight;
        else if (cfg.Number >= 11) vol.sharedProfile = ppStorm;
        else if (cfg.Number == 5 || cfg.Number == 6 || cfg.Number == 8) vol.sharedProfile = ppSunset;
        else vol.sharedProfile = ppDay;

        // Ground (80x80m plane with biome-specific 2K PBR material)
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.SetParent(env.transform, false);
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(8f, 1f, 8f);
        ground.isStatic = true;
        ground.GetComponent<Renderer>().sharedMaterial = matGroundBiomes[cfg.Biome % matGroundBiomes.Length];

        // 4 Perimeter Containment Walls
        Material perimMat = cfg.Biome == 3 ? matRusty : matWall;
        CreateWall(env.transform, "Wall_North", new Vector3(0f, 2.5f, 40f),  new Vector3(80f, 5f, 1.2f), perimMat);
        CreateWall(env.transform, "Wall_South", new Vector3(0f, 2.5f, -40f), new Vector3(80f, 5f, 1.2f), perimMat);
        CreateWall(env.transform, "Wall_East",  new Vector3(40f, 2.5f, 0f),  new Vector3(1.2f, 5f, 80f), perimMat);
        CreateWall(env.transform, "Wall_West",  new Vector3(-40f, 2.5f, 0f), new Vector3(1.2f, 5f, 80f), perimMat);

        // Tactical Geometry + Lights
        BuildLevelLayout(env.transform, cfg);

        // Navigation (NavMeshSurface) & Bake
        GameObject navObj = new GameObject("Navigation");
        NavMeshSurface surface = navObj.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.All;
        surface.BuildNavMesh();

        // Player
        GameObject player = CreatePlayer(cfg);
        Health playerHealth = player.GetComponent<Health>();
        GunRaycast gun = player.GetComponentInChildren<GunRaycast>();

        // PatrolPoints & Enemies
        GameObject patrolRoot = new GameObject("PatrolPoints");
        int totalEnemies = TotalEnemies(cfg);
        SpawnEnemiesForLevel(cfg, player.transform, patrolRoot.transform);

        // Pickups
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
        Material innerWallMat = cfg.Biome == 1 ? matBrick : (cfg.Biome == 3 ? matRusty : matWall);
        Material lampMat = cfg.Number >= 11 ? matLampEmergency : matLampWarm;
        Color pointLightColor = cfg.Number >= 11 ? new Color(1f, 0.30f, 0.20f) : new Color(1f, 0.86f, 0.62f);

        // 2 Watchtowers with glowing floodlights!
        CreateWatchTower(env, "Tower_West", new Vector3(-28f, 0f, 18f), lampMat, pointLightColor, cfg.IsDark);
        CreateWatchTower(env, "Tower_East", new Vector3(28f,  0f, 18f), lampMat, pointLightColor, cfg.IsDark);

        // Real Main Battle Tank (with tracks, 10 road wheels, glacis armor, beveled turret, antenna & muzzle brake!)
        CreateBattleTank(env, "BattleTank_01", new Vector3(cfg.Number % 2 == 0 ? -12f : 12f, 0f, 4f), cfg.Number * 25f);

        // Real Military Houses / Buildings (pitched gable roofs, windows, doors, chimneys!)
        Material houseWall = (cfg.Biome == 1 || cfg.Number % 2 == 0) ? matBrick : matWall;
        CreateHouse(env, "House_West", new Vector3(-29f, 0f, -14f), 90f,  houseWall, cfg.IsDark);
        CreateHouse(env, "House_East", new Vector3( 29f, 0f, -10f), -90f, houseWall, cfg.IsDark);
        if (cfg.Number >= 4)
            CreateBunker(env, "Bunker_North", new Vector3(0f, 0f, 29f), 180f, lampMat, pointLightColor, cfg.IsDark);

        // 6 Photorealistic Concrete Road Barricades (Poly Haven CC0 FBX!)
        Vector3[] barricadePos = {
            new Vector3(-16f, 0f, -12f), new Vector3(16f, 0f, -12f),
            new Vector3(-8f,  0f, -2f),  new Vector3(8f,  0f, -2f),
            new Vector3(-18f, 0f, 12f),  new Vector3(18f, 0f, 12f)
        };
        for (int i = 0; i < barricadePos.Length; i++)
        {
            CreateBarricade(env, $"Barricade_{i + 1:00}", barricadePos[i], (i % 2 == 0 ? 8f : -8f));
        }

        // Photorealistic Wooden Military Crates (Poly Haven CC0 FBX!)
        Vector3[] cratePositions = {
            new Vector3(-6f, 0f, -16f), new Vector3(-4.2f, 0f, -16f), new Vector3(-5.1f, 1.4f, -16f),
            new Vector3(6f,  0f, -16f), new Vector3(7.8f,  0f, -16f),
            new Vector3(0f,  0f, -8f),  new Vector3(1.8f,  0f, -8f),
            new Vector3(-12f,0f, 8f),   new Vector3(12f,   0f, 10f),
            new Vector3(0f,  0f, 22f),  new Vector3(2f,    0f, 22f)
        };
        for (int i = 0; i < cratePositions.Length; i++)
        {
            CreatePolyHavenCrate(env, $"Crate_{i + 1:00}", cratePositions[i], i * 17f);
        }

        // Photorealistic Industrial Steel Barrels (Poly Haven CC0 FBX!)
        CreateBarrelCluster(env, "Barrels_01", new Vector3(-22f, 0f, -18f));
        CreateBarrelCluster(env, "Barrels_02", new Vector3( 22f, 0f, -15f));
        CreateBarrelCluster(env, "Barrels_03", new Vector3(-10f, 0f,  15f));
        CreateBarrelCluster(env, "Barrels_04", new Vector3( 11f, 0f,  16f));

        // Layout-specific walls & bunkers
        if (cfg.LayoutStyle == 0)
        {
            CreateWall(env, "CorridorWall_L", new Vector3(-22f, 2f, 0f), new Vector3(1.2f, 4f, 22f), innerWallMat);
            CreateWall(env, "CorridorWall_R", new Vector3(22f,  2f, 0f), new Vector3(1.2f, 4f, 22f), innerWallMat);
            CreateWall(env, "BunkerFront",    new Vector3(0f,   1.8f, 14f), new Vector3(14f, 3.6f, 1.4f), innerWallMat);
        }
        else if (cfg.LayoutStyle == 1)
        {
            CreateWall(env, "Ruin_A", new Vector3(-14f, 2f, -6f), new Vector3(16f, 4f, 1.4f), innerWallMat);
            CreateWall(env, "Ruin_B", new Vector3(14f,  2f,  4f), new Vector3(16f, 4f, 1.4f), innerWallMat);
            CreateWall(env, "Ruin_C", new Vector3(-10f, 2f, 16f), new Vector3(18f, 4f, 1.4f), innerWallMat);
            CreateWall(env, "Ruin_D", new Vector3(18f,  2f, 22f), new Vector3(12f, 4f, 1.4f), innerWallMat);
        }
        else if (cfg.LayoutStyle == 2)
        {
            CreateWall(env, "LaneWall_1", new Vector3(-10f, 2f, -4f), new Vector3(1.5f, 4f, 24f), matRusty);
            CreateWall(env, "LaneWall_2", new Vector3(10f,  2f,  6f), new Vector3(1.5f, 4f, 24f), matRusty);
            CreateWall(env, "CrossCover", new Vector3(0f,   1.4f, 4f), new Vector3(10f, 2.8f, 1.5f), matCrate);
        }
        else
        {
            CreateWall(env, "Citadel_W",  new Vector3(-16f, 2.5f, 8f),  new Vector3(1.5f, 5f, 24f), innerWallMat);
            CreateWall(env, "Citadel_E",  new Vector3(16f,  2.5f, 8f),  new Vector3(1.5f, 5f, 24f), innerWallMat);
            CreateWall(env, "Citadel_S1", new Vector3(-9f,  2.5f, -4f), new Vector3(12f,  5f, 1.5f), innerWallMat);
            CreateWall(env, "Citadel_S2", new Vector3(9f,   2.5f, -4f), new Vector3(12f,  5f, 1.5f), innerWallMat);
            CreateWall(env, "Citadel_N",  new Vector3(0f,   2.5f, 28f), new Vector3(24f,  5f, 1.5f), innerWallMat);
        }

        // Extra Battle Tank & Watchtower on harder levels (7-12)
        if (cfg.Number >= 7)
        {
            CreateBattleTank(env, "BattleTank_02", new Vector3(-20f, 0f, -2f), 115f);
            CreateWatchTower(env, "Tower_Center", new Vector3(0f, 0f, 34f), lampMat, pointLightColor, cfg.IsDark);
        }

        // Tactical light poles on dark/night/storm levels for dramatic atmosphere & visibility
        if (cfg.IsDark)
        {
            CreateTacticalLamp(env, "TacticalLamp_Spawn", new Vector3(0f, 0f, -24f), lampMat, pointLightColor);
            CreateTacticalLamp(env, "TacticalLamp_MidL",  new Vector3(-14f, 0f, 0f), lampMat, pointLightColor);
            CreateTacticalLamp(env, "TacticalLamp_MidR",  new Vector3(14f,  0f, 0f), lampMat, pointLightColor);
            CreateTacticalLamp(env, "TacticalLamp_North", new Vector3(0f,   0f, 20f), lampMat, pointLightColor);
        }
    }

    static void CreateBarricade(Transform parent, string name, Vector3 pos, float yaw)
    {
        GameObject root = new GameObject(name);
        root.transform.SetParent(parent, false);
        root.transform.position = pos;
        root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        root.isStatic = true;

        BoxCollider bc = root.AddComponent<BoxCollider>();
        bc.center = new Vector3(0f, 0.65f, 0f);
        bc.size = new Vector3(3.4f, 1.3f, 0.9f);

        if (fbxBarrier != null)
        {
            GameObject visual = UnityEngine.Object.Instantiate(fbxBarrier, root.transform);
            visual.name = "ConcreteBarrier_Mesh";
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localScale = new Vector3(1.5f, 1.4f, 1.4f);
            StripCollidersAndApplyMat(visual, matPhBarrier);
        }
        else
        {
            CreateVisualChild(root.transform, "BarrierBody", PrimitiveType.Cube, new Vector3(0f, 0.65f, 0f), new Vector3(3.4f, 1.3f, 0.85f), matWall);
        }
    }

    static void CreatePolyHavenCrate(Transform parent, string name, Vector3 pos, float yaw)
    {
        GameObject root = new GameObject(name);
        root.transform.SetParent(parent, false);
        root.transform.position = pos;
        root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        root.isStatic = true;

        BoxCollider bc = root.AddComponent<BoxCollider>();
        bc.center = new Vector3(0f, 0.72f, 0f);
        bc.size = new Vector3(1.45f, 1.45f, 1.45f);

        if (fbxCrate != null)
        {
            GameObject visual = UnityEngine.Object.Instantiate(fbxCrate, root.transform);
            visual.name = "WoodenCrate_Mesh";
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localScale = Vector3.one * 2.1f;
            StripCollidersAndApplyMat(visual, matPhCrate);
        }
        else
        {
            CreateVisualChild(root.transform, "CrateBody", PrimitiveType.Cube, new Vector3(0f, 0.72f, 0f), new Vector3(1.45f, 1.45f, 1.45f), matCrate);
        }
    }

    static void CreateBarrelCluster(Transform parent, string name, Vector3 pos)
    {
        GameObject root = new GameObject(name);
        root.transform.SetParent(parent, false);
        root.transform.position = pos;
        root.isStatic = true;

        Vector3[] offsets = { Vector3.zero, new Vector3(0.75f, 0f, 0.35f), new Vector3(-0.35f, 0f, 0.75f) };
        for (int i = 0; i < offsets.Length; i++)
        {
            GameObject b = new GameObject($"Barrel_{i}");
            b.transform.SetParent(root.transform, false);
            b.transform.localPosition = offsets[i];
            b.isStatic = true;
            CapsuleCollider cc = b.AddComponent<CapsuleCollider>();
            cc.center = new Vector3(0f, 0.52f, 0f);
            cc.radius = 0.32f;
            cc.height = 1.05f;

            if (fbxBarrel != null)
            {
                GameObject visual = UnityEngine.Object.Instantiate(fbxBarrel, b.transform);
                visual.transform.localPosition = Vector3.zero;
                visual.transform.localRotation = Quaternion.Euler(0f, i * 110f, 0f);
                visual.transform.localScale = Vector3.one * 1.15f;
                StripCollidersAndApplyMat(visual, matPhBarrel);
            }
            else
            {
                CreateVisualChild(b.transform, "BarrelBody", PrimitiveType.Cylinder, new Vector3(0f, 0.52f, 0f), new Vector3(0.62f, 0.52f, 0.62f), matRusty);
            }
        }
    }

    static void CreateHouse(Transform parent, string name, Vector3 basePos, float yaw, Material wallMat, bool isDark)
    {
        GameObject house = new GameObject(name);
        house.transform.SetParent(parent, false);
        house.transform.position = basePos;
        house.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        house.isStatic = true;

        // Solid collider for the building footprint
        BoxCollider bc = house.AddComponent<BoxCollider>();
        bc.center = new Vector3(0f, 2.6f, 0f);
        bc.size = new Vector3(7.4f, 5.2f, 9.4f);

        // Foundation plinth
        CreateVisualChild(house.transform, "Foundation", PrimitiveType.Cube, new Vector3(0f, 0.25f, 0f), new Vector3(7.6f, 0.5f, 9.6f), matWall);
        // Main walls
        CreateVisualChild(house.transform, "MainWalls",  PrimitiveType.Cube, new Vector3(0f, 2.55f, 0f), new Vector3(7.2f, 4.2f, 9.2f), wallMat);

        // Real pitched gable roof using our custom triangular prism mesh!
        GameObject roof = new GameObject("GableRoof");
        roof.transform.SetParent(house.transform, false);
        roof.transform.localPosition = new Vector3(0f, 4.65f, 0f);
        roof.transform.localScale = new Vector3(7.6f, 2.4f, 9.6f);
        roof.isStatic = true;
        roof.AddComponent<MeshFilter>().sharedMesh = gableRoofMesh;
        roof.AddComponent<MeshRenderer>().sharedMaterial = matRoof;

        // Brick chimney
        CreateVisualChild(house.transform, "Chimney", PrimitiveType.Cube, new Vector3(2.0f, 6.2f, 2.2f), new Vector3(0.85f, 2.4f, 0.85f), matBrick);

        // Front wooden door with frame & steps
        CreateVisualChild(house.transform, "DoorFrame", PrimitiveType.Cube, new Vector3(0f, 1.50f, 4.62f), new Vector3(1.65f, 2.45f, 0.14f), matGun);
        CreateVisualChild(house.transform, "DoorWood",  PrimitiveType.Cube, new Vector3(0f, 1.48f, 4.66f), new Vector3(1.40f, 2.30f, 0.10f), matGunWood);
        CreateVisualChild(house.transform, "DoorStep",  PrimitiveType.Cube, new Vector3(0f, 0.16f, 5.05f), new Vector3(2.00f, 0.32f, 0.90f), matWall);

        // Windows on front & sides (warm glow in dark levels, dark reflective glass in day!)
        Material winMat = isDark ? matWindowLit : matWindowDark;
        Vector3[] frontWin = { new Vector3(-2.2f, 2.6f, 4.62f), new Vector3(2.2f, 2.6f, 4.62f) };
        foreach (var wp in frontWin)
        {
            CreateVisualChild(house.transform, "WinFrame", PrimitiveType.Cube, wp, new Vector3(1.35f, 1.35f, 0.14f), matGun);
            CreateVisualChild(house.transform, "WinGlass", PrimitiveType.Cube, wp + new Vector3(0, 0, 0.04f), new Vector3(1.12f, 1.12f, 0.10f), winMat);
            CreateVisualChild(house.transform, "WinSill",  PrimitiveType.Cube, wp + new Vector3(0, -0.72f, 0.10f), new Vector3(1.50f, 0.14f, 0.28f), matWall);
        }
        Vector3[] sideWin = {
            new Vector3( 3.62f, 2.6f, -2.0f), new Vector3( 3.62f, 2.6f, 2.0f),
            new Vector3(-3.62f, 2.6f, -2.0f), new Vector3(-3.62f, 2.6f, 2.0f)
        };
        foreach (var wp in sideWin)
        {
            float sx = Mathf.Sign(wp.x);
            CreateVisualChild(house.transform, "SideWinFrame", PrimitiveType.Cube, wp, new Vector3(0.14f, 1.35f, 1.45f), matGun);
            CreateVisualChild(house.transform, "SideWinGlass", PrimitiveType.Cube, wp + new Vector3(sx * 0.04f, 0, 0), new Vector3(0.10f, 1.12f, 1.22f), winMat);
        }

        // Sandbag fortification row in front of house
        for (int s = -2; s <= 2; s++)
        {
            if (s == 0) continue;
            CreateVisualChild(house.transform, $"Sandbag_{s}", PrimitiveType.Capsule, new Vector3(s * 0.95f, 0.35f, 5.45f), new Vector3(0.48f, 0.45f, 0.48f), matSandbag, Quaternion.Euler(0, 0, 90));
        }
    }

    static void CreateBunker(Transform parent, string name, Vector3 basePos, float yaw, Material lampMat, Color lightColor, bool isDark)
    {
        GameObject bunker = new GameObject(name);
        bunker.transform.SetParent(parent, false);
        bunker.transform.position = basePos;
        bunker.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        bunker.isStatic = true;

        BoxCollider bc = bunker.AddComponent<BoxCollider>();
        bc.center = new Vector3(0f, 1.9f, 0f);
        bc.size = new Vector3(9.2f, 3.8f, 6.2f);

        // Reinforced concrete walls & sloped roof overhang
        CreateVisualChild(bunker.transform, "BunkerBase",     PrimitiveType.Cube, new Vector3(0f, 1.1f, 0f),    new Vector3(9.0f, 2.2f, 6.0f), matWall);
        CreateVisualChild(bunker.transform, "BunkerUpper",    PrimitiveType.Cube, new Vector3(0f, 2.8f, -0.4f), new Vector3(8.6f, 1.2f, 5.2f), matWall);
        CreateVisualChild(bunker.transform, "BunkerRoofSlab", PrimitiveType.Cube, new Vector3(0f, 3.65f, 0f),   new Vector3(9.8f, 0.55f, 6.8f), matWall);
        // Dark firing embrasure slit
        CreateVisualChild(bunker.transform, "FiringSlit",     PrimitiveType.Cube, new Vector3(0f, 2.25f, 2.95f),new Vector3(5.6f, 0.48f, 0.35f), matWindowDark);
        // Steel blast pillars flanking slit
        CreateVisualChild(bunker.transform, "PillarL",        PrimitiveType.Cube, new Vector3(-3.3f, 2.25f, 2.95f), new Vector3(1.1f, 1.6f, 0.5f), matRusty);
        CreateVisualChild(bunker.transform, "PillarR",        PrimitiveType.Cube, new Vector3( 3.3f, 2.25f, 2.95f), new Vector3(1.1f, 1.6f, 0.5f), matRusty);
        // Bunker beacon lamp
        CreateVisualChild(bunker.transform, "BunkerLamp",     PrimitiveType.Cube, new Vector3(0f, 3.25f, 3.05f), new Vector3(1.2f, 0.22f, 0.22f), lampMat);

        if (isDark)
        {
            GameObject ptObj = new GameObject("BunkerLight");
            ptObj.transform.SetParent(bunker.transform, false);
            ptObj.transform.localPosition = new Vector3(0f, 3.1f, 3.6f);
            Light pt = ptObj.AddComponent<Light>();
            pt.type = LightType.Point;
            pt.color = lightColor;
            pt.intensity = 20f;
            pt.range = 22f;
        }
    }

    static void CreateTacticalLamp(Transform parent, string name, Vector3 basePos, Material lampMat, Color lightColor)
    {
        GameObject lamp = new GameObject(name);
        lamp.transform.SetParent(parent, false);
        lamp.transform.position = basePos;

        CreateBox(lamp.transform, "Pole", basePos + new Vector3(0f, 2.4f, 0f), new Vector3(0.22f, 4.8f, 0.22f), matGun);
        GameObject bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bulb.name = "LampBulb";
        UnityEngine.Object.DestroyImmediate(bulb.GetComponent<Collider>());
        bulb.transform.SetParent(lamp.transform, false);
        bulb.transform.position = basePos + new Vector3(0f, 4.9f, 0f);
        bulb.transform.localScale = new Vector3(0.45f, 0.35f, 0.45f);
        bulb.GetComponent<Renderer>().sharedMaterial = lampMat;

        GameObject ptObj = new GameObject("PointLight");
        ptObj.transform.SetParent(lamp.transform, false);
        ptObj.transform.position = basePos + new Vector3(0f, 4.5f, 0f);
        Light pt = ptObj.AddComponent<Light>();
        pt.type = LightType.Point;
        pt.color = lightColor;
        pt.intensity = 18f;
        pt.range = 24f;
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

    static void CreateWatchTower(Transform parent, string name, Vector3 basePos, Material lampMat, Color lightColor, bool addPointLight)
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
        CreateBox(tower.transform, "Parapet_S", basePos + new Vector3(0f, 6.7f, -2.0f), new Vector3(4.2f, 0.9f, 0.2f), matRusty);
        CreateBox(tower.transform, "Roof", basePos + new Vector3(0f, 8.6f, 0f), new Vector3(4.6f, 0.32f, 4.6f), matMetal);

        // Glowing beacon under roof
        GameObject beacon = GameObject.CreatePrimitive(PrimitiveType.Cube);
        beacon.name = "TowerBeacon";
        UnityEngine.Object.DestroyImmediate(beacon.GetComponent<Collider>());
        beacon.transform.SetParent(tower.transform, false);
        beacon.transform.position = basePos + new Vector3(0f, 8.2f, -1.5f);
        beacon.transform.localScale = new Vector3(0.8f, 0.25f, 0.25f);
        beacon.GetComponent<Renderer>().sharedMaterial = lampMat;

        if (addPointLight)
        {
            GameObject ptObj = new GameObject("TowerLight");
            ptObj.transform.SetParent(tower.transform, false);
            ptObj.transform.position = basePos + new Vector3(0f, 7.8f, -1.8f);
            Light pt = ptObj.AddComponent<Light>();
            pt.type = LightType.Point;
            pt.color = lightColor;
            pt.intensity = 22f;
            pt.range = 28f;
        }
    }

    static void CreateBattleTank(Transform parent, string name, Vector3 basePos, float yaw)
    {
        GameObject tank = new GameObject(name);
        tank.transform.SetParent(parent, false);
        tank.transform.position = basePos;
        tank.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        tank.isStatic = true;

        // Clean collision box for NavMesh & Player
        BoxCollider bc = tank.AddComponent<BoxCollider>();
        bc.center = new Vector3(0f, 1.35f, 0f);
        bc.size = new Vector3(3.8f, 2.7f, 6.2f);

        // Lower & Upper Hull + Sloped Front Glacis Armor
        CreateVisualChild(tank.transform, "LowerHull",    PrimitiveType.Cube, new Vector3(0f, 0.78f,  0.00f), new Vector3(2.75f, 0.78f, 5.40f), matVehicle);
        CreateVisualChild(tank.transform, "UpperHull",    PrimitiveType.Cube, new Vector3(0f, 1.28f, -0.25f), new Vector3(3.35f, 0.42f, 4.70f), matVehicle);
        CreateVisualChild(tank.transform, "FrontGlacis",  PrimitiveType.Cube, new Vector3(0f, 1.08f,  2.42f), new Vector3(3.30f, 0.35f, 1.25f), matVehicle, Quaternion.Euler(28f, 0f, 0f));
        CreateVisualChild(tank.transform, "EngineLouvers",PrimitiveType.Cube, new Vector3(0f, 1.52f, -1.85f), new Vector3(2.20f, 0.10f, 1.40f), matGun);

        // Armored Side Skirts covering tracks
        CreateVisualChild(tank.transform, "Skirt_L", PrimitiveType.Cube, new Vector3(-1.72f, 0.92f, 0f), new Vector3(0.18f, 0.65f, 5.75f), matVehicle);
        CreateVisualChild(tank.transform, "Skirt_R", PrimitiveType.Cube, new Vector3( 1.72f, 0.92f, 0f), new Vector3(0.18f, 0.65f, 5.75f), matVehicle);

        // Left & Right Caterpillar Tracks + 5 Road Wheels per side!
        CreateVisualChild(tank.transform, "TrackBelt_L", PrimitiveType.Cube, new Vector3(-1.42f, 0.46f, 0f), new Vector3(0.56f, 0.76f, 5.60f), matTire);
        CreateVisualChild(tank.transform, "TrackBelt_R", PrimitiveType.Cube, new Vector3( 1.42f, 0.46f, 0f), new Vector3(0.56f, 0.76f, 5.60f), matTire);
        for (int w = 0; w < 5; w++)
        {
            float z = -2.0f + w * 1.0f;
            CreateVisualChild(tank.transform, $"WheelL_{w}", PrimitiveType.Cylinder, new Vector3(-1.55f, 0.42f, z), new Vector3(0.74f, 0.18f, 0.74f), matGun, Quaternion.Euler(0, 0, 90));
            CreateVisualChild(tank.transform, $"WheelR_{w}", PrimitiveType.Cylinder, new Vector3( 1.55f, 0.42f, z), new Vector3(0.74f, 0.18f, 0.74f), matGun, Quaternion.Euler(0, 0, 90));
        }

        // Rear External Fuel Drums
        CreateVisualChild(tank.transform, "FuelDrum_L", PrimitiveType.Cylinder, new Vector3(-0.90f, 1.25f, -2.92f), new Vector3(0.52f, 0.48f, 0.52f), matRusty, Quaternion.Euler(0, 0, 90));
        CreateVisualChild(tank.transform, "FuelDrum_R", PrimitiveType.Cylinder, new Vector3( 0.90f, 1.25f, -2.92f), new Vector3(0.52f, 0.48f, 0.52f), matRusty, Quaternion.Euler(0, 0, 90));

        // Glowing Front Headlights
        CreateVisualChild(tank.transform, "Headlight_L", PrimitiveType.Cube, new Vector3(-1.25f, 1.36f, 2.35f), new Vector3(0.32f, 0.22f, 0.14f), matLampWarm);
        CreateVisualChild(tank.transform, "Headlight_R", PrimitiveType.Cube, new Vector3( 1.25f, 1.36f, 2.35f), new Vector3(0.32f, 0.22f, 0.14f), matLampWarm);

        // Armored Beveled Turret (slightly turned for realism!)
        GameObject turret = new GameObject("TurretAssembly");
        turret.transform.SetParent(tank.transform, false);
        turret.transform.localPosition = new Vector3(0f, 1.52f, 0.10f);
        turret.transform.localRotation = Quaternion.Euler(0f, 12f, 0f);

        CreateVisualChild(turret.transform, "TurretRing",    PrimitiveType.Cylinder, new Vector3(0f, 0.12f,  0.00f), new Vector3(2.15f, 0.14f, 2.15f), matGun);
        CreateVisualChild(turret.transform, "TurretCore",    PrimitiveType.Cube,     new Vector3(0f, 0.52f, -0.15f), new Vector3(2.25f, 0.72f, 2.55f), matVehicle);
        CreateVisualChild(turret.transform, "TurretCheek_L", PrimitiveType.Cube,     new Vector3(-0.75f,0.50f, 1.05f),new Vector3(0.85f, 0.65f, 0.95f), matVehicle, Quaternion.Euler(0, 22, 0));
        CreateVisualChild(turret.transform, "TurretCheek_R", PrimitiveType.Cube,     new Vector3( 0.75f,0.50f, 1.05f),new Vector3(0.85f, 0.65f, 0.95f), matVehicle, Quaternion.Euler(0, -22, 0));
        CreateVisualChild(turret.transform, "GunMantlet",    PrimitiveType.Cube,     new Vector3(0f, 0.50f,  1.35f), new Vector3(0.90f, 0.48f, 0.55f), matGun);
        CreateVisualChild(turret.transform, "Cupola",        PrimitiveType.Cylinder, new Vector3(-0.48f,0.98f,-0.45f),new Vector3(0.75f, 0.18f, 0.75f), matVehicle);
        CreateVisualChild(turret.transform, "RadioAntenna",  PrimitiveType.Cylinder, new Vector3( 0.85f,1.85f,-1.15f),new Vector3(0.03f, 1.25f, 0.03f), matGun);

        // Long Main Cannon + Bore Evacuator + Muzzle Brake!
        CreateVisualChild(turret.transform, "MainCannon",    PrimitiveType.Cylinder, new Vector3(0f, 0.52f,  3.25f), new Vector3(0.22f, 2.10f, 0.22f), matGun, Quaternion.Euler(90, 0, 0));
        CreateVisualChild(turret.transform, "BoreEvacuator", PrimitiveType.Cylinder, new Vector3(0f, 0.52f,  3.10f), new Vector3(0.32f, 0.42f, 0.32f), matVehicle, Quaternion.Euler(90, 0, 0));
        CreateVisualChild(turret.transform, "MuzzleBrake",   PrimitiveType.Cube,     new Vector3(0f, 0.52f,  5.35f), new Vector3(0.36f, 0.28f, 0.42f), matGun);
        CreateVisualChild(turret.transform, "CoaxialMG",     PrimitiveType.Cylinder, new Vector3(0.35f,0.52f, 1.85f), new Vector3(0.06f, 0.45f, 0.06f), matGun, Quaternion.Euler(90, 0, 0));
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
        cam.farClipPlane = 220f;
        cam.fieldOfView = 68f;
        camObj.AddComponent<AudioListener>();

        // Enable URP Post-Processing on Main Camera!
        var urpCam = camObj.AddComponent<UniversalAdditionalCameraData>();
        urpCam.renderPostProcessing = true;
        urpCam.antialiasing = AntialiasingMode.FastApproximateAntialiasing;

        // Detailed Tactical FPS Rifle
        GameObject gunObj = new GameObject("Gun");
        gunObj.transform.SetParent(pivot.transform, false);
        gunObj.transform.localPosition = new Vector3(0.30f, -0.26f, 0.52f);

        CreateVisualChild(gunObj.transform, "RifleBody",   PrimitiveType.Cube,     new Vector3(0f,  0.00f,  0.00f), new Vector3(0.085f, 0.11f, 0.52f), matGun);
        CreateVisualChild(gunObj.transform, "Handguard",   PrimitiveType.Cube,     new Vector3(0f, -0.01f,  0.22f), new Vector3(0.095f, 0.09f, 0.24f), matGunWood);
        CreateVisualChild(gunObj.transform, "Magazine",    PrimitiveType.Cube,     new Vector3(0f, -0.11f,  0.04f), new Vector3(0.055f, 0.16f, 0.10f), matGun, Quaternion.Euler(12f, 0f, 0f));
        CreateVisualChild(gunObj.transform, "RifleBarrel", PrimitiveType.Cylinder, new Vector3(0f,  0.02f,  0.42f), new Vector3(0.032f, 0.24f, 0.032f), matMetal, Quaternion.Euler(90f, 0f, 0f));
        CreateVisualChild(gunObj.transform, "HoloFrameL",  PrimitiveType.Cube,     new Vector3(-0.032f, 0.085f, -0.02f), new Vector3(0.012f, 0.055f, 0.08f), matGun);
        CreateVisualChild(gunObj.transform, "HoloFrameR",  PrimitiveType.Cube,     new Vector3( 0.032f, 0.085f, -0.02f), new Vector3(0.012f, 0.055f, 0.08f), matGun);
        CreateVisualChild(gunObj.transform, "HoloTop",     PrimitiveType.Cube,     new Vector3( 0.000f, 0.112f, -0.02f), new Vector3(0.076f, 0.012f, 0.08f), matGun);
        CreateVisualChild(gunObj.transform, "HoloDot",     PrimitiveType.Sphere,   new Vector3( 0.000f, 0.084f, -0.02f), new Vector3(0.012f, 0.012f, 0.012f), matHoloRed);

        GameObject muzzle = new GameObject("MuzzlePoint");
        muzzle.transform.SetParent(gunObj.transform, false);
        muzzle.transform.localPosition = new Vector3(0f, 0.02f, 0.68f);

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

            Transform[] pts = new Transform[3];
            Vector3[] offsets = { Vector3.zero, new Vector3(5.5f, 0f, -4.5f), new Vector3(-5.5f, 0f, 4.5f) };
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

        Vector3[] medSlots = { new Vector3(-12f, 0.6f, -22f), new Vector3(14f, 0.6f, -8f), new Vector3(-18f, 0.6f, 16f) };
        for (int i = 0; i < Mathf.Min(cfg.MedkitCount, medSlots.Length); i++)
        {
            GameObject m = (GameObject)PrefabUtility.InstantiatePrefab(medPrefab);
            m.name = $"Medkit_{i + 1:00}";
            m.transform.position = medSlots[i];
        }

        Vector3[] ammoSlots = { new Vector3(10f, 0.6f, -22f), new Vector3(-14f, 0.6f, 2f), new Vector3(16f, 0.6f, 16f) };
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

        TMP_Text healthText = CreateTMPText(canvasObj.transform, "HealthText", "VIDA: 100/100", 30, FontStyles.Bold, new Color(0.35f, 0.95f, 0.45f),
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(360, 50), new Vector2(210, -45), TextAlignmentOptions.Left);

        TMP_Text levelInfo = CreateTMPText(canvasObj.transform, "LevelInfoText", cfg.Title, 22, FontStyles.Bold, new Color(0.96f, 0.86f, 0.44f),
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(720, 38), new Vector2(0, -28), TextAlignmentOptions.Center);

        TMP_Text objText = CreateTMPText(canvasObj.transform, "ObjectiveText", $"OBJETIVO: 0/{TotalEnemies(cfg)}", 28, FontStyles.Bold, Color.white,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(420, 44), new Vector2(0, -68), TextAlignmentOptions.Center);

        TMP_Text ammoText = CreateTMPText(canvasObj.transform, "AmmoText", $"MUNICIÓN: 12/{cfg.ReserveAmmo}", 30, FontStyles.Bold, new Color(0.95f, 0.85f, 0.35f),
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(420, 50), new Vector2(-230, 45), TextAlignmentOptions.Right);

        TMP_Text crosshair = CreateTMPText(canvasObj.transform, "Crosshair", "+", 42, FontStyles.Bold, Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(60, 60), Vector2.zero, TextAlignmentOptions.Center);
        crosshair.raycastTarget = false;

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
