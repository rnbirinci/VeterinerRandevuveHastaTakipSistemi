using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Üyenin randevuları: listeleme, detay, randevu alma, değiştirme ve iptal.
//
// Bu controller kural kontrolü YAPMAZ; formu alır, servise verir, servisin cevabını
// kullanıcıya gösterir. Randevu kuralları RandevuServisi'nde (açıklaması IRandevuServisi'nde).
public class RandevuController : Controller
{
    private readonly IRandevuServisi _randevuServisi;
    private readonly IEvcilHayvanServisi _hayvanServisi;
    private readonly IHizmetServisi _hizmetServisi;
    private readonly IAktifKullanici _aktifKullanici;

    // Giriş yapan üyenin Id'si; OnActionExecutionAsync doldurur.
    private string _sahipId = "";

    public RandevuController(IRandevuServisi randevuServisi, IEvcilHayvanServisi hayvanServisi,
        IHizmetServisi hizmetServisi, IAktifKullanici aktifKullanici)
    {
        _randevuServisi = randevuServisi;
        _hayvanServisi = hayvanServisi;
        _hizmetServisi = hizmetServisi;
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

    // GET /Randevu
    public async Task<IActionResult> Index()
    {
        List<Randevu> randevular = await _randevuServisi.UyeninRandevulari(_sahipId);
        return View(randevular);
    }

    // GET /Randevu/Detay/2
    // Başka üyenin randevusu istenirse servis null döner, 404 veririz.
    public async Task<IActionResult> Detay(int id)
    {
        Randevu? randevu = await _randevuServisi.Getir(id, _sahipId);
        if (randevu == null)
        {
            return NotFound();
        }
        return View(randevu);
    }

    // ---------------- RANDEVU AL ----------------

    // GET /Randevu/Ekle  ya da  /Randevu/Ekle?hayvanId=1
    // hayvanId isteğe bağlı: hayvanın detay sayfasındaki "Randevu al" butonu,
    // o hayvan seçili gelsin diye gönderiyor.
    [HttpGet]
    public async Task<IActionResult> Ekle(int? hayvanId)
    {
        RandevuFormVM vm = new RandevuFormVM { EvcilHayvanId = hayvanId };
        await SecenekleriDoldur(vm);

        if (vm.Hayvanlar.Count == 0)
        {
            TempData["Hata"] = "Randevu almak için önce bir evcil hayvan ekleyin.";
            return RedirectToAction("Ekle", "EvcilHayvan");
        }
        return View(vm);
    }

    // POST /Randevu/Ekle
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(RandevuFormVM girdi)
    {
        if (!ModelState.IsValid)
        {
            await SecenekleriDoldur(girdi);
            return View(girdi);
        }

        // Doğrulama geçtiyse seçimler doludur; .Value ile nullable'ın içindeki değeri alıyoruz.
        // ToDateTime: tarih ile saati tek bir DateTime'da birleştirir.
        DateTime baslangic = girdi.Tarih!.Value.ToDateTime(girdi.Saat!.Value);
        RandevuSonucu sonuc = await _randevuServisi.Olustur(_sahipId,
            girdi.EvcilHayvanId!.Value, girdi.HizmetId!.Value, girdi.VeterinerId!.Value, baslangic);

        if (!sonuc.Basarili)
        {
            // Servisin açıkladığı nedeni formun üstünde göster; kullanıcının seçimleri yerinde kalsın.
            ModelState.AddModelError(string.Empty, sonuc.Hata!);
            await SecenekleriDoldur(girdi);
            return View(girdi);
        }

        TempData["Mesaj"] = "Randevu talebiniz alındı; veterinerin onayını bekliyor.";
        return RedirectToAction(nameof(Detay), new { id = sonuc.Randevu!.Id });
    }

    // ---------------- DEĞİŞTİR ----------------

    // GET /Randevu/Duzenle/3
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        Randevu? randevu = await _randevuServisi.Getir(id, _sahipId);
        if (randevu == null)
        {
            return NotFound();
        }
        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            TempData["Hata"] = "Yalnızca onay bekleyen randevular değiştirilebilir.";
            return RedirectToAction(nameof(Detay), new { id = id });
        }

