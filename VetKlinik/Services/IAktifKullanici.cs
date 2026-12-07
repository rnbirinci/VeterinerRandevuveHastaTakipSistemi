using VetKlinik.Models;

namespace VetKlinik.Services;

// "Şu an siteyi kim kullanıyor?" sorusunun cevabı.
//
// Controller'lar ve View Component'ler giriş bilgisini session'dan ya da çerezden
// kendileri okumaz, bu arayüze sorar. Şimdilik arkasında session'la çalışan geçici
// bir sınıf var (SessionAktifKullanici). Identity eklenince yalnızca o sınıf
// değişecek; bu arayüzü kullanan kodlara dokunmamız gerekmeyecek.
public interface IAktifKullanici
{
    // Giriş yapan kullanıcı; giriş yapılmamışsa null.
    Kullanici? Getir();

    // Giriş yapan kullanıcı bu rolde mi? Giriş yapılmamışsa false.
    bool RolundeMi(string rol);
}
