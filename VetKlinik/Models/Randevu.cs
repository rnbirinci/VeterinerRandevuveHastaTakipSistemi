namespace VetKlinik.Models;

// Hayvan sahibinin aldığı randevu: hangi hayvan, hangi hizmet, hangi hekim, ne zaman.
//
// Neden SahipId yok? Sahip zaten Randevu → EvcilHayvan → SahipId yolundan
// bulunur. Aynı bilgiyi iki yerde tutarsak bir gün ikisi çelişebilir.
public class Randevu
{
    public int Id { get; set; }
    // Üç foreign key ve her birinin navigation'ı.
    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }

    // Bire-bir: tamamlanan randevunun muayene notu (yoksa null).
    public MuayeneNotu? MuayeneNotu { get; set; }

    public DateTime Baslangic { get; set; }

    // KOPYA ALANLAR: randevu oluşturulduğu anda Hizmet'ten kopyalanır.
    // Admin yarın muayene ücretini 500'den 600'e çıkarsa, bugün 500'e alınmış
    // randevu 500 olarak kalmalıdır; randevu, alındığı andaki süre ve ücreti saklar.
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }

    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

    // HESAPLANAN özellik: saklanmaz, her okunuşta hesaplanır. Set'i olmadığı için
    // EF Core bunu sütun yapmaz.
    // Ayrı bir "Bitis" alanı tutsaydık Baslangic veya SureDakika değiştiğinde
    // onu güncellemeyi unutabilirdik.
    //
    // Çakışma kuralı (iki aralık ne zaman çakışır?):
    //   yeni.Baslangic < mevcut.Bitis  VE  mevcut.Baslangic < yeni.Bitis
    public DateTime Bitis
    {
        get { return Baslangic.AddMinutes(SureDakika); }
    }
}
