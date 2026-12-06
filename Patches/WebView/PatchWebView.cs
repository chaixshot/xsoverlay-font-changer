using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using XSOverlay.Browser;
using XSOverlay.Overlays.Content.Browser;
using xsoverlay_font_changer.Config;
using xsoverlay_font_changer.Utils.EventBridge;

namespace xsoverlay_font_changer.Patches.WebView
{
    [HarmonyPatch]
    internal class PatchWebView
    {
        private static bool isisPrepared = false;

        [HarmonyPrepare]
        public static void Prepare()
        {
            if (isisPrepared)
                return;
            isisPrepared = true;

            BrowserRefreshMonitor.PageLoaded += (name, overlay, session) =>
            {
                ApplyFontsForOverlay(name, overlay);
            };
        }

        private static void ApplyFontsForOverlay(string name, BrowserOverlay overlay)
        {
            IBrowserSession session = overlay?.Browser;
            if (session == null)
                return;

            if (string.Equals(name, "Keyboard", StringComparison.OrdinalIgnoreCase) || overlay.IsKeyboard)
            {
                RegisterPatch(session, XConfig.KeyboardEnable, XConfig.KeyboardName, XConfig.KeyboardScale, new() {
                    { "*", 1f }
                }, "xso-font-keyboard");
            }
            else if (string.Equals(name, "Notification", StringComparison.OrdinalIgnoreCase))
            {
                RegisterPatch(session, XConfig.NotificationEnable, XConfig.NotificationName, XConfig.NotificationScale, new() {
                    { "*", 1f }
                }, "xso-font-notification");
            }
            else if (string.Equals(name, "Settings", StringComparison.OrdinalIgnoreCase))
            {
                RegisterPatch(session, XConfig.SettingsEnable, XConfig.SettingsName, XConfig.SettingsScale, new()
                {
                    { ".side-bar-button-text, .page-container, .page-header-text, .page-section-text, .whitespace-pre, .description-text, .button-font-text-basic, .option, .slider-tooltips", 1f }
                }, "xso-font-settings");
            }
            else if (string.Equals(name, "WindowSettings", StringComparison.OrdinalIgnoreCase) || string.Equals(name, "WindowToolbar", StringComparison.OrdinalIgnoreCase))
            {
                RegisterPatch(session, XConfig.WindowSettingsEnable, XConfig.WindowSettingsName, XConfig.WindowSettingsScale, new()
                {
                    { "*", 1f }
                }, "xso-font-windowsettings");
            }
            else if (string.Equals(name, "Tooltip", StringComparison.OrdinalIgnoreCase))
            {
                RegisterPatch(session, XConfig.TooltipEnable, XConfig.TooltipName, XConfig.TooltipScale, new() {
                    { ".tooltip-text", 1f }
                }, "xso-font-tooltip");
            }
            else if (string.Equals(name, "Wrist", StringComparison.OrdinalIgnoreCase))
            {
                RegisterPatch(session, XConfig.WristEnable, XConfig.WristName, XConfig.WristScale, new()
                {
                    { ".media-widget-track, .media-widget-artist, .performance-bar-text-name, .performance-bar-text-extra, .performance-bar-text-percentage", 1f },
                    { ".clock", 1f },
                    { ".date", 1f },
                    { ".time-in-vr", 1f }
                }, "xso-font-wrist");
            }
        }

        private static void RegisterPatch(IBrowserSession session, ConfigEntry<bool> enable, ConfigEntry<string> path, ConfigEntry<float> scale, Dictionary<string, float> cssMap, string styleId)
        {
            if (session == null)
                return;

            // Apply initially
            ApplyFont(session, enable, path, scale, cssMap, styleId);

            // Immediate update for toggle and font selection
            enable.SettingChanged += (sender, args) => ApplyFont(session, enable, path, scale, cssMap, styleId);
            path.SettingChanged += (sender, args) => ApplyFont(session, enable, path, scale, cssMap, styleId);

            // Debounced update for slider scale changes to prevent lag during fast dragging
            CancellationTokenSource cts = null;
            scale.SettingChanged += (sender, args) =>
            {
                if (!enable.Value)
                    return;
                cts?.Cancel();
                cts = new CancellationTokenSource();
                var token = cts.Token;
                Task.Run(async () =>
                {
                    try
                    {
                        await Task.Delay(400, token);
                        if (token.IsCancellationRequested)
                            return;
                        ApplyFont(session, enable, path, scale, cssMap, styleId);
                    }
                    catch (TaskCanceledException) { }
                }, token);
            };
        }

        private static void ApplyFont(IBrowserSession session, ConfigEntry<bool> enable, ConfigEntry<string> path, ConfigEntry<float> scale, Dictionary<string, float> cssMap, string styleId)
        {
            if (session == null)
                return;

            foreach (var kvp in cssMap)
            {
                string cssClass = kvp.Key;
                float finalScale = scale.Value * kvp.Value;
                string fontName = path.Value;

                string script = enable.Value ? $@"
                (function() {{
                    const elements = document.querySelectorAll('{cssClass}');
                    const scale = {finalScale.ToString(System.Globalization.CultureInfo.InvariantCulture)};
                    const fontName = '{fontName}';

                    elements.forEach(el => {{
                        if (el.tagName === 'I' || el.classList.contains('bi') || el.matches('i, .bi, svg, .icon, .material-icons, .device-icon') || el.querySelector('i, .bi, svg, .material-icons, .device-icon')) {{
                            return;
                        }}
                        if (!el.dataset.origFontSize) {{
                            const computed = window.getComputedStyle(el).fontSize;
                            el.dataset.origFontSize = parseFloat(computed) || 16;
                        }}
                        const orig = parseFloat(el.dataset.origFontSize);
                        el.style.setProperty('font-family', fontName, 'important');
                        el.style.setProperty('font-size', (orig * scale) + 'px', 'important');
                    }});
                }})();" : $@"
                (function() {{
                    const elements = document.querySelectorAll('{cssClass}');
                    elements.forEach(el => {{
                        if (el.tagName === 'I' || el.classList.contains('bi') || el.matches('i, .bi, svg, .icon, .material-icons, .device-icon') || el.querySelector('i, .bi, svg, .material-icons, .device-icon')) {{
                            return;
                        }}
                        el.style.removeProperty('font-family');
                        if (el.dataset.origFontSize) {{
                            el.style.setProperty('font-size', el.dataset.origFontSize + 'px', 'important');
                        }}
                    }});
                }})();";

                JsExecutor.Execute(session, script, delayMs: 500, logTag: "PatchWebView");
            }
        }
    }
}
