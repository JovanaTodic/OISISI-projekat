using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Model;

namespace SajamKnjigaWpf.View;

// #posetilac_autori (8.28)
public partial class PosetilacAutoriWindow : Window
{
    private readonly List<Autor> _autori;

    public PosetilacAutoriWindow(Posetilac posetilac)
    {
        InitializeComponent();
        // Distinct: isti autor se prikazuje samo jednom
        _autori = posetilac.ListaZelja.SelectMany(k => k.Autori).Distinct().ToList();
        dgAutori.ItemsSource = _autori;
    }

    private void Pretraga_TextChanged(object sender, TextChangedEventArgs e)
    {
        var d = txtPretraga.Text.Split(',',
            StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        dgAutori.ItemsSource = _autori.Where(a =>
            (d.Length < 1 || a.Prezime.Contains(d[0], StringComparison.OrdinalIgnoreCase)) &&
            (d.Length < 2 || a.Ime.Contains(d[1], StringComparison.OrdinalIgnoreCase))).ToList();
    }
}
