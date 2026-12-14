using VetKlinik.Models;

namespace VetKlinik.ViewModels;

// Admin panelinin ana sayfası: özet sayılar ve kliniğin haftalık çalışma saatleri.
public class AdminPanelVM
{
    public int BekleyenRandevuSayisi { get; set; }
    public int BugunkuRandevuSayisi { get; set; }
    public int VeterinerSayisi { get; set; }
    public int HizmetSayisi { get; set; }
    public int UyeSayisi { get; set; }

    public List<KlinikCalismaSaati> CalismaSaatleri { get; set; } = [];
}
