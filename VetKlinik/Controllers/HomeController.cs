using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Controllers;

public class HomeController : Controller
{
    private readonly IHizmetServisi _hizmetServisi;

    // Servisi constructor'dan istiyoruz, ASP.NET Core Program.cs'teki kayda bakıp
    // uygun nesneyi kendisi veriyor; biz "new BellekHizmetServisi()" yazmıyoruz.
    public HomeController(IHizmetServisi hizmetServisi)
    {
        _hizmetServisi = hizmetServisi;
    }

    public IActionResult Index()
    {
        // Ana sayfada hizmet kartları gösterilecek; listeyi view'a model olarak veriyoruz.
        // Çalışma saatleri için burada HİÇBİR ŞEY yazmıyoruz: o kutu bir View Component,
        // saatleri kendisi getiriyor.
        List<Hizmet> hizmetler = _hizmetServisi.TumunuGetir();
        return View(hizmetler);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
