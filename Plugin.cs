using HarmonyLib;
using System;
using System.Reflection;
using System.Threading.Tasks;
using xsoverlay_font_changer.Config;
using xsoverlay_font_changer.Utils;
using xsoverlay_font_changer.Utils.EventBridge;

namespace xsoverlay_font_changer
{
    public class Plugin
    {
        private static readonly Harmony harmony = new(MyPluginInfo.PLUGIN_GUID);

        public static void Awake()
        {
            try
            {
                Logger.Info("Awake entered.");

                XConfig.Init();

                harmony.CreateClassProcessor(typeof(XSOverlayHelper)).Patch();
                harmony.CreateClassProcessor(typeof(BrowserRefreshMonitor)).Patch();

                harmony.CreateClassProcessor(typeof(Patches.WebView.PatchWebView)).Patch();
                harmony.CreateClassProcessor(typeof(Patches.Setting.SettingPage)).Patch();

                harmony.CreateClassProcessor(typeof(Notification)).Patch();

                foreach (MethodBase method in harmony.GetPatchedMethods())
                {
                    Logger.Info($"Patched: {method.DeclaringType?.FullName}.{method.Name}");
                }

                if (XConfig.UpdateNotification.Value)
                    Task.Run(() => Update.CheckForUpdate(false));

                Logger.Info($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded on .NET 10 XSOverlay!");
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Exception in Awake");
            }
        }
    }
}
