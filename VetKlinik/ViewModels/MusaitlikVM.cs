using System.ComponentModel.DataAnnotations;
using VetKlinik.Models;

namespace VetKlinik.ViewModels;

// Veterinerin müsaitlik saatleri sayfasının ViewModel'i.
// Sayfada iki şey var: mevcut saatlerin listesi ve yeni saat ekleme formu.
// Form yalnızca Gun, Baslangic ve Bitis alanlarını gönderir; diğerleri ekranda göstermek için.
//
// IValidatableObject: attribute'ler tek bir alana bakar. "Bitiş başlangıçtan sonra
// olmalı" gibi iki alanı birlikte kontrol eden kurallar Validate metoduna yazılır.
public class MusaitlikVM : IValidatableObject
{
    public int VeterinerId { get; set; }
    public string AdSoyad { get; set; } = "";
    public List<MusaitlikSaati> Saatler { get; set; } = new List<MusaitlikSaati>();

    // Form alanları bilerek nullable: seçilmeden gönderilirse null gelir ve
    // [Required] bunu yakalar. Nullable olmasaydı boş gün sessizce Pazar (0),
    // boş saat de 00:00 olurdu.
    [Required(ErrorMessage = "Bir gün seçin.")]
    [Display(Name = "Gün")]
    public DayOfWeek? Gun { get; set; }

    [Required(ErrorMessage = "{0} saatini seçin.")]
    [Display(Name = "Başlangıç")]
    public TimeOnly? Baslangic { get; set; }

    [Required(ErrorMessage = "{0} saatini seçin.")]
    [Display(Name = "Bitiş")]
    public TimeOnly? Bitis { get; set; }

    // Çatı bu metodu yalnızca yukarıdaki attribute kuralları geçtiyse çağırır.
    // Yani buraya gelindiğinde Baslangic ve Bitis dolu, null değil.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Bitis <= Baslangic)
        {
            // İkinci parametre hatanın hangi alanın altında görüneceği.
            yield return new ValidationResult("Bitiş saati başlangıç saatinden sonra olmalıdır.",
                new[] { nameof(Bitis) });
        }
    }
}
