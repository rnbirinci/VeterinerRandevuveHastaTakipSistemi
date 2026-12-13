using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models;

namespace VetKlinik.Data;

// BAŞLANGIÇ VERİSİ (seed data): veritabanı ilk kurulduğunda tablolar boş kalmasın.
//
// HasData ile verilen satırlar migration'a InsertData olarak yazılır ve
// Update-Database çalışınca tablolara eklenir. Id'leri biz veriyoruz: EF Core
// sonraki migration'larda bir satırın değişip değişmediğini Id'ye bakarak anlar.
//
// TARİHLER SABİT: önceki bellekteki listede tarihler DateTime.Today'e göre
// hesaplanıyordu. HasData'da bu olmaz; değer migration dosyasına yazılır ve her gün
// değişen bir değer EF Core'a "model değişti" dedirtir. EF Core böyle bir modelde
// Update-Database'i hata vererek durdurur.
public static class BaslangicVerisi
{
    public static void Ekle(ModelBuilder modelBuilder)
    {
        // ---------------- Roller ----------------
        // NormalizedName: Identity rolü bu büyük harfli haliyle arar.
        // ConcurrencyStamp: yazılmazsa rastgele üretilir; HasData sabit değer ister.
        modelBuilder.Entity<IdentityRole>().HasData(
            new IdentityRole { Id = "rol-admin",     Name = Roller.Admin,     NormalizedName = Roller.Admin.ToUpperInvariant(), ConcurrencyStamp = "surum-rol-admin" },
            new IdentityRole { Id = "rol-veteriner", Name = Roller.Veteriner, NormalizedName = Roller.Veteriner.ToUpperInvariant(), ConcurrencyStamp = "surum-rol-veteriner" },
            new IdentityRole { Id = "rol-uye",       Name = Roller.Uye,       NormalizedName = Roller.Uye.ToUpperInvariant(), ConcurrencyStamp = "surum-rol-uye" });

        // ---------------- Kullanıcılar ----------------
        // Buradaki Id'ler okunabilir metinler; siteden üye olanlara Identity GUID verir.
        modelBuilder.Entity<Kullanici>().HasData(
            KullaniciOlustur("admin",      "Klinik Yöneticisi", "G231210552@sakarya.edu.tr"),
            KullaniciOlustur("vet-ayse",   "Ayşe Kaya",         "ayse.kaya@vetklinik.com"),
            KullaniciOlustur("vet-mehmet", "Mehmet Demir",      "mehmet.demir@vetklinik.com"),
            KullaniciOlustur("vet-zeynep", "Zeynep Arslan",     "zeynep.arslan@vetklinik.com"),
            KullaniciOlustur("uye-ali",    "Ali Yılmaz",        "ali@ornek.com"),
            KullaniciOlustur("uye-elif",   "Elif Şahin",        "elif@ornek.com"));

        // Kim hangi rolde? Her satır bir kullanıcıyı bir role bağlar.
        modelBuilder.Entity<IdentityUserRole<string>>().HasData(
            new IdentityUserRole<string> { UserId = "admin",      RoleId = "rol-admin" },
            new IdentityUserRole<string> { UserId = "vet-ayse",   RoleId = "rol-veteriner" },
            new IdentityUserRole<string> { UserId = "vet-mehmet", RoleId = "rol-veteriner" },
            new IdentityUserRole<string> { UserId = "vet-zeynep", RoleId = "rol-veteriner" },
            new IdentityUserRole<string> { UserId = "uye-ali",    RoleId = "rol-uye" },
            new IdentityUserRole<string> { UserId = "uye-elif",   RoleId = "rol-uye" });

        // ---------------- Uzmanlık alanları ----------------
        modelBuilder.Entity<UzmanlikAlani>().HasData(
            new UzmanlikAlani { Id = 1, Ad = "Küçük hayvan" },
            new UzmanlikAlani { Id = 2, Ad = "Egzotik hayvan" },
            new UzmanlikAlani { Id = 3, Ad = "Cerrahi" },
            new UzmanlikAlani { Id = 4, Ad = "Dermatoloji" });

        // ---------------- Hizmetler ----------------
        modelBuilder.Entity<Hizmet>().HasData(
            new Hizmet { Id = 1, Ad = "Genel muayene",  SureDakika = 30, Ucret = 500 },
            new Hizmet { Id = 2, Ad = "Aşı uygulaması", SureDakika = 15, Ucret = 350 },
            new Hizmet { Id = 3, Ad = "Kısırlaştırma",  SureDakika = 90, Ucret = 3000 },
            new Hizmet { Id = 4, Ad = "Diş temizliği",  SureDakika = 60, Ucret = 1500 },
            new Hizmet { Id = 5, Ad = "Tıraş ve bakım", SureDakika = 45, Ucret = 800 },
            new Hizmet { Id = 6, Ad = "Deri muayenesi", SureDakika = 30, Ucret = 650 });

        // ---------------- Veterinerler ----------------
        modelBuilder.Entity<Veteriner>().HasData(
            new Veteriner { Id = 1, KullaniciId = "vet-ayse" },
            new Veteriner { Id = 2, KullaniciId = "vet-mehmet" },
            new Veteriner { Id = 3, KullaniciId = "vet-zeynep" });

        // ÇOKA-ÇOK ARA TABLOLARIN VERİSİ
        // Ara tablonun sınıfı olmadığı için satırları isimsiz nesnelerle (new { ... }) veriyoruz.
        // Sütun adlarını EF Core navigation adlarından üretiyor: Veteriner.Hizmetler
        // tarafı "HizmetlerId", Hizmet.Veterinerler tarafı "VeterinerlerId".
        // Ara tabloya ulaşmak için ilişkiyi HasMany/WithMany ile anıp UsingEntity diyoruz.
        modelBuilder.Entity<Veteriner>()
            .HasMany(v => v.Hizmetler)
            .WithMany(h => h.Veterinerler)
            .UsingEntity(j => j.HasData(
                new { VeterinerlerId = 1, HizmetlerId = 1 },
                new { VeterinerlerId = 1, HizmetlerId = 2 },
                new { VeterinerlerId = 1, HizmetlerId = 6 },
                new { VeterinerlerId = 2, HizmetlerId = 1 },
                new { VeterinerlerId = 2, HizmetlerId = 2 },
                new { VeterinerlerId = 2, HizmetlerId = 3 },
                new { VeterinerlerId = 2, HizmetlerId = 4 },
                new { VeterinerlerId = 3, HizmetlerId = 1 },
                new { VeterinerlerId = 3, HizmetlerId = 2 },
                new { VeterinerlerId = 3, HizmetlerId = 5 }));

        modelBuilder.Entity<Veteriner>()
            .HasMany(v => v.UzmanlikAlanlari)
            .WithMany(u => u.Veterinerler)
            .UsingEntity(j => j.HasData(
                new { VeterinerlerId = 1, UzmanlikAlanlariId = 1 },
                new { VeterinerlerId = 1, UzmanlikAlanlariId = 4 },
                new { VeterinerlerId = 2, UzmanlikAlanlariId = 1 },
                new { VeterinerlerId = 2, UzmanlikAlanlariId = 3 },
                new { VeterinerlerId = 3, UzmanlikAlanlariId = 2 }));

        // ---------------- Klinik çalışma saatleri ----------------
        // Hafta içi 09-18, Cumartesi 10-14, Pazar kapalı.
        modelBuilder.Entity<KlinikCalismaSaati>().HasData(
            new KlinikCalismaSaati { Id = 1, Gun = DayOfWeek.Sunday,    Acilis = new TimeOnly(9, 0),  Kapanis = new TimeOnly(18, 0), KapaliMi = true },
            new KlinikCalismaSaati { Id = 2, Gun = DayOfWeek.Monday,    Acilis = new TimeOnly(9, 0),  Kapanis = new TimeOnly(18, 0) },
            new KlinikCalismaSaati { Id = 3, Gun = DayOfWeek.Tuesday,   Acilis = new TimeOnly(9, 0),  Kapanis = new TimeOnly(18, 0) },
            new KlinikCalismaSaati { Id = 4, Gun = DayOfWeek.Wednesday, Acilis = new TimeOnly(9, 0),  Kapanis = new TimeOnly(18, 0) },
            new KlinikCalismaSaati { Id = 5, Gun = DayOfWeek.Thursday,  Acilis = new TimeOnly(9, 0),  Kapanis = new TimeOnly(18, 0) },
            new KlinikCalismaSaati { Id = 6, Gun = DayOfWeek.Friday,    Acilis = new TimeOnly(9, 0),  Kapanis = new TimeOnly(18, 0) },
            new KlinikCalismaSaati { Id = 7, Gun = DayOfWeek.Saturday,  Acilis = new TimeOnly(10, 0), Kapanis = new TimeOnly(14, 0) });

        // ---------------- Veteriner müsaitlikleri ----------------
        modelBuilder.Entity<MusaitlikSaati>().HasData(
            // Dr. Ayşe: Pazartesi, Çarşamba, Cuma
            new MusaitlikSaati { Id = 1,  VeterinerId = 1, Gun = DayOfWeek.Monday,    Baslangic = new TimeOnly(9, 0),  Bitis = new TimeOnly(17, 0) },
            new MusaitlikSaati { Id = 2,  VeterinerId = 1, Gun = DayOfWeek.Wednesday, Baslangic = new TimeOnly(9, 0),  Bitis = new TimeOnly(17, 0) },
            new MusaitlikSaati { Id = 3,  VeterinerId = 1, Gun = DayOfWeek.Friday,    Baslangic = new TimeOnly(9, 0),  Bitis = new TimeOnly(17, 0) },
            // Dr. Mehmet: Salı ve Perşembe tam gün, Cumartesi
            new MusaitlikSaati { Id = 4,  VeterinerId = 2, Gun = DayOfWeek.Tuesday,   Baslangic = new TimeOnly(9, 0),  Bitis = new TimeOnly(18, 0) },
            new MusaitlikSaati { Id = 5,  VeterinerId = 2, Gun = DayOfWeek.Thursday,  Baslangic = new TimeOnly(9, 0),  Bitis = new TimeOnly(18, 0) },
            new MusaitlikSaati { Id = 6,  VeterinerId = 2, Gun = DayOfWeek.Saturday,  Baslangic = new TimeOnly(10, 0), Bitis = new TimeOnly(14, 0) },
            // Dr. Zeynep: hafta içi her gün öğleden sonra
            new MusaitlikSaati { Id = 7,  VeterinerId = 3, Gun = DayOfWeek.Monday,    Baslangic = new TimeOnly(13, 0), Bitis = new TimeOnly(18, 0) },
            new MusaitlikSaati { Id = 8,  VeterinerId = 3, Gun = DayOfWeek.Tuesday,   Baslangic = new TimeOnly(13, 0), Bitis = new TimeOnly(18, 0) },
            new MusaitlikSaati { Id = 9,  VeterinerId = 3, Gun = DayOfWeek.Wednesday, Baslangic = new TimeOnly(13, 0), Bitis = new TimeOnly(18, 0) },
            new MusaitlikSaati { Id = 10, VeterinerId = 3, Gun = DayOfWeek.Thursday,  Baslangic = new TimeOnly(13, 0), Bitis = new TimeOnly(18, 0) },
            new MusaitlikSaati { Id = 11, VeterinerId = 3, Gun = DayOfWeek.Friday,    Baslangic = new TimeOnly(13, 0), Bitis = new TimeOnly(18, 0) });

        // ---------------- Evcil hayvanlar ----------------
        modelBuilder.Entity<EvcilHayvan>().HasData(
            new EvcilHayvan { Id = 1, SahipId = "uye-ali",  Ad = "Pamuk",   Tur = HayvanTuru.Kedi,  Irk = "Van kedisi",    DogumTarihi = new DateOnly(2021, 4, 12), Kilo = 4.2m },
            new EvcilHayvan { Id = 2, SahipId = "uye-ali",  Ad = "Karabaş", Tur = HayvanTuru.Kopek, Irk = "Kangal",        DogumTarihi = new DateOnly(2019, 8, 1),  Kilo = 38.5m },
            new EvcilHayvan { Id = 3, SahipId = "uye-elif", Ad = "Limon",   Tur = HayvanTuru.Kus,   Irk = "Muhabbet kuşu", DogumTarihi = new DateOnly(2023, 2, 20), Kilo = 0.04m });

        // ---------------- Aşı kayıtları ----------------
        // Karabaş'ın karma aşısının tarihi geçmiş (gecikmiş aşı örneği), Pamuk'un
        // karma aşısı ise yaklaşıyor. Limon'un aşısı tek doz, sonraki tarihi yok.
        modelBuilder.Entity<AsiKaydi>().HasData(
            new AsiKaydi { Id = 1, EvcilHayvanId = 1, AsiAdi = "Karma aşı (FVRCP)", YapildigiTarih = new DateOnly(2026, 1, 20),  SonrakiDozTarihi = new DateOnly(2027, 1, 20) },
            new AsiKaydi { Id = 2, EvcilHayvanId = 1, AsiAdi = "Kuduz",             YapildigiTarih = new DateOnly(2026, 5, 20),  SonrakiDozTarihi = new DateOnly(2027, 5, 20) },
            new AsiKaydi { Id = 3, EvcilHayvanId = 2, AsiAdi = "Kuduz",             YapildigiTarih = new DateOnly(2026, 11, 10), SonrakiDozTarihi = new DateOnly(2027, 11, 10) },
            new AsiKaydi { Id = 4, EvcilHayvanId = 2, AsiAdi = "Karma aşı (DHPPi)", YapildigiTarih = new DateOnly(2025, 11, 5),  SonrakiDozTarihi = new DateOnly(2026, 11, 5) },
            new AsiKaydi { Id = 5, EvcilHayvanId = 3, AsiAdi = "Polyomavirüs",      YapildigiTarih = new DateOnly(2026, 10, 10), SonrakiDozTarihi = null });

        // ---------------- Randevular ----------------
        // Süre ve ücret, gerçek uygulamadaki gibi hizmetten kopyalandı.
        // Saatler veterinerlerin çalışma aralıklarına uyuyor.
        modelBuilder.Entity<Randevu>().HasData(
            // Pazartesi, Dr. Ayşe, Pamuk, aşı uygulaması (geçmiş, tamamlandı)
            new Randevu { Id = 1, EvcilHayvanId = 1, VeterinerId = 1, HizmetId = 2, Baslangic = new DateTime(2026, 11, 23, 9, 30, 0),  SureDakika = 15, Ucret = 350,  Durum = RandevuDurumu.Tamamlandi },
            // Pazartesi, Dr. Ayşe, Pamuk, genel muayene
            new Randevu { Id = 2, EvcilHayvanId = 1, VeterinerId = 1, HizmetId = 1, Baslangic = new DateTime(2027, 1, 11, 10, 0, 0),  SureDakika = 30, Ucret = 500,  Durum = RandevuDurumu.Onaylandi },
            // Salı, Dr. Mehmet, Karabaş, diş temizliği
            new Randevu { Id = 3, EvcilHayvanId = 2, VeterinerId = 2, HizmetId = 4, Baslangic = new DateTime(2027, 1, 12, 14, 0, 0),  SureDakika = 60, Ucret = 1500, Durum = RandevuDurumu.Bekliyor },
            // Çarşamba, Dr. Zeynep, Limon, genel muayene
            new Randevu { Id = 4, EvcilHayvanId = 3, VeterinerId = 3, HizmetId = 1, Baslangic = new DateTime(2027, 1, 13, 15, 0, 0),  SureDakika = 30, Ucret = 500,  Durum = RandevuDurumu.Bekliyor });

        // ---------------- Muayene notları ----------------
        modelBuilder.Entity<MuayeneNotu>().HasData(
            new MuayeneNotu { Id = 1, RandevuId = 1, Teshis = "Genel durumu iyi.", Tedavi = "Karma aşının ikinci dozu uygulandı." });
    }

