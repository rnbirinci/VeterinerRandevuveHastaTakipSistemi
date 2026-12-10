using VetKlinik.Models;

namespace VetKlinik.Services;

// Aşı kayıtlarıyla ilgili yapılabilecek işler.
//
// Aşı kaydının kendisinde sahip bilgisi yok; kaydın sahibi, bağlı olduğu hayvanın
// sahibidir. Bu yüzden yetki kontrolü hayvan üzerinden yapılıyor ve her metot
// evcil hayvan servisindeki gibi bir sahipId alıyor.
public interface IAsiKaydiServisi
{
    // Kaydı hayvanıyla birlikte getirir. Kayıt yoksa YA DA hayvan başka bir üyeninse null.
    Task<AsiKaydi?> Getir(int id, string sahipId);

    // Hayvan bu üyenin değilse kaydetmez, null döner.
    Task<AsiKaydi?> Ekle(AsiKaydi kayit, string sahipId);

    // Kayıt bulunamazsa ya da başka bir üyeninse false döner.
    // Kaydın hangi hayvana ait olduğu değiştirilemez.
    Task<bool> Guncelle(AsiKaydi kayit, string sahipId);

    // Kayıt bulunamazsa ya da başka bir üyeninse false döner.
    Task<bool> Sil(int id, string sahipId);
}
