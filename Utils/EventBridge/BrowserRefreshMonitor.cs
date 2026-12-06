using HarmonyLib;
using System;
using System.Collections;
using System.Reflection;
using XSOverlay.Browser;
using XSOverlay.Overlays.Content.Browser;

namespace xsoverlay_font_changer.Utils.EventBridge
{
    [HarmonyPatch]
    internal class BrowserRefreshMonitor
    {
        private static bool isInitialized = false;

        public static event Action<string, BrowserOverlay, IBrowserSession> PageLoaded;

        [HarmonyPatch("XSOverlay.App.OverlayWorkspace", "PrepareStartup")]
        [HarmonyPostfix]
        public static void InitWorkspaceEvents(object __instance)
        {
            if (isInitialized)
                return;
            isInitialized = true;

            try
            {
                EventInfo navEvent = AccessTools.Event(__instance.GetType(), "NavigationChanged");
                if (navEvent != null)
                {
                    MethodInfo handlerMethod = typeof(BrowserRefreshMonitor).GetMethod(nameof(HandleNavigationChanged), BindingFlags.NonPublic | BindingFlags.Static);
                    MethodInfo addMethod = navEvent.GetAddMethod(true);
                    if (handlerMethod != null && addMethod != null)
                    {
                        Delegate handler = Delegate.CreateDelegate(navEvent.EventHandlerType, handlerMethod);
                        addMethod.Invoke(__instance, [handler]);
                        Logger.Info("Successfully subscribed to OverlayWorkspace.NavigationChanged event.");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Failed subscribing to NavigationChanged event");
            }
        }

        [HarmonyPatch("XSOverlay.App.OverlayWorkspace", "OpenPage")]
        [HarmonyPostfix]
        public static void OnOpenPage(string name, BrowserOverlay __result)
        {
            if (__result?.Browser is IBrowserSession session)
                PageLoaded?.Invoke(name, __result, session);
        }

        private static void HandleNavigationChanged(string sender, NavigationState navigation)
        {
            if (navigation.Loading)
                return; // Wait until page finishes loading / refreshing

            try
            {
                object workspace = XSOverlayHelper.Workspace;
                if (workspace == null)
                    return;
                Type wsType = workspace.GetType();

                FieldInfo viewsField = AccessTools.Field(wsType, "views");
                if (viewsField?.GetValue(workspace) is IDictionary viewsDict)
                {
                    foreach (DictionaryEntry entry in viewsDict)
                    {
                        if (entry.Key is string name && entry.Value is BrowserOverlay overlay && overlay.Browser is IBrowserSession session)
                        {
                            if (string.Equals(name, sender, StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(session.Address, navigation.Url, StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(session.Navigation.Url, navigation.Url, StringComparison.OrdinalIgnoreCase))
                            {
                                PageLoaded?.Invoke(name, overlay, session);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "HandleNavigationChanged error");
            }
        }
    }
}
