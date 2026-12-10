using VetKlinik.Models;

namespace VetKlinik.Services;

// Aşı kayıtlarının durumunu (gecikti, yaklaşıyor...) hesaplayan kurallar.
//
// Bu kurallar birden çok yerde lazım olacak: hayvanın detay sayfası, ileride REST API
// ve MCP'deki asi_takvimi aracı ("Pamuk'un bir sonraki aşısı ne zaman?"). Her yerde
// ayrı ayrı yazılırsa bir gün biri değişir, diğerleri değişmez ve sayfa ile asistan
// farklı cevaplar verir. Bu yüzden kural tek bir yerde duruyor.
//
// static: içinde saklanan bir veri yok, veritabanına da gitmiyor; yalnızca kendisine
// verilen kayıtlara bakıp hesap yapıyor. Bu yüzden DI'ya kaydetmeye gerek yok.
public static class AsiTakvimi
{
    // Sonraki doza bu kadar gün ya da daha az kaldıysa "Yaklaşıyor" sayılır.
    public const int YaklasmaGunu = 30;

    // kayit: durumu sorulan aşı kaydı
    // hayvaninAsilari: aynı hayvanın bütün aşı kayıtları (yenilenmiş mi diye bakmak için)
    // bugun: parametre olarak alıyoruz; böylece "bugün" yerine istenen tarihle de denenebilir.
    public static AsiDurumu DurumBul(AsiKaydi kayit, IEnumerable<AsiKaydi> hayvaninAsilari, DateOnly bugun)
    {
        if (kayit.SonrakiDozTarihi == null)
        {
            return AsiDurumu.TekDoz;
        }

        // Aynı aşı (adı büyük/küçük harf farkı gözetmeden aynı) bu kayıttan SONRA tekrar
        // yapılmışsa, bu kaydın beklediği doz yapılmış demektir. Örneğin geçen yılın kuduz
        // kaydı, bu yıl yeni kuduz kaydı girilince artık "Gecikti" görünmemeli.
        bool yenilendi = hayvaninAsilari.Any(a =>
            a.Id != kayit.Id &&
            a.YapildigiTarih > kayit.YapildigiTarih &&
            string.Equals(a.AsiAdi.Trim(), kayit.AsiAdi.Trim(), StringComparison.CurrentCultureIgnoreCase));
        if (yenilendi)
        {
            return AsiDurumu.Yenilendi;
        }

        DateOnly sonrakiDoz = kayit.SonrakiDozTarihi.Value;
        if (sonrakiDoz < bugun)
        {
            return AsiDurumu.Gecikti;
        }
        if (sonrakiDoz <= bugun.AddDays(YaklasmaGunu))
        {
            return AsiDurumu.Yaklasiyor;
        }
        return AsiDurumu.Planli;
    }
}
