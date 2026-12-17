# 🐾 Veteriner Kliniği Randevu ve Hasta Takip Sistemi

## Öğrenci Bilgileri

-   **Öğrenci Numarası:** `B241200036`
-   **Ad Soyad:** Şevval Kuru
-   **Ders:** Web Programlama
-   **Ders Grubu:** A Grubu
-   **GitHub Deposu:**
    https://github.com/sevvalkuru/VeterinerRandevuSistemi

------------------------------------------------------------------------

## 1. Proje Hakkında

Veteriner Kliniği Randevu ve Hasta Takip Sistemi, veteriner
kliniklerinin hizmet, veteriner hekim, hayvan sahibi, evcil hayvan,
randevu ve sağlık kayıtlarını tek bir web uygulaması üzerinden
yönetebilmesini amaçlayan ASP.NET Core MVC tabanlı bir uygulamadır.

Uygulamada hayvan sahipleri hesapları üzerinden evcil hayvanlarını
kaydedebilir, uygun hizmet ve veteriner bilgilerini inceleyebilir,
randevu oluşturabilir ve hayvanlarının aşı ile muayene geçmişini takip
edebilir. Veteriner kullanıcıları kendilerine ait randevuları
görüntüleyebilir, randevu süreçlerini yönetebilir ve muayene kayıtları
oluşturabilir. Admin kullanıcıları ise klinik, hizmet, veteriner,
uzmanlık ve kullanıcı yönetimi gibi yönetim işlemlerini
gerçekleştirebilir.

Projede ayrıca Model Context Protocol (MCP) sunucusu bulunmaktadır. Bu
sayede yetkili bir MCP istemcisi, uygulamanın sunduğu araçlar
aracılığıyla uygun randevu saatlerini sorgulayabilir, kullanıcının evcil
hayvanına ait aşı kayıtlarını görüntüleyebilir ve kullanıcının açık
onayıyla randevu oluşturabilir.

## 2. Projenin Amaçları

-   Veteriner kliniği işlemlerini dijital ortamda yönetmek.
-   Kliniklerin çalışma saatlerini ve sundukları hizmetleri tanımlamak.
-   Veteriner hekimlerin uzmanlık alanlarını, verebildikleri hizmetleri
    ve müsaitliklerini takip etmek.
-   Hayvan sahiplerinin birden fazla evcil hayvan kaydı
    oluşturabilmesini sağlamak.
-   Evcil hayvanların aşı ve muayene geçmişini saklamak.
-   Randevu oluşturma sırasında klinik çalışma saatlerini, veteriner
    müsaitliğini ve mevcut randevularla çakışmaları kontrol etmek.
-   Randevuların onay, ret ve tamamlanma süreçlerini yönetmek.
-   REST API üzerinden filtrelenmiş verilere erişmek.
-   MCP entegrasyonu aracılığıyla yapay zekâ asistanlarının belirli
    uygulama işlevlerini güvenli biçimde çağırabilmesini sağlamak.

## 3. Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
| --- | --- |
| C# | Sunucu tarafı programlama dili |
| ASP.NET Core MVC (.NET 10) | Web uygulaması ve MVC mimarisi |
| Entity Framework Core | Nesne-ilişkisel eşleme ve veritabanı işlemleri |
| SQLite | İlişkisel veritabanı |
| ASP.NET Core Identity | Kullanıcı kaydı, giriş ve rol yönetimi |
| ModelContextProtocol.AspNetCore | MCP sunucusu ve araç entegrasyonu |
| HTML5 | Sayfa yapısı |
| CSS3 | Arayüz stilleri |
| JavaScript | İstemci tarafı etkileşimleri |
| Bootstrap | Duyarlı arayüz bileşenleri |
| jQuery Validation | İstemci tarafı form doğrulama altyapısı |

## 4. Proje Mimarisi

Proje, ASP.NET Core MVC mimarisine göre düzenlenmiştir. Temel
klasörlerin görevleri aşağıda açıklanmıştır.

