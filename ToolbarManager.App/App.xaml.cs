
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
            _trayIconService.ExitRequested += OnExitRequested;
            _trayIconService.Initialize();

        }

        protected override void OnExit(ExitEventArgs e)
        {
            _trayIconService.Dispose();

            base.OnExit(e);
        }

        private void OnExitRequested(object? sender, EventArgs e)
        {
            Current.Shutdown();
        }

    }

}
