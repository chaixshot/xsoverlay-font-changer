using System;
using System.IO;
using xsoverlay_font_changer.Utils;

namespace xsoverlay_font_changer.Config
{
    internal class XConfig
    {
        public static ConfigFile Config { get; private set; }
        public static string ConfigPath { get; } = Path.Combine(Path.GetDirectoryName(typeof(XConfig).Assembly.Location) ?? Path.Combine(AppContext.BaseDirectory, "mods"), "xsoverlay_font_changer.cfg");

        public static ConfigEntry<bool> KeyboardEnable;
        public static ConfigEntry<string> KeyboardName;
        public static ConfigEntry<float> KeyboardScale;

        public static ConfigEntry<bool> NotificationEnable;
        public static ConfigEntry<string> NotificationName;
        public static ConfigEntry<float> NotificationScale;

        public static ConfigEntry<bool> SettingsEnable;
        public static ConfigEntry<string> SettingsName;
        public static ConfigEntry<float> SettingsScale;

        public static ConfigEntry<bool> TooltipEnable;
        public static ConfigEntry<string> TooltipName;
        public static ConfigEntry<float> TooltipScale;

        public static ConfigEntry<bool> WindowSettingsEnable;
        public static ConfigEntry<string> WindowSettingsName;
        public static ConfigEntry<float> WindowSettingsScale;

        public static ConfigEntry<bool> WristEnable;
        public static ConfigEntry<string> WristName;
        public static ConfigEntry<float> WristScale;

        public static ConfigEntry<bool> UpdateNotification;

        public static void Init()
        {
            Config = new ConfigFile(ConfigPath)
            {
                SaveOnConfigSet = false
            };

            AllConfig(Config);

            Config.WriteToDisk();
            Config.SaveOnConfigSet = true;
            Config.StartWatching();
            Logger.Info($"Loaded config from {ConfigPath}");
        }

        public static void AllConfig(ConfigFile cfg)
        {
            KeyboardEnable = cfg.Bind("Keyboard", "Enable", true, "Apply Keyboard font modification.");
            KeyboardName = cfg.Bind("Keyboard", "Name", "Segoe UI", "Keyboard font name.");
            KeyboardScale = cfg.Bind("Keyboard", "Scale", 1f, "Keyboard font scale multiplier.");

            NotificationEnable = cfg.Bind("Notification", "Enable", true, "Apply Notification font modification.");
            NotificationName = cfg.Bind("Notification", "Name", "Segoe UI", "Notification font name.");
            NotificationScale = cfg.Bind("Notification", "Scale", 1f, "Notification font scale multiplier.");

            SettingsEnable = cfg.Bind("Settings", "Enable", true, "Apply Settings font modification.");
            SettingsName = cfg.Bind("Settings", "Name", "Segoe UI", "Settings font name.");
            SettingsScale = cfg.Bind("Settings", "Scale", 1f, "Settings font scale multiplier.");

            TooltipEnable = cfg.Bind("Tooltip", "Enable", true, "Apply Tooltip font modification.");
            TooltipName = cfg.Bind("Tooltip", "Name", "Segoe UI", "Tooltip font name.");
            TooltipScale = cfg.Bind("Tooltip", "Scale", 1f, "Tooltip font scale multiplier.");

            WindowSettingsEnable = cfg.Bind("WindowSettings", "Enable", true, "Apply Window Overlay modification patching.");
            WindowSettingsName = cfg.Bind("WindowSettings", "Name", "Segoe UI", "Window Overlay font name.");
            WindowSettingsScale = cfg.Bind("WindowSettings", "Scale", 1f, "Window Overlay font scale multiplier.");

            WristEnable = cfg.Bind("Wrist", "Enable", true, "Apply Wrist font modification.");
            WristName = cfg.Bind("Wrist", "Name", "Segoe UI", "Wrist font name.");
            WristScale = cfg.Bind("Wrist", "Scale", 1f, "Wrist font scale multiplier.");

            UpdateNotification = cfg.Bind("About", "UpdateNotifications", true, "Receive update notification when update are available.");
        }
    }
}
