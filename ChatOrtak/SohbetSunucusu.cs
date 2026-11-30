using System.Net;
using System.Net.Sockets;

namespace ChatOrtak
{
    // Sunucuya bağlı bir istemcinin temel bilgileri
    public class BagliIstemci
    {
        public string KullaniciAdi { get; }
        public string Adres { get; }
        public DateTime BaglanmaZamani { get; } = DateTime.Now;
        internal BaglantiKanali Kanal { get; }

        internal BagliIstemci(string kullaniciAdi, BaglantiKanali kanal)
        {
            KullaniciAdi = kullaniciAdi;
            Kanal = kanal;
            Adres = kanal.UzakAdres;
        }

        public override string ToString() =>
            $"{KullaniciAdi}  ·  {Adres}  ·  {BaglanmaZamani:HH:mm:ss}";
    }

    // TcpListener ile gelen bağlantıları kabul eder ve mesajları istemciler arasında dağıtır.
    // Arayüzden bağımsızdır; olaylar (event) ile formu haberdar eder.
    public class SohbetSunucusu
    {
        private TcpListener? dinleyici;
        private readonly List<BagliIstemci> istemciler = new List<BagliIstemci>();

        // Birden fazla bağlantı listeye aynı anda erişebilir; kilit ile sırayla erişilir
        private readonly object kilit = new object();

        public event Action<string>? Log;
        public event Action? IstemcilerDegisti;

        public bool Calisiyor => dinleyici != null;

        // Listenin o anki bir kopyası (dışarıdan değiştirilemesin)
        public IReadOnlyList<BagliIstemci> Istemciler
        {
            get { lock (kilit) return istemciler.ToList(); }
        }

        public void Baslat(int port)
        {
            if (Calisiyor)
                return;

            dinleyici = new TcpListener(IPAddress.Any, port);   // Any: aynı ağdaki diğer bilgisayarlar da bağlanabilir
            dinleyici.Start();                                   // port kullanımdaysa SocketException fırlatır
            Log?.Invoke($"Sunucu {port} portunda dinliyor.");
            _ = KabulDongusuAsync(dinleyici);                    // arka planda bağlantı beklemeye başla
        }

        public void Durdur()
        {
            if (dinleyici == null)
                return;

            // Önce null yap, sonra durdur: bekleyen Accept hatası "normal kapanış" olarak anlaşılsın
            TcpListener d = dinleyici;
            dinleyici = null;
            d.Stop();

            foreach (BagliIstemci i in Istemciler)
                i.Kanal.Dispose();
            lock (kilit)
                istemciler.Clear();

            IstemcilerDegisti?.Invoke();
            Log?.Invoke("Sunucu durduruldu.");
        }

        private async Task KabulDongusuAsync(TcpListener d)
        {
            try
            {
                while (true)
                {
                    TcpClient tcp = await d.AcceptTcpClientAsync();
                    _ = IstemciyleKonusAsync(new BaglantiKanali(tcp));
                }
            }
            catch (Exception) when (dinleyici == null)
            {
                // Durdur() çağrıldı; Stop() bekleyen Accept'i hatayla sonlandırır, bu normal
            }
            catch (Exception ex)
            {
                Log?.Invoke($"Bağlantı kabul hatası: {ex.Message}");
            }
        }

