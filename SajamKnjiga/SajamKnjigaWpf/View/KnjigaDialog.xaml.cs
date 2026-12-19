using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Controller;
using SajamKnjiga.Model;
using SajamKnjigaWpf.DTO;

namespace SajamKnjigaWpf.View;

// #dodavanje_knjige, #izmena_knjige (+ izbor autora, 8.24/8.25)
public partial class KnjigaDialog : Window
{
    public KnjigaDTO Knjiga { get; set; }
    private readonly AppControllers _controllers;
    private readonly bool _izmena;
    private readonly List<int> _pocetniAutori = new();
    private readonly List<int> _autori = new();

    public KnjigaDialog(AppControllers controllers, KnjigaDTO? zaIzmenu = null)
    {
        InitializeComponent();
        _controllers = controllers;
        _izmena = zaIzmenu != null;
        Knjiga = zaIzmenu?.Clone() ?? new KnjigaDTO();
        DataContext = this;
        Title = _izmena ? "Izmena knjige" : "Dodavanje knjige";

        cbIzdavac.ItemsSource = controllers.IzdavacController.GetAllIzdavaci();
        if (Knjiga.IzdavacId > 0) cbIzdavac.SelectedValue = Knjiga.IzdavacId;

        if (_izmena)
        {
            Knjiga? k = controllers.KnjigaController.GetAllKnjige().Find(x => x.Id == Knjiga.Id);
            if (k != null)
            {
                _autori.AddRange(k.Autori.Select(a => a.Id));
                _pocetniAutori.AddRange(_autori);
            }
        }
        Knjiga.PropertyChanged += (_, _) => AzurirajDugme();
        OsveziAutora();
    }

    private void Izdavac_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (cbIzdavac.SelectedValue is int id && Knjiga != null) Knjiga.IzdavacId = id;
    }

    private void AzurirajDugme()
    {
        btnPotvrdi.IsEnabled = Knjiga.IsValid && _autori.Count > 0;
    }

    private void OsveziAutora()
    {
        txtAutor.Text = string.Join(", ", _autori
            .Select(id => _controllers.AutorController.GetAllAutori().Find(a => a.Id == id))
            .OfType<Autor>().Select(a => $"{a.Ime} {a.Prezime}"));
        btnPlus.IsEnabled = _autori.Count == 0;
        btnMinus.IsEnabled = _autori.Count > 0;
        AzurirajDugme();
    }

    private void DodajAutora_Click(object sender, RoutedEventArgs e)
    {
        SelectAutorDialog dlg = new SelectAutorDialog(_controllers.AutorController) { Owner = this };
        if (dlg.ShowDialog() == true && dlg.IzabraniId > 0)
        {
            _autori.Add(dlg.IzabraniId);
            OsveziAutora();
        }
    }

    private void UkloniAutora_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show(this, "Da li ste sigurni da želite da uklonite autora?", "Ukloni autora",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        _autori.Clear();
        OsveziAutora();
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        Knjiga knjiga = Knjiga.ToKnjiga();
        if (_izmena)
        {
            if (_controllers.KnjigaController.Update(knjiga) is null)
            {
                MessageBox.Show(this, "ISBN već postoji.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            // prvo dodaj nove autore, pa tek onda ukloni stare (knjiga mora uvek imati bar jednog)
            foreach (int id in _autori.Except(_pocetniAutori))
                _controllers.KnjigaController.DodajAutora(Knjiga.Id, id);
            foreach (int id in _pocetniAutori.Except(_autori))
                _controllers.KnjigaController.UkloniAutora(Knjiga.Id, id);
        }
        else if (_controllers.KnjigaController.Add(knjiga, _autori) is null)
        {
            MessageBox.Show(this, "ISBN već postoji.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        DialogResult = true;
    }
}
