using System.Data;
using BankSampah.Models;
using Npgsql;

namespace BankSampah.Services
{
    // INHERITANCE: SetoranService mewarisi GetConnection() dari Koneksi
    public class SetoranService : Koneksi
    {
        // READ  -> memanggil fungsi st_select() di PostgreSQL
        public DataTable LoadData()
        {
            using (NpgsqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "select * from st_select()";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                DataTable dt = new DataTable();
                NpgsqlDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);
                return dt;
            }   // using -> conn otomatis Close() walaupun terjadi error
        }

        // Untuk isi ComboBox kategori
        public DataTable LoadKategori()
        {
            using (NpgsqlConnection conn = GetConnection())
            {
                conn.Open();
                NpgsqlCommand cmd = new NpgsqlCommand("select * from st_select_kategori()", conn);
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                return dt;
            }
        }

        // CREATE -> st_insert(...)
        public bool Insert(Setoran s)
        {
            s.Validasi();
            using (NpgsqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = @"select * from st_insert(:_nama_penyetor, :_id_kategori, :_berat_kg)";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("_nama_penyetor", s.NamaPenyetor);
                cmd.Parameters.AddWithValue("_id_kategori", s.IdKategori);
                cmd.Parameters.AddWithValue("_berat_kg", s.BeratKg);
                return (int)cmd.ExecuteScalar() == 1;
            }
        }

        // UPDATE -> st_update(...)
        public bool Update(Setoran s)
        {
            s.Validasi();
            using (NpgsqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = @"select * from st_update(:_id_setoran, :_nama_penyetor, :_id_kategori, :_berat_kg)";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("_id_setoran", s.Id);
                cmd.Parameters.AddWithValue("_nama_penyetor", s.NamaPenyetor);
                cmd.Parameters.AddWithValue("_id_kategori", s.IdKategori);
                cmd.Parameters.AddWithValue("_berat_kg", s.BeratKg);
                return (int)cmd.ExecuteScalar() == 1;
            }
        }

        // DELETE -> st_delete(...)
        public bool Delete(int idSetoran)
        {
            using (NpgsqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = @"select * from st_delete(:_id_setoran)";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("_id_setoran", idSetoran);
                return (int)cmd.ExecuteScalar() == 1;
            }
        }
    }
}
