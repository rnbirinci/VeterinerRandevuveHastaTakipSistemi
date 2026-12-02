namespace VetKlinik.Models;

// Kliniğin sunduğu hizmet: muayene, aşı, kısırlaştırma, diş temizliği, tıraş ve bakım…
//
// Doğrulama kuralları ([Required], [Range]…) bu sınıfta DEĞİL, formun
// ViewModel'inde olacak. Bu sınıf verinin kendisini, ViewModel ise formdan
// ne kabul edeceğimizi tarif eder.
//
// Silme kuralı: randevusu olan hizmet SİLİNEMEZ (Delete action'ında kontrol edilecek);
// silinseydi o randevular var olmayan bir hizmeti gösterirdi.
public class Hizmet
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";

    // Randevunun takvimde kaplayacağı süre. Çakışma hesabı buna göre yapılır.
    public int SureDakika { get; set; }

    public decimal Ucret { get; set; }
}
