using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using LucideAvalonia;
using LucideAvalonia.Enum;

namespace FluentAvalonia.UI.Controls;

/// <summary>
/// Lightweight Cut/Copy/Paste context flyout for <see cref="TextBox"/> and
/// <see cref="SelectableTextBlock"/>. Replaces FATextCommandBarFlyout so the
/// whole CommandBar/CommandBarFlyout stack doesn't need to be shipped.
/// </summary>
public class FATextContextFlyout : MenuFlyout
{
    protected override void OnOpening(System.ComponentModel.CancelEventArgs args)
    {
        Items.Clear();

        var hotkeys = Avalonia.Application.Current?.PlatformSettings?.HotkeyConfiguration;

        switch (Target)
        {
            case TextBox tb:
                bool editable = !tb.IsReadOnly;
                bool masked = tb.PasswordChar != default && !tb.RevealPassword;

                if (editable && !masked)
                    Add("Cut", LucideIconNames.Scissors, hotkeys?.Cut, tb.CanCut, tb.Cut);
                if (!masked)
                    Add("Copy", LucideIconNames.Copy, hotkeys?.Copy, tb.CanCopy, tb.Copy);
                if (editable)
                    Add("Paste", LucideIconNames.ClipboardPaste, hotkeys?.Paste, tb.CanPaste, tb.Paste);
                if (editable && (tb.CanUndo || tb.CanRedo))
                {
                    Items.Add(new Separator());
                    Add("Undo", LucideIconNames.Undo2, hotkeys?.Undo, tb.CanUndo, tb.Undo);
                    Add("Redo", LucideIconNames.Redo2, hotkeys?.Redo, tb.CanRedo, tb.Redo);
                }
                Items.Add(new Separator());
                Add("Select All", LucideIconNames.TextCursorInput, hotkeys?.SelectAll, !string.IsNullOrEmpty(tb.Text), tb.SelectAll);
                break;

            case SelectableTextBlock stb:
                Add("Copy", LucideIconNames.Copy, hotkeys?.Copy, stb.SelectionStart != stb.SelectionEnd, stb.Copy);
                Add("Select All", LucideIconNames.TextCursorInput, hotkeys?.SelectAll, true, stb.SelectAll);
                break;

            default:
                args.Cancel = true;
                return;
        }

        base.OnOpening(args);
    }

    private void Add(string header, LucideIconNames symbol, List<KeyGesture> gestures, bool enabled, Action execute)
    {
        var icon = new Lucide { Icon = symbol, Width = 16, Height = 16 };
        icon.Bind(Lucide.StrokeBrushProperty, icon.GetObservable(Lucide.ForegroundProperty));

        var item = new MenuItem
        {
            Header = header,
            Icon = icon,
            InputGesture = gestures is { Count: > 0 } ? gestures[0] : null,
            IsEnabled = enabled,
        };
        item.Click += (_, _) => execute();
        Items.Add(item);
    }
}
