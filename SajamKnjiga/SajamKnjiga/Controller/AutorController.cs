using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

public class AutorController
{
    private readonly AutorDAO _autorDao;
    private readonly IzdavacDAO _izdavacDao;
    private readonly KnjigaAutorDAO _knjigaAutorDao;

    public AutorController(AutorDAO autorDao, IzdavacDAO izdavacDao, KnjigaAutorDAO knjigaAutorDao)
    {
        _autorDao = autorDao;
        _izdavacDao = izdavacDao;
        _knjigaAutorDao = knjigaAutorDao;
    }

    public List<Autor> GetAllAutori()
    {
        return _autorDao.GetAllAutori();
    }

    // Svi autori, sortirani po zadatoj koloni (prazan kriterijum = redosled iz fajla).
    public List<Autor> GetAllAutori(string sortCriteria, SortDirection sortDirection)
    {
        return _autorDao.GetAllAutori(1, int.MaxValue, sortCriteria, sortDirection);
    }

    public Autor Add(Autor autor)
    {
        return _autorDao.AddAutor(autor);
    }

    public Autor? Update(Autor autor)
    {
        return _autorDao.UpdateAutor(autor);
    }

    // true ako autor postoji i jedini je autor bar jedne knjige (tada se ne smije brisati)
    public bool JeJedinAutorNekeKnjige(int autorId)
    {
        Autor? autor = _autorDao.GetAutorById(autorId);
        return autor is not null && _autorDao.JeJedinAutorNekeKnjige(autor);
    }

    // Vraca false ako autor ne postoji ili je jedini autor neke knjige.
    public bool Delete(int autorId)
    {
        if (JeJedinAutorNekeKnjige(autorId)) return false;

        Autor? obrisan = _autorDao.RemoveAutor(autorId);
        if (obrisan is null) return false;

        _izdavacDao.UkloniSefa(obrisan.Id);          // ako je bio šef izdavača, izdavač ostaje bez šefa
        _knjigaAutorDao.UkloniAutoraSvuda(obrisan);  // ukloni autora sa svih knjiga i osvježi fajl veza
        return true;
    }

    public void Subscribe(IObserver observer)
    {
        _autorDao.AutorSubject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _autorDao.AutorSubject.Unsubscribe(observer);
    }
}
