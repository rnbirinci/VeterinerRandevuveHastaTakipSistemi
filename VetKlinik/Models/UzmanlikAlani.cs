namespace VetKlinik.Models;

/// <summary>
/// Veteriner hekimin uzmanlık alanı: küçük hayvan, egzotik hayvan, cerrahi, dermatoloji…
///
/// Neden enum değil de ayrı bir sınıf? Admin yeni bir uzmanlık alanı
/// ekleyebilmeli; enum'a yeni değer eklemek kodu değiştirmeyi gerektirir.
/// </summary>
public class UzmanlikAlani
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
}
