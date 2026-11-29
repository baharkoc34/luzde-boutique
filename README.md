# Luzde Butik

Luzde Butik, kadın giyim, çanta ve ayakkabı satan gerçek bir butik için geliştirilmiş dinamik web sitesi ve yönetim panelidir. BİLP2135 Web ve İnternet Programcılığı II dersi kapsamında bireysel proje olarak hazırlanmıştır.

## Canlı Site

- Site:http://bahar-koc.runasp.net/
- Ürün yönetim paneli: https://bahar-koc.runasp.net/Urunler
- Sipariş yönetim paneli: https://bahar-koc.runasp.net/Siparisler

Yönetim panelleri parola ile korunur. Parola güvenlik nedeniyle repoda yer almaz.

## Müşteri ve Amaç

Müşteri: Luzde Butik (kadın giyim, çanta ve ayakkabı).
Amaç: Ürünlerin online vitrinde sergilenmesi, müşterilerin sipariş verebilmesi ve butik sahibinin ürün ve siparişleri kendi paneli üzerinden yönetebilmesi.

## Özellikler

- Kategorilere göre ürün vitrini (giyim, çanta, ayakkabı), çoklu açıdan ürün fotoğrafları
- Renk ve numara (beden) bazlı stok takibi
- Sepet ve sipariş oluşturma, sipariş numarası ile sipariş takibi
- Üyelik sistemi (üye ol / giriş yap), parolalar hash'lenerek saklanır
- Ürün yönetim paneli: ürün ekleme, listeleme, düzenleme, silme (CRUD)
- Sipariş yönetim paneli: siparişleri listeleme, detay görüntüleme, durum ve kargo bilgisi güncelleme
- Form doğrulama (validation) ve CSRF koruması
- Mobil uyumlu (responsive) arayüz

## Teknoloji

- ASP.NET Core MVC (C#)
- Entity Framework Core + SQLite (Migrations ile veritabanı şeması)
- HTML, CSS, JavaScript, Bootstrap
- Yayın: runasp.net

## Proje Yapısı

- `Controllers/` : Ana sayfa, ürünler, siparişler ve üyelik akışları
- `Models/` : Veri modelleri ve DbContext
- `Services/` : Üyelik ve sipariş yönetimi servisleri
- `Views/` : Razor görünümleri
- `Migrations/` : Veritabanı şeması
- `wwwroot/` : CSS, JS ve görseller

## Yerelde Çalıştırma

1. .NET SDK kurulu olmalıdır.
2. Repoyu klonla: `git clone https://github.com/baharkoc34/luzde-boutique.git`
3. Proje klasöründe çalıştır: `dotnet run`
4. Veritabanı şeması için gerekirse: `dotnet ef database update`

Gizli bilgiler (yönetici parolası özeti vb.) repoda tutulmaz, ortam değişkeni veya `dotnet user-secrets` ile verilir. Veritabanı dosyaları (`*.db`) müşteri verisi içerdiği için repoya eklenmemiştir. Ürün fotoğrafları da boyut nedeniyle repoda yoktur.

## Yapay Zekâ Kullanımı

Bu projeyi geliştirirken aşağıdaki yapay zekâ araçlarından destek aldım:

- **ChatGPT:** ASP.NET Core MVC proje yapısının oluşturulması, veri tabanı işlemleri, kodların geliştirilmesi, hataların giderilmesi ve tasarımların projeye entegre edilmesi için kullandım.
- **Claude:** Alternatif web tasarımlarının değerlendirilmesi, GitHub'a yükleme süreci, Git kurulumu, .gitignore dosyasının hazırlanması, gizli bilgilerin ve müşteri verilerinin kontrol edilmesi ve README dosyasının hazırlanması için kullandım.
- **Gemini:** Ana sayfa tasarımı, renk uyumu, 3D vitrin görünümü, logo yerleşimi ve koleksiyon alanlarının tasarlanması için kullandım.
- **Z.ai:** Web sitesinin arayüz tasarımı, alternatif tasarımların oluşturulması ve görsel açıdan geliştirilmesi için kullandım.
- **Lovable:** Web sitesinin sayfa tasarımlarının oluşturulması, kullanıcı arayüzünün geliştirilmesi ve modern tasarım alternatiflerinin hazırlanması için kullandım.

Yapay zekâ araçlarından aldığım kod ve tasarım önerilerini inceleyerek projemin ihtiyaçlarına göre düzenledim ve projeme uyarladım. Projede kullanılan kodların nasıl çalıştığını açıklayabilirim.

## Brief Kanıtı

Müşteri brief'i ve görüşme kanıtı sunum sırasında gösterilecektir.