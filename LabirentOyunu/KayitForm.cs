namespace LabirentOyunu
{
    public partial class KayitForm : Form
    {
        // Giriş formu bu bilgiyi okuyacak (formlar arası veri)
        public string KayitOlanKullaniciAdi { get; private set; } = "";

        public KayitForm()
        {
            InitializeComponent();

            Text = "Kayıt Ol";
            StartPosition = FormStartPosition.CenterParent;
            txtSifre.UseSystemPasswordChar = true;
            txtSifreTekrar.UseSystemPasswordChar = true;
            AcceptButton = btnKaydet;

            btnKaydet.Click += BtnKaydet_Click;
            btnIptal.Click += BtnIptal_Click;
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;
            string sifreTekrar = txtSifreTekrar.Text;

            if (kullaniciAdi.Length < 3)
            {
                MessageBox.Show("Kullanıcı adı en az 3 karakter olmalı.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (sifre.Length < 4)
            {
                MessageBox.Show("Şifre en az 4 karakter olmalı.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler birbiriyle aynı değil.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool basarili = Veritabani.KayitOl(kullaniciAdi, sifre);
            if (!basarili)
            {
                MessageBox.Show("Bu kullanıcı adı zaten alınmış.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            KayitOlanKullaniciAdi = kullaniciAdi;
            MessageBox.Show("Kayıt başarılı! Şimdi giriş yapabilirsin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;   // formu kapatır ve "OK" döndürür
        }

        private void BtnIptal_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}