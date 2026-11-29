namespace VetKlinik.Models;

/// <summary>
/// Kliniğin sunduğu hizmet: muayene, aşı, kısırlaştırma, diş temizliği, tıraş ve bakım…
///
/// Doğrulama kuralları ([Required], [Range]…) bu sınıfta DEĞİL, formun
/// ViewModel'inde olacak (Hafta 4 bölüm 4.4, Hafta 6 bölüm 2) — hocanın
/// Kitap / KitapEkleVM ayrımının aynısı.
/// </summary>
public class Hizmet
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string? Aciklama { get; set; }

    /// <summary>Randevunun takvimde kaplayacağı süre. Çakışma hesabı buna göre yapılır.</summary>
    public int SureDakika { get; set; }

    public decimal Ucret { get; set; }

    /// <summary>
    /// "Soft delete": geçmiş randevusu olan bir hizmet silinirse o randevular
    /// boşa düşer. Silmek yerine pasife alırız; pasif hizmet yeni randevularda
    /// listelenmez ama eski kayıtlar bozulmaz.
    /// </summary>
    public bool AktifMi { get; set; } = true;
}
