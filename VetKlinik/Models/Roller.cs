namespace VetKlinik.Models;

/// <summary>
/// Sistemdeki üç rolün adları, tek bir yerde.
///
/// Neden sabit (const)? Rol adı kodun birçok yerinde geçecek: giriş, menü,
/// yetki kontrolleri [Authorize(Roles = Roller.Admin)]. "Admin" metnini her yere elle
/// yazarsak bir yerde "admin" yazmak sessiz bir yetki açığı olur; sabitte
/// yazım hatası derlemede yakalanır.
///
/// Neden enum değil? [Authorize(Roles = ...)] bir string ister ve attribute
/// parametresi derleme zamanı sabiti olmalıdır; const string bu ikisini de karşılar.
/// </summary>
public static class Roller
{
    public const string Admin = "Admin";
    public const string Veteriner = "Veteriner";
    public const string Uye = "Uye";
}
