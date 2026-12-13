using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models;

namespace VetKlinik.Data;

// Uygulamanın veritabanına açılan tek kapısı.
//
// DbContext üç iş yapar: veritabanı bağlantısını tutar, okuduğu nesneleri İZLER
// (change tracking) ve SaveChanges çağrılınca biriken değişiklikleri SQL'e çevirir.
// Her DbSet bir tabloya karşılık gelir; tablonun adını özelliğin adı verir.
//
// Veri artık uygulama kapanınca kaybolmuyor: vetklinik.db dosyasında duruyor.
// Controller'lar bu sınıfı doğrudan kullanmaz, servisler üzerinden kullanır.
//
// IdentityDbContext<Kullanici>: DbContext'in, Identity tablolarını da (kullanıcılar, roller...)
// getiren hali. Kullanıcılara _db.Users ile ulaşılır; tablonun adı AspNetUsers.
public class VetKlinikContext : IdentityDbContext<Kullanici>
{
    // Hangi veritabanı, hangi bağlantı dizesi? Bunları sınıf kendisi bilmez;
    // Program.cs'teki AddDbContext satırı options içinde verir.
    public VetKlinikContext(DbContextOptions<VetKlinikContext> options) : base(options)
    {
    }

    public DbSet<UzmanlikAlani> UzmanlikAlanlari { get; set; }
    public DbSet<Hizmet> Hizmetler { get; set; }
    public DbSet<Veteriner> Veterinerler { get; set; }
    public DbSet<MusaitlikSaati> MusaitlikSaatleri { get; set; }
    public DbSet<KlinikCalismaSaati> KlinikCalismaSaatleri { get; set; }
    public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; }
    public DbSet<AsiKaydi> AsiKayitlari { get; set; }
    public DbSet<Randevu> Randevular { get; set; }
    public DbSet<MuayeneNotu> MuayeneNotlari { get; set; }

    // İlişkilerin çoğunu EF Core adlardan kendisi çıkarıyor (convention):
    // Veteriner.Hizmetler ile Hizmet.Veterinerler çoka-çok, MusaitlikSaati.VeterinerId
    // bire-çok gibi. Burada yalnızca convention'ın bilemeyeceği şeyleri söylüyoruz
    // (Fluent API). Fluent API, attribute'leri ve convention'ı ezer.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Identity kendi tablolarını burada kuruyor. Bu satır silinirse kullanıcı ve rol
        // tablolarının ayarları yapılmaz, migration hata verir.
        base.OnModelCreating(modelBuilder);

        // ---------------- BİRE-BİR İLİŞKİLER ----------------
        // Bire-birde hangi tarafın foreign key'i tuttuğunu EF Core kendisi seçemez;
        // HasForeignKey<...> ile söylüyoruz. Foreign key sütununa UNIQUE index konur,
        // "bire-bir"i sağlayan budur.

        // Her veterinerin bir giriş hesabı var, bir hesap en fazla bir veterinere ait.
        // WithOne() boş: Kullanici sınıfında veterinere giden bir navigation yok.
        modelBuilder.Entity<Veteriner>()
            .HasOne(v => v.Kullanici)
            .WithOne()
            .HasForeignKey<Veteriner>(v => v.KullaniciId);

        // Her randevunun en fazla bir muayene notu olur.
        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.MuayeneNotu)
            .WithOne(m => m.Randevu)
            .HasForeignKey<MuayeneNotu>(m => m.RandevuId);

        // ---------------- SİLME DAVRANIŞI ----------------
        // Zorunlu bir ilişkide varsayılan Cascade'dir: ana satır silinince ona bağlı
        // satırlar da silinir. Veteriner silinince müsaitlik saatleri, hayvan silinince
        // aşı kayıtları gitsin; bunlar için varsayılan doğru.
        //
        // Randevu ise geçmişin kaydı; bir hizmet, veteriner ya da hayvan silindi diye
        // randevular sessizce kaybolmamalı. Restrict: randevusu olan satır silinemez,
        // veritabanı silmeyi reddeder. Controller'lar bu durumu önceden kontrol edip
        // kullanıcıya mesaj gösteriyor; Restrict, kontrol unutulursa son güvence.
        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.Hizmet)
            .WithMany()
            .HasForeignKey(r => r.HizmetId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.Veteriner)
            .WithMany()
            .HasForeignKey(r => r.VeterinerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.EvcilHayvan)
            .WithMany(h => h.Randevular)
            .HasForeignKey(r => r.EvcilHayvanId)
            .OnDelete(DeleteBehavior.Restrict);

        // ---------------- BAŞLANGIÇ VERİSİ ----------------
        // Uzun olduğu için ayrı dosyada (Data/BaslangicVerisi.cs).
        BaslangicVerisi.Ekle(modelBuilder);
    }
}
