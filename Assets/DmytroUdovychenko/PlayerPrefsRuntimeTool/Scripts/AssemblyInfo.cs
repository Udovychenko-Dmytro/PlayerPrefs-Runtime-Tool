// ====================================================
// PlayerPrefsRuntime Tool - Unity Plugin
// Author: Dmytro Udovychenko
// Contact: https://www.linkedin.com/in/dmytro-udovychenko/
// License: MIT
// © 2025 Dmytro Udovychenko. All rights reserved.
// ====================================================

#if PLAYER_PREFS_RUNTIME_TOOL
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("PlayerPrefsRuntime.Tests")]
[assembly: InternalsVisibleTo("PlayerPrefsRuntime.PlayModeTests")]
[assembly: InternalsVisibleTo("PlayerPrefsRuntime.Editor")]
#endif
