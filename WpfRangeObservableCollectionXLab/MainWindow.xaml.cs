using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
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
using CodingNinja.Wpf.ObjectModel;

namespace WpfRangeObservableCollectionXLab
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public WpfObservableRangeCollection<Product> ObservableProducts = new WpfObservableRangeCollection<Product>()
        {
            new Product(){Name = "11"},
            new Product(){Name = "22"},
            new Product(){Name = "33"},
        };

        public MainWindow()
        {
            InitializeComponent();

            ListBox.ItemsSource = ObservableProducts;

            ObservableProducts.CollectionChanged += (sender, args) =>
            {
                if (args.Action == NotifyCollectionChangedAction.Add)
                {

                    var items = args.NewItems;
                }
                else if (args.Action == NotifyCollectionChangedAction.Reset)
                {
                    ;
                }
                else
                {
                    ;
                }
            };
        }

        private void ButtonClick_OnClick(object sender, RoutedEventArgs e)
        {
            List<Product> products = new List<Product>();
            products.Add(new Product()
            {
                Name = "张三",
            });
            products.Add(new Product()
            {
                Name = "王二",
            });
            ObservableProducts.AddRange(products);

            ObservableProducts.RemoveAll((elem)=>true);
        }
    }

    public class Product
    {
        public string Name { get; set; }
    }
}
