using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services;

// IHizmetServisi'nin veritabanıyla (EF Core) çalışan hali.
public class HizmetServisi : IHizmetServisi
{
    private readonly VetKlinikContext _db;

    // Context'i DI verir; her HTTP isteği için yeni bir context (AddDbContext onu Scoped kaydeder).
    public HizmetServisi(VetKlinikContext db)
    {
        _db = db;
    }

    public async Task<List<Hizmet>> TumunuGetir()
    {
        // Ada göre sıralamayı BİLEREK C#'ta yapıyoruz. SQLite metinleri Türkçe kurallarla
        // sıralamayı bilmez: "Çip takma" Z'den sonraya düşerdi. Tablo küçük olduğu için
        // hepsini alıp Türkçe kurallarla (CurrentCulture) sıralıyoruz.
        List<Hizmet> hizmetler = await _db.Hizmetler.ToListAsync();
        return hizmetler.OrderBy(h => h.Ad, StringComparer.CurrentCulture).ToList();
    }

    public async Task<Hizmet?> Getir(int id)
    {
        // FindAsync: primary key ile tek kayıt. Bulamazsa null.
        return await _db.Hizmetler.FindAsync(id);
    }

    public async Task<Hizmet> Ekle(Hizmet hizmet)
    {
        // Add yalnızca "eklenecek" diye işaretler; INSERT, SaveChangesAsync'te gider.
        // Id'yi veritabanı verir (AUTOINCREMENT) ve EF Core onu nesneye geri yazar.
        _db.Hizmetler.Add(hizmet);
        await _db.SaveChangesAsync();
        return hizmet;
    }

    public async Task<bool> Guncelle(Hizmet hizmet)
    {
        Hizmet? mevcut = await Getir(hizmet.Id);
        if (mevcut == null)
        {
            return false;
        }

        // Context, okuduğu nesneyi İZLİYOR. Alanlarını değiştirmemiz yeterli;
        // SaveChangesAsync neyin değiştiğini bulup yalnızca onlar için UPDATE yazar.
        // Eski randevular etkilenmez; süre ve ücret onlara kopyalanmıştı.
        mevcut.Ad = hizmet.Ad;
        mevcut.SureDakika = hizmet.SureDakika;
        mevcut.Ucret = hizmet.Ucret;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AyniAdVarMi(string ad, int haricId)
    {
        // Karşılaştırma da C#'ta: SQLite Türkçe büyük/küçük harf eşleştirmesini bilmez
        // ("aşı" ile "AŞI"yı aynı saymaz), CurrentCultureIgnoreCase da SQL'e çevrilemez.
        // Veritabanından yalnızca diğer hizmetlerin adlarını alıyoruz (Select).
        List<string> adlar = await _db.Hizmetler
            .Where(h => h.Id != haricId)
            .Select(h => h.Ad)
            .ToListAsync();

        return adlar.Any(a => string.Equals(a, ad.Trim(), StringComparison.CurrentCultureIgnoreCase));
    }

    public async Task<bool> RandevusuVarMi(int id)
    {
        // AnyAsync, SQL'de EXISTS olur: satırları getirmez, yalnızca var mı yok mu bakar.
        return await _db.Randevular.AnyAsync(r => r.HizmetId == id);
    }

    public async Task<bool> Sil(int id)
    {
        Hizmet? hizmet = await Getir(id);
        if (hizmet == null)
        {
            return false;
        }

        // Veterinerlerin "verdiği hizmetler" bağlantıları (ara tablodaki satırlar)
        // cascade ile veritabanında kendiliğinden silinir.
        _db.Hizmetler.Remove(hizmet);
        await _db.SaveChangesAsync();
        return true;
    }
}
