using VetKlinik.Models;

namespace VetKlinik.Data;

/// <summary>
/// ⚠️ GEÇİCİ VERİ KAYNAĞI — bellekte duran listeler (hocanın KitapDeposu'nun karşılığı).
///
/// Veritabanı sonra (Hafta 8, EF Core) gelecek. O zamana kadar
/// veriyi burada tutuyoruz. Sınırı: uygulama yeniden başlayınca eklenen her şey
/// kaybolur ve aşağıdaki örnek verilere döner (Hafta 7 sonu: "veri nerede duruyor?").
///
/// Controller'lar bu sınıfa DOĞRUDAN erişmeyecek; servisler üzerinden erişecek
/// (Hafta 2, Dependency Injection). Hafta 8'de bu dosya silinip yerine DbContext
/// gelince controller'lar hiç değişmeyecek.
/// </summary>
public static class BellekDepo
{
    public static readonly List<Kullanici> Kullanicilar = [];
    public static readonly List<UzmanlikAlani> UzmanlikAlanlari = [];
    public static readonly List<Hizmet> Hizmetler = [];
    public static readonly List<Veteriner> Veterinerler = [];
    public static readonly List<MusaitlikSaati> MusaitlikSaatleri = [];
    public static readonly List<KlinikCalismaSaati> KlinikCalismaSaatleri = [];
    public static readonly List<EvcilHayvan> EvcilHayvanlar = [];
    public static readonly List<AsiKaydi> AsiKayitlari = [];
    public static readonly List<Randevu> Randevular = [];
    public static readonly List<MuayeneNotu> MuayeneNotlari = [];

    /// <summary>
    /// Bir listedeki en büyük Id'nin bir fazlası. Veritabanında bu işi
    /// "otomatik artan" (IDENTITY / AUTOINCREMENT) sütun yapacak.
    /// </summary>
    public static int YeniId<T>(List<T> liste, Func<T, int> idSec) =>
        liste.Count == 0 ? 1 : liste.Max(idSec) + 1;

