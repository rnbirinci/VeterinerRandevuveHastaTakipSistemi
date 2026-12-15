using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Admin paneli: özet sayılar, yönetim sayfalarına linkler ve kliniğin çalışma saatleri.
// Hizmet, veteriner ve randevu yönetiminin kendi controller'ları var; panel onlara link verir.
[Authorize(Roles = Roller.Admin)]
public class AdminController : Controller
{
    private readonly IRandevuServisi _randevuServisi;
    private readonly IVeterinerServisi _veterinerServisi;
    private readonly IHizmetServisi _hizmetServisi;
    private readonly IKlinikServisi _klinikServisi;
    private readonly UserManager<Kullanici> _userManager;

    public AdminController(IRandevuServisi randevuServisi, IVeterinerServisi veterinerServisi,
        IHizmetServisi hizmetServisi, IKlinikServisi klinikServisi, UserManager<Kullanici> userManager)
    {
        _randevuServisi = randevuServisi;
        _veterinerServisi = veterinerServisi;
        _hizmetServisi = hizmetServisi;
        _klinikServisi = klinikServisi;
        _userManager = userManager;
    }

    // GET /Admin
    public async Task<IActionResult> Index()
    {
        // null: bir hekime göre süzme, bütün randevuları getir.
        List<Randevu> randevular = await _randevuServisi.YonetimRandevulari(null);
        List<Veteriner> veterinerler = await _veterinerServisi.TumunuGetir();
        List<Hizmet> hizmetler = await _hizmetServisi.TumunuGetir();
        IList<Kullanici> uyeler = await _userManager.GetUsersInRoleAsync(Roller.Uye);

        AdminPanelVM vm = new AdminPanelVM
        {
            BekleyenRandevuSayisi = randevular.Count(r => r.Durum == RandevuDurumu.Bekliyor),
            // Reddedilen ve iptal edilen randevular yapılmayacağı için sayılmaz.
            BugunkuRandevuSayisi = randevular.Count(r => r.Baslangic.Date == DateTime.Today
                && r.Durum != RandevuDurumu.Reddedildi && r.Durum != RandevuDurumu.IptalEdildi),
            VeterinerSayisi = veterinerler.Count,
            HizmetSayisi = hizmetler.Count,
            UyeSayisi = uyeler.Count,
            CalismaSaatleri = await _klinikServisi.CalismaSaatleriniGetir()
        };
        return View(vm);
    }

    // GET /Admin/HizmetRaporu
    // Modeli yok: sayfa verisini JavaScript ile REST API'den alıyor (RaporlarController).
    public IActionResult HizmetRaporu()
    {
        return View();
    }

    // ---------------- KLİNİK ÇALIŞMA SAATLERİ ----------------

    // GET /Admin/CalismaSaatiDuzenle/2
    [HttpGet]
    public async Task<IActionResult> CalismaSaatiDuzenle(int id)
    {
        KlinikCalismaSaati? saat = await _klinikServisi.CalismaSaatiGetir(id);
        if (saat == null)
        {
            return NotFound();
        }

        CalismaSaatiFormVM vm = new CalismaSaatiFormVM
        {
            Id = saat.Id,
            GunAdi = GunAdiBul(saat.Gun),
            KapaliMi = saat.KapaliMi,
            Acilis = saat.Acilis,
            Kapanis = saat.Kapanis
        };
        return View(vm);
    }

    // POST /Admin/CalismaSaatiDuzenle/2
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CalismaSaatiDuzenle(int id, CalismaSaatiFormVM girdi)
    {
        KlinikCalismaSaati? saat = await _klinikServisi.CalismaSaatiGetir(id);
        if (saat == null)
        {
            return NotFound();
        }
        girdi.GunAdi = GunAdiBul(saat.Gun);   // form hatayla geri dönerse başlıkta lazım

        // null kontrolü derleyici için: [Required] geçtiyse ikisi de doludur.
        if (!ModelState.IsValid || girdi.Acilis == null || girdi.Kapanis == null)
        {
            return View(girdi);
        }

        // Hekimlerin saatlerine bakan kural serviste.
        string? hata = await _klinikServisi.CalismaSaatiniGuncelle(id, girdi.Acilis.Value,
            girdi.Kapanis.Value, girdi.KapaliMi);
        if (hata != null)
        {
            ModelState.AddModelError(string.Empty, hata);
            return View(girdi);
        }

        TempData["Mesaj"] = $"{girdi.GunAdi} gününün çalışma saatleri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // "Pazartesi", "Salı"... Kültür Program.cs'te tr-TR'ye sabitlendiği için adlar Türkçe.
    private static string GunAdiBul(DayOfWeek gun)
    {
        return CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(gun);
    }
}
