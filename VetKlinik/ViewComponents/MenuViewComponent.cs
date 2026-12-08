using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.ViewComponents;

// Üst menü: linkler giriş yapan kullanıcının rolüne göre değişir, sağda adı ve
// Çıkış butonu durur.
//
// Neden View Component? Menü layout'ta, yani her sayfada var. Kimin giriş yaptığını
// her controller ViewData'ya koysaydı aynı satırı her action'a yazmamız gerekirdi.
// Layout'a @inject ile servis koyup veriyi view'da çekmek de doğru değil; veri
// controller'dan ya da View Component'ten gelmeli. Bu bileşen veriyi kendi getirir.
public class MenuViewComponent : ViewComponent
{
    private readonly IAktifKullanici _aktifKullanici;

    public MenuViewComponent(IAktifKullanici aktifKullanici)
    {
        _aktifKullanici = aktifKullanici;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        Kullanici? kullanici = await _aktifKullanici.Getir();   // giriş yapılmamışsa null
        return View(kullanici);
    }
}
