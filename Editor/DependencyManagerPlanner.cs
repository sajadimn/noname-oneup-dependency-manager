using System.Linq;
using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public static class DependencyManagerPlanner
{
    public const string UnityManagerPackage = "com.unity.external-dependency-manager";
    public const string UnityManagerVersion = "2.2.0";
    public const string GoogleManagerPackage = "com.google.external-dependency-manager";
    public const string StandInMarker = ".edm_dummy";
    public const string PatchManifestSetting = "GooglePlayServices.PatchAndroidManifest";

    private const int MinimumMajor = 2022;
    private const int MinimumMinor = 3;
    private const string EnabledKey = "edmEnabled";
    private const string SelectionKey = "selectionPresented";
    private const string InstalledKey = "edmWasInstalled";
    private const string SettingsRoot = "projectSettings";
    private const string SettingElement = "projectSetting";
    private const string NameAttribute = "name";
    private const string ValueAttribute = "value";
    private const string OffValue = "False";
    private const string XmlDeclaration = "<?xml version=\"1.0\" encoding=\"utf-8\"?>";

    public static bool SupportsUnityManager(string unityVersion)
    {
        if (string.IsNullOrEmpty(unityVersion))
            return false;

        string[] parts = unityVersion.Split('.');
        if (parts.Length < 2 || !int.TryParse(parts[0], out int major))
            return false;

        if (!int.TryParse(new string(parts[1].TakeWhile(char.IsDigit).ToArray()), out int minor))
            return false;

        return major > MinimumMajor || major == MinimumMajor && minor >= MinimumMinor;
    }

    public static bool IsUnityManagerChosen(string settingsJson)
    {
        if (string.IsNullOrEmpty(settingsJson))
            return true;

        JObject settings = JObject.Parse(settingsJson);
        return !(GetFlag(settings, SelectionKey) && !GetFlag(settings, EnabledKey));
    }

    public static bool IsChoiceSaved(string settingsJson)
    {
        if (string.IsNullOrEmpty(settingsJson))
            return false;

        JObject settings = JObject.Parse(settingsJson);
        return GetFlag(settings, SelectionKey) && GetFlag(settings, EnabledKey);
    }

    public static string ChooseUnityManager(string settingsJson)
    {
        JObject settings = string.IsNullOrEmpty(settingsJson) ? new JObject() : JObject.Parse(settingsJson);
        settings[EnabledKey] = true;
        settings[SelectionKey] = true;
        settings[InstalledKey] = GetFlag(settings, InstalledKey);
        return settings.ToString(Formatting.Indented);
    }

    public static bool HasUnityManager(string manifestJson)
    {
        return JObject.Parse(manifestJson)["dependencies"]?[UnityManagerPackage] != null;
    }

    public static string AddUnityManager(string manifestJson)
    {
        JObject manifest = JObject.Parse(manifestJson);
        if (manifest["dependencies"] is not JObject dependencies)
        {
            dependencies = new JObject();
            manifest["dependencies"] = dependencies;
        }

        if (dependencies[UnityManagerPackage] == null)
            dependencies[UnityManagerPackage] = UnityManagerVersion;

        return manifest.ToString(Formatting.Indented);
    }

    public static string TurnOffManifestPatch(string settingsXml)
    {
        XElement root = string.IsNullOrEmpty(settingsXml) ? new XElement(SettingsRoot) : XDocument.Parse(settingsXml).Root;
        XElement setting = root.Elements(SettingElement).FirstOrDefault(x => (string) x.Attribute(NameAttribute) == PatchManifestSetting);
        if (setting == null)
        {
            setting = new XElement(SettingElement, new XAttribute(NameAttribute, PatchManifestSetting));
            root.Add(setting);
        }

        setting.SetAttributeValue(ValueAttribute, OffValue);
        return XmlDeclaration + "\n" + root.ToString().Replace("\r\n", "\n");
    }

    public static DependencyManagerStep GetStep(bool supported, bool chosen, bool inManifest, bool choiceSaved, bool resolved,
        bool standInExists)
    {
        if (!supported || !chosen)
            return DependencyManagerStep.None;

        if (!inManifest || !choiceSaved)
            return DependencyManagerStep.AddUnityManager;

        return resolved && !standInExists ? DependencyManagerStep.AddStandIn : DependencyManagerStep.None;
    }

    private static bool GetFlag(JObject settings, string key)
    {
        return settings[key]?.Type == JTokenType.Boolean && (bool) settings[key];
    }
}
