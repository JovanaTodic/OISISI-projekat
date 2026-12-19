using System.Windows;
using SajamKnjiga.Controller;

namespace SajamKnjigaWpf.View;

public partial class AboutWindow : Window
{
    public AboutWindow(AutorController autorController)
    {
        InitializeComponent();
        txtBiografije.Text =
            "Ognjen Ristić - student 1: posetioci, kupovine, izdavači (model, DAO, prikaz, dijalozi)." + Environment.NewLine +
            "Jovana Todić - student 2: autori, knjige, adrese (model, DAO, prikaz, dijalozi).";
    }
}
