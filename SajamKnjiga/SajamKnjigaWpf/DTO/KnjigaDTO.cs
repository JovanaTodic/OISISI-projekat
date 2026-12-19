using System.ComponentModel;
using SajamKnjiga.Model;

namespace SajamKnjigaWpf.DTO
{
    public class KnjigaDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string isbn = "";
        public string Isbn
        {
            get
            {
                return isbn;
            }
            set
            {
                if (value != isbn)
                {
                    isbn = value;
                    OnPropertyChanged("Isbn");
                }
            }
        }

        private string naziv = "";
        public string Naziv
        {
            get
            {
                return naziv;
            }
            set
            {
                if (value != naziv)
                {
                    naziv = value;
                    OnPropertyChanged("Naziv");
                }
            }
        }

        private string zanr = "";
        public string Zanr
        {
            get
            {
                return zanr;
            }
            set
            {
                if (value != zanr)
                {
                    zanr = value;
                    OnPropertyChanged("Zanr");
                }
            }
        }

        private int godinaIzdanja;
        public int GodinaIzdanja
        {
            get
            {
                return godinaIzdanja;
            }
            set
            {
                if (value != godinaIzdanja)
                {
                    godinaIzdanja = value;
                    OnPropertyChanged("GodinaIzdanja");
                }
            }
        }

        private decimal cena;
        public decimal Cena
        {
            get
            {
                return cena;
            }
            set
            {
                if (value != cena)
                {
                    cena = value;
                    OnPropertyChanged("Cena");
                }
            }
        }

        private int brojStrana;
        public int BrojStrana
        {
            get
            {
                return brojStrana;
            }
            set
            {
                if (value != brojStrana)
                {
                    brojStrana = value;
                    OnPropertyChanged("BrojStrana");
                }
            }
        }

        private int izdavacId;
        public int IzdavacId
        {
            get
            {
                return izdavacId;
            }
            set
            {
                if (value != izdavacId)
                {
                    izdavacId = value;
                    OnPropertyChanged("IzdavacId");
                }
            }
        }

        // samo za prikaz
        public string IzdavacNaziv { get; private set; } = "";
        public string AutoriTekst { get; private set; } = "";

        public bool IsValid
        {
            get
            {
                string[] tekstovi = { isbn, naziv, zanr };
                if (tekstovi.Any(t => string.IsNullOrWhiteSpace(t) || t.Contains('|'))) return false;
                if (godinaIzdanja < 1 || godinaIzdanja > DateTime.Today.Year) return false;
                if (cena <= 0 || brojStrana <= 0) return false;
                return izdavacId > 0;
            }
        }

        public KnjigaDTO Clone()
        {
            KnjigaDTO k = new KnjigaDTO();
            k.Id = Id; k.isbn = isbn; k.naziv = naziv; k.zanr = zanr; k.godinaIzdanja = godinaIzdanja;
            k.cena = cena; k.brojStrana = brojStrana; k.izdavacId = izdavacId;
            return k;
        }

        public Knjiga ToKnjiga()
        {
            return new Knjiga(Id, isbn, naziv, zanr, godinaIzdanja, cena, brojStrana) { IzdavacId = izdavacId };
        }

        public KnjigaDTO()
        {
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public KnjigaDTO(Knjiga knjiga)
        {
            Id = knjiga.Id;
            isbn = knjiga.Isbn;
            naziv = knjiga.Naziv;
            zanr = knjiga.Zanr;
            godinaIzdanja = knjiga.GodinaIzdanja;
            cena = knjiga.Cena;
            brojStrana = knjiga.BrojStrana;
            izdavacId = knjiga.IzdavacId;
            IzdavacNaziv = knjiga.Izdavac?.Naziv ?? "";
            AutoriTekst = string.Join(", ", knjiga.Autori.Select(a => $"{a.Ime} {a.Prezime}"));
        }

        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
                PropertyChanged(this, new PropertyChangedEventArgs("IsValid"));
            }
        }
    }
}