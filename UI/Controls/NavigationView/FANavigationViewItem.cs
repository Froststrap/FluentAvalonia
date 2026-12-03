using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Input;

namespace FluentAvalonia.UI.Controls;

[PseudoClasses(":selected", ":pressed", ":compact")]
public class FANavigationViewItem : ContentControl
{
    public static readonly StyledProperty<object> IconProperty =
        AvaloniaProperty.Register<FANavigationViewItem, object>(nameof(Icon));

    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<FANavigationViewItem, bool>(nameof(IsSelected));

    private bool isPressed;

    static FANavigationViewItem()
    {
        FocusableProperty.OverrideDefaultValue<FANavigationViewItem>(true);
    }

    public object Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    internal FANavigationView Owner { get; set; }

    internal void SetCompact(bool compact) => PseudoClasses.Set(":compact", compact);

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsSelectedProperty)
            PseudoClasses.Set(":selected", IsSelected);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        SetPressed(true);
        e.Handled = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        if (!isPressed)
            return;

        SetPressed(false);
        e.Handled = true;

        if (new Rect(Bounds.Size).Contains(e.GetPosition(this)))
            Owner?.Invoke(this);
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        SetPressed(false);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Handled || (e.Key != Key.Enter && e.Key != Key.Space))
            return;

        Owner?.Invoke(this);
        e.Handled = true;
    }

    private void SetPressed(bool pressed)
    {
        isPressed = pressed;
        PseudoClasses.Set(":pressed", pressed);
    }
}