| Klasör / Dosya | Görevi |
| --- | --- |
| `Controllers` | Web isteklerini karşılayan ve uygulama işlemlerini yöneten MVC kontrolcüleri |
| `Controllers/Api` | REST API uçlarını sağlayan API kontrolcüleri |
| `DTOs` | REST API yanıtlarında kullanılan veri aktarım sınıfları |
| `Models` | Veritabanı varlıklarını ve modelleri tanımlayan sınıflar |
| `Data` | `ApplicationDbContext`, veritabanı başlangıç işlemleri ve EF Core migration dosyaları |
| `Services` | Randevu, müsaitlik ve aşı takvimi gibi ortak iş kuralları |
| `ViewModels` | Görünümlere aktarılacak verileri taşıyan modeller |
| `Views` | Kullanıcı arayüzüne ait Razor sayfaları |
| `Areas/Identity` | Kullanıcı kayıt ve kimlik işlemlerine ait Identity sayfaları |
| `Mcp` | MCP sunucusunda kullanılabilen araçların tanımları |
| `wwwroot` | CSS, JavaScript ve diğer statik dosyalar |

### 4.1. Servis Katmanı

İş kurallarının farklı uygulama katmanlarında tekrar kullanılabilmesi
için servis sınıfları kullanılmıştır.

-   **`MusaitlikService`:** Hizmet için uygun veterinerleri bulur;
    klinik çalışma saatlerini, veteriner müsaitliğini ve randevu
    çakışmalarını kontrol eder.
-   **`RandevuService`:** Randevu oluşturma işlemini yürütür. Hayvanın
    oturum açan kullanıcıya ait olup olmadığını, hizmetin aktifliğini,
    veterinerin hizmet yetkinliğini, tarih ve saat uygunluğunu ve
    çakışmaları kontrol eder. Başarılı oluşturulan randevuyu `Bekliyor`
    durumuyla kaydeder.
-   **`AsiTakvimiService`:** Oturum açan kullanıcının kendi evcil
    hayvanlarını ve bu hayvanlara ait aşı kayıtlarını getirir.

Servisler `Program.cs` içerisinde Dependency Injection (DI)
mekanizması kullanılarak `AddScoped` yöntemi ile tanımlanmıştır.

MVC, REST API ve MCP katmanlarında ilgili ortak servis sınıfları
kullanılarak iş kurallarının tekrar yazılması azaltılmıştır.

| Servis | MVC | REST API | MCP |
|---|---|---|---|
| `MusaitlikService` | Evet | Evet | Evet |
| `RandevuService` | Evet | - | Evet |
| `AsiTakvimiService` | Evet | - | Evet |

MVC ve MCP üzerinden gerçekleştirilen randevu oluşturma
işlemleri aynı `RandevuOlusturAsync` metodunu kullanmaktadır.

REST API ve MCP tarafındaki müsait veteriner sorgulamaları
`MusaitVeterinerleriGetirAsync` metodu üzerinden yürütülmektedir.

Bu mimari sayesinde kod tekrarları azaltılmış, iş kurallarının
tutarlılığı sağlanmış ve projenin bakımının kolaylaştırılması
amaçlanmıştır.

### 4.2. Kullanıcı Rolleri

Uygulamada ASP.NET Core Identity üzerinden üç rol oluşturulmaktadır:

-   **Admin:** Klinik, çalışma saatleri, hizmet, veteriner, uzmanlık ve
    kullanıcı yönetimi işlemlerini yürütür. Randevuları onaylayabilir
    veya reddedebilir ve raporlama ekranını kullanabilir.
-   **Veteriner:** Kendisine ait randevuları görüntüler, randevu
    sürecini yönetir ve muayene ile aşı kayıtları üzerinde işlem yapar.
-   **Üye (Uye):** Evcil hayvanlarını kaydeder, randevu oluşturur,
    randevularını görüntüler ve kendi hayvanlarının sağlık geçmişine
    erişir.

Rol oluşturma işlemleri `Data/DbSeeder.cs` içerisinde yapılmaktadır.
Geliştirme ortamındaki admin hesabı bilgileri yapılandırma üzerinden
alınır; parola ve bağlantı bilgileri kaynak koda eklenmemelidir.

## 5. Uygulama Modülleri

### 5.1. Klinik Yönetimi

Admin tarafından klinik bilgileri oluşturulabilir, listelenebilir,
güncellenebilir ve silinebilir. Klinik çalışma günleri ile açılış ve
kapanış saatleri ayrıca tanımlanabilir.

### 5.2. Hizmet Yönetimi

Klinikte sunulan hizmetlerin adı, açıklaması, süresi, ücreti ve aktiflik
durumu yönetilir. Randevu uygunluğu hesaplanırken hizmetin süresi
dikkate alınır.

### 5.3. Veteriner ve Uzmanlık Yönetimi

