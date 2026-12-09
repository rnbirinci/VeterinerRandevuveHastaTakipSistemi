using VetKlinik.Models;

namespace VetKlinik.Services;

// Evcil hayvanlarla ilgili yapılabilecek işler.
//
// Hizmet servisinden farkı: hemen her metot bir sahipId alıyor. Bir üye yalnızca
// kendi hayvanlarını görebilir ve değiştirebilir. Bu kuralı controller'a bırakmak
// yerine sorgunun içine koyuyoruz: "Id'si 3 olan hayvan" değil, "Id'si 3 olan VE
// sahibi bu üye olan hayvan" diye soruyoruz. Böylece kontrolü unutmak mümkün olmuyor.
public interface IEvcilHayvanServisi
{
    // Üyenin bütün hayvanları, ada göre sıralı.
    Task<List<EvcilHayvan>> SahibininHayvanlari(string sahipId);

    // Hayvan yoksa YA DA başka bir üyeye aitse null döner.
    Task<EvcilHayvan?> Getir(int id, string sahipId);

    // Getir ile aynı, ek olarak aşı kayıtlarını da yükler (detay sayfası için).
    Task<EvcilHayvan?> DetayGetir(int id, string sahipId);

    Task<EvcilHayvan> Ekle(EvcilHayvan hayvan);

    // Hayvan yoksa ya da başka bir üyeye aitse false döner.
    Task<bool> Guncelle(EvcilHayvan hayvan);

    // Üyenin bu adla başka bir hayvanı var mı? Bir üyenin iki "Pamuk"u olursa
    // "Pamuk'un bir sonraki aşısı ne zaman?" sorusunun cevabı belirsiz kalır.
    // haricId: düzenlenen hayvanın kendisi sayılmasın diye (eklemede 0).
    Task<bool> AyniAdVarMi(string sahipId, string ad, int haricId);

    // Hayvanın randevusu var mı? Varsa silinemez; randevular hastanın geçmişidir.
    Task<bool> RandevusuVarMi(int id);

    // Hayvan yoksa ya da başka bir üyeye aitse false döner.
    // Aşı kayıtları da hayvanla birlikte silinir (Cascade).
    Task<bool> Sil(int id, string sahipId);
}
