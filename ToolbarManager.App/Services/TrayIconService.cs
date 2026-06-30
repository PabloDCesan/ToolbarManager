using System;
using System.Windows.Forms;
using System.Drawing;

namespace ToolbarManager.App.Services
{
    public class TrayIconService : IDisposable
    {
        private readonly NotifyIcon _notifyIcon = new();
        public void Initialize()
        {
            _notifyIcon.Icon = SystemIcons.Application;
            _notifyIcon.Visible = true;

        }

        public void Dispose()
        {
            _notifyIcon.Dispose();
        }

        
        
    }
}
