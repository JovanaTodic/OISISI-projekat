using System.ComponentModel;
using SajamKnjiga.Model;

namespace SajamKnjigaWpf.DTO
{
    public class KupovinaDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private int posetilacId;
        public int PosetilacId
        {
            get
            {
                return posetilacId;
            }
            set
            {
                if (value != posetilacId)
                {
                    posetilacId = value;
                    OnPropertyChanged("PosetilacId");
                }
            }
        }

        private int knjigaId;
        public int KnjigaId
        {
            get
            {
                return knjigaId;
            }
            set
            {
                if (value != knjigaId)
                {
                    knjigaId = value;
                    OnPropertyChanged("KnjigaId");
                }
            }
        }

        private DateTime datumKupovine = DateTime.Today;
        public DateTime DatumKupovine
        {
            get
            {
                return datumKupovine;
            }
            set
            {
                if (value != datumKupovine)
                {
                    datumKupovine = value;
                    OnPropertyChanged("DatumKupovine");
                }
            }
        }

        private int ocena = 5;   // 1-5
        public int Ocena
        {
            get
            {
                return ocena;
            }
            set
            {
                if (value != ocena)
                {
                    ocena = value;
                    OnPropertyChanged("Ocena");
                }
            }
        }

        private string komentar = "";
        public string Komentar
        {
            get
            {
                return komentar;
            }
            set
            {
                if (value != komentar)
                {
                    komentar = value;
                    OnPropertyChanged("Komentar");
                }
            }
        }

        // samo za prikaz
        public string PosetilacImePrezime { get; private set; } = "";
        public string KnjigaNaziv { get; private set; } = "";

        public Kupovina ToKupovina()
        {
            Kupovina kupovina = new Kupovina();
            kupovina.Id = Id;
            kupovina.PosetilacId = posetilacId;
            kupovina.KnjigaId = knjigaId;
            kupovina.DatumKupovine = datumKupovine;
            kupovina.Ocena = ocena;
            kupovina.Komentar = komentar;
            return kupovina;
        }

        public KupovinaDTO()
        {
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public KupovinaDTO(Kupovina kupovina)
        {
            Id = kupovina.Id;
            posetilacId = kupovina.PosetilacId;
            knjigaId = kupovina.KnjigaId;
            datumKupovine = kupovina.DatumKupovine;
            ocena = kupovina.Ocena;
            komentar = kupovina.Komentar ?? "";
            PosetilacImePrezime = kupovina.Posetilac is null ? "" : $"{kupovina.Posetilac.Ime} {kupovina.Posetilac.Prezime}";
            KnjigaNaziv = kupovina.Knjiga is null ? "" : kupovina.Knjiga.Naziv;
        }

        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
    }
}