    /// <summary>
    /// Statik yapıcı (static constructor): sınıf İLK KEZ kullanıldığında,
    /// yalnızca BİR KEZ çalışır. Örnek verileri burada yüklüyoruz.
    /// Hafta 8'de bu verilerin karşılığı "seed data" olacak.
    /// </summary>
    static BellekDepo()
    {
        // ---------------- Kullanıcılar ----------------
        // Id'ler şimdilik okunabilir metinler; Identity'ye geçince GUID olacak.
        Kullanicilar.AddRange(
        [
            new() { Id = "admin",      AdSoyad = "Klinik Yöneticisi", Email = "G231210552@sakarya.edu.tr", Rol = Roller.Admin },
            new() { Id = "vet-ayse",   AdSoyad = "Ayşe Kaya",         Email = "ayse.kaya@vetklinik.com",   Rol = Roller.Veteriner },
            new() { Id = "vet-mehmet", AdSoyad = "Mehmet Demir",      Email = "mehmet.demir@vetklinik.com",Rol = Roller.Veteriner },
            new() { Id = "vet-zeynep", AdSoyad = "Zeynep Arslan",     Email = "zeynep.arslan@vetklinik.com", Rol = Roller.Veteriner },
            new() { Id = "uye-ali",    AdSoyad = "Ali Yılmaz",        Email = "ali@ornek.com",  Telefon = "0555 111 22 33", Rol = Roller.Uye },
            new() { Id = "uye-elif",   AdSoyad = "Elif Şahin",        Email = "elif@ornek.com", Telefon = "0555 444 55 66", Rol = Roller.Uye },
        ]);

        // ---------------- Uzmanlık alanları ----------------
        UzmanlikAlanlari.AddRange(
        [
            new() { Id = 1, Ad = "Küçük hayvan" },
            new() { Id = 2, Ad = "Egzotik hayvan" },
            new() { Id = 3, Ad = "Cerrahi" },
            new() { Id = 4, Ad = "Dermatoloji" },
        ]);

        // ---------------- Hizmetler ----------------
        Hizmetler.AddRange(
        [
            new() { Id = 1, Ad = "Genel muayene",   SureDakika = 30, Ucret = 500 },
            new() { Id = 2, Ad = "Aşı uygulaması",  SureDakika = 15, Ucret = 350 },
            new() { Id = 3, Ad = "Kısırlaştırma",   SureDakika = 90, Ucret = 3000, Aciklama = "Operasyon öncesi 8 saat açlık gerekir." },
            new() { Id = 4, Ad = "Diş temizliği",   SureDakika = 60, Ucret = 1500 },
            new() { Id = 5, Ad = "Tıraş ve bakım",  SureDakika = 45, Ucret = 800 },
            new() { Id = 6, Ad = "Deri muayenesi",  SureDakika = 30, Ucret = 650 },
        ]);

        // ---------------- Veterinerler ----------------
        Veterinerler.AddRange(
        [
            new() { Id = 1, KullaniciId = "vet-ayse",   HizmetIdleri = [1, 2, 6],    UzmanlikAlaniIdleri = [1, 4] },
            new() { Id = 2, KullaniciId = "vet-mehmet", HizmetIdleri = [1, 2, 3, 4], UzmanlikAlaniIdleri = [1, 3], Unvan = "Doç. Dr." },
            new() { Id = 3, KullaniciId = "vet-zeynep", HizmetIdleri = [1, 2, 5],    UzmanlikAlaniIdleri = [2] },
        ]);

        // ---------------- Klinik çalışma saatleri ----------------
        // Hafta içi 09–18, Cumartesi 10–14, Pazar kapalı.
        foreach (var gun in Enum.GetValues<DayOfWeek>())
        {
            KlinikCalismaSaatleri.Add(new()
            {
                Id = KlinikCalismaSaatleri.Count + 1,
                Gun = gun,
                Acilis = gun == DayOfWeek.Saturday ? new TimeOnly(10, 0) : new TimeOnly(9, 0),
                Kapanis = gun == DayOfWeek.Saturday ? new TimeOnly(14, 0) : new TimeOnly(18, 0),
                KapaliMi = gun == DayOfWeek.Sunday
            });
        }

        // ---------------- Veteriner müsaitlikleri ----------------
        void Musaitlik(int vetId, DayOfWeek gun, int basSaat, int bitSaat) =>
            MusaitlikSaatleri.Add(new()
            {
                Id = MusaitlikSaatleri.Count + 1,
                VeterinerId = vetId,
                Gun = gun,
                Baslangic = new TimeOnly(basSaat, 0),
                Bitis = new TimeOnly(bitSaat, 0)
            });

        // Dr. Ayşe: Pazartesi-Çarşamba-Cuma
        foreach (var g in new[] { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday })
            Musaitlik(1, g, 9, 17);
        // Dr. Mehmet: Salı-Perşembe tam gün, Cumartesi
        Musaitlik(2, DayOfWeek.Tuesday, 9, 18);
        Musaitlik(2, DayOfWeek.Thursday, 9, 18);
        Musaitlik(2, DayOfWeek.Saturday, 10, 14);
        // Dr. Zeynep: hafta içi her gün öğleden sonra
        foreach (var g in new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday })
            Musaitlik(3, g, 13, 18);

        // ---------------- Evcil hayvanlar ----------------
        EvcilHayvanlar.AddRange(
        [
            new() { Id = 1, SahipId = "uye-ali",  Ad = "Pamuk",   Tur = HayvanTuru.Kedi,  Irk = "Van kedisi",    DogumTarihi = new DateOnly(2021, 4, 12), Kilo = 4.2m },
            new() { Id = 2, SahipId = "uye-ali",  Ad = "Karabaş", Tur = HayvanTuru.Kopek, Irk = "Kangal",        DogumTarihi = new DateOnly(2019, 8, 1),  Kilo = 38.5m },
            new() { Id = 3, SahipId = "uye-elif", Ad = "Limon",   Tur = HayvanTuru.Kus,   Irk = "Muhabbet kuşu", DogumTarihi = new DateOnly(2023, 2, 20), Kilo = 0.04m },
        ]);

