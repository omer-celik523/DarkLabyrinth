using System.Text;
using System.Windows.Forms.DataVisualization.Charting;

namespace LabirentOyunu
{
    public partial class SkorlarForm : Form
    {
        private readonly int kullaniciId;
        private readonly string kullaniciAdi;
        private List<SkorKaydi> skorlar = new List<SkorKaydi>();

        // Grafik (Chart) kontrolünü kodla oluşturuyoruz
        private readonly Chart grafik = new Chart();

        public SkorlarForm(int kullaniciId, string kullaniciAdi)
        {
            InitializeComponent();

            this.kullaniciId = kullaniciId;
            this.kullaniciAdi = kullaniciAdi;

            Text = "Skorlarım - " + kullaniciAdi;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1000, 560);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // Tablo (DataGridView) ayarları
            dgvSkorlar.Location = new Point(10, 10);
            dgvSkorlar.Size = new Size(430, 490);
            dgvSkorlar.ReadOnly = true;
            dgvSkorlar.AllowUserToAddRows = false;
            dgvSkorlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSkorlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Dışa aktar butonu
            btnDisaAktar.Text = "Skorları Dosyaya Kaydet";
            btnDisaAktar.Location = new Point(10, 510);
            btnDisaAktar.Size = new Size(430, 40);
            btnDisaAktar.Click += BtnDisaAktar_Click;

            GrafigiHazirla();

            // Veriler form açılırken (Load olayında) yüklenir
            Load += SkorlarForm_Load;
        }

        private void SkorlarForm_Load(object? sender, EventArgs e)
        {
            SkorlariYukle();
        }

        private void GrafigiHazirla()
        {
            grafik.Location = new Point(450, 10);
            grafik.Size = new Size(540, 540);

            ChartArea alan = new ChartArea("Alan");
            alan.AxisX.Title = "Oyun";
            alan.AxisY.Title = "Puan";
            alan.AxisX.Interval = 1;
            grafik.ChartAreas.Add(alan);

            Series seri = new Series("Puan");
            seri.ChartType = SeriesChartType.Column;
            seri.ChartArea = "Alan";
            seri.IsValueShownAsLabel = true;
            grafik.Series.Add(seri);

            grafik.Titles.Add("Puanların (Mavi: S1, Turuncu: S2, Kırmızı: S3)");

            Controls.Add(grafik);
        }

        private void SkorlariYukle()
        {
            skorlar = Veritabani.SkorlariGetir(kullaniciId);

            // Tabloya bağla
            dgvSkorlar.DataSource = null;
            dgvSkorlar.DataSource = skorlar;
            if (dgvSkorlar.Columns["Sure"] != null)
            {
                dgvSkorlar.Columns["Sure"]!.HeaderText = "Süre (sn)";
            }
            if (dgvSkorlar.Columns["Sonuc"] != null)
            {
                dgvSkorlar.Columns["Sonuc"]!.HeaderText = "Sonuç";
            }

            // Grafiği doldur
            Series seri = grafik.Series["Puan"];
            seri.Points.Clear();

            for (int i = 0; i < skorlar.Count; i++)
            {
                int index = seri.Points.AddXY((i + 1).ToString(), skorlar[i].Puan);

                if (skorlar[i].Seviye == 1)
                    seri.Points[index].Color = Color.SteelBlue;
                else if (skorlar[i].Seviye == 2)
                    seri.Points[index].Color = Color.Orange;
                else
                    seri.Points[index].Color = Color.Crimson;
            }
        }

        // Dosyalama: skorları CSV dosyasına yazar
        private void BtnDisaAktar_Click(object? sender, EventArgs e)
        {
            if (skorlar.Count == 0)
            {
                MessageBox.Show("Kaydedilecek skor yok. Önce bir oyun oyna.", "Bilgi");
                return;
            }

            using (SaveFileDialog kaydet = new SaveFileDialog())
            {
                kaydet.Filter = "CSV Dosyası (*.csv)|*.csv|Metin Dosyası (*.txt)|*.txt";
                kaydet.FileName = kullaniciAdi + "_skorlar.csv";

                if (kaydet.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter yazici = new StreamWriter(kaydet.FileName, false, Encoding.UTF8))
                    {
                        yazici.WriteLine("Seviye;Puan;Sure;Sonuc;Tarih");
                        foreach (SkorKaydi s in skorlar)
                        {
                            yazici.WriteLine(s.Seviye + ";" + s.Puan + ";" + s.Sure + ";" + s.Sonuc + ";" + s.Tarih);
                        }
                    }

                    MessageBox.Show("Skorlar kaydedildi:\n" + kaydet.FileName, "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}