namespace VetKlinik.Models;

// Klinikte görev yapan veteriner hekim.
//
// Adı, e-postası Kullanici'da durur (KullaniciId ile bağlı, bire-bir).
// Burada yalnızca veterinere ÖZGÜ bilgiler var; aynı bilgiyi iki yerde
// tutmayız (veri tekrarı).
public class Veteriner
{
    public int Id { get; set; }

    // Veterinerin giriş hesabı (Kullanici.Id). Kendi randevularını bununla görür.
    public string KullaniciId { get; set; } = "";

    // ÇOKA-ÇOK İLİŞKİLER
    // Bir veteriner birçok hizmet verebilir, bir hizmeti birçok veteriner verebilir.
    // Şimdilik yalnızca karşı tarafın Id'lerini tutuyoruz. Veritabanına geçince
    // EF Core bunları gezinme özelliklerine (List<Hizmet>) çevirip aradaki
    // tabloyu kendisi oluşturacak.
    public List<int> HizmetIdleri { get; set; } = [];
    public List<int> UzmanlikAlaniIdleri { get; set; } = [];
}
