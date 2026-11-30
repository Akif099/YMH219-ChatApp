using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace ChatOrtak
{
    // Bir TCP bağlantısı üzerinden Mesaj gönderip almayı kolaylaştırır.
    // StreamReader/StreamWriter ile satır satır okur/yazar.
    public class BaglantiKanali : IDisposable
    {
        private readonly TcpClient tcp;
        private readonly StreamReader okuyucu;
        private readonly StreamWriter yazici;

        // Aynı anda iki yerden yazılırsa satırlar birbirine karışmasın diye kilit
        private readonly SemaphoreSlim yazmaKilidi = new SemaphoreSlim(1, 1);

        public string UzakAdres { get; }

        public BaglantiKanali(TcpClient tcp)
        {
            this.tcp = tcp;
            NetworkStream akis = tcp.GetStream();
            okuyucu = new StreamReader(akis, new UTF8Encoding(false));
            yazici = new StreamWriter(akis, new UTF8Encoding(false)) { AutoFlush = true };
            UzakAdres = tcp.Client.RemoteEndPoint?.ToString() ?? "?";
        }

        public async Task GonderAsync(Mesaj mesaj)
        {
            await yazmaKilidi.WaitAsync();
            try
            {
                await yazici.WriteLineAsync(mesaj.JsonaCevir());
            }
            finally
            {
                yazmaKilidi.Release();
            }
        }

        // Sıradaki mesajı bekler. Karşı taraf bağlantıyı kapattıysa null döner.
        // Bozuk (JSON olmayan) satırlar atlanır.
        public async Task<Mesaj?> AlAsync()
        {
            while (true)
            {
                string? satir = await okuyucu.ReadLineAsync();
                if (satir == null)
                    return null;

                try
                {
                    return Mesaj.JsondanOku(satir);
                }
                catch (Exception ex) when (ex is JsonException || ex is InvalidDataException)
                {
                    // geçersiz satır: yok say, sonrakini oku
                }
            }
        }

        public void Dispose()
        {
            try { tcp.Close(); } catch { /* zaten kapalı olabilir */ }
            okuyucu.Dispose();
            try { yazici.Dispose(); } catch { /* akış kapalıysa flush hata verebilir */ }
            yazmaKilidi.Dispose();
        }
    }
}
