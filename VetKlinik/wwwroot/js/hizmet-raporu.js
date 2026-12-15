// Hizmet raporu sayfası: veriyi REST API'den alıp tabloya yazar.

function raporuGetir() {
    $("#raporHatasi").text("");
    $("#raporSatirlari").empty();

    // serialize: formdaki tarihleri adrese ekler (baslangic=...&bitis=...).
    $.getJSON("/api/raporlar/hizmetler", $("#raporFormu").serialize())
        .done(function (satirlar) {
            if (satirlar.length === 0) {
                $("#raporHatasi").text("Bu tarihlerde randevu yok.");
            }
            satirlar.forEach(function (s) {
                // text(): gelen veriyi HTML olarak değil düz yazı olarak ekler.
                $("<tr>").append(
                    $("<td>").text(s.hizmet),
                    $("<td class='text-end'>").text(s.randevuSayisi),
                    $("<td class='text-end'>").text(s.tamamlananSayisi),
                    $("<td class='text-end'>").text(s.ciro.toLocaleString("tr-TR", { minimumFractionDigits: 2 }) + " TL")
                ).appendTo("#raporSatirlari");
            });
        })
        .fail(function (cevap) {
            // API hatanın nedenini "detail" alanında gönderiyor.
            $("#raporHatasi").text(cevap.responseJSON?.detail ?? "Rapor alınamadı.");
        });
}

$("#raporFormu").on("submit", function (olay) {
    olay.preventDefault();   // form gönderilip sayfa yenilenmesin
    raporuGetir();
});

raporuGetir();   // sayfa açılınca bütün randevuların raporu gelsin
