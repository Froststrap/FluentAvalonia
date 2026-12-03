#nullable enable
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Media.TextFormatting;

namespace FluentAvalonia.UI.Controls;

public class FAToggleSwitchTrack : Decorator
{
    public static readonly StyledProperty<IBrush?> TrackFillProperty =
        AvaloniaProperty.Register<FAToggleSwitchTrack, IBrush?>(nameof(TrackFill));

    public static readonly StyledProperty<IBrush?> TrackStrokeProperty =
        AvaloniaProperty.Register<FAToggleSwitchTrack, IBrush?>(nameof(TrackStroke));

    public static readonly StyledProperty<Thickness> TrackStrokeThicknessProperty =
        AvaloniaProperty.Register<FAToggleSwitchTrack, Thickness>(nameof(TrackStrokeThickness));

    public static readonly StyledProperty<IBrush?> KnobFillProperty =
        AvaloniaProperty.Register<FAToggleSwitchTrack, IBrush?>(nameof(KnobFill));

    public static readonly StyledProperty<double> KnobWidthProperty =
        AvaloniaProperty.Register<FAToggleSwitchTrack, double>(nameof(KnobWidth), 12);

    public static readonly StyledProperty<double> KnobHeightProperty =
        AvaloniaProperty.Register<FAToggleSwitchTrack, double>(nameof(KnobHeight), 12);

    public static readonly StyledProperty<object?> LabelProperty =
        AvaloniaProperty.Register<FAToggleSwitchTrack, object?>(nameof(Label));

    private const double TrackWidth = 40;
    private const double TrackHeight = 20;
    private const double LabelSpacing = 12;

    private TextLayout? labelLayout;
    private IPen? strokePen;
    private Control? knob;

    static FAToggleSwitchTrack()
    {
        AffectsRender<FAToggleSwitchTrack>(TrackFillProperty, TrackStrokeProperty, TrackStrokeThicknessProperty,
            KnobFillProperty, KnobWidthProperty, KnobHeightProperty);
        AffectsMeasure<FAToggleSwitchTrack>(LabelProperty);
    }

    public IBrush? TrackFill
    {
        get => GetValue(TrackFillProperty);
        set => SetValue(TrackFillProperty, value);
    }

    public IBrush? TrackStroke
    {
        get => GetValue(TrackStrokeProperty);
        set => SetValue(TrackStrokeProperty, value);
    }

    public Thickness TrackStrokeThickness
    {
        get => GetValue(TrackStrokeThicknessProperty);
        set => SetValue(TrackStrokeThicknessProperty, value);
    }

    public IBrush? KnobFill
    {
        get => GetValue(KnobFillProperty);
        set => SetValue(KnobFillProperty, value);
    }

    public double KnobWidth
    {
        get => GetValue(KnobWidthProperty);
        set => SetValue(KnobWidthProperty, value);
    }

    public double KnobHeight
    {
        get => GetValue(KnobHeightProperty);
        set => SetValue(KnobHeightProperty, value);
    }

    public object? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == TrackStrokeProperty || change.Property == TrackStrokeThicknessProperty)
        {
            strokePen = null;
        }
        else if (change.Property == LabelProperty
            || change.Property == TextElement.ForegroundProperty
            || change.Property == TextElement.FontFamilyProperty
            || change.Property == TextElement.FontSizeProperty
            || change.Property == TextElement.FontWeightProperty
            || change.Property == TextElement.FontStyleProperty)
        {
            labelLayout = null;
            InvalidateMeasure();
            InvalidateVisual();
        }
    }

    private TextLayout? GetLabelLayout()
    {
        if (labelLayout != null)
            return labelLayout;

        string? text = Label switch
        {
            null => null,
            string s => s,
            IFormattable f => f.ToString(null, CultureInfo.CurrentCulture),
            _ => Label.ToString()
        };

        if (string.IsNullOrEmpty(text))
            return null;

        var typeface = new Typeface(
            GetValue(TextElement.FontFamilyProperty),
            GetValue(TextElement.FontStyleProperty),
            GetValue(TextElement.FontWeightProperty));

        labelLayout = new TextLayout(text, typeface, GetValue(TextElement.FontSizeProperty),
            GetValue(TextElement.ForegroundProperty));
        return labelLayout;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        Child?.Measure(new Size(TrackHeight, TrackHeight));

        var label = GetLabelLayout();
        return label == null
            ? new Size(TrackWidth + LabelSpacing, TrackHeight)
            : new Size(TrackWidth + LabelSpacing + label.WidthIncludingTrailingWhitespace, Math.Max(TrackHeight, label.Height));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        Child?.Arrange(new Rect(0, (finalSize.Height - TrackHeight) / 2, TrackHeight, TrackHeight));

        var movingKnob = (Child as Panel)?.Children.FirstOrDefault();
        if (!ReferenceEquals(movingKnob, knob))
        {
            if (knob != null)
                knob.PropertyChanged -= OnKnobPropertyChanged;
            knob = movingKnob;
            if (knob != null)
                knob.PropertyChanged += OnKnobPropertyChanged;
        }

        return finalSize;
    }

    private void OnKnobPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == BoundsProperty)
            InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        double top = (Bounds.Height - TrackHeight) / 2;
        double stroke = TrackStrokeThickness.Left;
        var track = new Rect(0, top, TrackWidth, TrackHeight).Deflate(stroke / 2);
        double radius = track.Height / 2;

        if (stroke > 0 && TrackStroke != null)
            strokePen ??= new ImmutablePen(TrackStroke.ToImmutable(), stroke);
        else
            strokePen = null;

        context.DrawRectangle(TrackFill, strokePen, track, radius, radius);

        if (Child != null && knob != null)
        {
            var knobBounds = knob.Bounds.Translate(Child.Bounds.Position);
            context.DrawEllipse(KnobFill, null, knobBounds.Center, KnobWidth / 2, KnobHeight / 2);
        }

        if (GetLabelLayout() is { } label)
            label.Draw(context, new Point(TrackWidth + LabelSpacing, (Bounds.Height - label.Height) / 2));
    }
}
