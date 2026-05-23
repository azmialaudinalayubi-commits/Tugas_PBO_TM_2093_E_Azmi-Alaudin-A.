using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;

namespace Tugas_PBO_TM_2093_E_Azmi_Alaudin_A_
{
    public static class Config
    {
        public static string ConnString =
       "Host=localhost;" +  // server PostgreSQL
       "Port=5432;" +  // port default PostgreSQL
       "Database= Tugas_PBO_TM;" +  // nama database
       "User ID=postgres;" +  // username
       "Password=Alen12345678";  // password
    }


}
