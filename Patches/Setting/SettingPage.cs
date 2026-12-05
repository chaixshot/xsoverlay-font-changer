using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using XSOverlay.Browser;
using XSOverlay.Overlays.Content.Browser;
using XSOverlay.Settings;
using xsoverlay_font_changer.Config;
using xsoverlay_font_changer.Utils;
using xsoverlay_font_changer.Utils.EventBridge;

namespace xsoverlay_font_changer.Patches.Setting
{
    [HarmonyPatch]
    internal class SettingPage
    {
        private const string SettingPrefix = "XSOverlayFontChanger.";
        private const string SettingResourceName = "xsoverlay_font_changer.Patches.Setting.setting.js";
        private const string GitHubRepoUrl = "https://github.com/chaixshot/xsoverlay-font-changer";

        private static readonly Dictionary<int, string> FontNameById = [];
        private static readonly Dictionary<int, string> FontPathById = [];
        private static string FontArrayJS = "''";
        private static string FontFaceCSS = "''";

        private static readonly Dictionary<string, IConfigEntry> ConfigMap = BuildConfigMap();
        private static BrowserOverlay settingsOverlay;

        static SettingPage()
        {
            PrepairSystemFontList();
        }

        [HarmonyPatch("XSOverlay.App.OverlayWorkspace", "OpenPage")]
        [HarmonyPostfix]
        public static void CaptureSettingsBrowserOverlayOnOpen(string name, BrowserOverlay __result)
        {
            if (string.Equals(name, "Settings", StringComparison.OrdinalIgnoreCase))
            {
                settingsOverlay = __result;
                Logger.Info("Captured Settings BrowserOverlay.");
                TryInjectSettingJs();
            }
        }

        private static void TryInjectSettingJs()
        {
            IBrowserSession session = settingsOverlay?.Browser;
            if (session == null) return;

            Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(SettingResourceName);
            if (stream == null)
            {
                Logger.Error($"Embedded resource '{SettingResourceName}' not found.");
                return;
            }

            using StreamReader reader = new(stream);
            string jsContent = reader.ReadToEnd();

            jsContent = jsContent.Replace("<<KeyboardFont>>", GetFontDisplayName(XConfig.KeyboardName.Value));
            jsContent = jsContent.Replace("<<NotificationFont>>", GetFontDisplayName(XConfig.NotificationName.Value));
            jsContent = jsContent.Replace("<<SettingsFont>>", GetFontDisplayName(XConfig.SettingsName.Value));
            jsContent = jsContent.Replace("<<TooltipFont>>", GetFontDisplayName(XConfig.TooltipName.Value));
            jsContent = jsContent.Replace("<<WindowSettingsFont>>", GetFontDisplayName(XConfig.WindowSettingsName.Value));
            jsContent = jsContent.Replace("<<WristFont>>", GetFontDisplayName(XConfig.WristName.Value));
            jsContent = jsContent.Replace("<<FontList>>", FontArrayJS);
            jsContent = jsContent.Replace("<<FontFaceCSS>>", FontFaceCSS);
            jsContent = jsContent.Replace("<<Version>>", MyPluginInfo.PLUGIN_VERSION);

            string script = $"(async function() {{ {jsContent} }})();";
            JsExecutor.ExecuteOnce(session, "SettingPage_Inject", script, delayMs: 1000, logTag: "SettingPage");
        }

        [HarmonyPatch(typeof(SettingsStore), nameof(SettingsStore.Snapshot))]
        [HarmonyPostfix]
        private static void ProvideSettingsToSnapshot(JsonObject __result)
        {
            if (__result == null) return;
            foreach ((string key, IConfigEntry entry) in ConfigMap)
            {
                string fullKey = SettingPrefix + key;
                if (key.EndsWith("Name", StringComparison.OrdinalIgnoreCase))
                {
                    __result[fullKey] = GetFontIndex(entry.BoxedValue?.ToString() ?? string.Empty);
                }
                else
                {
                    __result[fullKey] = ToJsonValue(entry.BoxedValue);
                }
            }
        }

