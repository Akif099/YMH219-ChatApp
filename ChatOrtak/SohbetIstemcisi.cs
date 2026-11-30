using System.Net.Sockets;

namespace ChatOrtak
{
    // Sunucuya TcpClient ile bağlanır, mesaj gönderir ve gelen mesajları olay (event) ile bildirir.
    // Arayüzden bağımsızdır.
    public class SohbetIstemcisi
    {
        private BaglantiKanali? kanal;
        private bool bilerekKapatildi;

        public event Action<Mesaj>? MesajAlindi;
        public event Action<string>? BaglantiKoptu;

        public bool Bagli => kanal != null;
        public string KullaniciAdi { get; private set; } = "";

        // Bağlanır ve kullanıcı adıyla giriş yapar. Başarısız olursa açıklayıcı bir hata fırlatır.
        public async Task BaglanAsync(string sunucu, int port, string kullaniciAdi)
        {
            if (Bagli)
                throw new InvalidOperationException("Zaten bağlısınız.");

            TcpClient tcp = new TcpClient();
            try
            {
                // 5 saniyede bağlanamazsa vazgeç (sunucu kapalıysa sonsuza kadar beklemesin)
                using CancellationTokenSource zamanAsimi = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                await tcp.ConnectAsync(sunucu, port, zamanAsimi.Token);
            }
            catch (OperationCanceledException)
            {
                tcp.Dispose();
                throw new TimeoutException($"{sunucu}:{port} adresine 5 saniye içinde bağlanılamadı.");
            }
            catch (SocketException ex)
            {
                tcp.Dispose();
                throw new IOException($"Sunucuya bağlanılamadı ({sunucu}:{port}). Sunucunun çalıştığından emin olun.\n({ex.Message})");
            }

            BaglantiKanali yeniKanal = new BaglantiKanali(tcp);
            await yeniKanal.GonderAsync(new Mesaj { Tur = MesajTuru.Giris, Gonderen = kullaniciAdi });

            Mesaj? cevap = await yeniKanal.AlAsync();
            if (cevap == null || cevap.Tur == MesajTuru.GirisRed)
            {
                yeniKanal.Dispose();
                throw new InvalidOperationException(cevap?.Icerik ?? "Sunucu bağlantıyı kapattı.");
            }

            kanal = yeniKanal;
            KullaniciAdi = cevap.Icerik;
            bilerekKapatildi = false;
            _ = OkumaDongusuAsync(yeniKanal);
        }

        public async Task GonderAsync(string icerik, string? ozelAlici = null)
        {
            if (kanal == null)
                throw new InvalidOperationException("Sunucuya bağlı değilsiniz.");

            Mesaj mesaj = ozelAlici == null
                ? new Mesaj { Tur = MesajTuru.Genel, Gonderen = KullaniciAdi, Icerik = icerik }
                : new Mesaj { Tur = MesajTuru.Ozel, Gonderen = KullaniciAdi, Alici = ozelAlici, Icerik = icerik };

            await kanal.GonderAsync(mesaj);
        }

        public void BaglantiyiKes()
        {
            bilerekKapatildi = true;
            kanal?.Dispose();
            kanal = null;
        }

        private async Task OkumaDongusuAsync(BaglantiKanali k)
        {
            string sebep = "Sunucu bağlantıyı kapattı.";
            try
            {
                while (true)
                {
                    Mesaj? mesaj = await k.AlAsync();
                    if (mesaj == null)
                        break;
                    MesajAlindi?.Invoke(mesaj);
                }
            }
            catch (Exception ex)
            {
                sebep = $"Bağlantı koptu: {ex.Message}";
            }

            if (kanal == k)
            {
                kanal.Dispose();
                kanal = null;
            }

            // Kullanıcı "Bağlantıyı Kes"e bastıysa hata olarak bildirme
            if (!bilerekKapatildi)
                BaglantiKoptu?.Invoke(sebep);
        }
    }
}