        // Tek bir istemcinin tüm yaşam döngüsü: giriş -> mesajlaşma -> ayrılma
        private async Task IstemciyleKonusAsync(BaglantiKanali kanal)
        {
            BagliIstemci? istemci = null;
            try
            {
                // 1) İlk mesaj Giris olmalı
                Mesaj? giris = await kanal.AlAsync();
                if (giris == null || giris.Tur != MesajTuru.Giris)
                {
                    kanal.Dispose();
                    return;
                }

                string ad = giris.Gonderen.Trim();
                string? hata = null;
                lock (kilit)
                {
                    hata = ad.Length == 0 ? "Kullanıcı adı boş olamaz."
                        : ad.Length > 20 ? "Kullanıcı adı en fazla 20 karakter olabilir."
                        : istemciler.Any(i => i.KullaniciAdi.Equals(ad, StringComparison.OrdinalIgnoreCase))
                            ? $"\"{ad}\" kullanıcı adı zaten kullanımda."
                        : null;

                    // Kontrol ve ekleme aynı kilit içinde: aynı adla iki kişi aynı anda giremesin
                    if (hata == null)
                    {
                        istemci = new BagliIstemci(ad, kanal);
                        istemciler.Add(istemci);
                    }
                }

                if (hata != null || istemci == null)
                {
                    await kanal.GonderAsync(new Mesaj { Tur = MesajTuru.GirisRed, Gonderen = "Sunucu", Icerik = hata ?? "Giriş başarısız." });
                    Log?.Invoke($"Giriş reddedildi ({kanal.UzakAdres}): {hata}");
                    kanal.Dispose();
                    return;
                }

                await kanal.GonderAsync(new Mesaj { Tur = MesajTuru.GirisKabul, Gonderen = "Sunucu", Icerik = ad });

                Log?.Invoke($"{ad} bağlandı ({kanal.UzakAdres}).");
                IstemcilerDegisti?.Invoke();
                await HerkeseGonderAsync(Mesaj.Sistem($"{ad} sohbete katıldı."));
                await KullaniciListesiniGonderAsync();

                // 2) Mesajlaşma döngüsü
                while (true)
                {
                    Mesaj? mesaj = await kanal.AlAsync();
                    if (mesaj == null)
                        break;   // istemci bağlantıyı kapattı

                    // Gönderen ve zaman bilgisini sunucu belirler (istemci başkası gibi davranamasın)
                    mesaj.Gonderen = ad;
                    mesaj.Zaman = DateTime.Now;

                    if (mesaj.Tur == MesajTuru.Genel)
                    {
                        Log?.Invoke($"{ad}: {mesaj.Icerik}");
                        await HerkeseGonderAsync(mesaj);
                    }
                    else if (mesaj.Tur == MesajTuru.Ozel)
                    {
                        await OzelGonderAsync(istemci, mesaj);
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is SocketException || ex is ObjectDisposedException)
            {
                // bağlantı beklenmedik şekilde koptu (ör. istemci penceresi kapatıldı)
            }
            finally
            {
                bool cikarildi = false;
                if (istemci != null)
                    lock (kilit)
                        cikarildi = istemciler.Remove(istemci);

                if (istemci != null && cikarildi)
                {
                    istemci.Kanal.Dispose();
                    Log?.Invoke($"{istemci.KullaniciAdi} ayrıldı.");
                    IstemcilerDegisti?.Invoke();
                    await HerkeseGonderAsync(Mesaj.Sistem($"{istemci.KullaniciAdi} sohbetten ayrıldı."));
                    await KullaniciListesiniGonderAsync();
                }
            }
        }

        private async Task OzelGonderAsync(BagliIstemci gonderen, Mesaj mesaj)
        {
            BagliIstemci? alici = Istemciler.FirstOrDefault(
                i => i.KullaniciAdi.Equals(mesaj.Alici, StringComparison.OrdinalIgnoreCase));

            if (alici == null)
            {
                await GuvenliGonderAsync(gonderen, Mesaj.Sistem($"\"{mesaj.Alici}\" adlı kullanıcı bulunamadı."));
                return;
            }

            mesaj.Alici = alici.KullaniciAdi;
            Log?.Invoke($"(Özel) {gonderen.KullaniciAdi} → {alici.KullaniciAdi}: {mesaj.Icerik}");
            await GuvenliGonderAsync(alici, mesaj);
            if (alici != gonderen)
                await GuvenliGonderAsync(gonderen, mesaj);   // gönderen de kendi mesajını görsün
        }

        private async Task HerkeseGonderAsync(Mesaj mesaj)
        {
            foreach (BagliIstemci i in Istemciler)
                await GuvenliGonderAsync(i, mesaj);
        }

        private async Task KullaniciListesiniGonderAsync()
        {
            string liste = string.Join("\n", Istemciler.Select(i => i.KullaniciAdi));
            await HerkeseGonderAsync(new Mesaj { Tur = MesajTuru.KullaniciListesi, Gonderen = "Sunucu", Icerik = liste });
        }

        // Bir istemciye gönderirken hata olursa (bağlantısı kopmuşsa) diğerlerini etkilemesin
        private static async Task GuvenliGonderAsync(BagliIstemci istemci, Mesaj mesaj)
        {
            try
            {
                await istemci.Kanal.GonderAsync(mesaj);
            }
            catch (Exception)
            {
                // Bu istemcinin kendi döngüsü kopmayı fark edip onu listeden çıkaracak
            }
        }
    }
}
