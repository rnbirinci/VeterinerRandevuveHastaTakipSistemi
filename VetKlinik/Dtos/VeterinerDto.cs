namespace VetKlinik.Dtos;

// DTO (Data Transfer Object): API'nin dışarıya gönderdiği verinin şekli.
//
// Entity'yi (Veteriner) olduğu gibi göndermiyoruz, çünkü:
//   Kullanici navigation'ı da giderdi; içinde e-posta ve parola hash'i var.
//   Veteriner -> Hizmetler -> Veterinerler -> ... diye dönen bağlantılar JSON'a çevrilemez.
//   Tabloya eklenen her yeni sütun kendiliğinden dışarı açılırdı.
// ViewModel sayfa için neyse, DTO da API için odur.
public class VeterinerDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public List<string> UzmanlikAlanlari { get; set; } = [];
    public List<HizmetDto> Hizmetler { get; set; } = [];
}

public class HizmetDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
}
