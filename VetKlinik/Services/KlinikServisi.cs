using System.Globalization;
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

    public async Task<KlinikCalismaSaati?> CalismaSaatiGetir(int id)
    {
        return await _db.KlinikCalismaSaatleri.FindAsync(id);
    }

    public async Task<string?> CalismaSaatiniGuncelle(int id, TimeOnly acilis, TimeOnly kapanis, bool kapaliMi)
    {
        KlinikCalismaSaati? saat = await CalismaSaatiGetir(id);
        if (saat == null)
        {
            return "Çalışma saati bulunamadı.";
        }

        // Hekimlerin o günkü saatleri yeni aralığın içinde kalıyor mu?
        // Randevu alınırken yalnızca hekimin saatine bakılıyor. Burada kontrol etmeseydik
        // klinik kapalıyken bile o hekimden randevu alınabilirdi.
        List<MusaitlikSaati> hekimSaatleri = await _db.MusaitlikSaatleri
            .Include(m => m.Veteriner!.Kullanici)
            .Where(m => m.Gun == saat.Gun)
            .ToListAsync();

        List<string> disaridaKalanlar = hekimSaatleri
            .Where(m => kapaliMi || m.Baslangic < acilis || m.Bitis > kapanis)
            .Select(m => $"{m.Veteriner?.Kullanici?.AdSoyad} ({m.Baslangic:HH:mm} - {m.Bitis:HH:mm})")
            .ToList();

        if (disaridaKalanlar.Count > 0)
        {
            string gunAdi = CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(saat.Gun);
            return $"Şu hekimlerin {gunAdi} saatleri kliniğin yeni saatlerinin dışında kalıyor: " +
                   $"{string.Join(", ", disaridaKalanlar)}. Önce bu hekimlerin çalışma saatlerini değiştirin.";
        }

        saat.Acilis = acilis;
        saat.Kapanis = kapanis;
        saat.KapaliMi = kapaliMi;
        await _db.SaveChangesAsync();
        return null;
    }
}
