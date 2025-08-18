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

        private static SqlConnection conn;

        public static SqlConnection GetConnection()
        {
            if (conn == null)
            {
                conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection failed: " + ex.Message);
                }
            }
            return conn;
        }

        public static void CloseConnection()
        {
            if (conn != null && conn.State == System.Data.ConnectionState.Open)
            {
                conn.Close();
                conn = null;
            }
        }
    }
}
