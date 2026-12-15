using System.Globalization;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Models;

namespace VetKlinik.Services;

// IRandevuServisi'nin veritabanıyla (EF Core) çalışan hali.
public class RandevuServisi : IRandevuServisi
{
    private readonly VetKlinikContext _db;

    public RandevuServisi(VetKlinikContext db)
    {
        _db = db;
    }

    public async Task<List<Randevu>> UyeninRandevulari(string sahipId)
    {
        // Randevuda sahip bilgisi yok; hayvan üzerinden filtreliyoruz (JOIN).
        // ThenInclude: Include ile gelen veterinerin de Kullanici'sını (adını) getir.
        // Tarih sıralaması veritabanında yapılabiliyor; tarihleri SQLite doğru sıralar.
        return await IliskileriyleBirlikte()
            .Where(r => r.EvcilHayvan!.SahipId == sahipId)
            .OrderByDescending(r => r.Baslangic)
            .ToListAsync();
    }

    public async Task<Randevu?> Getir(int id, string sahipId)
    {
        return await IliskileriyleBirlikte()
            .Include(r => r.MuayeneNotu)
            .FirstOrDefaultAsync(r => r.Id == id && r.EvcilHayvan!.SahipId == sahipId);
    }

    public async Task<List<Veteriner>> VeterinerSecenekleri()
    {
        // Saati olmayan hekimden randevu alınamaz; üyeye hiç gösterilmez.
        // Any() SQL'de EXISTS olur, süzme veritabanında yapılır.
        // Admin'in veteriner listesi bu metodu değil VeterinerServisi'ni kullanır,
        // orada saatsiz hekimler de görünür.
        List<Veteriner> veterinerler = await _db.Veterinerler
            .Where(v => v.MusaitlikSaatleri.Any())
            .Include(v => v.Kullanici)
            .Include(v => v.MusaitlikSaatleri)
            .AsSplitQuery()
            .ToListAsync();
        return veterinerler
            .OrderBy(v => v.Kullanici?.AdSoyad, StringComparer.CurrentCulture)
            .ToList();
    }

    public async Task<RandevuSonucu> Olustur(string sahipId, int evcilHayvanId, int hizmetId, int veterinerId, DateTime baslangic)
    {
        // Eklemede hariç tutulacak randevu yok: 0.
        string? hata = await KurallariKontrolEt(sahipId, evcilHayvanId, hizmetId, veterinerId, baslangic, 0);
        if (hata != null)
        {
            return RandevuSonucu.Basarisiz(hata);
        }

        // FindAsync önce context'in o istekte zaten yüklediği nesnelere bakar. Hizmet
        // kural kontrolünde yüklendiği için burada veritabanına ikinci kez gidilmez.
        Hizmet hizmet = (await _db.Hizmetler.FindAsync(hizmetId))!;

        Randevu randevu = new Randevu
        {
            EvcilHayvanId = evcilHayvanId,
            HizmetId = hizmetId,
            VeterinerId = veterinerId,
            Baslangic = baslangic,
            // Süre ve ücret o anki hizmetten KOPYALANIR (Randevu.cs'teki açıklama).
            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret,
            Durum = RandevuDurumu.Bekliyor
        };
        _db.Randevular.Add(randevu);
        await _db.SaveChangesAsync();
        return RandevuSonucu.Basari(randevu);
    }

    public async Task<RandevuSonucu> Guncelle(int id, string sahipId, int evcilHayvanId, int hizmetId, int veterinerId, DateTime baslangic)
    {
        Randevu? randevu = await _db.Randevular
            .FirstOrDefaultAsync(r => r.Id == id && r.EvcilHayvan!.SahipId == sahipId);
        if (randevu == null)
        {
            return RandevuSonucu.Basarisiz("Randevu bulunamadı.");
        }
        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            return RandevuSonucu.Basarisiz("Yalnızca onay bekleyen randevular değiştirilebilir.");
        }

        // Çakışma hesabında randevunun kendisi sayılmasın; yoksa saatini değiştirmeden
        // kaydetmek bile "kendisiyle çakışıyor" hatası verirdi.
        string? hata = await KurallariKontrolEt(sahipId, evcilHayvanId, hizmetId, veterinerId, baslangic, id);
        if (hata != null)
        {
            return RandevuSonucu.Basarisiz(hata);
        }

