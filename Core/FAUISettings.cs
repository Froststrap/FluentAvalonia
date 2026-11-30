using System;
using System.Runtime.CompilerServices;
using FluentAvalonia.Interop;

namespace FluentAvalonia.Core;

/// <summary>
/// Provides settings related to the behavior of UI elements, like animation, etc.
/// </summary>
public class FAUISettings
{
    static FAUISettings()
    {
        s_Instance = new FAUISettings();
    }

    /// <summary>
    /// Checks whether animations are enabled or have been disabled
    /// </summary>
    public static bool AreAnimationsEnabled()
    {
        return s_Instance._areAnimationsEnabled;
    }

    private static readonly FAUISettings s_Instance;
    private bool _areAnimationsEnabled = true;
    private bool _useTabViewDragReorderPreview = true;
}
