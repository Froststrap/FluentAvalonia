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
        if (_pendingElements == null)
            return;

        // We need to remove the element from the pending elements list. We cannot just change the phase to -1
        // since it will get updated when the element gets recycled.
        for (int i = _pendingElements.Count - 1; i >= 0; i--)
        {
            if (_pendingElements[i].Element == element)
            {
                _pendingElements.RemoveAt(i);
                // Because of the way we do this compared to WinUI, its possible to have multiple entries in 
                // _pendingElements with the same control - so we can't break here, we must search
                //break;
            }
        }

        // We no longer store the phase information on VirtualizationInfo because we handle it differently
        virtInfo.UpdatePhasingInfo(null /*data*/);
    }

    private readonly FAItemsRepeater _owner;
    private List<ElementInfo> _pendingElements;

    private readonly struct ElementInfo
    {
        public ElementInfo(Control element, int phase, TypedEventHandler<FAItemsRepeater, FAContainerContentChangingEventArgs> callback,
            VirtualizationInfo virtInfo)
        {
            Element = element;
            VirtInfo = virtInfo;
            Phase = phase;
            LastArrangeBounds = virtInfo.ArrangeBounds;
            Callback = callback;
        }

        public Control Element { get; }

        public int Phase { get; }

        public Rect LastArrangeBounds { get; }

        public TypedEventHandler<FAItemsRepeater, FAContainerContentChangingEventArgs> Callback { get; }

        public VirtualizationInfo VirtInfo { get; }
    }
}
