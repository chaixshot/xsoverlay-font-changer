using HarmonyLib;
using System;
using System.Reflection;
using System.Threading.Tasks;
using xsoverlay_font_changer.Config;
using xsoverlay_font_changer.Patches.Setting;
using xsoverlay_font_changer.src.Utils.XsoHelper;
using xsoverlay_font_changer.Utils;

namespace xsoverlay_font_changer
{
    internal class MyPluginInfo
    {
        public const string PLUGIN_GUID = "xsoverlay.font.changer";
        public const string PLUGIN_NAME = "XSOverlay Font Changer";
        public const string PLUGIN_VERSION = "1.4.2";
    }

    public class Plugin
    {
        private static readonly Harmony harmony = new(MyPluginInfo.PLUGIN_GUID);

        public static void Awake()
        {
            try
            {
                Logger.Info("Awake entered.");

                XConfig.Init();

                //XsoHelper
                harmony.CreateClassProcessor(typeof(Utils.XsoHelper.BrowserRefreshMonitor)).Patch();
                harmony.CreateClassProcessor(typeof(Utils.XsoHelper.XSOverlayHelper)).Patch();

                harmony.CreateClassProcessor(typeof(Patches.WebView.PatchWebView)).Patch();
                harmony.CreateClassProcessor(typeof(SettingPage)).Patch();

                harmony.CreateClassProcessor(typeof(NotificationHelper)).Patch();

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