    // Başlangıç kullanıcılarının ortak parolasının hash'i. Parola her hash'lendiğinde
    // farklı bir sonuç çıkar (içine rastgele bir "tuz" katılır); HasData ise sabit değer
    // ister. Bu yüzden hash bir kez üretilip buraya yazıldı.
    private const string ParolaHash = "AQAAAAIAAYagAAAAEEyeIcvsRL/BokU3PM8n0QjTzlfrS6uWjfZAi7hU70nhdSgwJ10NN0h/NZ+i9IdZcQ==";

    // Siteden üye olurken UserManager'ın kendisinin doldurduğu alanları burada biz dolduruyoruz.
    private static Kullanici KullaniciOlustur(string id, string adSoyad, string email)
    {
        return new Kullanici
        {
            Id = id,
            AdSoyad = adSoyad,
            // Girişte kullanıcı adı olarak e-posta kullanılıyor.
            UserName = email,
            Email = email,
            // Identity aramayı bu büyük harfli alanlarda yapar; e-postada harf farkı böylece önemsiz olur.
            NormalizedUserName = email.ToUpperInvariant(),
            NormalizedEmail = email.ToUpperInvariant(),
            PasswordHash = ParolaHash,
            LockoutEnabled = true,
            // Bu ikisi yazılmazsa her seferinde rastgele değer alır ve EF Core
            // "model değişti" der (yukarıdaki tarih açıklamasıyla aynı sebep).
            SecurityStamp = "guvenlik-" + id,
            ConcurrencyStamp = "surum-" + id
        };
    }
}
