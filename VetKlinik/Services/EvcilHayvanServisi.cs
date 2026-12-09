using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services;

// IEvcilHayvanServisi'nin veritabanıyla (EF Core) çalışan hali.
public class EvcilHayvanServisi : IEvcilHayvanServisi
{
    private readonly VetKlinikContext _db;

    public EvcilHayvanServisi(VetKlinikContext db)
    {
        _db = db;
    }

    public async Task<List<EvcilHayvan>> SahibininHayvanlari(string sahipId)
    {
        // Where veritabanında çalışır (SQL'de WHERE SahipId = ...); yalnızca bu üyenin
        // hayvanları gelir. Sıralama ise Türkçe kurallarla olsun diye C#'ta.
        List<EvcilHayvan> hayvanlar = await _db.EvcilHayvanlar
            .Where(h => h.SahipId == sahipId)
            .ToListAsync();
        return hayvanlar.OrderBy(h => h.Ad, StringComparer.CurrentCulture).ToList();
    }

    public async Task<EvcilHayvan?> Getir(int id, string sahipId)
    {
        // FindAsync yalnızca Id'ye bakardı; başka üyenin hayvanı da gelirdi.
        // Bu yüzden iki koşulu birlikte sorguluyoruz.
        return await _db.EvcilHayvanlar
            .FirstOrDefaultAsync(h => h.Id == id && h.SahipId == sahipId);
    }

    public async Task<EvcilHayvan?> DetayGetir(int id, string sahipId)
    {
        // Include: hayvanla birlikte aşı kayıtlarını da tek seferde getir.
        // Yazmasaydık hayvan.AsiKayitlari boş liste olarak gelirdi.
        return await _db.EvcilHayvanlar
            .Include(h => h.AsiKayitlari)
            .FirstOrDefaultAsync(h => h.Id == id && h.SahipId == sahipId);
    }

    public async Task<EvcilHayvan> Ekle(EvcilHayvan hayvan)
    {
        _db.EvcilHayvanlar.Add(hayvan);
        await _db.SaveChangesAsync();
        return hayvan;
    }

    public async Task<bool> Guncelle(EvcilHayvan hayvan)
    {
        // Güncellenecek kaydı da sahibiyle birlikte arıyoruz: başka üyenin hayvanının
        // Id'si gönderilse bile bulunamaz, hiçbir şey değişmez.
        EvcilHayvan? mevcut = await Getir(hayvan.Id, hayvan.SahipId);
        if (mevcut == null)
        {
            return false;
        }

        // EF Core 'mevcut'u takip ediyor; alanlarını değiştirip SaveChanges demek yeterli.
        // SahipId'ye dokunmuyoruz: hayvanın sahibi formdan değiştirilemez.
        mevcut.Ad = hayvan.Ad;
        mevcut.Tur = hayvan.Tur;
        mevcut.Irk = hayvan.Irk;
        mevcut.DogumTarihi = hayvan.DogumTarihi;
        mevcut.Kilo = hayvan.Kilo;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AyniAdVarMi(string sahipId, string ad, int haricId)
    {
        // Yalnızca bu üyenin diğer hayvanlarının adları gelir. Karşılaştırma Türkçe
        // kurallarla ve büyük/küçük harfe bakmadan C#'ta ("PAMUK" ile "Pamuk" aynı).
        List<string> adlar = await _db.EvcilHayvanlar
            .Where(h => h.SahipId == sahipId && h.Id != haricId)
            .Select(h => h.Ad)
            .ToListAsync();
        return adlar.Any(a => string.Equals(a, ad.Trim(), StringComparison.CurrentCultureIgnoreCase));
    }

    public async Task<bool> RandevusuVarMi(int id)
    {
        return await _db.Randevular.AnyAsync(r => r.EvcilHayvanId == id);
    }

    public async Task<bool> Sil(int id, string sahipId)
    {
        EvcilHayvan? hayvan = await Getir(id, sahipId);
        if (hayvan == null)
        {
            return false;
        }

        // Aşı kayıtlarını ayrıca silmiyoruz; veritabanındaki Cascade kuralı onları
        // hayvanla birlikte siler.
        _db.EvcilHayvanlar.Remove(hayvan);
        await _db.SaveChangesAsync();
        return true;
    }
}
