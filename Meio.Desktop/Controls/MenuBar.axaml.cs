using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using CommunityToolkit.Mvvm.Input;
using Meio.desktop.Interfaces.Services;
using Meio.desktop.Models;
using Meio.desktop.Views;

namespace Meio.desktop.Controls;

public partial class MenuBar : UserControl
{
    private INavigationService? _navigationService; // BAD

    public MenuBar()
    {
        InitializeComponent();
        DataContext = this;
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

    public void Initialize(INavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    [RelayCommand]
    private static void Quit()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
        }
    }

    [RelayCommand]
    private void OpenHome()
    {
        _navigationService?.Navigate<HomeView>();
    }

    [RelayCommand]
    private void OpenPlaylist()
    {
        _navigationService?.Navigate<Views.PlaylistView>();
    }

    [RelayCommand]
    private void OpenSettings()
    {
        _navigationService?.Navigate<SettingsView>();
    }

    [RelayCommand]
    private async Task OpenAbout()
    {
        if (TopLevel.GetTopLevel(this) is not Window owner)
            return;

        var aboutDialog = new AboutWindow();
        await aboutDialog.ShowDialog<bool>(owner);
    }
}