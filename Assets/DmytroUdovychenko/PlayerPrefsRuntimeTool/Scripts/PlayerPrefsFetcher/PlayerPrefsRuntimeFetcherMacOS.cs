// ====================================================
// PlayerPrefsRuntime Tool - Unity Plugin
// Author: Dmytro Udovychenko
// Contact: https://www.linkedin.com/in/dmytro-udovychenko/
// License: MIT
// © 2025 Dmytro Udovychenko. All rights reserved.
// ====================================================

#if PLAYER_PREFS_RUNTIME_TOOL
#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
using System.Collections.Generic;

namespace DmytroUdovychenko.PlayerPrefsRuntimeTool
{
    /// <summary>
    /// macOS standalone implementation for retrieving PlayerPrefs at runtime.
    /// Uses native macOS APIs via P/Invoke to access PlayerPrefs data.
    /// </summary>
    public class PlayerPrefsRuntimeFetcherMacOS :
        IPlayerPrefsRuntimeFetcher,
        IPlayerPrefsRuntimeFetcherWithStatus
    {
        /// <summary>Returns supported preferences, including readable entries in a partial snapshot.</summary>
        public Dictionary<string, object> GetAllPlayerPrefs()
        {
            PlayerPrefsRuntimeAppleBridge.TryRead(out Dictionary<string, object> prefs);
            return prefs;
        }

        bool IPlayerPrefsRuntimeFetcherWithStatus.TryGetAllPlayerPrefs(out Dictionary<string, object> prefs)
        {
            return PlayerPrefsRuntimeAppleBridge.TryRead(out prefs) && prefs.Count > 0;
        }
    }
}
#endif
#endif
