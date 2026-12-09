using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Üyenin kendi evcil hayvanları: listeleme, detay, ekleme, düzenleme, silme.
// Yalnızca üyeler girebilir ve her üye yalnızca kendi hayvanlarını görür.
public class EvcilHayvanController : Controller
{
    private readonly IEvcilHayvanServisi _hayvanServisi;
    private readonly IAktifKullanici _aktifKullanici;

    // Giriş yapan üyenin Id'si. OnActionExecutionAsync her action'dan önce doldurur;
    // action'lar sahibi buradan alır, hiçbir zaman formdan ya da adresten almaz.
    private string _sahipId = "";

    public EvcilHayvanController(IEvcilHayvanServisi hayvanServisi, IAktifKullanici aktifKullanici)
    {
        _hayvanServisi = hayvanServisi;
        _aktifKullanici = aktifKullanici;
    }

    // GEÇİCİ YETKİ KONTROLÜ
    // Hizmet sayfalarındaki kontrolün aynısı, bu kez rol Üye. Bir farkı var: kullanıcıyı
    // yalnızca kontrol etmiyoruz, Id'sini de saklıyoruz. Böylece her action'da
    // "giriş yapan kim?" diye ayrıca sormamız gerekmiyor.
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        Kullanici? kullanici = await _aktifKullanici.Getir();
        if (kullanici == null || kullanici.Rol != Roller.Uye)
        {
            TempData["Hata"] = "Bu sayfa için üye olarak giriş yapın.";
            context.Result = RedirectToAction("Index", "Kimlik");
            return;
        }

        _sahipId = kullanici.Id;
        await next();
    }

    // GET /EvcilHayvan
    public async Task<IActionResult> Index()
    {
        List<EvcilHayvan> hayvanlar = await _hayvanServisi.SahibininHayvanlari(_sahipId);
        return View(hayvanlar);
    }

    // GET /EvcilHayvan/Detay/1
    // YETKİLENDİRME: Adres çubuğuna başka bir üyenin hayvanının Id'si yazılırsa servis
    // null döner (sorgu sahibe göre filtreli) ve 404 veririz. 403 (yasak) yerine 404
    // vermemizin sebebi: 403 "böyle bir hayvan var ama senin değil" demek olurdu.
    // 404 ile başkalarının kayıtları hakkında hiçbir bilgi vermemiş oluyoruz.
    public async Task<IActionResult> Detay(int id)
    {
        EvcilHayvan? hayvan = await _hayvanServisi.DetayGetir(id, _sahipId);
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
        EvcilHayvan? hayvan = await _hayvanServisi.Getir(id, _sahipId);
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
        EvcilHayvan? hayvan = await _hayvanServisi.Getir(id, _sahipId);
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
        EvcilHayvan? hayvan = await _hayvanServisi.Getir(id, _sahipId);
        if (hayvan == null)
        {
            return NotFound();
        }

        if (await _hayvanServisi.RandevusuVarMi(id))
        {
            TempData["Hata"] = $"\"{hayvan.Ad}\" silinemez; randevu kayıtları var.";
            return RedirectToAction(nameof(Index));
        }

        await _hayvanServisi.Sil(id, _sahipId);
        TempData["Mesaj"] = $"\"{hayvan.Ad}\" silindi.";
        return RedirectToAction(nameof(Index));
    }

    // ---------------- YARDIMCI METOTLAR ----------------

    // Üyenin aynı adla iki hayvanı olamaz. Kayıtlara bakmayı gerektirdiği için
    // attribute ile değil, burada kontrol edip ModelState'e ekliyoruz.
    private async Task AdKuraliniKontrolEt(EvcilHayvanFormVM girdi, int haricId)
    {
        if (girdi.Ad != null && await _hayvanServisi.AyniAdVarMi(_sahipId, girdi.Ad, haricId))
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
            SahipId = _sahipId,
            Ad = girdi.Ad.Trim(),
            Tur = girdi.Tur ?? HayvanTuru.Diger,
            Irk = string.IsNullOrWhiteSpace(girdi.Irk) ? null : girdi.Irk.Trim(),
            DogumTarihi = girdi.DogumTarihi ?? DateOnly.FromDateTime(DateTime.Today),
            Kilo = girdi.Kilo ?? 0
        };
    }
}
