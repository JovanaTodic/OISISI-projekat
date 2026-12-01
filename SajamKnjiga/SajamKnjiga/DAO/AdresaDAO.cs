using SajamKnjiga.Model;
using SajamKnjiga.Observer;
using SajamKnjiga.Storage;

namespace SajamKnjiga.DAO;

public class AdresaDAO
{
   private readonly List<Adresa> _adresa;
   private readonly Storage<Adresa> _storage;

    public Subject AdresaSubject { get; } = new Subject();


    public AdresaDAO()
    {
        _storage = new Storage<Adresa>("Adresa.txt");
        _adresa = _storage.Load();
    }

    private int GenerateId()
    {
        if (_adresa.Count == 0) return 1;
        return _adresa.Max(a => a.Id) + 1;
    }

    public Adresa AddAdresa(Adresa adresa)
    {
        Adresa? postojeca = _adresa.Find(a =>
        string.Equals(a.Ulica, adresa.Ulica, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(a.Broj, adresa.Broj, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(a.Grad, adresa.Grad, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(a.Drzava, adresa.Drzava, StringComparison.OrdinalIgnoreCase));
        if (postojeca != null) return postojeca;

        adresa.Id = GenerateId();
        _adresa.Add(adresa);
        _storage.Save(_adresa);
        AdresaSubject.NotifyObservers();
        return adresa;
    }

    public Adresa? UpdateAdresa(Adresa adresa)
    {
        Adresa? staraAdresa = GetAdresaById(adresa.Id);
        if (staraAdresa is null) return null;

        staraAdresa.Ulica = adresa.Ulica;
        staraAdresa.Broj = adresa.Broj;
        staraAdresa.Grad = adresa.Grad;
        staraAdresa.Drzava = adresa.Drzava;


        _storage.Save(_adresa);
        AdresaSubject.NotifyObservers();
        return staraAdresa;
    }

    public Adresa? RemoveAdresa(int id)
    {

        Adresa? adresa = GetAdresaById(id);
        if (adresa == null) return null;

        _adresa.Remove(adresa);
        _storage.Save(_adresa);
        AdresaSubject.NotifyObservers();
        return adresa;
    }

    public Adresa? GetAdresaById(int id)
    {
        return _adresa.Find(v => v.Id == id);
    }


    public List<Adresa> GetAllAdrese()
    {
        return _adresa;
    }

    public List<Adresa> GetAllAdrese(int page, int pageSize, string sortCriteria, SortDirection sortDirection)
    {
        IEnumerable<Adresa> adresa = _adresa;

        // sortiraj adrese ukoliko je sortCriteria naveden
        switch (sortCriteria)
        {
            case "Id":
                adresa = _adresa.OrderBy(a => a.Id);
                break;
            case "Ulica":
                adresa = _adresa.OrderBy(a => a.Ulica);
                break;
            case "Broj":
                adresa = _adresa.OrderBy(a => a.Broj);
                break;
            case "Grad":
                adresa = _adresa.OrderBy(a => a.Grad);
                break;
            case "Drzava":
                adresa = _adresa.OrderBy(a => a.Drzava);
                break;
        }

        // promijeni redoslijed ukoliko je opadajuće
        if (sortDirection == SortDirection.Descending)
            adresa = adresa.Reverse();

        // paginacija
        adresa = adresa.Skip((page - 1) * pageSize).Take(pageSize);

        return adresa.ToList();
    }

}
