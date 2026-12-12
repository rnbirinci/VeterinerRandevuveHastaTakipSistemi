using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Muayene notu formu. Not ekleme ve düzenleme aynı form: not varsa alanlar dolu gelir.
public class MuayeneNotuFormVM
{
    // Yalnızca ekranda göstermek için; formdan okunmaz.
    public int RandevuId { get; set; }
    public string HayvanAdi { get; set; } = "";

    [Required(ErrorMessage = "Teşhis zorunludur.")]
    [StringLength(500, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Teşhis")]
    public string Teshis { get; set; } = "";

    // Tedavi gerekmeyebilir (kontrol muayenesi gibi), bu yüzden isteğe bağlı.
    [StringLength(1000, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Tedavi")]
    public string? Tedavi { get; set; }
}
