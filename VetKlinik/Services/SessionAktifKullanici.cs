using VetKlinik.Models;

namespace VetKlinik.Services;

// GEÇİCİ: IAktifKullanici'nin session ile çalışan hali. Identity eklenince
// bu sınıf ve KimlikController silinecek, yerine Identity'yi kullanan bir sınıf gelecek.
//
// Giriş yapınca session'a yalnızca kullanıcının Id'si yazılır. Ad ve rol her
// istekte bu Id ile veritabanından okunur; böylece kullanıcı silinirse
// ya da adı değişirse session'da eski bilgi kalmaz.
public class SessionAktifKullanici : IAktifKullanici
{
    // Session'daki anahtarın adı. KimlikController da aynı sabiti kullanır;
    // iki yerde elle "AktifKullaniciId" yazıp birinde yanlış yazma riski olmaz.
    public const string SessionAnahtari = "AktifKullaniciId";

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IKullaniciServisi _kullaniciServisi;

    // Controller'larda session'a HttpContext.Session ile ulaşıyoruz. Bu sınıf bir
    // controller olmadığı için HttpContext'i yok; o anki isteğe IHttpContextAccessor
    // üzerinden ulaşıyor. Program.cs'te AddHttpContextAccessor() ile kaydedildi.
    public SessionAktifKullanici(IHttpContextAccessor httpContextAccessor, IKullaniciServisi kullaniciServisi)
    {
        _httpContextAccessor = httpContextAccessor;
        _kullaniciServisi = kullaniciServisi;
    }

    public async Task<Kullanici?> Getir()
    {
        string? kullaniciId = _httpContextAccessor.HttpContext?.Session.GetString(SessionAnahtari);
        if (kullaniciId == null)
        {
            return null;   // session'da Id yok: giriş yapılmamış
        }
        return await _kullaniciServisi.Getir(kullaniciId);
    }

    public async Task<bool> RolundeMi(string rol)
    {
        Kullanici? kullanici = await Getir();
        return kullanici != null && kullanici.Rol == rol;
    }
}
