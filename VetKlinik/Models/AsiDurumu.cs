using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models;

// Bir aşı kaydının BUGÜNE göre durumu. Veritabanında saklanmaz; her gösterimde
// tarihlerden hesaplanır (bkz. Services/AsiTakvimi.cs). Saklasaydık tarih ilerledikçe
// "Yaklaşıyor" yazan kayıtları her gün elle "Gecikti"ye çevirmek gerekirdi.
public enum AsiDurumu
{
    // Sonraki doz tarihi yok; tekrarı olmayan aşı.
    [Display(Name = "Tek doz")] TekDoz = 1,

    // Aynı aşının daha yeni bir kaydı var; bu kaydın sonraki dozu zaten yapılmış.
    [Display(Name = "Yenilendi")] Yenilendi = 2,

    // Sonraki doz ileride, henüz yaklaşmadı.
    [Display(Name = "Planlı")] Planli = 3,

    // Sonraki doza birkaç hafta kaldı.
    [Display(Name = "Yaklaşıyor")] Yaklasiyor = 4,

    // Sonraki dozun tarihi geçti ve yapılmadı.
    Gecikti = 5
}
