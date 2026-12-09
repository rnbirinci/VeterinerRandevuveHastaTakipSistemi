using System.ComponentModel.DataAnnotations;
using VetKlinik.Models;

namespace VetKlinik.ViewModels;

// Evcil hayvan ekleme ve düzenleme formunun ViewModel'i.
//
// Formda SahipId alanı BİLEREK yok. Sahip, giriş yapan üyedir ve controller onu
// oturumdan alır. Formda olsaydı kullanıcı gizli alanı değiştirip hayvanı başka
// birinin adına kaydedebilirdi (over-posting).
public class EvcilHayvanFormVM : IValidatableObject
{
    // Düzenlemede hangi hayvan olduğunu view'a taşır; eklemede 0'dır.
    public int Id { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Adı")]
    public string Ad { get; set; } = "";

    // Nullable: seçilmeden gönderilirse null gelir ve [Required] yakalar.
    // Nullable olmasaydı boş seçim enum'un varsayılan değeri olan 0'a düşerdi.
    [Required(ErrorMessage = "Bir tür seçin.")]
    [Display(Name = "Türü")]
    public HayvanTuru? Tur { get; set; }

    // Irk isteğe bağlı: melez ya da ırkı bilinmeyen hayvanlar var.
    [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Irkı")]
    public string? Irk { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Display(Name = "Doğum tarihi")]
    public DateOnly? DogumTarihi { get; set; }

    // Alt sınır küçük: muhabbet kuşu 40 gram (0,04 kg) gelebilir.
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Range(0.01, 200.0, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    [Display(Name = "Kilo (kg)")]
    public decimal? Kilo { get; set; }

    // Doğum tarihi bugünü geçemez. Bugünün tarihi değiştiği için bunu bir attribute'e
    // sabit değer olarak yazamıyoruz; Validate içinde o anki tarihle karşılaştırıyoruz.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        DateOnly bugun = DateOnly.FromDateTime(DateTime.Today);
        if (DogumTarihi > bugun)
        {
            yield return new ValidationResult("Doğum tarihi bugünden sonra olamaz.",
                new[] { nameof(DogumTarihi) });
        }
    }
}
