using Npgsql;

namespace BankSampah.Services
{
    // Base class untuk semua class yang butuh akses database
    public class Koneksi
    {
        // ENKAPSULASI lewat access modifier:
        //  - private   : connstring cuma bisa dibaca di class ini
        //  - protected : GetConnection() bisa dipakai class turunan, tapi tidak dari Form
        // GANTI Password & Database sesuai punyamu (password lab default: informatika)
        private readonly string connstring =
            "Host=localhost;Port=5432;Username=postgres;Password=informatika;Database=db_banksampah";

        protected NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connstring);
        }
    }
}
