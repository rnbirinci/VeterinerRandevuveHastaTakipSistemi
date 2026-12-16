# VetKlinik: Veteriner Kliniği Randevu ve Hasta Takip Sistemi

**Öğrenci No:** G231210552

**Ad Soyad:** Rana Nil Birinci

**Ders Grubu:** 2A

**GitHub:** https://github.com/rnbirinci/VeterinerRandevuveHastaTakipSistemi

Sakarya Üniversitesi **Web Programlama** dersi (2026-2027 Güz) dönem ödevi.

## Proje Hakkında

ASP.NET Core MVC (.NET 10) ile geliştirilen, **tek bir veteriner kliniği** için randevu ve hasta takip sistemi:

- **Klinik:** çalışma saatleri ve sunulan hizmetler (süre ve ücretleriyle)
- **Veteriner hekimler:** uzmanlık alanları, verebildikleri hizmetler ve müsaitlik saatleri
- **Hayvan sahipleri:** üye olur, birden fazla evcil hayvan ve aşı kaydı tutar
- **Randevu:** hizmet süresine göre çakışma kontrolü, onay mekanizması ve muayene notu
- **REST API:** LINQ sorgularıyla listeleme ve raporlama
- **MCP sunucusu:** bir yapay zeka asistanının çağırabileceği araçlar

### Roller

- **Admin:** Hizmetleri, veterinerleri ve klinik çalışma saatlerini yönetir, bütün randevuları görür, onaylar ya da reddeder, hizmet raporunu görür
- **Veteriner:** Kendi randevularını görür, onaylar ya da reddeder, tamamlar ve muayene notu girer
- **Üye:** Kendi evcil hayvanlarını, aşı kayıtlarını ve randevularını yönetir

Bir üye adres çubuğundaki id'yi değiştirerek başka bir üyenin hayvanını ya da randevusunu açamaz, 404 alır.

### Randevu nasıl ilerler?

1. Üye hayvanını, hizmeti, hekimi, tarihi ve saati seçer.
2. Sistem şunları kontrol eder: hekim bu hizmeti veriyor mu, o gün ve saatte çalışıyor mu, hekimin ya da hayvanın bu sürede başka bir randevusu var mı? Hizmetin süresi hesaba katılır. Uygun değilse nedeni gösterilir.
3. Randevu **Bekliyor** durumunda kaydedilir.
4. Veteriner ya da admin randevuyu onaylar veya reddeder.
5. Muayeneden sonra veteriner randevuyu tamamlar ve muayene notunu girer.

Bu kurallar servis katmanında (`Services` klasörü) tek bir yerde yazılıdır. Sayfalar, REST API ve MCP araçları aynı servisleri kullanır.

## Teknolojiler