Veteriner hekimlerin iletişim ve özgeçmiş bilgileri tutulur.
Veterinerlere uzmanlık alanları ve verebildikleri hizmetler atanabilir.
Veterinerlerin haftalık müsaitlik saatleri tanımlanabilir.

### 5.4. Evcil Hayvan Yönetimi

Üyeler kendi hesapları üzerinden evcil hayvan ekleyebilir, kayıtlarını
görüntüleyebilir, güncelleyebilir ve silebilir. Hayvanın adı, türü,
ırkı, doğum tarihi ve kilosu saklanır.

### 5.5. Aşı ve Sağlık Geçmişi

Evcil hayvanların aşı adı, aşı tarihi, sonraki doz tarihi ve açıklama
bilgileri tutulur. Tamamlanan muayenelere ait not, teşhis, tedavi ve
öneriler muayene kayıtlarında saklanır. Üyeler kendi hayvanlarının aşı
ve muayene geçmişini görüntüleyebilir.

### 5.6. Randevu Yönetimi

Üye; evcil hayvan, hizmet, veteriner, tarih ve saat seçerek randevu
oluşturur. Sistem randevu süresini hizmet süresine göre hesaplar ve şu
kontrolleri yapar:

-   Evcil hayvanın oturum açmış üyeye ait olması.
-   Hizmetin aktif olması ve seçilen veterinerin bu hizmeti verebilmesi.
-   Randevunun geçmiş tarih veya saatte olmaması.
-   Randevunun klinik çalışma saatleri içinde tamamlanması.
-   Veterinerin belirtilen zaman aralığında müsait olması.
-   Veterinerin veya evcil hayvanın başka bir randevuyla çakışmaması.

Yeni randevular `Bekliyor` durumunda oluşturulur. Admin randevuyu
onaylayabilir veya reddedebilir. Randevu durumları şunlardır:

| Durum | Açıklama |
|---|---|
| `Bekliyor` | Onay bekleyen randevu |
| `Onaylandi` | Onaylanan randevu |
| `Reddedildi` | Reddedilen randevu |
| `Tamamlandi` | Tamamlanan randevu |
| `IptalEdildi` | İptal edilen randevu |

## 6. Veritabanı Tasarımı

Projede SQLite veritabanı ve Entity Framework Core Code First yaklaşımı
kullanılmaktadır. Veritabanı bağlantısı `ApplicationDbContext` sınıfı
üzerinden yönetilir. Kullanıcı ve rol tabloları ASP.NET Core Identity
tarafından sağlanır. Projede migration dosyaları bulunmaktadır.

### 6.1. Temel Tablolar

| Tablo | Açıklama |
| --- | --- |
| `Klinikler` | Klinik adı, adres, telefon ve iletişim bilgileri |
| `KlinikCalismaSaatleri` | Kliniklerin haftalık çalışma günleri ve saatleri |
| `Hizmetler` | Klinik hizmetleri, süreleri, ücretleri ve aktiflik bilgileri |
| `Veterinerler` | Veteriner hekim bilgileri ve bağlı oldukları klinik |
| `Uzmanliklar` | Veteriner uzmanlık alanları |
| `VeterinerUzmanliklari` | Veterinerler ile uzmanlık alanları arasındaki çoktan çoğa ilişki |
| `VeterinerHizmetleri` | Veterinerler ile verebildikleri hizmetler arasındaki çoktan çoğa ilişki |
| `VeterinerMusaitlikleri` | Veterinerlerin haftalık müsaitlik saatleri |
| `EvcilHayvanlar` | Hayvan bilgileri ve sahibi olan kullanıcı |
| `AsiKayitlari` | Evcil hayvanların aşı geçmişi ve sonraki doz tarihleri |
| `Randevular` | Hayvan, veteriner, hizmet, tarih, süre, ücret ve durum bilgileri |
| `MuayeneKayitlari` | Randevuya bağlı muayene notu, teşhis, tedavi ve öneriler |

### 6.2. ER Diyagramı

Aşağıdaki diyagram, uygulamanın `ApplicationDbContext` ve model
sınıflarında tanımlanan temel ilişkilerini göstermektedir.

