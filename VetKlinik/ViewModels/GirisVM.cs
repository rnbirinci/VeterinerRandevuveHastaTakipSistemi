using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Giriş formu.
public class GirisVM
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = "";

    // DataType.Password: kutunun tipi password olur, yazılanlar görünmez.
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [DataType(DataType.Password)]
    [Display(Name = "Parola")]
    public string Parola { get; set; } = "";

    // İşaretlenirse tarayıcı kapansa da giriş açık kalır.
    [Display(Name = "Beni hatırla")]
    public bool BeniHatirla { get; set; }
}
