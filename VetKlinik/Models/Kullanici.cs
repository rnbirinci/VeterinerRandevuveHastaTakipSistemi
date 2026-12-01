namespace VetKlinik.Models;

/// <summary>
/// Sisteme giren herkes: admin, veteriner ve üye (hayvan sahibi).
/// Aralarındaki fark yalnızca ROL'dür; bu yüzden ayrı tablolar yok.
///
/// GEÇİCİ BİÇİM: Giriş sistemi ASP.NET Core Identity'ye geçince bu sınıf
/// IdentityUser'dan türeyecek. Email, parola (hash) ve roller Identity'ye geçecek;
/// burada yalnızca bizim eklediğimiz alanlar (AdSoyad) kalacak.
///
/// Id neden string? Identity kullanıcı kimliğini string (GUID) olarak tutar.
/// Şimdiden string yaparsak o gün SahipId gibi alanların tipini değiştirmemiz gerekmez.
/// </summary>
public class Kullanici
{
    public string Id { get; set; } = "";
    public string AdSoyad { get; set; } = "";
    public string Email { get; set; } = "";
    public string Rol { get; set; } = Roller.Uye;
}
