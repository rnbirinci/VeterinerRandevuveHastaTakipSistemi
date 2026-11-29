using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models;

/// <summary>
/// Evcil hayvanın türü.
///
/// Neden string değil de enum? Değerler sabit ve az sayıda. "Kedi" yerine "Kdi"
/// yazmak string'te sessizce geçer, enum'da derleme hatası verir.
///
/// [Display(Name = ...)] ekranda görünecek Türkçe adı belirler. Hafta 5'teki
/// &lt;select asp-items="Html.GetEnumSelectList&lt;HayvanTuru&gt;()"&gt; bu adları kullanır.
/// </summary>
public enum HayvanTuru
{
    Kedi = 1,
    [Display(Name = "Köpek")] Kopek = 2,
    [Display(Name = "Kuş")] Kus = 3,
    [Display(Name = "Tavşan")] Tavsan = 4,
    Kemirgen = 5,
    [Display(Name = "Sürüngen")] Surungen = 6,
    [Display(Name = "Diğer")] Diger = 99
}
