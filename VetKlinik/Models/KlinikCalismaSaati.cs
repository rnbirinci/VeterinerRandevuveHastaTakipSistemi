namespace VetKlinik.Models;

/// <summary>
/// Kliniğin haftanın her günü için açılış-kapanış saati (ödev madde 1:
/// "Her kliniğin çalışma saatleri … tanımlanabilecektir").
///
/// Tek klinik olduğu için ayrı bir Klinik sınıfı yok; haftanın 7 günü için 7 satır var.
/// </summary>
public class KlinikCalismaSaati
{
    public int Id { get; set; }
    public DayOfWeek Gun { get; set; }
    public TimeOnly Acilis { get; set; }
    public TimeOnly Kapanis { get; set; }

    /// <summary>true ise o gün klinik kapalıdır; Acilis/Kapanis dikkate alınmaz.</summary>
    public bool KapaliMi { get; set; }
}
