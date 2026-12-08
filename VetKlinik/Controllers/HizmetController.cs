using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Hizmetlerin listelenmesi, eklenmesi, düzenlenmesi ve silinmesi. Yalnızca admin girebilir.
public class HizmetController : Controller
{
    private readonly IHizmetServisi _hizmetServisi;
    private readonly IAktifKullanici _aktifKullanici;

    public HizmetController(IHizmetServisi hizmetServisi, IAktifKullanici aktifKullanici)
    {
        _hizmetServisi = hizmetServisi;
        _aktifKullanici = aktifKullanici;
    }

    // GEÇİCİ YETKİ KONTROLÜ
    // OnActionExecutionAsync, Controller sınıfından gelen bir metot: bu controller'daki
    // HER action'dan önce kendiliğinden çalışır. Kontrolü her action'a ayrı ayrı
    // yazmak yerine bir kez burada yazıyoruz.
    //
    // Rol veritabanından okunduğu için async sürümünü kullanıyoruz (OnActionExecuting
    // içinde await yazılamaz). İki yol var:
    //   context.Result'a bir sonuç verip next'i çağırmazsak action hiç çalışmaz, o sonuç döner;
    //   await next() dersek action çalışır.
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

    // GET /Hizmet
    // Bütün action'lar ASYNC: dönüş tipi Task<IActionResult>, servise giden her çağrının önünde await.
    public async Task<IActionResult> Index()
    {
        List<Hizmet> hizmetler = await _hizmetServisi.TumunuGetir();
        return View(hizmetler);
    }

    // ---------------- EKLE ----------------
    // Her form iki action'dan oluşur: GET boş formu gösterir, POST gelen veriyi işler.

    // GET /Hizmet/Ekle
    [HttpGet]
    public IActionResult Ekle()
    {
        return View(new HizmetFormVM());
    }

    // POST /Hizmet/Ekle
    // [ValidateAntiForgeryToken]: form Tag Helper'ı forma gizli bir güvenlik anahtarı
    // koyar; bu attribute o anahtarı kontrol eder. Başka bir sitenin kullanıcı adına
    // bu adrese form göndermesini (CSRF) engeller.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(HizmetFormVM girdi)
    {
        // Buraya gelindiğinde ViewModel'deki attribute kuralları zaten çalıştı,
        // sonuçları ModelState'te bekliyor. Kayıtlara bakmayı gerektiren kuralı
        // da biz kontrol edip aynı yere ekliyoruz. Eklemede hariç tutulacak hizmet yok: 0.
        await AdKuraliniKontrolEt(girdi, 0);

        // Veri hatalıysa formu, kullanıcının yazdıklarıyla birlikte geri göster.
        if (!ModelState.IsValid)
        {
            return View(girdi);
        }

        // Entity'yi biz kuruyoruz; hangi alanın formdan geleceğine biz karar veriyoruz.
        Hizmet hizmet = new Hizmet
        {
            Ad = girdi.Ad.Trim(),
            SureDakika = girdi.SureDakika ?? 0,   // ?? : soldaki null ise sağdakini (0) kullan. ViewModel'de int?, Hizmet'te int.
            Ucret = girdi.Ucret ?? 0              // Doğrulama geçtiyse değer zaten doludur; 0'a hiç düşülmez.
        };
        await _hizmetServisi.Ekle(hizmet);

        // PRG (Post-Redirect-Get): kayıttan sonra View() değil yönlendirme dönüyoruz.
        // View() dönseydik tarayıcıda F5'e basmak formu tekrar gönderip aynı hizmeti
        // ikinci kez eklerdi. Mesaj, yönlendirmeden sonraki isteğe TempData ile taşınır.
        TempData["Mesaj"] = $"\"{hizmet.Ad}\" eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // ---------------- DÜZENLE ----------------

    // GET /Hizmet/Duzenle/3
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        Hizmet? hizmet = await _hizmetServisi.Getir(id);
        if (hizmet == null)
        {
            return NotFound();
        }

        // Formu mevcut değerlerle doldurmak için entity'yi ViewModel'e kopyalıyoruz.
        HizmetFormVM vm = new HizmetFormVM
        {
            Id = hizmet.Id,
            Ad = hizmet.Ad,
            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret
        };
        return View(vm);
    }

