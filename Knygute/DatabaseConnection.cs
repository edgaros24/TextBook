using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Knygute
{
    class DatabaseConnection
    {
        private static readonly string connectionString = 
            "Data Source=DESKTOP-G3THV3D\\MSSQLEXPRESS;Initial Catalog=Restaurant;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            return conn;
        }
    }
}
