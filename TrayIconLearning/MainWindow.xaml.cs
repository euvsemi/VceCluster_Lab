using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Hardcodet.Wpf.TaskbarNotification;

namespace TrayIconLearning
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
        {
            (Application.Current as App)!.TaskbarIcon!.ShowBalloonTip("Title", "Message", BalloonIcon.Info);
            (Application.Current as App)!.TaskbarIcon!.ShowBalloonTip("Title", "Message1", BalloonIcon.Error);
            (Application.Current as App)!.TaskbarIcon!.ShowBalloonTip("Title", "Message2", BalloonIcon.Warning);
            (Application.Current as App)!.TaskbarIcon!.ShowBalloonTip("Title", "Message3", BalloonIcon.None);
        }
    }
}