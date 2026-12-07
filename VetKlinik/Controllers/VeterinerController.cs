using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Veterinerlerin listelenmesi, eklenmesi, düzenlenmesi, silinmesi ve haftalık çalışma saatleri.
// Yalnızca admin girebilir.
public class VeterinerController : Controller
{
    private readonly IVeterinerServisi _veterinerServisi;
    private readonly IHizmetServisi _hizmetServisi;
    private readonly IKlinikServisi _klinikServisi;
    private readonly IAktifKullanici _aktifKullanici;

    // Hizmet adlarını göstermek ve formdaki hizmet seçeneklerini çizmek için hizmet
    // servisine, müsaitlik saatlerini kliniğin saatleriyle karşılaştırmak için klinik
    // servisine, yetki kontrolü için de aktif kullanıcıya ihtiyacımız var.
    public VeterinerController(IVeterinerServisi veterinerServisi, IHizmetServisi hizmetServisi,
        IKlinikServisi klinikServisi, IAktifKullanici aktifKullanici)
    {
        _veterinerServisi = veterinerServisi;
        _hizmetServisi = hizmetServisi;
        _klinikServisi = klinikServisi;
        _aktifKullanici = aktifKullanici;
    }

    // GEÇİCİ YETKİ KONTROLÜ: her action'dan önce çalışır (açıklaması HizmetController'da).
    // Identity eklenince bu metot silinip sınıfın üstüne [Authorize(Roles = Roller.Admin)] yazılacak.
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!_aktifKullanici.RolundeMi(Roller.Admin))
        {
            TempData["Hata"] = "Bu sayfa için yönetici olarak giriş yapın.";
            context.Result = RedirectToAction("Index", "Kimlik");
        }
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
        // Attribute'lerin yazamayacağı kurallar (kayıtlara bakmak gerekiyor).
        // Eklemede hariç tutulacak veteriner yok, o yüzden 0.
        KurallariKontrolEt(girdi, 0);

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
        KurallariKontrolEt(girdi, id);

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

    // ---------------- MÜSAİTLİK SAATLERİ ----------------

    // GET /Veteriner/Musaitlik/2
    // Liste ve ekleme formu aynı sayfada. Ekleme ve silme kendi POST action'larına
    // gider, işini yapar ve PRG ile yine bu sayfaya döner.
    [HttpGet]
    public IActionResult Musaitlik(int id)
    {
        Veteriner? veteriner = _veterinerServisi.Getir(id);
        if (veteriner == null)
        {
            return NotFound();
        }

        MusaitlikVM vm = new MusaitlikVM();
        MusaitlikSayfasiniDoldur(vm, veteriner);
        return View(vm);
    }

    // POST /Veteriner/MusaitlikEkle/2
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult MusaitlikEkle(int id, MusaitlikVM girdi)
    {
        Veteriner? veteriner = _veterinerServisi.Getir(id);
        if (veteriner == null)
        {
            return NotFound();
        }

        MusaitlikKurallariniKontrolEt(id, girdi);

        // ModelState geçerliyse üç alan da doludur ([Required]). null kontrollerini yine de
        // yazıyoruz çünkü derleyici [Required]'ı bilmez; bu kontrolleri görünce aşağıdaki
        // .Value satırları için "null olabilir" uyarısı vermez.
        if (!ModelState.IsValid || girdi.Gun == null || girdi.Baslangic == null || girdi.Bitis == null)
        {
            // Form hatalarla tekrar çizilecek. Liste ve ad formdan gelmediği için
            // yeniden dolduruyoruz (Ekle/Duzenle'deki SecenekleriDoldur gibi).
            // Bu action'ın kendi view'ı yok; Musaitlik sayfasını adıyla istiyoruz.
            MusaitlikSayfasiniDoldur(girdi, veteriner);
            return View(nameof(Musaitlik), girdi);
        }

        // .Value : nullable bir değişkenin içindeki asıl değeri verir.
        MusaitlikSaati saat = new MusaitlikSaati
        {
            VeterinerId = id,   // Hangi veterinere ekleneceği formdan değil adresten gelir.
            Gun = girdi.Gun.Value,
            Baslangic = girdi.Baslangic.Value,
            Bitis = girdi.Bitis.Value
        };
        _veterinerServisi.MusaitlikEkle(saat);

        TempData["Mesaj"] = "Çalışma saati eklendi.";
        return RedirectToAction(nameof(Musaitlik), new { id = id });
    }

    // POST /Veteriner/MusaitlikSil/2?saatId=5
    // Silme bir veri değişikliği olduğu için GET link değil, POST form ile yapılır.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult MusaitlikSil(int id, int saatId)
    {
        bool silindi = _veterinerServisi.MusaitlikSil(id, saatId);
        if (!silindi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = "Çalışma saati silindi.";
        return RedirectToAction(nameof(Musaitlik), new { id = id });
    }

    // ---------------- YARDIMCI METOTLAR ----------------
    // private: action değiller, adresleri yok; yalnızca bu controller içinden çağrılırlar.

    // Ekle ve Duzenle'nin ortak kuralları. Hata bulursa ModelState'e ekler;
    // action ardından ModelState.IsValid'e bakıp formu hatalarla geri gösterir.
    private void KurallariKontrolEt(VeterinerFormVM girdi, int haricVeterinerId)
    {
        // E-posta ileride giriş için kullanılacak; iki hesabın aynı e-postası olamaz.
        // Email boş gelirse null olabilir; o durumu [Required] zaten yakalıyor.
        if (girdi.Email != null && _veterinerServisi.EmailKullanimdaMi(girdi.Email, haricVeterinerId))
        {
            ModelState.AddModelError(nameof(VeterinerFormVM.Email), "Bu e-posta adresi başka bir hesapta kullanılıyor.");
        }

        // Hiç hizmet vermeyen veteriner için randevu alınamaz. Hiçbir kutu
        // işaretlenmezse liste null değil boş geldiği için [Required] işe yaramaz;
        // Count ile biz bakıyoruz.
        if (girdi.HizmetIdleri.Count == 0)
        {
            ModelState.AddModelError(nameof(VeterinerFormVM.HizmetIdleri), "En az bir hizmet seçin.");
        }
    }

    // Müsaitlik sayfasında formdan gelmeyen kısımlar: veterinerin adı ve mevcut saatleri.
    private void MusaitlikSayfasiniDoldur(MusaitlikVM vm, Veteriner veteriner)
    {
        Kullanici? hesap = _veterinerServisi.KullaniciGetir(veteriner.KullaniciId);
        vm.VeterinerId = veteriner.Id;
        vm.AdSoyad = hesap?.AdSoyad ?? "";
        vm.Saatler = _veterinerServisi.MusaitlikSaatleriniGetir(veteriner.Id);
    }

    // Yeni çalışma saatinin kayıtlara bakmayı gerektiren kuralları:
    // kliniğin saatleri içinde mi, veterinerin aynı gündeki başka bir aralığıyla çakışıyor mu?
    private void MusaitlikKurallariniKontrolEt(int veterinerId, MusaitlikVM girdi)
    {
        // Basit kurallardan biri bile tutmadıysa (boş alan, bitiş başlangıçtan önce)
        // bunlara bakmanın anlamı yok; önce o hatalar düzeltilmeli.
        if (!ModelState.IsValid || girdi.Gun == null || girdi.Baslangic == null || girdi.Bitis == null)
        {
            return;
        }

        DayOfWeek gun = girdi.Gun.Value;
        TimeOnly baslangic = girdi.Baslangic.Value;
        TimeOnly bitis = girdi.Bitis.Value;
        string gunAdi = CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(gun);

        // 1) Klinik o gün açık mı, aralık açılış ile kapanış arasında mı?
        KlinikCalismaSaati? klinik = _klinikServisi.CalismaSaatleriniGetir()
            .FirstOrDefault(k => k.Gun == gun);
        if (klinik == null || klinik.KapaliMi)
        {
            ModelState.AddModelError(nameof(MusaitlikVM.Gun), $"Klinik {gunAdi} günü kapalı.");
            return;
        }
        if (baslangic < klinik.Acilis || bitis > klinik.Kapanis)
        {
            // string.Empty: hata tek bir alana ait değil, formun üstündeki özette görünür.
            ModelState.AddModelError(string.Empty,
                $"Klinik {gunAdi} günü {klinik.Acilis.ToString("HH:mm")} - {klinik.Kapanis.ToString("HH:mm")} arası açık; saatler bu aralıkta olmalı.");
            return;
        }

        // 2) Çakışma. İki aralık, biri diğeri bitmeden başlıyorsa çakışır:
        //    yeni başlangıç < mevcut bitiş  VE  mevcut başlangıç < yeni bitiş
        // Uç uca eklenen aralıklar (09:00-12:00 ve 12:00-15:00) çakışmış sayılmaz.
        MusaitlikSaati? cakisan = _veterinerServisi.MusaitlikSaatleriniGetir(veterinerId)
            .FirstOrDefault(s => s.Gun == gun && baslangic < s.Bitis && s.Baslangic < bitis);
        if (cakisan != null)
        {
            ModelState.AddModelError(string.Empty,
                $"Bu aralık {gunAdi} günkü {cakisan.Baslangic.ToString("HH:mm")} - {cakisan.Bitis.ToString("HH:mm")} aralığıyla çakışıyor.");
        }
    }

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
