namespace VetKlinik.Models;

// Bir üyenin (hayvan sahibinin) kaydettiği evcil hayvan.
// Bir üyenin birden fazla hayvanı olabilir (bire-çok).
public class EvcilHayvan
{
    public int Id { get; set; }

    // Sahibin Kullanici.Id'si. YETKİLENDİRMENİN dayandığı alan:
    // "Bir üye, adres çubuğunda id değiştirerek başka bir üyenin hayvanını
    // görememelidir" kuralı, SahipId'yi aktif kullanıcıyla karşılaştırarak uygulanır.
    public string SahipId { get; set; } = "";

    // Navigation: sahibin kendisi. Sınıfın adı Kullanici olsa da navigation'ın adı Sahip;
    // EF Core foreign key'i "navigation adı + Id" kalıbından (SahipId) buluyor.
    public Kullanici? Sahip { get; set; }

    public string Ad { get; set; } = "";
    public HayvanTuru Tur { get; set; }
    public string? Irk { get; set; }

    // DateOnly: yalnızca tarih, saat kısmı yok. Doğum "saati" tutmayız.
    public DateOnly DogumTarihi { get; set; }

    public decimal Kilo { get; set; }

    // Bire-çok: hayvanın aşı kayıtları ve randevuları.
    public List<AsiKaydi> AsiKayitlari { get; set; } = [];
    public List<Randevu> Randevular { get; set; } = [];

    // Ekranda gösterilecek yaş: "3 yaş", "5 aylık". Doğum tarihinden hesaplandığı için
    // ayrıca saklamıyoruz; saklasaydık her yıl elle güncellemek gerekirdi.
    // Bu bir metot olduğu için EF Core onu tabloya sütun olarak eklemez.
    public string YasMetni(DateOnly bugun)
    {
        int ay = (bugun.Year - DogumTarihi.Year) * 12 + (bugun.Month - DogumTarihi.Month);
        if (bugun.Day < DogumTarihi.Day)
        {
            ay--;   // ayın günü henüz gelmediyse o ay tamamlanmamış
        }

        if (ay < 1)
        {
            return "1 aydan küçük";
        }
        if (ay < 12)
        {
            return $"{ay} aylık";
        }
        return $"{ay / 12} yaş";
    }
}
