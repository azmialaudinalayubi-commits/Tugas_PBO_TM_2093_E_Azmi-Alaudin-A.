using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Tugas_PBO_TM_2093_E_Azmi_Alaudin_A_
{
    public class Produk_Repostori
    {
        private Database _db;

        public Produk_Repostori()
        {
            // Menggunakan objek database sesuai struktur kodemu
            _db = new Database(Config.ConnString);
        }

        // 1. READ: Mengambil data produk digabung dengan nama supplier
        public DataTable ReadAll()
        {
            DataTable dt = new DataTable();
            string query = @"SELECT p.idproduk, p.namaproduk, p.harga, p.tanggal_masuk, s.namasupplier 
                             FROM produk p 
                             JOIN supplier s ON p.idsupplier = s.idsupplier 
                             ORDER BY p.idproduk ASC";

            using (NpgsqlConnection conn = _db.GetConnection())
            {
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    conn.Open();
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }
        public void Create(Produk produk)
        {
            string query = "INSERT INTO produk (namaproduk, harga, tanggal_masuk, idsupplier) VALUES (@nama, @harga, @tanggal, @idSup)";
            using (NpgsqlConnection conn = _db.GetConnection())
            {
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nama", produk.NamaProduk);
                    cmd.Parameters.AddWithValue("@harga", produk.Harga);
                    cmd.Parameters.AddWithValue("@tanggal", produk.TanggalMasuk);
                    cmd.Parameters.AddWithValue("@idSup", produk.IdSupplier);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 3. UPDATE: Mengubah data produk berdasarkan ID
        public void Update(Produk produk)
        {
            string query = "UPDATE produk SET namaproduk = @nama, harga = @harga, tanggal_masuk = @tanggal, idsupplier = @idSup WHERE idproduk = @id";
            using (NpgsqlConnection conn = _db.GetConnection())
            {
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", produk.IdProduk);
                    cmd.Parameters.AddWithValue("@nama", produk.NamaProduk);
                    cmd.Parameters.AddWithValue("@harga", produk.Harga);
                    cmd.Parameters.AddWithValue("@tanggal", produk.TanggalMasuk);
                    cmd.Parameters.AddWithValue("@idSup", produk.IdSupplier);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // 4. DELETE: Menghapus produk
        public void Delete(int idProduk)
        {
            string query = "DELETE FROM produk WHERE idproduk = @id";
            using (NpgsqlConnection conn = _db.GetConnection())
            {
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idProduk);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }


            }
        }
    }
}
