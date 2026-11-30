using ChatOrtak;

namespace ChatIstemci
{
    public partial class Form1 : Form
    {
        private const string HerkesSecenegi = "(Herkes)";

        private readonly SohbetIstemcisi istemci = new SohbetIstemcisi();

        public Form1()
        {
            InitializeComponent();

            istemci.MesajAlindi += MesajAlindi;
            istemci.BaglantiKoptu += BaglantiKoptu;

            btnBaglan.Click += btnBaglan_Click;
            btnKes.Click += btnKes_Click;
            btnGonder.Click += btnGonder_Click;
            btnGecmisKaydet.Click += btnGecmisKaydet_Click;
            lstKullanicilar.SelectedIndexChanged += (s, e) => AliciyiGoster();
            FormClosing += (s, e) => istemci.BaglantiyiKes();

            DurumuGuncelle();
        }

        // async void: yalnızca olay (event) metotlarında kullanılır.
        // await sırasında arayüz donmaz; bağlantı beklenirken pencere tepki vermeye devam eder.
        private async void btnBaglan_Click(object? sender, EventArgs e)
        {
            string sunucu = txtSunucu.Text.Trim();
            string ad = txtKullaniciAdi.Text.Trim();

            if (ad.Length == 0)
            {
                MessageBox.Show("Bir kullanıcı adı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKullaniciAdi.Focus();
                return;
            }
            if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Geçerli bir port girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnBaglan.Enabled = false;
            lblDurum.Text = "● Bağlanıyor...";
            lblDurum.ForeColor = Color.DarkOrange;

            try
            {
                await istemci.BaglanAsync(sunucu, port, ad);
                MesajEkle($"*** {sunucu}:{port} sunucusuna \"{istemci.KullaniciAdi}\" olarak bağlandınız ***");
                txtMesaj.Focus();
            }
            catch (Exception ex)
            {
                // Bağlantı hataları uygulamayı kapatmaz; kullanıcıya bildirilir
                MessageBox.Show(ex.Message, "Bağlanılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            DurumuGuncelle();
        }

        private void btnKes_Click(object? sender, EventArgs e)
        {
            istemci.BaglantiyiKes();
            MesajEkle("*** Bağlantı kesildi ***");
            KullanicilariGoster("");
            DurumuGuncelle();
        }

        private async void btnGonder_Click(object? sender, EventArgs e)
        {
            string metin = txtMesaj.Text.Trim();
            if (metin.Length == 0 || !istemci.Bagli)
                return;

            string? ozelAlici = SeciliAlici();

            try
            {
                await istemci.GonderAsync(metin, ozelAlici);
                txtMesaj.Clear();
                txtMesaj.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Mesaj gönderilemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGecmisKaydet_Click(object? sender, EventArgs e)
        {
            if (lstMesajlar.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek mesaj yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Metin dosyası (*.txt)|*.txt";
            dialog.FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                File.WriteAllLines(dialog.FileName, lstMesajlar.Items.Cast<object>().Select(o => o.ToString() ?? ""));
                MessageBox.Show("Sohbet geçmişi kaydedildi.", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya kaydedilemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---- Sunucudan gelenler ----

        private void MesajAlindi(Mesaj m)
        {
            UIdeCalistir(() =>
            {
                string saat = m.Zaman.ToString("HH:mm:ss");
                switch (m.Tur)
                {
                    case MesajTuru.Genel:
                        MesajEkle($"[{saat}] {m.Gonderen}: {m.Icerik}");
                        break;
                    case MesajTuru.Ozel:
                        MesajEkle($"[{saat}] (Özel) {m.Gonderen} → {m.Alici}: {m.Icerik}");
                        break;
                    case MesajTuru.Sistem:
                        MesajEkle($"[{saat}] *** {m.Icerik} ***");
                        break;
                    case MesajTuru.KullaniciListesi:
                        KullanicilariGoster(m.Icerik);
                        break;
                }
            });
        }

        private void BaglantiKoptu(string sebep)
        {
            UIdeCalistir(() =>
            {
                MesajEkle($"*** {sebep} ***");
                KullanicilariGoster("");
                DurumuGuncelle();
                MessageBox.Show(sebep, "Bağlantı koptu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });
        }

        // ---- Yardımcılar ----

        // Olaylar ağ tarafındaki bir iş parçacığından gelebilir; arayüzü yalnızca UI thread güncelleyebilir
        private void UIdeCalistir(Action islem)
        {
            if (IsDisposed)
                return;
            if (InvokeRequired)
                BeginInvoke(islem);
            else
                islem();
        }

        private void MesajEkle(string satir)
        {
            lstMesajlar.Items.Add(satir);
            lstMesajlar.TopIndex = lstMesajlar.Items.Count - 1;
        }

        private void KullanicilariGoster(string satirlar)
        {
            string? onceki = SeciliAlici();
            string[] adlar = satirlar.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            lstKullanicilar.BeginUpdate();
            lstKullanicilar.Items.Clear();
            if (adlar.Length > 0)
                lstKullanicilar.Items.Add(HerkesSecenegi);
            foreach (string ad in adlar)
                lstKullanicilar.Items.Add(ad);

            // Daha önce seçili kişi hâlâ çevrimiçiyse seçimi koru
            if (onceki != null && adlar.Contains(onceki))
                lstKullanicilar.SelectedItem = onceki;
            else if (lstKullanicilar.Items.Count > 0)
                lstKullanicilar.SelectedIndex = 0;
            lstKullanicilar.EndUpdate();

            lblKullanicilar.Text = $"Çevrimiçi ({adlar.Length})";
            AliciyiGoster();
        }

        // Listede bir kişi seçiliyse özel mesaj alıcısı odur; "(Herkes)" ya da seçim yoksa null
        private string? SeciliAlici()
        {
            string? secili = lstKullanicilar.SelectedItem as string;
            return secili == null || secili == HerkesSecenegi ? null : secili;
        }

        private void AliciyiGoster()
        {
            string? alici = SeciliAlici();
            lblAlici.Text = alici == null ? "Alıcı: Herkes" : $"Alıcı: {alici} (özel mesaj)";
        }

        private void DurumuGuncelle()
        {
            bool bagli = istemci.Bagli;
            btnBaglan.Enabled = !bagli;
            btnKes.Enabled = bagli;
            btnGonder.Enabled = bagli;
            txtMesaj.Enabled = bagli;
            txtSunucu.Enabled = !bagli;
            txtPort.Enabled = !bagli;
            txtKullaniciAdi.Enabled = !bagli;

            lblDurum.Text = bagli ? $"● Bağlı: {istemci.KullaniciAdi}" : "● Bağlı değil";
            lblDurum.ForeColor = bagli ? Color.ForestGreen : Color.Firebrick;
        }
    }
}
