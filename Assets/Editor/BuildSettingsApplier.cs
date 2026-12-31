using System.Reflection;
using UnityEditor;
using UnityEngine;

// Applies build settings that are not reliably serialized in
// ProjectSettings.asset for Unity 2019.4 (WebGL decompression fallback,
// needed so the WebGL build runs on GitHub Pages without
// Content-Encoding headers). Uses reflection so it still compiles if
// the API does not exist in this Unity version.
[InitializeOnLoad]
public static class BuildSettingsApplier
{
    static BuildSettingsApplier()
    {
        try
        {
            var webGlType = typeof(PlayerSettings).GetNestedType("WebGL");
            if (webGlType != null)
            {
                var prop = webGlType.GetProperty("decompressionFallback",
                    BindingFlags.Public | BindingFlags.Static);
                if (prop != null && prop.CanWrite)
                {
                    prop.SetValue(null, true, null);
                    Debug.Log("[BuildSettingsApplier] WebGL decompressionFallback = true");
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("[BuildSettingsApplier] Could not set decompressionFallback: " + e.Message);
        }
    }
}
