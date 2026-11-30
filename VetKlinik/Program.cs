using VetKlinik.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// SERVİSLER (Hafta 2, Dependency Injection)
// "Biri IHizmetServisi isterse ona BellekHizmetServisi ver."
// Hafta 8'de yalnızca sağ taraf değişecek (BellekHizmetServisi → EF Core'lu sınıf).
//
// Neden AddScoped? Veri şimdilik statik listelerde durduğu için üçü de
// (Singleton / Scoped / Transient) çalışırdı; ama Hafta 8'de servislerin içine
// gelecek DbContext Scoped (her HTTP isteği için bir tane) olmak ZORUNDA:
//   • DbContext, bir istek boyunca okuduğu/değiştirdiği nesneleri takip eder
//     (SaveChanges neyi kaydedeceğini buradan bilir). Singleton olsaydı bütün
//     kullanıcıların değişiklikleri aynı nesnede birikirdi.
//   • DbContext aynı anda birden çok istekten kullanılamaz (thread-safe değil);
//     Singleton olsaydı iki kullanıcı aynı anda istek atınca hata alırdı.
// Scoped bir şeyi kullanan servis de Scoped (veya daha kısa ömürlü) olmalı;
// Singleton bir servis Scoped bir DbContext'i içine alamaz. Şimdiden Scoped
// seçersek Hafta 8'de bu satırlara dokunmayız.
//
// Hocanın örneğindeki IZiyaretSayaci ise AddSingleton: sayacın uygulama boyunca
// TEK bir tane olması, bütün isteklerde aynı sayının artması isteniyor.
builder.Services.AddScoped<IHizmetServisi, BellekHizmetServisi>();
builder.Services.AddScoped<IVeterinerServisi, BellekVeterinerServisi>();

var app = builder.Build();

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

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
