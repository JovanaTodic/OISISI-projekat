using System.ComponentModel;
using SajamKnjiga.Model;

namespace SajamKnjigaWpf.DTO
{
    public class KupovinaDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int PosetilacId { get; set; }
        public int KnjigaId { get; set; }
        public string Isbn { get; set; } = "";
        public string Naziv { get; set; } = "";

        private string ocena = "";
        public string Ocena
        {
            get { return ocena; }
            set { ocena = value; OnPropertyChanged("Ocena"); }
        }

        private DateTime? datumKupovine;
        public DateTime? DatumKupovine
        {
            get { return datumKupovine; }
            set { datumKupovine = value; OnPropertyChanged("DatumKupovine"); }
        }

        public string Error => null!;

        public string this[string columnName]
        {
            get
            {
                if (columnName == "Ocena" && (!int.TryParse(ocena, out int o) || o < 1 || o > 5))
                    return "Unesite broj od 1 do 5";
                if (columnName == "DatumKupovine")
                {
                    if (datumKupovine is null) return "Obavezno polje";
                    if (datumKupovine > DateTime.Today) return "Datum ne može biti u budućnosti";
                }
                return null!;
            }
        }

        public bool IsValid => this["Ocena"] == null && this["DatumKupovine"] == null;

        public Kupovina ToKupovina()
        {
            return new Kupovina
            {
                PosetilacId = PosetilacId,
                KnjigaId = KnjigaId,
                DatumKupovine = datumKupovine!.Value,
                Ocena = int.Parse(ocena),
                Komentar = ""
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsValid"));
        }
    }
}