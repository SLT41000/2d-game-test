using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Mosslight.Editor
{
    public static class MosslightSetup
    {
        public const string ScenePath="Assets/Mosslight/Scenes/Mosslight.unity";
        [MenuItem("Mosslight/Create or open adventure")]
        public static void CreateScene()
        {
            EnsureArtMaterial();
            if(System.IO.File.Exists(ScenePath)) {EditorSceneManager.OpenScene(ScenePath);return;}
            System.IO.Directory.CreateDirectory("Assets/Mosslight/Scenes");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            new GameObject("Mosslight • adventure bootstrap").AddComponent<MossGame>();
            EditorSceneManager.SaveScene(scene,ScenePath);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)}.Concat(EditorBuildSettings.scenes.Where(s=>s.path!=ScenePath)).ToArray();
            AssetDatabase.SaveAssets();
        }
        public static void EnsureArtMaterial()
        {
            const string path="Assets/Mosslight/Resources/MosslightInk.mat";
            if(AssetDatabase.LoadAssetAtPath<Material>(path)) return;
            System.IO.Directory.CreateDirectory("Assets/Mosslight/Resources");
            AssetDatabase.Refresh();
            AssetDatabase.CreateAsset(new Material(Shader.Find("Sprites/Default")),path);
            AssetDatabase.SaveAssets();
        }
        [MenuItem("Mosslight/Build Windows player")]
        public static void BuildWindows()
        {
            CreateScene(); System.IO.Directory.CreateDirectory("Builds/Mosslight");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {scenes=new[]{ScenePath},locationPathName="Builds/Mosslight/Mosslight.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
            if(report.summary.result!=BuildResult.Succeeded) throw new System.Exception("Mosslight build failed: "+report.summary.result);
        }
    }
}
