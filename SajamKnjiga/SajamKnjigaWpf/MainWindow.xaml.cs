using SajamKnjiga.Controller;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;
using SajamKnjigaWpf.DTO;
using SajamKnjigaWpf.View;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using static SajamKnjigaWpf.Localization.TranslationSource;

namespace SajamKnjigaWpf;

public partial class MainWindow : Window, IObserver
{
    private int _stranaAutori = 1;

    private int _stranaKnjige = 1;
    public ObservableCollection<PosetilacDTO> Posetioci { get; set; }
    public ObservableCollection<AutorDTO> Autori { get; set; }
    public ObservableCollection<KnjigaDTO> Knjige { get; set; }

    public PosetilacDTO? SelectedPosetilac { get; set; }
    public AutorDTO? SelectedAutor { get; set; }
    public KnjigaDTO? SelectedKnjiga { get; set; }

    private readonly AppControllers _controllers;
    private readonly DispatcherTimer _clockTimer;

    public MainWindow()
    {
        InitializeComponent();

        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;

        Posetioci = new ObservableCollection<PosetilacDTO>();
        Autori = new ObservableCollection<AutorDTO>();
        Knjige = new ObservableCollection<KnjigaDTO>();
        DataContext = this;

        _controllers = new AppControllers();
        _controllers.PosetilacController.Subscribe(this);
        _controllers.AutorController.Subscribe(this);
        _controllers.KnjigaController.Subscribe(this);

        // 8.8 #status_bar: sat u realnom vremenu
        UpdateClock();
        _clockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _clockTimer.Tick += (_, _) => UpdateClock();
        _clockTimer.Start();

        Localization.TranslationSource.Instance.PropertyChanged += (_, _) =>
        {
            Update();
            UpdateStatusBar();
        };

        Update();
        UpdateStatusBar();
    }

    private void UpdateClock()
    {
        txtStatusClock.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.");
    }

    private void UpdateStatusBar()
    {
        if (txtStatusApp == null || tabControl == null) return;
        string tabNaziv = tabControl.SelectedItem switch
        {
            TabItem t when t == tabPosetioci => T("Visitors"),
            TabItem t when t == tabAutori => T("Authors"),
            TabItem t when t == tabKnjige => T("Books"),
            _ => ""
        };
        txtStatusApp.Text = $"{T("AppName")} - {tabNaziv}";
    }

