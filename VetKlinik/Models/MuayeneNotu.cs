namespace VetKlinik.Models;

/// <summary>
/// Tamamlanan bir randevu için veterinerin girdiği muayene notu.
///
/// Randevu ile BİRE-BİR: her randevunun en fazla bir notu olur
/// (RandevuId tekildir). Neden Randevu'nun içine sütun olarak koymadık?
/// Notu olmayan randevuların çoğunda bu alanlar boş dururdu; ayrıca not,
/// randevudan farklı bir kişinin (yalnızca veterinerin) yazdığı ayrı bir belge.
/// </summary>
public class MuayeneNotu
{
    public int Id { get; set; }
    public int RandevuId { get; set; }
    public string Teshis { get; set; } = "";
    public string? Tedavi { get; set; }
    public string? Notlar { get; set; }
    public DateTime YazilmaTarihi { get; set; } = DateTime.Now;
}
