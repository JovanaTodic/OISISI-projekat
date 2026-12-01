using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

public class PosetilacController
{
    private readonly PosetilacDAO _posetilacDao;
    private readonly KnjigaDAO _knjigaDao;
    private readonly ListaZeljaDAO _listaZeljaDao;

    public PosetilacController(PosetilacDAO posetilacDao, KnjigaDAO knjigaDao, ListaZeljaDAO listaZeljaDao)
    {
        _posetilacDao = posetilacDao;
        _knjigaDao = knjigaDao;
        _listaZeljaDao = listaZeljaDao;
    }

    public List<Posetilac> GetAllPosetioci()
    {
        return _posetilacDao.GetAllPosetioci();
    }

    // Vraca null ako je broj članske karte već zauzet.
    public Posetilac? Add(Posetilac posetilac)
    {
        return _posetilacDao.AddPosetilac(posetilac);
    }

    // Vraca null ako posetilac ne postoji ili je broj članske karte zauzet.
    public Posetilac? Update(Posetilac posetilac)
    {
        return _posetilacDao.UpdatePosetilac(posetilac);
    }

    // Brisanjem posetioca brišu se njegove kupovine i lista želja.
    public bool Delete(int posetilacId)
    {
        Posetilac? obrisan = _posetilacDao.RemovePosetilac(posetilacId);   // briše i kupovine
        if (obrisan is null) return false;

        _listaZeljaDao.UkloniSvePosetioca(obrisan);
        _knjigaDao.OsveziKupovine();    // knjige više nemaju tog posetioca među kupcima
        return true;
    }

    public bool DodajUListuZelja(int posetilacId, int knjigaId)
    {
        Posetilac? posetilac = _posetilacDao.GetPosetilacById(posetilacId);
        Knjiga? knjiga = _knjigaDao.GetKnjigaById(knjigaId);
        return posetilac is not null && knjiga is not null && _listaZeljaDao.Dodaj(posetilac, knjiga);
    }

    public bool UkloniIzListeZelja(int posetilacId, int knjigaId)
    {
        Posetilac? posetilac = _posetilacDao.GetPosetilacById(posetilacId);
        Knjiga? knjiga = _knjigaDao.GetKnjigaById(knjigaId);
        return posetilac is not null && knjiga is not null && _listaZeljaDao.Ukloni(posetilac, knjiga);
    }

    public void Subscribe(IObserver observer)
    {
        _posetilacDao.PosetilacSubject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _posetilacDao.PosetilacSubject.Unsubscribe(observer);
    }
}
