namespace VetKlinik.Models;

// Kliniğin haftanın her günü için açılış ve kapanış saati.
//
// Tek klinik olduğu için ayrı bir Klinik sınıfı yok; haftanın 7 günü için 7 satır var.
public class KlinikCalismaSaati
{
    public int Id { get; set; }
    public DayOfWeek Gun { get; set; }
    public TimeOnly Acilis { get; set; }
    public TimeOnly Kapanis { get; set; }

    // true ise o gün klinik kapalıdır; Acilis/Kapanis dikkate alınmaz.
    public bool KapaliMi { get; set; }
}
