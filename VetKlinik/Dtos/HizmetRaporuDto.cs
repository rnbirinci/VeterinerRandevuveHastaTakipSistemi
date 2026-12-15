namespace VetKlinik.Dtos;

// Hizmet raporunun bir satırı: bir hizmetin randevu sayısı ve cirosu.
public class HizmetRaporuDto
{
    public string Hizmet { get; set; } = "";

    // Reddedilen ve iptal edilen randevular sayılmaz.
    public int RandevuSayisi { get; set; }

    public int TamamlananSayisi { get; set; }

    // Yalnızca tamamlanan randevuların ücret toplamı; henüz yapılmamış
    // randevunun parası ciroya yazılmaz.
    public decimal Ciro { get; set; }
}