    // POST /Hizmet/Duzenle/3
    // Hangi hizmetin güncelleneceği adresteki id'den gelir.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, HizmetFormVM girdi)
    {
        // Hizmetin kendi adı sayılmasın diye kendi id'sini hariç tutuyoruz;
        // yoksa adı değiştirmeden kaydetmek bile "zaten var" hatası verirdi.
        await AdKuraliniKontrolEt(girdi, id);

        if (!ModelState.IsValid)
        {
            return View(girdi);
        }

        Hizmet hizmet = new Hizmet
        {
            Id = id,
            Ad = girdi.Ad.Trim(),
            SureDakika = girdi.SureDakika ?? 0,   // null ise 0 (açıklaması Ekle action'ında)
            Ucret = girdi.Ucret ?? 0
        };

        bool guncellendi = await _hizmetServisi.Guncelle(hizmet);
        if (!guncellendi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = $"\"{hizmet.Ad}\" güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // ---------------- SİL ----------------
    // Silme de iki adımlı: GET "emin misiniz?" sayfasını gösterir, POST siler.
    // Silme işini GET ile yapmak tehlikelidir: bir linke tıklamak, hatta tarayıcının
    // sayfayı önceden yüklemesi bile kaydı silebilirdi.

    // GET /Hizmet/Sil/3
    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        Hizmet? hizmet = await _hizmetServisi.Getir(id);
        if (hizmet == null)
        {
            return NotFound();
        }

        // Randevusu olan hizmet silinemez; onay sayfası bunu önceden söylesin.
        ViewData["RandevusuVar"] = await _hizmetServisi.RandevusuVarMi(id);
        return View(hizmet);
    }

    // POST /Hizmet/Sil/3
    // GET ve POST metotlarının parametreleri aynı (int id) olduğu için C# ikisine
    // aynı adı vermemize izin vermez. Metodun adı SilOnay, ama [ActionName("Sil")]
    // sayesinde adresi yine /Hizmet/Sil.
    [HttpPost]
    [ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        Hizmet? hizmet = await _hizmetServisi.Getir(id);
        if (hizmet == null)
        {
            return NotFound();
        }

        // Onay sayfasında buton gizlense bile bu kontrol burada da şart:
        // istek tarayıcı dışından da gönderilebilir.
        if (await _hizmetServisi.RandevusuVarMi(id))
        {
            TempData["Hata"] = $"\"{hizmet.Ad}\" silinemez; bu hizmete ait randevular var.";
            return RedirectToAction(nameof(Index));
        }

        await _hizmetServisi.Sil(id);
        TempData["Mesaj"] = $"\"{hizmet.Ad}\" silindi.";
        return RedirectToAction(nameof(Index));
    }

    // ---------------- YARDIMCI METOTLAR ----------------

    // "Aynı adda hizmet var mı?" kuralı kayıtlara bakmayı gerektirdiği için attribute
    // ile yazılamaz. Hata bulursa ModelState'e ekler; ilk parametre hatanın hangi
    // alanın altında görüneceği.
    private async Task AdKuraliniKontrolEt(HizmetFormVM girdi, int haricId)
    {
        // Ad boş gelirse null olabilir; o durumu [Required] zaten yakaladığı için atlıyoruz.
        if (girdi.Ad != null && await _hizmetServisi.AyniAdVarMi(girdi.Ad, haricId))
        {
            ModelState.AddModelError(nameof(HizmetFormVM.Ad), "Bu adla bir hizmet zaten var.");
        }
    }
}
