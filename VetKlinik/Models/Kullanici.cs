namespace VetKlinik.Models;

/// <summary>
/// Sisteme giren herkes: admin, veteriner ve üye (hayvan sahibi).
/// Aralarındaki fark yalnızca ROL'dür; bu yüzden ayrı tablolar yok.
///
/// ⚠️ GEÇİCİ BİÇİM — Hafta 11'de bu sınıf ASP.NET Core Identity'nin IdentityUser
/// sınıfından türeyecek. Email, parola (hash) ve roller Identity'ye geçecek;
/// burada yalnızca bizim eklediğimiz alanlar (AdSoyad, Telefon) kalacak.
///
/// Id neden string? Identity kullanıcı kimliğini string (GUID) olarak tutar.
/// Şimdiden string yaparsak Hafta 11'de SahipId gibi alanların tipi değişmez.
/// </summary>
public class Kullanici
{
    public string Id { get; set; } = "";
    public string AdSoyad { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Telefon { get; set; }
    public string Rol { get; set; } = Roller.Uye;
}
