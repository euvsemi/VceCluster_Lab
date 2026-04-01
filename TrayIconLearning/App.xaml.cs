using System.Configuration;
using System.Data;
using System.Windows;
using Hardcodet.Wpf.TaskbarNotification;

namespace TrayIconLearning
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public TaskbarIcon? TaskbarIcon { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            TaskbarIcon = new TrayIconView();
            TaskbarIcon.DataContext = new TrayIconViewModel();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);
            TaskbarIcon?.Dispose();
        }
    }
}