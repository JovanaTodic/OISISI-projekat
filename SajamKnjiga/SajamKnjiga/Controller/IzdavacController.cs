using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

public class IzdavacController
{
    private readonly IzdavacDAO _izdavacDao;
    private readonly AutorDAO _autorDao;

    public IzdavacController(IzdavacDAO izdavacDao, AutorDAO autorDao)
    {
        _izdavacDao = izdavacDao;
        _autorDao = autorDao;
    }

    public List<Izdavac> GetAllIzdavaci()
    {
        return _izdavacDao.GetAllIzdavaci();
    }

    public bool SifraPostoji(int sifra, int ignoreId = 0)
    {
        return _izdavacDao.SifraPostoji(sifra, ignoreId);
    }

    // Vraca null ako šifra već postoji.
    public Izdavac? Add(Izdavac izdavac)
    {
        return _izdavacDao.AddIzdavac(izdavac);
    }

    // Vraca null ako izdavač ne postoji ili je šifra zauzeta.
    public Izdavac? Update(Izdavac izdavac)
    {
        return _izdavacDao.UpdateIzdavac(izdavac);
    }

    // Vraca false ako izdavač ne postoji ili još ima knjige.
    public bool Delete(int izdavacId)
    {
        return _izdavacDao.RemoveIzdavac(izdavacId) is not null;
    }

    // Šef mora imati najmanje 5 godina iskustva.
    public bool PostaviSefa(int izdavacId, int autorId)
    {
        Izdavac? izdavac = _izdavacDao.GetIzdavacById(izdavacId);
        Autor? autor = _autorDao.GetAutorById(autorId);
        return izdavac is not null && autor is not null && _izdavacDao.PostaviSefa(izdavac, autor);
    }

    public void Subscribe(IObserver observer)
    {
        _izdavacDao.IzdavacSubject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _izdavacDao.IzdavacSubject.Unsubscribe(observer);
    }
}
