using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol;
using VetKlinik.Data;
using VetKlinik.Mcp;
using VetKlinik.Models;
using VetKlinik.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// VERİTABANI (EF Core + SQLite)
// DbContext'i DI'ya kaydediyoruz: bir servis constructor'ında VetKlinikContext
// istediğinde nesneyi DI üretir. AddDbContext onu Scoped kaydeder: her HTTP isteğine bir context.
// UseSqlite: hangi veritabanıyla konuşulacağı. Bağlantı dizesi appsettings.json'daki
// ConnectionStrings:VetKlinik'ten okunuyor; veritabanı proje klasöründeki vetklinik.db dosyası.
builder.Services.AddDbContext<VetKlinikContext>(secenekler =>
    secenekler.UseSqlite(builder.Configuration.GetConnectionString("VetKlinik")));

// SERVİSLER (Dependency Injection)
// "Biri IHizmetServisi isterse ona HizmetServisi ver."
//
// Neden AddScoped? Servislerin içinde DbContext var ve DbContext Scoped
// (her HTTP isteği için bir tane) olmak ZORUNDA:
//   • DbContext, bir istek boyunca okuduğu/değiştirdiği nesneleri takip eder
//     (SaveChanges neyi kaydedeceğini buradan bilir). Singleton olsaydı bütün
//     kullanıcıların değişiklikleri aynı nesnede birikirdi.
//   • DbContext aynı anda birden çok istekten kullanılamaz (thread-safe değil);
//     Singleton olsaydı iki kullanıcı aynı anda istek atınca hata alırdı.
// Scoped bir şeyi kullanan servis de Scoped (veya daha kısa ömürlü) olmalı;
// Singleton bir servis Scoped bir DbContext'i içine alamaz.
//
// AddSingleton ise uygulama boyunca TEK bir nesne gerektiğinde seçilir; örneğin
// bütün isteklerde aynı sayının arttığı bir ziyaret sayacı.
builder.Services.AddScoped<IHizmetServisi, HizmetServisi>();
builder.Services.AddScoped<IVeterinerServisi, VeterinerServisi>();
builder.Services.AddScoped<IKlinikServisi, KlinikServisi>();
builder.Services.AddScoped<IEvcilHayvanServisi, EvcilHayvanServisi>();
builder.Services.AddScoped<IAsiKaydiServisi, AsiKaydiServisi>();
builder.Services.AddScoped<IRandevuServisi, RandevuServisi>();

// KİMLİK SİSTEMİ (ASP.NET Core Identity)
// Kullanıcılar ve roller veritabanımızdaki Identity tablolarında duruyor (AddEntityFrameworkStores).
builder.Services.AddIdentity<Kullanici, IdentityRole>(secenekler =>
{
    // Varsayılan parola kuralları (büyük harf, rakam, simge, en az 6 karakter) yönetici
    // hesabının kısa parolasını kabul etmez; bu yüzden gevşetildi. Gerçek bir sitede
    // varsayılan kurallar kalmalıydı.
    secenekler.Password.RequiredLength = 3;
    secenekler.Password.RequireDigit = false;
    secenekler.Password.RequireUppercase = false;
    secenekler.Password.RequireNonAlphanumeric = false;

    // Giriş e-postayla yapılıyor; aynı e-postayla ikinci hesap açılamaz.
    secenekler.User.RequireUniqueEmail = true;
    // Kullanıcı adı olarak e-postayı yazıyoruz. Boş metin: kullanıcı adında karakter kısıtlaması yok.
    secenekler.User.AllowedUserNameCharacters = "";
})
    .AddEntityFrameworkStores<VetKlinikContext>()
    .AddErrorDescriber<TurkceKimlikHatalari>();

// Giriş bilgisi tarayıcıda şifreli bir çerezde durur; kullanıcı içeriğini değiştiremez.
// Giriş yapmamış kullanıcı korumalı bir sayfaya giderse nereye yönlendirilecek?
builder.Services.ConfigureApplicationCookie(secenekler =>
{
    secenekler.LoginPath = "/Hesap/Giris";
});

// YAPAY ZEKA ASİSTANI (MCP sunucusu)
// Asistanın çağırabileceği araçlar Mcp/VetKlinikAraclari.cs dosyasında.
// Encoder: Türkçe harfler cevapta "\u015F" gibi kodlarla değil, olduğu gibi yazılsın.
JsonSerializerOptions mcpJson = new JsonSerializerOptions(McpJsonUtilities.DefaultOptions)
{
    Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
};
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<VetKlinikAraclari>(mcpJson);

// Asistan çerez değil anahtar gönderiyor; bu yüzden ikinci bir giriş yöntemi tanımlıyoruz.
// Sayfalar ve REST API yine çerezle çalışır.
builder.Services.AddAuthentication()
    .AddBearerToken(McpAnahtari.Sema);

var app = builder.Build();

// KÜLTÜRÜ SABİTLİYORUZ
// Sabitlemezsek kültür işletim sisteminden gelir: İngilizce bir makinede gün adları
// "Monday" çıkar, formlarda "120,50" yanlış okunur. tr-TR ile gün adları Türkçe,
// ondalık ayırıcı virgül olur.
var trTR = new CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(trTR),
    SupportedCultures = [trTR],
    SupportedUICultures = [trTR]
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();

    // Yalnızca yayında: geliştirirken asistan http adresine bağlanıyor, https'e
    // yönlendirilirse gönderdiği anahtar yolda düşer.
    app.UseHttpsRedirection();
}

app.UseRouting();

// Sıra önemli: önce "bu kim?" (çerezi okur), sonra "buna izni var mı?" ([Authorize]).
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// MCP adresi: /mcp. Anahtarı olmayan 401, üye olmayan 403 alır.
app.MapMcp("/mcp").RequireAuthorization(new AuthorizeAttribute
{
    AuthenticationSchemes = McpAnahtari.Sema,
    Roles = Roller.Uye
});

app.Run();
