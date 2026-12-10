using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services;

// IAsiKaydiServisi'nin veritabanıyla (EF Core) çalışan hali.
public class AsiKaydiServisi : IAsiKaydiServisi
{
    private readonly VetKlinikContext _db;

    public AsiKaydiServisi(VetKlinikContext db)
    {
        _db = db;
    }

    public async Task<AsiKaydi?> Getir(int id, string sahipId)
    {
        // a.EvcilHayvan!.SahipId: navigation üzerinden koşul yazıyoruz. EF Core bunu
        // SQL'de AsiKayitlari ile EvcilHayvanlar tablolarını birleştiren bir JOIN'e çevirir.
        // Sahip bilgisi aşı kaydında değil hayvanda durduğu için bu birleştirme şart.
        //
        // Ünlem (!) yalnızca derleyici için: EvcilHayvan nullable olduğu için derleyici
        // "null olabilir" uyarısı verirdi. Sorgu veritabanında çalıştığı için burada
        // gerçekten null'a erişilmiyor; ! ile "biliyorum, sorun yok" diyoruz.
        //
        // Include(a => a.EvcilHayvan): hayvanı da getir; controller hayvanın adını
        // ve doğum tarihini kullanacak.
        return await _db.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .FirstOrDefaultAsync(a => a.Id == id && a.EvcilHayvan!.SahipId == sahipId);
    }

    public async Task<AsiKaydi?> Ekle(AsiKaydi kayit, string sahipId)
    {
        // Yeni kayıt için önce hayvanın bu üyenin olup olmadığına bakıyoruz.
        // AnyAsync yalnızca "var mı?" diye sorar, kaydın kendisini getirmez.
        bool hayvanBuUyenin = await _db.EvcilHayvanlar
            .AnyAsync(h => h.Id == kayit.EvcilHayvanId && h.SahipId == sahipId);
        if (!hayvanBuUyenin)
        {
            return null;
        }

        _db.AsiKayitlari.Add(kayit);
        await _db.SaveChangesAsync();
        return kayit;
    }

    public async Task<bool> Guncelle(AsiKaydi kayit, string sahipId)
    {
        AsiKaydi? mevcut = await Getir(kayit.Id, sahipId);
        if (mevcut == null)
        {
            return false;
        }

        // EvcilHayvanId'ye dokunmuyoruz: kayıt başka bir hayvana taşınamaz.
        mevcut.AsiAdi = kayit.AsiAdi;
        mevcut.YapildigiTarih = kayit.YapildigiTarih;
        mevcut.SonrakiDozTarihi = kayit.SonrakiDozTarihi;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Sil(int id, string sahipId)
    {
        AsiKaydi? kayit = await Getir(id, sahipId);
        if (kayit == null)
        {
            return false;
        }

        _db.AsiKayitlari.Remove(kayit);
        await _db.SaveChangesAsync();
        return true;
    }
}
