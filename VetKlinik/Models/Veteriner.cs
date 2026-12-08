namespace VetKlinik.Models;

// Klinikte görev yapan veteriner hekim.
//
// Adı, e-postası Kullanici'da durur (KullaniciId ile bağlı, bire-bir).
// Burada yalnızca veterinere ÖZGÜ bilgiler var; aynı bilgiyi iki yerde
// tutmayız (veri tekrarı).
public class Veteriner
{
    public int Id { get; set; }

    // FOREIGN KEY: veterinerin giriş hesabı (Kullanicilar tablosundaki bir satırın Id'si).
    // Adı "navigation adı + Id" kalıbına uyduğu için EF Core aşağıdaki Kullanici ile kendisi eşler.
    public string KullaniciId { get; set; } = "";

    // NAVIGATION PROPERTY: KullaniciId'nin gösterdiği satırın kendisi.
    // Tabloda sütun DEĞİLDİR. Sorguda Include(v => v.Kullanici) yazılmazsa null gelir;
    // bu yüzden nullable.
    public Kullanici? Kullanici { get; set; }

    // ÇOKA-ÇOK İLİŞKİLER
    // Bir veteriner birçok hizmet verebilir, bir hizmeti birçok veteriner verebilir.
    // İki tarafa da liste yazmak yeterli (Hizmet.Veterinerler); aradaki tabloyu
    // (HizmetVeteriner) EF Core kendisi kurar, o tablo için sınıf yazmıyoruz.
    public List<Hizmet> Hizmetler { get; set; } = [];
    public List<UzmanlikAlani> UzmanlikAlanlari { get; set; } = [];

    // BİRE-ÇOK: veterinerin haftalık çalışma aralıkları.
    public List<MusaitlikSaati> MusaitlikSaatleri { get; set; } = [];
}
