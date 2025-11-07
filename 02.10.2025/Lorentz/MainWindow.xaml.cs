using System;
using System.Windows;
using System.IO;

namespace Lorentz
{
    public partial class MainWindow : Window
    {
        const double c = 299_792_458; // prędkość światła w m/s

        public MainWindow()
        {
            InitializeComponent();
        }

        private void oblicz_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Wartość wpisana traktujemy jako "skalę" od 0 do 30000
                // 15000 oznacza 50% prędkości światła
                double input = double.Parse(szybkosc.Text);
                double scale = input / 30000.0; // 0–1
                double v = scale * c;

                double L0 = double.Parse(dlugosc.Text);

                if (scale >= 1)
                {
                    wynik.Text = "Za duża prędkość!";
                    return;
                }

                double factor = Math.Sqrt(1 - (v * v) / (c * c));
                double L = L0 * factor;
                string tekst = $"Prędkość: {input} (skala {scale:F3})\nDługość początkowa: {L0}\nDługość skrócona: {L:F6}";
                File.AppendAllText("log.txt", tekst);
                MessageBox.Show("Zapisano do pliku w katalogu projektu o nawiskie log.txt");

                wynik.Text = $"{L:F6}";
            }
            catch
            {
                wynik.Text = "Błąd danych!";
            }
        }
    }
}
