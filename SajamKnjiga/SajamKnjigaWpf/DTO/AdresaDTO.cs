using System.ComponentModel;
using SajamKnjiga.Model;

namespace SajamKnjigaWpf.DTO
{
    public class AdresaDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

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

        public Adresa ToAdresa()
        {
            return new Adresa(Id, ulica, broj, grad, drzava);
        }

        public AdresaDTO()
        {
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public AdresaDTO(Adresa adresa)
        {
            Id = adresa.Id;
            ulica = adresa.Ulica;
            broj = adresa.Broj;
            grad = adresa.Grad;
            drzava = adresa.Drzava;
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