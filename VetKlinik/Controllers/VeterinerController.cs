using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Veterinerlerin listelenmesi, eklenmesi, düzenlenmesi ve silinmesi.
// İleride yalnızca Admin rolü erişebilecek.
public class VeterinerController : Controller
{
    private readonly IVeterinerServisi _veterinerServisi;
    private readonly IHizmetServisi _hizmetServisi;

    // Hizmet adlarını göstermek ve formdaki hizmet seçeneklerini çizmek için
    // hizmet servisine de ihtiyacımız var; ikisini de constructor'dan istiyoruz.
    public VeterinerController(IVeterinerServisi veterinerServisi, IHizmetServisi hizmetServisi)
    {
        _veterinerServisi = veterinerServisi;
        _hizmetServisi = hizmetServisi;
    }

    // GET /Veteriner
    public IActionResult Index()
    {
        List<VeterinerSatirVM> satirlar = new List<VeterinerSatirVM>();
        foreach (Veteriner veteriner in _veterinerServisi.TumunuGetir())
        {
            satirlar.Add(SatirOlustur(veteriner));
        }
        return View(satirlar);
    }

    // ---------------- EKLE ----------------

    // GET /Veteriner/Ekle
    [HttpGet]
    public IActionResult Ekle()
    {
        VeterinerFormVM vm = new VeterinerFormVM();
        SecenekleriDoldur(vm);
        return View(vm);
    }

    // POST /Veteriner/Ekle
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle(VeterinerFormVM girdi)
    {
        if (!ModelState.IsValid)
        {
            // Seçenek listeleri formdan gelmez; form tekrar çizilecekse yeniden doldurulmalı.
            SecenekleriDoldur(girdi);
            return View(girdi);
        }

        Veteriner veteriner = new Veteriner
        {
            HizmetIdleri = girdi.HizmetIdleri,
            UzmanlikAlaniIdleri = girdi.UzmanlikAlaniIdleri
        };
        // Servis önce giriş hesabını, sonra veteriner kaydını oluşturur.
        _veterinerServisi.Ekle(veteriner, girdi.AdSoyad.Trim(), girdi.Email.Trim());

        TempData["Mesaj"] = $"\"{girdi.AdSoyad}\" eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // ---------------- DÜZENLE ----------------

    // GET /Veteriner/Duzenle/2
    [HttpGet]
    public IActionResult Duzenle(int id)
    {
        Veteriner? veteriner = _veterinerServisi.Getir(id);
        if (veteriner == null)
        {
            return NotFound();
        }

        Kullanici? hesap = _veterinerServisi.KullaniciGetir(veteriner.KullaniciId);
        VeterinerFormVM vm = new VeterinerFormVM
        {
            Id = veteriner.Id,
            AdSoyad = hesap?.AdSoyad ?? "",   // ?. : hesap null ise hata vermeden null döner; ?? de onu "" yapar
            Email = hesap?.Email ?? "",
            HizmetIdleri = veteriner.HizmetIdleri,
            UzmanlikAlaniIdleri = veteriner.UzmanlikAlaniIdleri
        };
        SecenekleriDoldur(vm);
        return View(vm);
    }

    // POST /Veteriner/Duzenle/2
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Duzenle(int id, VeterinerFormVM girdi)
    {
        if (!ModelState.IsValid)
        {
            SecenekleriDoldur(girdi);
            return View(girdi);
        }

        Veteriner veteriner = new Veteriner
        {
            Id = id,
            HizmetIdleri = girdi.HizmetIdleri,
            UzmanlikAlaniIdleri = girdi.UzmanlikAlaniIdleri
        };

        bool guncellendi = _veterinerServisi.Guncelle(veteriner, girdi.AdSoyad.Trim(), girdi.Email.Trim());
        if (!guncellendi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = $"\"{girdi.AdSoyad}\" güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // ---------------- SİL ----------------

    // GET /Veteriner/Sil/2
    [HttpGet]
    public IActionResult Sil(int id)
    {
        Veteriner? veteriner = _veterinerServisi.Getir(id);
        if (veteriner == null)
        {
            return NotFound();
        }

        ViewData["RandevusuVar"] = _veterinerServisi.RandevusuVarMi(id);
        return View(SatirOlustur(veteriner));
    }

    // POST /Veteriner/Sil/2
    [HttpPost]
    [ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public IActionResult SilOnay(int id)
    {
        Veteriner? veteriner = _veterinerServisi.Getir(id);
        if (veteriner == null)
        {
            return NotFound();
        }

        // Mesajda göstermek için adı ŞİMDİ alıyoruz: Sil metodu giriş hesabını da
        // sildiği için silme işleminden sonra ad artık bulunamaz.
        Kullanici? hesap = _veterinerServisi.KullaniciGetir(veteriner.KullaniciId);
        string adSoyad = hesap?.AdSoyad ?? "";   // hesap bulunamazsa boş metin

        if (_veterinerServisi.RandevusuVarMi(id))
        {
            TempData["Hata"] = $"\"{adSoyad}\" silinemez; bu veterinere ait randevular var.";
            return RedirectToAction(nameof(Index));
        }

        _veterinerServisi.Sil(id);
        TempData["Mesaj"] = $"\"{adSoyad}\" silindi.";
        return RedirectToAction(nameof(Index));
    }

    // ---------------- YARDIMCI METOTLAR ----------------
    // private: action değiller, adresleri yok; yalnızca bu controller içinden çağrılırlar.

    // Formdaki checkbox'lar için hizmet ve uzmanlık listelerini doldurur.
    private void SecenekleriDoldur(VeterinerFormVM vm)
    {
        vm.TumHizmetler = _hizmetServisi.TumunuGetir();
        vm.TumUzmanliklar = _veterinerServisi.UzmanlikAlanlariniGetir();
    }

    // Bir veterinerin adını, e-postasını, hizmet ve uzmanlık ADLARINI tek bir satırda toplar.
    private VeterinerSatirVM SatirOlustur(Veteriner veteriner)
    {
        Kullanici? hesap = _veterinerServisi.KullaniciGetir(veteriner.KullaniciId);

        // Id listesindeki her Id'yi, tam listedeki karşılığının adıyla değiştiriyoruz.
        List<string> hizmetAdlari = _hizmetServisi.TumunuGetir()
            .Where(h => veteriner.HizmetIdleri.Contains(h.Id))
            .Select(h => h.Ad)
            .ToList();

        List<string> uzmanlikAdlari = _veterinerServisi.UzmanlikAlanlariniGetir()
            .Where(u => veteriner.UzmanlikAlaniIdleri.Contains(u.Id))
            .Select(u => u.Ad)
            .ToList();

        return new VeterinerSatirVM
        {
            Id = veteriner.Id,
            AdSoyad = hesap?.AdSoyad ?? "",
            Email = hesap?.Email ?? "",
            Hizmetler = hizmetAdlari,
            Uzmanliklar = uzmanlikAdlari
        };
    }
}
