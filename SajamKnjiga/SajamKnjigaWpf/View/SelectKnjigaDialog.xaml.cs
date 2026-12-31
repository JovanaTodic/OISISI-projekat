using System.Windows;
using SajamKnjiga.Model;
using static SajamKnjigaWpf.Localization.TranslationSource;

namespace SajamKnjigaWpf.View;

public partial class SelectKnjigaDialog : Window
{
    public int IzabraniId { get; private set; }

    public SelectKnjigaDialog(List<Knjiga> knjige)
    {
        InitializeComponent();
        lbKnjige.ItemsSource = knjige.Select(k => new { k.Id, Tekst = $"{k.Isbn} {k.Naziv}" }).ToList();
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (lbKnjige.SelectedValue is not int id)
        {
            MessageBox.Show(this, T("PickBook"), T("AddBook"));
            return;
        }
        IzabraniId = id;
        DialogResult = true;
    }
}
