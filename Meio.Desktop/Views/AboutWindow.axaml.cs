using System.Reflection;
using Avalonia.Controls;

namespace Meio.desktop.Views;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        LoadAssemblyMetadata();
    }


    private void LoadAssemblyMetadata()
    {
        var assembly = Assembly.GetExecutingAssembly();

        var infoVersion = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "";
        var parts = infoVersion.Split('+', 2);

        var text = $"v{parts[0]}";

        if (parts.Length >= 1 || (!string.IsNullOrEmpty(parts[1]) && parts[1].Length > 7))
            text += $"+{parts[1][..7]}";

        VersionText.Text = text;
        VersionText.IsVisible = true;
    }
}