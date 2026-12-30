using System.Windows;
using SajamKnjigaWpf.DTO;

namespace SajamKnjigaWpf.View;

// #upis_kupovine (8.18)
public partial class KupovinaDialog : Window
{
    public KupovinaDTO Kupovina { get; }

    public KupovinaDialog(KupovinaDTO kupovina)
    {
        InitializeComponent();
        Kupovina = kupovina;
        DataContext = this;
        dpDatum.DisplayDateEnd = DateTime.Today;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}