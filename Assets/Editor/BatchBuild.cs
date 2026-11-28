#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

// Headless-сборка Stone Lake: Unity -batchmode -quit -executeMethod BatchBuild.BuildWindows
public static class BatchBuild
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string OutDir = "Build";
    const string ExeName = "StoneLake.exe";

    public static void BuildWindows()
    {
        int code = Run();
        if (Application.isBatchMode) EditorApplication.Exit(code);
    }

    // URP-шейдеры не держатся ассетами: материалы создаются в рантайме через Shader.Find.
    static void EnsureShaders()
    {
        string[] wanted =
        {
            "Universal Render Pipeline/Lit",
            "Universal Render Pipeline/Unlit",
            "Universal Render Pipeline/Particles/Unlit",
            "Skybox/Procedural"
        };

        UnityEngine.Object gs = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0];
        SerializedObject so = new SerializedObject(gs);
        SerializedProperty arr = so.FindProperty("m_AlwaysIncludedShaders");

        for (int w = 0; w < wanted.Length; w++)
        {
            Shader sh = Shader.Find(wanted[w]);
            if (sh == null) { Debug.LogWarning("[BatchBuild] нет шейдера " + wanted[w]); continue; }

            bool present = false;
            for (int i = 0; i < arr.arraySize; i++)
                if (arr.GetArrayElementAtIndex(i).objectReferenceValue == sh) { present = true; break; }

            if (present) continue;

            arr.InsertArrayElementAtIndex(arr.arraySize);
            arr.GetArrayElementAtIndex(arr.arraySize - 1).objectReferenceValue = sh;
            Debug.Log("[BatchBuild] always-included: " + wanted[w]);
        }

        so.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
    }

    static int Run()
    {
        if (!File.Exists(ScenePath))
        {
            Debug.LogError("[BatchBuild] нет сцены " + ScenePath);
            return 1;
        }

        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        EnsureShaders();

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled && File.Exists(s.path))
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0) scenes = new[] { ScenePath };

        Directory.CreateDirectory(OutDir);
        string outPath = Path.Combine(OutDir, ExeName);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outPath,
            target = BuildTarget.StandaloneWindows64,
            targetGroup = BuildTargetGroup.Standalone,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary s = report.summary;

        Debug.Log("[BatchBuild] result=" + s.result + " errors=" + s.totalErrors + " size=" + s.totalSize + " time=" + s.totalTime);

        if (s.result != BuildResult.Succeeded) return 1;

        Debug.Log("[BatchBuild] OK -> " + Path.GetFullPath(outPath));
        return 0;
    }
}
#endif
