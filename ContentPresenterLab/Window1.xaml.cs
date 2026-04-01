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
using System.Windows.Shapes;

namespace ContentPresenterLab
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }

        private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("");
        }

        private void Ellipse_OnMouseEnter(object sender, MouseEventArgs e)
        {
            e.Handled = true;
        }

        private void Ellipse_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
        }

        private void Ellipse_OnMouseUp(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            ContentPresenter p = new ContentPresenter();
            p.Tag
        }
    }
}
