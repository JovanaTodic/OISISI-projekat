using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Controller;
using SajamKnjiga.Model;
using SajamKnjigaWpf.DTO;
using static SajamKnjigaWpf.Localization.TranslationSource;

namespace SajamKnjigaWpf.View;

public partial class IzdavaciWindow : Window
{
    private readonly AppControllers _controllers;

    public IzdavaciWindow(AppControllers controllers)
    {
        InitializeComponent();
        _controllers = controllers;
        OsveziIzdavace();
    }

    private Izdavac? IzabraniIzdavac()
    {
        if (dgIzdavaci.SelectedItem is not IzdavacDTO dto) return null;
        return _controllers.IzdavacController.GetAllIzdavaci().Find(i => i.Id == dto.Id);
    }

    private void OsveziIzdavace(int izabraniId = 0)
    {
        List<IzdavacDTO> lista = _controllers.IzdavacController.GetAllIzdavaci()
            .Select(i => new IzdavacDTO(i))
            .ToList();
        dgIzdavaci.ItemsSource = lista;
        dgIzdavaci.SelectedItem = lista.Find(i => i.Id == izabraniId);
    }

    private void Izdavaci_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        txtPretraga.Clear();
        dgKnjige.ItemsSource = IzabraniIzdavac()?.Knjige.ToList();
        PrikaziAutore();
    }

    // #izdavac_autori: svi autori knjiga izabranog izdavaca, svaki jednom
    private void PrikaziAutore()
    {
        IEnumerable<Autor> autori = IzabraniIzdavac()?.Autori ?? Enumerable.Empty<Autor>();

        // jedna rec: prezime; dve reci: prezime, ime
        string[] delovi = txtPretraga.Text.Split(',',
            StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (delovi.Length > 0)
            autori = autori.Where(a => a.Prezime.Contains(delovi[0], StringComparison.OrdinalIgnoreCase));
        if (delovi.Length > 1)
            autori = autori.Where(a => a.Ime.Contains(delovi[1], StringComparison.OrdinalIgnoreCase));

        dgAutori.ItemsSource = autori.Select(a => new
        {
            a.Id,
            a.Ime,
            a.Prezime,
            a.DatumRodjenja,
            Adresa = a.Adresa is null ? "" : $"{a.Adresa.Ulica} {a.Adresa.Broj}, {a.Adresa.Grad}, {a.Adresa.Drzava}",
            a.Telefon,
            a.Email,
            a.GodineIskustva
        }).ToList();
    }

    private void Pretrazi_Click(object sender, RoutedEventArgs e) => PrikaziAutore();

    // #postavljanje_sefa_izdavaca
    private void PostaviSefa_Click(object sender, RoutedEventArgs e)
    {
        Izdavac? izdavac = IzabraniIzdavac();
        dynamic? autor = dgAutori.SelectedItem;
        if (izdavac is null || autor is null)
        {
            MessageBox.Show(this, T("PickPublisherAuthor"), T("PublisherHead"),
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        int autorId = autor.Id;
        if (!_controllers.IzdavacController.PostaviSefa(izdavac.Id, autorId))
        {
            MessageBox.Show(this, string.Format(T("HeadExperience"), Izdavac.MinGodinaIskustvaSefa),
                T("Error"), MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        OsveziIzdavace(izdavac.Id);
    }
}
