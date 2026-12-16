// ====================================================
// PlayerPrefsRuntime Tool - Unity Plugin
// Author: Dmytro Udovychenko
// Contact: https://www.linkedin.com/in/dmytro-udovychenko/
// License: MIT
// © 2025 Dmytro Udovychenko. All rights reserved.
// ====================================================

#if PLAYER_PREFS_RUNTIME_TOOL
#if UNITY_IOS && !UNITY_EDITOR
using System.Collections.Generic;

namespace DmytroUdovychenko.PlayerPrefsRuntimeTool
{
    /// <summary>
    /// iOS implementation for retrieving PlayerPrefs at runtime.
    /// Uses native iOS APIs via P/Invoke to access UserDefaults.
    /// </summary>
    public class PlayerPrefsRuntimeFetcherIOS :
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
            // A merged UserDefaults domain cannot establish ownership of all keys for DeleteAll.
            prefs = GetAllPlayerPrefs();
            return false;
        }
    }
}
#endif
#endif
