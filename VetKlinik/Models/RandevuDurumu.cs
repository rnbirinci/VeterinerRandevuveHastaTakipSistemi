using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models;

/// <summary>
/// Randevunun yaşam döngüsü (ödev: "Randevu 'Bekliyor' durumunda oluşur;
/// Admin veya ilgili veteriner onaylar ya da reddeder.")
///
///   Bekliyor ──► Onaylandi ──► Tamamlandi   (muayene notu ancak burada girilir)
///      │             │
///      ▼             ▼
///   Reddedildi    IptalEdildi
///
/// Çakışma hesabında yalnızca Bekliyor ve Onaylandi saati MEŞGUL eder;
/// reddedilmiş ya da iptal edilmiş bir randevunun saati yeniden alınabilir.
/// </summary>
public enum RandevuDurumu
{
    Bekliyor = 1,
    [Display(Name = "Onaylandı")] Onaylandi = 2,
    Reddedildi = 3,
    [Display(Name = "Tamamlandı")] Tamamlandi = 4,
    [Display(Name = "İptal Edildi")] IptalEdildi = 5
}
