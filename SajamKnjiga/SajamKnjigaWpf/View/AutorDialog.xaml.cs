using System.Windows;
using System.Windows.Input;
using SajamKnjiga.Controller;
using SajamKnjigaWpf.DTO;

namespace SajamKnjigaWpf.View;

// Dijalog za dodavanje (8.10, #dodavanje_autora) i izmjenu (8.11, #izmena_autora) autora.
public partial class AutorDialog : Window
{
    public AutorDTO Autor { get; set; }

    private readonly AutorController _autorController;
    private readonly bool _izmena;

    public AutorDialog(AutorController autorController, AutorDTO? zaIzmenu = null)
    {
        InitializeComponent();
        _autorController = autorController;
        _izmena = zaIzmenu != null;

        // kopija: izmjene u dijalogu ne diraju red u tabeli dok se ne potvrdi
        Autor = zaIzmenu?.Clone() ?? new AutorDTO();
        DataContext = this;

        dpDatumRodjenja.DisplayDateEnd = DateTime.Today;   // rođenje ne može biti u budućnosti
        Title = _izmena ? "Izmena autora" : "Dodavanje autora";
    }

    // u polje za godine iskustva dozvoljene su samo cifre
    private void Cifre_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !e.Text.All(char.IsDigit);
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (_izmena)
            _autorController.Update(Autor.ToAutor());
        else
            _autorController.Add(Autor.ToAutor());

        // glavni prozor se osvježava sam preko Observer-a
        DialogResult = true;
    }
}