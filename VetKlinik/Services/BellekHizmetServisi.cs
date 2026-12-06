using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services;

// IHizmetServisi'nin BELLEKTEKİ listelerle çalışan hali.
// GEÇİCİ: Veritabanına geçince EF Core ile çalışan karşılığı yazılıp bu sınıf silinecek.
public class BellekHizmetServisi : IHizmetServisi
{
    // Ada göre sıralı: listelerde ve açılır menülerde düzenli görünsün.
    public List<Hizmet> TumunuGetir()
    {
        return BellekDepo.Hizmetler.OrderBy(h => h.Ad).ToList();
    }

    public Hizmet? Getir(int id)
    {
        return BellekDepo.Hizmetler.FirstOrDefault(h => h.Id == id);
    }

    public Hizmet Ekle(Hizmet hizmet)
    {
        // Veritabanında bu işi "otomatik artan" Id sütunu yapacak.
        hizmet.Id = BellekDepo.YeniId(BellekDepo.Hizmetler, h => h.Id);
        BellekDepo.Hizmetler.Add(hizmet);
        return hizmet;
    }

    public bool Guncelle(Hizmet hizmet)
    {
        var mevcut = Getir(hizmet.Id);
        if (mevcut == null)
            return false;

        // Alanları TEK TEK kopyalıyoruz: controller formdan YENİ bir Hizmet
        // nesnesi kurup gönderecek; listedeki nesneyi güncellememiz gerekir.
        // Not: eski randevular etkilenmez; süre ve ücret onlara kopyalanmıştı.
        mevcut.Ad = hizmet.Ad;
        mevcut.SureDakika = hizmet.SureDakika;
        mevcut.Ucret = hizmet.Ucret;
        return true;
    }

    public bool AyniAdVarMi(string ad, int haricId)
    {
        // CurrentCultureIgnoreCase: Türkçe kurallarıyla, büyük/küçük harf farkı gözetmeden
        // karşılaştırır. Böylece "aşı uygulaması" ile "AŞI UYGULAMASI" aynı sayılır.
        return BellekDepo.Hizmetler.Any(h => h.Id != haricId
            && string.Equals(h.Ad, ad.Trim(), StringComparison.CurrentCultureIgnoreCase));
    }

    public bool RandevusuVarMi(int id)
    {
        return BellekDepo.Randevular.Any(r => r.HizmetId == id);
    }

    public bool Sil(int id)
    {
        var hizmet = Getir(id);
        if (hizmet == null)
            return false;

        BellekDepo.Hizmetler.Remove(hizmet);

        // Veterinerlerin "verdiği hizmetler" listesinden de çıkar;
        // yoksa var olmayan bir hizmetin Id'si orada asılı kalır.
        // Veritabanına geçince bu temizliği EF Core aradaki tabloda kendisi yapacak.
        foreach (var vet in BellekDepo.Veterinerler)
            vet.HizmetIdleri.Remove(id);

        return true;
    }
}
