using System.Windows;
using System.Windows.Controls;

namespace ContentPresenterLab
{
    public class GasFlowMeter : Control
    {
        // Using a DependencyProperty as the backing store for FlowRate.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty FlowRateProperty =
            DependencyProperty.Register(nameof(FlowRate), typeof(object), typeof(GasFlowMeter), new PropertyMetadata(null));

        // Using a DependencyProperty as the backing store for FlowRateStringFormat.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty FlowRateStringFormatProperty =
            DependencyProperty.Register(nameof(FlowRateStringFormat), typeof(string), typeof(GasFlowMeter), new PropertyMetadata(null));

        // Using a DependencyProperty as the backing store for FlowRateStringFormat.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty FlowRateTemplateProperty =
            DependencyProperty.Register(nameof(FlowRateTemplate), typeof(DataTemplate), typeof(GasFlowMeter), new PropertyMetadata(null));

        // Using a DependencyProperty as the backing store for FlowRateStringFormat.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty FlowRateTemplateSelectorProperty =
            DependencyProperty.Register(nameof(FlowRateTemplateSelector), typeof(DataTemplateSelector), typeof(GasFlowMeter), new PropertyMetadata(null));

        public object FlowRate
        {
            get => (object)GetValue(FlowRateProperty);
            set => SetValue(FlowRateProperty, value);
        }

        public string FlowRateStringFormat
        {
            get => (string)GetValue(FlowRateStringFormatProperty);
            set => SetValue(FlowRateStringFormatProperty, value);
        }
        public DataTemplate FlowRateTemplate
        {
            get => (DataTemplate)GetValue(FlowRateTemplateProperty);
            set => SetValue(FlowRateStringFormatProperty, value);
        }
        public DataTemplateSelector FlowRateTemplateSelector
        {
            get => (DataTemplateSelector)GetValue(FlowRateTemplateSelectorProperty);
            set => SetValue(FlowRateStringFormatProperty, value);
        }
    }

    /// <summary>
    /// Interaction logic for Window4.xaml
    /// </summary>
    public partial class Window4 : Window
    {
        public Window4()
        {
            InitializeComponent();
        }
    }
}