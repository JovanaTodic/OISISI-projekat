using System.ComponentModel;
using SajamKnjiga.Model;
using System.Text.RegularExpressions;

namespace SajamKnjigaWpf.DTO
{
    public class AutorDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }

        private string ime = "";
        public string Ime
        {
            get
            {
                return ime;
            }
            set
            {
                if (value != ime)
                {
                    ime = value;
                    OnPropertyChanged("Ime");
                }
            }
        }

        private string prezime = "";
        public string Prezime
        {
            get
            {
                return prezime;
            }
            set
            {
                if (value != prezime)
                {
                    prezime = value;
                    OnPropertyChanged("Prezime");
                }
            }
        }

        private DateTime? datumRodjenja;
        public DateTime? DatumRodjenja
        {
            get
            {
                return datumRodjenja;
            }
            set
            {
                if (value != datumRodjenja)
                {
                    datumRodjenja = value;
                    OnPropertyChanged("DatumRodjenja");
                }
            }
        }

        private string telefon = "";
        public string Telefon
        {
            get
            {
                return telefon;
            }
            set
            {
                if (value != telefon)
                {
                    telefon = value;
                    OnPropertyChanged("Telefon");
                }
            }
        }

        private string email = "";
        public string Email
        {
            get
            {
                return email;
            }
            set
            {
                if (value != email)
                {
                    email = value;
                    OnPropertyChanged("Email");
                }
            }
        }

        private string brojLicneKarte = "";
        public string BrojLicneKarte
        {
            get
            {
                return brojLicneKarte;
            }
            set
            {
                if (value != brojLicneKarte)
                {
                    brojLicneKarte = value;
                    OnPropertyChanged("BrojLicneKarte");
                }
            }
        }

        private string godineIskustva = "";
        public string GodineIskustva
        {
            get { return godineIskustva; }
            set
            {
                if (value != godineIskustva)
                {
                    godineIskustva = value;
                    OnPropertyChanged("GodineIskustva");
                }
            }
        }

        private string ulica = "";
        public string Ulica
        {
            get
            {
                return ulica;
            }
            set
            {
                if (value != ulica)
                {
                    ulica = value;
                    OnPropertyChanged("Ulica");
                }
            }
        }

        private string broj = "";
        public string Broj
        {
            get
            {
                return broj;
            }
            set
            {
                if (value != broj)
                {
                    broj = value;
                    OnPropertyChanged("Broj");
                }
            }
        }

        private string grad = "";
        public string Grad
        {
            get
            {
                return grad;
            }
            set
            {
                if (value != grad)
                {
                    grad = value;
                    OnPropertyChanged("Grad");
                }
            }
        }

        private string drzava = "";
        public string Drzava
        {
            get
            {
                return drzava;
            }
            set
            {
                if (value != drzava)
                {
                    drzava = value;
                    OnPropertyChanged("Drzava");
                }
            }
        }

        public Autor ToAutor()
        {
            Adresa adresa = new Adresa(0, ulica, broj, grad, drzava);
            return new Autor(Id, ime, prezime, datumRodjenja ?? DateTime.Today, adresa, telefon, email, brojLicneKarte, int.Parse(godineIskustva));
        }

        // Dugme "Potvrdi" je aktivno samo kad je ovo true (vezano u XAML-u dijaloga)
        // Validacija po uzoru na ValidationExample sa vježbi (VehicleDTO)
        private static readonly Regex ImeRegex = new Regex(@"^\p{L}+([ '-]\p{L}+)*$");
        private static readonly Regex TelefonRegex = new Regex(@"^\+?[0-9 /-]{6,20}$");
        private static readonly Regex EmailRegex = new Regex(@"^[^@\s|]+@[^@\s|]+\.[^@\s|]+$");
        private static readonly Regex LicnaKartaRegex = new Regex(@"^[\p{L}0-9-]{5,15}$");
        private static readonly Regex BrojRegex = new Regex(@"^(\d+\p{L}?(/\d+\p{L}?)?|bb)$", RegexOptions.IgnoreCase);

        public string Error => null!;

        public string this[string columnName]
        {
            get
            {
                string? greska = columnName switch
                {
                    "Ime" => Provjeri(ime, ImeRegex, "Dozvoljena su samo slova"),
                    "Prezime" => Provjeri(prezime, ImeRegex, "Dozvoljena su samo slova"),
                    "Telefon" => Provjeri(telefon, TelefonRegex, "Primjer: 060/123-456"),
                    "Email" => Provjeri(email, EmailRegex, "Primjer: ime@mail.com"),
                    "BrojLicneKarte" => Provjeri(brojLicneKarte, LicnaKartaRegex, "5-15 slova, cifara ili crtica"),
                    "Ulica" => Obavezno(ulica),
                    "Broj" => Provjeri(broj, BrojRegex, "Primjer: 12, 12a, 5/3, bb"),
                    "Grad" => Obavezno(grad),
                    "Drzava" => Obavezno(drzava),
                    "DatumRodjenja" => datumRodjenja is null ? "Obavezno polje"
                        : datumRodjenja > DateTime.Today ? "Datum ne može biti u budućnosti" : null,
                    "GodineIskustva" => string.IsNullOrWhiteSpace(godineIskustva) ? "Obavezno polje"
                        : !int.TryParse(godineIskustva, out int g) || g < 0 || g > 100 ? "Unesite cijeli broj od 0 do 100" : null,
                    _ => null
                };
                return greska!;
            }
        }

        private static string? Obavezno(string vrijednost)
        {
            if (string.IsNullOrWhiteSpace(vrijednost)) return "Obavezno polje";
            return vrijednost.Contains('|') ? "Znak | nije dozvoljen" : null;
        }

        private static string? Provjeri(string vrijednost, Regex format, string poruka)
        {
            return Obavezno(vrijednost) ?? (format.IsMatch(vrijednost.Trim()) ? null : poruka);
        }

        private static readonly string[] ValidiranaPolja =
        {
    "Ime", "Prezime", "DatumRodjenja", "Telefon", "Email", "BrojLicneKarte",
    "GodineIskustva", "Ulica", "Broj", "Grad", "Drzava"
};

        public bool IsValid => ValidiranaPolja.All(polje => this[polje] == null);


        // kopija za dijalog: izmjene u dijalogu ne diraju red u tabeli dok se ne potvrdi
        public AutorDTO Clone()
        {
            AutorDTO kopija = new AutorDTO();
            kopija.Id = Id;
            kopija.ime = ime;
            kopija.prezime = prezime;
            kopija.datumRodjenja = datumRodjenja;
            kopija.telefon = telefon;
            kopija.email = email;
            kopija.brojLicneKarte = brojLicneKarte;
            kopija.godineIskustva = godineIskustva;
            kopija.ulica = ulica;
            kopija.broj = broj;
            kopija.grad = grad;
            kopija.drzava = drzava;
            return kopija;
        }

        public AutorDTO()
        {
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public AutorDTO(Autor autor)
        {
            Id = autor.Id;
            ime = autor.Ime;
            prezime = autor.Prezime;
            datumRodjenja = autor.DatumRodjenja;
            telefon = autor.Telefon;
            email = autor.Email;
            brojLicneKarte = autor.BrojLicneKarte;
            godineIskustva = autor.GodineIskustva.ToString();
            ulica = autor.Adresa.Ulica;
            broj = autor.Adresa.Broj;
            grad = autor.Adresa.Grad;
            drzava = autor.Adresa.Drzava;
        }

        protected virtual void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
                // svaka promjena polja može promijeniti validnost forme
                PropertyChanged(this, new PropertyChangedEventArgs("IsValid"));
            }
        }
    }
}