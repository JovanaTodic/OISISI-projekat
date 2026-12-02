using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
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

    public MainWindow()
    {
        InitializeComponent();

        // 3/4 širine i visine ekrana (centriranje je u XAML-u)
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

        Update();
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

    // ---------- Toolbar (8.7) ----------

    // 8.10: dodavanje entiteta aktivnog taba
    private void Add_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        if (tabControl.SelectedItem == tabAutori)
        {
            // #dodavanje_autora
            AutorDialog dialog = new AutorDialog(_controllers.AutorController) { Owner = this };
            dialog.ShowDialog();
        }
        else
        {
            // TODO 8.10: #dodavanje_posetioca i #dodavanje_knjige
            MessageBox.Show("Dodavanje za ovaj tab još nije implementirano (8.10)");
        }
    }

    // 8.11: izmjena označenog entiteta aktivnog taba
    private void Edit_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        if (tabControl.SelectedItem == tabAutori)
        {
            // #izmena_autora
            if (SelectedAutor == null)
            {
                MessageBox.Show("Izaberite autora kojeg želite da izmijenite.", "Izmjena autora",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            AutorDialog dialog = new AutorDialog(_controllers.AutorController, SelectedAutor) { Owner = this };
            dialog.ShowDialog();
        }
        else
        {
            // TODO 8.11: #izmena_posetioca i #izmena_knjige
            MessageBox.Show("Izmjena za ovaj tab još nije implementirana (8.11)");
        }
    }

    // 8.12: brisanje označenog entiteta aktivnog taba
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
        else
        {
            // TODO 8.12: #brisanje_posetioca
            MessageBox.Show("Brisanje posetioca još nije implementirano (8.12)");
        }
    }

    // #brisanje_autora
    private void ObrisiAutora()
    {
        if (SelectedAutor == null)
        {
            MessageBox.Show("Izaberite autora kojeg želite da obrišete.", "Brisanje autora",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        // referencijalna zavisnost: autor koji je jedini autor neke knjige ne može se obrisati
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

    // #brisanje_knjige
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

    private void Search_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        // TODO 8.19: pretraga tabele aktivnog taba po tekstu iz polja txtSearch
        MessageBox.Show($"Pretraga (8.19): {txtSearch.Text}");
    }


}
