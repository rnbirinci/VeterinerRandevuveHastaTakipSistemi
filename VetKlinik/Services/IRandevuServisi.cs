using VetKlinik.Dtos;
using VetKlinik.Models;

namespace VetKlinik.Services;

// Randevu işleri ve randevu KURALLARI.
//
// Kurallar (hekim o saatte çalışıyor mu, saat dolu mu...) controller'da değil burada.
// Çünkü randevu yalnızca MVC sayfasından alınmayacak; ileride MCP aracı
// (randevu_olustur) da randevu oluşturacak. Kurallar controller'da olsaydı MCP
// tarafında hepsini yeniden yazmak gerekirdi ve bir gün ikisi birbirini tutmazdı.
public interface IRandevuServisi
{
    // Üyenin bütün hayvanlarının randevuları, en yeniden eskiye.
    // EvcilHayvan, Veteriner (Kullanici'siyla) ve Hizmet navigation'ları dolu gelir.
    Task<List<Randevu>> UyeninRandevulari(string sahipId);

    // Randevu yoksa YA DA başka bir üyenin hayvanına aitse null.
    // Navigation'lar ve varsa muayene notu dolu gelir.
    Task<Randevu?> Getir(int id, string sahipId);

    // Formdaki hekim listesi için: veterinerler adları ve haftalık çalışma saatleriyle
    // birlikte. Çalışma saati tanımlanmamış hekimler listeye girmez.
    Task<List<Veteriner>> VeterinerSecenekleri();

    // O gün bu hizmet için randevu alınabilecek hekimler ve boş saatleri.
    // Hiç boş saati olmayan hekim listeye girmez.
    Task<List<UygunHekimDto>> UygunSaatler(int hizmetId, DateOnly tarih);

    // Kurallara uyuyorsa randevuyu "Bekliyor" durumunda oluşturur.
    // Uymuyorsa hiçbir şey kaydetmez, nedenini RandevuSonucu.Hata'da döndürür.
    Task<RandevuSonucu> Olustur(string sahipId, int evcilHayvanId, int hizmetId, int veterinerId, DateTime baslangic);

    // Yalnızca "Bekliyor" durumundaki randevu değiştirilebilir. Aynı kurallardan geçer;
    // çakışma hesabında randevunun kendisi sayılmaz.
    Task<RandevuSonucu> Guncelle(int id, string sahipId, int evcilHayvanId, int hizmetId, int veterinerId, DateTime baslangic);

    // Başarılıysa null, değilse nedenini döndürür.
    // Yalnızca zamanı gelmemiş, bekleyen ya da onaylanmış randevu iptal edilebilir.
    Task<string?> IptalEt(int id, string sahipId);

    // ---------------- VETERİNER VE ADMİN ----------------
    //
    // Yukarıdaki metotlar üyeye göre (sahipId), bunlar hekime göre süzer.
    // veterinerId dolu: yalnızca o hekimin randevuları.
    // veterinerId null: bütün randevular (admin).

    // EvcilHayvan sahibiyle birlikte dolu gelir; hekim kimin hayvanı olduğunu görsün diye.
    Task<List<Randevu>> YonetimRandevulari(int? veterinerId);

    // Randevu yoksa ya da başka bir hekime aitse null.
    Task<Randevu?> YonetimIcinGetir(int id, int? veterinerId);

    // Başarılıysa null, değilse nedenini döndürürler (IptalEt gibi).
    // Yalnızca "Bekliyor" durumundaki randevu onaylanır ya da reddedilir.
    Task<string?> Onayla(int id, int? veterinerId);
    Task<string?> Reddet(int id, int? veterinerId);

    // Bu ikisini yalnızca randevunun hekimi yapar; veterinerId bu yüzden nullable değil.
    // Tamamla: onaylanmış ve saati gelmiş randevuyu "Tamamlandı" yapar.
    Task<string?> Tamamla(int id, int veterinerId);

    // Tamamlanmış randevunun muayene notunu ekler; not zaten varsa günceller.
    Task<string?> MuayeneNotuKaydet(int id, int veterinerId, string teshis, string? tedavi);

    // Her hizmetin randevu sayısı ve cirosu. Tarihler boşsa o yönde sınır yok;
    // bitis günü de rapora dahil.
    Task<List<HizmetRaporuDto>> HizmetRaporu(DateOnly? baslangic, DateOnly? bitis);
}