```mermaid
erDiagram
    ASPNETUSERS ||--o{ EVCILHAYVANLAR : sahip
    ASPNETUSERS o|--o| VETERINERLER : kullanici_hesabi
    KLINIKLER ||--o{ KLINIKCALISMASAATLERI : calisma_saatleri
    KLINIKLER ||--o{ HIZMETLER : hizmet_sunar
    KLINIKLER ||--o{ VETERINERLER : veteriner_calistirir
    VETERINERLER ||--o{ VETERINERMUSAITLIKLERI : musaitlik
    VETERINERLER ||--o{ VETERINERUZMANLIKLARI : uzmanlik_eslesmesi
    UZMANLIKLAR ||--o{ VETERINERUZMANLIKLARI : uzmanlik_eslesmesi
    VETERINERLER ||--o{ VETERINERHIZMETLERI : hizmet_yetkinligi
    HIZMETLER ||--o{ VETERINERHIZMETLERI : hizmet_yetkinligi
    EVCILHAYVANLAR ||--o{ ASIKAYITLARI : asi_gecmisi
    EVCILHAYVANLAR ||--o{ RANDEVULAR : randevu
    VETERINERLER ||--o{ RANDEVULAR : gorevli
    HIZMETLER ||--o{ RANDEVULAR : secilen_hizmet
    RANDEVULAR ||--o| MUAYENEKAYITLARI : muayene

    ASPNETUSERS {
        string Id PK
    }
    KLINIKLER {
        int Id PK
        string Ad
        string Adres
        string Telefon
        string Email
        string Aciklama
    }
    KLINIKCALISMASAATLERI {
        int Id PK
        int KlinikId FK
        int Gun
        time AcilisSaati
        time KapanisSaati
        boolean AcikMi
    }
    HIZMETLER {
        int Id PK
        int KlinikId FK
        string Ad
        string Aciklama
        int SureDakika
        decimal Ucret
        boolean AktifMi
    }
    VETERINERLER {
        int Id PK
        int KlinikId FK
        string KullaniciId FK
        string Ad
        string Soyad
        string Telefon
        string Email
        boolean AktifMi
    }
    UZMANLIKLAR {
        int Id PK
        string Ad
        string Aciklama
    }
    VETERINERUZMANLIKLARI {
        int VeterinerId PK, FK
        int UzmanlikId PK, FK
    }
    VETERINERHIZMETLERI {
        int VeterinerId PK, FK
        int HizmetId PK, FK
    }
    VETERINERMUSAITLIKLERI {
        int Id PK
        int VeterinerId FK
        int Gun
        time BaslangicSaati
        time BitisSaati
        boolean AktifMi
    }
    EVCILHAYVANLAR {
        int Id PK
        string SahipId FK
        string Ad
        string Tur
        string Irk
        date DogumTarihi
        double Kilo
    }
    ASIKAYITLARI {
        int Id PK
        int EvcilHayvanId FK
        string AsiAdi
        date AsiTarihi
        date SonrakiDozTarihi
        string Aciklama
    }
    RANDEVULAR {
        int Id PK
        int EvcilHayvanId FK
        int VeterinerId FK
        int HizmetId FK
        datetime BaslangicZamani
        datetime BitisZamani
        int SureDakika
        decimal Ucret
        int Durum
    }
    MUAYENEKAYITLARI {
        int Id PK
        int RandevuId FK
        string MuayeneNotu
        string Teshis
        string Tedavi
        string Oneriler
    }
```

`VeterinerUzmanliklari` ve `VeterinerHizmetleri` tabloları birleşik
anahtar kullanır. `MuayeneKayitlari` ile `Randevular` arasında bire bir
ilişki tanımlanmıştır. Bir klinik için aynı haftanın gününe ait birden
fazla çalışma saati kaydını önleyen benzersiz indeks de bulunmaktadır.

## 7. REST API

Projede veritabanındaki klinik, hizmet, veteriner, uzmanlık ve müsaitlik
bilgilerine erişmek için REST API uçları geliştirilmiştir. API
sorgularında Entity Framework Core ve LINQ kullanılır. Sonuçlar `Select`
projeksiyonlarıyla gerekli alanlara indirgenerek döndürülür.

### 7.1. API Uçları

API kontrolcüleri `[AllowAnonymous]` ile tanımlanmıştır. Aşağıdaki uçlar
GET metodunu kullanır.

