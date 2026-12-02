using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// Hizmet ekleme ve düzenleme formunun ViewModel'i.
//
// Neden Hizmet sınıfını doğrudan kullanmıyoruz? Formun kabul edeceği alanlar
// burada açıkça yazılı. Entity'yi action parametresi yapsaydık kullanıcı formda
// olmayan alanları da gönderip değiştirebilirdi (over-posting). Ayrıca doğrulama
// kuralları ve ekranda görünen alan adları entity'yi kirletmeden burada durur.
public class HizmetFormVM
{
    // Düzenlemede hangi hizmet olduğunu view'a taşır; eklemede 0'dır.
    public int Id { get; set; }

    [Display(Name = "Hizmet adı")]
    public string Ad { get; set; } = "";

    // Sayısal alanlar bilerek nullable (int?, decimal?). Kutu boş gönderilirse
    // null olarak bağlanır; doğrulama eklendiğinde "boş bırakılamaz" mesajını
    // ancak böyle gösterebiliriz.
    [Display(Name = "Süre (dakika)")]
    public int? SureDakika { get; set; }

    [Display(Name = "Ücret (TL)")]
    public decimal? Ucret { get; set; }
}
