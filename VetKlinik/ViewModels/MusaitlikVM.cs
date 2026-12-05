using System.ComponentModel.DataAnnotations;
using VetKlinik.Models;

namespace VetKlinik.ViewModels;

// Veterinerin müsaitlik saatleri sayfasının ViewModel'i.
// Sayfada iki şey var: mevcut saatlerin listesi ve yeni saat ekleme formu.
// Form yalnızca Gun, Baslangic ve Bitis alanlarını gönderir; diğerleri ekranda göstermek için.
public class MusaitlikVM
{
    public int VeterinerId { get; set; }
    public string AdSoyad { get; set; } = "";
    public List<MusaitlikSaati> Saatler { get; set; } = new List<MusaitlikSaati>();

    // Form alanları bilerek nullable: seçilmeden gönderilirse null gelir ve
    // "boş bırakıldı" durumunu yakalayabiliriz. Nullable olmasaydı boş gün
    // sessizce Pazar (0), boş saat de 00:00 olurdu.
    [Display(Name = "Gün")]
    public DayOfWeek? Gun { get; set; }

    [Display(Name = "Başlangıç")]
    public TimeOnly? Baslangic { get; set; }

    [Display(Name = "Bitiş")]
    public TimeOnly? Bitis { get; set; }
}
