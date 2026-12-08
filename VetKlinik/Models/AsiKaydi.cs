namespace VetKlinik.Models;

// Bir evcil hayvana yapılan aşı: aşının adı, yapıldığı tarih ve bir sonraki doz tarihi.
//
// "Pamuk'un bir sonraki aşısı ne zaman?" sorusunun cevabı buradan gelir:
// SonrakiDozTarihi bugünden sonra olan kayıtlar = yaklaşan aşılar.
public class AsiKaydi
{
    public int Id { get; set; }
    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }   // navigation

    public string AsiAdi { get; set; } = "";
    public DateOnly YapildigiTarih { get; set; }

    // Boş olabilir: bazı aşılar tek dozdur, tekrarı yoktur.
    public DateOnly? SonrakiDozTarihi { get; set; }
}
