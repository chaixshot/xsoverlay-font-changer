using HarmonyLib;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using XSOverlay.Browser;
using xsoverlay_font_changer.Config;
using xsoverlay_font_changer.Utils.XsoHelper;
using xsoverlay_plugin_loader;

namespace xsoverlay_font_changer.Patches.WebView
{
    [HarmonyPatch]
    internal class PatchWebView
    {
        private static bool isPrepared = false;
        private static readonly ConcurrentDictionary<string, IBrowserSession> ActiveSessions = new(StringComparer.OrdinalIgnoreCase);

        [HarmonyPrepare]
        public static void Prepare()
        {
            if (isPrepared)
                return;
            isPrepared = true;

            RegisterConfigEvents();

            BrowserRefreshMonitor.PageLoaded += (name, overlay, session) =>
            {
                if (session != null && !string.IsNullOrEmpty(name))
                {
                    ActiveSessions[name] = session;
                    ApplyFontsForOverlay(name, session);
                }
            };
        }

        private static void RegisterConfigEvents()
        {
            RegisterCategoryEvents("Keyboard", XConfig.KeyboardEnable, XConfig.KeyboardName, XConfig.KeyboardScale);
            RegisterCategoryEvents("Notification", XConfig.NotificationEnable, XConfig.NotificationName, XConfig.NotificationScale);
            RegisterCategoryEvents("Settings", XConfig.SettingsEnable, XConfig.SettingsName, XConfig.SettingsScale);
            RegisterCategoryEvents("WindowSettings", XConfig.WindowSettingsEnable, XConfig.WindowSettingsName, XConfig.WindowSettingsScale);
            RegisterCategoryEvents("Tooltip", XConfig.TooltipEnable, XConfig.TooltipName, XConfig.TooltipScale);
            RegisterCategoryEvents("Wrist", XConfig.WristEnable, XConfig.WristName, XConfig.WristScale);
        }

        private static void RegisterCategoryEvents(string category, ConfigEntry<bool> enable, ConfigEntry<string> fontName, ConfigEntry<float> scale)
        {
            enable.SettingChanged += (sender, args) => TriggerUpdate(category);
            fontName.SettingChanged += (sender, args) => TriggerUpdate(category);

            CancellationTokenSource cts = null;
            scale.SettingChanged += (sender, args) =>
            {
                cts?.Cancel();
                cts = new CancellationTokenSource();
                var token = cts.Token;
                Task.Run(async () =>
                {
                    try
                    {
                        await Task.Delay(200, token);
                        if (!token.IsCancellationRequested)
                            TriggerUpdate(category);
                    }
                    catch (TaskCanceledException) { }
                }, token);
            };
        }

        private static void TriggerUpdate(string category)
        {
            foreach (var kvp in ActiveSessions)
            {
                if (IsCategoryMatch(category, kvp.Key))
                    ApplyFontsForOverlay(kvp.Key, kvp.Value);
            }
        }

        private static bool IsCategoryMatch(string category, string overlayName)
        {
            if (string.Equals(category, overlayName, StringComparison.OrdinalIgnoreCase))
                return true;
            if (category.Equals("WindowSettings", StringComparison.OrdinalIgnoreCase) &&
                overlayName.Equals("WindowToolbar", StringComparison.OrdinalIgnoreCase))
                return true;
            return false;
        }

