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
    public class MyLabel : Label
    {
        // Using a DependencyProperty as the backing store for MyTemplateSelector.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MyTemplateSelectorProperty =
            DependencyProperty.Register(nameof(MyTemplateSelector), typeof(DataTemplateSelector), typeof(MyLabel), new PropertyMetadata(null));

        // Using a DependencyProperty as the backing store for My.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MyProperty =
            DependencyProperty.Register(nameof(My), typeof(object), typeof(MyLabel), new PropertyMetadata(null));

        // Using a DependencyProperty as the backing store for MyStringFormat.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MyStringFormatProperty =
            DependencyProperty.Register(nameof(MyStringFormat), typeof(string), typeof(MyLabel), new PropertyMetadata(null));

        // Using a DependencyProperty as the backing store for MyTemplate.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MyTemplateProperty =
            DependencyProperty.Register(nameof(MyTemplate), typeof(object), typeof(MyLabel), new PropertyMetadata(null));

        public DataTemplateSelector MyTemplateSelector
        {
            get => (DataTemplateSelector)GetValue(MyTemplateSelectorProperty);
            set => SetValue(MyTemplateSelectorProperty, value);
        }

        public object My
        {
            get => (object)GetValue(MyProperty);
            set => SetValue(MyProperty, value);
        }
        public string MyStringFormat
        {
            get => (string)GetValue(MyStringFormatProperty);
            set => SetValue(MyStringFormatProperty, value);
        }
        public object MyTemplate
        {
            get => (object)GetValue(MyTemplateProperty);
            set => SetValue(MyTemplateProperty, value);
        }
    }

    public class MyDataTemplateSelector : DataTemplateSelector
    {
        public DataTemplate BoolDataTemplate { get; set; }
        public DataTemplate NumericalDataTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is bool)
            {
                return BoolDataTemplate;
            }

            if (item is decimal)
            {
                return NumericalDataTemplate;
            }
            throw new InvalidOperationException();
        }
    }

    /// <summary>
    /// Interaction logic for Window3.xaml
    /// </summary>
    public partial class Window3 : Window
    {
        public Window3()
        {
            InitializeComponent();
        }

        private void Window3_OnLoaded(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(ContentPresenter.DataContext.ToString());
        }
    }
}