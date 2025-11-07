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

namespace kalkulator1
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

        private void ButtonCalculate_Click(object sender, RoutedEventArgs e)
        {
            switch (ComboOperator.Text)
            {
                case "+":
                    ResultText.Text = (float.Parse(TextBoxA.Text) + float.Parse(TextBoxB.Text)).ToString();
                    break;
                case "-":
                    ResultText.Text = (float.Parse(TextBoxA.Text) - float.Parse(TextBoxB.Text)).ToString();
                    break;
                case "*":
                    ResultText.Text = (float.Parse(TextBoxA.Text) * float.Parse(TextBoxB.Text)).ToString();
                    break;
                case "/":
                    ResultText.Text = (float.Parse(TextBoxA.Text) / float.Parse(TextBoxB.Text)).ToString();
                    break;
                
            }
        }
    }
}