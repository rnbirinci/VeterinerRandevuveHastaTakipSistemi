using System.ComponentModel.DataAnnotations;
using VetKlinik.Models;

namespace VetKlinik.ViewModels;

// Randevu alma ve düzenleme formunun ViewModel'i.
//
// Asıl kurallar (hekim çalışıyor mu, saat dolu mu) RandevuServisi'nde. Buradaki
// attribute'ler yalnızca formun dolu gelip gelmediğine bakıyor.
public class RandevuFormVM : IValidatableObject
{
    // Düzenlemede hangi randevu olduğunu view'a taşır; yeni randevuda 0.
    public int Id { get; set; }

    // Seçimler nullable: hiçbir şey seçilmeden gönderilirse null gelir, [Required] yakalar.
    [Required(ErrorMessage = "Bir evcil hayvan seçin.")]
    [Display(Name = "Evcil hayvan")]
    public int? EvcilHayvanId { get; set; }

    [Required(ErrorMessage = "Bir hizmet seçin.")]
    [Display(Name = "Hizmet")]
    public int? HizmetId { get; set; }

    [Required(ErrorMessage = "Bir veteriner seçin.")]
    [Display(Name = "Veteriner")]
    public int? VeterinerId { get; set; }

    // Tarih ve saat ayrı kutular; controller ikisini birleştirip DateTime yapar.
    [Required(ErrorMessage = "{0} seçin.")]
    [Display(Name = "Tarih")]
    public DateOnly? Tarih { get; set; }

    [Required(ErrorMessage = "{0} seçin.")]
    [Display(Name = "Saat")]
    public TimeOnly? Saat { get; set; }

    // ---- Açılır listelerin seçenekleri. Formdan gelmez; controller doldurur. ----
    public List<EvcilHayvan> Hayvanlar { get; set; } = [];
    public List<Hizmet> Hizmetler { get; set; } = [];
    public List<VeterinerSecenekVM> Veterinerler { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Saate kadar inen asıl "geçmiş mi?" kontrolü serviste; bu yalnızca bariz
        // hatayı (dünün tarihi) erkenden ve tarih kutusunun altında göstermek için.
        if (Tarih < DateOnly.FromDateTime(DateTime.Today))
        {
            yield return new ValidationResult("Geçmiş bir tarihe randevu alınamaz.", new[] { nameof(Tarih) });
        }
    }
}

// Hekim açılır listesindeki bir seçenek. Ekranda adın yanında çalışma saatleri de
// yazıyor; kullanıcı uygun bir saat seçebilsin diye. Controller saatleri hazırlayıp metin yapar.
public class VeterinerSecenekVM
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";

    // "Pazartesi 09:00-13:00; Çarşamba 13:00-18:00" gibi.
    public string CalismaSaatleri { get; set; } = "";
}
