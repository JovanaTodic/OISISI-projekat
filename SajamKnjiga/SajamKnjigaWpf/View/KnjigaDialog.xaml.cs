using System.Windows;
using SajamKnjiga.Controller;
using SajamKnjigaWpf.DTO;

namespace SajamKnjigaWpf.View;

public partial class KnjigaDialog : Window
{
    public KnjigaDTO Knjiga { get; set; }
    private readonly AppControllers _controllers;
    private readonly bool _izmena;

    public KnjigaDialog(AppControllers controllers, KnjigaDTO? zaIzmenu = null)
    {
        InitializeComponent();
        _controllers = controllers;
        _izmena = zaIzmenu != null;
        Knjiga = zaIzmenu ?? new KnjigaDTO();
        DataContext = this;
        Title = _izmena ? "Izmena knjige" : "Dodavanje knjige";
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (_izmena)
            _controllers.KnjigaController.Update(Knjiga.ToKnjiga());
        else
            _controllers.KnjigaController.Add(Knjiga.ToKnjiga(), new List<int>());
        DialogResult = true;
    }
}
