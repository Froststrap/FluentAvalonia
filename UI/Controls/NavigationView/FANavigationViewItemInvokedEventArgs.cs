namespace FluentAvalonia.UI.Controls;

public class FANavigationViewItemInvokedEventArgs(object invokedItem, FANavigationViewItem invokedItemContainer) : EventArgs
{
    public object InvokedItem { get; } = invokedItem;

    public FANavigationViewItem InvokedItemContainer { get; } = invokedItemContainer;
}
