using System;
using System.Windows.Forms;
using System.Drawing;

namespace ToolbarManager.App.Services
{
    public class TrayIconService : IDisposable
    {
        private NotifyIcon? _notifyIcon;
        private ContextMenuStrip? _contextMenu;
        public event EventHandler? ExitRequested;
        public void Initialize()
        {
            if (_notifyIcon != null)
            { 
                return;
            }
            _notifyIcon = new NotifyIcon();
            
            _notifyIcon.Icon = SystemIcons.Application;
            CreateContextMenu();
            _notifyIcon.ContextMenuStrip = _contextMenu;
            _notifyIcon.Visible = true;

        }

        public void Dispose()
        {
            _notifyIcon?.Dispose();
        }

        private void CreateContextMenu()
        {

            _contextMenu = new ContextMenuStrip();

            _contextMenu.Items.Add("Salir", null, OnExitClicked);

        }

        

        private void OnExitClicked(object? sender, EventArgs e)
        {
            ExitRequested?.Invoke(this, EventArgs.Empty);

        }
    }
}
