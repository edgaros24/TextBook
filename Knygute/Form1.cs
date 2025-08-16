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
            using(SqlConnection conn = DatabaseConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("Book.dbo.sp_SqlConn", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView1.DataSource = dt.DefaultView;
                conn.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                string fullName = row.Cells["Full_Name"].Value.ToString();
                string phone = row.Cells["Phone_Number"].Value.ToString();
                string dob = row.Cells["Date_of_Birth"].Value.ToString();

                AddUpdateForm editForm = new AddUpdateForm(fullName, phone, dob);
                editForm.ShowDialog();
                LoadGrid();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = (dataGridView1.SelectedRows[0]);

                    string fullName = row.Cells["Full_Name"].Value.ToString();
                    string phone = row.Cells["Phone_Number"].Value.ToString();
                    DateTime dob = Convert.ToDateTime(row.Cells["Date_of_Birth"].Value);

                    DialogResult result = MessageBox.Show(
                        $"Do you want to delete {fullName}?",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        using (SqlConnection conn = DatabaseConnection.GetConnection())
                        {
                            SqlCommand cmd = new SqlCommand("Book.dbo.sp_DeleteTextBook", conn);
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@Full_Name", fullName);
                            cmd.Parameters.AddWithValue("@Phone_Number", phone);
                            cmd.Parameters.AddWithValue("@Date_of_Birth", dob);

                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Deleted successfully", "Information", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadGrid();
                    }
            }
        }
    }
}
