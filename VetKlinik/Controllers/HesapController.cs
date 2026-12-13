using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

// Giriş, üye olma ve çıkış.
//
// İşin zor kısmını Identity'nin iki hazır sınıfı yapıyor:
//   UserManager:   kullanıcı kayıtları (oluşturma, parolayı hash'leme, role ekleme)
//   SignInManager: giriş ve çıkış (parolayı kontrol etme, giriş çerezini yazma ve silme)
public class HesapController : Controller
{
    private readonly UserManager<Kullanici> _userManager;
    private readonly SignInManager<Kullanici> _signInManager;

    public HesapController(UserManager<Kullanici> userManager, SignInManager<Kullanici> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // ---------------- GİRİŞ ----------------

    // GET /Hesap/Giris
    // Giriş yapmadan korumalı bir sayfaya gidilirse Identity buraya yönlendirir ve
    // gidilmek istenen adresi returnUrl olarak ekler: /Hesap/Giris?ReturnUrl=/Randevu
    [HttpGet]
    public IActionResult Giris(string? returnUrl)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new GirisVM());
    }

    // POST /Hesap/Giris
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(GirisVM girdi, string? returnUrl)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
        {
            return View(girdi);
        }

        // Parolayı kontrol eder, doğruysa giriş çerezini yazar.
        // lockoutOnFailure: false, yanlış denemelerde hesap kilitlenmez.
        Microsoft.AspNetCore.Identity.SignInResult sonuc = await _signInManager.PasswordSignInAsync(
            girdi.Email.Trim(), girdi.Parola, girdi.BeniHatirla, lockoutOnFailure: false);

        if (!sonuc.Succeeded)
        {
            // Hangisinin yanlış olduğunu söylemiyoruz; yoksa bir e-postanın sistemde
            // kayıtlı olup olmadığı buradan öğrenilebilirdi.
            ModelState.AddModelError(string.Empty, "E-posta ya da parola hatalı.");
            return View(girdi);
        }

        // IsLocalUrl: yalnızca bu sitenin adreslerine yönlendir. Kontrol edilmezse
        // ?ReturnUrl=https://sahte-site gibi bir linkle kullanıcı başka siteye gönderilebilir.
        if (Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }
        return RedirectToAction("Index", "Home");
    }

    // ---------------- ÜYE OL ----------------

    // GET /Hesap/Kayit
    [HttpGet]
    public IActionResult Kayit()
    {
        return View(new KayitVM());
    }

    // POST /Hesap/Kayit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kayit(KayitVM girdi)
    {
        if (!ModelState.IsValid)
        {
            return View(girdi);
        }

        string email = girdi.Email.Trim();
        Kullanici kullanici = new Kullanici
        {
            AdSoyad = girdi.AdSoyad.Trim(),
            UserName = email,
            Email = email
        };

        // Parolayı ayrı veriyoruz: CreateAsync onu hash'leyip PasswordHash'e yazar.
        IdentityResult sonuc = await _userManager.CreateAsync(kullanici, girdi.Parola);
        if (!sonuc.Succeeded)
        {
            // Örneğin e-posta başka bir hesapta kullanılıyor. Mesajların Türkçesi
            // Services/TurkceKimlikHatalari.cs dosyasında.
            foreach (IdentityError hata in sonuc.Errors)
            {
                // Kullanıcı adı da e-posta olduğu için aynı e-postada iki hata birden gelir.
                // E-posta mesajı yeterli; kullanıcı adı hatasını atlıyoruz.
                if (hata.Code == nameof(IdentityErrorDescriber.DuplicateUserName))
                {
                    continue;
                }
                ModelState.AddModelError(string.Empty, hata.Description);
            }
            return View(girdi);
        }

        // Rolü formdan almıyoruz; siteden kayıt olan herkes Üye.
        await _userManager.AddToRoleAsync(kullanici, Roller.Uye);

        // Kayıttan sonra ayrıca giriş yaptırmayalım.
        await _signInManager.SignInAsync(kullanici, isPersistent: false);

        TempData["Mesaj"] = $"Hoş geldiniz, {kullanici.AdSoyad}. Randevu alabilmek için önce evcil hayvanınızı ekleyin.";
        return RedirectToAction("Index", "EvcilHayvan");
    }

    // ---------------- ÇIKIŞ ----------------

    // POST /Hesap/Cikis
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await _signInManager.SignOutAsync();   // giriş çerezini siler
        return RedirectToAction("Index", "Home");
    }
}
