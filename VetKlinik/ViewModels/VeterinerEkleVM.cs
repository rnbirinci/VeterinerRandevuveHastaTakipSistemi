using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Veteriner ekleme formu: düzenleme formundaki alanlar ve bir de parola.
//
// Neden ayrı sınıf? Parola yalnızca hesap açılırken giriliyor. VeterinerFormVM'e zorunlu
// olarak yazsaydık düzenleme formu da her seferinde parola isterdi. Kalıtım sayesinde
// ortak alanları tekrar yazmıyoruz.
public class VeterinerEkleVM : VeterinerFormVM
{
    // En az uzunluk Program.cs'teki Identity ayarıyla aynı olmalı.
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} en az {2} karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Giriş parolası")]
    public string Parola { get; set; } = "";
}