        // ---------------- Aşı kayıtları ----------------
        // Tarihler BUGÜNE GÖRE hesaplanıyor: uygulama hangi gün açılırsa açılsın
        // "yaklaşan aşı" ve "gecikmiş aşı" örnekleri hep anlamlı kalsın.
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        AsiKayitlari.AddRange(
        [
            new() { Id = 1, EvcilHayvanId = 1, AsiAdi = "Karma aşı (FVRCP)", YapildigiTarih = bugun.AddDays(-350), SonrakiDozTarihi = bugun.AddDays(15) },
            new() { Id = 2, EvcilHayvanId = 1, AsiAdi = "Kuduz",             YapildigiTarih = bugun.AddDays(-200), SonrakiDozTarihi = bugun.AddDays(165) },
            new() { Id = 3, EvcilHayvanId = 2, AsiAdi = "Kuduz",             YapildigiTarih = bugun.AddDays(-30),  SonrakiDozTarihi = bugun.AddDays(335) },
            new() { Id = 4, EvcilHayvanId = 2, AsiAdi = "Karma aşı (DHPPi)", YapildigiTarih = bugun.AddDays(-400), SonrakiDozTarihi = bugun.AddDays(-35), Notlar = "Gecikmiş doz!" },
            new() { Id = 5, EvcilHayvanId = 3, AsiAdi = "Polyomavirüs",      YapildigiTarih = bugun.AddDays(-60),  SonrakiDozTarihi = null, Notlar = "Tek doz." },
        ]);

        // ---------------- Randevular ----------------
        // Süre ve ücret, gerçek uygulamadaki gibi hizmetten KOPYALANIYOR.
        void RandevuEkle(int hayvanId, int vetId, int hizmetId, DateTime baslangic, RandevuDurumu durum)
        {
            var hizmet = Hizmetler.First(h => h.Id == hizmetId);
            Randevular.Add(new()
            {
                Id = Randevular.Count + 1,
                EvcilHayvanId = hayvanId,
                VeterinerId = vetId,
                HizmetId = hizmetId,
                Baslangic = baslangic,
                SureDakika = hizmet.SureDakika,
                Ucret = hizmet.Ucret,
                Durum = durum,
                OlusturulmaTarihi = baslangic.AddDays(-3)
            });
        }

        RandevuEkle(1, 1, 2, SonrakiGun(DayOfWeek.Monday, 9, 30).AddDays(-7), RandevuDurumu.Tamamlandi); // geçen hafta
        RandevuEkle(1, 1, 1, SonrakiGun(DayOfWeek.Monday, 10, 0),  RandevuDurumu.Onaylandi);
        RandevuEkle(2, 2, 4, SonrakiGun(DayOfWeek.Tuesday, 14, 0), RandevuDurumu.Bekliyor);
        RandevuEkle(3, 3, 1, SonrakiGun(DayOfWeek.Wednesday, 15, 0), RandevuDurumu.Bekliyor);

        // ---------------- Muayene notları ----------------
        MuayeneNotlari.Add(new()
        {
            Id = 1,
            RandevuId = 1,
            Teshis = "Genel durumu iyi.",
            Tedavi = "Karma aşının ikinci dozu uygulandı.",
            YazilmaTarihi = Randevular[0].Bitis
        });
    }

    /// <summary>Bugünden sonraki ilk "gun" gününün verilen saatini döndürür.</summary>
    private static DateTime SonrakiGun(DayOfWeek gun, int saat, int dakika)
    {
        var tarih = DateTime.Today.AddDays(1);
        while (tarih.DayOfWeek != gun)
            tarih = tarih.AddDays(1);
        return tarih.AddHours(saat).AddMinutes(dakika);
    }
}
