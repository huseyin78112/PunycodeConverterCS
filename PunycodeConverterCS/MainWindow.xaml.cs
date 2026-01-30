using System.Globalization;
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

namespace PunycodeConverterCS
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
        IdnMapping mapping = new IdnMapping();
        private void tbInputDomain_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                string ascii = mapping.GetAscii(tbInputDomain.Text);
                tbAscii.Text = "Ascii: " + ascii;
                tbDisplay.Text = "Display: " + mapping.GetUnicode(ascii);
            }
            catch
            {
                try
                {
                    tbAscii.Text = "Ascii: Invalid Domain Name";
                    tbDisplay.Text = "Display: Invalid Domain Name";
                }
                catch { }
            }
        }
    }
}