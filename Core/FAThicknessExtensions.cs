using Avalonia;

namespace FluentAvalonia.Core;

/// <summary>
/// Extension methods for an Avaloina <see cref="Thickness"/>
/// </summary>
public static class FAThicknessExtensions
{
    /// <summary>
    /// Retrieves the total vertical thickness (top + bottom)
    /// </summary>
    public static double Vertical(this Thickness t)
    {
        return t.Top + t.Bottom;
    }
}
