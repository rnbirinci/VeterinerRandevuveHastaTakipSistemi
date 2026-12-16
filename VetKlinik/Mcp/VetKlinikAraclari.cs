using System.ComponentModel;
using System.Security.Claims;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using VetKlinik.Dtos;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Mcp;

// Yapay zeka asistanının çağırabileceği araçlar.
//
// Controller'a benziyor: isteği alır, servisi çağırır, DTO döndürür. Farkı, çağıranın
// tarayıcı değil asistan olması. Asistan hangi aracı ne zaman kullanacağına [Description]
// metinlerini okuyarak karar verir; bu yüzden açıklamalar kodun bir parçası sayılır.
//
// Randevu kuralları burada yazmıyor; sayfalar ve REST API ile aynı servisler çalışıyor.
[McpServerToolType]
public class VetKlinikAraclari
{
    private readonly IRandevuServisi _randevuServisi;
    private readonly IHizmetServisi _hizmetServisi;
    private readonly IEvcilHayvanServisi _hayvanServisi;

    public VetKlinikAraclari(IRandevuServisi randevuServisi, IHizmetServisi hizmetServisi,
        IEvcilHayvanServisi hayvanServisi)
    {
        _randevuServisi = randevuServisi;
        _hizmetServisi = hizmetServisi;
        _hayvanServisi = hayvanServisi;
    }

    [McpServerTool(Name = "uygun_saatler", ReadOnly = true)]
    [Description("Seçilen hizmet için o gün boş olan veteriner hekimleri ve randevunun başlayabileceği saatleri listeler. Liste boşsa o gün uygun saat yoktur.")]
    public async Task<List<UygunHekimDto>> UygunSaatler(
        [Description("Hizmetin numarası. Bilinmiyorsa tahmin edilmez, kullanıcıya sorulur.")] int hizmetId,
        [Description("Gün, yıl-ay-gün biçiminde. Örnek: 2027-01-11")] DateOnly tarih)
    {
        // Asistan bugünün tarihini yanlış biliyor olabilir. Boş liste dönseydi bunu
        // "o gün yer yok" diye yorumlardı; doğru tarihi söylüyoruz.
        DateOnly bugun = DateOnly.FromDateTime(DateTime.Today);
        if (tarih < bugun)
        {
            throw new McpException($"Geçmiş bir tarih için uygun saat aranamaz. Bugünün tarihi: {bugun:yyyy-MM-dd}.");
        }
        if (await _hizmetServisi.Getir(hizmetId) == null)
        {
            throw new McpException("Bu numarada bir hizmet yok.");
        }
        return await _randevuServisi.UygunSaatler(hizmetId, tarih);
    }

    // kullanici parametresini asistan göndermez, araç listesinde de görmez. Onu MCP paketi,
    // isteğin anahtarından okuyarak doldurur. "Hangi üye?" sorusunun cevabı asistandan
    // gelseydi, başka bir üyenin numarası yazılıp onun verisi istenebilirdi.
    [McpServerTool(Name = "asi_takvimi", ReadOnly = true)]
    [Description("Kullanıcının evcil hayvanının yapılmış aşılarını ve sıradaki aşı tarihlerini getirir.")]
    public async Task<AsiTakvimiDto> AsiTakvimiGetir(
        ClaimsPrincipal kullanici,
        [Description("Evcil hayvanın adı. Örnek: Pamuk")] string hayvanAdi)
    {
        string sahipId = SahipId(kullanici);
        EvcilHayvan bulunan = await HayvanBul(sahipId, hayvanAdi);

        // Aşı kayıtlarıyla birlikte yeniden okuyoruz.
        EvcilHayvan hayvan = (await _hayvanServisi.DetayGetir(bulunan.Id, sahipId))!;
        return AsiTakvimi.Olustur(hayvan, DateOnly.FromDateTime(DateTime.Today));
    }

    // Veri yazan araç. Randevu "Bekliyor" durumunda oluşur; veteriner ya da yönetici onaylar.
    [McpServerTool(Name = "randevu_olustur", ReadOnly = false, Destructive = false)]
    [Description("Kullanıcının evcil hayvanı için randevu oluşturur. Randevu onay bekler durumda kaydedilir. Saat uygun değilse nedenini açıklar.")]
    public async Task<RandevuDto> RandevuOlustur(
        ClaimsPrincipal kullanici,
        [Description("Evcil hayvanın adı. Örnek: Pamuk")] string hayvanAdi,
        [Description("Hizmetin numarası. Bilinmiyorsa tahmin edilmez, kullanıcıya sorulur.")] int hizmetId,
        [Description("Veteriner hekimin numarası. uygun_saatler aracından öğrenilir.")] int veterinerId,
        [Description("Gün, yıl-ay-gün biçiminde. Örnek: 2027-01-11")] DateOnly tarih,
        [Description("Başlangıç saati. Örnek: 10:30")] TimeOnly saat)
    {
        string sahipId = SahipId(kullanici);
        EvcilHayvan hayvan = await HayvanBul(sahipId, hayvanAdi);

        RandevuSonucu sonuc = await _randevuServisi.Olustur(sahipId, hayvan.Id, hizmetId, veterinerId,
            tarih.ToDateTime(saat));
        if (!sonuc.Basarili)
        {
            throw new McpException(sonuc.Hata!);
        }

        // Hayvan, hizmet ve hekim adlarıyla birlikte yeniden okuyoruz.
        Randevu randevu = (await _randevuServisi.Getir(sonuc.Randevu!.Id, sahipId))!;
        return RandevuDto.Olustur(randevu);
    }

    // Giriş yapan üyenin Id'si, anahtardan okunur.
    private static string SahipId(ClaimsPrincipal kullanici)
    {
        return kullanici.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }

    // Hayvanı adıyla, yalnızca bu üyenin hayvanları arasında arar.
    //
    // McpException: mesajı asistana hata olarak iletilir, asistan da kullanıcıya açıklar.
    // Diğer hata türlerinde iç ayrıntı sızmasın diye yalnızca genel bir mesaj gider.
    private async Task<EvcilHayvan> HayvanBul(string sahipId, string ad)
    {
        List<EvcilHayvan> hayvanlar = await _hayvanServisi.SahibininHayvanlari(sahipId);
        EvcilHayvan? hayvan = hayvanlar.FirstOrDefault(h =>
            string.Equals(h.Ad, ad.Trim(), StringComparison.CurrentCultureIgnoreCase));
        if (hayvan == null)
        {
            if (hayvanlar.Count == 0)
            {
                throw new McpException("Henüz kayıtlı bir evcil hayvanınız yok. Önce siteden ekleyin.");
            }
            string adlar = string.Join(", ", hayvanlar.Select(h => h.Ad));
            throw new McpException($"\"{ad}\" adında bir evcil hayvanınız yok. Kayıtlı hayvanlarınız: {adlar}");
        }
        return hayvan;
    }
}
