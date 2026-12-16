namespace VetKlinik.Mcp;

// MCP'ye bağlanırken kullanılan anahtarın ayarları.
//
// Siteye girişte tarayıcı çerez gönderir. Yapay zeka asistanı ise tarayıcı değil, çerezi yok;
// onun yerine her istekte bir anahtar gönderir: "Authorization: Bearer <anahtar>".
public static class McpAnahtari
{
    // Bu giriş yönteminin adı. Program.cs'te tanımlanırken ve anahtar üretilirken kullanılıyor.
    public const string Sema = "McpAnahtari";

    // Anahtarı ele geçiren biri üyenin adına işlem yapabilir; bu yüzden kısa süre geçerli.
    public const int GecerlilikSaati = 24;
}