- ASP.NET Core MVC (.NET 10), C#
- Entity Framework Core (Code First, Migration), LINQ, SQLite
- ASP.NET Core Identity
- ModelContextProtocol.AspNetCore (MCP C# SDK)
- Bootstrap 5, HTML5, CSS3, JavaScript, jQuery

## Kurulum ve Çalıştırma

.NET 10 SDK gereklidir. Veritabanı dosyası depoda yoktur, ilk çalıştırmadan önce aşağıdaki komutlarla oluşturulur. Başlangıç verileri de bu sırada eklenir.

```bash
git clone https://github.com/rnbirinci/VeterinerRandevuveHastaTakipSistemi.git
cd VeterinerRandevuveHastaTakipSistemi
dotnet tool install --global dotnet-ef --version 10.0.16
dotnet restore VetKlinik
dotnet ef database update --project VetKlinik
dotnet run --project VetKlinik
```

`dotnet-ef` bilgisayarda zaten kuruluysa üçüncü satır atlanabilir. Uygulama http://localhost:5077 adresinde açılır.

### Deneme hesapları

Hepsinin parolası `sau`.

- **Admin:** G231210552@sakarya.edu.tr
- **Veteriner:** ayse.kaya@vetklinik.com, mehmet.demir@vetklinik.com, zeynep.arslan@vetklinik.com
- **Üye:** ali@ornek.com, elif@ornek.com

## ER Diyagramı

![ER diyagramı](docs/er-diyagrami.png)

Veritabanındaki tablolar:

- `AspNetUsers`: Bütün kullanıcılar (admin, veteriner, üye). Identity tablosuna `AdSoyad` alanı eklendi
- `Veterinerler`: Hekimler. Adı ve e-postası bağlı olduğu kullanıcıda durur
- `UzmanlikAlanlari`: Küçük hayvan, cerrahi, dermatoloji gibi uzmanlıklar
- `Hizmetler`: Hizmetin adı, süresi ve ücreti
- `MusaitlikSaatleri`: Hekimin hangi gün hangi saatler arasında çalıştığı
- `KlinikCalismaSaatleri`: Kliniğin haftalık açılış ve kapanış saatleri
- `EvcilHayvanlar`: Hayvanın adı, türü, ırkı, doğum tarihi ve kilosu
- `AsiKayitlari`: Aşı adı, yapıldığı tarih ve sonraki doz tarihi
- `Randevular`: Hayvan, hekim, hizmet, başlangıç zamanı, süre, ücret ve durum
- `MuayeneNotlari`: Tamamlanan randevunun teşhis ve tedavi bilgisi

Roller `AspNetRoles`, kullanıcıların rolleri `AspNetUserRoles` tablosundadır.

### İlişkiler

- **Kullanıcı - Veteriner (bire bir):** Her hekimin bir giriş hesabı vardır
- **Kullanıcı - Evcil Hayvan (bire çok):** Bir üyenin birden fazla hayvanı olabilir
- **Evcil Hayvan - Aşı Kaydı (bire çok):** Hayvan silinirse aşı kayıtları da silinir
- **Veteriner - Müsaitlik Saati (bire çok):** Hekim silinirse müsaitlik saatleri de silinir
- **Veteriner - Hizmet (çoka çok):** Ara tablo: `HizmetVeteriner`
- **Veteriner - Uzmanlık Alanı (çoka çok):** Ara tablo: `UzmanlikAlaniVeteriner`
- **Evcil Hayvan, Veteriner, Hizmet - Randevu (bire çok):** Randevusu olan kayıt silinemez
- **Randevu - Muayene Notu (bire bir):** Bir randevunun en fazla bir notu olur

Süre ve ücret hem `Hizmetler` hem `Randevular` tablosundadır. Randevu alınırken hizmetten kopyalanır, böylece hizmetin ücreti sonradan değişince eski randevular etkilenmez.

## Ekran Görüntüleri

### Genel sayfalar

**Ana sayfa:** hizmetler ve kliniğin çalışma saatleri

![Ana sayfa](docs/ekran-goruntuleri/1-anasayfa.png)

**Giriş**

![Giriş](docs/ekran-goruntuleri/10-giris.png)

**Üye olma:** boş bırakılan alanlar için uyarılar

![Üye olma](docs/ekran-goruntuleri/10-uye_ol.png)

**Üye olduktan sonra:** karşılama mesajı

![Üye olduktan sonra](docs/ekran-goruntuleri/10-uye_ol2.png)

### Üye sayfaları

**Hayvanlarım**

![Hayvanlarım](docs/ekran-goruntuleri/6-hayvanlarim.png)

**Hayvan detayı ve aşı kayıtları:** her aşının durumu hesaplanarak gösterilir

![Aşı kayıtları](docs/ekran-goruntuleri/7-asikaydi2.png)

**Aşı kaydını düzenleme:** sonraki doz tarihi yanlış girildiğinde verilen uyarı

![Aşı kaydı düzenleme](docs/ekran-goruntuleri/7-asikaydi.png)

**Randevularım**

![Randevularım](docs/ekran-goruntuleri/8-randevularim.png)

**Randevu alma:** seçilen saat dolu olduğu için verilen uyarı

![Randevu çakışması](docs/ekran-goruntuleri/8-randevularim3.png)

**Randevu detayı:** yeni alınan randevu "Bekliyor" durumunda

![Randevu detayı](docs/ekran-goruntuleri/8-randevularim2.png)

### Veteriner sayfaları

**Randevular:** hekim yalnızca kendi randevularını görür

![Veterinerin randevuları](docs/ekran-goruntuleri/9-randevu_onay.png)

**Onaylama ve reddetme**

![Randevu onayı](docs/ekran-goruntuleri/9-randevu_onay2.png)

**Muayene notu**

![Muayene notu](docs/ekran-goruntuleri/9-muayene_notu.png)

### Admin sayfaları

**Admin paneli**

![Admin paneli](docs/ekran-goruntuleri/11-admin_paneli.png)

**Klinik çalışma saatini düzenleme:** hekimlerin saatleri dışarıda kalıyorsa verilen uyarı

![Klinik çalışma saati](docs/ekran-goruntuleri/11-calisma_saati.png)

**Hizmetler**

![Hizmetler](docs/ekran-goruntuleri/2-hizmetler.png)

**Hizmet düzenleme**

![Hizmet düzenleme](docs/ekran-goruntuleri/2-hizmetler2.png)

**Veterinerler**

![Veterinerler](docs/ekran-goruntuleri/3-veterinerler.png)

**Veteriner düzenleme**

![Veteriner düzenleme](docs/ekran-goruntuleri/3-veterinerler2.png)

**Yeni veteriner:** verdiği hizmetler ve uzmanlık alanları

![Yeni veteriner](docs/ekran-goruntuleri/10-veteriner_ekle.png)

**Yeni veterinere çalışma saati ekleme**

![Yeni veterinerin çalışma saatleri](docs/ekran-goruntuleri/10-veteriner_ekle2.png)

**Hekimin müsaitlik saatleri**

![Müsaitlik saatleri](docs/ekran-goruntuleri/4-musaitlik.png)

**Müsaitlik saati doğrulaması:** kliniğin çalışma saatleri dışına çıkılamaz

![Müsaitlik doğrulaması](docs/ekran-goruntuleri/5-dogrulama.png)

**Bütün randevular**

![Adminin randevu listesi](docs/ekran-goruntuleri/9-randevu_admin.png)

**Hizmet raporu:** tablo, verisini JavaScript ile REST API'den alır

![Hizmet raporu](docs/ekran-goruntuleri/12-hizmet_raporu.png)

## REST API

API, entity yerine DTO döndürür. Sorgular LINQ ile yazılmıştır.

- `GET /api/veterinerler?hizmetId=3`: Hekimleri listeler, istenirse hizmete göre süzer (yetki: herkes)
- `GET /api/veterinerler/1`: Tek hekim (yetki: herkes)
- `GET /api/veterinerler/uygun?hizmetId=1&tarih=2027-01-11`: O gün bu hizmet için uygun hekimler ve boş saatleri (yetki: herkes)
- `GET /api/hayvanlar/1/asilar`: Hayvanın aşı geçmişi ve yaklaşan aşıları (yetki: üye)
- `GET /api/randevular?durum=Bekliyor`: Üyenin randevuları, istenirse duruma göre süzer (yetki: üye)
- `GET /api/randevular/2`: Tek randevu (yetki: üye)
- `POST /api/randevular`: Yeni randevu oluşturur (yetki: üye)
- `GET /api/raporlar/hizmetler?baslangic=2026-11-01&bitis=2027-01-31`: Hizmete göre randevu sayısı ve ciro, tarihler isteğe bağlı (yetki: admin)

Dönen durum kodları:

- **200:** İstek başarılı
- **201:** Yeni randevu oluştu
- **400:** Gönderilen bilgi hatalı ya da saat uygun değil
- **401:** Giriş yapılmamış
- **403:** Kullanıcının rolü yetmiyor
- **404:** Kayıt yok ya da başka bir üyeye ait

### Örnek 1: aşı takvimi

```http
GET /api/hayvanlar/1/asilar
```

```http
HTTP/1.1 200 OK
```

```json
{
  "hayvanAdi": "Pamuk",
  "gecmis": [
    { "asiAdi": "Kuduz", "yapildigiTarih": "2026-05-20", "sonrakiDozTarihi": "2027-05-20", "durum": "Planli" },
    { "asiAdi": "Karma aşı (FVRCP)", "yapildigiTarih": "2026-01-20", "sonrakiDozTarihi": "2027-01-20", "durum": "Planli" }
  ],
  "yaklasanlar": [
    { "asiAdi": "Karma aşı (FVRCP)", "yapildigiTarih": "2026-01-20", "sonrakiDozTarihi": "2027-01-20", "durum": "Planli" },
    { "asiAdi": "Kuduz", "yapildigiTarih": "2026-05-20", "sonrakiDozTarihi": "2027-05-20", "durum": "Planli" }
  ]
}
```

### Örnek 2: randevu oluşturma

```http
POST /api/randevular
Content-Type: application/json

{
  "evcilHayvanId": 1,
  "hizmetId": 1,
  "veterinerId": 1,
  "tarih": "2027-01-11",
  "saat": "14:00"
}
```

```http
HTTP/1.1 201 Created
Location: http://localhost:5077/api/randevular/5
```

```json
{
  "id": 5,
  "evcilHayvan": "Pamuk",
  "hizmet": "Genel muayene",
  "veteriner": "Ayşe Kaya",
  "baslangic": "2027-01-11T14:00:00",
  "bitis": "2027-01-11T14:30:00",
  "sureDakika": 30,
  "ucret": 500.0,
  "durum": "Bekliyor"
}
```

Aynı istek yeniden gönderilirse saat artık dolu olduğu için 400 döner ve nedeni `detail` alanında yazar (cevap kısaltılmıştır):

```json
{
  "title": "Bad Request",
  "status": 400,
  "detail": "Ayşe Kaya 14:00 - 14:30 arasında dolu. 14:00 - 14:30 bu randevuyla çakışıyor; başka bir saat seçin."
}
```

### Tarayıcıdan görünüm

**Uygun hekimler ve boş saatleri**

![Uygun hekimler](docs/ekran-goruntuleri/12-api.png)

**Aşı geçmişi ve yaklaşan aşılar**

![Aşı takvimi](docs/ekran-goruntuleri/12-api2.png)

## MCP Sunucusu

MCP (Model Context Protocol), yapay zeka asistanlarının bir uygulamanın işlevlerini araç olarak çağırmasını sağlar. Sunucunun adresi `/mcp`.

- `uygun_saatler(hizmetId, tarih)`: O gün boş olan hekimleri ve saatleri listeler
- `asi_takvimi(hayvanAdi)`: Evcil hayvanın geçmiş ve yaklaşan aşılarını döndürür
- `randevu_olustur(hayvanAdi, hizmetId, veterinerId, tarih, saat)`: "Bekliyor" durumunda randevu oluşturur, saat uygun değilse nedenini açıklar

### Yetkilendirme

`/mcp` adresine yalnızca üyeler, anahtarla bağlanabilir. Üye siteye girip **Yapay Zeka** sayfasından 24 saat geçerli bir anahtar oluşturur. Asistan her istekte bu anahtarı gönderir, araçlar da kullanıcıyı anahtardan tanıyıp yalnızca onun verisini döndürür. Anahtar veritabanında ya da depoda saklanmaz.

![Anahtar oluşturma sayfası](docs/ekran-goruntuleri/13-anahtar.png)

### VS Code'dan bağlanma

1. Uygulama çalıştırılır, üye olarak girilip **Yapay Zeka** sayfasından anahtar oluşturulur.
2. Depo klasörü VS Code'da açılır. Bağlantı ayarı `.vscode/mcp.json` dosyasındadır.
3. `Ctrl+Shift+P` ile `MCP: List Servers` komutu açılır, `vetklinik` sunucusu başlatılır ve istenen anahtar yapıştırılır.
4. Copilot Chat'te soru sorulur.

### Asistandan çağırma

**Aşı takvimi:** asistan `asi_takvimi` aracını çağırıyor

![MCP ile aşı sorgusu](docs/ekran-goruntuleri/13-mcp_asi.png)

**Randevu oluşturma:** asistan `randevu_olustur` aracını çağırıyor, randevu "Bekliyor" durumunda kaydediliyor

![MCP ile randevu oluşturma](docs/ekran-goruntuleri/13-mcp_randevu.png)
