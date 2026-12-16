using System.ComponentModel.DataAnnotations;
using VetKlinik.Models;

namespace VetKlinik.Dtos;

// API'nin döndürdüğü randevu.
public class RandevuDto
{
    public int Id { get; set; }
    public string EvcilHayvan { get; set; } = "";
    public string Hizmet { get; set; } = "";
    public string Veteriner { get; set; } = "";
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public string Durum { get; set; } = "";

    // Randevuyu DTO'ya çevirir. REST API ve MCP aynı metodu kullanıyor.
    public static RandevuDto Olustur(Randevu r)
    {
        return new RandevuDto
        {
            Id = r.Id,
            EvcilHayvan = r.EvcilHayvan?.Ad ?? "",
            Hizmet = r.Hizmet?.Ad ?? "",
            Veteriner = r.Veteriner?.Kullanici?.AdSoyad ?? "",
            Baslangic = r.Baslangic,
            Bitis = r.Bitis,
            SureDakika = r.SureDakika,
            Ucret = r.Ucret,
            Durum = r.Durum.ToString()
        };
    }
}

// API'ye gönderilen yeni randevu isteği. Süre, ücret ve durum burada yok: onları
// gönderen belirleyemez, süre ve ücret hizmetten gelir, durum "Bekliyor" olur.
public class RandevuOlusturDto
{
    // Nullable: alan hiç gönderilmezse null gelir ve [Required] yakalar.
    // int olsaydı 0 gelir, eksik olduğu anlaşılmazdı.
    [Required(ErrorMessage = "evcilHayvanId gerekli.")]
    public int? EvcilHayvanId { get; set; }

    [Required(ErrorMessage = "hizmetId gerekli.")]
    public int? HizmetId { get; set; }

    [Required(ErrorMessage = "veterinerId gerekli.")]
    public int? VeterinerId { get; set; }

    [Required(ErrorMessage = "tarih gerekli.")]
    public DateOnly? Tarih { get; set; }

    [Required(ErrorMessage = "saat gerekli.")]
    public TimeOnly? Saat { get; set; }
}
