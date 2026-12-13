using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Randevuların klinik tarafı: onaylama, reddetme, tamamlama ve muayene notu.
//
// Veteriner ve admin aynı sayfaları kullanıyor. Aralarındaki fark:
//   Veteriner: yalnızca kendi randevularını görür; tamamlar ve muayene notu girer.
//   Admin:     bütün randevuları görür; onaylar ya da reddeder, muayene notu giremez.
//
// Üyenin sayfaları ayrı bir controller'da (RandevuController).
[Authorize(Roles = Roller.Veteriner + "," + Roller.Admin)]   // virgül "ya da" demek
public class RandevuYonetimController : Controller
{
    private readonly IRandevuServisi _randevuServisi;
    private readonly IVeterinerServisi _veterinerServisi;

    // Giriş yapan hekimin Veteriner.Id'si; admin giriş yaptıysa null (bütün randevular).
    // OnActionExecutionAsync doldurur.
    private int? _veterinerId;

    public RandevuYonetimController(IRandevuServisi randevuServisi, IVeterinerServisi veterinerServisi)
    {
        _randevuServisi = randevuServisi;
        _veterinerServisi = veterinerServisi;
    }

    // Her action'dan önce çalışır ve giriş yapan hekimin hangi veteriner olduğunu bulur.
    // Rol kontrolü burada değil; [Authorize] bundan da önce çalışıp onu yapıyor.
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (User.IsInRole(Roller.Veteriner))
        {
            string kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            Veteriner? veteriner = await _veterinerServisi.KullaniciyaGoreGetir(kullaniciId);
            if (veteriner == null)
            {
                // Burada durmak önemli: _veterinerId null kalsaydı bu kullanıcı
                // admin gibi bütün randevuları görürdü.
                TempData["Hata"] = "Hesabınıza bağlı bir veteriner kaydı yok.";
                context.Result = RedirectToAction("Index", "Home");
                return;
            }
            _veterinerId = veteriner.Id;
        }

        await next();
    }

    // GET /RandevuYonetim
    public async Task<IActionResult> Index()
    {
        // Servis tarihe göre eskiden yeniye sıralı getiriyor.
        List<Randevu> randevular = await _randevuServisi.YonetimRandevulari(_veterinerId);

        RandevuYonetimVM vm = new RandevuYonetimVM
        {
            // Bekleyenlerde en yakın tarihli en üstte, diğerlerinde en yeni en üstte.
            Bekleyenler = randevular.Where(r => r.Durum == RandevuDurumu.Bekliyor).ToList(),
            Digerleri = randevular.Where(r => r.Durum != RandevuDurumu.Bekliyor)
                .OrderByDescending(r => r.Baslangic)
                .ToList()
        };
        return View(vm);
    }

    // GET /RandevuYonetim/Detay/3
    // Hekim başka bir hekimin randevusunu isterse servis null döner, 404 veririz.
    public async Task<IActionResult> Detay(int id)
    {
        Randevu? randevu = await _randevuServisi.YonetimIcinGetir(id, _veterinerId);
        if (randevu == null)
        {
            return NotFound();
        }

        // Tamamlama ve not butonları yalnızca hekime gösterilir.
        ViewData["HekimMi"] = _veterinerId != null;
        return View(randevu);
    }

    // ---------------- ONAY VE RET ----------------

    // POST /RandevuYonetim/Onayla/3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Onayla(int id)
    {
        string? hata = await _randevuServisi.Onayla(id, _veterinerId);
        return DetayaDon(id, hata, "Randevu onaylandı.");
    }

    // POST /RandevuYonetim/Reddet/3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reddet(int id)
    {
        string? hata = await _randevuServisi.Reddet(id, _veterinerId);
        return DetayaDon(id, hata, "Randevu reddedildi.");
    }

    // ---------------- TAMAMLAMA VE MUAYENE NOTU ----------------

    // POST /RandevuYonetim/Tamamla/3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tamamla(int id)
    {
        if (_veterinerId == null)
        {
            return YalnizcaHekim(id);
        }

        string? hata = await _randevuServisi.Tamamla(id, _veterinerId.Value);
        return DetayaDon(id, hata, "Randevu tamamlandı. Muayene notunu girebilirsiniz.");
    }

    // GET /RandevuYonetim/MuayeneNotu/1
    [HttpGet]
    public async Task<IActionResult> MuayeneNotu(int id)
    {
        if (_veterinerId == null)
        {
            return YalnizcaHekim(id);
        }

        Randevu? randevu = await _randevuServisi.YonetimIcinGetir(id, _veterinerId);
        if (randevu == null)
        {
            return NotFound();
        }
        if (randevu.Durum != RandevuDurumu.Tamamlandi)
        {
            TempData["Hata"] = "Muayene notu yalnızca tamamlanmış randevulara girilebilir.";
            return RedirectToAction(nameof(Detay), new { id = id });
        }

        MuayeneNotuFormVM vm = new MuayeneNotuFormVM
        {
            RandevuId = randevu.Id,
            HayvanAdi = randevu.EvcilHayvan?.Ad ?? "",
            Teshis = randevu.MuayeneNotu?.Teshis ?? "",
            Tedavi = randevu.MuayeneNotu?.Tedavi
        };
        return View(vm);
    }

    // POST /RandevuYonetim/MuayeneNotu/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MuayeneNotu(int id, MuayeneNotuFormVM girdi)
    {
        if (_veterinerId == null)
        {
            return YalnizcaHekim(id);
        }

        Randevu? randevu = await _randevuServisi.YonetimIcinGetir(id, _veterinerId);
        if (randevu == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            // Form yeniden çizilecek; başlıktaki bilgiler formdan değil veritabanından gelsin.
            girdi.RandevuId = randevu.Id;
            girdi.HayvanAdi = randevu.EvcilHayvan?.Ad ?? "";
            return View(girdi);
        }

        string? hata = await _randevuServisi.MuayeneNotuKaydet(id, _veterinerId.Value,
            girdi.Teshis.Trim(), girdi.Tedavi?.Trim());
        return DetayaDon(id, hata, "Muayene notu kaydedildi.");
    }

    // ---------------- YARDIMCI METOTLAR ----------------

    // Servisin cevabını mesaja çevirip detay sayfasına döner. hata null ise işlem başarılı.
    private IActionResult DetayaDon(int id, string? hata, string basariMesaji)
    {
        if (hata != null)
        {
            TempData["Hata"] = hata;
        }
        else
        {
            TempData["Mesaj"] = basariMesaji;
        }
        return RedirectToAction(nameof(Detay), new { id = id });
    }

    private IActionResult YalnizcaHekim(int id)
    {
        return DetayaDon(id, "Bu işlemi yalnızca randevunun veterineri yapabilir.", "");
    }
}
