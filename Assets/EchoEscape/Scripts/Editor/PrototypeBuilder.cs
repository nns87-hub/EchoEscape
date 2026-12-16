using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class PrototypeBuilder
{
    const string Root = "Assets/EchoEscape";
    const string Art = Root + "/Art";
    const string ScenePath = Root + "/Scenes/Main.unity";

    static PrototypeBuilder()
    {
        EditorApplication.update += TryGenerateFromFlag;
        EditorApplication.update += TryBuildFromFlag;
        EditorApplication.update += EnsureBuildSettings;
    }

    [MenuItem("Echo Escape/Generate Prototype")]
    public static void Generate()
    {
        try
        {
            Directory.CreateDirectory(Art);
            Directory.CreateDirectory(Root + "/Scenes");
            AssetDatabase.Refresh();

            MazeLayout.ValidateAll();
            PrototypeSprites sprites = CreateArt();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EchoEscapeFactory.Build(sprites);

            EditorSceneManager.SaveScene(scene, ScenePath);
            ApplyBuildSettings();
            Debug.Log("Echo Escape prototype generated at " + ScenePath + " with " + MazeLayout.LevelCount + " levels.");
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    static void TryGenerateFromFlag()
    {
        if (EditorApplication.isCompiling || EditorApplication.isPlaying)
            return;

        string flag = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "EchoEscape.generate");
        if (!File.Exists(flag))
        {
            EditorApplication.update -= TryGenerateFromFlag;
            return;
        }

        EditorApplication.update -= TryGenerateFromFlag;
        File.Delete(flag);
        Debug.Log("Echo Escape generator starting.");
        Generate();
    }

    [MenuItem("Echo Escape/Build macOS")]
    public static void BuildMac()
    {
        try
        {
            if (EditorApplication.isPlaying)
                throw new System.InvalidOperationException("Exit Play mode before building.");

            SetUniversalArchitecture();
            string directory = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Builds/macOS");
            Directory.CreateDirectory(directory);
            string location = Path.Combine(directory, "EchoEscape.app");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = location,
                target = BuildTarget.StandaloneOSX,
                targetGroup = BuildTargetGroup.Standalone
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.InvalidOperationException("macOS build result: " + report.summary.result);

            Debug.Log("Echo Escape macOS build succeeded at " + location);
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    [MenuItem("Echo Escape/Build Web")]
    public static void BuildWeb()
    {
        try
        {
            if (EditorApplication.isPlaying)
                throw new System.InvalidOperationException("Exit Play mode before building.");

            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = true;
            string directory = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Builds/WebGL");
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);
            Directory.CreateDirectory(directory);
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = directory,
                target = BuildTarget.WebGL,
                targetGroup = BuildTargetGroup.WebGL
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.InvalidOperationException("Web build result: " + report.summary.result);

            Debug.Log("Echo Escape Web build succeeded at " + directory);
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    static void TryBuildFromFlag()
    {
        if (EditorApplication.isCompiling || EditorApplication.isPlaying || EditorApplication.isUpdating)
            return;

        string generateFlag = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "EchoEscape.generate");
        string flag = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "EchoEscape.build");
        if (File.Exists(generateFlag))
            return;
        if (!File.Exists(flag))
        {
            EditorApplication.update -= TryBuildFromFlag;
            return;
        }

        EditorApplication.update -= TryBuildFromFlag;
        File.Delete(flag);
        Debug.Log("Echo Escape macOS build starting.");
        BuildMac();
    }

    static void SetUniversalArchitecture()
    {
        foreach (Assembly assembly in System.AppDomain.CurrentDomain.GetAssemblies())
        {
            System.Type settings = assembly.GetType("UnityEditor.OSXStandalone.UserBuildSettings");
            if (settings == null)
                continue;

            PropertyInfo property = settings.GetProperty("architecture");
            if (property == null)
                continue;

            object value = System.Enum.Parse(property.PropertyType, "x64ARM64");
            property.SetValue(null, value);
            Debug.Log("macOS architecture set to " + value);
            return;
        }
    }

    static void EnsureBuildSettings()
    {
        if (EditorApplication.isCompiling || !File.Exists(ScenePath))
            return;

        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        if (scenes.Length == 1 && scenes[0].enabled && scenes[0].path == ScenePath)
        {
            EditorApplication.update -= EnsureBuildSettings;
            return;
        }

        ApplyBuildSettings();
        Debug.Log("Echo Escape build scene set to Main.");
    }

    static void ApplyBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };
        AssetDatabase.SaveAssets();
    }

    static PrototypeSprites CreateArt()
    {
        Sprite square = SaveSprite(Art + "/Square.png", SquarePixels(32));
        Sprite circle = SaveSprite(Art + "/Circle.png", CirclePixels(32));

        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        const string materialPath = Art + "/SpriteUnlit.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, materialPath);
        }
        else if (shader != null)
        {
            material.shader = shader;
        }

        const string physicsPath = Art + "/Frictionless.physicsMaterial2D";
        var frictionless = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(physicsPath);
        if (frictionless == null)
        {
            frictionless = new PhysicsMaterial2D("Frictionless")
            {
                friction = 0f,
                bounciness = 0f
            };
            AssetDatabase.CreateAsset(frictionless, physicsPath);
        }
        else
        {
            frictionless.friction = 0f;
            frictionless.bounciness = 0f;
        }

        return new PrototypeSprites
        {
            square = square,
            circle = circle,
            material = material,
            frictionless = frictionless
        };
    }

    static Sprite SaveSprite(string path, Color32[] pixels)
    {
        var texture = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        texture.SetPixels32(pixels);
        texture.Apply();
        File.WriteAllBytes(path, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spritePixelsPerUnit = 32f;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static Color32[] SquarePixels(int size)
    {
        var pixels = new Color32[size * size];
        var color = new Color32(255, 255, 255, 255);
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = color;
        return pixels;
    }

    static Color32[] CirclePixels(int size)
    {
        var pixels = new Color32[size * size];
        float radius = size * 0.5f - 0.5f;
        var center = new Vector2(size * 0.5f, size * 0.5f);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool inside = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center) <= radius;
                pixels[y * size + x] = inside
                    ? new Color32(255, 255, 255, 255)
                    : new Color32(255, 255, 255, 0);
            }
        }

        return pixels;
    }
}
