using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Dtos;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api;

// REST API: üyenin evcil hayvanları.
//
// Giriş yapmamış istek 401, üye olmayan kullanıcı 403 alır. MVC sayfalarındaki gibi
// giriş sayfasına yönlendirme olmaz; API'yi çağıran bir program HTML sayfayla bir şey yapamaz.
[ApiController]
[Route("api/hayvanlar")]
[Authorize(Roles = Roller.Uye)]
public class HayvanlarController : ControllerBase
{
    private readonly IEvcilHayvanServisi _hayvanServisi;

    // Giriş yapan üyenin Id'si, giriş çerezinden okunur.
    private string SahipId
    {
        get { return User.FindFirstValue(ClaimTypes.NameIdentifier)!; }
    }

    public HayvanlarController(IEvcilHayvanServisi hayvanServisi)
    {
        _hayvanServisi = hayvanServisi;
    }

    // GET /api/hayvanlar/1/asilar
    // Hayvanın aşı geçmişi ve sıradaki dozları. Başka üyenin hayvanı istenirse 404.
    [HttpGet("{id:int}/asilar")]
    public async Task<ActionResult<AsiTakvimiDto>> Asilar(int id)
    {
        EvcilHayvan? hayvan = await _hayvanServisi.DetayGetir(id, SahipId);
        if (hayvan == null)
        {
            return NotFound();
        }
        return Ok(AsiTakvimi.Olustur(hayvan, DateOnly.FromDateTime(DateTime.Today)));
    }
}
