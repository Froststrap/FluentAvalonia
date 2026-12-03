using System.Collections.Specialized;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;

namespace FluentAvalonia.UI.Controls;

/// <summary>
/// A left-docked navigation pane with a fixed list of items, which collapses to icons when closed.
/// </summary>
[TemplatePart(PartMenuItemsHost, typeof(Panel))]
[PseudoClasses(":compact")]
public class FANavigationView : ContentControl
{
    private const string PartMenuItemsHost = "PART_MenuItemsHost";

    public static readonly StyledProperty<bool> IsPaneOpenProperty =
        AvaloniaProperty.Register<FANavigationView, bool>(nameof(IsPaneOpen), true, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<double> OpenPaneLengthProperty =
        AvaloniaProperty.Register<FANavigationView, double>(nameof(OpenPaneLength), 320);

    public static readonly StyledProperty<double> CompactPaneLengthProperty =
        AvaloniaProperty.Register<FANavigationView, double>(nameof(CompactPaneLength), 48);

    public static readonly StyledProperty<object> SelectedItemProperty =
        AvaloniaProperty.Register<FANavigationView, object>(nameof(SelectedItem), defaultBindingMode: BindingMode.TwoWay);

    private readonly AvaloniaList<object> menuItems = [];
    private Panel menuItemsHost;

    public FANavigationView()
    {
        menuItems.CollectionChanged += OnMenuItemsChanged;
    }

    public bool IsPaneOpen
    {
        get => GetValue(IsPaneOpenProperty);
        set => SetValue(IsPaneOpenProperty, value);
    }

    public double OpenPaneLength
    {
        get => GetValue(OpenPaneLengthProperty);
        set => SetValue(OpenPaneLengthProperty, value);
    }

    public double CompactPaneLength
    {
        get => GetValue(CompactPaneLengthProperty);
        set => SetValue(CompactPaneLengthProperty, value);
    }

    public object SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    public IList<object> MenuItems => menuItems;

    public event EventHandler<FANavigationViewItemInvokedEventArgs> ItemInvoked;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        menuItemsHost?.Children.Clear();
        menuItemsHost = e.NameScope.Find<Panel>(PartMenuItemsHost);
        RebuildMenuItems();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SelectedItemProperty)
        {
            UpdateSelection();
        }
        else if (change.Property == IsPaneOpenProperty)
        {
            bool compact = !IsPaneOpen;
            PseudoClasses.Set(":compact", compact);
            foreach (var item in menuItems.OfType<FANavigationViewItem>())
                item.SetCompact(compact);
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Handled || (e.Key != Key.Up && e.Key != Key.Down))
            return;

        var items = menuItems.OfType<FANavigationViewItem>().Where(x => x.IsEffectivelyVisible && x.IsEffectivelyEnabled).ToList();
        int index = items.FindIndex(x => x.IsFocused);
        if (index < 0)
            return;

        index = Math.Clamp(index + (e.Key == Key.Down ? 1 : -1), 0, items.Count - 1);
        items[index].Focus(NavigationMethod.Directional);
        e.Handled = true;
    }

    internal void Invoke(FANavigationViewItem item)
    {
        SelectedItem = item;
        ItemInvoked?.Invoke(this, new FANavigationViewItemInvokedEventArgs(item.Content, item));
    }

    private void OnMenuItemsChanged(object sender, NotifyCollectionChangedEventArgs e) => RebuildMenuItems();

    private void RebuildMenuItems()
    {
        if (menuItemsHost == null)
            return;

        menuItemsHost.Children.Clear();
        foreach (var item in menuItems.OfType<FANavigationViewItem>())
        {
            item.Owner = this;
            item.SetCompact(!IsPaneOpen);
            menuItemsHost.Children.Add(item);
        }

        UpdateSelection();
    }

    private void UpdateSelection()
    {
        foreach (var item in menuItems.OfType<FANavigationViewItem>())
            item.IsSelected = ReferenceEquals(item, SelectedItem);
    }
}
