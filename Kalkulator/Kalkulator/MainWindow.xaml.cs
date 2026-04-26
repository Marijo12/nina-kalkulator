using System;
using System.Collections.Generic;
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

namespace Kalkulator
{
    public partial class MainWindow : Window
    {
        double prviBroj;
        string operacija;
        bool noviBroj = true;

        public MainWindow()
        {
            InitializeComponent();
        }

        // BROJEVI 0-9
        private void Broj_Click(object sender, RoutedEventArgs e)
        {
            Button dugme = (Button)sender;

            if (txtPrikaz.Text == "0" || noviBroj)
                txtPrikaz.Text = dugme.Content.ToString();
            else
                txtPrikaz.Text += dugme.Content.ToString();

            noviBroj = false;
        }

        // OPERACIJE
        private void Operacija_Click(object sender, RoutedEventArgs e)
        {
            Button dugme = (Button)sender;

            double.TryParse(txtPrikaz.Text, out prviBroj);
            operacija = dugme.Content.ToString();
            noviBroj = true;
        }

        // JEDNAKO
        private void Jednako_Click(object sender, RoutedEventArgs e)
        {
            double drugiBroj;
            double rezultat = 0;

            if (!double.TryParse(txtPrikaz.Text, out drugiBroj))
            {
                txtPrikaz.Text = "Greška";
                return;
            }

            if (operacija == "+")
                rezultat = prviBroj + drugiBroj;

            else if (operacija == "-")
                rezultat = prviBroj - drugiBroj;

            else if (operacija == "*")
                rezultat = prviBroj * drugiBroj;

            else if (operacija == "/")
            {
                if (drugiBroj == 0)
                {
                    txtPrikaz.Text = "Dijeljenje sa nulom";
                    return;
                }

                rezultat = prviBroj / drugiBroj;
            }

            txtPrikaz.Text = rezultat.ToString();
            prviBroj = rezultat;
            noviBroj = true;
        }

        // C
        private void Obrisi_Click(object sender, RoutedEventArgs e)
        {
            txtPrikaz.Text = "0";
            prviBroj = 0;
            operacija = "";
            noviBroj = true;
        }

        // ZAREZ 
        private void Tacka_Click(object sender, RoutedEventArgs e)
        {
            if (!txtPrikaz.Text.Contains(","))
                txtPrikaz.Text += ",";
        }
    }
}
