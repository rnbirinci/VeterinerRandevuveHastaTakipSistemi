using VetKlinik.Models;

namespace VetKlinik.Services;

// Kliniğin genel bilgileri: haftalık çalışma saatleri.
// Sistemde tek bir klinik olduğu için klinik ekleme/silme yok.
public interface IKlinikServisi
{
    // Yedi günün çalışma saatleri, Pazartesi'den Pazar'a sıralı.
    Task<List<KlinikCalismaSaati>> CalismaSaatleriniGetir();

    // Tek bir günün saatleri; bulamazsa null.
    Task<KlinikCalismaSaati?> CalismaSaatiGetir(int id);

    // Başarılıysa null, değilse nedenini döndürür.
    // Yeni saatler bir hekimin o günkü çalışma aralığını dışarıda bırakıyorsa kaydetmez.
    Task<string?> CalismaSaatiniGuncelle(int id, TimeOnly acilis, TimeOnly kapanis, bool kapaliMi);
}
