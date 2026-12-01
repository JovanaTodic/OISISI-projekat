using SajamKnjiga.DAO;
using SajamKnjiga.Model;
using SajamKnjiga.Observer;

namespace SajamKnjiga.Controller;

public class KupovinaController
{
    private readonly KupovinaDAO _kupovinaDao;
    private readonly PosetilacDAO _posetilacDao;
    private readonly KnjigaDAO _knjigaDao;

    public KupovinaController(KupovinaDAO kupovinaDao, PosetilacDAO posetilacDao, KnjigaDAO knjigaDao)
    {
        _kupovinaDao = kupovinaDao;
        _posetilacDao = posetilacDao;
        _knjigaDao = knjigaDao;
    }

    public List<Kupovina> GetAllKupovine()
    {
        return _kupovinaDao.GetAllKupovine();
    }

    // Vraca null ako je ocjena van opsega 1-5 ili je posetilac već kupio tu knjigu.
    public Kupovina? Add(Kupovina kupovina)
    {
        if (_posetilacDao.GetPosetilacById(kupovina.PosetilacId) is null) return null;
        if (_knjigaDao.GetKnjigaById(kupovina.KnjigaId) is null) return null;

        Kupovina? dodata = _kupovinaDao.AddKupovina(kupovina);
        if (dodata is not null) OsveziVeze();
        return dodata;
    }

    public Kupovina? Update(Kupovina kupovina)
    {
        Kupovina? izmijenjena = _kupovinaDao.UpdateKupovina(kupovina);
        if (izmijenjena is not null) OsveziVeze();
        return izmijenjena;
    }

    public bool Delete(int kupovinaId)
    {
        Kupovina? obrisana = _kupovinaDao.RemoveKupovina(kupovinaId);
        if (obrisana is null) return false;

        OsveziVeze();
        return true;
    }

    // Kupovina utiče na liste kupovina posetilaca, prosječnu ocjenu i kupce knjiga.
    private void OsveziVeze()
    {
        _posetilacDao.OsveziKupovine();
        _knjigaDao.OsveziKupovine();
    }

    public void Subscribe(IObserver observer)
    {
        _kupovinaDao.KupovinaSubject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _kupovinaDao.KupovinaSubject.Unsubscribe(observer);
    }
}
