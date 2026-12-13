using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services;

// IVeterinerServisi'nin veritabanıyla çalışan hali.
public class VeterinerServisi : IVeterinerServisi
{
    private readonly VetKlinikContext _db;
    private readonly UserManager<Kullanici> _userManager;   // giriş hesapları için

    public VeterinerServisi(VetKlinikContext db, UserManager<Kullanici> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // Veterinerleri giriş hesapları, hizmetleri ve uzmanlıklarıyla BİRLİKTE getiren sorgu.
    // TumunuGetir ve Getir aynı Include'lara ihtiyaç duyduğu için tek yerde yazıyoruz.
    //
    // Include yazılmasaydı Kullanici null, listeler boş gelirdi; hata da vermezdi.
    // Listeyi gösterirken her veteriner için ayrı ayrı sorgu atmak (N+1) yerine
    // hepsini birkaç sorguda getiriyoruz.
    //
    // MusaitlikSaatleri: listede çalışma saati olmayan hekimi işaretlemek için.
    //
    // AsSplitQuery: listeler (Hizmetler, UzmanlikAlanlari, MusaitlikSaatleri) tek JOIN'le
    // gelseydi satırlar çarpılırdı (3 hizmet x 2 uzmanlık = 6 satır). Split query her
    // liste için ayrı bir sorgu atar, satırlar çarpılmaz.
    //
    // Dönüş tipi IQueryable: henüz veritabanına gidilmedi. Sorgu, çağıran taraf
    // ToListAsync ya da FirstOrDefaultAsync dediğinde çalışır.
    private IQueryable<Veteriner> IliskileriyleBirlikte()
    {
        return _db.Veterinerler
            .Include(v => v.Kullanici)
            .Include(v => v.Hizmetler)
            .Include(v => v.UzmanlikAlanlari)
            .Include(v => v.MusaitlikSaatleri)
            .AsSplitQuery();
    }

    public async Task<List<Veteriner>> TumunuGetir()
    {
        return await IliskileriyleBirlikte().OrderBy(v => v.Id).ToListAsync();
    }

    public async Task<Veteriner?> Getir(int id)
    {
        // Find, Include ile birlikte kullanılamaz; tek kayıt için FirstOrDefaultAsync.
        return await IliskileriyleBirlikte().FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<Veteriner?> KullaniciyaGoreGetir(string kullaniciId)
    {
        // Yalnızca Id'si lazım; hizmetleri ve saatleri boşuna yüklemiyoruz.
        return await _db.Veterinerler.FirstOrDefaultAsync(v => v.KullaniciId == kullaniciId);
    }

    public async Task<List<UzmanlikAlani>> UzmanlikAlanlariniGetir()
    {
        // Türkçe sıralama C#'ta (açıklaması HizmetServisi.TumunuGetir'de).
        List<UzmanlikAlani> alanlar = await _db.UzmanlikAlanlari.ToListAsync();
        return alanlar.OrderBy(u => u.Ad, StringComparer.CurrentCulture).ToList();
    }

    public async Task<Veteriner> Ekle(string adSoyad, string email, string parola, List<int> hizmetIdleri, List<int> uzmanlikAlaniIdleri)
    {
        // Üç ayrı kayıt yapılacak: hesap, hesabın rolü, veteriner. UserManager kendi
        // kaydını hemen yaptığı için hepsini bir transaction'a alıyoruz: ortada bir hata
        // olursa CommitAsync'e gelinmez ve öncekiler de geri alınır.
        await using IDbContextTransaction islem = await _db.Database.BeginTransactionAsync();

        Kullanici kullanici = new Kullanici
        {
            AdSoyad = adSoyad,
            UserName = email,
            Email = email
        };
        BasariliOlmali(await _userManager.CreateAsync(kullanici, parola));
        BasariliOlmali(await _userManager.AddToRoleAsync(kullanici, Roller.Veteriner));

        // Seçilen Id'lerin karşılığı olan hizmetler ve uzmanlıklar. Contains, SQL'de IN (...) olur.
        Veteriner veteriner = new Veteriner
        {
            KullaniciId = kullanici.Id,
            Hizmetler = await _db.Hizmetler.Where(h => hizmetIdleri.Contains(h.Id)).ToListAsync(),
            UzmanlikAlanlari = await _db.UzmanlikAlanlari.Where(u => uzmanlikAlaniIdleri.Contains(u.Id)).ToListAsync()
        };

        // Veterinerle birlikte ara tablolara da (hizmetler, uzmanlıklar) satırlar yazılır.
        _db.Veterinerler.Add(veteriner);
        await _db.SaveChangesAsync();
        await islem.CommitAsync();
        return veteriner;
    }

    public async Task<bool> Guncelle(int id, string adSoyad, string email, List<int> hizmetIdleri, List<int> uzmanlikAlaniIdleri)
    {
        Veteriner? veteriner = await Getir(id);
        if (veteriner == null)
        {
            return false;
        }

        // Listeyi boşaltıp yeni seçimleri ekliyoruz. Context eski ve yeni hali
        // karşılaştırıp ara tablodan çıkanları siler, eklenenleri yazar.
        veteriner.Hizmetler.Clear();
        veteriner.Hizmetler.AddRange(await _db.Hizmetler.Where(h => hizmetIdleri.Contains(h.Id)).ToListAsync());

        veteriner.UzmanlikAlanlari.Clear();
        veteriner.UzmanlikAlanlari.AddRange(await _db.UzmanlikAlanlari.Where(u => uzmanlikAlaniIdleri.Contains(u.Id)).ToListAsync());

        // Hesabı doğrudan değil UserManager ile güncelliyoruz: e-postanın aramada kullanılan
        // büyük harfli kopyasını da (NormalizedEmail) o yeniliyor. Yalnızca Email'i
        // değiştirseydik hekim yeni e-postasıyla giriş yapamazdı.
        // Aynı context'i kullandığı için yukarıdaki liste değişikliklerini de birlikte kaydeder.
        Kullanici kullanici = veteriner.Kullanici!;
        kullanici.AdSoyad = adSoyad;
        kullanici.Email = email;
        kullanici.UserName = email;
        BasariliOlmali(await _userManager.UpdateAsync(kullanici));
        return true;
    }

    public async Task<bool> EmailKullanimdaMi(string email, int haricVeterinerId)
    {
        // FindByEmailAsync büyük/küçük harfe bakmaz: Ali@ornek.com ile ali@ornek.com aynı adres.
        Kullanici? kullanici = await _userManager.FindByEmailAsync(email.Trim());
        if (kullanici == null)
        {
            return false;
        }

        // Bulunan hesap düzenlenen veterinerin kendisiyse sorun yok.
        bool kendisi = await _db.Veterinerler
            .AnyAsync(v => v.Id == haricVeterinerId && v.KullaniciId == kullanici.Id);
        return !kendisi;
    }

    public async Task<bool> RandevusuVarMi(int id)
    {
        return await _db.Randevular.AnyAsync(r => r.VeterinerId == id);
    }

    public async Task<bool> Sil(int id)
    {
        Veteriner? veteriner = await _db.Veterinerler
            .Include(v => v.Kullanici)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (veteriner == null)
        {
            return false;
        }

        // Müsaitlik saatleri ve ara tablodaki hizmet/uzmanlık satırları cascade ile
        // veritabanında kendiliğinden silinir. Giriş hesabını biz siliyoruz.
        _db.Veterinerler.Remove(veteriner);
        if (veteriner.Kullanici != null)
        {
            _db.Users.Remove(veteriner.Kullanici);
        }
        await _db.SaveChangesAsync();
        return true;
    }

    // E-posta ve parola kuralları formda zaten kontrol edildi; burada hata beklemiyoruz.
    // Yine de olursa yarım kayıt bırakmadan durmak için hata fırlatıyoruz.
    private static void BasariliOlmali(IdentityResult sonuc)
    {
        if (!sonuc.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", sonuc.Errors.Select(e => e.Description)));
        }
    }

    // ---------------- MÜSAİTLİK SAATLERİ ----------------

    public async Task<List<MusaitlikSaati>> MusaitlikSaatleriniGetir(int veterinerId)
    {
        return await _db.MusaitlikSaatleri
            .Where(m => m.VeterinerId == veterinerId)
            .OrderBy(m => ((int)m.Gun + 6) % 7)   // Pazar 0 olduğu için kaydırıyoruz: Pazartesi 0, Pazar 6
            .ThenBy(m => m.Baslangic)             // aynı gündeki aralıklar kendi içinde saate göre
            .ToListAsync();
    }

    public async Task<MusaitlikSaati> MusaitlikEkle(MusaitlikSaati saat)
    {
        _db.MusaitlikSaatleri.Add(saat);
        await _db.SaveChangesAsync();
        return saat;
    }

    public async Task<bool> MusaitlikSil(int veterinerId, int saatId)
    {
        // Yalnızca Id'ye bakmıyoruz, veterinere ait olup olmadığını da kontrol ediyoruz.
        // Böylece adres elle değiştirilip başka bir veterinerin saati silinemez.
        MusaitlikSaati? saat = await _db.MusaitlikSaatleri
            .FirstOrDefaultAsync(m => m.Id == saatId && m.VeterinerId == veterinerId);
        if (saat == null)
        {
            return false;
        }

        _db.MusaitlikSaatleri.Remove(saat);
        await _db.SaveChangesAsync();
        return true;
    }
}
