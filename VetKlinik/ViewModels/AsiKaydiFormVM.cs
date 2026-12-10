using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Aşı kaydı ekleme ve düzenleme formunun ViewModel'i.
public class AsiKaydiFormVM : IValidatableObject
{
    // Düzenlemede hangi kayıt olduğunu view'a taşır; eklemede 0'dır.
    public int Id { get; set; }

    // Yalnızca ekranda göstermek için (başlık ve "Vazgeç" linki). Controller bunları
    // her seferinde veritabanından doldurur; formdan gelen değere güvenmez.
    public int HayvanId { get; set; }
    public string HayvanAdi { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Aşı adı")]
    public string AsiAdi { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Display(Name = "Yapıldığı tarih")]
    public DateOnly? YapildigiTarih { get; set; }

    // [Required] yok: tek dozluk aşılarda boş bırakılır.
    [Display(Name = "Sonraki doz tarihi")]
    public DateOnly? SonrakiDozTarihi { get; set; }

    // İki tarih kuralı da ya bugünün tarihine ya da diğer alana bağlı; bu yüzden
    // attribute ile değil burada yazılıyor.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        DateOnly bugun = DateOnly.FromDateTime(DateTime.Today);
        if (YapildigiTarih > bugun)
        {
            yield return new ValidationResult("Henüz yapılmamış bir aşı kaydedilemez; tarih bugünden sonra olamaz.",
                new[] { nameof(YapildigiTarih) });
        }

        // SonrakiDozTarihi boşsa (null) karşılaştırma false döner, hata verilmez.
        if (SonrakiDozTarihi <= YapildigiTarih)
        {
            yield return new ValidationResult("Sonraki doz tarihi, aşının yapıldığı tarihten sonra olmalıdır.",
                new[] { nameof(SonrakiDozTarihi) });
        }
    }
}
