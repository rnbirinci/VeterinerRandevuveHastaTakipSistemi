using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Dtos;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api;

// REST API: üyenin randevuları. Her üye yalnızca kendi randevularına ulaşır.
[ApiController]
[Route("api/randevular")]
[Authorize(Roles = Roller.Uye)]
public class RandevularController : ControllerBase
{
    private readonly IRandevuServisi _randevuServisi;

    // Giriş yapan üyenin Id'si, giriş çerezinden okunur.
    private string SahipId
    {
        get { return User.FindFirstValue(ClaimTypes.NameIdentifier)!; }
    }

    public RandevularController(IRandevuServisi randevuServisi)
    {
        _randevuServisi = randevuServisi;
    }

    // GET /api/randevular                  bütün randevularım
    // GET /api/randevular?durum=Bekliyor   yalnızca bu durumdakiler
    [HttpGet]
    public async Task<ActionResult<List<RandevuDto>>> Listele(RandevuDurumu? durum)
    {
        List<Randevu> randevular = await _randevuServisi.UyeninRandevulari(SahipId);
        List<RandevuDto> sonuc = randevular
            .Where(r => durum == null || r.Durum == durum)
            .Select(r => DtoOlustur(r))
            .ToList();
        return Ok(sonuc);
    }

    // GET /api/randevular/2
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RandevuDto>> Getir(int id)
    {
        Randevu? randevu = await _randevuServisi.Getir(id, SahipId);
        if (randevu == null)
        {
            return NotFound();
        }
        return Ok(DtoOlustur(randevu));
    }

    // POST /api/randevular
    // Randevu bilgileri formdan değil, isteğin gövdesindeki JSON'dan gelir.
    // Kurallar burada yazmıyor; sayfadan alınan randevuyla aynı servis metodu çalışıyor.
    [HttpPost]
    public async Task<ActionResult<RandevuDto>> Olustur(RandevuOlusturDto istek)
    {
        // "!": alanlar [Required]; eksik olsalardı [ApiController] 400 döndürür, buraya gelinmezdi.
        DateTime baslangic = istek.Tarih!.Value.ToDateTime(istek.Saat!.Value);
        RandevuSonucu sonuc = await _randevuServisi.Olustur(SahipId, istek.EvcilHayvanId!.Value,
            istek.HizmetId!.Value, istek.VeterinerId!.Value, baslangic);
        if (!sonuc.Basarili)
        {
            return Problem(detail: sonuc.Hata, statusCode: 400);
        }

        // Hayvan, hizmet ve hekim adlarıyla birlikte yeniden okuyoruz.
        Randevu randevu = (await _randevuServisi.Getir(sonuc.Randevu!.Id, SahipId))!;

        // 201 Created: yeni kayıt oluştu. CreatedAtAction, cevabın Location başlığına
        // yeni kaydın adresini yazar: /api/randevular/9
        return CreatedAtAction(nameof(Getir), new { id = randevu.Id }, DtoOlustur(randevu));
    }

    private static RandevuDto DtoOlustur(Randevu r)
    {
        return new RandevuDto
        {
            Id = r.Id,
            EvcilHayvan = r.EvcilHayvan?.Ad ?? "",
            Hizmet = r.Hizmet?.Ad ?? "",
            Veteriner = r.Veteriner?.Kullanici?.AdSoyad ?? "",
            Baslangic = r.Baslangic,
            Bitis = r.Bitis,
            SureDakika = r.SureDakika,
            Ucret = r.Ucret,
            Durum = r.Durum.ToString()
        };
    }
}
