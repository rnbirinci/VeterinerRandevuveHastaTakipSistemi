namespace VetKlinik.Dtos;

// Bir evcil hayvanın aşı geçmişi ve sıradaki dozları.
public class AsiTakvimiDto
{
    public string HayvanAdi { get; set; } = "";

    // Yapılmış bütün aşılar, en yeniden eskiye.
    public List<AsiDto> Gecmis { get; set; } = [];

    // Henüz yapılmamış sonraki dozlar, tarihi en yakın olandan başlayarak.
    // Tarihi geçmiş ama yapılmamış dozlar da burada; onların durumu "Gecikti".
    public List<AsiDto> Yaklasanlar { get; set; } = [];
}

public class AsiDto
{
    public string AsiAdi { get; set; } = "";
    public DateOnly YapildigiTarih { get; set; }
    public DateOnly? SonrakiDozTarihi { get; set; }

    // AsiDurumu enum'unun adı. Sayı gönderseydik API'yi kullanan kişi 4'ün
    // "Yaklasiyor" demek olduğunu bilemezdi.
    public string Durum { get; set; } = "";
}
