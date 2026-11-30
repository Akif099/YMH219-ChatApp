# YMH219 - İstemci-Sunucu Chat Uygulaması

TCP/IP üzerinden çalışan, Windows Forms ile geliştirilmiş bir sohbet sistemi. Bir **sunucu** uygulaması bağlantıları kabul eder ve mesajları dağıtır; birden fazla **istemci** uygulaması kullanıcı adıyla bağlanıp genel veya özel mesaj gönderebilir. Aynı bilgisayarda veya aynı yerel ağda çalışır.

## Kullanılan Teknolojiler

- C# / .NET 10, Windows Forms
- `System.Net.Sockets`: `TcpListener` (sunucu), `TcpClient` (istemci), `NetworkStream`
- `StreamReader` / `StreamWriter`: mesajlar satır satır okunur/yazılır
- `async` / `await`: ağ işlemleri sırasında arayüz donmaz
- `System.Text.Json`: mesajlar JSON olarak gönderilir
- Ek NuGet paketi kullanılmamıştır.

## Proje Yapısı

Çözüm (`ChatApp.slnx`) üç projeden oluşur:

| Proje | Türü | Görevi |
|---|---|---|
| `ChatOrtak` | Sınıf kütüphanesi | Ağ mantığı ve mesaj protokolü; arayüzden bağımsız. Sunucu ve istemci bunu kullanır. |
| `ChatSunucu` | Windows Forms | Sunucuyu başlatır/durdurur, bağlı istemcileri ve olay günlüğünü gösterir. |
| `ChatIstemci` | Windows Forms | Sunucuya bağlanır, mesaj gönderir/alır. |

### Sınıflar (`ChatOrtak`)

| Sınıf | Görevi |
|---|---|
| `Mesaj`, `MesajTuru` | Gidip gelen her şey bir `Mesaj` nesnesidir (tür, gönderen, alıcı, içerik, zaman). JSON'a çevrilip tek satır olarak gönderilir. |
| `BaglantiKanali` | Bir TCP bağlantısı üzerinden `Mesaj` gönderip alır. Aynı anda iki yerden yazılırsa satırlar karışmasın diye kilit (`SemaphoreSlim`) kullanır. |
| `SohbetSunucusu` | `TcpListener` ile bağlantıları kabul eder; giriş kontrolü, mesaj dağıtımı, özel mesaj ve kullanıcı listesi. Formu olaylarla (`event`) haberdar eder. |
| `BagliIstemci` | Sunucuya bağlı bir istemcinin kullanıcı adı, adresi ve bağlanma zamanı. |
| `SohbetIstemcisi` | `TcpClient` ile bağlanır, giriş yapar, mesaj gönderir; gelen mesajları ve bağlantı kopmasını olaylarla bildirir. |

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```
   git clone https://github.com/Akif099/YMH219-ChatApp.git
   ```
2. `ChatApp.slnx` dosyasını **Visual Studio 2022 veya üzeri** ile açın (.NET 10 SDK gereklidir).
3. Önce **ChatSunucu**'yu çalıştırın ve **Sunucuyu Başlat**'a basın (varsayılan port: 5000).
4. **ChatIstemci**'yi bir veya daha fazla kez çalıştırın (Solution Explorer'da projeye sağ tık → *Debug → Start New Instance*). Her istemcide farklı bir kullanıcı adı yazıp **Bağlan**'a basın.
   - Aynı bilgisayarda sunucu adresi: `127.0.0.1`
   - Yerel ağdaki başka bir bilgisayardan: sunucu bilgisayarının IP adresi (Windows Güvenlik Duvarı'nın izin vermesi gerekebilir).

## Özellikler

**Sunucu**
- Port seçerek başlatma / durdurma, çalışma durumu göstergesi.
- **Bağlı istemciler listesi:** kullanıcı adı, IP:port ve bağlanma saati.
- **Olay günlüğü:** bağlanma, ayrılma, genel ve özel mesajlar, reddedilen girişler. Günlük `.txt` olarak kaydedilebilir.
- Giriş kontrolü: boş, 20 karakterden uzun veya **zaten kullanılan** kullanıcı adları reddedilir.
- Mesajın gönderen adı ve zamanı sunucu tarafından belirlenir (istemci başkasıymış gibi mesaj gönderemez).

**İstemci**
- Sunucu adresi, port ve kullanıcı adıyla **Bağlan** / **Bağlantıyı Kes**, bağlantı durumu göstergesi.
- Gönderilen ve alınan mesajlar **saat bilgisiyle** gösterilir; katılma/ayrılma bildirimleri.
- **Çevrimiçi kullanıcılar** listesi; listeden bir kişi seçilerek **özel mesaj** gönderilebilir (yalnızca gönderen ve alıcı görür).
- Enter ile mesaj gönderme, sohbet geçmişini `.txt` olarak kaydetme.

**Hata yönetimi**
- Sunucu kapalıysa veya adres yanlışsa istemci 5 saniye içinde vazgeçer ve açıklayıcı bir mesaj gösterir; uygulama kapanmaz.
- Sunucu kapanırsa ya da bağlantı koparsa istemci bunu fark eder ve kullanıcıya bildirir.
- Port kullanımdaysa sunucu başlatılamaz ve kullanıcı bilgilendirilir.
- Bir istemcinin bağlantısı koparsa diğer istemciler etkilenmez; sunucu onu listeden çıkarır.
- Ağ olayları arka plan iş parçacıklarından gelebildiği için arayüz güncellemeleri `Invoke` ile UI iş parçacığına aktarılır.

## Ekran Görüntüleri

**Sunucu ve üç istemci (genel mesajlar ve akif → ezgi özel mesajı; ayşe özel mesajı görmüyor):**

![Sunucu ve istemciler](screenshots/1-sunucu-ve-istemciler.png)

**Sunucu: bağlı istemciler ve olay günlüğü:**

![Sunucu](screenshots/2-sunucu.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Mesajlar şifrelenmeden (düz JSON) gönderilir; yalnızca güvenilir yerel ağda kullanılmalıdır.
- Kullanıcı doğrulaması (şifre) yoktur; yalnızca kullanıcı adı kontrol edilir.
- Tek bir ortak sohbet odası vardır; birden fazla oda desteklenmez.
- Sunucu kapatılınca mesaj geçmişi saklanmaz (istenirse günlük `.txt` olarak kaydedilebilir).

## Geliştirici

- **Ad Soyad:** Ahmet Akif Yılmaz
- **Öğrenci No:** 250542011
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
