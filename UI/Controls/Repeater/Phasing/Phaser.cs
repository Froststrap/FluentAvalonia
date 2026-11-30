using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using FluentAvalonia.Core;

namespace FluentAvalonia.UI.Controls;

internal class Phaser
{
    public Phaser(FAItemsRepeater owner)
    {
        _owner = owner;
        // ItemsRepeater is not fully constructed yet. Don't interact with it.
    }

    public void StopPhasing(Control element, VirtualizationInfo virtInfo)
    {
        // We no longer store the phase information on VirtualizationInfo because we handle it differently
        virtInfo.UpdatePhasingInfo(null /*data*/);
    }

    private readonly FAItemsRepeater _owner;
}
