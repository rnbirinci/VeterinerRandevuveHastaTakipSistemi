namespace VetKlinik.Models;

// Veteriner hekimin uzmanlık alanı: küçük hayvan, egzotik hayvan, cerrahi, dermatoloji…
//
// Neden enum değil de ayrı bir sınıf? Admin yeni bir uzmanlık alanı
// ekleyebilmeli; enum'a yeni değer eklemek kodu değiştirmeyi gerektirir.
public class UzmanlikAlani
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";

    // Çoka-çok ilişkinin öbür tarafı: bu alanda uzman olan veterinerler.
    public List<Veteriner> Veterinerler { get; set; } = [];
}
