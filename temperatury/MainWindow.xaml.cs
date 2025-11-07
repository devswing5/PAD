using System.Diagnostics.Eventing.Reader;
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

namespace przelicznikTemperatur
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

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void RadioButton_Checked_1(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            float temperatura = float.Parse(Podaj.Text);

            if (Kelwin.IsChecked == true)
            {
                Wynik.Text = (temperatura + 275.15) + "*K";
            }
            else if (Farenhajt.IsChecked == true)
            {
                Wynik.Text = (temperatura * 1.8 + 32) + "*F";
            }
            else
            {
                Wynik.Text = "Wybierz jednostkę do przeliczenia!";
            }

        }
    }
}