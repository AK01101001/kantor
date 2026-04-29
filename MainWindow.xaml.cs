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

namespace Kantor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        float przelicznik = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Oblicz(object sender, RoutedEventArgs e)
        {
            if (kwota.Text!=""&&int.TryParse(kwota.Text,out int Kwota))
            {
                wynik.Text = (Kwota*przelicznik).ToString();
            }
            else
            {
                MessageBox.Show("Podaj poprawną liczbę!", "Uwaga", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Euro_Click(object sender, RoutedEventArgs e)
        {
            
            Ustaw(4.24f,"euro.png");

        }

        private void Dolar_Click(object sender, RoutedEventArgs e)
        {

            Ustaw(3.63f, "dolar.png");

        }

        private void Funt_Click(object sender, RoutedEventArgs e)
        {
            Ustaw(4.83f, "funt.png");
        }
        void Ustaw(float Kurs, string Obraz)
        {
            przelicznik = Kurs;
            licz.IsEnabled = true;
            kurs.Text = Kurs.ToString();
            obraz.Source = new BitmapImage(new Uri(Obraz, UriKind.Relative));
        }
    }
}