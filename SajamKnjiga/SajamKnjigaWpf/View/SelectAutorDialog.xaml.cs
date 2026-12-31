using System.Windows;
using SajamKnjiga.Controller;
using static SajamKnjigaWpf.Localization.TranslationSource;

namespace SajamKnjigaWpf.View;

public partial class SelectAutorDialog : Window
{
    public int IzabraniId { get; private set; }

    public SelectAutorDialog(AutorController autorController)
    {
        InitializeComponent();
        lbAutori.ItemsSource = autorController.GetAllAutori()
            .Select(a => new { a.Id, Tekst = $"{a.Ime} {a.Prezime}" }).ToList();
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (lbAutori.SelectedValue is not int id)
        {
            MessageBox.Show(this, T("PickAuthor"), T("ChooseAuthor"));
            return;
        }
        IzabraniId = id;
        DialogResult = true;
    }
}
