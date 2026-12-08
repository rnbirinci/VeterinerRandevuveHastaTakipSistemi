using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Controllers;

// GEÇİCİ GİRİŞ SAYFASI: parola yok, listeden bir kullanıcı seçilip onun yerine geçiliyor.
// Amaç, giriş sistemi gelmeden rollere göre değişen sayfaları yazıp deneyebilmek.
// Identity eklenince bu controller, view'ı ve SessionAktifKullanici silinecek.
public class KimlikController : Controller
{
    private readonly IKullaniciServisi _kullaniciServisi;
    private readonly IAktifKullanici _aktifKullanici;

    public KimlikController(IKullaniciServisi kullaniciServisi, IAktifKullanici aktifKullanici)
    {
        _kullaniciServisi = kullaniciServisi;
        _aktifKullanici = aktifKullanici;
    }

    // GET /Kimlik
    public async Task<IActionResult> Index()
    {
        // Listede şu an giriş yapmış olanı işaretlemek için.
        Kullanici? aktif = await _aktifKullanici.Getir();
        ViewData["AktifId"] = aktif?.Id;
        return View(await _kullaniciServisi.TumunuGetir());
    }

    // POST /Kimlik/Giris
    // Giriş, sunucudaki durumu (session) değiştirdiği için POST ile yapılır.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(string kullaniciId)
    {
        Kullanici? kullanici = await _kullaniciServisi.Getir(kullaniciId);
        if (kullanici == null)
        {
            return NotFound();
        }

        // Session'a yalnızca Id'yi yazıyoruz. ISession string ve int saklayabilir;
        // Id zaten string olduğu için SetString yeterli.
        HttpContext.Session.SetString(SessionAktifKullanici.SessionAnahtari, kullanici.Id);

        TempData["Mesaj"] = $"{kullanici.AdSoyad} ({Roller.GorunenAd(kullanici.Rol)}) olarak giriş yapıldı.";
        return RedirectToAction("Index", "Home");
    }

    // POST /Kimlik/Cikis
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cikis()
    {
        // Yalnızca giriş anahtarını siliyoruz; session'da başka veri varsa durur.
        HttpContext.Session.Remove(SessionAktifKullanici.SessionAnahtari);

        TempData["Mesaj"] = "Çıkış yapıldı.";
        return RedirectToAction("Index", "Home");
    }
}
