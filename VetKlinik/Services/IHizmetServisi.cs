using VetKlinik.Models;

namespace VetKlinik.Services;

/// <summary>
/// Hizmetlerle ilgili YAPILABİLECEK işlerin listesi (Hafta 2, Dependency Injection).
///
/// Arayüz "ne yapılır"ı söyler, "nasıl yapılır"ı söylemez. Controller yalnızca
/// bu arayüzü tanır; verinin bellekte mi veritabanında mı durduğunu bilmez.
/// Hafta 8'de BellekHizmetServisi yerine EF Core ile çalışan bir sınıf yazıp
/// Program.cs'teki kaydı değiştireceğiz; controller'lar hiç değişmeyecek.
/// </summary>
public interface IHizmetServisi
{
    List<Hizmet> TumunuGetir();

    /// <summary>Bulamazsa null döner → controller NotFound() verir.</summary>
    Hizmet? Getir(int id);

    /// <summary>Id'yi servis verir; eklenen hizmeti (Id'si dolu) geri döndürür.</summary>
    Hizmet Ekle(Hizmet hizmet);

    /// <summary>Bulamazsa false döner.</summary>
    bool Guncelle(Hizmet hizmet);

    /// <summary>
    /// Bu hizmete bağlı randevu var mı? Varsa hizmet silinemez
    /// (silinseydi o randevular var olmayan bir hizmeti gösterirdi).
    /// </summary>
    bool RandevusuVarMi(int id);

    /// <summary>Bulamazsa false döner. Randevu kontrolünü controller önce yapar.</summary>
    bool Sil(int id);
}
