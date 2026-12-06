using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Hizmet ekleme ve düzenleme formunun ViewModel'i.
//
// Neden Hizmet sınıfını doğrudan kullanmıyoruz? Formun kabul edeceği alanlar
// burada açıkça yazılı. Entity'yi action parametresi yapsaydık kullanıcı formda
// olmayan alanları da gönderip değiştirebilirdi (over-posting). Ayrıca doğrulama
// kuralları ve ekranda görünen alan adları entity'yi kirletmeden burada durur.
//
// Doğrulama kuralları da burada, attribute olarak yazılı. Ekle ve Duzenle aynı
// ViewModel'i kullandığı için ikisi de aynı kurallardan geçer.
// Mesajlardaki {0} alanın [Display] adıyla, {1} ve {2} de sınır değerleriyle dolar.
public class HizmetFormVM
{
    // Düzenlemede hangi hizmet olduğunu view'a taşır; eklemede 0'dır.
    public int Id { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")]
    [Display(Name = "Hizmet adı")]
    public string Ad { get; set; } = "";

    // Sayısal alanlar bilerek nullable (int?, decimal?). Kutu boş gönderilirse
    // null olarak bağlanır ve [Required] bunu yakalayıp kendi mesajını gösterir.
    // int olsaydı boş değer daha bağlanırken hata verir, mesaj İngilizce çıkardı.
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Range(5, 480, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    [Display(Name = "Süre (dakika)")]
    public int? SureDakika { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Range(1.0, 100000.0, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    [Display(Name = "Ücret (TL)")]
    public decimal? Ucret { get; set; }
}
