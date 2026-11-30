using System.IO;
using UnityEditor;
using UnityEngine;
using SixteenStudio.SDKIntegration.ScriptableObjects;

namespace SixteenStudio.SDKIntegration.Editor
{
    [InitializeOnLoad]
    public static class SDKSetupTools
    {
        private const string ConfigDirectory = "Assets/ScriptableObjects";
        private const string ConfigPath = "Assets/ScriptableObjects/SDKConfig.asset";

        // Auto-rebuilds the demo scene on domain reload if needed
        static SDKSetupTools()
        {
            EditorApplication.delayCall += () =>
            {
                EnsureDefaultConfig();
                EnsureDemoScene();
            };
        }

        public static void EnsureDemoScene()
        {
            SDKDemoSceneBuilder.BuildDemoScene();
        }

        [MenuItem("SIXTEEN Studio/Create Default SDKConfig")]
        public static void EnsureDefaultConfig()
        {
            if (!Directory.Exists(ConfigDirectory))
            {
                Directory.CreateDirectory(ConfigDirectory);
            }

            var existing = AssetDatabase.LoadAssetAtPath<SDKConfig>(ConfigPath);
            if (existing != null)
            {
                return;
            }

            var config = ScriptableObject.CreateInstance<SDKConfig>();
            AssetDatabase.CreateAsset(config, ConfigPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[SDKSetupTools] Created default SDKConfig at {ConfigPath}");
        }
    }
}
