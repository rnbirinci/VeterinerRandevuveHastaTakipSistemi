using VetKlinik.Models;

namespace VetKlinik.ViewModels;

// Veterinerin ve adminin randevu listesi. Onay bekleyenler ayrı bir tabloda, en üstte
// duruyor; sayfayı açan kişinin asıl işi onlar.
public class RandevuYonetimVM
{
    public List<Randevu> Bekleyenler { get; set; } = [];
    public List<Randevu> Digerleri { get; set; } = [];
}