| HTTP metodu | Endpoint | Açıklama |
| --- | --- | --- |
| GET | `/api/klinikler` | Klinik listesini getirir. |
| GET | `/api/klinikler/{id}` | Belirli bir kliniğin bilgilerini getirir. |
| GET | `/api/klinikler/{id}/calisma-saatleri` | Kliniğin haftalık çalışma saatlerini getirir. |
| GET | `/api/hizmetler` | Aktif hizmetleri listeler; klinik, arama, ücret ve süre filtreleri alabilir. |
| GET | `/api/hizmetler/{id}` | Belirli bir aktif hizmetin bilgilerini getirir. |
| GET | `/api/veterinerler` | Aktif veterinerleri klinik, hizmet, uzmanlık ve ad filtresiyle listeler. |
| GET | `/api/veterinerler/{id}` | Veterinerin bilgilerini, uzmanlıklarını ve hizmetlerini getirir. |
| GET | `/api/uzmanliklar` | Uzmanlık alanlarını listeler. |
| GET | `/api/musaitlik?hizmetId={id}&tarih={yyyy-MM-dd}&saat={HH:mm}` | Belirtilen hizmet, tarih ve saatte müsait veterinerleri getirir. |

### 7.2. Örnek API İsteği

Belirli bir hizmet için seçilen tarih ve saatte müsait veterinerleri
sorgulama örneği:

``` http
GET /api/musaitlik?hizmetId=1&tarih=2026-12-20&saat=10:00
```

### 7.3. Örnek API Yanıtı

Aşağıdaki JSON, `MusaitlikApiController` tarafından döndürülen yanıt
yapısını temsil eden örnek bir gösterimdir. İçerikteki değerler
örnektir.

``` json
{
  "hizmetId": 1,
  "hizmetAdi": "Genel Muayene",
  "baslangic": "2026-12-20T10:00:00",
  "bitis": "2026-12-20T10:30:00",
  "sureDakika": 30,
  "ucret": 500,
  "musaitVeterinerSayisi": 1,
  "veterinerler": [
    {
      "id": 1,
      "ad": "Ayşe",
      "soyad": "Yılmaz",
      "klinikId": 1,
      "klinikAdi": "Örnek Veteriner Kliniği"
    }
  ],
  "mesaj": "Müsait veterinerler bulundu."
}
```

API uçlarında başarılı sorgular için `200 OK`, geçersiz parametreler
için `400 Bad Request`, bulunamayan kayıtlar için `404 Not Found` durum
kodları kullanılmaktadır.

**DTO (Data Transfer Object) Yapısı:**

REST API kontrolcülerinde Entity nesneleri doğrudan
döndürülmemektedir. Verilerin kontrollü ve düzenli bir şekilde
aktarılması için `DTOs` klasörü altında 6 dosya içerisinde
10 ayrı DTO sınıfı oluşturulmuştur.

| DTO Dosyası | Kullanım Amacı |
|---|---|
| `KlinikDto.cs` | Klinik listeleme ve detay bilgileri |
| `HizmetDto.cs` | Hizmet, ücret ve süre bilgileri |
| `VeterinerDto.cs` | Veteriner, uzmanlık ve hizmet detayları |
| `UzmanlikDto.cs` | Uzmanlık bilgileri |
| `MusaitlikDto.cs` | Müsait veterinerler ve sorgu sonuçları |
| `KlinikCalismaSaatiDto.cs` | Klinik çalışma günleri ve saatleri |

DTO yapısı sayesinde veritabanı modelleri ile API yanıtları
birbirinden ayrılmış ve istemcilere yalnızca gerekli alanların
gönderilmesi sağlanmıştır.

DTO dönüşümü sonrasında proje `dotnet build` komutu ile
başarıyla derlenmiş ve beş temel REST API sorgusunun tamamından
HTTP 200 durum kodu alınmıştır. Bu son kontrol HTTP durum kodlarına
yöneliktir; önceki JSON yanıt testleri aşağıda gösterilmiştir.

### 7.4. REST API Testleri

REST API uç noktaları terminal üzerinden cURL komutları kullanılarak test edilmiştir. Başarılı isteklerde HTTP 200 OK durum kodu alınmış ve veriler JSON formatında döndürülmüştür.

#### 7.4.1. Klinikler API

`GET /api/klinikler`

Klinik bilgileri başarıyla listelenmiştir.

![Klinikler API](docs/screenshots/api-klinikler.png)

#### 7.4.2. Hizmetler API

`GET /api/hizmetler`

Hizmetlerin adları, açıklamaları, süreleri ve ücretleri başarıyla listelenmiştir.

![Hizmetler API](docs/screenshots/api-hizmetler.png)

#### 7.4.3. Veterinerler API

`GET /api/veterinerler`

