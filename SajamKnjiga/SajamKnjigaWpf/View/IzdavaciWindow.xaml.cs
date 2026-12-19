using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Controller;
using SajamKnjiga.Model;
using SajamKnjigaWpf.DTO;

namespace SajamKnjigaWpf.View;

// #postavljanje_sefa_izdavaca
public partial class IzdavaciWindow : Window
{
    private readonly AppControllers _controllers;

    public IzdavaciWindow(AppControllers controllers)
    {
        InitializeComponent();
        _controllers = controllers;
        OsveziIzdavace();
    }

    private void OsveziIzdavace()
    {
        object? izabran = dgIzdavaci.SelectedValue;
        dgIzdavaci.ItemsSource = _controllers.IzdavacController.GetAllIzdavaci()
            .Select(i => new IzdavacDTO(i)).ToList();
        if (izabran != null) dgIzdavaci.SelectedValue = izabran;
    }

    private void Izdavac_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgIzdavaci.SelectedValue is not int id) { dgAutori.ItemsSource = null; return; }
        Izdavac? izdavac = _controllers.IzdavacController.GetAllIzdavaci().Find(i => i.Id == id);
        dgAutori.ItemsSource = izdavac?.Autori
            .Select(a => new { a.Id, a.Ime, a.Prezime, a.GodineIskustva }).ToList();
    }

    private void PostaviSefa_Click(object sender, RoutedEventArgs e)
    {
        if (dgIzdavaci.SelectedValue is not int izdavacId || dgAutori.SelectedValue is not int autorId)
        {
            MessageBox.Show(this, "Izaberite izdavača i autora.", "Postavljanje šefa");
            return;
        }
        if (!_controllers.IzdavacController.PostaviSefa(izdavacId, autorId))
        {
            MessageBox.Show(this, "Šef izdavača mora imati najmanje 5 godina iskustva.", "Greška",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        OsveziIzdavace();
    }
}
