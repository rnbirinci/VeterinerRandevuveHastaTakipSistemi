namespace VetKlinik.Models;

/// <summary>
/// Bir evcil hayvana yapılan aşı: aşının adı, yapıldığı tarih ve bir sonraki doz tarihi.
///
/// "Pamuk'un bir sonraki aşısı ne zaman?" sorusunun cevabı buradan gelir:
/// SonrakiDozTarihi bugünden sonra olan kayıtlar = yaklaşan aşılar.
/// </summary>
public class AsiKaydi
{
    public int Id { get; set; }
    public int EvcilHayvanId { get; set; }
    public string AsiAdi { get; set; } = "";
    public DateOnly YapildigiTarih { get; set; }

    /// <summary>Boş olabilir: bazı aşılar tek dozdur, tekrarı yoktur.</summary>
    public DateOnly? SonrakiDozTarihi { get; set; }
}