Veterinerlerin ad, soyad, özgeçmiş ve klinik bilgileri başarıyla getirilmiştir.

![Veterinerler API](docs/screenshots/api-veterinerler.png)

#### 7.4.4. Uzmanlıklar API

`GET /api/uzmanliklar`

Sistemde kayıtlı veteriner uzmanlık alanları başarıyla listelenmiştir.

![Uzmanlıklar API](docs/screenshots/api-uzmanliklar.png)

#### 7.4.5. Müsaitlik API

`GET /api/musaitlik`

Belirtilen hizmet, tarih ve saat bilgilerine göre müsait veterinerler başarıyla listelenmiştir.

![Müsaitlik API](docs/screenshots/api-musaitlik.png)

#### 7.4.6. Eksik Parametre Kontrolü

Müsaitlik API'sine zorunlu parametreler gönderilmediğinde sistem HTTP 400 Bad Request durum kodu ve açıklayıcı hata mesajı döndürmektedir.

![Eksik Parametre Kontrolü](docs/screenshots/api-musaitlik-hata.png)

#### Test Sonuçları

| API | HTTP Durum Kodu | Sonuç |
|---|---|---|
| Klinikler | 200 OK | Başarılı |
| Hizmetler | 200 OK | Başarılı |
| Veterinerler | 200 OK | Başarılı |
| Uzmanlıklar | 200 OK | Başarılı |
| Müsaitlik | 200 OK | Başarılı |
| Eksik Parametre Kontrolü | 400 Bad Request | Beklenen sonuç |

Gerçekleştirilen 6 testin tamamında beklenen sonuçlar elde edilmiştir.

## 8. Yapay Zekâ Entegrasyonu - MCP

Projede Model Context Protocol (MCP) sunucusu,
`ModelContextProtocol.AspNetCore` paketi kullanılarak
yapılandırılmıştır. MCP sunucusu `Program.cs` içerisinde kaydedilir ve
`/mcp` adresinde HTTP transport üzerinden eşleştirilir.

MCP uç noktası `McpUye` yetkilendirme politikasıyla korunur. Bu
politika, `McpBearer` kimlik doğrulama şemasını, oturum açmış olmayı ve
`Uye` rolünü gerektirir. Bağlantı ekranından oluşturulan Bearer Token 30
dakika geçerlidir.

MCP araçları `Mcp/VeterinerMcpTools.cs` dosyasında tanımlanmıştır.

### 8.1. MCP Araçları

| Araç adı | İşlevi | Veri işlemi |
| --- | --- | --- |
| `uygun_saatler` | Hizmet ID'si ve tarih bilgisiyle uygun saatleri ve müsait veterinerleri listeler. | Salt okunur |
| `asi_takvimi` | Giriş yapan üyeye ait, adı belirtilen evcil hayvanın aşı geçmişini ve sonraki doz tarihlerini getirir. | Salt okunur |
| `randevu_olustur` | Üyenin kendi evcil hayvanı için uygunluk kontrollerinden sonra randevu oluşturur. | Veritabanına kayıt ekler |

### 8.2. MCP Araçlarının Güvenliği

MCP araçlarında kullanıcı kimliği araç parametresi olarak alınmaz;
kimlik doğrulanmış kullanıcı bağlamından elde edilir. Araçlar yalnızca
oturum açan üyenin kendi evcil hayvanlarına ait bilgileri getirir.

`randevu_olustur` aracı, randevu kaydı oluşturmadan önce `onay`
parametresinin doğru olmasını zorunlu tutar. Oluşturulan randevu
`Bekliyor` durumunda kaydedilir. Randevu oluşturma işlemi MVC
tarafındaki `RandevuService` ile aynı iş kurallarını kullanır.

### 8.3. MCP Bağlantısı ve Test

Üye panelindeki MCP bağlantı sayfasından MCP sunucu adresi
görüntülenebilir ve bağlantı anahtarı oluşturulabilir.

-   **MCP endpoint:** `/mcp`
-   **Kimlik doğrulama:** Bearer Token
-   **Token geçerlilik süresi:** 30 dakika
-   **Test aracı:** MCP Inspector veya uyumlu bir MCP istemcisi

#### 8.3.1. MCP sunucu bağlantısı

Inspector üzerinde http://localhost:5140/mcp adresine Streamable HTTP bağlantısı başarılıdır.

![MCP sunucu bağlantısı](docs/screenshots/mcp-baglanti.png)

