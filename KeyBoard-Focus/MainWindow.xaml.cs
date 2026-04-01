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
using WpfColorFontDialog;

namespace KeyBoard_Focus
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

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            Console.WriteLine($"{e.RoutedEvent.Name}   {e.Key}");
        }

        private void TextBox_KeyUp(object sender, KeyEventArgs e)
        {
            Console.WriteLine($"{e.RoutedEvent.Name}   {e.Key}");
        }

        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            Console.WriteLine($"{e.RoutedEvent.Name}   {e.Key}");
        }

        private void TextBox_PreviewKeyUp(object sender, KeyEventArgs e)
        {
            Console.WriteLine($"{e.RoutedEvent.Name}   {e.Key}");
        }

        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Console.WriteLine($"{e.RoutedEvent.Name}   {e.Text}");
        }

        private void TextBox_TextInput(object sender, TextCompositionEventArgs e)
        {
            Console.WriteLine($"{e.RoutedEvent.Name}   {e.Text}");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            ColorPicker colorPicker = new ColorPicker();
            colorPicker.


            //We can pass a bool to choose if we preview the font directly in the list of fonts.
            bool previewFontInFontList = true;
            //True to allow user to input arbitrary font sizes. False to only allow predtermined sizes
            bool allowArbitraryFontSizes = true;


            ColorFontDialog dialog = new ColorFontDialog(previewFontInFontList, allowArbitraryFontSizes);
            dialog.Font = FontInfo.GetControlFont(this);

            //Optional custom allowed size range
            dialog.FontSizes = new int[] { 10, 12, 14, 16, 18, 20, 22 };

            if (dialog.ShowDialog() == true)
            {
                FontInfo font = dialog.Font;
                if (font != null)
                {
                    FontInfo.ApplyFont(this, font);
                }
            }
        }
    }
}