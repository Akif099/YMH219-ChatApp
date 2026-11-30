using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChatOrtak
{
    public enum MesajTuru
    {
        Giris,              // istemci -> sunucu: "bu kullanıcı adıyla katılmak istiyorum"
        GirisKabul,         // sunucu -> istemci
        GirisRed,           // sunucu -> istemci (ör. kullanıcı adı alınmış)
        Genel,              // herkese giden mesaj
        Ozel,               // tek bir kullanıcıya giden mesaj
        KullaniciListesi,   // sunucu -> istemci: çevrimiçi kullanıcılar (Icerik'te satır satır)
        Sistem              // sunucu -> istemci: "X katıldı" gibi bilgi mesajları
    }

    // Sunucu ile istemci arasında gidip gelen her şey bir Mesaj nesnesidir.
    // Ağ üzerinden JSON'a çevrilip TEK SATIR olarak gönderilir (satır sonu = mesaj sonu).
    public class Mesaj
    {
        public MesajTuru Tur { get; set; }
        public string Gonderen { get; set; } = "";
        public string? Alici { get; set; }
        public string Icerik { get; set; } = "";
        public DateTime Zaman { get; set; } = DateTime.Now;

        private static readonly JsonSerializerOptions ayarlar = new JsonSerializerOptions
        {
            Converters = { new JsonStringEnumConverter() },
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        // JsonSerializer çıktısı satır sonu içermez (içerikteki \n, "\n" olarak kaçırılır),
        // bu yüzden her mesaj ağda güvenle tek satır olur.
        public string JsonaCevir() => JsonSerializer.Serialize(this, ayarlar);

        public static Mesaj JsondanOku(string satir)
        {
            return JsonSerializer.Deserialize<Mesaj>(satir, ayarlar)
                   ?? throw new InvalidDataException("Boş mesaj alındı.");
        }

        public static Mesaj Sistem(string icerik) =>
            new Mesaj { Tur = MesajTuru.Sistem, Gonderen = "Sunucu", Icerik = icerik };
    }
}
