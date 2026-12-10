using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Bir evcil hayvanın aşı kayıtlarını ekleme, düzenleme ve silme.
//
// Ayrı bir liste sayfası yok: kayıtlar hayvanın detay sayfasında listeleniyor
// (/EvcilHayvan/Detay/1). Her işlemden sonra oraya geri dönüyoruz.
public class AsiKaydiController : Controller
{
    private readonly IAsiKaydiServisi _asiServisi;
    private readonly IEvcilHayvanServisi _hayvanServisi;
    private readonly IAktifKullanici _aktifKullanici;

    // Giriş yapan üyenin Id'si; OnActionExecutionAsync doldurur.
    private string _sahipId = "";

    public AsiKaydiController(IAsiKaydiServisi asiServisi, IEvcilHayvanServisi hayvanServisi,
        IAktifKullanici aktifKullanici)
    {
        _asiServisi = asiServisi;
        _hayvanServisi = hayvanServisi;
        _aktifKullanici = aktifKullanici;
    }

    // GEÇİCİ YETKİ KONTROLÜ: evcil hayvan sayfalarındakinin aynısı.
    // Identity eklenince bunun yerine sınıfın üstüne [Authorize(Roles = Roller.Uye)] gelecek.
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

    // ---------------- EKLE ----------------

    // GET /AsiKaydi/Ekle?hayvanId=1
    // Hayvanın Id'si adresten geliyor. Başka üyenin hayvanının Id'si yazılırsa
    // servis null döner ve 404 veririz.
    [HttpGet]
    public async Task<IActionResult> Ekle(int hayvanId)
    {
        EvcilHayvan? hayvan = await _hayvanServisi.Getir(hayvanId, _sahipId);
        if (hayvan == null)
        {
            return NotFound();
        }

        AsiKaydiFormVM vm = new AsiKaydiFormVM
        {
            HayvanId = hayvan.Id,
            HayvanAdi = hayvan.Ad,
            YapildigiTarih = DateOnly.FromDateTime(DateTime.Today)   // çoğu kayıt bugün girilir
        };
        return View(vm);
    }

    // POST /AsiKaydi/Ekle?hayvanId=1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(int hayvanId, AsiKaydiFormVM girdi)
    {
        EvcilHayvan? hayvan = await _hayvanServisi.Getir(hayvanId, _sahipId);
        if (hayvan == null)
        {
            return NotFound();
        }

        // Form hatalıysa sayfa yeniden çizilecek; başlıktaki ad veritabanından gelsin.
        girdi.HayvanId = hayvan.Id;
        girdi.HayvanAdi = hayvan.Ad;

        DogumTarihiKuraliniKontrolEt(girdi, hayvan);

        if (!ModelState.IsValid)
        {
            return View(girdi);
        }

        AsiKaydi kayit = KayitOlustur(girdi, 0, hayvan.Id);
        AsiKaydi? eklenen = await _asiServisi.Ekle(kayit, _sahipId);
        if (eklenen == null)
        {
            return NotFound();
        }

        TempData["Mesaj"] = $"\"{kayit.AsiAdi}\" kaydı eklendi.";
        return RedirectToAction("Detay", "EvcilHayvan", new { id = hayvan.Id });
    }

    // ---------------- DÜZENLE ----------------

    // GET /AsiKaydi/Duzenle/5
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        AsiKaydi? kayit = await _asiServisi.Getir(id, _sahipId);
        if (kayit == null)
        {
            return NotFound();
        }

        AsiKaydiFormVM vm = new AsiKaydiFormVM
        {
            Id = kayit.Id,
            HayvanId = kayit.EvcilHayvanId,
            HayvanAdi = kayit.EvcilHayvan?.Ad ?? "",
            AsiAdi = kayit.AsiAdi,
            YapildigiTarih = kayit.YapildigiTarih,
            SonrakiDozTarihi = kayit.SonrakiDozTarihi
        };
        return View(vm);
    }

    // POST /AsiKaydi/Duzenle/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, AsiKaydiFormVM girdi)
    {
        // Kaydın hangi hayvana ait olduğunu formdan değil veritabanından öğreniyoruz.
        AsiKaydi? mevcut = await _asiServisi.Getir(id, _sahipId);
        if (mevcut == null || mevcut.EvcilHayvan == null)
        {
            return NotFound();
        }

        girdi.HayvanId = mevcut.EvcilHayvanId;
        girdi.HayvanAdi = mevcut.EvcilHayvan.Ad;

        DogumTarihiKuraliniKontrolEt(girdi, mevcut.EvcilHayvan);

        if (!ModelState.IsValid)
        {
            return View(girdi);
        }

        AsiKaydi kayit = KayitOlustur(girdi, id, mevcut.EvcilHayvanId);
        bool guncellendi = await _asiServisi.Guncelle(kayit, _sahipId);
        if (!guncellendi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = $"\"{kayit.AsiAdi}\" kaydı güncellendi.";
        return RedirectToAction("Detay", "EvcilHayvan", new { id = mevcut.EvcilHayvanId });
    }

    // ---------------- SİL ----------------

    // GET /AsiKaydi/Sil/5
    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        AsiKaydi? kayit = await _asiServisi.Getir(id, _sahipId);
        if (kayit == null)
        {
            return NotFound();
        }
        return View(kayit);
    }

    // POST /AsiKaydi/Sil/5
    [HttpPost]
    [ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        AsiKaydi? kayit = await _asiServisi.Getir(id, _sahipId);
        if (kayit == null)
        {
            return NotFound();
        }

        await _asiServisi.Sil(id, _sahipId);
        TempData["Mesaj"] = $"\"{kayit.AsiAdi}\" kaydı silindi.";
        return RedirectToAction("Detay", "EvcilHayvan", new { id = kayit.EvcilHayvanId });
    }

    // ---------------- YARDIMCI METOTLAR ----------------

    // Aşı, hayvan doğmadan yapılmış olamaz. Bu kural hayvanın doğum tarihine
    // bağlı; ViewModel hayvanı bilmediği için kontrol controller'da.
    private void DogumTarihiKuraliniKontrolEt(AsiKaydiFormVM girdi, EvcilHayvan hayvan)
    {
        if (girdi.YapildigiTarih < hayvan.DogumTarihi)
        {
            ModelState.AddModelError(nameof(AsiKaydiFormVM.YapildigiTarih),
                $"Aşı tarihi, {hayvan.Ad} adlı hayvanın doğum tarihinden ({hayvan.DogumTarihi:d MMMM yyyy}) önce olamaz.");
        }
    }

    // Form verisinden entity kurar. Hayvanın Id'si formdan değil, doğrulanmış kayıttan gelir.
    private AsiKaydi KayitOlustur(AsiKaydiFormVM girdi, int id, int hayvanId)
    {
        return new AsiKaydi
        {
            Id = id,
            EvcilHayvanId = hayvanId,
            AsiAdi = girdi.AsiAdi.Trim(),
            YapildigiTarih = girdi.YapildigiTarih ?? DateOnly.FromDateTime(DateTime.Today),
            SonrakiDozTarihi = girdi.SonrakiDozTarihi
        };
    }
}
