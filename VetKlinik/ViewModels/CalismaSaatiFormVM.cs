using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Kliniğin bir gününün çalışma saatlerini düzenleme formu.
public class CalismaSaatiFormVM : IValidatableObject
{
    public int Id { get; set; }

    // Yalnızca başlıkta göstermek için; formdan gelmez, controller doldurur.
    public string GunAdi { get; set; } = "";

    // İşaretliyse o gün klinik kapalıdır, saatler dikkate alınmaz.
    [Display(Name = "Klinik bu gün kapalı")]
    public bool KapaliMi { get; set; }

    [Required(ErrorMessage = "{0} saatini seçin.")]
    [Display(Name = "Açılış")]
    public TimeOnly? Acilis { get; set; }

    [Required(ErrorMessage = "{0} saatini seçin.")]
    [Display(Name = "Kapanış")]
    public TimeOnly? Kapanis { get; set; }

    // Attribute'ler tek alana bakar; iki alanı karşılaştıran kural burada.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!KapaliMi && Kapanis <= Acilis)
        {
            yield return new ValidationResult("Kapanış saati açılış saatinden sonra olmalıdır.",
                new[] { nameof(Kapanis) });
        }
    }
}
