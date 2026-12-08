using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services;

// IKullaniciServisi'nin veritabanıyla çalışan hali.
// GEÇİCİ: Identity'ye geçince kullanıcıları Identity'nin UserManager'ı yönetecek.
public class KullaniciServisi : IKullaniciServisi
{
    private readonly VetKlinikContext _db;

    public KullaniciServisi(VetKlinikContext db)
    {
        _db = db;
    }

    public async Task<List<Kullanici>> TumunuGetir()
    {
        // RolSirasi bizim yazdığımız bir C# metodu; EF Core onu SQL'e çeviremez.
        // Bu yüzden önce listeyi alıp sıralamayı C#'ta yapıyoruz.
        List<Kullanici> kullanicilar = await _db.Kullanicilar.ToListAsync();
        return kullanicilar
            .OrderBy(k => RolSirasi(k.Rol))
            .ThenBy(k => k.AdSoyad, StringComparer.CurrentCulture)
            .ToList();
    }

    public async Task<Kullanici?> Getir(string id)
    {
        return await _db.Kullanicilar.FindAsync(id);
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
