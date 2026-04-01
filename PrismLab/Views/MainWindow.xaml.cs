using System.Windows;
using System.Windows.Controls;

namespace PrismLab.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var a = Grid.GetColumn(this);
        }
    }
}
