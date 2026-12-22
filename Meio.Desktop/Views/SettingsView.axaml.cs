using Avalonia.Controls;

namespace Meio.desktop.Views;

public partial class SettingsView : UserControl
{
    public SettingsView()
    {
        InitializeComponent();

        DataContext = this;
    }
}