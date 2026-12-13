using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;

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
    private readonly UserManager<Kullanici> _userManager;

    public MenuViewComponent(UserManager<Kullanici> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        // Giriş çerezinde kullanıcının Id'si var; GetUserAsync onunla kullanıcıyı bulur.
        // Giriş yapılmamışsa null döner.
        Kullanici? kullanici = await _userManager.GetUserAsync(UserClaimsPrincipal);
        return View(kullanici);
    }
}
