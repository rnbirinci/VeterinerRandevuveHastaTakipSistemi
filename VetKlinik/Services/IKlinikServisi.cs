using VetKlinik.Models;

namespace VetKlinik.Services;

// Kliniğin genel bilgileri. Şimdilik yalnızca haftalık çalışma saatleri;
// sistemde tek bir klinik olduğu için klinik ekleme/silme yok.
public interface IKlinikServisi
{
    // Yedi günün çalışma saatleri, Pazartesi'den Pazar'a sıralı.
    Task<List<KlinikCalismaSaati>> CalismaSaatleriniGetir();
}
