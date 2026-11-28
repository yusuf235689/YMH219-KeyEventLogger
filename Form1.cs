using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    public partial class Form1 : Form
    {
        // Programın durumunu ve istatistiklerini tutan değişkenler
        private bool kayitAktifMi = false;
        private int toplamTusSayisi = 0;
        private Dictionary<string, int> tusSayaci = new Dictionary<string, int>();

        public Form1()
        {
            InitializeComponent();

            // Başlangıçta kayıt kapalı olduğu için Durdur butonu pasif gelsin diye değeri False olarak ayarlıyoruz.

            btnDurdur.Enabled = false;
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            kayitAktifMi = true;
            lblDurum.Text = "Durum: Kayıt Açık";
            lblDurum.ForeColor = Color.DarkGreen;

            btnBaslat.Enabled = false;
            btnDurdur.Enabled = true;

            // Space veya Enter tuşunun butonları tekrar tetiklemesini önler
            this.ActiveControl = null;
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            kayitAktifMi = false;
            lblDurum.Text = "Durum: Kayıt Kapalı";
            lblDurum.ForeColor = Color.DarkRed;

            btnBaslat.Enabled = true;
            btnDurdur.Enabled = false;
          
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Kayıt kapalıysa hiçbir işlem yapma
            if (!kayitAktifMi)
                return;

            // Basılan tuşun adını ve o anki saati al
            string tusAdi = e.KeyCode.ToString();
            string zaman = DateTime.Now.ToString("HH:mm:ss");

            // ListBox'a formatlı şekilde ekle ve en son satıra kaydır
            lstKayitlar.Items.Add($"[{zaman}] Basılan Tuş: {tusAdi}");
            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;

            // Toplam sayacı ve tuş bazlı sayacı güncelle
            toplamTusSayisi++;
            if (tusSayaci.ContainsKey(tusAdi))
                tusSayaci[tusAdi]++;
            else
                tusSayaci[tusAdi] = 1;

            IstatistikGuncelle();
        }

        private void IstatistikGuncelle()
        {
            if (tusSayaci.Count == 0)
            {
                lblIstatistik.Text = "Toplam Tuş: 0 | En Sık: -";
                return;
            }

            // Sözlükteki en yüksek sayıya sahip tuşu bul
            var enSikTus = tusSayaci.OrderByDescending(x => x.Value).First();
            lblIstatistik.Text = $"Toplam Tuş: {toplamTusSayisi} | En Sık: {enSikTus.Key} ({enSikTus.Value} kez)";
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            lstKayitlar.Items.Clear();
            tusSayaci.Clear();
            toplamTusSayisi = 0;
            IstatistikGuncelle();
            this.ActiveControl = null;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (lstKayitlar.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek herhangi bir tuş kaydı bulunmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.Title = "Tuş Kayıtlarını Dışa Aktar";
                sfd.FileName = $"KeyLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    List<string> satirlar = new List<string>
                    {
                        "=== YMH219 KEY EVENT LOGGER RAPORU ===",
                        $"Oluşturulma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm:ss}",
                        lblIstatistik.Text,
                        "======================================",
                        ""
                    };

                    foreach (var item in lstKayitlar.Items)
                    {
                        satirlar.Add(item.ToString());
                    }

                    File.WriteAllLines(sfd.FileName, satirlar);
                    MessageBox.Show("Kayıtlar başarıyla .txt dosyasına aktarıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            this.ActiveControl = null;
        }
    }
}