    private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.Source is TabControl)
            UpdateStatusBar();
    }

    public void Update()
    {
        Posetioci.Clear();
        foreach (Posetilac p in _controllers.PosetilacController.GetAllPosetioci())
            Posetioci.Add(new PosetilacDTO(p));

        PrikaziAutore();

        PrikaziKnjige();
    }

    // ---------- Menu Bar (8.6) ----------
    private void Save_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        MessageBox.Show(T("Saved"), T("SaveTitle"), MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Close_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        Close();
    }

    private void OpenPosetioci_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        tabControl.SelectedItem = tabPosetioci;
    }

    private void OpenAutori_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        tabControl.SelectedItem = tabAutori;
    }

    private void OpenKnjige_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        tabControl.SelectedItem = tabKnjige;
    }

    private void OpenIzdavaci_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        IzdavaciWindow win = new IzdavaciWindow(_controllers) { Owner = this };
        win.ShowDialog();
    }

    private void About_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        AboutWindow win = new AboutWindow(_controllers.AutorController) { Owner = this };
        win.ShowDialog();
    }

    // ---------- Toolbar (8.7) ----------
    private void Add_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        if (tabControl.SelectedItem == tabAutori)
        {
            AutorDialog dialog = new AutorDialog(_controllers.AutorController) { Owner = this };
            dialog.ShowDialog();
        }
        else if (tabControl.SelectedItem == tabPosetioci)
        {
            // #dodavanje_posetioca
            PosetilacDialog dialog = new PosetilacDialog(_controllers) { Owner = this };
            dialog.ShowDialog();
        }
        else if (tabControl.SelectedItem == tabKnjige)
        {
            // #dodavanje_knjige
            KnjigaDialog dialog = new KnjigaDialog(_controllers) { Owner = this };
            dialog.ShowDialog();
        }
    }

    private void Edit_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        if (tabControl.SelectedItem == tabAutori)
        {
            if (SelectedAutor == null)
            {
                MessageBox.Show(T("PickAuthorEdit"), T("EditAuthor"),
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            AutorDialog dialog = new AutorDialog(_controllers.AutorController, SelectedAutor) { Owner = this };
            dialog.ShowDialog();
        }
        else if (tabControl.SelectedItem == tabPosetioci)
        {
            // #izmena_posetioca
            if (SelectedPosetilac == null)
            {
                MessageBox.Show(T("PickVisitorEdit"), T("EditVisitor"),
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            PosetilacDialog dialog = new PosetilacDialog(_controllers, SelectedPosetilac) { Owner = this };
            dialog.ShowDialog();
        }
        else if (tabControl.SelectedItem == tabKnjige)
        {
            // #izmena_knjige
            if (SelectedKnjiga == null)
            {
                MessageBox.Show(T("PickBookEdit"), T("EditBook"),
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            KnjigaDialog dialog = new KnjigaDialog(_controllers, SelectedKnjiga) { Owner = this };
            dialog.ShowDialog();
        }
    }

    private void Delete_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        if (tabControl.SelectedItem == tabAutori)
        {
            ObrisiAutora();
        }
        else if (tabControl.SelectedItem == tabKnjige)
        {
            ObrisiKnjigu();
        }
        else if (tabControl.SelectedItem == tabPosetioci)
        {
            ObrisiPosetioca();
        }
    }

    // #brisanje_posetioca
    private void ObrisiPosetioca()
    {
        if (SelectedPosetilac == null)
        {
            MessageBox.Show(T("PickVisitorDelete"), T("DeleteVisitor"),
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (MessageBox.Show(T("AskDeleteVisitor"), T("DeleteVisitor"),
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        _controllers.PosetilacController.Delete(SelectedPosetilac.Id);
    }

    private void ObrisiAutora()
    {
        if (SelectedAutor == null)
        {
            MessageBox.Show(T("PickAuthorDelete"), T("DeleteAuthor"),
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (_controllers.AutorController.JeJedinAutorNekeKnjige(SelectedAutor.Id))
        {
            MessageBox.Show(T("SoleAuthor"), T("DeleteAuthor"),
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (MessageBox.Show(T("AskDeleteAuthor"), T("DeleteAuthor"),
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        _controllers.AutorController.Delete(SelectedAutor.Id);
    }

    private void ObrisiKnjigu()
    {
        if (SelectedKnjiga == null)
        {
            MessageBox.Show(T("PickBookDelete"), T("DeleteBook"),
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (MessageBox.Show(T("AskDeleteBook"),
                T("DeleteBook"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        _controllers.KnjigaController.Delete(SelectedKnjiga.Id);
    }

    // #pretraga_posetilaca (8.19)
    private void Search_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        string query = txtSearch.Text.Trim();
        _stranaAutori = _stranaKnjige = 1;
        if (tabControl.SelectedItem == tabPosetioci)
        {
            Posetioci.Clear();
            var svi = _controllers.PosetilacController.GetAllPosetioci();
            if (string.IsNullOrEmpty(query))
            {
                foreach (var p in svi) Posetioci.Add(new PosetilacDTO(p));
                return;
            }
            string[] delovi = query.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            IEnumerable<Posetilac> filtrirani = delovi.Length switch
            {
                1 => svi.Where(p => p.Prezime.Contains(delovi[0], StringComparison.OrdinalIgnoreCase)),
                2 => svi.Where(p => p.Prezime.Contains(delovi[0], StringComparison.OrdinalIgnoreCase) &&
                                    p.Ime.Contains(delovi[1], StringComparison.OrdinalIgnoreCase)),
                >= 3 => svi.Where(p => p.BrojClanskeKarte.Contains(delovi[0], StringComparison.OrdinalIgnoreCase) &&
                                       p.Ime.Contains(delovi[1], StringComparison.OrdinalIgnoreCase) &&
                                       p.Prezime.Contains(delovi[2], StringComparison.OrdinalIgnoreCase)),
                _ => svi
            };
            foreach (var p in filtrirani) Posetioci.Add(new PosetilacDTO(p));
        }
        else if (tabControl.SelectedItem == tabAutori)
        {
            _upitAutori = query;
            PrikaziAutore();
        }
        else if (tabControl.SelectedItem == tabKnjige)
        {
            _upitKnjige = query;
            PrikaziKnjige();
        }
    }

    // #sortiranje_autora i #sortiranje_knjiga (8.20): izabrana kolona i smjer
    private string _sortAutori = "";
    private SortDirection _smerAutori = SortDirection.Ascending;
    private string _sortKnjige = "";
    private SortDirection _smerKnjige = SortDirection.Ascending;

    private void Autori_Sorting(object sender, DataGridSortingEventArgs e)
    {
        (_sortAutori, _smerAutori) = PromeniSortiranje((DataGrid)sender, e);
        PrikaziAutore();
    }

    private void Knjige_Sorting(object sender, DataGridSortingEventArgs e)
    {
        (_sortKnjige, _smerKnjige) = PromeniSortiranje((DataGrid)sender, e);
        PrikaziKnjige();
    }

    // Prvi klik na zaglavlje sortira rastuce, svaki sledeci klik na istu kolonu menja smjer.
    private static (string, SortDirection) PromeniSortiranje(DataGrid tabela, DataGridSortingEventArgs e)
    {
        e.Handled = true;   // ne sortira DataGrid, nego DAO, nad svim podacima

        bool opadajuce = e.Column.SortDirection == ListSortDirection.Ascending;

        foreach (DataGridColumn kolona in tabela.Columns)
            kolona.SortDirection = null;
        e.Column.SortDirection = opadajuce ? ListSortDirection.Descending : ListSortDirection.Ascending;

        return (e.Column.SortMemberPath, opadajuce ? SortDirection.Descending : SortDirection.Ascending);
    }

    private string _upitAutori = "";

    // #pretraga_autora: "prezime" ili "prezime, ime"
    private void PrikaziAutore()
    {
        string[] delovi = _upitAutori.Split(',',
            StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        var filtrirani = _controllers.AutorController.GetAllAutori(_sortAutori, _smerAutori).Where(a =>
            (delovi.Length < 1 || a.Prezime.Contains(delovi[0], StringComparison.OrdinalIgnoreCase)) &&
            (delovi.Length < 2 || a.Ime.Contains(delovi[1], StringComparison.OrdinalIgnoreCase)));

        var lista = filtrirani.ToList();
        int brojStranica = Math.Max(1, (lista.Count + 15) / 16);
        _stranaAutori = Math.Clamp(_stranaAutori, 1, brojStranica);

        Autori.Clear();
        foreach (var a in lista.Skip((_stranaAutori - 1) * 16).Take(16))
            Autori.Add(new AutorDTO(a));
    }

    private string _upitKnjige = "";

    // #pretraga_knjiga: dio naziva ili dio ISBN-a
    private void PrikaziKnjige()
    {
        var filtrirane = _controllers.KnjigaController.GetAllKnjige(_sortKnjige, _smerKnjige).Where(k =>
            k.Naziv.Contains(_upitKnjige, StringComparison.OrdinalIgnoreCase) ||
            k.Isbn.Contains(_upitKnjige, StringComparison.OrdinalIgnoreCase));

        var lista = filtrirane.ToList();
        _stranaKnjige = Math.Clamp(_stranaKnjige, 1, Math.Max(1, (lista.Count + 15) / 16));

        Knjige.Clear();
        foreach (var k in lista.Skip((_stranaKnjige - 1) * 16).Take(16))
            Knjige.Add(new KnjigaDTO(k));
    }

    private void PosetilacAutori_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        var posetilac = _controllers.PosetilacController.GetAllPosetioci()
            .Find(p => p.Id == SelectedPosetilac?.Id);

        if (tabControl.SelectedItem != tabPosetioci || posetilac is null)
        {
            MessageBox.Show(this, T("PickVisitor"), T("WishAuthors"));
            return;
        }
        new PosetilacAutoriWindow(posetilac) { Owner = this }.ShowDialog();
    }

    private void Prethodna_Click(object sender, RoutedEventArgs e) => PromijeniStranu(-1);
    private void Sljedeca_Click(object sender, RoutedEventArgs e) => PromijeniStranu(1);

    private void PromijeniStranu(int pomak)
    {
        if (tabControl.SelectedItem == tabAutori) { _stranaAutori += pomak; PrikaziAutore(); }
        if (tabControl.SelectedItem == tabKnjige) { _stranaKnjige += pomak; PrikaziKnjige(); }
    }

    private void Srpski_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        ((App)Application.Current).ChangeLanguage("sr-RS");
    }

    private void Engleski_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        ((App)Application.Current).ChangeLanguage("en-US");
    }
}
