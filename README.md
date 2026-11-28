# VetKlinik — Veteriner Kliniği Randevu ve Hasta Takip Sistemi

| | |
|---|---|
| **Öğrenci No** | G231210552 |
| **Ad Soyad** | Rana Nil Birinci |
| **Ders Grubu** | 2A |
| **GitHub** | https://github.com/rnbirinci/VeterinerRandevuveHastaTakipSistemi |

Sakarya Üniversitesi **Web Programlama** dersi (2026-2027 Güz) dönem projesi.

## Proje Hakkında

ASP.NET Core MVC (.NET 10) ile geliştirilen, **tek bir veteriner kliniği** için randevu ve hasta takip sistemi:

- **Klinik:** çalışma saatleri ve sunulan hizmetler (süre ve ücretleriyle)
- **Veteriner hekimler:** uzmanlık alanları, verebildikleri hizmetler ve müsaitlik saatleri
- **Hayvan sahipleri:** üye olur, birden fazla evcil hayvan ve aşı kaydı tutar
- **Randevu:** hizmet süresine göre çakışma kontrolü, "Bekliyor → Onaylandı / Reddedildi" akışı, muayene notu
- **REST API:** LINQ sorgularıyla raporlama, DTO ve doğru HTTP durum kodları
- **MCP sunucusu:** bir yapay zekâ asistanının çağırabileceği araçlar (uygun saatler, aşı takvimi, randevu oluşturma)

## Teknolojiler

ASP.NET Core MVC · C# · Entity Framework Core (Code First) · SQLite · ASP.NET Core Identity ·
ModelContextProtocol.AspNetCore · Bootstrap 5 · jQuery

## Çalıştırma

```bash
dotnet run --project VetKlinik
```

_Rapor bölümleri (ER diyagramı, ekran görüntüleri, API ve MCP örnekleri) proje ilerledikçe eklenecektir._
