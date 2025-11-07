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
using System.IO;
using Microsoft.Win32; //Konieczne aby otwierac eksplorator

namespace zaspisDoPliku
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

        private void ZapiszText(object sender, RoutedEventArgs e)
        {
            string tekst = WpiszTekst.Text;
            File.AppendAllText("log.txt", tekst);
            MessageBox.Show("Zapisano do pliku w katalogu projektu o nawiskie log.txt");
        }

        private void OdczytajText(object sender, RoutedEventArgs e)
        {

            OpenFileDialog openFileDialog = new OpenFileDialog();
            //OpenFileDialog.Filter = "Pliki tekstowe (*.txt)|*txt|Wszystkie pliki (*.*)|*.*";

            if (openFileDialog.ShowDialog() == true)
            {
                string sciezkaPliku = openFileDialog.FileName;
                string zawartosc = File.ReadAllText(sciezkaPliku);

                txtZawartosc.Text = zawartosc;
            }
        }
    }



}