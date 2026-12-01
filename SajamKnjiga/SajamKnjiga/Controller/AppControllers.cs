using SajamKnjiga.DAO;

namespace SajamKnjiga.Controller;

/*
 * Pravi sve DAO objekte tačno jednom (redoslijed je bitan zbog zavisnosti)
 * i od njih sastavlja controllere. Controlleri dijele ISTE DAO objekte,
 * pa svi vide iste podatke u memoriji.
 */
public class AppControllers
{
    public AdresaController AdresaController { get; }
    public AutorController AutorController { get; }
    public KnjigaController KnjigaController { get; }
    public PosetilacController PosetilacController { get; }
    public IzdavacController IzdavacController { get; }
    public KupovinaController KupovinaController { get; }

    public AppControllers()
    {
        AdresaDAO adresaDao = new AdresaDAO();
        AutorDAO autorDao = new AutorDAO(adresaDao);
        IzdavacDAO izdavacDao = new IzdavacDAO(autorDao);
        KupovinaDAO kupovinaDao = new KupovinaDAO();
        KnjigaDAO knjigaDao = new KnjigaDAO(kupovinaDao, izdavacDao);
        PosetilacDAO posetilacDao = new PosetilacDAO(kupovinaDao, adresaDao);
        knjigaDao.OsveziKupovine();
        KnjigaAutorDAO knjigaAutorDao = new KnjigaAutorDAO(knjigaDao, autorDao);
        ListaZeljaDAO listaZeljaDao = new ListaZeljaDAO(posetilacDao, knjigaDao);
        AdresaController = new AdresaController(adresaDao, autorDao, posetilacDao);

        AutorController = new AutorController(autorDao, izdavacDao, knjigaAutorDao);
        KnjigaController = new KnjigaController(knjigaDao, autorDao, posetilacDao, listaZeljaDao, knjigaAutorDao);
        PosetilacController = new PosetilacController(posetilacDao, knjigaDao, listaZeljaDao);
        IzdavacController = new IzdavacController(izdavacDao, autorDao);
        KupovinaController = new KupovinaController(kupovinaDao, posetilacDao, knjigaDao);
    }
}