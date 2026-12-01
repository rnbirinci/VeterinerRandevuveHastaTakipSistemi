using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services;

/// <summary>
/// IVeterinerServisi'nin BELLEKTEKİ listelerle çalışan hali.
/// GEÇİCİ: Veritabanına geçince EF Core ile çalışan karşılığı yazılıp bu sınıf silinecek.
/// </summary>
public class BellekVeterinerServisi : IVeterinerServisi
{
    public List<Veteriner> TumunuGetir()
    {
        return BellekDepo.Veterinerler.ToList();
    }

    public Veteriner? Getir(int id)
    {
        return BellekDepo.Veterinerler.FirstOrDefault(v => v.Id == id);
    }

    public Kullanici? KullaniciGetir(string kullaniciId)
    {
        return BellekDepo.Kullanicilar.FirstOrDefault(k => k.Id == kullaniciId);
    }

    public List<UzmanlikAlani> UzmanlikAlanlariniGetir()
    {
        return BellekDepo.UzmanlikAlanlari.OrderBy(u => u.Ad).ToList();
    }

    public Veteriner Ekle(Veteriner veteriner, string adSoyad, string email)
    {
        // 1) Giriş hesabı. Id'yi GUID yapıyoruz; ileride Identity de kimlikleri böyle üretecek.
        var kullanici = new Kullanici
        {
            Id = Guid.NewGuid().ToString(),
            AdSoyad = adSoyad,
            Email = email,
            Rol = Roller.Veteriner
        };
        BellekDepo.Kullanicilar.Add(kullanici);

        // 2) Veteriner kaydı, az önceki hesaba bağlanır.
        veteriner.Id = BellekDepo.YeniId(BellekDepo.Veterinerler, v => v.Id);
        veteriner.KullaniciId = kullanici.Id;
        BellekDepo.Veterinerler.Add(veteriner);
        return veteriner;
    }

    public bool Guncelle(Veteriner veteriner, string adSoyad, string email)
    {
        var mevcut = Getir(veteriner.Id);
        if (mevcut == null)
            return false;

        mevcut.HizmetIdleri = veteriner.HizmetIdleri;
        mevcut.UzmanlikAlaniIdleri = veteriner.UzmanlikAlaniIdleri;

        var kullanici = KullaniciGetir(mevcut.KullaniciId);
        if (kullanici != null)
        {
            kullanici.AdSoyad = adSoyad;
            kullanici.Email = email;
        }
        return true;
    }

    public bool RandevusuVarMi(int id)
    {
        return BellekDepo.Randevular.Any(r => r.VeterinerId == id);
    }

    public bool Sil(int id)
    {
        var veteriner = Getir(id);
        if (veteriner == null)
            return false;

        // Veterinere bağlı her şeyi temizle; yoksa sahipsiz kayıtlar kalır.
        // Veritabanına geçince bunu "cascade delete" ile veritabanı kendisi yapacak.
        BellekDepo.MusaitlikSaatleri.RemoveAll(m => m.VeterinerId == id);
        BellekDepo.Kullanicilar.RemoveAll(k => k.Id == veteriner.KullaniciId);
        BellekDepo.Veterinerler.Remove(veteriner);
        return true;
    }
}
