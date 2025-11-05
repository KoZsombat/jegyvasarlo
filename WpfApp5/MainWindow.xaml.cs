using System;
using System.IO;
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

namespace WpfApp5;

public partial class MainWindow : Window
{
    const string FAJL = "vasarlasok.txt";
    int utolsoOsszeg = 0;
    string utolsoEloadas = "";
    int utolsoJegyek = 0;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void btnSzamol_Click(object sender, RoutedEventArgs e)
    {
        lblHiba.Content = "";
        lblOsszeg.Text = "";
        btnVasarlas.IsEnabled = false;

        string nev = txtNev.Text.Trim();
        string email = txtEmail.Text.Trim();
        string? eloadas = (cmbEloadas.SelectedItem as ComboBoxItem)?.Content.ToString();
        int eloadasAr = int.TryParse((cmbEloadas.SelectedItem as ComboBoxItem)?.Tag.ToString(), out int result) ? result : 0;
        string jegySzoveg = txtJegyek.Text.Trim();

        if (string.IsNullOrEmpty(nev) || string.IsNullOrEmpty(email) || eloadas == null || string.IsNullOrEmpty(jegySzoveg))
        {
            lblHiba.Content = "Minden mezőt ki kell tölteni!";
            return;
        }

        if (!int.TryParse(jegySzoveg, out int jegyek))
        {
            lblHiba.Content = "A jegyek száma csak szám lehet!";
            return;
        }

        if (jegyek <= 0 || jegyek > 10)
        {
            lblHiba.Content = "1 és 10 közötti jegyszám adható meg!";
            return;
        }

        int ar = eloadasAr;
        int osszeg = jegyek * ar;

        lblOsszeg.Text = $"Fizetendő: {osszeg} Ft";
        btnVasarlas.IsEnabled = true;

        utolsoOsszeg = osszeg;
        utolsoEloadas = eloadas;
        utolsoJegyek = jegyek;
    }

    private void btnVasarlas_Click(object sender, RoutedEventArgs e)
    {
        string nev = txtNev.Text.Trim();
        string email = txtEmail.Text.Trim();

        if (utolsoOsszeg == 0)
        {
            MessageBox.Show("Előbb számolja ki az összeget!", "Figyelmeztetés");
            return;
        }

        string sor = $"{nev};{email};{utolsoEloadas};{utolsoJegyek};{utolsoOsszeg}";
        File.AppendAllText(FAJL, sor + Environment.NewLine, Encoding.UTF8);

        MessageBox.Show($"Sikeres vásárlás!\nFizetendő: {utolsoOsszeg} Ft", "Jegyvásárlás");

        txtNev.Clear();
        txtEmail.Clear();
        txtJegyek.Clear();
        cmbEloadas.SelectedIndex = -1;
        lblOsszeg.Text = "";
        btnVasarlas.IsEnabled = false;
    }

    private void btnBetoltes_Click(object sender, RoutedEventArgs e)
    {
        lstVasarlasok.Items.Clear();

        if (!File.Exists(FAJL))
        {
            MessageBox.Show("Nincs mentett vásárlás.", "Információ");
            return;
        }

        string[] sorok = File.ReadAllLines(FAJL, Encoding.UTF8);
        int osszesen = 0;

        foreach (string sor in sorok)
        {
            lstVasarlasok.Items.Add(sor);
            string[] adat = sor.Split(';');
            if (adat.Length == 5 && int.TryParse(adat[4], out int penz))
                osszesen += penz;
        }

        lstVasarlasok.Items.Add($"--- Összesen: {osszesen} Ft ---");
    }
}