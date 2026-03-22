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

namespace WpfTaskManager
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // tlacitko pro pridani ukolu
        private void btnPridat_Click(object sender, RoutedEventArgs e)
        {
            // kontrola jestli uzivatel neco napsal a vybral prioritu
            if (string.IsNullOrWhiteSpace(txtUkol.Text) || cbPriorita.SelectedItem == null)
            {
                MessageBox.Show("Musíš napsat název úkolu a vybrat prioritu!");
                return;
            }

            // ziskani vstupu z vyberu
            ComboBoxItem vybranaPolozka = (ComboBoxItem)cbPriorita.SelectedItem;
            string priorita = vybranaPolozka.Content.ToString() ?? string.Empty;

            // vytvoreni nove polozky pro seznam
            ListBoxItem novaPolozka = new ListBoxItem();
            novaPolozka.Content = txtUkol.Text.Trim() + " (" + priorita + ")";
            novaPolozka.Padding = new Thickness(5);

            // rozhodnuti o barve pozadi podle vybrane priority
            if (priorita == "Vysoká")
            {
                novaPolozka.Background = Brushes.Red;
            }
            else if (priorita == "Střední")
            {
                novaPolozka.Background = Brushes.Orange;
            }
            else
            {
                novaPolozka.Background = Brushes.Green;
            }

            // pridani nove polozky do seznamu
            lbSeznam.Items.Add(novaPolozka);

            // vycisti se policka pro dalsi ukol
            txtUkol.Clear();
            cbPriorita.SelectedIndex = -1;
        }

        // tlacitko se aktivuje jen kdyz na neco v seznamu klikneme
        private void lbSeznam_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnHotovo.IsEnabled = lbSeznam.SelectedItem != null;
        }

        // Tato metoda v kódu chyběla, ale v XAML byla vyžadována:
        private void cbPriorita_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        // smazani vybraneho ukolu
        private void btnHotovo_Click(object sender, RoutedEventArgs e)
        {
            lbSeznam.Items.Remove(lbSeznam.SelectedItem);
            btnHotovo.IsEnabled = false;
        }

        // smazani vsech ukolu a reset pozadi
        private void btnSmazatVse_Click(object sender, RoutedEventArgs e)
        {
            lbSeznam.Items.Clear();
            btnHotovo.IsEnabled = false;
        }
    }
}