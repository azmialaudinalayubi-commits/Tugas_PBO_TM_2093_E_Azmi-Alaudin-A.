using Npgsql;
using System.ComponentModel.DataAnnotations;


namespace Tugas_PBO_TM_2093_E_Azmi_Alaudin_A_
{
    class Program
    {
        static void Main(string[] args)
        {
            Database db = new Database(Config.ConnString);
            try
            {
                using (var conn = new NpgsqlConnection(Config.ConnString))
                {
                    conn.Open();
                    Console.WriteLine("Koneksi berhasil!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

        }       
           
    }
}
