using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services;

// IKlinikServisi'nin veritabanıyla çalışan hali.
public class KlinikServisi : IKlinikServisi
{
    private readonly VetKlinikContext _db;

    public KlinikServisi(VetKlinikContext db)
    {
        _db = db;
    }

    public async Task<List<KlinikCalismaSaati>> CalismaSaatleriniGetir()
    {
        // DayOfWeek enum'unda Pazar = 0, Pazartesi = 1, ... Cumartesi = 6.
        // Doğrudan Gun'e göre sıralasak liste Pazar ile başlardı.
        // (gün + 6) % 7 hesabı Pazartesi'yi 0'a, Pazar'ı 6'ya taşır.
        // Bu hesap SQL'e çevrilir; sıralamayı veritabanı yapar.
        return await _db.KlinikCalismaSaatleri
            .OrderBy(s => ((int)s.Gun + 6) % 7)
            .ToListAsync();
    }
}
