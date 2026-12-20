using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEngine;

[InitializeOnLoad]
public static class DependencyManagerSetup
{
    private const string ManifestPath = "Packages/manifest.json";
    private const string SettingsPath = "ProjectSettings/ExternalDependencyManagerSettings.json";
    private const string LegacySettingsPath = "ProjectSettings/GvhProjectSettings.xml";
    private const string StandInFolder = "Packages/" + DependencyManagerPlanner.GoogleManagerPackage;
    private const string StandInSource = "Resources~/" + DependencyManagerPlanner.GoogleManagerPackage;

    static DependencyManagerSetup()
    {
        if (!Application.isBatchMode)
            EditorApplication.delayCall += Run;
    }

    [MenuItem("OneUp/Dependency Manager/Use Unity External Dependency Manager")]
    public static void Run()
    {
        string manifest = File.ReadAllText(ManifestPath);
        string settings = File.Exists(SettingsPath) ? File.ReadAllText(SettingsPath) : null;
        string unityManagerPath = FindUnityManagerPath();
        DependencyManagerStep step = DependencyManagerPlanner.GetStep(
            DependencyManagerPlanner.SupportsUnityManager(Application.unityVersion),
            DependencyManagerPlanner.IsUnityManagerChosen(settings),
            DependencyManagerPlanner.HasUnityManager(manifest),
            DependencyManagerPlanner.IsChoiceSaved(settings),
            unityManagerPath != null,
            Directory.Exists(StandInFolder));

        if (step == DependencyManagerStep.AddUnityManager)
        {
            Debug.Log("DependencyManagerSetup - Using Unity's External Dependency Manager.");
            File.WriteAllText(SettingsPath, DependencyManagerPlanner.ChooseUnityManager(settings));
            string legacy = File.Exists(LegacySettingsPath) ? File.ReadAllText(LegacySettingsPath) : null;
            File.WriteAllText(LegacySettingsPath, DependencyManagerPlanner.TurnOffManifestPatch(legacy));
            if (!DependencyManagerPlanner.HasUnityManager(manifest))
                File.WriteAllText(ManifestPath, DependencyManagerPlanner.AddUnityManager(manifest));

            Client.Resolve();
        }
        else if (step == DependencyManagerStep.AddStandIn)
        {
            Debug.Log("DependencyManagerSetup - Replacing Google's External Dependency Manager with Unity's stand-in package.");
            FileUtil.CopyFileOrDirectory(System.IO.Path.Combine(unityManagerPath, StandInSource), StandInFolder);
            Client.Resolve();
        }
    }

    private static string FindUnityManagerPath()
    {
        return UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages()
            .FirstOrDefault(x => x.name == DependencyManagerPlanner.UnityManagerPackage)?.resolvedPath;
    }
}
