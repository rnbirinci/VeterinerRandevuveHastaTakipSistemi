using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Dtos;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api;

// REST API: klinik raporları. Ciro bilgisi içerdiği için yalnızca admin görebilir.
// Admin panelindeki hizmet raporu sayfası verisini buradan alıyor.
[ApiController]
[Route("api/raporlar")]
[Authorize(Roles = Roller.Admin)]
public class RaporlarController : ControllerBase
{
    private readonly IRandevuServisi _randevuServisi;

    public RaporlarController(IRandevuServisi randevuServisi)
    {
        _randevuServisi = randevuServisi;
    }

    // GET /api/raporlar/hizmetler
    // GET /api/raporlar/hizmetler?baslangic=2027-01-01&bitis=2027-01-31
    // Hizmet türüne göre randevu sayısı ve ciro.
    [HttpGet("hizmetler")]
    public async Task<ActionResult<List<HizmetRaporuDto>>> Hizmetler(DateOnly? baslangic, DateOnly? bitis)
    {
        if (baslangic > bitis)
        {
            return Problem(detail: "Başlangıç tarihi bitiş tarihinden sonra olamaz.", statusCode: 400);
        }
        return Ok(await _randevuServisi.HizmetRaporu(baslangic, bitis));
    }
}
