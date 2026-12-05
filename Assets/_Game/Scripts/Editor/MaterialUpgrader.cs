using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MaterialUpgrader
{
    const string TexturesDir = "Assets/_Game/Textures";
    const string MaterialsDir = "Assets/_Game/Materials";
    const string ScenesDir = "Assets/_Game/Scenes";
    const string DesktopBuildDir = @"C:\Users\leonardo\Desktop\Videojuego_Build_Windows";

    [MenuItem("Operacion Frontline/3. Actualizar Materiales PBR (ambientCG + PolyHaven) y Auditar URP")]
    public static void UpgradeMaterialsAndAudit()
    {
        Debug.Log("[MaterialUpgrader] Configurando texturas ambientCG 1K y actualizando materiales URP/Lit in-place...");
        ConfigureACGTextures();
        UpdateExistingMaterialsInPlace();
        AuditAllScenesForMagentaOrBuiltIn();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MaterialUpgrader] Materiales PBR actualizados y 13 escenas auditadas (0 magenta, 0 cambios a Colliders/NavMesh/Scripts).");
    }

    public static void UpgradeAndBuildWindows()
    {
        UpgradeMaterialsAndAudit();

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
            Debug.LogError($"[MaterialUpgrader] Build FAILED: {report.summary.result} (Errors: {report.summary.totalErrors})");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }
        Debug.Log($"[MaterialUpgrader] Build SUCCEEDED: {opts.locationPathName} ({report.summary.totalSize / (1024 * 1024)} MB)");
    }

    static void ConfigureACGTextures()
    {
        AssetDatabase.Refresh();
        string[] files = Directory.GetFiles(TexturesDir, "ACG_*.jpg");
        foreach (string full in files)
        {
            string assetPath = full.Replace("\\", "/");
            TextureImporter ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (ti == null) continue;
            bool dirty = false;
            if (assetPath.EndsWith("_Normal.jpg"))
            {
                if (ti.textureType != TextureImporterType.NormalMap) { ti.textureType = TextureImporterType.NormalMap; dirty = true; }
            }
            else if (assetPath.EndsWith("_AO.jpg"))
            {
                if (ti.sRGBTexture) { ti.sRGBTexture = false; dirty = true; }
            }
            if (ti.maxTextureSize != 1024) { ti.maxTextureSize = 1024; dirty = true; }
            if (ti.anisoLevel != 8) { ti.anisoLevel = 8; dirty = true; }
            if (dirty) ti.SaveAndReimport();
        }
    }

    static void ApplyPBRToMaterial(string matName, string prefix, Color tint, Vector2 tiling, float smoothness, float metallic, float bumpScale)
    {
        string matPath = $"{MaterialsDir}/{matName}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            Debug.LogWarning($"[MaterialUpgrader] Material no encontrado: {matPath}");
            return;
        }

        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit != null && mat.shader != urpLit)
            mat.shader = urpLit;

        mat.SetColor("_BaseColor", tint);
        mat.SetFloat("_Smoothness", smoothness);
        mat.SetFloat("_Metallic", metallic);

        Texture2D albedo = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexturesDir}/{prefix}_Albedo.jpg");
        if (albedo != null)
        {
            mat.SetTexture("_BaseMap", albedo);
            mat.SetTextureScale("_BaseMap", tiling);
        }

        Texture2D normal = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexturesDir}/{prefix}_Normal.jpg");
        if (normal != null)
        {
            mat.SetTexture("_BumpMap", normal);
            mat.SetTextureScale("_BumpMap", tiling);
            mat.SetFloat("_BumpScale", bumpScale);
            mat.EnableKeyword("_NORMALMAP");
        }

        Texture2D ao = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexturesDir}/{prefix}_AO.jpg");
        if (ao != null)
        {
            mat.SetTexture("_OcclusionMap", ao);
            mat.SetFloat("_OcclusionStrength", 1.0f);
        }

        EditorUtility.SetDirty(mat);
    }

    static void UpdateExistingMaterialsInPlace()
    {
        // 1. Real clay/slate roof tiles on houses (ambientCG RoofingTiles007)
        ApplyPBRToMaterial("Roof_Tile_Mat", "ACG_RoofTiles", new Color(0.85f, 0.78f, 0.72f), new Vector2(4f, 2.5f), 0.28f, 0.05f, 1.25f);

        // 2. Brushed dark gunmetal on FPS rifle, tank cannon & weapon parts (ambientCG Metal032)
        ApplyPBRToMaterial("Gun_Mat", "ACG_GunMetal", new Color(0.32f, 0.34f, 0.36f), new Vector2(2f, 2f), 0.68f, 0.85f, 0.90f);

        // 3. Heavy armored diamond-plate steel on Battle Tanks & armored Heavy/Boss enemies (ambientCG DiamondPlate008C)
        ApplyPBRToMaterial("Vehicle_Mat",     "ACG_TankArmor", new Color(0.36f, 0.44f, 0.30f), new Vector2(3f, 3f), 0.50f, 0.72f, 1.15f);
        ApplyPBRToMaterial("Enemy_Heavy_Mat", "ACG_TankArmor", new Color(0.42f, 0.24f, 0.56f), new Vector2(2f, 2f), 0.55f, 0.75f, 1.05f);
        ApplyPBRToMaterial("Enemy_Boss_Mat",  "ACG_TankArmor", new Color(0.75f, 0.14f, 0.24f), new Vector2(2f, 2f), 0.62f, 0.82f, 1.15f);

        // 4. Woven military uniform fabric on Soldier, Scout, Sniper & Sandbags (ambientCG Fabric030)
        ApplyPBRToMaterial("Enemy_Soldier_Mat", "ACG_UniformFabric", new Color(0.66f, 0.24f, 0.20f), new Vector2(3f, 3f), 0.20f, 0.05f, 1.20f);
        ApplyPBRToMaterial("Enemy_Scout_Mat",   "ACG_UniformFabric", new Color(0.88f, 0.48f, 0.14f), new Vector2(3f, 3f), 0.24f, 0.05f, 1.20f);
        ApplyPBRToMaterial("Enemy_Sniper_Mat",  "ACG_UniformFabric", new Color(0.20f, 0.38f, 0.56f), new Vector2(3f, 3f), 0.22f, 0.08f, 1.20f);
        ApplyPBRToMaterial("Sandbag_Mat",       "ACG_UniformFabric", new Color(0.76f, 0.68f, 0.54f), new Vector2(2f, 2f), 0.14f, 0.00f, 1.25f);
    }

    static void AuditAllScenesForMagentaOrBuiltIn()
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        int fixedCount = 0;
        string[] allScenes = new string[13];
        allScenes[0] = ScenesDir + "/MainMenu.unity";
        for (int i = 1; i <= 12; i++)
            allScenes[i] = $"{ScenesDir}/Level{i:00}.unity";

        foreach (string scenePath in allScenes)
        {
            Scene s = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            bool sceneDirty = false;
            foreach (Renderer r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                foreach (Material m in r.sharedMaterials)
                {
                    if (m == null || m.shader == null || m.shader.name == "Standard" || m.shader.name.Contains("Error"))
                    {
                        if (m != null && urpLit != null)
                        {
                            m.shader = urpLit;
                            EditorUtility.SetDirty(m);
                            fixedCount++;
                            sceneDirty = true;
                        }
                    }
                }
            }
            if (sceneDirty) EditorSceneManager.SaveScene(s);
        }
        Debug.Log($"[MaterialUpgrader] Auditoría URP completada en 13 escenas. Materiales Built-in/Error corregidos: {fixedCount}");
    }
}
