using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Dtos;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api;

// REST API: veterinerler. Sayfa (HTML) değil, JSON döndürür.
//
// MVC controller'larından farkları:
//   ControllerBase: View() gibi sayfa metotları yok, API'ye gerek olan kısmı var.
//   [ApiController]: gelen veri kurallara uymuyorsa action'a hiç girmeden 400 döner;
//   bu yüzden burada ModelState.IsValid kontrolü yazmıyoruz.
//   [Route]: adresi biz veriyoruz. GET, POST gibi istek türü ne yapılacağını söylediği
//   için adreste "Listele", "Ekle" gibi kelimeler yok.
//
// Giriş gerektirmez: hekimler, hizmetler ve boş saatler kişisel bilgi değil.
[ApiController]
[Route("api/veterinerler")]
public class VeterinerlerController : ControllerBase
{
    private readonly IVeterinerServisi _veterinerServisi;
    private readonly IHizmetServisi _hizmetServisi;
    private readonly IRandevuServisi _randevuServisi;

    public VeterinerlerController(IVeterinerServisi veterinerServisi, IHizmetServisi hizmetServisi,
        IRandevuServisi randevuServisi)
    {
        _veterinerServisi = veterinerServisi;
        _hizmetServisi = hizmetServisi;
        _randevuServisi = randevuServisi;
    }

    // GET /api/veterinerler              bütün hekimler
    // GET /api/veterinerler?hizmetId=3   yalnızca bu hizmeti verenler
    [HttpGet]
    public async Task<ActionResult<List<VeterinerDto>>> Listele(int? hizmetId)
    {
        List<Veteriner> veterinerler = await _veterinerServisi.TumunuGetir();
        List<VeterinerDto> sonuc = veterinerler
            .Where(v => hizmetId == null || v.Hizmetler.Any(h => h.Id == hizmetId))
            .Select(v => DtoOlustur(v))
            .ToList();
        return Ok(sonuc);
    }

    // GET /api/veterinerler/1
    // ":int" sayesinde /api/veterinerler/uygun adresi bu action'a gelmez.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<VeterinerDto>> Getir(int id)
    {
        Veteriner? veteriner = await _veterinerServisi.Getir(id);
        if (veteriner == null)
        {
            return NotFound();
        }
        return Ok(DtoOlustur(veteriner));
    }

    // GET /api/veterinerler/uygun?hizmetId=1&tarih=2027-01-11
    // O gün bu hizmet için randevu alınabilecek hekimler ve boş saatleri.
    [HttpGet("uygun")]
    public async Task<ActionResult<List<UygunHekimDto>>> Uygun(
        [Required(ErrorMessage = "hizmetId gerekli.")] int? hizmetId,
        [Required(ErrorMessage = "tarih gerekli (örnek: 2027-01-11).")] DateOnly? tarih)
    {
        // "!": ikisi de [Required]; boş olsalardı [ApiController] 400 döndürür, buraya gelinmezdi.
        if (tarih!.Value < DateOnly.FromDateTime(DateTime.Today))
        {
            return Problem(detail: "Geçmiş bir tarih için uygun saat aranamaz.", statusCode: 400);
        }
        if (await _hizmetServisi.Getir(hizmetId!.Value) == null)
        {
            return Problem(detail: "Hizmet bulunamadı.", statusCode: 404);
        }

        return Ok(await _randevuServisi.UygunSaatler(hizmetId.Value, tarih.Value));
    }

    private static VeterinerDto DtoOlustur(Veteriner v)
    {
        return new VeterinerDto
        {
            Id = v.Id,
            AdSoyad = v.Kullanici?.AdSoyad ?? "",
            UzmanlikAlanlari = v.UzmanlikAlanlari.Select(u => u.Ad).ToList(),
            Hizmetler = v.Hizmetler
                .Select(h => new HizmetDto { Id = h.Id, Ad = h.Ad, SureDakika = h.SureDakika, Ucret = h.Ucret })
                .ToList()
        };
    }
}
