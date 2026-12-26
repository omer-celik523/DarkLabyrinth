using Microsoft.Data.Sqlite;
using System.Security.Cryptography;
using System.Text;

namespace LabirentOyunu
{
    // Skorlar tablosundaki bir satırı temsil eder (DataGridView ve Chart için)
    public class SkorKaydi
    {
        public int Seviye { get; set; }
        public int Puan { get; set; }
        public int Sure { get; set; }
        public string Sonuc { get; set; } = "";
        public string Tarih { get; set; } = "";
    }

    // Tüm SQLite işlemleri bu sınıfta toplanır
    public static class Veritabani
    {
        // Veritabanı dosyası programın .exe dosyasının yanında oluşur
        private static readonly string dosyaYolu = Path.Combine(AppContext.BaseDirectory, "labirent.db");
        private static readonly string baglantiCumlesi = "Data Source=" + dosyaYolu;

        // Tablolar yoksa oluşturur
        public static void Hazirla()
        {
            using SqliteConnection baglanti = new SqliteConnection(baglantiCumlesi);
            baglanti.Open();

            SqliteCommand komut = baglanti.CreateCommand();
            komut.CommandText = @"
                CREATE TABLE IF NOT EXISTS Kullanicilar (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    KullaniciAdi TEXT NOT NULL UNIQUE,
                    SifreHash TEXT NOT NULL,
                    KayitTarihi TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Skorlar (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    KullaniciId INTEGER NOT NULL,
                    Seviye INTEGER NOT NULL,
                    Puan INTEGER NOT NULL,
                    Sure INTEGER NOT NULL,
                    Sonuc TEXT NOT NULL,
                    Tarih TEXT NOT NULL,
                    FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id)
                );";
            komut.ExecuteNonQuery();
        }

        // Şifreyi düz metin olarak değil, SHA-256 özeti olarak saklarız
        private static string SifreyiHashle(string sifre)
        {
            byte[] ozet = SHA256.HashData(Encoding.UTF8.GetBytes(sifre));
            return Convert.ToHexString(ozet);
        }

        // Yeni kullanıcı kaydeder. Kullanıcı adı alınmışsa false döner.
        public static bool KayitOl(string kullaniciAdi, string sifre)
        {
            using SqliteConnection baglanti = new SqliteConnection(baglantiCumlesi);
            baglanti.Open();

            SqliteCommand kontrol = baglanti.CreateCommand();
            kontrol.CommandText = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = $ad";
            kontrol.Parameters.AddWithValue("$ad", kullaniciAdi);
            long sayi = (long)(kontrol.ExecuteScalar() ?? 0L);
            if (sayi > 0)
            {
                return false;
            }

            SqliteCommand ekle = baglanti.CreateCommand();
            ekle.CommandText = "INSERT INTO Kullanicilar (KullaniciAdi, SifreHash, KayitTarihi) VALUES ($ad, $sifre, $tarih)";
            ekle.Parameters.AddWithValue("$ad", kullaniciAdi);
            ekle.Parameters.AddWithValue("$sifre", SifreyiHashle(sifre));
            ekle.Parameters.AddWithValue("$tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            ekle.ExecuteNonQuery();
            return true;
        }

        // Giriş başarılıysa kullanıcının Id'sini, değilse -1 döner
        public static int GirisYap(string kullaniciAdi, string sifre)
        {
            using SqliteConnection baglanti = new SqliteConnection(baglantiCumlesi);
            baglanti.Open();

            SqliteCommand komut = baglanti.CreateCommand();
            komut.CommandText = "SELECT Id FROM Kullanicilar WHERE KullaniciAdi = $ad AND SifreHash = $sifre";
            komut.Parameters.AddWithValue("$ad", kullaniciAdi);
            komut.Parameters.AddWithValue("$sifre", SifreyiHashle(sifre));

            object? sonuc = komut.ExecuteScalar();
            if (sonuc == null)
            {
                return -1;
            }
            return Convert.ToInt32(sonuc);
        }

        // Biten bir oyunun sonucunu kaydeder
        public static void SkorKaydet(int kullaniciId, int seviye, int puan, int sure, string sonuc)
        {
            using SqliteConnection baglanti = new SqliteConnection(baglantiCumlesi);
            baglanti.Open();

            SqliteCommand komut = baglanti.CreateCommand();
            komut.CommandText = @"INSERT INTO Skorlar (KullaniciId, Seviye, Puan, Sure, Sonuc, Tarih)
                                  VALUES ($kid, $seviye, $puan, $sure, $sonuc, $tarih)";
            komut.Parameters.AddWithValue("$kid", kullaniciId);
            komut.Parameters.AddWithValue("$seviye", seviye);
            komut.Parameters.AddWithValue("$puan", puan);
            komut.Parameters.AddWithValue("$sure", sure);
            komut.Parameters.AddWithValue("$sonuc", sonuc);
            komut.Parameters.AddWithValue("$tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            komut.ExecuteNonQuery();
        }

        // Bir kullanıcının bütün skorlarını eskiden yeniye getirir
        public static List<SkorKaydi> SkorlariGetir(int kullaniciId)
        {
            List<SkorKaydi> liste = new List<SkorKaydi>();

            using SqliteConnection baglanti = new SqliteConnection(baglantiCumlesi);
            baglanti.Open();

            SqliteCommand komut = baglanti.CreateCommand();
            komut.CommandText = "SELECT Seviye, Puan, Sure, Sonuc, Tarih FROM Skorlar WHERE KullaniciId = $kid ORDER BY Id";
            komut.Parameters.AddWithValue("$kid", kullaniciId);

            using SqliteDataReader okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
            {
                liste.Add(new SkorKaydi
                {
                    Seviye = okuyucu.GetInt32(0),
                    Puan = okuyucu.GetInt32(1),
                    Sure = okuyucu.GetInt32(2),
                    Sonuc = okuyucu.GetString(3),
                    Tarih = okuyucu.GetString(4)
                });
            }
            return liste;
        }

        // Kullanıcının bir seviyedeki en yüksek puanı (hiç oynamadıysa 0)
        public static int EnYuksekPuan(int kullaniciId, int seviye)
        {
            using SqliteConnection baglanti = new SqliteConnection(baglantiCumlesi);
            baglanti.Open();

            SqliteCommand komut = baglanti.CreateCommand();
            komut.CommandText = "SELECT IFNULL(MAX(Puan), 0) FROM Skorlar WHERE KullaniciId = $kid AND Seviye = $seviye";
            komut.Parameters.AddWithValue("$kid", kullaniciId);
            komut.Parameters.AddWithValue("$seviye", seviye);
            return Convert.ToInt32(komut.ExecuteScalar());
        }
    }
}