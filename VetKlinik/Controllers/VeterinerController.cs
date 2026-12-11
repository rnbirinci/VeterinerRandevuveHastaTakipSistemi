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

    // Formdaki hizmet seçeneklerini çizmek için hizmet servisine, müsaitlik saatlerini
    // kliniğin saatleriyle karşılaştırmak için klinik servisine, yetki kontrolü için de
    // aktif kullanıcıya ihtiyacımız var.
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
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!await _aktifKullanici.RolundeMi(Roller.Admin))
        {
            TempData["Hata"] = "Bu sayfa için yönetici olarak giriş yapın.";
            context.Result = RedirectToAction("Index", "Kimlik");
            return;
        }
        await next();
    }

    // GET /Veteriner
    public async Task<IActionResult> Index()
    {
        // Servis veterinerleri hesapları, hizmetleri, uzmanlıkları ve çalışma saatleriyle birlikte getiriyor
        // (Include). Döngüde veritabanına hiç gidilmiyor; her şey zaten bellekte.
        List<Veteriner> veterinerler = await _veterinerServisi.TumunuGetir();

        List<VeterinerSatirVM> satirlar = new List<VeterinerSatirVM>();
        foreach (Veteriner veteriner in veterinerler)
        {
            satirlar.Add(SatirOlustur(veteriner));
        }
        return View(satirlar);
    }

    // ---------------- EKLE ----------------

    // GET /Veteriner/Ekle
    [HttpGet]
    public async Task<IActionResult> Ekle()
    {
        VeterinerFormVM vm = new VeterinerFormVM();
        await SecenekleriDoldur(vm);
        return View(vm);
    }

    // POST /Veteriner/Ekle
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(VeterinerFormVM girdi)
    {
        // Attribute'lerin yazamayacağı kurallar (kayıtlara bakmak gerekiyor).
        // Eklemede hariç tutulacak veteriner yok, o yüzden 0.
        await KurallariKontrolEt(girdi, 0);

        if (!ModelState.IsValid)
        {
            // Seçenek listeleri formdan gelmez; form tekrar çizilecekse yeniden doldurulmalı.
            await SecenekleriDoldur(girdi);
            return View(girdi);
        }

        // Servis önce giriş hesabını, sonra veteriner kaydını oluşturur.
        Veteriner yeni = await _veterinerServisi.Ekle(girdi.AdSoyad.Trim(), girdi.Email.Trim(),
            girdi.HizmetIdleri, girdi.UzmanlikAlaniIdleri);

        // Çalışma saati olmayan hekimden randevu alınamaz. Saatler ayrı bir sayfada
        // girildiği için admin doğrudan oraya gönderilir.
        TempData["Mesaj"] = $"\"{girdi.AdSoyad}\" eklendi. Şimdi çalışma saatlerini girin.";
        return RedirectToAction(nameof(Musaitlik), new { id = yeni.Id });
    }

    // ---------------- DÜZENLE ----------------

    // GET /Veteriner/Duzenle/2
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        Veteriner? veteriner = await _veterinerServisi.Getir(id);
        if (veteriner == null)
        {
            return NotFound();
        }

        // Formdaki checkbox'lar Id listesiyle çalışıyor; veterinerin hizmet nesnelerinden
        // yalnızca Id'lerini alıyoruz (Select).
        VeterinerFormVM vm = new VeterinerFormVM
        {
            Id = veteriner.Id,
            AdSoyad = veteriner.Kullanici?.AdSoyad ?? "",   // ?. : Kullanici null ise hata vermeden null döner; ?? de onu "" yapar
            Email = veteriner.Kullanici?.Email ?? "",
            HizmetIdleri = veteriner.Hizmetler.Select(h => h.Id).ToList(),
            UzmanlikAlaniIdleri = veteriner.UzmanlikAlanlari.Select(u => u.Id).ToList()
        };
        await SecenekleriDoldur(vm);
        return View(vm);
    }

    // POST /Veteriner/Duzenle/2
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, VeterinerFormVM girdi)
    {
        await KurallariKontrolEt(girdi, id);

        if (!ModelState.IsValid)
        {
            await SecenekleriDoldur(girdi);
            return View(girdi);
        }

        bool guncellendi = await _veterinerServisi.Guncelle(id, girdi.AdSoyad.Trim(), girdi.Email.Trim(),
            girdi.HizmetIdleri, girdi.UzmanlikAlaniIdleri);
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
    public async Task<IActionResult> Sil(int id)
    {
        Veteriner? veteriner = await _veterinerServisi.Getir(id);
        if (veteriner == null)
        {
            return NotFound();
        }

        ViewData["RandevusuVar"] = await _veterinerServisi.RandevusuVarMi(id);
        return View(SatirOlustur(veteriner));
    }

    // POST /Veteriner/Sil/2
    [HttpPost]
    [ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        Veteriner? veteriner = await _veterinerServisi.Getir(id);
        if (veteriner == null)
        {
            return NotFound();
        }

        // Mesajda göstermek için adı ŞİMDİ alıyoruz: Sil metodu giriş hesabını da
        // sildiği için silme işleminden sonra ad artık bulunamaz.
        string adSoyad = veteriner.Kullanici?.AdSoyad ?? "";   // hesap bulunamazsa boş metin

        if (await _veterinerServisi.RandevusuVarMi(id))
        {
            TempData["Hata"] = $"\"{adSoyad}\" silinemez; bu veterinere ait randevular var.";
            return RedirectToAction(nameof(Index));
        }

        await _veterinerServisi.Sil(id);
        TempData["Mesaj"] = $"\"{adSoyad}\" silindi.";
        return RedirectToAction(nameof(Index));
    }

    // ---------------- MÜSAİTLİK SAATLERİ ----------------

    // GET /Veteriner/Musaitlik/2
    // Liste ve ekleme formu aynı sayfada. Ekleme ve silme kendi POST action'larına
    // gider, işini yapar ve PRG ile yine bu sayfaya döner.
    [HttpGet]
    public async Task<IActionResult> Musaitlik(int id)
    {
        Veteriner? veteriner = await _veterinerServisi.Getir(id);
        if (veteriner == null)
        {
            return NotFound();
        }

        MusaitlikVM vm = new MusaitlikVM();
        await MusaitlikSayfasiniDoldur(vm, veteriner);
        return View(vm);
    }

    // POST /Veteriner/MusaitlikEkle/2
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MusaitlikEkle(int id, MusaitlikVM girdi)
    {
        Veteriner? veteriner = await _veterinerServisi.Getir(id);
        if (veteriner == null)
        {
            return NotFound();
        }

        await MusaitlikKurallariniKontrolEt(id, girdi);

        // ModelState geçerliyse üç alan da doludur ([Required]). null kontrollerini yine de
        // yazıyoruz çünkü derleyici [Required]'ı bilmez; bu kontrolleri görünce aşağıdaki
        // .Value satırları için "null olabilir" uyarısı vermez.
        if (!ModelState.IsValid || girdi.Gun == null || girdi.Baslangic == null || girdi.Bitis == null)
        {
            // Form hatalarla tekrar çizilecek. Liste ve ad formdan gelmediği için
            // yeniden dolduruyoruz (Ekle/Duzenle'deki SecenekleriDoldur gibi).
            // Bu action'ın kendi view'ı yok; Musaitlik sayfasını adıyla istiyoruz.
            await MusaitlikSayfasiniDoldur(girdi, veteriner);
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
        await _veterinerServisi.MusaitlikEkle(saat);

        TempData["Mesaj"] = "Çalışma saati eklendi.";
        return RedirectToAction(nameof(Musaitlik), new { id = id });
    }

    // POST /Veteriner/MusaitlikSil/2?saatId=5
    // Silme bir veri değişikliği olduğu için GET link değil, POST form ile yapılır.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MusaitlikSil(int id, int saatId)
    {
        bool silindi = await _veterinerServisi.MusaitlikSil(id, saatId);
        if (!silindi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = "Çalışma saati silindi.";
        return RedirectToAction(nameof(Musaitlik), new { id = id });
    }

    // ---------------- YARDIMCI METOTLAR ----------------
    // private: action değiller, adresleri yok; yalnızca bu controller içinden çağrılırlar.
    // Veritabanına gidenler async (dönüş tipi Task), gitmeyen SatirOlustur normal metot.

    // Ekle ve Duzenle'nin ortak kuralları. Hata bulursa ModelState'e ekler;
    // action ardından ModelState.IsValid'e bakıp formu hatalarla geri gösterir.
    private async Task KurallariKontrolEt(VeterinerFormVM girdi, int haricVeterinerId)
    {
        // E-posta ileride giriş için kullanılacak; iki hesabın aynı e-postası olamaz.
        // Email boş gelirse null olabilir; o durumu [Required] zaten yakalıyor.
        if (girdi.Email != null && await _veterinerServisi.EmailKullanimdaMi(girdi.Email, haricVeterinerId))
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
    private async Task MusaitlikSayfasiniDoldur(MusaitlikVM vm, Veteriner veteriner)
    {
        vm.VeterinerId = veteriner.Id;
        vm.AdSoyad = veteriner.Kullanici?.AdSoyad ?? "";
        vm.Saatler = await _veterinerServisi.MusaitlikSaatleriniGetir(veteriner.Id);
    }

    // Yeni çalışma saatinin kayıtlara bakmayı gerektiren kuralları:
    // kliniğin saatleri içinde mi, veterinerin aynı gündeki başka bir aralığıyla çakışıyor mu?
    private async Task MusaitlikKurallariniKontrolEt(int veterinerId, MusaitlikVM girdi)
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
        List<KlinikCalismaSaati> klinikSaatleri = await _klinikServisi.CalismaSaatleriniGetir();
        KlinikCalismaSaati? klinik = klinikSaatleri.FirstOrDefault(k => k.Gun == gun);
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
        List<MusaitlikSaati> mevcutSaatler = await _veterinerServisi.MusaitlikSaatleriniGetir(veterinerId);
        MusaitlikSaati? cakisan = mevcutSaatler
            .FirstOrDefault(s => s.Gun == gun && baslangic < s.Bitis && s.Baslangic < bitis);
        if (cakisan != null)
        {
            ModelState.AddModelError(string.Empty,
                $"Bu aralık {gunAdi} günkü {cakisan.Baslangic.ToString("HH:mm")} - {cakisan.Bitis.ToString("HH:mm")} aralığıyla çakışıyor.");
        }
    }

    // Formdaki checkbox'lar için hizmet ve uzmanlık listelerini doldurur.
    private async Task SecenekleriDoldur(VeterinerFormVM vm)
    {
        vm.TumHizmetler = await _hizmetServisi.TumunuGetir();
        vm.TumUzmanliklar = await _veterinerServisi.UzmanlikAlanlariniGetir();
    }

    // Bir veterinerin adını, e-postasını, hizmet ve uzmanlık ADLARINI tek bir satırda toplar.
    // Veteriner, Include'larla geldiği için navigation'lar dolu; burada veritabanına gidilmiyor.
    private VeterinerSatirVM SatirOlustur(Veteriner veteriner)
    {
        return new VeterinerSatirVM
        {
            Id = veteriner.Id,
            AdSoyad = veteriner.Kullanici?.AdSoyad ?? "",
            Email = veteriner.Kullanici?.Email ?? "",
            Hizmetler = veteriner.Hizmetler
                .OrderBy(h => h.Ad, StringComparer.CurrentCulture)
                .Select(h => h.Ad)
                .ToList(),
            Uzmanliklar = veteriner.UzmanlikAlanlari
                .OrderBy(u => u.Ad, StringComparer.CurrentCulture)
                .Select(u => u.Ad)
                .ToList(),
            SaatiVar = veteriner.MusaitlikSaatleri.Any()
        };
    }
}
