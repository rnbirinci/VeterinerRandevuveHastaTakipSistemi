using VetKlinik.Models;

namespace VetKlinik.Services;

// Sistemdeki bütün kullanıcılarla (admin, veteriner, üye) ilgili işler.
// Veteriner hesapları VeterinerServisi tarafından açılıp silinir; burası yalnızca okur.
public interface IKullaniciServisi
{
    // Önce role (Admin, Veteriner, Üye), sonra ada göre sıralı.
    List<Kullanici> TumunuGetir();

    // Bulamazsa null döner.
    Kullanici? Getir(string id);
}
