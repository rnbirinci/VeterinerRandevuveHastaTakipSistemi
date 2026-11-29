namespace VetKlinik.Models;

/// <summary>
/// Klinikte görev yapan veteriner hekim.
///
/// Adı, e-postası Kullanici'da durur (KullaniciId ile bağlı, bire-bir).
/// Burada yalnızca veterinere ÖZGÜ bilgiler var — aynı bilgiyi iki yerde
/// tutmayız (veri tekrarı).
/// </summary>
public class Veteriner
{
    public int Id { get; set; }

    /// <summary>Veterinerin giriş hesabı (Kullanici.Id). Kendi randevularını bununla görür.</summary>
    public string KullaniciId { get; set; } = "";

    public string Unvan { get; set; } = "Vet. Hek.";
    public string? Biyografi { get; set; }

    // ÇOKA-ÇOK İLİŞKİLER
    // Bir veteriner birçok hizmet verebilir, bir hizmeti birçok veteriner verebilir.
    // Şimdilik yalnızca karşı tarafın Id'lerini tutuyoruz (hocanın Kitap.KategoriId'si gibi).
    // Hafta 8'de EF Core bunları gezinme özelliklerine (List<Hizmet>) çevirip
    // ara tabloyu kendisi oluşturacak.
    public List<int> HizmetIdleri { get; set; } = [];
    public List<int> UzmanlikAlaniIdleri { get; set; } = [];
}