        private static void ApplyFontsForOverlay(string name, IBrowserSession session)
        {
            if (session == null)
                return;

            if (string.Equals(name, "Keyboard", StringComparison.OrdinalIgnoreCase))
            {
                ApplyFont(session, XConfig.KeyboardEnable, XConfig.KeyboardName, XConfig.KeyboardScale, new() {
                    { "*", 1f }
                }, "xso-font-keyboard");
            }
            else if (string.Equals(name, "Notification", StringComparison.OrdinalIgnoreCase))
            {
                ApplyFont(session, XConfig.NotificationEnable, XConfig.NotificationName, XConfig.NotificationScale, new() {
                    { "*", 1f }
                }, "xso-font-notification");
            }
            else if (string.Equals(name, "Settings", StringComparison.OrdinalIgnoreCase))
            {
                ApplyFont(session, XConfig.SettingsEnable, XConfig.SettingsName, XConfig.SettingsScale, new()
                {
                    { ".side-bar-button-text, .page-header-text, .page-section-text, .whitespace-pre, .description-text, .button-font-text-basic, .option, .slider-tooltips, .dropdown-button-label, .dropdown-item, .slider-tooltip-text, .list-item-title, .list-item-subtitle", 1f }
                }, "xso-font-settings");
            }
            else if (string.Equals(name, "WindowSettings", StringComparison.OrdinalIgnoreCase) || string.Equals(name, "WindowToolbar", StringComparison.OrdinalIgnoreCase))
            {
                ApplyFont(session, XConfig.WindowSettingsEnable, XConfig.WindowSettingsName, XConfig.WindowSettingsScale, new()
                {
                    { "*", 1f }
                }, "xso-font-windowsettings");
            }
            else if (string.Equals(name, "Tooltip", StringComparison.OrdinalIgnoreCase))
            {
                ApplyFont(session, XConfig.TooltipEnable, XConfig.TooltipName, XConfig.TooltipScale, new() {
                    { ".tooltip-text", 1f }
                }, "xso-font-tooltip");
            }
            else if (string.Equals(name, "Wrist", StringComparison.OrdinalIgnoreCase))
            {
                ApplyFont(session, XConfig.WristEnable, XConfig.WristName, XConfig.WristScale, new()
                {
                    { ".media-widget-track, .media-widget-artist, .performance-bar-text-name, .performance-bar-text-extra, .performance-bar-text-percentage, .percent-text, .time-left-text", 1f },
                    { ".clock", 1f },
                    { ".date", 1f },
                    { ".time-in-vr", 1f }
                }, "xso-font-wrist");
            }
        }

        private static void ApplyFont(IBrowserSession session, ConfigEntry<bool> enable, ConfigEntry<string> fontNameEntry, ConfigEntry<float> scaleEntry, Dictionary<string, float> cssMap, string styleId)
        {
            if (session == null)
                return;

            string fontName = (fontNameEntry.Value ?? "Segoe UI").Replace("\\", "\\\\").Replace("'", "\\'");
            float userScale = scaleEntry.Value;
            bool isEnabled = enable.Value;

            foreach (var kvp in cssMap)
            {
                string selector = kvp.Key.Replace("'", "\\'");
                float finalScale = userScale * kvp.Value;

                string script = $@"
                (function() {{
                    const selector = '{selector}';
                    const scale = {finalScale.ToString(CultureInfo.InvariantCulture)};
                    const fontName = '{fontName}';
                    const enable = {isEnabled.ToString().ToLowerInvariant()};

                    let elements;
                    if (selector === '*') {{
                        elements = Array.from(document.querySelectorAll('*')).filter(el => el.children.length === 0);
                    }} else {{
                        elements = Array.from(document.querySelectorAll(selector));
                    }}

                    elements.forEach(el => {{
                        if (el.tagName === 'I' || el.classList.contains('bi') || el.matches('i, .bi, svg, .icon, .material-icons, .device-icon') || el.closest('i, .bi, svg, .icon, .material-icons, .device-icon')) {{
                            return;
                        }}

                        if (!enable) {{
                            el.style.removeProperty('font-family');
                            if (el.dataset.origFontSize) {{
                                el.style.setProperty('font-size', el.dataset.origFontSize + 'px', 'important');
                            }} else {{
                                el.style.removeProperty('font-size');
                            }}
                            return;
                        }}

                        if (!el.dataset.origFontSize) {{
                            const computed = window.getComputedStyle(el).fontSize;
                            const parsed = parseFloat(computed);
                            if (parsed && parsed > 0) {{
                                el.dataset.origFontSize = parsed;
                            }}
                        }}

                        if (fontName) {{
                            el.style.setProperty('font-family', '""' + fontName + '"", sans-serif', 'important');
                        }}

                        const orig = parseFloat(el.dataset.origFontSize);
                        if (orig && orig > 0) {{
                            el.style.setProperty('font-size', (orig * scale) + 'px', 'important');
                        }}
                    }});
                }})();";

                JsExecutor.Execute(session, script, delayMs: 1000, logTag: "PatchWebView");
            }
        }
    }
}