#### 8.3.2. Aşı takvimi sorgusu

Zeytin adlı hayvan için başarılı yanıt alınmış, kayıt sayısı 0 olarak dönmüştür.

![Aşı takvimi sorgusu](docs/screenshots/mcp-asi-takvimi.png)

#### 8.3.3. Uygun saat sorgusu

15 Aralık 2026 tarihli testte Muayene hizmeti için 15 uygun saat bulunmuştur. Hizmet süresi 30 dakika, ücret 1000 TL olarak dönmüştür.

![Uygun saat sorgusu](docs/screenshots/mcp-uygun-saatler.png)

#### 8.3.4. Kullanıcı onayı kontrolü

onay=false gönderildiğinde araç randevu oluşturmayı reddetmiş ve kullanıcı onayının gerekli olduğunu bildirmiştir.

![Kullanıcı onayı kontrolü](docs/screenshots/mcp-onay-kontrolu.png)

#### 8.3.5. Saat biçimi kontrolü

13.20 biçimindeki saat reddedilmiş ve HH:mm biçiminin gerekli olduğu bildirilmiştir. Bu testte randevu oluşturulmamıştır.

![Saat biçimi kontrolü](docs/screenshots/mcp-saat-kontrolu.png)

#### 8.3.6. Başarılı randevu oluşturma testi

MCP Inspector üzerinden `randevu_olustur` aracı çağrılarak Zeytin adlı evcil hayvan için 18 Aralık 2026 tarihinde saat 14:00'te muayene randevusu oluşturulmuştur.

Sistem başarılı işlem sonucunu, randevu ID'sini (5) ve "Bekliyor" durumunu döndürmüştür. Böylece MCP aracının veritabanına veri yazabildiği doğrulanmıştır.

![MCP başarılı randevu oluşturma](docs/screenshots/mcp-randevu-basarili.png)

#### 8.3.7. Oluşturulan randevunun doğrulanması

MCP üzerinden oluşturulan randevu, web uygulamasındaki Randevularım sayfasında kontrol edilmiştir. Randevunun 14:00-14:30 saatleri arasında, 1000 TL ücretle ve "Bekliyor" durumunda kaydedildiği görülmüştür.

![MCP randevu doğrulama](docs/screenshots/mcp-randevu-dogrulama.png)

Bu testler sonucunda üç MCP aracının da çalıştığı, kullanıcı onayı ve giriş doğrulama kontrollerinin uygulandığı ve MCP üzerinden veritabanına başarıyla randevu kaydedilebildiği doğrulanmıştır. REST API testleri Bölüm 7.4'te ayrıca gösterilmiştir.



## 9. Doğrulama ve Güvenlik

Model sınıflarında `Required`, `StringLength`, `Range`, `EmailAddress`
ve `Phone` gibi Data Annotations doğrulama kuralları kullanılmıştır. MVC
POST işlemlerinde model doğrulaması ve `ValidateAntiForgeryToken`
kontrolleri uygulanır.

Rol bazlı erişim `[Authorize(Roles = "...")]` niteliğiyle kontrol
edilir. Üye işlemlerinde evcil hayvan sahipliği, oturum açan
kullanıcının kimliğiyle karşılaştırılır. Randevu oluşturma servisinde de
seçilen hayvanın ilgili üyeye ait olduğu yeniden kontrol edilir.

MCP endpoint'i ayrıca Bearer Token ve `Uye` rolü gerektirir. Kullanıcıya
ait olmayan hayvan kayıtlarının MCP üzerinden sorgulanması engellenir.

Son derleme başarılı olmakla birlikte NuGet paketleri için güvenlik
uyarıları bulunmaktadır (NU1901 ve NU1902). Bu uyarılar giderilmiş
olarak değerlendirilmemelidir.

## 10. Ekran Görüntüleri

### 10.1. Ana sayfa

Uygulamanın genel tanıtımı ve üç kullanıcı rolüne ait giriş seçenekleri.

![Ana sayfa](docs/screenshots/ana-sayfa.png)

### 10.2. Üye kayıt ekranı

E-posta ve şifre ile yeni üyelik oluşturma formu.

![Üye kayıt ekranı](docs/screenshots/kayit-ol.png)

### 10.3. Admin paneli

Klinik, hizmet, veteriner, randevu, kullanıcı ve raporlama modülleri.

![Admin paneli](docs/screenshots/admin-paneli.png)

### 10.4. Veteriner yönetimi

