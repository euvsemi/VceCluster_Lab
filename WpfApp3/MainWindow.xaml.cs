using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using Xceed.Wpf.Toolkit.PropertyGrid;

namespace WpfApp3
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        public static ObservableCollection<Student> Students { get; set; } = new ObservableCollection<Student>(
        )
        {
            new Student()
            {
                Age = "张三"
            },
            new Student()
            {
                Age = "李四"
            },
            new Student()
            {
                Age = "王二"
            },
            new Student()
            {
                Age = "孙武"
            }
        };

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
        {
            var listBoxItem = listBox.ItemContainerGenerator.ContainerFromIndex(1);
            var c = (listBoxItem as ListBoxItem).Content;
            var cc = (listBoxItem as ListBoxItem).DataContext;
        }
    }


    public class Student
    {
        public string Age { get; set; }
    }

    public class Emoloyee
    {
        public string Salary { get; set; }
    }
}
