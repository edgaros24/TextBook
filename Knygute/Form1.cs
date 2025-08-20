using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Knygute
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadGrid();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddUpdateForm add = new AddUpdateForm();
            add.ShowDialog();
            LoadGrid();
        }
        public void LoadGrid()
        {
                SqlConnection conn = DatabaseConnection.GetConnection();
                SqlCommand cmd = new SqlCommand("Book.dbo.sp_SqlConn", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView1.DataSource = dt.DefaultView;
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                AddUpdateForm editForm = new AddUpdateForm();

                editForm.IsEdit = true;
                editForm.FullName = row.Cells["Full_Name"].Value.ToString();
                editForm.Phone = row.Cells["Phone_Number"].Value.ToString();
                editForm.DOB = row.Cells["Date_of_Birth"].Value.ToString();

                editForm.Tag = row.Cells["ID"].Value;

                editForm.ShowDialog();
                LoadGrid();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value);



                        SqlConnection conn = DatabaseConnection.GetConnection();
                        
                            SqlCommand cmd = new SqlCommand("Book.dbo.sp_DeleteTextBook", conn);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("ID", id);

                            cmd.ExecuteNonQuery();

                        LoadGrid();
            }
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DatabaseConnection.CloseConnection();
        }
    }
}
