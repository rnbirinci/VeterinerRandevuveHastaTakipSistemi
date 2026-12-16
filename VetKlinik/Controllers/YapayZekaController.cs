using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using VetKlinik.Mcp;
using VetKlinik.Models;

namespace VetKlinik.Controllers;

// Üyenin, yapay zeka asistanını kendi hesabına bağlamak için anahtar aldığı sayfa.
[Authorize(Roles = Roller.Uye)]
public class YapayZekaController : Controller
{
    private readonly IOptionsMonitor<BearerTokenOptions> _anahtarAyarlari;

    public YapayZekaController(IOptionsMonitor<BearerTokenOptions> anahtarAyarlari)
    {
        _anahtarAyarlari = anahtarAyarlari;
    }

    // GET /YapayZeka
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    // POST /YapayZeka/AnahtarOlustur
    // NoStore: anahtarın yazdığı sayfa tarayıcının önbelleğinde kalmasın.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult AnahtarOlustur()
    {
        AuthenticationProperties ozellikler = new AuthenticationProperties
        {
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(McpAnahtari.GecerlilikSaati)
        };

        // Anahtar, giriş yapan üyenin kimliğinin şifrelenmiş halidir. Şifreyi yalnızca bu
        // uygulama çözebilir; içeriği değiştirilirse geçersiz olur. Veritabanına kaydedilmez.
        AuthenticationTicket kimlik = new AuthenticationTicket(User, ozellikler, McpAnahtari.Sema);
        string anahtar = _anahtarAyarlari.Get(McpAnahtari.Sema).BearerTokenProtector.Protect(kimlik);

        ViewData["Anahtar"] = anahtar;
        return View("Index");
    }
}