Yönetici tarafından hekim kayıtları, uzmanlıklar, hizmetler ve müsaitlik saatleri yönetilir.

![Veteriner yönetimi](docs/screenshots/veteriner-yonetimi.png)

### 10.5. Randevularım

Randevuların tarih, saat, ücret ve iptal, ret veya tamamlanma durumları listelenir.

![Randevularım](docs/screenshots/randevularim.png)

### 10.6. Aşı geçmişi

Uygulanan aşı ve sonraki doz tarihi görüntülenir.

![Aşı geçmişi](docs/screenshots/asi-gecmisi.png)

## 11. Projenin Çalıştırılması

### Gereksinimler

-   .NET 10 SDK
-   Git
-   Projeyi çalıştırmak için uyumlu bir işletim sistemi ve terminal

### Kurulum Adımları

**1. Depoyu klonlayınız:**

``` bash
git clone https://github.com/sevvalkuru/VeterinerRandevuSistemi.git
```

**2. Proje klasörüne geçiniz:**

``` bash
cd VeterinerRandevuSistemi
```

**3. Bağımlılıkları yükleyiniz:**

``` bash
dotnet restore
```

**4. EF Core veritabanı araçları yüklü değilse kurunuz:**

``` bash
dotnet tool install --global dotnet-ef
```

Araç daha önce kuruluysa güncelleyebilirsiniz:

``` bash
dotnet tool update --global dotnet-ef
```

**5. Migration'ları veritabanına uygulayınız:**

``` bash
dotnet ef database update
```

**6. Geliştirme ortamındaki admin hesabını yapılandırınız:**

macOS/Linux terminalinde aşağıdaki ortam değişkenlerini tanımlayınız.
E-posta ve parola için ödev yönergesindeki değerlendirme hesabının
bilgilerini giriniz. Parolayı GitHub deposuna eklemeyiniz.

```bash
export Admin__Email="b241200036@sakarya.edu.tr"
read -s "admin_password?Admin parolası: "
export Admin__Password="$admin_password"
unset admin_password
```

Yukarıdaki parola giriş komutu macOS'un varsayılan zsh kabuğu içindir.
Bash kullanılıyorsa `read -rs -p "Admin parolası: " admin_password`
komutu kullanılabilir. Uygulamayı aynı terminalde başlatınız.

**7. Uygulamayı başlatınız:**

``` bash
dotnet run
```

Terminalde gösterilen yerel HTTP/HTTPS adresini tarayıcıda açınız.

### Veritabanı ve Yapılandırma Notu

Varsayılan bağlantı dizesi `appsettings.json` içerisinde
`DataSource=app.db;Cache=Shared` olarak tanımlanmıştır. SQLite
veritabanı dosyası yerel ortamda migration işlemleriyle oluşturulabilir.

Geliştirme ortamında admin hesabı oluşturulması için `Admin:Email` ve
`Admin:Password` yapılandırma değerleri `DbSeeder` tarafından okunur. Bu
değerleri kaynak koda veya GitHub deposuna eklemeyiniz. Yerel kullanıcı
sırrı veya ortam değişkeni kullanınız.

## 12. Sonuç

Veteriner Kliniği Randevu ve Hasta Takip Sistemi, veteriner
kliniklerinin temel yönetim ve randevu süreçlerini dijital ortamda bir
araya getirmek amacıyla geliştirilmiştir. Projede ASP.NET Core MVC,
Entity Framework Core, SQLite ve ASP.NET Core Identity kullanılarak web
uygulaması ve veri yönetimi altyapısı oluşturulmuştur.

Randevu ve müsaitlik kontrolleri servis katmanında toplanmış; REST API
uçlarıyla klinik, hizmet, veteriner, uzmanlık ve müsaitlik verilerine
erişim sağlanmıştır. MCP entegrasyonu ile uygun saat sorgulama, aşı
takvimi görüntüleme ve kullanıcı onayıyla randevu oluşturma işlevleri
yapay zekâ istemcilerine sunulmuştur.

Proje, Web Programlama dersi kapsamında MVC mimarisi, veritabanı
ilişkileri, kullanıcı yetkilendirmesi, LINQ sorguları, REST API ve MCP
entegrasyonu konularının uygulamalı olarak kullanılmasını
hedeflemektedir.

------------------------------------------------------------------------

**GitHub Deposu:** https://github.com/sevvalkuru/VeterinerRandevuSistemi
