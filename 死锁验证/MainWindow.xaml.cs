using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO.Ports;
using System.Threading;

namespace 死锁验证
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private SerialPort port;
        public MainWindow()
        {
            InitializeComponent();

            port = new SerialPort();
            port.PortName = "COM1";
            port.BaudRate = 9600;
            port.Parity = Parity.None;
            port.StopBits = StopBits.One;

            port.DataReceived += (sender, args) =>
            {
                while (true)
                {
                    Thread.Sleep(10000);
                    break;
                }
            };

            port.Open();
        }

        private void ButtonClose_OnClick(object sender, RoutedEventArgs e)
        {
            port.Close();
            MessageBox.Show("Closed");
        }
    }
}