        RandevuFormVM vm = new RandevuFormVM
        {
            Id = randevu.Id,
            EvcilHayvanId = randevu.EvcilHayvanId,
            HizmetId = randevu.HizmetId,
            VeterinerId = randevu.VeterinerId,
            Tarih = DateOnly.FromDateTime(randevu.Baslangic),
            Saat = TimeOnly.FromDateTime(randevu.Baslangic)
        };
        await SecenekleriDoldur(vm);
        return View(vm);
    }

    // POST /Randevu/Duzenle/3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, RandevuFormVM girdi)
    {
        Randevu? randevu = await _randevuServisi.Getir(id, _sahipId);
        if (randevu == null)
        {
            return NotFound();
        }

        girdi.Id = id;
        if (!ModelState.IsValid)
        {
            await SecenekleriDoldur(girdi);
            return View(girdi);
        }

        DateTime baslangic = girdi.Tarih!.Value.ToDateTime(girdi.Saat!.Value);
        RandevuSonucu sonuc = await _randevuServisi.Guncelle(id, _sahipId,
            girdi.EvcilHayvanId!.Value, girdi.HizmetId!.Value, girdi.VeterinerId!.Value, baslangic);

        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.Hata!);
            await SecenekleriDoldur(girdi);
            return View(girdi);
        }

        TempData["Mesaj"] = "Randevu güncellendi.";
        return RedirectToAction(nameof(Detay), new { id = id });
    }

    // ---------------- İPTAL ----------------
    // Randevu silinmez, durumu "İptal Edildi" olur (açıklaması RandevuServisi.IptalEt'te).

    // GET /Randevu/Iptal/3
    [HttpGet]
    public async Task<IActionResult> Iptal(int id)
    {
        Randevu? randevu = await _randevuServisi.Getir(id, _sahipId);
        if (randevu == null)
        {
            return NotFound();
        }
        return View(randevu);
    }

    // POST /Randevu/Iptal/3
    [HttpPost]
    [ActionName("Iptal")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IptalOnay(int id)
    {
        Randevu? randevu = await _randevuServisi.Getir(id, _sahipId);
        if (randevu == null)
        {
            return NotFound();
        }

        string? hata = await _randevuServisi.IptalEt(id, _sahipId);
        if (hata != null)
        {
            TempData["Hata"] = hata;
        }
        else
        {
            TempData["Mesaj"] = "Randevu iptal edildi.";
        }
        return RedirectToAction(nameof(Detay), new { id = id });
    }

    // ---------------- YARDIMCI METOTLAR ----------------

    // Açılır listelerin seçeneklerini doldurur. Form hatayla geri döndüğünde de
    // çağrılmalı; seçenekler formdan geri gelmez.
    private async Task SecenekleriDoldur(RandevuFormVM vm)
    {
        vm.Hayvanlar = await _hayvanServisi.SahibininHayvanlari(_sahipId);
        vm.Hizmetler = await _hizmetServisi.TumunuGetir();

        DateTimeFormatInfo tarihBicimi = CultureInfo.CurrentCulture.DateTimeFormat;
        List<Veteriner> veterinerler = await _randevuServisi.VeterinerSecenekleri();
        vm.Veterinerler = veterinerler.Select(v => new VeterinerSecenekVM
        {
            Id = v.Id,
            AdSoyad = v.Kullanici?.AdSoyad ?? "",
            // Günleri Pazartesi'den başlat ((Pazar=0 + 6) % 7 = 6, en sona düşer),
            // aynı günün aralıklarını yan yana yaz: "Pazartesi 09:00-12:00, 13:00-17:00".
            CalismaSaatleri = string.Join("; ", v.MusaitlikSaatleri
                .OrderBy(s => ((int)s.Gun + 6) % 7)
                .ThenBy(s => s.Baslangic)
                .GroupBy(s => s.Gun)
                .Select(g => tarihBicimi.GetDayName(g.Key) + " " +
                             string.Join(", ", g.Select(s => $"{s.Baslangic:HH:mm}-{s.Bitis:HH:mm}"))))
        }).ToList();
    }
}
