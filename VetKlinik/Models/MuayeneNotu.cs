namespace VetKlinik.Models;

// Tamamlanan bir randevu için veterinerin girdiği muayene notu.
//
// Randevu ile BİRE-BİR: her randevunun en fazla bir notu olur
// (RandevuId sütununda unique index var). Neden Randevu'nun içine sütun olarak koymadık?
// Notu olmayan randevuların çoğunda bu alanlar boş dururdu; ayrıca not,
// randevudan farklı bir kişinin (yalnızca veterinerin) yazdığı ayrı bir belge.
public class MuayeneNotu
{
    public int Id { get; set; }
    public int RandevuId { get; set; }
    public Randevu? Randevu { get; set; }   // navigation

    public string Teshis { get; set; } = "";
    public string? Tedavi { get; set; }
}
