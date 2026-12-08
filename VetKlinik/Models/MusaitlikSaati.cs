namespace VetKlinik.Models;

// Veterinerin HAFTALIK tekrar eden çalışma aralığı: "Dr. Ayşe her Pazartesi 09:00-13:00".
//
// Bir veterinerin aynı gün birden fazla aralığı olabilir (öğle arası için
// 09:00-12:00 ve 13:00-17:00 gibi). Kural: aralık, kliniğin o günkü çalışma
// saatlerinin içinde olmalı (KlinikCalismaSaati).
//
// DayOfWeek .NET'in hazır enum'udur (Sunday = 0, Monday = 1, …).
// TimeOnly yalnızca saat tutar; tarih kısmı yoktur; burada tam istediğimiz bu.
public class MusaitlikSaati
{
    public int Id { get; set; }
    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }   // navigation (Include yazılmazsa null)

    public DayOfWeek Gun { get; set; }
    public TimeOnly Baslangic { get; set; }
    public TimeOnly Bitis { get; set; }
}
