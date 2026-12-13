using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Üyenin kendi evcil hayvanları: listeleme, detay, ekleme, düzenleme, silme.
// Yalnızca üyeler girebilir ve her üye yalnızca kendi hayvanlarını görür.
[Authorize(Roles = Roller.Uye)]
public class EvcilHayvanController : Controller
{
    private readonly IEvcilHayvanServisi _hayvanServisi;

    // Giriş yapan üyenin Id'si. Giriş çerezinden okunur; sahibi hiçbir zaman formdan ya da
    // adresten almıyoruz. "!": [Authorize] sayesinde buraya giriş yapmadan gelinemez.
    private string SahipId
    {
        get { return User.FindFirstValue(ClaimTypes.NameIdentifier)!; }
    }

    public EvcilHayvanController(IEvcilHayvanServisi hayvanServisi)
    {
        _hayvanServisi = hayvanServisi;
    }

    // GET /EvcilHayvan
    public async Task<IActionResult> Index()
    {
        List<EvcilHayvan> hayvanlar = await _hayvanServisi.SahibininHayvanlari(SahipId);
        return View(hayvanlar);
    }

    // GET /EvcilHayvan/Detay/1
    // YETKİLENDİRME: Adres çubuğuna başka bir üyenin hayvanının Id'si yazılırsa servis
    // null döner (sorgu sahibe göre filtreli) ve 404 veririz. 403 (yasak) yerine 404
    // vermemizin sebebi: 403 "böyle bir hayvan var ama senin değil" demek olurdu.
    // 404 ile başkalarının kayıtları hakkında hiçbir bilgi vermemiş oluyoruz.
    public async Task<IActionResult> Detay(int id)
    {
        EvcilHayvan? hayvan = await _hayvanServisi.DetayGetir(id, SahipId);
        if (hayvan == null)
        {
            return NotFound();
        }
        return View(hayvan);
    }

    // ---------------- EKLE ----------------

    // GET /EvcilHayvan/Ekle
    [HttpGet]
    public IActionResult Ekle()
    {
        return View(new EvcilHayvanFormVM());
    }

    // POST /EvcilHayvan/Ekle
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(EvcilHayvanFormVM girdi)
    {
        await AdKuraliniKontrolEt(girdi, 0);

        if (!ModelState.IsValid)
        {
            return View(girdi);
        }

        EvcilHayvan hayvan = HayvanOlustur(girdi, 0);
        await _hayvanServisi.Ekle(hayvan);

        TempData["Mesaj"] = $"\"{hayvan.Ad}\" eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // ---------------- DÜZENLE ----------------

    // GET /EvcilHayvan/Duzenle/1
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        EvcilHayvan? hayvan = await _hayvanServisi.Getir(id, SahipId);
        if (hayvan == null)
        {
            return NotFound();
        }

        EvcilHayvanFormVM vm = new EvcilHayvanFormVM
        {
            Id = hayvan.Id,
            Ad = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            DogumTarihi = hayvan.DogumTarihi,
            Kilo = hayvan.Kilo
        };
        return View(vm);
    }

    // POST /EvcilHayvan/Duzenle/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, EvcilHayvanFormVM girdi)
    {
        await AdKuraliniKontrolEt(girdi, id);

        if (!ModelState.IsValid)
        {
            return View(girdi);
        }

        // Servis kaydı Id VE sahiple arar. Başka üyenin hayvanının Id'si gönderilirse
        // bulunamaz, false döner ve 404 veririz.
        EvcilHayvan hayvan = HayvanOlustur(girdi, id);
        bool guncellendi = await _hayvanServisi.Guncelle(hayvan);
        if (!guncellendi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = $"\"{hayvan.Ad}\" güncellendi.";
        return RedirectToAction(nameof(Detay), new { id = id });
    }

    // ---------------- SİL ----------------

    // GET /EvcilHayvan/Sil/1
    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        EvcilHayvan? hayvan = await _hayvanServisi.Getir(id, SahipId);
        if (hayvan == null)
        {
            return NotFound();
        }

        ViewData["RandevusuVar"] = await _hayvanServisi.RandevusuVarMi(id);
        return View(hayvan);
    }

    // POST /EvcilHayvan/Sil/1
    [HttpPost]
    [ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        EvcilHayvan? hayvan = await _hayvanServisi.Getir(id, SahipId);
        if (hayvan == null)
        {
            return NotFound();
        }

        if (await _hayvanServisi.RandevusuVarMi(id))
        {
            TempData["Hata"] = $"\"{hayvan.Ad}\" silinemez; randevu kayıtları var.";
            return RedirectToAction(nameof(Index));
        }

        await _hayvanServisi.Sil(id, SahipId);
        TempData["Mesaj"] = $"\"{hayvan.Ad}\" silindi.";
        return RedirectToAction(nameof(Index));
    }

    // ---------------- YARDIMCI METOTLAR ----------------

    // Üyenin aynı adla iki hayvanı olamaz. Kayıtlara bakmayı gerektirdiği için
    // attribute ile değil, burada kontrol edip ModelState'e ekliyoruz.
    private async Task AdKuraliniKontrolEt(EvcilHayvanFormVM girdi, int haricId)
    {
        if (girdi.Ad != null && await _hayvanServisi.AyniAdVarMi(SahipId, girdi.Ad, haricId))
        {
            ModelState.AddModelError(nameof(EvcilHayvanFormVM.Ad), "Bu adla kayıtlı bir hayvanınız zaten var.");
        }
    }

    // Form verisinden entity kurar. Ekle ve Duzenle ikisi de kullanıyor.
    // SahipId formdan değil, giriş yapan üyeden geliyor.
    private EvcilHayvan HayvanOlustur(EvcilHayvanFormVM girdi, int id)
    {
        // Doğrulama geçtiyse nullable alanlar doludur; ?? yalnızca derleyiciyi rahatlatır.
        return new EvcilHayvan
        {
            Id = id,
            SahipId = SahipId,
            Ad = girdi.Ad.Trim(),
            Tur = girdi.Tur ?? HayvanTuru.Diger,
            Irk = string.IsNullOrWhiteSpace(girdi.Irk) ? null : girdi.Irk.Trim(),
            DogumTarihi = girdi.DogumTarihi ?? DateOnly.FromDateTime(DateTime.Today),
            Kilo = girdi.Kilo ?? 0
        };
    }
}
