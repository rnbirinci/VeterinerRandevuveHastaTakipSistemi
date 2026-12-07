using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services;

// IKullaniciServisi'nin BELLEKTEKİ listelerle çalışan hali.
// GEÇİCİ: Identity'ye geçince kullanıcıları Identity'nin UserManager'ı yönetecek.
public class BellekKullaniciServisi : IKullaniciServisi
{
    public List<Kullanici> TumunuGetir()
    {
        return BellekDepo.Kullanicilar
            .OrderBy(k => RolSirasi(k.Rol))
            .ThenBy(k => k.AdSoyad)
            .ToList();
    }

    public Kullanici? Getir(string id)
    {
        return BellekDepo.Kullanicilar.FirstOrDefault(k => k.Id == id);
    }

    // Listede önce admin, sonra veterinerler, en son üyeler görünsün diye.
    private static int RolSirasi(string rol)
    {
        if (rol == Roller.Admin)
        {
            return 0;
        }
        if (rol == Roller.Veteriner)
        {
            return 1;
        }
        return 2;
    }
}
