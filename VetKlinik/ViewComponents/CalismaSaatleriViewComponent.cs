using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.ViewComponents;

// VIEW COMPONENT: kliniğin haftalık çalışma saatleri kutusu.
//
// Partial ile farkı: Partial veriyi ALIR, View Component veriyi KENDİ GETİRİR.
// Bu kutuyu bir sayfaya koyan controller saatler için tek satır yazmaz;
// view'a <vc:calisma-saatleri /> etiketini eklemek yeterli. Ana sayfada
// kullanıyoruz; ileride randevu formunda da aynı etiketle kullanacağız.
//
// Bu bir controller DEĞİLDİR: kendi URL'i yoktur, doğrudan HTTP isteği almaz.
// Ama controller'lardaki gibi servisleri constructor'dan alabilir.
public class CalismaSaatleriViewComponent : ViewComponent
{
    private readonly IKlinikServisi _klinikServisi;

    public CalismaSaatleriViewComponent(IKlinikServisi klinikServisi)
    {
        _klinikServisi = klinikServisi;
    }

    // View'ın yeri SÖZLEŞMEDİR:
    //   Views/Shared/Components/CalismaSaatleri/Default.cshtml
    // Klasör adı = sınıf adından "ViewComponent" eki atılmış hali.
    //
    // Veri veritabanından geldiği için metot async: adı Invoke değil InvokeAsync,
    // dönüş tipi Task<IViewComponentResult>. View'daki etiket aynı kalıyor.
    public async Task<IViewComponentResult> InvokeAsync()
    {
        List<KlinikCalismaSaati> saatler = await _klinikServisi.CalismaSaatleriniGetir();   // VERİYİ KENDİ GETİRİYOR
        return View(saatler);
    }
}
