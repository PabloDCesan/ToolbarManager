
using System.Windows;
using ToolbarManager.App.Services;

namespace ToolbarManager.App
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        private readonly TrayIconService _trayIconService = new();
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            _trayIconService.Initialize();

        }
    }

}
