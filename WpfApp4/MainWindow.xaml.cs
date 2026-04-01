using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Shapes;
using Microsoft.Windows.Shell;
using Xceed.Wpf.Toolkit;
using Xceed.Wpf.Toolkit.Chromes;

namespace WpfApp4
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            BusyIndicator busyIndicator = new BusyIndicator();

            Ellipse dEllipse = new Ellipse();
        }
    }

    internal class Person
    {
        public string Name { get; set; }
    }

    internal class MyClass : Button
    {
    }
}