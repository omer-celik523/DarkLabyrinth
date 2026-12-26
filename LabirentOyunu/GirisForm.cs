namespace LabirentOyunu
{
    public partial class GirisForm : Form
    {
        public GirisForm()
        {
            InitializeComponent();

            Text = "Karanlık Labirent - Giriş";
            StartPosition = FormStartPosition.CenterScreen;
            txtSifre.UseSystemPasswordChar = true;   // şifre yıldızlı görünsün
            AcceptButton = btnGiris;                 // Enter'a basınca giriş yapılsın

            // Butonların tıklama olaylarını bağlıyoruz
            btnGiris.Click += BtnGiris_Click;
            btnKayitOl.Click += BtnKayitOl_Click;
        }

        private void BtnGiris_Click(object? sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (kullaniciAdi == "" || sifre == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int kullaniciId = Veritabani.GirisYap(kullaniciAdi, sifre);
            if (kullaniciId == -1)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // FORMLAR ARASI VERİ: kullanıcı Id'si ve adı Ana Menü'ye gönderiliyor
            Hide();
            bool cikisIstendi;
            using (AnaMenuForm menu = new AnaMenuForm(kullaniciId, kullaniciAdi))
            {
                menu.ShowDialog();
                cikisIstendi = menu.CikisIstendi;
            }

            // Menüden "Çıkış" seçildiyse program tamamen kapanır
            if (cikisIstendi)
            {
                Close();
                return;
            }

            // Ana Menü kapanınca (Oturumu Kapat) giriş ekranına geri dönülür
            txtSifre.Clear();
            Show();
        }

        private void BtnKayitOl_Click(object? sender, EventArgs e)
        {
            using (KayitForm kayit = new KayitForm())
            {
                if (kayit.ShowDialog() == DialogResult.OK)
                {
                    // FORMLAR ARASI VERİ: Kayıt formundan gelen kullanıcı adı
                    txtKullaniciAdi.Text = kayit.KayitOlanKullaniciAdi;
                    txtSifre.Clear();
                    txtSifre.Focus();
                }
            }
        }
    }
}