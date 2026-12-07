using System.Globalization;
using Microsoft.AspNetCore.Localization;
using VetKlinik.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// SERVİSLER (Dependency Injection)
// "Biri IHizmetServisi isterse ona BellekHizmetServisi ver."
// Veritabanına geçince yalnızca sağ taraf değişecek (BellekHizmetServisi → EF Core'lu sınıf).
//
// Neden AddScoped? Veri şimdilik statik listelerde durduğu için üçü de
// (Singleton / Scoped / Transient) çalışırdı; ama veritabanına geçince servislerin
// içine gelecek DbContext Scoped (her HTTP isteği için bir tane) olmak ZORUNDA:
//   • DbContext, bir istek boyunca okuduğu/değiştirdiği nesneleri takip eder
//     (SaveChanges neyi kaydedeceğini buradan bilir). Singleton olsaydı bütün
//     kullanıcıların değişiklikleri aynı nesnede birikirdi.
//   • DbContext aynı anda birden çok istekten kullanılamaz (thread-safe değil);
//     Singleton olsaydı iki kullanıcı aynı anda istek atınca hata alırdı.
// Scoped bir şeyi kullanan servis de Scoped (veya daha kısa ömürlü) olmalı;
// Singleton bir servis Scoped bir DbContext'i içine alamaz. Şimdiden Scoped
// seçersek o gün bu satırlara dokunmamız gerekmez.
//
// AddSingleton ise uygulama boyunca TEK bir nesne gerektiğinde seçilir; örneğin
// bütün isteklerde aynı sayının arttığı bir ziyaret sayacı.
builder.Services.AddScoped<IHizmetServisi, BellekHizmetServisi>();
builder.Services.AddScoped<IVeterinerServisi, BellekVeterinerServisi>();
builder.Services.AddScoped<IKlinikServisi, BellekKlinikServisi>();
builder.Services.AddScoped<IKullaniciServisi, BellekKullaniciServisi>();

// GEÇİCİ GİRİŞ: kimin giriş yaptığı session'da tutuluyor. Identity eklenince
// sağ taraf Identity ile çalışan bir sınıfla değişecek.
builder.Services.AddScoped<IAktifKullanici, SessionAktifKullanici>();

// Controller olmayan sınıfların (SessionAktifKullanici gibi) o anki isteğe,
// dolayısıyla session'a ulaşabilmesi için.
builder.Services.AddHttpContextAccessor();

// SESSION
// Session verisi SUNUCUDA durur; tarayıcıda yalnızca hangi session'ın kime ait
// olduğunu gösteren bir anahtar çerezi (.AspNetCore.Session) olur. Kullanıcı Id'sini
// çereze yazsaydık, kullanıcı çerezi değiştirip kendini admin yapabilirdi.
// AddDistributedMemoryCache: session verisinin duracağı yer, sunucunun belleği.
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(secenekler =>
{
    secenekler.IdleTimeout = TimeSpan.FromMinutes(20);   // 20 dakika istek gelmezse session silinir
});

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
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

// Session'ı okuyan her şey (controller'lar, menü) bu satırdan SONRA çalışmalı.
// Önce çalışan bir şey session'a dokunursa "Session has not been configured" hatası alınır.
app.UseSession();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
