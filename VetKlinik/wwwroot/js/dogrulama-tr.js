// jQuery Validation'a Türkçe sayı biçimini öğretir.
//
// Kütüphane ondalık sayıyı İngilizce biçimde bekler: "450.50". Sunucu ise kültür
// tr-TR olduğu için "450,50" bekler (Program.cs). Bu dosya olmasaydı:
//   "450,50" yazınca tarayıcı "sayı değil" diye reddeder, doğru değer gönderilemez
//   "4.50"   yazınca tarayıcı geçirir, sunucu noktayı binlik ayırıcı sayıp 450 okur
//
// Kabul edilen biçim: 450,50  1.250,50  99  (nokta binlik, virgül ondalık)
(function ($) {
    if (!$ || !$.validator) {
        return;
    }

    var turkceSayi = /^-?(?:\d+|\d{1,3}(?:\.\d{3})+)(?:,\d+)?$/;

    // "1.250,50" metnini 1250.5 sayısına çevirir.
    function sayiya(metin) {
        return parseFloat(metin.replace(/\./g, '').replace(',', '.'));
    }

    // "Bu bir sayı mı?" kuralını Türkçe biçime göre yeniden yazıyoruz.
    $.validator.methods.number = function (value, element) {
        return this.optional(element) || turkceSayi.test(value);
    };

    // [Range] kuralı da sayıyı okuyabilmeli; yoksa "450,50" aralık dışında sanılır.
    $.validator.methods.range = function (value, element, param) {
        if (this.optional(element)) {
            return true;
        }
        var sayi = turkceSayi.test(value) ? sayiya(value) : NaN;
        return sayi >= Number(param[0]) && sayi <= Number(param[1]);
    };
})(window.jQuery);
