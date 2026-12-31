using System.ComponentModel;
using SajamKnjiga.Model;
using static SajamKnjigaWpf.Localization.TranslationSource;

namespace SajamKnjigaWpf.DTO
{
    public class IzdavacDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private int sifra;
        public int Sifra
        {
            get
            {
                return sifra;
            }
            set
            {
                if (value != sifra)
                {
                    sifra = value;
                    OnPropertyChanged("Sifra");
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

        // šef se postavlja posebno (IzdavacController.PostaviSefa), jer mora imati najmanje 5 godina iskustva
        public int SefId { get; set; }

        // samo za prikaz
        public string SefImePrezime { get; private set; } = "";
        public int BrojKnjiga { get; private set; }
        public int BrojAutora { get; private set; }

        // vraća Izdavac bez šefa (Add/Update ga ne postavljaju, to radi PostaviSefa)
        public Izdavac ToIzdavac()
        {
            return new Izdavac(Id, sifra, naziv);
        }

        public IzdavacDTO()
        {
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public IzdavacDTO(Izdavac izdavac)
        {
            Id = izdavac.Id;
            sifra = izdavac.Sifra;
            naziv = izdavac.Naziv;
            SefId = izdavac.SefId;
            SefImePrezime = izdavac.Sef is null ? T("None") : $"{izdavac.Sef.Ime} {izdavac.Sef.Prezime}";
            BrojKnjiga = izdavac.Knjige.Count;
            BrojAutora = izdavac.Autori.Count();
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