        [HarmonyPatch(typeof(SettingsStore), nameof(SettingsStore.Set))]
        [HarmonyPrefix]
        private static bool HandleSettingChangesOnSet(string name, string value, ref bool __result)
        {
            if (string.IsNullOrEmpty(name) || !name.StartsWith(SettingPrefix, StringComparison.Ordinal))
                return true;

            string key = name[SettingPrefix.Length..];

            if (TryHandleSpecialSetting(key, ref __result))
                return false;

            if (key.EndsWith("Name", StringComparison.OrdinalIgnoreCase))
            {
                if (int.TryParse(value, out int fontId) && FontNameById.TryGetValue(fontId, out string fontName))
                {
                    if (ConfigMap.TryGetValue(key, out IConfigEntry entry))
                    {
                        entry.BoxedValue = fontName;
                        XConfig.Config?.Save();
                        Logger.Info($"Updated {name} = {fontName}");
                        __result = true;
                        return false;
                    }
                }
            }

            if (!ConfigMap.TryGetValue(key, out IConfigEntry configEntry))
            {
                Logger.Warning($"Unknown setting '{name}'.");
                __result = false;
                return false;
            }

            string serialized = value ?? string.Empty;
            if (configEntry.TrySetSerializedValue(serialized, raiseEvent: true))
            {
                XConfig.Config?.Save();
                Logger.Info($"Updated {name} = {configEntry.SerializedValue}");
                __result = true;
            }
            else
            {
                Logger.Warning($"Failed parsing '{serialized}' for {name}.");
                __result = false;
            }

            return false;
        }

        private static Dictionary<string, IConfigEntry> BuildConfigMap()
        {
            var map = new Dictionary<string, IConfigEntry>(StringComparer.OrdinalIgnoreCase);

            foreach (FieldInfo field in typeof(XConfig).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                if (typeof(IConfigEntry).IsAssignableFrom(field.FieldType) && field.GetValue(null) is IConfigEntry entry)
                {
                    map[field.Name] = entry;

                    if (!string.Equals(field.Name, entry.Key, StringComparison.OrdinalIgnoreCase))
                        map[entry.Key] = entry;
                }
            }

            return map;
        }

        private static bool TryHandleSpecialSetting(string key, ref bool result)
        {
            if (string.Equals(key, "CheckForUpdate", StringComparison.OrdinalIgnoreCase))
            {
                Logger.Info("CheckForUpdate requested from Settings UI.");
                Task.Run(() => Update.CheckForUpdate(true));
                result = true;
                return true;
            }

            if (string.Equals(key, "OpenGitHub", StringComparison.OrdinalIgnoreCase))
            {
                OpenGitHubInBrowser();
                result = true;
                return true;
            }

            if (string.Equals(key, "NotificationTestSmall", StringComparison.OrdinalIgnoreCase))
            {
                Notification.Send(MyPluginInfo.PLUGIN_NAME, "This is a small test notification.");
                result = true;
                return true;
            }

            if (string.Equals(key, "NotificationTestLarge", StringComparison.OrdinalIgnoreCase))
            {
                Notification.Send(MyPluginInfo.PLUGIN_NAME, "This is a large test notification with a bit more content to verify height calculation and text layout.");
                result = true;
                return true;
            }

            return false;
        }

