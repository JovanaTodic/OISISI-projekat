// Preuzeto i prilagodjeno iz primjera sa vjezbi (LocalizationExample, TranslationSource.cs)
using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Windows.Data;

namespace SajamKnjigaWpf.Localization;

public class TranslationSource : INotifyPropertyChanged
{
    public static TranslationSource Instance { get; } = new TranslationSource();

    private readonly ResourceManager resourceManager =
        new ResourceManager("SajamKnjigaWpf.Properties.Resources", typeof(TranslationSource).Assembly);
    private CultureInfo currentCulture = new CultureInfo("sr-RS");

    public string this[string key] => resourceManager.GetString(key, currentCulture) ?? key;

    public static string T(string key) => Instance[key];

    public CultureInfo CurrentCulture
    {
        get => currentCulture;
        set
        {
            if (!currentCulture.Equals(value))
            {
                currentCulture = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}

public class LocExtension : Binding
{
    public LocExtension(string name) : base("[" + name + "]")
    {
        Mode = BindingMode.OneWay;
        Source = TranslationSource.Instance;
    }
}
