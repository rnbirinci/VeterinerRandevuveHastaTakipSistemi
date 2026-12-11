using VetKlinik.Models;

namespace VetKlinik.Services;

// Randevu oluşturma ve güncelleme işlemlerinin sonucu: ya başarılı (randevu dolu)
// ya da başarısız (Hata'da nedeni yazıyor).
//
// Neden bool ya da null döndürmüyoruz? Randevu birçok sebeple reddedilebilir:
// hekim o gün çalışmıyor, saat dolu, hayvanın aynı saatte başka randevusu var...
// Kullanıcıya hangisi olduğunu söylemek gerekiyor. Ödev de MCP aracının
// "çakışma varsa nedenini açıklamasını" istiyor; MVC sayfası da MCP aracı da
// bu Hata metnini kullanıcıya gösterecek.
public class RandevuSonucu
{
    public Randevu? Randevu { get; set; }
    public string? Hata { get; set; }

    public bool Basarili
    {
        get { return Hata == null; }
    }

    // Sonucu kurmanın iki kısa yolu: RandevuSonucu.Basari(randevu) ve RandevuSonucu.Basarisiz("...").
    public static RandevuSonucu Basari(Randevu randevu)
    {
        return new RandevuSonucu { Randevu = randevu };
    }

    public static RandevuSonucu Basarisiz(string hata)
    {
        return new RandevuSonucu { Hata = hata };
    }
}
