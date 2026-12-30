using System.Windows;
using SajamKnjiga.Controller;
using SajamKnjiga.Model;
using SajamKnjigaWpf.DTO;

namespace SajamKnjigaWpf.View;

public partial class PosetilacDialog : Window
{
    public PosetilacDTO Posetilac { get; set; }
    private readonly AppControllers _controllers;
    private readonly bool _izmena;

    public PosetilacDialog(AppControllers controllers, PosetilacDTO? zaIzmenu = null)
    {
        InitializeComponent();
        _controllers = controllers;
        _izmena = zaIzmenu != null;
        Posetilac = zaIzmenu?.Clone() ?? new PosetilacDTO();
        DataContext = this;

        cbStatus.ItemsSource = Enum.GetValues(typeof(StatusPosetioca));
        cbStatus.SelectedItem = Posetilac.Status;
        dpDatumRodjenja.DisplayDateEnd = DateTime.Today;
        Title = _izmena ? "Izmena posetioca" : "Dodavanje posetioca";

        tabKupljene.Visibility = _izmena ? Visibility.Visible : Visibility.Collapsed;
        tabZelje.Visibility = _izmena ? Visibility.Visible : Visibility.Collapsed;
        if (_izmena)
        {
            OsveziKupljene();
            OsveziZelje();
        }
    }

    private void OsveziKupljene()
    {
        var kupovine = _controllers.KupovinaController.GetAllKupovine()
            .Where(k => k.PosetilacId == Posetilac.Id)
            .Select(k => new KupljenaRed(k.Id, k.KnjigaId, k.Knjiga?.Isbn ?? "", k.Knjiga?.Naziv ?? "",
                                         k.DatumKupovine, k.Ocena, k.Knjiga?.Cena ?? 0))
            .ToList();
        dgKupljene.ItemsSource = kupovine;
        double prosek = kupovine.Count > 0 ? kupovine.Average(k => k.Ocena) : 0;
        txtProsecnaOcena.Text = $"Prosečna ocena: {prosek:0.00}";
        txtPotroseno.Text = $"Potrošeno: {kupovine.Sum(k => k.Cena):0.00} RSD";
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (cbStatus.SelectedItem is StatusPosetioca s)
            Posetilac.Status = s;

        Posetilac? rezultat = _izmena
            ? _controllers.PosetilacController.Update(Posetilac.ToPosetilac())
            : _controllers.PosetilacController.Add(Posetilac.ToPosetilac());
        if (rezultat is null)
        {
            MessageBox.Show(this, "Broj članske karte već postoji.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        DialogResult = true;
    }

    private void PonistiKupovinu_Click(object sender, RoutedEventArgs e)
    {
        if (dgKupljene.SelectedItem is not KupljenaRed selected)
        {
            MessageBox.Show(this, "Izaberite kupovinu koju želite da poništite.", "Poništi kupovinu");
            return;
        }
        if (MessageBox.Show(this, "Da li ste sigurni da želite da poništite kupovinu?", "Poništi kupovinu",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        _controllers.KupovinaController.Delete(selected.Id);
        // poništena kupovina prelazi na listu želja
        _controllers.PosetilacController.DodajUListuZelja(Posetilac.Id, selected.KnjigaId);
        OsveziZelje();
        OsveziKupljene();
    }

    // #upis_kupovine
    private void DodajKupovina_Click(object sender, RoutedEventArgs e)
    {
        if (dgZelje.SelectedValue is not int knjigaId)
        {
            MessageBox.Show(this, "Izaberite knjigu.", "Kupovina knjige");
            return;
        }
        var knjiga = _controllers.KnjigaController.GetAllKnjige().Find(k => k.Id == knjigaId);
        if (knjiga is null) return;

        var dialog = new KupovinaDialog(new KupovinaDTO
        {
            PosetilacId = Posetilac.Id,
            KnjigaId = knjiga.Id,
            Isbn = knjiga.Isbn,
            Naziv = knjiga.Naziv
        })
        { Owner = this };
        if (dialog.ShowDialog() != true) return;

        if (_controllers.KupovinaController.Add(dialog.Kupovina.ToKupovina()) is null)
        {
            MessageBox.Show(this, "Kupovina nije upisana.", "Greška");
            return;
        }
        _controllers.PosetilacController.UkloniIzListeZelja(Posetilac.Id, knjigaId);
        OsveziZelje();
        OsveziKupljene();
    }

    private SajamKnjiga.Model.Posetilac? TrenutniPosetilac()
    {
        return _controllers.PosetilacController.GetAllPosetioci().Find(p => p.Id == Posetilac.Id);
    }

    private void OsveziZelje()
    {
        dgZelje.ItemsSource = TrenutniPosetilac()?.ListaZelja.Select(k => new
        {
            k.Id, k.Isbn, k.Naziv,
            Autor = string.Join(", ", k.Autori.Select(a => $"{a.Ime} {a.Prezime}")),
            Izdavac = k.Izdavac?.Naziv ?? "",
            k.Cena
        }).ToList();
    }

    private void DodajZelju_Click(object sender, RoutedEventArgs e)
    {
        var p = TrenutniPosetilac();
        if (p is null) return;
        var kupljene = _controllers.KupovinaController.GetAllKupovine().Where(k => k.PosetilacId == p.Id).Select(k => k.KnjigaId).ToList();
        var dostupne = _controllers.KnjigaController.GetAllKnjige()
            .Where(k => !kupljene.Contains(k.Id) && !p.ListaZelja.Contains(k)).ToList();
        SelectKnjigaDialog dlg = new SelectKnjigaDialog(dostupne) { Owner = this };
        if (dlg.ShowDialog() == true)
        {
            _controllers.PosetilacController.DodajUListuZelja(p.Id, dlg.IzabraniId);
            OsveziZelje();
        }
    }

    private void ObrisiZelju_Click(object sender, RoutedEventArgs e)
    {
        if (dgZelje.SelectedValue is not int knjigaId)
        {
            MessageBox.Show(this, "Izaberite knjigu koju želite da uklonite.", "Uklanjanje knjige");
            return;
        }
        if (MessageBox.Show(this, "Da li ste sigurni da želite da uklonite knjigu iz liste želja?", "Uklanjanje knjige",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        _controllers.PosetilacController.UkloniIzListeZelja(Posetilac.Id, knjigaId);
        OsveziZelje();
    }

    private record KupljenaRed(int Id, int KnjigaId, string Isbn, string Naziv, DateTime Datum, int Ocena, decimal Cena);
}
