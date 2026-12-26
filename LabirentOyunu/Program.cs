namespace LabirentOyunu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Program açılırken veritabanı ve tablolar yoksa oluşturulur
            Veritabani.Hazirla();

            // İlk açılan form: Giriş formu
            Application.Run(new GirisForm());
        }
    }
}