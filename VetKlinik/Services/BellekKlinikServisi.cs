using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services;

/// <summary>
/// IKlinikServisi'nin BELLEKTEKİ listelerle çalışan hali.
/// GEÇİCİ: Veritabanına geçince EF Core ile çalışan karşılığı yazılıp bu sınıf silinecek.
/// </summary>
public class BellekKlinikServisi : IKlinikServisi
{
    public List<KlinikCalismaSaati> CalismaSaatleriniGetir()
    {
        // DayOfWeek enum'unda Pazar = 0, Pazartesi = 1, ... Cumartesi = 6.
        // Doğrudan Gun'e göre sıralasak liste Pazar ile başlardı.
        // (gün + 6) % 7 hesabı Pazartesi'yi 0'a, Pazar'ı 6'ya taşır.
        return BellekDepo.KlinikCalismaSaatleri
            .OrderBy(s => ((int)s.Gun + 6) % 7)
            .ToList();
    }
}
