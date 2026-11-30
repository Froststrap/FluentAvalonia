namespace FluentAvalonia.UI.Controls;

/// <summary>
/// Provides event data for the NavigationViewItem.ItemExpanding event.
/// </summary>
public class FANavigationViewItemExpandingEventArgs : EventArgs
{
    public FANavigationViewItemExpandingEventArgs(FANavigationView navigationView)
    {
        _navigationView = navigationView;
    }

    /// <summary>
    /// Gets the container of the expanding item after a NavigationViewItem.Expanding event.
    /// </summary>
    public FANavigationViewItemBase ExpandingItemContainer { get; internal set; }

    private FANavigationView _navigationView;
}
