using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

public class AdresaController
{
    private readonly AdresaDAO _adresaDao;
    private readonly AutorDAO _autorDao;
    private readonly PosetilacDAO _posetilacDao;

    public AdresaController(AdresaDAO adresaDao, AutorDAO autorDao, PosetilacDAO posetilacDao)
    {
        _adresaDao = adresaDao;
        _autorDao = autorDao;
        _posetilacDao = posetilacDao;
    }

    public List<Adresa> GetAllAdrese()
    {
        return _adresaDao.GetAllAdrese();
    }

    // Ako ista adresa već postoji, vraća postojeću (ne pravi duplikat).
    public Adresa Add(Adresa adresa)
    {
        return _adresaDao.AddAdresa(adresa);
    }

    public Adresa? Update(Adresa adresa)
    {
        return _adresaDao.UpdateAdresa(adresa);
    }

    // Adresa koju neko koristi (autor ili posetilac) ne smije se brisati.
    public bool JeUUpotrebi(int adresaId)
    {
        return _autorDao.GetAllAutori().Any(a => a.Adresa.Id == adresaId)
            || _posetilacDao.GetAllPosetioci().Any(p => p.Adresa.Id == adresaId);
    }

    // Vraća false ako adresa ne postoji ili je u upotrebi.
    public bool Delete(int adresaId)
    {
        if (JeUUpotrebi(adresaId)) return false;
        return _adresaDao.RemoveAdresa(adresaId) is not null;
    }

    public void Subscribe(IObserver observer)
    {
        _adresaDao.AdresaSubject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _adresaDao.AdresaSubject.Unsubscribe(observer);
    }
}
