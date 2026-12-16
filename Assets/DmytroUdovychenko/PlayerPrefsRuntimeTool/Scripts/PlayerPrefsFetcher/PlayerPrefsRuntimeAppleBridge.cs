// ====================================================
// PlayerPrefsRuntime Tool - Unity Plugin
// Author: Dmytro Udovychenko
// Contact: https://www.linkedin.com/in/dmytro-udovychenko/
// License: MIT
// © 2025 Dmytro Udovychenko. All rights reserved.
// ====================================================

#if PLAYER_PREFS_RUNTIME_TOOL && (UNITY_IOS || UNITY_STANDALONE_OSX) && !UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace DmytroUdovychenko.PlayerPrefsRuntimeTool
{
    internal static class PlayerPrefsRuntimeAppleBridge
    {
        [DllImport("__Internal")]
        private static extern IntPtr GetPlayerPrefsJSONWithStatus(out int complete);

        [DllImport("__Internal")]
        private static extern void FreeMemory(IntPtr ptr);

        internal static bool TryRead(out Dictionary<string, object> prefs)
        {
            prefs = new Dictionary<string, object>();
            try
            {
                IntPtr pointer = GetPlayerPrefsJSONWithStatus(out int complete);
                if (pointer == IntPtr.Zero)
                {
                    Debug.LogWarning("[PlayerPrefsRuntime] Native preferences could not be read.");
                    return false;
                }

                string json;
                try
                {
                    json = Marshal.PtrToStringAnsi(pointer);
                }
                finally
                {
                    FreeMemory(pointer);
                }

                Dictionary<string, object> raw = PlayerPrefsRuntimeJsonHelper.ReadPreferences(json);
                prefs = PlayerPrefsRuntimeJsonHelper.NormalizeDictionary(raw, out bool normalized);
                return complete == 1 && normalized;
            }
            catch (Exception exception)
            {
                Debug.LogError($"[PlayerPrefsRuntime] Failed to read native preferences ({exception.GetType().Name}).");
                return false;
            }
        }
    }
}
#endif
