namespace FluentAvalonia.UI.Controls;

/// <summary>
/// Provides event data for the NavigationViewItem.ItemCollapsed event.
/// </summary>
public class FANavigationViewItemCollapsedEventArgs : EventArgs
{
    public FANavigationViewItemCollapsedEventArgs(FANavigationView navigationView)
    {
        _navigationView = navigationView;
    }

    /// <summary>
    /// Gets the container of the object that was collapsed in the NavigationViewItem.ItemCollapsed event.
    /// </summary>
    public FANavigationViewItemBase CollapsedItemContainer { get; internal set; }
    private FANavigationView _navigationView;
}
