using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine.Rendering;

namespace SixteenStudio.Editor
{
    [InitializeOnLoad]
    public static class ProjectSettingsSetup
    {
        private const string LogPrefix = "[ProjectSettingsSetup] ";
        private const string ReportPath = "ProjectSettings/ProjectSettingsReport.txt";

        static ProjectSettingsSetup()
        {
            EditorApplication.delayCall += EnsureSettingsConfigured;
        }

        [MenuItem("SIXTEEN Studio/Apply Required Project Settings")]
        public static void EnsureSettingsConfigured()
        {
            bool needsTargetSwitch = EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android;
            bool needsBackendChange = PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP;
            bool needsApiChange = PlayerSettings.GetApiCompatibilityLevel(NamedBuildTarget.Android) != ApiCompatibilityLevel.NET_Standard;
            bool needsArchChange = PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64;
            bool needsSrpReset = GraphicsSettings.defaultRenderPipeline != null;

            int originalQuality = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                if (QualitySettings.renderPipeline != null)
                {
                    needsSrpReset = true;
                    QualitySettings.renderPipeline = null;
                }
            }
            QualitySettings.SetQualityLevel(originalQuality, false);

            if (needsSrpReset)
            {
                GraphicsSettings.defaultRenderPipeline = null;
                Debug.Log(LogPrefix + "Render pipeline reset to Built-in Render Pipeline.");
            }

            // 1. Scripting Backend: IL2CPP
            if (needsBackendChange)
            {
                PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
                Debug.Log(LogPrefix + "Scripting backend set to IL2CPP.");
            }

            // 2. API Compatibility: .NET Standard 2.1 (ApiCompatibilityLevel.NET_Standard in Unity API)
            if (needsApiChange)
            {
                PlayerSettings.SetApiCompatibilityLevel(NamedBuildTarget.Android, ApiCompatibilityLevel.NET_Standard);
                Debug.Log(LogPrefix + "API Compatibility level set to .NET Standard 2.1.");
            }

            // 3. Android Architecture: ARM64
            if (needsArchChange)
            {
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
                Debug.Log(LogPrefix + "Android Architecture set to ARM64.");
            }

            // 4. Platform: Android
            if (needsTargetSwitch)
            {
                Debug.Log(LogPrefix + "Switching active build target to Android...");
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            }

            AssetDatabase.SaveAssets();

            // Verify and generate report
            GenerateReport();
        }

        private static void GenerateReport()
        {
            var activeTarget = EditorUserBuildSettings.activeBuildTarget;
            var activeGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
            var backend = PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android);
            var apiLevel = PlayerSettings.GetApiCompatibilityLevel(NamedBuildTarget.Android);
            var arch = PlayerSettings.Android.targetArchitectures;
            var defaultSrp = GraphicsSettings.defaultRenderPipeline;
            var qualitySrp = QualitySettings.renderPipeline;

            string pipelineName = (defaultSrp == null && qualitySrp == null) ? "Built-in Render Pipeline" : "Custom SRP";
            string apiDisplayName = (apiLevel == ApiCompatibilityLevel.NET_Standard) ? ".NET Standard 2.1" : apiLevel.ToString();

            string reportContent =
$@"=====================================================
SIXTEEN STUDIO - UNITY PROJECT SETTINGS REPORT
Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}
=====================================================
- Render Pipeline:       {pipelineName}
- Platform:              {activeTarget} (Group: {activeGroup})
- Scripting Backend:     {backend}
- API Compatibility:     {apiDisplayName}
- Target Architecture:   {arch}
=====================================================";

            Debug.Log(LogPrefix + "Settings verified:\n" + reportContent);

            try
            {
                File.WriteAllText(ReportPath, reportContent);
            }
            catch (Exception ex)
            {
                Debug.LogError(LogPrefix + "Failed to write report file: " + ex.Message);
            }
        }
    }
}
