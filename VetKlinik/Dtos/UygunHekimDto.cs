namespace VetKlinik.Dtos;

// Belirli bir günde, belirli bir hizmet için randevu alınabilecek bir hekim ve boş saatleri.
public class UygunHekimDto
{
    public int VeterinerId { get; set; }
    public string AdSoyad { get; set; } = "";

    // Randevunun başlayabileceği saatler: "09:00", "09:30"...
    public List<string> BosSaatler { get; set; } = [];
}
