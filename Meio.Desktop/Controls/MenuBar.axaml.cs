using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Media;
using Meio.desktop.Models;

namespace Meio.desktop.Controls;

public partial class MenuBar : UserControl
{
    public MenuBar()
    {
        InitializeComponent();
    }

    public ObservableCollection<PlaylistCardModel> DummyPlaylistCards { get; set; } =
    [
        new(new SolidColorBrush(Colors.Red)),
        new(new SolidColorBrush(Colors.DarkGoldenrod)),
        new(new SolidColorBrush(Colors.DodgerBlue)),
        new(new SolidColorBrush(Colors.LawnGreen)),
        new(new SolidColorBrush(Colors.DarkGoldenrod)),
        new(new SolidColorBrush(Colors.LightPink)),
        new(new SolidColorBrush(Colors.DarkGoldenrod)),
        new(new SolidColorBrush(Colors.AntiqueWhite))
    ];
}