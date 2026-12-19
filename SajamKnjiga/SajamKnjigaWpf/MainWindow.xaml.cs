using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using SajamKnjiga.Controller;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;
using SajamKnjigaWpf.DTO;
using SajamKnjigaWpf.View;

namespace SajamKnjigaWpf;

public partial class MainWindow : Window, IObserver
{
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
            TabItem t when t == tabPosetioci => "Posetioci",
            TabItem t when t == tabAutori => "Autori",
            TabItem t when t == tabKnjige => "Knjige",
            _ => ""
        };
        txtStatusApp.Text = $"Sajam knjiga - {tabNaziv}";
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

        Autori.Clear();
        foreach (Autor a in _controllers.AutorController.GetAllAutori())
            Autori.Add(new AutorDTO(a));

        Knjige.Clear();
        foreach (Knjiga k in _controllers.KnjigaController.GetAllKnjige())
            Knjige.Add(new KnjigaDTO(k));
    }

    // ---------- Menu Bar (8.6) ----------
    private void Save_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        MessageBox.Show("Stanje aplikacije je sačuvano.", "Sačuvaj", MessageBoxButton.OK, MessageBoxImage.Information);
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
                MessageBox.Show("Izaberite autora kojeg želite da izmenite.", "Izmena autora",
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
                MessageBox.Show("Izaberite posetioca kojeg želite da izmenite.", "Izmena posetioca",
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
                MessageBox.Show("Izaberite knjigu koju želite da izmenite.", "Izmena knjige",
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
            MessageBox.Show("Izaberite posetioca kojeg želite da obrišete.", "Brisanje posetioca",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (MessageBox.Show("Da li ste sigurni da želite da obrišete posetioca?", "Brisanje posetioca",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        _controllers.PosetilacController.Delete(SelectedPosetilac.Id);
    }

    private void ObrisiAutora()
    {
        if (SelectedAutor == null)
        {
            MessageBox.Show("Izaberite autora kojeg želite da obrišete.", "Brisanje autora",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (_controllers.AutorController.JeJedinAutorNekeKnjige(SelectedAutor.Id))
        {
            MessageBox.Show("Autor je jedini autor bar jedne knjige i ne može se obrisati.", "Brisanje autora",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (MessageBox.Show("Da li ste sigurni da želite da obrišete autora?", "Brisanje autora",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        _controllers.AutorController.Delete(SelectedAutor.Id);
    }

    private void ObrisiKnjigu()
    {
        if (SelectedKnjiga == null)
        {
            MessageBox.Show("Izaberite knjigu koju želite da obrišete.", "Brisanje knjige",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (MessageBox.Show("Da li ste sigurni da želite da obrišete knjigu? Biće obrisane i sve njene kupovine.",
                "Brisanje knjige", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        _controllers.KnjigaController.Delete(SelectedKnjiga.Id);
    }

    // #pretraga_posetilaca (8.19)
    private void Search_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        string query = txtSearch.Text.Trim();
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
            Autori.Clear();
            var svi = _controllers.AutorController.GetAllAutori();
            if (string.IsNullOrEmpty(query))
            {
                foreach (var a in svi) Autori.Add(new AutorDTO(a));
                return;
            }
            string[] delovi = query.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            IEnumerable<Autor> filtrirani = delovi.Length switch
            {
                1 => svi.Where(a => a.Prezime.Contains(delovi[0], StringComparison.OrdinalIgnoreCase)),
                >= 2 => svi.Where(a => a.Prezime.Contains(delovi[0], StringComparison.OrdinalIgnoreCase) &&
                                       a.Ime.Contains(delovi[1], StringComparison.OrdinalIgnoreCase)),
                _ => svi
            };
            foreach (var a in filtrirani) Autori.Add(new AutorDTO(a));
        }
        else if (tabControl.SelectedItem == tabKnjige)
        {
            Knjige.Clear();
            var sve = _controllers.KnjigaController.GetAllKnjige();
            var filtrirane = string.IsNullOrEmpty(query)
                ? sve
                : sve.Where(k => k.Naziv.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                                 k.Isbn.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (var k in filtrirane) Knjige.Add(new KnjigaDTO(k));
        }
    }
}
