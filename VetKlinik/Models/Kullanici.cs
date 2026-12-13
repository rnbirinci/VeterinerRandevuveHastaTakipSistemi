using Microsoft.AspNetCore.Identity;

namespace VetKlinik.Models;

// Sisteme giren herkes: admin, veteriner ve üye (hayvan sahibi).
// Aralarındaki fark yalnızca ROL'dür; bu yüzden ayrı tablolar yok.
//
// IdentityUser, ASP.NET Core Identity'nin hazır kullanıcı sınıfı. Id, Email, UserName ve
// PasswordHash gibi alanlar ondan geliyor; biz yalnızca onda olmayanı ekliyoruz.
// Parolanın kendisi hiçbir yerde saklanmaz, PasswordHash'te geri çevrilemeyen özeti durur.
//
// Rol de burada değil: Identity rolleri ayrı bir tabloda (AspNetRoles), kimin hangi
// rolde olduğunu da bir ara tabloda (AspNetUserRoles) tutuyor.
public class Kullanici : IdentityUser
{
    public string AdSoyad { get; set; } = "";
}
