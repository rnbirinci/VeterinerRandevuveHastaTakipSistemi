using VetKlinik.Models;

namespace VetKlinik.Services;

// Hizmetlerle ilgili YAPILABİLECEK işlerin listesi.
//
// Arayüz "ne yapılır"ı söyler, "nasıl yapılır"ı söylemez. Controller yalnızca
// bu arayüzü tanır; verinin bellekte mi veritabanında mı durduğunu bilmez.
// Veritabanına geçince BellekHizmetServisi yerine EF Core ile çalışan bir sınıf
// yazıp Program.cs'teki kaydı değiştireceğiz; controller'lar hiç değişmeyecek.
public interface IHizmetServisi
{
    List<Hizmet> TumunuGetir();

    // Bulamazsa null döner → controller NotFound() verir.
    Hizmet? Getir(int id);

    // Id'yi servis verir; eklenen hizmeti (Id'si dolu) geri döndürür.
    Hizmet Ekle(Hizmet hizmet);

    // Bulamazsa false döner.
    bool Guncelle(Hizmet hizmet);

    // Bu adla başka bir hizmet var mı? Büyük/küçük harf farkına bakmaz.
    // haricId: düzenlenen hizmetin kendisi sayılmasın diye (eklemede 0).
    bool AyniAdVarMi(string ad, int haricId);

    // Bu hizmete bağlı randevu var mı? Varsa hizmet silinemez
    // (silinseydi o randevular var olmayan bir hizmeti gösterirdi).
    bool RandevusuVarMi(int id);

    // Bulamazsa false döner. Randevu kontrolünü controller önce yapar.
    bool Sil(int id);
}
