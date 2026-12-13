using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Üye olma formu. Rol alanı bilerek yok: siteden kayıt olan herkes Üye olur.
// Formda rol olsaydı biri isteği değiştirip kendini admin yapabilirdi.
public class KayitVM
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")]
    [Display(Name = "Ad soyad")]
    public string AdSoyad { get; set; } = "";

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = "";

    // En az uzunluk Program.cs'teki Identity ayarıyla aynı olmalı.
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} en az {2} karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Parola")]
    public string Parola { get; set; } = "";

    // [Compare]: değeri Parola ile aynı olmalı.
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Compare(nameof(Parola), ErrorMessage = "Parolalar aynı değil.")]
    [DataType(DataType.Password)]
    [Display(Name = "Parola tekrar")]
    public string ParolaTekrar { get; set; } = "";
}
