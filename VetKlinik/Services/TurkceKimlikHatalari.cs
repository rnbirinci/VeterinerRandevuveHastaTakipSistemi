using Microsoft.AspNetCore.Identity;

namespace VetKlinik.Services;

// Identity'nin hazır hata mesajları İngilizce. Kullanıcının karşılaşabileceği olanları
// Türkçeye çeviriyoruz; burada yazmadıklarımız İngilizce kalır.
public class TurkceKimlikHatalari : IdentityErrorDescriber
{
    public override IdentityError DuplicateEmail(string email)
    {
        return new IdentityError
        {
            Code = nameof(DuplicateEmail),
            Description = "Bu e-posta adresi başka bir hesapta kullanılıyor."
        };
    }

    public override IdentityError PasswordTooShort(int length)
    {
        return new IdentityError
        {
            Code = nameof(PasswordTooShort),
            Description = $"Parola en az {length} karakter olmalıdır."
        };
    }
}
