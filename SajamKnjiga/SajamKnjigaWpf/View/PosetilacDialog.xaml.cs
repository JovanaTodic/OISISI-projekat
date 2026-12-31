using System.Windows;
using SajamKnjiga.Controller;
using SajamKnjiga.Model;
using SajamKnjigaWpf.DTO;
using static SajamKnjigaWpf.Localization.TranslationSource;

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

        cbStatus.ItemsSource = Enum.GetValues<StatusPosetioca>()
            .Select(v => new { Vrednost = v, Tekst = v == StatusPosetioca.Vip ? "VIP" : T("Regular") }).ToList();
        cbStatus.DisplayMemberPath = "Tekst";
        cbStatus.SelectedValuePath = "Vrednost";
        cbStatus.SelectedValue = Posetilac.Status;
        dpDatumRodjenja.DisplayDateEnd = DateTime.Today;
        Title = _izmena ? T("EditVisitor") : T("AddVisitor");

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
        txtProsecnaOcena.Text = $"{T("AvgRating")}: {prosek:0.00}";
        txtPotroseno.Text = $"{T("Spent")}: {kupovine.Sum(k => k.Cena):0.00} RSD";
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (cbStatus.SelectedValue is StatusPosetioca s)
            Posetilac.Status = s;

        Posetilac? rezultat = _izmena
            ? _controllers.PosetilacController.Update(Posetilac.ToPosetilac())
            : _controllers.PosetilacController.Add(Posetilac.ToPosetilac());
        if (rezultat is null)
        {
            MessageBox.Show(this, T("CardExists"), T("Error"), MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        DialogResult = true;
    }

    private void PonistiKupovinu_Click(object sender, RoutedEventArgs e)
    {
        if (dgKupljene.SelectedItem is not KupljenaRed selected)
        {
            MessageBox.Show(this, T("PickPurchase"), T("CancelPurchase"));
            return;
        }
        if (MessageBox.Show(this, T("AskCancelPurchase"), T("CancelPurchase"),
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
            MessageBox.Show(this, T("PickBook"), T("BookPurchase"));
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
            MessageBox.Show(this, T("PurchaseFailed"), T("Error"));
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
            MessageBox.Show(this, T("PickBookRemove"), T("RemovingBook"));
            return;
        }
        if (MessageBox.Show(this, T("AskRemoveWish"), T("RemovingBook"),
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        _controllers.PosetilacController.UkloniIzListeZelja(Posetilac.Id, knjigaId);
        OsveziZelje();
    }

    private record KupljenaRed(int Id, int KnjigaId, string Isbn, string Naziv, DateTime Datum, int Ocena, decimal Cena);
}
