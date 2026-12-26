using System.Drawing.Drawing2D;

namespace LabirentOyunu
{
    public partial class OyunForm : Form
    {
        // FORMLAR ARASI VERİ: Ana Menü oyun bitince bunları olur
        public int ToplamPuan { get; private set; }
        public int GecenSure { get; private set; }
        public string Sonuc { get; private set; } = "";
        public bool OyunBitti { get; private set; }

        // Sabit ayarlar
        private const int HucreBoyutu = 32;      // bir karenin piksel boyutu
        private const int UstBosluk = 40;        // üstteki bilgi çubuğunun yüksekliği
        private const int FenerPuani = 10;
        private const int HazinePuani = 50;
        private const int MaksimumCan = 5;
        private const double BaslangicGorus = 4.0;
        private const double MaksimumGorus = 7.0;
        private const double MinimumGorus = 1.0;
        private const double FenerGorusArtisi = 1.5;

        // Oyunun durumu
        private readonly string kullaniciAdi;
        private readonly int seviye;
        private char[,] harita = new char[0, 0];
        private int genislik;
        private int yukseklik;
        private Point oyuncu;
        private readonly List<Point> virusler = new List<Point>();
        private readonly Random rastgele = new Random();

        private double gorusYaricapi = BaslangicGorus;
        private double gorusAzalmaHizi;     // saniyede ne kadar küçülsün
        private int virusHareketAraligi;    // virüsler kaç milisaniyede bir adım atsın
        private int virusSayaci;
        private int can = MaksimumCan;
        private int fenerSayisi;
        private int hazineSayisi;
        private int dokunulmazlik;          // çarpışmadan sonraki kısa koruma süresi (ms)
        private DateTime baslangicZamani;

        // Çizim araçları
        private readonly SolidBrush duvarFircasi = new SolidBrush(Color.FromArgb(70, 70, 90));
        private readonly SolidBrush yolFircasi = new SolidBrush(Color.FromArgb(25, 25, 35));
        private readonly SolidBrush ustCubukFircasi = new SolidBrush(Color.FromArgb(15, 15, 20));
        private readonly Font bilgiYazisi = new Font("Segoe UI", 11, FontStyle.Bold);
        private readonly Font cikisYazisi = new Font("Segoe UI", 7, FontStyle.Bold);

        public OyunForm(string kullaniciAdi, int seviye)
        {
            InitializeComponent();

            this.kullaniciAdi = kullaniciAdi;
            this.seviye = seviye;

            HaritayiYukle();

            // Form ayarları
            Text = "Karanlık Labirent - Seviye " + seviye + " - " + kullaniciAdi;
            ClientSize = new Size(genislik * HucreBoyutu, yukseklik * HucreBoyutu + UstBosluk);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.Black;
            DoubleBuffered = true;   // titremeyi önler

            // Zorluk: seviye arttıkça görüş hızlı küçülür, virüsler hızlanır
            if (seviye == 1)
            {
                gorusAzalmaHizi = 0.08;
                virusHareketAraligi = 700;
            }
            else if (seviye == 2)
            {
                gorusAzalmaHizi = 0.14;
                virusHareketAraligi = 450;
            }
            else
            {
                gorusAzalmaHizi = 0.22;
                virusHareketAraligi = 280;
            }

            tmrOyun.Interval = 50;   // saniyede 20 kez güncelle
            tmrOyun.Tick += TmrOyun_Tick;
            baslangicZamani = DateTime.Now;
            tmrOyun.Start();
        }

        // Labirentler sınıfındaki metin haritayı char dizisine çevirir
        private void HaritayiYukle()
        {
            string[] satirlar = Labirentler.Getir(seviye);
            yukseklik = satirlar.Length;
            genislik = satirlar[0].Length;
            harita = new char[yukseklik, genislik];

            for (int y = 0; y < yukseklik; y++)
            {
                for (int x = 0; x < genislik; x++)
                {
                    char karakter = satirlar[y][x];

                    if (karakter == 'P')
                    {
                        oyuncu = new Point(x, y);
                        karakter = '.';
                    }
                    else if (karakter == 'V')
                    {
                        virusler.Add(new Point(x, y));
                        karakter = '.';
                    }

                    harita[y, x] = karakter;
                }
            }
        }

