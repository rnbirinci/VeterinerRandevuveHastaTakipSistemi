using VetKlinik.Models;

namespace VetKlinik.Services;

/// <summary>
/// Veterinerlerle ilgili işler (Hafta 2, Dependency Injection).
///
/// Bir veteriner İKİ kayıttan oluşur: giriş hesabı (Kullanici: ad, e-posta, rol)
/// ve veterinere özgü bilgiler (Veteriner: hizmetler, uzmanlıklar).
/// Ekleme/silme bu ikisini BİRLİKTE yapar; controller bu ayrıntıyı bilmez.
/// </summary>
public interface IVeterinerServisi
{
    List<Veteriner> TumunuGetir();

    /// <summary>Bulamazsa null döner → controller NotFound() verir.</summary>
    Veteriner? Getir(int id);

    /// <summary>Veterinerin giriş hesabı (adını ve e-postasını göstermek için).</summary>
    Kullanici? KullaniciGetir(string kullaniciId);

    /// <summary>Formdaki "uzmanlık alanları" seçenekleri için.</summary>
    List<UzmanlikAlani> UzmanlikAlanlariniGetir();

    /// <summary>Önce Veteriner rolünde bir Kullanici, sonra ona bağlı Veteriner kaydı oluşturur.</summary>
    Veteriner Ekle(Veteriner veteriner, string adSoyad, string email);

    /// <summary>Bulamazsa false döner.</summary>
    bool Guncelle(Veteriner veteriner, string adSoyad, string email);

    /// <summary>Bu veterinere bağlı randevu var mı? Varsa silinemez.</summary>
    bool RandevusuVarMi(int id);

    /// <summary>Veteriner kaydını, müsaitlik saatlerini ve giriş hesabını siler.</summary>
    bool Sil(int id);
}
