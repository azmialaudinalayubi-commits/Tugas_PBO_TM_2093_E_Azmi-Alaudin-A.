using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;

namespace Tugas_PBO_TM_2093_E_Azmi_Alaudin_A_
{

    public class Database
    {
        private string _connString;

        public Database(string connString)
        {
           _connString = connString;
        }

        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_connString);
        }
    }



}
