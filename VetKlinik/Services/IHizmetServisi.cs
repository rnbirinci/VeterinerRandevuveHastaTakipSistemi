using VetKlinik.Models;

namespace VetKlinik.Services;

// Hizmetlerle ilgili YAPILABİLECEK işlerin listesi.
//
// Arayüz "ne yapılır"ı söyler, "nasıl yapılır"ı söylemez. Controller yalnızca
// bu arayüzü tanır; verinin nerede durduğunu bilmez.
//
// Dönüş tipleri Task<...>: her metot veritabanına gidiyor ve ASYNC çalışıyor.
// Çağıran taraf önüne await yazar; sorgu veritabanında beklerken sunucu boşta
// beklemez, o sırada başka isteklere bakar.
public interface IHizmetServisi
{
    Task<List<Hizmet>> TumunuGetir();

    // Bulamazsa null döner → controller NotFound() verir.
    Task<Hizmet?> Getir(int id);

    // Id'yi veritabanı verir; eklenen hizmeti (Id'si dolu) geri döndürür.
    Task<Hizmet> Ekle(Hizmet hizmet);

    // Bulamazsa false döner.
    Task<bool> Guncelle(Hizmet hizmet);

    // Bu adla başka bir hizmet var mı? Büyük/küçük harf farkına bakmaz.
    // haricId: düzenlenen hizmetin kendisi sayılmasın diye (eklemede 0).
    Task<bool> AyniAdVarMi(string ad, int haricId);

    // Bu hizmete bağlı randevu var mı? Varsa hizmet silinemez
    // (silinseydi o randevular var olmayan bir hizmeti gösterirdi).
    Task<bool> RandevusuVarMi(int id);

    // Bulamazsa false döner. Randevu kontrolünü controller önce yapar.
    Task<bool> Sil(int id);
}
