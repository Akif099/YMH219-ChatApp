using System.Net.Sockets;
using ChatOrtak;

namespace ChatSunucu
{
    public partial class Form1 : Form
    {
        private readonly SohbetSunucusu sunucu = new SohbetSunucusu();

        public Form1()
        {
            InitializeComponent();

            // Sunucu sınıfı olaylarla haber verir; form bu olaylara abone olur
            sunucu.Log += LogEkle;
            sunucu.IstemcilerDegisti += IstemcileriGoster;

            btnBaslat.Click += btnBaslat_Click;
            btnDurdur.Click += btnDurdur_Click;
            btnLogKaydet.Click += btnLogKaydet_Click;
            FormClosing += (s, e) => sunucu.Durdur();

            DurumuGuncelle();
        }

        private void btnBaslat_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text, out int port) || port < 1024 || port > 65535)
            {
                MessageBox.Show("Geçerli bir port girin (1024 - 65535).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                sunucu.Baslat(port);
            }
            catch (SocketException ex)
            {
                // En sık sebep: port başka bir program tarafından kullanılıyor
                MessageBox.Show($"Sunucu başlatılamadı. Port kullanımda olabilir.\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DurumuGuncelle();
        }

        private void btnDurdur_Click(object? sender, EventArgs e)
        {
            sunucu.Durdur();
            DurumuGuncelle();
        }

        private void btnLogKaydet_Click(object? sender, EventArgs e)
        {
            if (lstLog.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Metin dosyası (*.txt)|*.txt";
            dialog.FileName = $"sunucu_gunlugu_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                File.WriteAllLines(dialog.FileName, lstLog.Items.Cast<object>().Select(o => o.ToString() ?? ""));
                MessageBox.Show("Günlük kaydedildi.", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya kaydedilemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Olaylar ağ işlemlerinden gelir; arayüz yalnızca kendi iş parçacığından (UI thread) güncellenebilir.
        // InvokeRequired: "başka bir iş parçacığındayım" demek; öyleyse işi UI thread'e gönderiyoruz.
        private void UIdeCalistir(Action islem)
        {
            if (IsDisposed)
                return;
            if (InvokeRequired)
                BeginInvoke(islem);
            else
                islem();
        }

        private void LogEkle(string metin)
        {
            UIdeCalistir(() =>
            {
                lstLog.Items.Add($"[{DateTime.Now:HH:mm:ss}] {metin}");
                lstLog.TopIndex = lstLog.Items.Count - 1;
            });
        }

        private void IstemcileriGoster()
        {
            UIdeCalistir(() =>
            {
                lstIstemciler.Items.Clear();
                foreach (BagliIstemci i in sunucu.Istemciler)
                    lstIstemciler.Items.Add(i);   // ToString(): "ad · adres · bağlanma saati"
                lblIstemciler.Text = $"Bağlı istemciler ({lstIstemciler.Items.Count})";
            });
        }

        private void DurumuGuncelle()
        {
            bool acik = sunucu.Calisiyor;
            btnBaslat.Enabled = !acik;
            btnDurdur.Enabled = acik;
            txtPort.Enabled = !acik;
            lblDurum.Text = acik ? $"● Sunucu çalışıyor (port {txtPort.Text})" : "● Sunucu kapalı";
            lblDurum.ForeColor = acik ? Color.ForestGreen : Color.Firebrick;
        }
    }
}
