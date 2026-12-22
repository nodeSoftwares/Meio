using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Meio.desktop.Controls.PlaylistView;

public partial class PlaylistSingleEntry : UserControl
{
    public static readonly StyledProperty<string> TrackIndexProperty =
        AvaloniaProperty.Register<PlaylistSingleEntry, string>(nameof(TrackIndex));

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<PlaylistSingleEntry, string>(nameof(Title));

    public static readonly StyledProperty<string> DurationProperty =
        AvaloniaProperty.Register<PlaylistSingleEntry, string>(nameof(Duration));

    public static readonly StyledProperty<Brush> CoverProperty =
        AvaloniaProperty.Register<PlaylistSingleEntry, Brush>(nameof(Cover));

    public static readonly StyledProperty<float> IndexColumnWidthProperty =
        AvaloniaProperty.Register<PlaylistSingleEntry, float>(nameof(IndexColumnWidth));

    public static readonly StyledProperty<float> TitleColumnWidthProperty =
        AvaloniaProperty.Register<PlaylistSingleEntry, float>(nameof(TitleColumnWidth));

    public static readonly StyledProperty<float> DurationColumnWidthProperty =
        AvaloniaProperty.Register<PlaylistSingleEntry, float>(nameof(DurationColumnWidth));

    public PlaylistSingleEntry()
    {
        InitializeComponent();
    }

    public string TrackIndex
    {
        get => GetValue(TrackIndexProperty);
        set => SetValue(TrackIndexProperty, value);
    }

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Duration
    {
        get => GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    public Brush Cover
    {
        get => GetValue(CoverProperty);
        set => SetValue(CoverProperty, value);
    }

    public float IndexColumnWidth
    {
        get => GetValue(IndexColumnWidthProperty);
        set => SetValue(IndexColumnWidthProperty, value);
    }

    public float TitleColumnWidth
    {
        get => GetValue(TitleColumnWidthProperty);
        set => SetValue(TitleColumnWidthProperty, value);
    }

    public float DurationColumnWidth
    {
        get => GetValue(DurationColumnWidthProperty);
        set => SetValue(DurationColumnWidthProperty, value);
    }
}