        private static void OpenGitHubInBrowser()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = GitHubRepoUrl,
                    UseShellExecute = true
                });
                Logger.Info("Opened GitHub page.");
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Failed opening GitHub page");
            }
        }

        private static JsonNode ToJsonValue(object value)
        {
            return value switch
            {
                bool b => JsonValue.Create(b),
                int i => JsonValue.Create(i),
                float f => JsonValue.Create(f),
                double d => JsonValue.Create(d),
                string s => JsonValue.Create(s),
                _ => JsonValue.Create(value?.ToString() ?? string.Empty)
            };
        }

        private static int GetFontIndex(string fontName)
        {
            foreach (var kvp in FontNameById)
            {
                if (string.Equals(kvp.Value, fontName, StringComparison.OrdinalIgnoreCase))
                    return kvp.Key;
            }
            return 0;
        }

        private static void PrepairSystemFontList()
        {
            string fontsDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Fonts");
            HashSet<string> allowedExt = new([".ttf", ".otf", ".ttc", ".woff", ".woff2"], StringComparer.OrdinalIgnoreCase);
            HashSet<string> seenFiles = new(StringComparer.OrdinalIgnoreCase);
            HashSet<string> seenFamilies = new(StringComparer.OrdinalIgnoreCase);

            List<(string FamilyName, string NormalizedPath)> discoveredFonts = [];

            try
            {
                using Microsoft.Win32.RegistryKey regKey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Fonts");
                if (regKey != null)
                {
                    foreach (string valName in regKey.GetValueNames())
                    {
                        string val = regKey.GetValue(valName) as string;
                        if (string.IsNullOrWhiteSpace(val)) continue;

                        string path = val;
                        if (!Path.IsPathRooted(path))
                            path = Path.Combine(fontsDir, path);

                        if (!File.Exists(path)) continue;

                        string ext = Path.GetExtension(path);
                        if (!allowedExt.Contains(ext)) continue;

                        string normalized = Path.GetFullPath(path).Replace('\\', '/');
                        if (!seenFiles.Add(normalized)) continue;

                        ExtractFontFamilies(normalized, seenFamilies, discoveredFonts);
                    }
                }
            }
            catch { }

            if (Directory.Exists(fontsDir))
            {
                foreach (string file in Directory.GetFiles(fontsDir))
                {
                    try
                    {
                        string ext = Path.GetExtension(file);
                        if (!allowedExt.Contains(ext)) continue;

                        string normalized = Path.GetFullPath(file).Replace('\\', '/');
                        if (!seenFiles.Add(normalized)) continue;

                        ExtractFontFamilies(normalized, seenFamilies, discoveredFonts);
                    }
                    catch { }
                }
            }

            var sortedFonts = discoveredFonts.OrderBy(f => f.FamilyName, StringComparer.OrdinalIgnoreCase).ToList();
            List<string> entries = [];
            List<string> fontFaceCssEntries = [];

            for (int i = 0; i < sortedFonts.Count; i++)
            {
                var (FamilyName, NormalizedPath) = sortedFonts[i];
                string escapedName = FamilyName.Replace("\\", "\\\\").Replace("'", "\\'");
                string escapedPath = NormalizedPath.Replace('\\', '/');

                entries.Add($"'{escapedName}'");
                fontFaceCssEntries.Add($@"
                @font-face {{
                    font-family: '{escapedName}';
                    src: url('file:///{escapedPath}');
                }}");

                FontNameById[i] = FamilyName;
                FontPathById[i] = NormalizedPath;
            }

            FontArrayJS = string.Join(", ", entries);
            FontFaceCSS = string.Join("\n", fontFaceCssEntries);
        }

        private static void ExtractFontFamilies(string normalizedPath, HashSet<string> seenFamilies, List<(string FamilyName, string NormalizedPath)> discoveredFonts)
        {
            try
            {
                using System.Drawing.Text.PrivateFontCollection pfc = new();
                pfc.AddFontFile(normalizedPath);

                foreach (System.Drawing.FontFamily fam in pfc.Families)
                {
                    if (!fam.IsStyleAvailable(System.Drawing.FontStyle.Regular)) continue;

                    string familyName = fam.Name;
                    if (!seenFamilies.Add(familyName)) continue;

                    discoveredFonts.Add((familyName, normalizedPath));
                }
            }
            catch { }
        }

        private static string GetFontDisplayName(string filePath)
        {
            string extension = Path.GetExtension(filePath);
            if (extension.Equals(".woff", StringComparison.OrdinalIgnoreCase) ||
                extension.Equals(".woff2", StringComparison.OrdinalIgnoreCase))
            {
                return Path.GetFileNameWithoutExtension(filePath);
            }

            try
            {
                using (System.Drawing.Text.PrivateFontCollection pfc = new())
                {
                    pfc.AddFontFile(filePath);
                    System.Drawing.FontFamily[] fams = pfc.Families;
                    if (fams != null && fams.Length > 0)
                    {
                        string name = fams[0].Name;
                        if (!string.IsNullOrWhiteSpace(name))
                            return name;
                    }
                }
            }
            catch { }

            return Path.GetFileNameWithoutExtension(filePath);
        }
    }
}
