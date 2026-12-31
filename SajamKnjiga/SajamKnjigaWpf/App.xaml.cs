using System.Configuration;
using System.Data;
using System.Windows;

namespace SajamKnjigaWpf
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        // Preuzeto iz primjera sa vjezbi (LocalizationExample, App.xaml.cs)
        public void ChangeLanguage(string lang)
        {
            Localization.TranslationSource.Instance.CurrentCulture = new System.Globalization.CultureInfo(lang);
        }
    }

}
