namespace VetKlinik.ViewModels;

// Veteriner listesindeki bir satır.
//
// Veteriner sınıfında adı ve e-postası yok (onlar Kullanici'da), hizmetler de
// nesne listesi olarak duruyor. Ekranda okunur bilgi göstermek için bu parçaları
// controller birleştirir ve view'a hazır verir. View'ın işi göstermek; veriyi
// farklı yerlerden toplamak controller'ın işi.
public class VeterinerSatirVM
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public string Email { get; set; } = "";
    public List<string> Hizmetler { get; set; } = [];
    public List<string> Uzmanliklar { get; set; } = [];

    // Çalışma saati girilmemişse false. Böyle bir hekim randevu formunda görünmez;
    // listede uyarı rozeti çıkar ki admin eksik saati fark etsin.
    public bool SaatiVar { get; set; }
}
