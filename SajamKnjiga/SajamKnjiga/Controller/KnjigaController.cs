using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

public class KnjigaController
{
    private readonly KnjigaDAO _knjigaDao;
    private readonly AutorDAO _autorDao;
    private readonly PosetilacDAO _posetilacDao;
    private readonly ListaZeljaDAO _listaZeljaDao;
    private readonly KnjigaAutorDAO _knjigaAutorDao;

    public KnjigaController(KnjigaDAO knjigaDao, AutorDAO autorDao, PosetilacDAO posetilacDao,
                            ListaZeljaDAO listaZeljaDao, KnjigaAutorDAO knjigaAutorDao)
    {
        _knjigaDao = knjigaDao;
        _autorDao = autorDao;
        _posetilacDao = posetilacDao;
        _listaZeljaDao = listaZeljaDao;
        _knjigaAutorDao = knjigaAutorDao;
    }

    public List<Knjiga> GetAllKnjige()
    {
        return _knjigaDao.GetAllKnjige();
    }

    // Sve knjige, sortirane po zadatoj koloni (prazan kriterijum = redosled iz fajla).
    public List<Knjiga> GetAllKnjige(string sortCriteria, SortDirection sortDirection)
    {
        return _knjigaDao.GetAllKnjige(1, int.MaxValue, sortCriteria, sortDirection);
    }

    public bool IsbnPostoji(string isbn, int ignoreId = 0)
    {
        return _knjigaDao.IsbnPostoji(isbn, ignoreId);
    }

    // Knjiga mora imati bar jednog autora. Vraca null ako nema autora, ISBN vec postoji ili izdavac ne postoji.
    public Knjiga? Add(Knjiga knjiga, List<int> autorIds)
    {
        List<Autor> autori = autorIds
            .Select(id => _autorDao.GetAutorById(id))
            .OfType<Autor>()
            .Distinct()
            .ToList();
        if (autori.Count == 0) return null;

        Knjiga? dodata = _knjigaDao.AddKnjiga(knjiga);
        if (dodata is null) return null;

        foreach (Autor autor in autori)
            _knjigaAutorDao.DodajAutora(dodata, autor);
        return dodata;
    }

    public Knjiga? Update(Knjiga knjiga)
    {
        return _knjigaDao.UpdateKnjiga(knjiga);
    }

    public bool DodajAutora(int knjigaId, int autorId)
    {
        Knjiga? knjiga = _knjigaDao.GetKnjigaById(knjigaId);
        Autor? autor = _autorDao.GetAutorById(autorId);
        return knjiga is not null && autor is not null && _knjigaAutorDao.DodajAutora(knjiga, autor);
    }

    // Knjiga mora ostati bar sa jednim autorom, pa vraca false ako je to posljednji autor.
    public bool UkloniAutora(int knjigaId, int autorId)
    {
        Knjiga? knjiga = _knjigaDao.GetKnjigaById(knjigaId);
        Autor? autor = _autorDao.GetAutorById(autorId);
        return knjiga is not null && autor is not null && _knjigaAutorDao.UkloniAutora(knjiga, autor);
    }

    // Brisanjem knjige brišu se i njene kupovine, a knjiga nestaje i sa listi želja i iz veza sa autorima.
    public bool Delete(int knjigaId)
    {
        Knjiga? obrisana = _knjigaDao.RemoveKnjiga(knjigaId);   // briše i kupovine te knjige
        if (obrisana is null) return false;

        _posetilacDao.OsveziKupovine();                 // kupovine su obrisane, osvježi liste kupovina posetilaca
        _listaZeljaDao.UkloniSveKnjige(obrisana);       // ukloni knjigu sa svih listi želja
        _knjigaAutorDao.Sacuvaj();                      // osvježi fajl veza knjiga-autor
        return true;
    }

    public void Subscribe(IObserver observer)
    {
        _knjigaDao.KnjigaSubject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _knjigaDao.KnjigaSubject.Unsubscribe(observer);
    }
}
