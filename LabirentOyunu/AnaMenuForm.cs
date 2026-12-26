using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LabirentOyunu
{
    public partial class AnaMenuForm : Form
    {
        // Giriş formundan gelen bilgiler
        private readonly int kullaniciId;
        private readonly string kullaniciAdi;

        // Giriş formu bunu okuyup programı tamamen kapatır
        public bool CikisIstendi { get; private set; }

        // Dosyalama: her oyunun özeti bu metin dosyasına eklenir
        private readonly string gecmisDosyasi = Path.Combine(AppContext.BaseDirectory, "oyun_gecmisi.txt");

        public AnaMenuForm(int kullaniciId, string kullaniciAdi)
        {
            InitializeComponent();

            this.kullaniciId = kullaniciId;
            this.kullaniciAdi = kullaniciAdi;

            Text = "Karanlık Labirent - Ana Menü";
            StartPosition = FormStartPosition.CenterScreen;
            lblHosgeldin.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblHosgeldin.Text = "Hoş geldin, " + kullaniciAdi + "!";
            lblRekor.Font = new Font("Segoe UI", 11);

            MenuyuOlustur();
            RekorlariGoster();
        }

        // Menü öğelerini kodla oluşturuyoruz
        private void MenuyuOlustur()
        {
            ToolStripMenuItem oyunMenusu = new ToolStripMenuItem("Oyun");
            ToolStripMenuItem seviye1 = new ToolStripMenuItem("Seviye 1 (Kolay)");
            ToolStripMenuItem seviye2 = new ToolStripMenuItem("Seviye 2 (Orta)");
            ToolStripMenuItem seviye3 = new ToolStripMenuItem("Seviye 3 (Zor)");
            ToolStripMenuItem oturumuKapat = new ToolStripMenuItem("Oturumu Kapat");
            ToolStripMenuItem cikis = new ToolStripMenuItem("Çıkış");

            seviye1.Click += (s, e) => SeviyeBaslat(1);
            seviye2.Click += (s, e) => SeviyeBaslat(2);
            seviye3.Click += (s, e) => SeviyeBaslat(3);
            oturumuKapat.Click += (s, e) => Close();
            cikis.Click += (s, e) => { CikisIstendi = true; Close(); };

            oyunMenusu.DropDownItems.Add(seviye1);
            oyunMenusu.DropDownItems.Add(seviye2);
            oyunMenusu.DropDownItems.Add(seviye3);
            oyunMenusu.DropDownItems.Add(new ToolStripSeparator());
            oyunMenusu.DropDownItems.Add(oturumuKapat);
            oyunMenusu.DropDownItems.Add(cikis);

            ToolStripMenuItem skorMenusu = new ToolStripMenuItem("Skorlar");
            ToolStripMenuItem skorlarim = new ToolStripMenuItem("Skorlarım ve Grafik");
            ToolStripMenuItem gecmis = new ToolStripMenuItem("Oyun Geçmişi (Dosyadan Oku)");
            skorlarim.Click += (s, e) => SkorlariAc();
            gecmis.Click += (s, e) => GecmisiGoster();
            skorMenusu.DropDownItems.Add(skorlarim);
            skorMenusu.DropDownItems.Add(gecmis);

            ToolStripMenuItem yardimMenusu = new ToolStripMenuItem("Yardım");
            ToolStripMenuItem nasilOynanir = new ToolStripMenuItem("Nasıl Oynanır?");
            nasilOynanir.Click += (s, e) => NasilOynanir();
            yardimMenusu.DropDownItems.Add(nasilOynanir);

            menuStrip1.Items.Clear();
            menuStrip1.Items.Add(oyunMenusu);
            menuStrip1.Items.Add(skorMenusu);
            menuStrip1.Items.Add(yardimMenusu);
        }

        private void SeviyeBaslat(int seviye)
        {
            Hide();

            // FORMLAR ARASI VERİ: kullanıcı adı ve seviye Oyun formuna gönderiliyor
            using (OyunForm oyun = new OyunForm(kullaniciAdi, seviye))
            {
                oyun.ShowDialog();

                // FORMLAR ARASI VERİ: Oyun formundan puan, süre ve sonuç geri okunuyor
                if (oyun.OyunBitti)
                {
                    Veritabani.SkorKaydet(kullaniciId, seviye, oyun.ToplamPuan, oyun.GecenSure, oyun.Sonuc);

                    string satir = DateTime.Now.ToString("yyyy-MM-dd HH:mm") + " | " + kullaniciAdi +
                                   " | Seviye " + seviye + " | " + oyun.Sonuc +
                                   " | " + oyun.ToplamPuan + " puan | " + oyun.GecenSure + " sn";
                    File.AppendAllText(gecmisDosyasi, satir + Environment.NewLine);
                }
            }

            RekorlariGoster();
            Show();
        }

        private void RekorlariGoster()
        {
            lblRekor.Text = "En yüksek puanların:" + Environment.NewLine +
                            "Seviye 1: " + Veritabani.EnYuksekPuan(kullaniciId, 1) + Environment.NewLine +
                            "Seviye 2: " + Veritabani.EnYuksekPuan(kullaniciId, 2) + Environment.NewLine +
                            "Seviye 3: " + Veritabani.EnYuksekPuan(kullaniciId, 3) + Environment.NewLine +
                            Environment.NewLine +
                            "Oynamak için üstteki menüden Oyun > Seviye seç.";
        }

        private void SkorlariAc()
        {
            // FORMLAR ARASI VERİ: kullanıcı bilgileri Skorlar formuna gönderiliyor
            using (SkorlarForm skorlar = new SkorlarForm(kullaniciId, kullaniciAdi))
            {
                skorlar.ShowDialog();
            }
        }

        // Dosyadan okuma: oyun_gecmisi.txt dosyasının son 15 satırı gösterilir
        private void GecmisiGoster()
        {
            if (!File.Exists(gecmisDosyasi))
            {
                MessageBox.Show("Henüz kaydedilmiş bir oyun geçmişi yok.", "Oyun Geçmişi");
                return;
            }

            string[] satirlar = File.ReadAllLines(gecmisDosyasi);
            string[] sonSatirlar = satirlar.Skip(Math.Max(0, satirlar.Length - 15)).ToArray();
            MessageBox.Show(string.Join(Environment.NewLine, sonSatirlar), "Oyun Geçmişi (son 15 oyun)");
        }

        private void NasilOynanir()
        {
            MessageBox.Show(
                "Amaç: Karanlık labirentte sağ alttaki yeşil ÇIKIŞ'a ulaşmak.\n\n" +
                "• Yön tuşları veya W A S D ile hareket et.\n" +
                "• Sadece etrafındaki kare alanı görebilirsin, bu alan zamanla küçülür.\n" +
                "• Sarı FENER: görüş alanını büyütür, +10 puan.\n" +
                "• Turuncu HAZİNE: +50 puan.\n" +
                "• Kırmızı VİRÜS: çarparsan 1 can gider. 5 canın var.\n" +
                "• Ne kadar hızlı çıkarsan fener puanların o kadar büyük bir çarpanla çarpılır.\n" +
                "• Seviye arttıkça görüş daha hızlı kapanır ve virüsler hızlanır.\n" +
                "• ESC ile oyundan çıkabilirsin (puan kaydedilmez).",
                "Nasıl Oynanır?", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}