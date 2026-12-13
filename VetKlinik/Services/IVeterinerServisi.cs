using VetKlinik.Models;

namespace VetKlinik.Services;

// Veterinerlerle ilgili yapılabilecek işler.
//
// Bir veteriner İKİ kayıttan oluşur: giriş hesabı (Kullanici: ad, e-posta, parola)
// ve veterinere özgü bilgiler (Veteriner: hizmetler, uzmanlıklar).
// Ekleme/silme bu ikisini BİRLİKTE yapar; controller bu ayrıntıyı bilmez.
public interface IVeterinerServisi
{
    // Veterinerler giriş hesapları, hizmetleri ve uzmanlıklarıyla birlikte gelir;
    // Kullanici, Hizmetler ve UzmanlikAlanlari navigation'ları doludur.
    Task<List<Veteriner>> TumunuGetir();

    // Bulamazsa null döner → controller NotFound() verir. Navigation'lar TumunuGetir'deki gibi dolu.
    Task<Veteriner?> Getir(int id);

    // Giriş hesabından veteriner kaydına ulaşmak için: giriş yapan hekim "hangi veteriner"?
    // Bu hesaba bağlı veteriner yoksa null.
    Task<Veteriner?> KullaniciyaGoreGetir(string kullaniciId);

    // Formdaki "uzmanlık alanları" seçenekleri için.
    Task<List<UzmanlikAlani>> UzmanlikAlanlariniGetir();

    // Önce Veteriner rolünde bir Kullanici, sonra ona bağlı Veteriner kaydı oluşturur.
    // Parola Identity'ye verilir, hash'lenerek saklanır.
    Task<Veteriner> Ekle(string adSoyad, string email, string parola, List<int> hizmetIdleri, List<int> uzmanlikAlaniIdleri);

    // Bulamazsa false döner.
    Task<bool> Guncelle(int id, string adSoyad, string email, List<int> hizmetIdleri, List<int> uzmanlikAlaniIdleri);

    // Bu e-posta başka bir hesapta (veteriner, üye ya da admin) kullanılıyor mu?
    // haricVeterinerId: düzenlenen veterinerin kendi hesabı sayılmasın diye (eklemede 0).
    Task<bool> EmailKullanimdaMi(string email, int haricVeterinerId);

    // Bu veterinere bağlı randevu var mı? Varsa silinemez.
    Task<bool> RandevusuVarMi(int id);

    // Veteriner kaydını, müsaitlik saatlerini ve giriş hesabını siler.
    Task<bool> Sil(int id);

    // ---------------- MÜSAİTLİK SAATLERİ ----------------

    // Veterinerin haftalık çalışma aralıkları; Pazartesi'den Pazar'a, aynı gün içinde saate göre sıralı.
    Task<List<MusaitlikSaati>> MusaitlikSaatleriniGetir(int veterinerId);

    Task<MusaitlikSaati> MusaitlikEkle(MusaitlikSaati saat);

    // Saat bulunamazsa ya da başka bir veterinere aitse silmez, false döner.
    Task<bool> MusaitlikSil(int veterinerId, int saatId);
}