        // Her 50 ms'de bir çalışır: görüş küçülür, virüsler hareket eder
        private void TmrOyun_Tick(object? sender, EventArgs e)
        {
            int adim = tmrOyun.Interval;
            GecenSure = (int)(DateTime.Now - baslangicZamani).TotalSeconds;

            gorusYaricapi -= gorusAzalmaHizi * adim / 1000.0;
            if (gorusYaricapi < MinimumGorus)
            {
                gorusYaricapi = MinimumGorus;
            }

            if (dokunulmazlik > 0)
            {
                dokunulmazlik -= adim;
            }

            virusSayaci += adim;
            if (virusSayaci >= virusHareketAraligi)
            {
                virusSayaci = 0;
                VirusleriHareketEttir();
            }

            CarpismaKontrolEt();
            Invalidate();   // ekranı yeniden çiz (OnPaint çalışır)
        }

        // Klavye: yön tuşları / WASD ile hareket, ESC ile çıkış
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (!OyunBitti)
            {
                switch (keyData)
                {
                    case Keys.Up:
                    case Keys.W:
                        OyuncuyuHareketEttir(0, -1);
                        return true;
                    case Keys.Down:
                    case Keys.S:
                        OyuncuyuHareketEttir(0, 1);
                        return true;
                    case Keys.Left:
                    case Keys.A:
                        OyuncuyuHareketEttir(-1, 0);
                        return true;
                    case Keys.Right:
                    case Keys.D:
                        OyuncuyuHareketEttir(1, 0);
                        return true;
                    case Keys.Escape:
                        tmrOyun.Stop();
                        Close();
                        return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OyuncuyuHareketEttir(int dx, int dy)
        {
            int yeniX = oyuncu.X + dx;
            int yeniY = oyuncu.Y + dy;

            if (harita[yeniY, yeniX] == '#')
            {
                return;   // duvara yürünmez
            }

            oyuncu = new Point(yeniX, yeniY);
            char hucre = harita[yeniY, yeniX];

            if (hucre == 'F')
            {
                fenerSayisi++;
                gorusYaricapi = Math.Min(MaksimumGorus, gorusYaricapi + FenerGorusArtisi);
                harita[yeniY, yeniX] = '.';
            }
            else if (hucre == 'T')
            {
                hazineSayisi++;
                harita[yeniY, yeniX] = '.';
            }
            else if (hucre == 'E')
            {
                OyunuBitir(true);
                return;
            }

            CarpismaKontrolEt();
            Invalidate();
        }

        // Her virüs rastgele bir boş komşu kareye geçer
        private void VirusleriHareketEttir()
        {
            Point[] yonler = { new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1) };

            for (int i = 0; i < virusler.Count; i++)
            {
                List<Point> gidilebilir = new List<Point>();
                foreach (Point yon in yonler)
                {
                    int nx = virusler[i].X + yon.X;
                    int ny = virusler[i].Y + yon.Y;
                    if (harita[ny, nx] != '#' && harita[ny, nx] != 'E')
                    {
                        gidilebilir.Add(new Point(nx, ny));
                    }
                }

                if (gidilebilir.Count > 0)
                {
                    virusler[i] = gidilebilir[rastgele.Next(gidilebilir.Count)];
                }
            }
        }

        private void CarpismaKontrolEt()
        {
            if (OyunBitti || dokunulmazlik > 0)
            {
                return;
            }

            foreach (Point virus in virusler)
            {
                if (virus == oyuncu)
                {
                    can--;
                    dokunulmazlik = 1500;   // 1,5 saniye tekrar can gitmesin

                    if (can <= 0)
                    {
                        OyunuBitir(false);
                    }
                    return;
                }
            }
        }

        // Ne kadar hızlı biterse çarpan o kadar büyük
        private double SureCarpaniHesapla(int saniye)
        {
            if (saniye <= 30) return 3.0;
            if (saniye <= 60) return 2.0;
            if (saniye <= 90) return 1.5;
            return 1.0;
        }

        private void OyunuBitir(bool kazandi)
        {
            if (OyunBitti)
            {
                return;
            }

            OyunBitti = true;
            tmrOyun.Stop();
            GecenSure = (int)(DateTime.Now - baslangicZamani).TotalSeconds;

            int fenerToplami = fenerSayisi * FenerPuani;
            int hazineToplami = hazineSayisi * HazinePuani;
            double carpan = kazandi ? SureCarpaniHesapla(GecenSure) : 1.0;

            // PUAN = (fener puanı x süre çarpanı) + hazine puanı
            ToplamPuan = (int)(fenerToplami * carpan) + hazineToplami;
            Sonuc = kazandi ? "Kazandı" : "Kaybetti";
            Invalidate();

            string baslik = kazandi ? "Tebrikler " + kullaniciAdi + "!" : "Oyun Bitti";
            string mesaj = (kazandi ? "Çıkışa ulaştın!" : "Virüsler bütün canlarını aldı.") + "\n\n" +
                           "Süre: " + GecenSure + " sn\n" +
                           "Fener: " + fenerSayisi + " x " + FenerPuani + " = " + fenerToplami + "\n" +
                           "Süre çarpanı: x" + carpan + "\n" +
                           "Hazine: " + hazineSayisi + " x " + HazinePuani + " = " + hazineToplami + "\n\n" +
                           "TOPLAM PUAN: " + ToplamPuan;

            MessageBox.Show(mesaj, baslik, MessageBoxButtons.OK,
                kazandi ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            Close();
        }

        // Ekranı çizer. Sadece oyuncunun etrafındaki kare alan görünür.
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int gorus = (int)gorusYaricapi;

            for (int y = 0; y < yukseklik; y++)
            {
                for (int x = 0; x < genislik; x++)
                {
                    // Görüş alanının dışındaki kareler karanlıkta kalır
                    if (Math.Abs(x - oyuncu.X) > gorus || Math.Abs(y - oyuncu.Y) > gorus)
                    {
                        continue;
                    }

                    Rectangle kutu = new Rectangle(x * HucreBoyutu, y * HucreBoyutu + UstBosluk, HucreBoyutu, HucreBoyutu);
                    char hucre = harita[y, x];

                    if (hucre == '#')
                    {
                        g.FillRectangle(duvarFircasi, kutu);
                        continue;
                    }

                    g.FillRectangle(yolFircasi, kutu);

                    if (hucre == 'F')
                    {
                        // Fener: sarı daire
                        Rectangle fener = kutu;
                        fener.Inflate(-9, -9);
                        g.FillEllipse(Brushes.Gold, fener);
                        g.DrawEllipse(Pens.Orange, fener);
                    }
                    else if (hucre == 'T')
                    {
                        // Hazine: turuncu sandık
                        Rectangle sandik = kutu;
                        sandik.Inflate(-7, -9);
                        g.FillRectangle(Brushes.DarkOrange, sandik);
                        g.DrawRectangle(Pens.SaddleBrown, sandik);
                    }
                    else if (hucre == 'E')
                    {
                        // Çıkış: yeşil kare
                        Rectangle cikis = kutu;
                        cikis.Inflate(-3, -3);
                        g.FillRectangle(Brushes.LimeGreen, cikis);
                        g.DrawString("ÇIKIŞ", cikisYazisi, Brushes.Black, cikis.X, cikis.Y + 8);
                    }
                }
            }

            // Virüsler (sadece görüş alanındaysa görünür)
            foreach (Point virus in virusler)
            {
                if (Math.Abs(virus.X - oyuncu.X) > gorus || Math.Abs(virus.Y - oyuncu.Y) > gorus)
                {
                    continue;
                }
                Rectangle v = new Rectangle(virus.X * HucreBoyutu + 6, virus.Y * HucreBoyutu + UstBosluk + 6, HucreBoyutu - 12, HucreBoyutu - 12);
                g.FillEllipse(Brushes.Crimson, v);
                g.DrawEllipse(Pens.White, v);
            }

            // Oyuncu: mavi daire (çarpıştıktan sonra yanıp söner)
            bool gorunsun = dokunulmazlik <= 0 || (dokunulmazlik / 150) % 2 == 0;
            if (gorunsun)
            {
                Rectangle o = new Rectangle(oyuncu.X * HucreBoyutu + 5, oyuncu.Y * HucreBoyutu + UstBosluk + 5, HucreBoyutu - 10, HucreBoyutu - 10);
                g.FillEllipse(Brushes.DeepSkyBlue, o);
                g.DrawEllipse(Pens.White, o);
            }

            // Üst bilgi çubuğu
            g.FillRectangle(ustCubukFircasi, 0, 0, ClientSize.Width, UstBosluk);
            string bilgi = "Seviye " + seviye +
                           "    Can: " + can + "/" + MaksimumCan +
                           "    Fener: " + fenerSayisi +
                           "    Hazine: " + hazineSayisi +
                           "    Süre: " + GecenSure + " sn" +
                           "    Görüş: " + gorus;
            g.DrawString(bilgi, bilgiYazisi, Brushes.White, 10, 10);
        }
    }
}