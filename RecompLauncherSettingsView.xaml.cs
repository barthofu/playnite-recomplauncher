using Playnite.SDK;
using System.Windows;
using System.Windows.Controls;

namespace RecompLauncherLibrary
{
    public partial class RecompLauncherSettingsView : UserControl
    {
        private readonly IPlayniteAPI playniteApi;

        public RecompLauncherSettingsView(IPlayniteAPI playniteApi)
        {
            this.playniteApi = playniteApi;
            InitializeComponent();
        }

        private RecompLauncherSettingsViewModel ViewModel => DataContext as RecompLauncherSettingsViewModel;

        private void BrowseDataDir_Click(object sender, RoutedEventArgs e)
        {
            var selected = playniteApi.Dialogs.SelectFolder();
            if (!string.IsNullOrWhiteSpace(selected) && ViewModel?.Settings != null)
            {
                ViewModel.Settings.DataDirectory = selected;
            }
        }

        private void BrowseExe_Click(object sender, RoutedEventArgs e)
        {
            var selected = playniteApi.Dialogs.SelectFile("Exécutable RecompLauncher|recomplauncher.exe;*.exe");
            if (!string.IsNullOrWhiteSpace(selected) && ViewModel?.Settings != null)
            {
                ViewModel.Settings.LauncherExecutable = selected;
            }
        }
    }
}
