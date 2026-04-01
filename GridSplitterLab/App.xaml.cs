using System.Configuration;
using System.Data;
using System.Windows;
using System.Windows.Input;

namespace GridSplitterLab
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void UIElement_OnPreviewMouseMove(object sender, MouseEventArgs e)
        {
            e.Handled = false;
        }

        private void UIElement_OnMouseMove(object sender, MouseEventArgs e)
        {
            e.Handled = false;
        }

        private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
        {
            e.Handled = false;
        }

        private void UIElement_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = false;
        }
    }

}
