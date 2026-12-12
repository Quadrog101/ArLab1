using System.IO;
using Qualium_Systems.WebXRPlugin.AR_Renderer.Scripts.Controllers;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class FaceTrackingBuild
{
    private const string Plugin = "Assets/Qualium-Systems/WebXRPlugin";
    private const string SampleScene = Plugin + "/AR-Renderer/ExampleScenes/FaceTrackingExample.unity";
    private const string TemplateFolder = "Assets/WebGLTemplates/AR-Renderer";
    private const string MaskScenesFolder = "Assets/Lab1";

    public static void BuildSample()
    {
        ConfigureWebGL();
        Build(SampleScene, "face-tracking");
    }

    public static void BuildMasks()
    {
        ConfigureWebGL();
        if (!AssetDatabase.IsValidFolder(MaskScenesFolder))
            AssetDatabase.CreateFolder("Assets", "Lab1");

        // Eye positions within the PNG, measured as fractions of its size.
        Build(CreateMaskScene("gas-mask", 0.267f, 0.538f), "gas-mask");
    }

    private static string CreateMaskScene(string name, float eyeSpacing, float eyeHeight)
    {
        string path = $"{MaskScenesFolder}/{name}.unity";
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null)
            return path;

        Sprite sprite = ImportSprite(name, eyeHeight);
        var scene = EditorSceneManager.OpenScene(SampleScene);
        var controller = new SerializedObject(Object.FindFirstObjectByType<FaceTrackController>());
        var faceMesh = (Component)controller.FindProperty("faceMesh").objectReferenceValue;
        var trackingRoot = (Transform)controller.FindProperty("scene").objectReferenceValue;
        controller.FindProperty("hideFacemesh").boolValue = true;
        controller.FindProperty("alwaysDisplayFacemesh").boolValue = false;
        controller.ApplyModifiedPropertiesWithoutUndo();

        // Use the canonical eye vertices used by Qualium's FaceMesh component.
        Vector3[] vertices = faceMesh.GetComponent<MeshFilter>().sharedMesh.vertices;
        Vector3 leftEye = (vertices[263] + vertices[362]) * 0.5f;
        Vector3 rightEye = (vertices[33] + vertices[133]) * 0.5f;
        var effect = new GameObject(name, typeof(SpriteRenderer));
        effect.layer = faceMesh.gameObject.layer;
        effect.GetComponent<SpriteRenderer>().sprite = sprite;
        effect.transform.SetParent(faceMesh.transform, false);
        effect.transform.localPosition = (leftEye + rightEye) * 0.5f;
        effect.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        float width = Mathf.Abs(leftEye.x - rightEye.x) / eyeSpacing;
        effect.transform.localScale = Vector3.one * (width / sprite.bounds.size.x);

        trackingRoot.gameObject.SetActive(false);
        if (!EditorSceneManager.SaveScene(scene, path))
            throw new BuildFailedException($"Could not save mask scene: {path}");

        return path;
    }

    private static Sprite ImportSprite(string name, float eyeHeight)
    {
        string path = $"Assets/MaskImages/{name}.png";
        if (!(AssetImporter.GetAtPath(path) is TextureImporter importer))
            throw new BuildFailedException($"Mask image not found: {path}");

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        settings.spritePivot = new Vector2(0.5f, eyeHeight);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void ConfigureWebGL()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            throw new BuildFailedException("Web Build Support is required for this Unity editor.");

        if (!AssetDatabase.IsValidFolder(TemplateFolder))
        {
            if (!AssetDatabase.IsValidFolder("Assets/WebGLTemplates"))
                AssetDatabase.CreateFolder("Assets", "WebGLTemplates");

            string error = AssetDatabase.MoveAsset(Plugin + "/WebGLTemplates/AR-Renderer", TemplateFolder);
            if (!string.IsNullOrEmpty(error))
                throw new BuildFailedException(error);
        }

        PlayerSettings.WebGL.template = "PROJECT:AR-Renderer";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
    }

    private static void Build(string scenePath, string name)
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null)
            throw new BuildFailedException($"Scene not found: {scenePath}");

        string destination = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds", name));
        Directory.CreateDirectory(destination);
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { scenePath },
            target = BuildTarget.WebGL,
            locationPathName = destination,
            options = BuildOptions.StrictMode
        });

        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException($"WebGL build {name}: {report.summary.result}");
    }
}
