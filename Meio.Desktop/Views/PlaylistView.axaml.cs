using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Meio.desktop.Models;

namespace Meio.desktop.Views;

public partial class PlaylistView : UserControl
{
    public PlaylistView()
    {
        InitializeComponent();
        DataContext = this;
    }

    public ObservableCollection<PlaylistSingleEntryModel> DummySinglesList { get; set; } =
    [
        new("1", new SolidColorBrush(Colors.IndianRed), "Nirvana", "3:04"),
        new("2", new SolidColorBrush(Colors.CornflowerBlue), "Get Away", "4:57"),
        new("3", new SolidColorBrush(Colors.YellowGreen), "Only love for myself", "4:50"),
        new("4", new SolidColorBrush(Colors.DarkSlateBlue), "please revere me, my purpose eludes me", "10:09"),
        new("5", new SolidColorBrush(Colors.Yellow), "Don't you run from me", "2:54"),
        new("6", new SolidColorBrush(Colors.Orange), "Koï", "1:36"),
        new("7", new SolidColorBrush(Colors.Green), "novulent", "2:02"),
        new("8", new SolidColorBrush(Colors.DarkGoldenrod), "TACTIC", "3:21"),
        new("9", new SolidColorBrush(Colors.LightPink), "505", "0:56"),
        new("10", new SolidColorBrush(Colors.DarkSeaGreen), "Numb", "3:00")
    ];

    private void BannerPlaylistPlayButton_OnClick(object? sender, RoutedEventArgs e)
    {
    }

    private void BannerPlaylistLikeButton_OnClick(object? sender, RoutedEventArgs e)
    {
    }

    private void BannerPlaylistShuffleButton_OnClick(object? sender, RoutedEventArgs e)
    {
    }

    private void BannerPlaylistMenuButton_OnClick(object? sender, RoutedEventArgs e)
    {
    }
}