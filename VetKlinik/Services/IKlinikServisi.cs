using VetKlinik.Models;

namespace VetKlinik.Services;

/// <summary>
/// Kliniğin genel bilgileri. Şimdilik yalnızca haftalık çalışma saatleri;
/// sistemde tek bir klinik olduğu için klinik ekleme/silme yok.
/// </summary>
public interface IKlinikServisi
{
    /// <summary>Yedi günün çalışma saatleri, Pazartesi'den Pazar'a sıralı.</summary>
    List<KlinikCalismaSaati> CalismaSaatleriniGetir();
}
