using System;
using System.IO;
using System.Windows;

namespace AutosProjekt
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void BtnMentes_Click(object sender, RoutedEventArgs e)
        {
            int evjarat;
            int aktualisEv = DateTime.Now.Year;

            if (!int.TryParse(tbEvjarat.Text, out evjarat))
            {
                MessageBox.Show("Az évjáratnak számnak kell lennie!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (evjarat > aktualisEv)
            {
                MessageBox.Show($"Az évjárat nem lehet több mint {aktualisEv}!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            int ar;
            if (!int.TryParse(tbAr.Text, out ar))
            {
                MessageBox.Show("Az árnak számnak kell lennie!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ar < 100000 || ar > 1000000000)
            {
                MessageBox.Show("Az árnak 100 000 és 1 000 000 000 Ft között kell lennie!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string path = "autok.txt";

            string adat = $"{tbMarka.Text};{tbTipus.Text};{tbSzin.Text};{tbEvjarat.Text};{tbAllapot.Text};{tbAr.Text}";
            File.AppendAllText(path, adat + Environment.NewLine);

            MessageBox.Show("Sikeres mentés!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}