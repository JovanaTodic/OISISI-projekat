using System.ComponentModel;
using SajamKnjiga.Model;

namespace SajamKnjigaWpf.DTO
{
    public class AutorDTO : INotifyPropertyChanged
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

        private DateTime datumRodjenja = DateTime.Today;
        public DateTime DatumRodjenja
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

        private int godineIskustva;
        public int GodineIskustva
        {
            get
            {
                return godineIskustva;
            }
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
            return new Autor(Id, ime, prezime, datumRodjenja, adresa, telefon, email, brojLicneKarte, godineIskustva);
        }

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
            godineIskustva = autor.GodineIskustva;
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
            }
        }
    }
}