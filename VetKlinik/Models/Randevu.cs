namespace VetKlinik.Models;

/// <summary>
/// Hayvan sahibinin aldığı randevu: hangi hayvan, hangi hizmet, hangi hekim, ne zaman.
///
/// Neden SahipId yok? Sahip zaten Randevu → EvcilHayvan → SahipId yolundan
/// bulunur. Aynı bilgiyi iki yerde tutarsak bir gün ikisi çelişebilir.
/// </summary>
public class Randevu
{
    public int Id { get; set; }
    public int EvcilHayvanId { get; set; }
    public int VeterinerId { get; set; }
    public int HizmetId { get; set; }

    public DateTime Baslangic { get; set; }

    // KOPYA ALANLAR — randevu oluşturulduğu anda Hizmet'ten kopyalanır.
    // Admin yarın muayene ücretini 500'den 600'e çıkarsa, bugün 500'e alınmış
    // randevu 500 olarak kalmalıdır (ödev: "Randevu detayları (hizmet, süre,
    // ücret, …) sistemde saklanacaktır").
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }

    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

    /// <summary>Veteriner/admin reddederse nedenini yazar; üye kendi randevusunda görür.</summary>
    public string? RetNedeni { get; set; }

    public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

    /// <summary>
    /// HESAPLANAN özellik — saklanmaz, her okunuşta hesaplanır.
    /// Ayrı bir "Bitis" alanı tutsaydık Baslangic veya SureDakika değiştiğinde
    /// onu güncellemeyi unutabilirdik.
    ///
    /// Çakışma kuralı (iki aralık ne zaman çakışır?):
    ///   yeni.Baslangic &lt; mevcut.Bitis  VE  mevcut.Baslangic &lt; yeni.Bitis
    /// </summary>
    public DateTime Bitis => Baslangic.AddMinutes(SureDakika);
}
