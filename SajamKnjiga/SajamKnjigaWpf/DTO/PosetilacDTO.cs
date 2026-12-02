using System.ComponentModel;
using SajamKnjiga.Model;

namespace SajamKnjigaWpf.DTO
{
    public class PosetilacDTO : INotifyPropertyChanged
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

        private string brojClanskeKarte = "";
        public string BrojClanskeKarte
        {
            get
            {
                return brojClanskeKarte;
            }
            set
            {
                if (value != brojClanskeKarte)
                {
                    brojClanskeKarte = value;
                    OnPropertyChanged("BrojClanskeKarte");
                }
            }
        }

        private int godinaClanstva;
        public int GodinaClanstva
        {
            get
            {
                return godinaClanstva;
            }
            set
            {
                if (value != godinaClanstva)
                {
                    godinaClanstva = value;
                    OnPropertyChanged("GodinaClanstva");
                }
            }
        }

        private StatusPosetioca status = StatusPosetioca.Redovan;
        public StatusPosetioca Status
        {
            get
            {
                return status;
            }
            set
            {
                if (value != status)
                {
                    status = value;
                    OnPropertyChanged("Status");
                    OnPropertyChanged("StatusTekst");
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

        // samo za prikaz (računa se u modelu, ne unosi se)
        public double ProsecnaOcena { get; private set; }
        public string StatusTekst
        {
            get
            {
                return status == StatusPosetioca.Vip ? "VIP" : "Redovan";
            }
        }

        public Posetilac ToPosetilac()
        {
            Adresa adresa = new Adresa(0, ulica, broj, grad, drzava);
            return new Posetilac(Id, ime, prezime, datumRodjenja, adresa, telefon, email,
                                 brojClanskeKarte, godinaClanstva, status);
        }

        public string AdresaTekst
        {
            get { return $"{ulica} {broj}, {grad}"; }
        }

        public PosetilacDTO()
        {
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public PosetilacDTO(Posetilac posetilac)
        {
            Id = posetilac.Id;
            ime = posetilac.Ime;
            prezime = posetilac.Prezime;
            datumRodjenja = posetilac.DatumRodjenja;
            telefon = posetilac.Telefon;
            email = posetilac.Email;
            brojClanskeKarte = posetilac.BrojClanskeKarte;
            godinaClanstva = posetilac.GodinaClanstva;
            status = posetilac.Status;
            ulica = posetilac.Adresa.Ulica;
            broj = posetilac.Adresa.Broj;
            grad = posetilac.Adresa.Grad;
            drzava = posetilac.Adresa.Drzava;
            ProsecnaOcena = posetilac.ProsecnaOcena;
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