        Hizmet hizmet = (await _db.Hizmetler.FindAsync(hizmetId))!;
        randevu.EvcilHayvanId = evcilHayvanId;
        randevu.HizmetId = hizmetId;
        randevu.VeterinerId = veterinerId;
        randevu.Baslangic = baslangic;
        randevu.SureDakika = hizmet.SureDakika;
        randevu.Ucret = hizmet.Ucret;
        await _db.SaveChangesAsync();
        return RandevuSonucu.Basari(randevu);
    }

    public async Task<string?> IptalEt(int id, string sahipId)
    {
        Randevu? randevu = await _db.Randevular
            .FirstOrDefaultAsync(r => r.Id == id && r.EvcilHayvan!.SahipId == sahipId);
        if (randevu == null)
        {
            return "Randevu bulunamadı.";
        }
        if (randevu.Durum != RandevuDurumu.Bekliyor && randevu.Durum != RandevuDurumu.Onaylandi)
        {
            return "Bu randevu iptal edilemez; yalnızca bekleyen ya da onaylanmış randevular iptal edilebilir.";
        }
        if (randevu.Baslangic <= DateTime.Now)
        {
            return "Saati geçmiş bir randevu iptal edilemez.";
        }

        // Kaydı silmiyoruz, durumunu değiştiriyoruz. Randevu geçmişte kalır ve saat
        // yeniden alınabilir hale gelir (çakışma hesabı iptal edilenleri saymaz).
        randevu.Durum = RandevuDurumu.IptalEdildi;
        await _db.SaveChangesAsync();
        return null;
    }

    // ---------------- VETERİNER VE ADMİN ----------------

    public async Task<List<Randevu>> YonetimRandevulari(int? veterinerId)
    {
        return await YonetimSorgusu(veterinerId)
            .OrderBy(r => r.Baslangic)
            .ToListAsync();
    }

    public async Task<Randevu?> YonetimIcinGetir(int id, int? veterinerId)
    {
        return await YonetimSorgusu(veterinerId)
            .Include(r => r.MuayeneNotu)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<string?> Onayla(int id, int? veterinerId)
    {
        Randevu? randevu = await YonetimSorgusu(veterinerId).FirstOrDefaultAsync(r => r.Id == id);
        if (randevu == null)
        {
            return "Randevu bulunamadı.";
        }
        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            return "Yalnızca onay bekleyen randevular onaylanabilir.";
        }
        if (randevu.Baslangic <= DateTime.Now)
        {
            return "Saati geçmiş bir randevu onaylanamaz; reddedebilirsiniz.";
        }

        // Çakışmaya yeniden bakmıyoruz: bekleyen randevu da saati meşgul ettiği için
        // aynı saate başka bir randevu zaten alınamamıştır.
        randevu.Durum = RandevuDurumu.Onaylandi;
        await _db.SaveChangesAsync();
        return null;
    }

    public async Task<string?> Reddet(int id, int? veterinerId)
    {
        Randevu? randevu = await YonetimSorgusu(veterinerId).FirstOrDefaultAsync(r => r.Id == id);
        if (randevu == null)
        {
            return "Randevu bulunamadı.";
        }
        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            return "Yalnızca onay bekleyen randevular reddedilebilir.";
        }

        // Reddedilen randevunun saati boşalır; başka bir randevu alınabilir.
        randevu.Durum = RandevuDurumu.Reddedildi;
        await _db.SaveChangesAsync();
        return null;
    }

    public async Task<string?> Tamamla(int id, int veterinerId)
    {
        Randevu? randevu = await YonetimSorgusu(veterinerId).FirstOrDefaultAsync(r => r.Id == id);
        if (randevu == null)
        {
            return "Randevu bulunamadı.";
        }
        if (randevu.Durum != RandevuDurumu.Onaylandi)
        {
            return "Yalnızca onaylanmış randevular tamamlanabilir.";
        }
        if (randevu.Baslangic > DateTime.Now)
        {
            return "Saati gelmemiş bir randevu tamamlanamaz.";
        }

        randevu.Durum = RandevuDurumu.Tamamlandi;
        await _db.SaveChangesAsync();
        return null;
    }

    public async Task<string?> MuayeneNotuKaydet(int id, int veterinerId, string teshis, string? tedavi)
    {
        Randevu? randevu = await YonetimIcinGetir(id, veterinerId);
        if (randevu == null)
        {
            return "Randevu bulunamadı.";
        }
        if (randevu.Durum != RandevuDurumu.Tamamlandi)
        {
            return "Muayene notu yalnızca tamamlanmış randevulara girilebilir.";
        }

        // Bir randevunun en fazla bir notu olur: yoksa oluştur, varsa üzerine yaz.
        if (randevu.MuayeneNotu == null)
        {
            randevu.MuayeneNotu = new MuayeneNotu();
        }
        randevu.MuayeneNotu.Teshis = teshis;
        randevu.MuayeneNotu.Tedavi = tedavi;
        await _db.SaveChangesAsync();
        return null;
    }

    // Veteriner ve admin metotlarının ortak başlangıcı. Yetki süzmesi burada, tek yerde:
    // hekim başka bir hekimin randevusuna hiçbir metotla ulaşamaz.
    private IQueryable<Randevu> YonetimSorgusu(int? veterinerId)
    {
        IQueryable<Randevu> sorgu = IliskileriyleBirlikte()
            .Include(r => r.EvcilHayvan)
                .ThenInclude(h => h!.Sahip);
        if (veterinerId != null)
        {
            sorgu = sorgu.Where(r => r.VeterinerId == veterinerId);
        }
        return sorgu;
    }

    // ---------------- BOŞ SAATLER VE RAPOR ----------------

    public async Task<List<UygunHekimDto>> UygunSaatler(int hizmetId, DateOnly tarih)
    {
        List<UygunHekimDto> sonuc = new List<UygunHekimDto>();

        Hizmet? hizmet = await _db.Hizmetler.FindAsync(hizmetId);
        if (hizmet == null)
        {
            return sonuc;
        }

        // Bu hizmeti veren VE o gün çalışan hekimler.
        // Include içindeki Where: hekimin yalnızca o günkü aralıkları gelsin.
        DayOfWeek gun = tarih.DayOfWeek;
        List<Veteriner> hekimler = await _db.Veterinerler
            .Where(v => v.Hizmetler.Any(h => h.Id == hizmetId))
            .Where(v => v.MusaitlikSaatleri.Any(s => s.Gun == gun))
            .Include(v => v.Kullanici)
            .Include(v => v.MusaitlikSaatleri.Where(s => s.Gun == gun))
            .ToListAsync();

        List<Randevu> oGunku = await SaatiDolduranlar(tarih.ToDateTime(TimeOnly.MinValue)).ToListAsync();

        foreach (Veteriner hekim in hekimler)
        {
            List<string> bosSaatler = new List<string>();
            foreach (MusaitlikSaati aralik in hekim.MusaitlikSaatleri.OrderBy(s => s.Baslangic))
            {
                // Aralığın başından itibaren yarım saatte bir deniyoruz. Hizmet aralığın
                // sonuna sığdığı sürece devam: 17:00'de biten bir aralıkta 90 dakikalık
                // hizmet en geç 15:30'da başlayabilir.
                DateTime baslangic = tarih.ToDateTime(aralik.Baslangic);
                DateTime aralikSonu = tarih.ToDateTime(aralik.Bitis);
                while (baslangic.AddMinutes(hizmet.SureDakika) <= aralikSonu)
                {
                    DateTime bitis = baslangic.AddMinutes(hizmet.SureDakika);
                    bool dolu = oGunku.Any(r => r.VeterinerId == hekim.Id && Cakisiyor(r, baslangic, bitis));
                    if (!dolu && baslangic > DateTime.Now)
                    {
                        bosSaatler.Add(baslangic.ToString("HH:mm"));
                    }
                    baslangic = baslangic.AddMinutes(30);
                }
            }

            if (bosSaatler.Count > 0)
            {
                sonuc.Add(new UygunHekimDto
                {
                    VeterinerId = hekim.Id,
                    AdSoyad = hekim.Kullanici?.AdSoyad ?? "",
                    BosSaatler = bosSaatler
                });
            }
        }
        return sonuc.OrderBy(u => u.AdSoyad, StringComparer.CurrentCulture).ToList();
    }

    public async Task<List<HizmetRaporuDto>> HizmetRaporu(DateOnly? baslangic, DateOnly? bitis)
    {
        // Sorguyu parça parça kuruyoruz; tarih verilmemişse o koşul hiç eklenmez.
        // Veritabanına ancak en sondaki ToListAsync'te gidilir.
        IQueryable<Randevu> sorgu = _db.Randevular
            .Where(r => r.Durum != RandevuDurumu.Reddedildi && r.Durum != RandevuDurumu.IptalEdildi);
        if (baslangic != null)
        {
            DateTime ilkGun = baslangic.Value.ToDateTime(TimeOnly.MinValue);
            sorgu = sorgu.Where(r => r.Baslangic.Date >= ilkGun);
        }
        if (bitis != null)
        {
            DateTime sonGun = bitis.Value.ToDateTime(TimeOnly.MinValue);
            sorgu = sorgu.Where(r => r.Baslangic.Date <= sonGun);
        }

        // GroupBy: randevuları hizmete göre gruplar; her grup raporda bir satır olur.
        // Count ve Sum veritabanında hesaplanır (SQL'de GROUP BY, COUNT, SUM).
        return await sorgu
            .GroupBy(r => r.Hizmet!.Ad)
            .Select(g => new HizmetRaporuDto
            {
                Hizmet = g.Key,
                RandevuSayisi = g.Count(),
                TamamlananSayisi = g.Count(r => r.Durum == RandevuDurumu.Tamamlandi),
                Ciro = g.Sum(r => r.Durum == RandevuDurumu.Tamamlandi ? r.Ucret : 0)
            })
            .OrderByDescending(s => s.RandevuSayisi)
            .ToListAsync();
    }

    // ---------------- KURALLAR ----------------

    // Randevu alınabilir mi? Alınabiliyorsa null, alınamıyorsa nedeni.
    // Kurallar sırayla kontrol edilir; ilk tutmayan kuralın mesajı döner.
    private async Task<string?> KurallariKontrolEt(string sahipId, int evcilHayvanId, int hizmetId,
        int veterinerId, DateTime baslangic, int haricRandevuId)
    {
        // 1) Seçilen kayıtlar var mı? Form açılır listelerden geliyor ama istek
        //    tarayıcı dışından da gönderilebilir; seçimlere güvenmiyoruz.
        EvcilHayvan? hayvan = await _db.EvcilHayvanlar
            .FirstOrDefaultAsync(h => h.Id == evcilHayvanId && h.SahipId == sahipId);
        if (hayvan == null)
        {
            return "Seçilen evcil hayvan bulunamadı.";
        }

        Hizmet? hizmet = await _db.Hizmetler.FindAsync(hizmetId);
        if (hizmet == null)
        {
            return "Seçilen hizmet bulunamadı.";
        }

        Veteriner? veteriner = await _db.Veterinerler
            .Include(v => v.Kullanici)
            .Include(v => v.Hizmetler)
            .Include(v => v.MusaitlikSaatleri)
            .AsSplitQuery()
            .FirstOrDefaultAsync(v => v.Id == veterinerId);
        if (veteriner == null)
        {
            return "Seçilen veteriner bulunamadı.";
        }
        string hekimAdi = veteriner.Kullanici?.AdSoyad ?? "Veteriner";

        // 2) Hekim bu hizmeti veriyor mu?
        if (!veteriner.Hizmetler.Any(h => h.Id == hizmetId))
        {
            return $"{hekimAdi} \"{hizmet.Ad}\" hizmetini vermiyor.";
        }

        // 3) Geçmişe randevu alınamaz.
        if (baslangic <= DateTime.Now)
        {
            return "Geçmiş bir tarih ya da saate randevu alınamaz.";
        }

        // Randevunun bitişi hizmetin süresine göre hesaplanır. Çakışma ve müsaitlik
        // kontrolleri bu bitiş saatiyle yapılıyor; yalnızca başlangıç saatlerine
        // bakmak yetmez.
        DateTime bitis = baslangic.AddMinutes(hizmet.SureDakika);
        string aralikMetni = $"{baslangic:HH:mm} - {bitis:HH:mm}";

        // 4) Hekimin müsaitliği: randevunun TAMAMI, hekimin o günkü çalışma
        //    aralıklarından birinin içine sığmalı. 11:45'te başlayan 30 dakikalık bir
        //    randevu, 09:00-12:00 aralığına sığmaz.
        DayOfWeek gun = baslangic.DayOfWeek;
        string gunAdi = CultureInfo.CurrentCulture.DateTimeFormat.GetDayName(gun);
        List<MusaitlikSaati> oGunkuAraliklar = veteriner.MusaitlikSaatleri
            .Where(s => s.Gun == gun)
            .OrderBy(s => s.Baslangic)
            .ToList();
        if (oGunkuAraliklar.Count == 0)
        {
            return $"{hekimAdi} {gunAdi} günleri çalışmıyor.";
        }

        TimeOnly basSaati = TimeOnly.FromDateTime(baslangic);
        TimeOnly bitisSaati = TimeOnly.FromDateTime(bitis);
        // bitis.Date != baslangic.Date: randevu gece yarısını geçiyor (TimeOnly'de 23:50 + 30 dk = 00:20 olurdu).
        bool sigiyor = bitis.Date == baslangic.Date &&
            oGunkuAraliklar.Any(s => s.Baslangic <= basSaati && bitisSaati <= s.Bitis);
        if (!sigiyor)
        {
            string araliklar = string.Join(", ", oGunkuAraliklar.Select(s => $"{s.Baslangic:HH:mm} - {s.Bitis:HH:mm}"));
            return $"{hekimAdi} {gunAdi} günü {araliklar} arasında çalışıyor. " +
                   $"\"{hizmet.Ad}\" {hizmet.SureDakika} dakika sürdüğü için {aralikMetni} bu aralıklara sığmıyor.";
        }

        // 5) Çakışma. O günün, saati MEŞGUL eden (bekleyen ya da onaylanmış) randevuları:
        //    aynı hekiminkiler ve aynı hayvanınkiler. Reddedilen ve iptal edilen
        //    randevuların saati boş sayılır.
        //
        //    Bitis bir hesaplanan özellik; tabloda sütunu yok, bu yüzden SQL'de
        //    kullanılamaz. Önce o günün randevularını veritabanından alıp çakışmaya
        //    C#'ta bakıyoruz. Bir günün randevuları az olduğu için bu bir yük değil.
        List<Randevu> oGunku = await SaatiDolduranlar(baslangic)
            .Where(r => r.Id != haricRandevuId
                && (r.VeterinerId == veterinerId || r.EvcilHayvanId == evcilHayvanId))
            .ToListAsync();

        Randevu? hekimCakisan = oGunku.FirstOrDefault(r =>
            r.VeterinerId == veterinerId && Cakisiyor(r, baslangic, bitis));
        if (hekimCakisan != null)
        {
            // Mesajda yalnızca saat var; o randevunun kime ait olduğunu söylemiyoruz.
            // Başka bir üyenin hayvanının adı bu üyeye gösterilmemeli.
            return $"{hekimAdi} {hekimCakisan.Baslangic:HH:mm} - {hekimCakisan.Bitis:HH:mm} arasında dolu. " +
                   $"{aralikMetni} bu randevuyla çakışıyor; başka bir saat seçin.";
        }

        Randevu? hayvanCakisan = oGunku.FirstOrDefault(r =>
            r.EvcilHayvanId == evcilHayvanId && Cakisiyor(r, baslangic, bitis));
        if (hayvanCakisan != null)
        {
            return $"{hayvan.Ad} için {hayvanCakisan.Baslangic:HH:mm} - {hayvanCakisan.Bitis:HH:mm} arasında " +
                   "zaten bir randevu var; bir hayvan aynı anda iki randevuda olamaz.";
        }

        return null;
    }

    // O günün, saati dolduran (bekleyen ya da onaylanmış) randevuları. Randevu alırken de
    // boş saatleri listelerken de kullanılıyor; "dolu"nun anlamı ikisinde aynı olmalı.
    private IQueryable<Randevu> SaatiDolduranlar(DateTime gun)
    {
        DateTime gunBasi = gun.Date;
        return _db.Randevular
            .Where(r => r.Baslangic.Date == gunBasi
                && (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi));
    }

    // İki aralık, biri diğeri bitmeden başlıyorsa çakışır (müsaitlikteki kuralın aynısı).
    // Uç uca randevular (10:00-10:30 ve 10:30-11:00) çakışmaz.
    private static bool Cakisiyor(Randevu r, DateTime baslangic, DateTime bitis)
    {
        return baslangic < r.Bitis && r.Baslangic < bitis;
    }

    // Listeleme ve detayda ortak Include'lar.
    private IQueryable<Randevu> IliskileriyleBirlikte()
    {
        return _db.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
                .ThenInclude(v => v!.Kullanici);
    }
}
