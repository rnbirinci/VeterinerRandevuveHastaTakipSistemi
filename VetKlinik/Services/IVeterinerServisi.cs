using VetKlinik.Models;

namespace VetKlinik.Services;

// Veterinerlerle ilgili yapılabilecek işler.
//
// Bir veteriner İKİ kayıttan oluşur: giriş hesabı (Kullanici: ad, e-posta, rol)
// ve veterinere özgü bilgiler (Veteriner: hizmetler, uzmanlıklar).
// Ekleme/silme bu ikisini BİRLİKTE yapar; controller bu ayrıntıyı bilmez.
public interface IVeterinerServisi
{
    List<Veteriner> TumunuGetir();

    // Bulamazsa null döner → controller NotFound() verir.
    Veteriner? Getir(int id);

    // Veterinerin giriş hesabı (adını ve e-postasını göstermek için).
    Kullanici? KullaniciGetir(string kullaniciId);

    // Formdaki "uzmanlık alanları" seçenekleri için.
    List<UzmanlikAlani> UzmanlikAlanlariniGetir();

    // Önce Veteriner rolünde bir Kullanici, sonra ona bağlı Veteriner kaydı oluşturur.
    Veteriner Ekle(Veteriner veteriner, string adSoyad, string email);

    // Bulamazsa false döner.
    bool Guncelle(Veteriner veteriner, string adSoyad, string email);

    // Bu e-posta başka bir hesapta (veteriner, üye ya da admin) kullanılıyor mu?
    // haricVeterinerId: düzenlenen veterinerin kendi hesabı sayılmasın diye (eklemede 0).
    bool EmailKullanimdaMi(string email, int haricVeterinerId);

    // Bu veterinere bağlı randevu var mı? Varsa silinemez.
    bool RandevusuVarMi(int id);

    // Veteriner kaydını, müsaitlik saatlerini ve giriş hesabını siler.
    bool Sil(int id);

    // ---------------- MÜSAİTLİK SAATLERİ ----------------

    // Veterinerin haftalık çalışma aralıkları; Pazartesi'den Pazar'a, aynı gün içinde saate göre sıralı.
    List<MusaitlikSaati> MusaitlikSaatleriniGetir(int veterinerId);

    MusaitlikSaati MusaitlikEkle(MusaitlikSaati saat);

    // Saat bulunamazsa ya da başka bir veterinere aitse silmez, false döner.
    bool MusaitlikSil(int veterinerId, int saatId);
}
