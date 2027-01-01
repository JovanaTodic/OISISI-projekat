using System.Windows;
using SajamKnjiga.Controller;
using SajamKnjigaWpf.DTO;
using SajamKnjiga.Model;
using static SajamKnjigaWpf.Localization.TranslationSource;

namespace SajamKnjigaWpf.View;

public partial class KnjigaDialog : Window
{
    public KnjigaDTO Knjiga { get; set; }
    private readonly AppControllers _controllers;
    private readonly bool _izmena;
    private readonly List<Autor> _autori = new();

    public KnjigaDialog(AppControllers controllers, KnjigaDTO? zaIzmenu = null)
    {
        InitializeComponent();
        _controllers = controllers;
        _izmena = zaIzmenu != null;
        Knjiga = zaIzmenu?.Clone() ?? new KnjigaDTO();
        cbIzdavac.ItemsSource = controllers.IzdavacController.GetAllIzdavaci();
        DataContext = this;
        Title = _izmena ? T("EditBook") : T("AddBook");
        var postojeca = controllers.KnjigaController.GetAllKnjige().Find(k => k.Id == Knjiga.Id);
        if (postojeca != null) _autori.AddRange(postojeca.Autori);
        OsveziAutora();
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (_controllers.KnjigaController.IsbnPostoji(Knjiga.Isbn, Knjiga.Id))
        {
            MessageBox.Show(this, T("IsbnExists"), Title);
            return;
        }

        if (_autori.Count == 0)
        {
            MessageBox.Show(this, T("NeedAuthor"), Title);
            return;
        }

        if (_izmena)
        {
            _controllers.KnjigaController.Update(Knjiga.ToKnjiga());

            var stariIds = _controllers.KnjigaController.GetAllKnjige()
                .Find(k => k.Id == Knjiga.Id)!.Autori.Select(a => a.Id).ToList();

            // prvo dodaj nove, pa ukloni stare, da knjiga nikad ne ostane bez autora
            foreach (var a in _autori)
                _controllers.KnjigaController.DodajAutora(Knjiga.Id, a.Id);
            foreach (var id in stariIds.Where(id => _autori.All(a => a.Id != id)))
                _controllers.KnjigaController.UkloniAutora(Knjiga.Id, id);
        }
        else
            _controllers.KnjigaController.Add(Knjiga.ToKnjiga(), _autori.Select(a => a.Id).ToList());

        DialogResult = true;
    }

    private void OsveziAutora()
    {
        txtAutor.Text = string.Join(", ", _autori.Select(a => $"{a.Ime} {a.Prezime}"));
        btnDodajAutora.IsEnabled = _autori.Count == 0;
        btnUkloniAutora.IsEnabled = _autori.Count > 0;
    }

    // #dodavanje_autora_na_knjigu (8.24)
    private void DodajAutora_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SelectAutorDialog(_controllers.AutorController) { Owner = this };
        if (dialog.ShowDialog() != true) return;

        var autor = _controllers.AutorController.GetAllAutori().Find(a => a.Id == dialog.IzabraniId);
        if (autor is null) return;
        _autori.Add(autor);
        OsveziAutora();
    }

    // #uklanjanje_autora_sa_knjige (8.25)
    private void UkloniAutora_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show(this, T("AskRemoveAuthor"), T("RemovingAuthor"),
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        _autori.Clear();
        OsveziAutora();
    }
}
