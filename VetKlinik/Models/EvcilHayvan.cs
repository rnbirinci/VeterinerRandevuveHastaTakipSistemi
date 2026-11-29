namespace VetKlinik.Models;

/// <summary>
/// Bir üyenin (hayvan sahibinin) kaydettiği evcil hayvan.
/// Bir üyenin birden fazla hayvanı olabilir (bire-çok).
/// </summary>
public class EvcilHayvan
{
    public int Id { get; set; }

    /// <summary>
    /// Sahibin Kullanici.Id'si. YETKİLENDİRMENİN dayandığı alan:
    /// "Bir üye, adres çubuğunda id değiştirerek başka bir üyenin hayvanını
    /// görememelidir" kuralı, SahipId'yi aktif kullanıcıyla karşılaştırarak uygulanır.
    /// </summary>
    public string SahipId { get; set; } = "";

    public string Ad { get; set; } = "";
    public HayvanTuru Tur { get; set; }
    public string? Irk { get; set; }

    /// <summary>DateOnly: yalnızca tarih, saat kısmı yok. Doğum "saati" tutmayız.</summary>
    public DateOnly DogumTarihi { get; set; }

    public decimal Kilo { get; set; }

    /// <summary>İsteğe bağlı fotoğraf; wwwroot altındaki dosyanın yolu (ör. /uploads/pamuk.jpg).</summary>
    public string? FotografYolu { get; set; }
}
